// Shared by the flight controller and the input regression tests.
internal static class AircraftInput
{
    internal enum StartResult { Start, Running, Slides, Doors, Conflict }
    internal static StartResult Start(bool running,bool slides,bool doors,bool conflict)=>
        running?StartResult.Running:slides?StartResult.Slides:doors?StartResult.Doors:
        conflict?StartResult.Conflict:StartResult.Start;
    internal static string ColdStartBlock(bool running,bool slides,bool doors,bool conflict,bool parked,bool fuel,bool oxygen,bool fire)
    {
        if(running)return "Engines already commanded on";
        if(!parked)return "Stop on the ground with gear down";
        if(slides)return "Service the evacuation slides first";
        if(doors)return "Close all exterior doors first";
        if(conflict)return "Engine start blocked by conflicting aerodynamic providers";
        if(!fuel)return "No LiquidFuel";
        if(!oxygen)return "Insufficient oxygen or air density";
        if(fire)return "Check engine fire handles";
        return null;
    }


    // Coordinates are in GUI pixels. A held grip keeps capture when its
    // geometry moves. A new seat, overlay or foreign lock revokes capture.
    internal enum Grip { None, Column, Throttle }
    internal struct Drag
    {
        internal Grip Kind { get; private set; }
        internal bool Held=>Kind!=Grip.None;
        internal bool Moved { get; private set; }
        internal float Pitch { get; private set; }
        internal float Roll { get; private set; }
        internal float Lever { get; private set; }
        internal int Seat { get; private set; }
        int revision;
        float x,y,scale,along;
        bool horizontal;
        float railX,railY,railLength;
        bool tracking;
        internal void Rail(float dx,float dy)
        {
            float length=(float)System.Math.Sqrt(dx*dx+dy*dy);
            if(Kind!=Grip.Throttle||!Finite(length)||length<12)return;
            railX=dx/length;railY=dy/length;
            railLength=System.Math.Max(48,length);
        }
        static float Limit(float value,float min)=>System.Math.Max(min,System.Math.Min(1f,value));
        static bool Finite(float n)=>!float.IsNaN(n)&&!float.IsInfinity(n);
        internal void Begin(Grip kind,int seat,int view,float px,float py,float height,float throttle,float projectedForward=0)
        {
            Cancel();
            if(seat<0||seat>1||height<1||!Finite(px+py+height+throttle))return;
            Kind=kind;Seat=seat;revision=view;x=px;y=py;
            scale=1f/System.Math.Max(72f,height*(kind==Grip.Throttle?.24f:.16f));
            // On a side view forward is left for the captain and right
            // for the first officer. Lock the intended axis until release.
            if(System.Math.Abs(projectedForward)>.52f)along=projectedForward>0?1:-1;
            Lever=Limit(throttle,0);
        }
        internal bool Current(int seat,int view)=>Held&&seat==Seat&&view==revision;
        internal bool Sample(int seat,int view,float px,float py)
        {
            if(!Current(seat,view)||!Finite(px+py)){Cancel();return false;}
            float dx=px-x,dy=py-y;
            if(!Moved){
                if(dx*dx+dy*dy<16)return false;
                float dot=dx*railX+dy*railY;
                tracking=railLength>0&&dot*dot>.55f*(dx*dx+dy*dy);
                horizontal=!tracking&&along!=0&&System.Math.Abs(dx)>System.Math.Abs(dy);
                if(Kind==Grip.Throttle&&!tracking&&(horizontal?dx*dx:dy*dy)<16)return false;
                Moved=true;
            }
            if(Kind==Grip.Throttle){
                // Accumulate relative motion, so the first pixel back from
                // either mechanical stop moves the lever immediately.
                float delta=tracking?(dx*railX+dy*railY)/railLength:(horizontal?dx*along:-dy)*scale;
                if(delta==0)return false;
                Lever=Limit(Lever+delta,0);x=px;y=py;
            }else{
                Pitch=Limit(dy*scale,-1);Roll=Limit(dx*scale,-1);
            }
            return true;
        }
        internal void Cancel(){this=default(Drag);}
    }

    // Project a drag onto the selector's rail so that approaching from
    // either seat, or looking across the pedestal, keeps the same detents.
    internal struct Lever
    {
        internal bool Held {get;private set;}
        internal bool Moved {get;private set;}
        internal bool Flaps {get;private set;}
        internal int Selected {get;private set;}
        int revision,seat,first,count;
        float x,y,ux,uy,step;
        internal void Begin(bool flap,int setting,int max,int view,int station,float px,float py,float dx,float dy)
        {
            Cancel();
            float length=(float)System.Math.Sqrt(dx*dx+dy*dy);
            if(setting<0||setting>max||max<=0||station<0||station>1||
               !(length>2)||float.IsInfinity(length)||float.IsInfinity(px+py)||float.IsNaN(px+py))return;
            Flaps=flap;first=Selected=setting;count=max;revision=view;seat=station;
            x=px;y=py;ux=dx/length;uy=dy/length;
            step=System.Math.Max(10f,length/max);
            Held=true;
        }
        internal bool Sample(int view,int station,float px,float py)
        {
            if(!Held||view!=revision||station!=seat||float.IsNaN(px+py)||float.IsInfinity(px+py)){
                Cancel();return false;
            }
            float advance=(px-x)*ux+(py-y)*uy;
            if(!Moved&&System.Math.Abs(advance)<4)return false;
            Moved=true;
            float v=first+advance/step;
            if(System.Math.Abs(v-Selected)<.6f)return false;
            int next=(int)System.Math.Round(System.Math.Max(0,System.Math.Min(count,v)));
            if(next==Selected)return false;
            Selected=next;return true;
        }
        internal void Cancel(){this=default(Lever);}
    }

    internal struct Press
    {
        int button,target,revision;
        float x,y;
        bool captured,repeated,repeatEnabled;
        float due,started;
        internal bool Held=>captured;
        internal int Button=>captured?button:-1;
        internal int Target=>captured?target:-1;
        internal void Begin(int key,int id,int view,float px,float py,float repeatTime=-1)
        {
            captured=id>=0&&(key==0||key==1);
            button=key;target=id;revision=view;x=px;y=py;
            repeated=false;repeatEnabled=repeatTime>=0;
            started=repeatTime;due=repeatTime+.38f;
        }
        internal bool Due(float time)=>captured&&repeatEnabled&&time>=due;
        internal bool Repeat(int key,int id,int view,float time)
        {
            if(!Due(time))return false;
            if(view!=revision||key!=button||id!=target){Cancel();return false;}
            repeated=true;
            // Never replay missed ticks after a stall. A slow machine may
            // scroll more slowly but a single input frame cannot jump steps.
            due=time+(time-started>1.4f?.052f:.112f);
            return true;
        }
        internal void Cancel()=>captured=false;
        internal void Move(int view,float px,float py)
        {
            if(revision!=view||(px-x)*(px-x)+(py-y)*(py-y)>=16)Cancel();
        }
        internal bool End(int key,int id,int view,float px,float py)
        {
            Move(view,px,py);
            bool ok=captured&&!repeated&&key==button&&id==target;
            Cancel();
            return ok;
        }
    }
}
