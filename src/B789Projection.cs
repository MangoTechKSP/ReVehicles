using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal const float EyeHeight789=1.244f;
    internal static Vector3 Eye789(int side)=>V(side*.706f,EyeHeight789,Boeing789Seats.PilotZ);
    internal struct HudSample
    {
        internal Vector3 Velocity;
        internal float Speed,GroundSpeed,Altitude,Radio,Climb,Heading,Pitch,Bank,SelSpeed,SelAlt,SelHdg;
        internal float TargetBank,TargetPath,Throttle,Ambient,Mach,Drift;
        internal bool Ground,Command,ManualCue,Approach,ManualPower;
        internal string Alert;
    }

    // One line mesh for the projector in view. All coordinates in the drawing are
    // tangents of visual angles (scaled by 1000), not millimetres on the glass.
    // Moving your eye translates the projection across the finite aperture.
    sealed class Projector789
    {
        internal Transform Hinge,Wheel,Latch;
        internal bool Up,Manual,Declutter,Director;
        internal int Bright=7;
        internal float Travel,LastSpeed=-1,Accel,Next;
        internal Mesh Mesh;
        internal MeshRenderer Renderer;
        internal Material Phosphor;
        internal Vector3 Glass;
        internal bool Visible=>Renderer&&Renderer.enabled;
        internal bool Limited;
        internal Vector2 Marker;
#if UNITY_EDITOR
        internal int horizonVertex;
#endif
        readonly List<Vector3> points=new List<Vector3>(4608);
        readonly List<int> indices=new List<int>(6912);
        Vector3 eye;
        float span,cos,sin;
        const float slope=.151f;
        static readonly Vector3[] planes=CombinerPlanes789();

        internal void Move(float dt)
        {
            float t=Mathf.MoveTowards(Travel,Up?1:0,dt/1.13f);
            if(t==Travel)return;
            Travel=t;
            float a=Mathf.SmoothStep(0,88,Mathf.InverseLerp(.07f,.96f,t));
            Hinge.localRotation=Quaternion.Euler(a,0,0);
            float unlock=Mathf.Clamp01(Mathf.Min(t,1-t)*14);
            Latch.localPosition=V(.026f*unlock,0,0);
            if(t>0)Renderer.enabled=false;
        }
        internal void Change(int delta)
        {
            Bright=Mathf.Clamp(Bright+delta,1,10);
            Wheel.localRotation=Quaternion.Euler(-79,0,130-26*Bright);
            Next=0;
        }
        // Intersect a ray with z = slope*y in combiner coordinates.
        Vector2 Project(float x,float y)
        {
            float t=span/(1000-slope*y);
            return new Vector2(eye.x+x*t,eye.y+y*t);
        }
        static bool Edge(float a,float b,ref float lo,ref float hi)
        {
            if(a<0&&b<0)return false;
            if(a<0)lo=Mathf.Max(lo,a/(a-b));
            if(b<0)hi=Mathf.Min(hi,a/(a-b));
            return lo<=hi;
        }
        void Vertex(Vector2 v)=>points.Add(V(v.x,v.y,v.y*slope-.002f));
        void Line(float x,float y,float u,float v,float width=1.53f)
        {
            var a=Project(x,y);var b=Project(u,v);
            float lo=0,hi=1;
            // Most strokes lie in the inscribed rectangle. Only those near
            // the curved edge need the complete symmetric clipping test.
            if(Mathf.Abs(a.x)>.135f||Mathf.Abs(b.x)>.135f||Mathf.Abs(a.y)>.103f||Mathf.Abs(b.y)>.103f){
                foreach(var p in planes){
                    float u0=p.z-p.y*a.y,u1=p.z-p.y*b.y;
                    float x0=p.x*a.x,x1=p.x*b.x;
                    if(!Edge(u0-x0,u1-x1,ref lo,ref hi)||!Edge(u0+x0,u1+x1,ref lo,ref hi))return;
                }
            }
            var d=b-a;
            if(d.sqrMagnitude<1e-11f||hi<=lo)return;
            var n=new Vector2(-d.y,d.x).normalized*(width*.0005f*span);
            b=a+d*hi;a+=d*lo;
            int i=points.Count;
            Vertex(a-n);Vertex(a+n);Vertex(b+n);Vertex(b-n);
            indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i+2);indices.Add(i+3);indices.Add(i);
        }
        void Boxed(float x,float y,float w,float h)
        {
            Line(x-w,y-h,x+w,y-h);Line(x+w,y-h,x+w,y+h);
            Line(x+w,y+h,x-w,y+h);Line(x-w,y+h,x-w,y-h);
        }
        void Ring(float x,float y,float r,bool dash=false)
        {
            for(int k=0;k<28;k+=dash?2:1){
                float a=k*(Mathf.PI/14),b=a+Mathf.PI/14;
                Line(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a),x+r*Mathf.Cos(b),y+r*Mathf.Sin(b),1.85f);
            }
        }

        // Stroke paths on a 6 x 9 grid. A pen lift separates disconnected
        // runs. These paths feed the same collimation and aperture as the
        // flight director. No dynamic fonts or per-character meshes.
        internal static readonly string[] outlines={
            "021050626759190702","073930|1050","0719596766030060","08195967654535|455462501001",
            "50590363","690905456362501001","6859290702105063524505","09696720",
            "150719596755150210506255","0120506267591907051555",
            "00294960|1252","00094967554505|4554625000","6859290702105061","00093967624000",
            "69090060|0555","000969|0555","68592907021050616434","0009|6069|0565",
            "1959|3930|1050","296962501002","0009|0369|2560","090060",
            "0009346960","00096069","021050626759190702","00094967654605",
            "021050626759190702|3360","00094967654505|3560","685919070615546362501001",
            "0969|3930","090210506269","09204069","0910355069","0960|0069","093469|3430","09690060",
            "0565","0069"
        };
        void Glyph(float x,float y,int id,float h)
        {
            string line=outlines[id];
            float width=Mathf.Clamp(.132f*h,1.12f,1.98f);
            float u=h*.088f,v=h/9;
            float a=0,b=0;
            bool ink=false;
            for(int i=0;i<line.Length;){
                if(line[i]=='|'){ink=false;i++;continue;}
                float px=x+(line[i++]-'0'-3)*u,py=y+(line[i++]-'0'-4.5f)*v;
                if(ink){
                    float dx=px-a,dy=py-b;
                    float overlap=width*.27f/Mathf.Max(.01f,Mathf.Sqrt(dx*dx+dy*dy));
                    Line(a-overlap*dx,b-overlap*dy,px+overlap*dx,py+overlap*dy,width);
                }
                a=px;b=py;ink=true;
            }
        }
        void Digit(float x,float y,int digit,float h)=>Glyph(x,y,digit,h);
        void Number(float x,float y,int number,int digits,float h=10)
        {
            float advance=h*.81f;
            x+=(digits-1)*advance*.5f;
            if(number<0){Line(x-digits*advance-h*.24f,y,x-digits*advance+h*.24f,y);number=-number;}
            for(int i=0;i<digits;i++){
                Digit(x,y,number%10,h);
                x-=advance;number/=10;
            }
        }
        void Label(float x,float y,string text,float h=10)
        {
            x-=(text.Length-1)*h*.40f;
            foreach(char c in text){
                int id=c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='/'?37:-1;
                if(id>=0)Glyph(x,y,id,h);
                x+=.8f*h;
            }
        }
        static int Hdg(float angle)=>Mathf.RoundToInt(Mathf.Repeat(angle,360))%360;

        void Tapes(HudSample s,bool simple)
        {
            int knots=Mathf.RoundToInt(s.Speed),feet=Mathf.RoundToInt(s.Altitude);
            int rate=Mathf.RoundToInt(s.Climb/50)*50;
            if(!simple){
                Line(-202,-108,-202,108);Line(202,-108,202,108);
                TapeEnds(-1);TapeEnds(1);
                void TapeEnds(int sign){
                    Line(sign*202,108,sign*246,108);
                    Line(sign*202,-108,sign*246,-108);
                }
                for(int i=-6;i<=6;i++){
                    int n=(int)(s.Speed/10)+i;
                    float y=(10*n-s.Speed)*1.83f;
                    if(n>=0&&Mathf.Abs(y)<107){
                        Line(-202,y,n%2==0?-211:-207,y);
                        if(n%2==0&&Mathf.Abs(y)>24&&Mathf.Abs(y)<101)Number(-229,y,n*10,3,9);
                    }
                    n=Mathf.FloorToInt(s.Altitude/100)+i;
                    y=(100*n-s.Altitude)*.214f;
                    if(Mathf.Abs(y)<106){
                        Line(202,y,n%2==0?211:207,y);
                        if(n%2==0&&Mathf.Abs(y)>24&&Mathf.Abs(y)<101)Number(237,y,n*100,5,9);
                    }
                }
                if(s.Command||s.ManualCue&&Director){
                    float ay=Mathf.Clamp((s.SelAlt-s.Altitude)*.214f,-108,108);
                    Boxed(196,ay,6,4);Number(227,125,Mathf.RoundToInt(s.SelAlt),5,12);
                    if(Mathf.Abs(s.SelAlt-s.Altitude)>=200&&Mathf.Abs(s.SelAlt-s.Altitude)<900)Boxed(227,125,29,10);
                    Label(-247,125,"GS",10);Number(-216,125,Mathf.RoundToInt(s.SelSpeed),3,12);
                }
                if(s.Mach>.4f){
                    Line(-247,-124,-244,-124,3);
                    Number(-226,-120,Mathf.RoundToInt(s.Mach*1000),3);
                }
                Number(221,-122,Mathf.RoundToInt(s.Altitude*.3048f),5,9);
                Label(250,-122,"M",9);
                Line(173,-80,173,80);
                for(int j=-3;j<=3;j++)Line(168,j*25,173,j*25);
                Line(173,Mathf.Clamp(s.Climb*.025f,-80,80),185,0,2);
                if(Mathf.Abs(rate)>=100)Number(154,rate>0?92:-92,rate,Mathf.Abs(rate)>=1000?4:3,9);
            }
            float left=simple?-251:-228,right=simple?248:234;
            Boxed(left,0,23,15);Number(left,0,knots,3,15);
            if(!simple){
                Line(-205,5,-199,0);Line(-199,0,-205,-5);
                Line(203,5,197,0);Line(197,0,203,-5);
            }
            Boxed(right,0,31,15);Number(right,0,feet,5,14);
        }

        void Att(float x,float y,float a,float b,float w=1.53f)
        {
            Line(x*cos-y*sin,x*sin+y*cos,a*cos-b*sin,a*sin+b*cos,w);
        }
        void Attitude(HudSample s,bool upset)
        {
            float angle=s.Bank*Mathf.Deg2Rad;
            cos=Mathf.Cos(angle);sin=Mathf.Sin(angle);
#if UNITY_EDITOR
            horizonVertex=-1;
#endif
            int step=Mathf.Abs(s.Pitch)>10?10:5;
            // Keep the visible horizon conformal even when lateral drift
            // takes the flight path vector outside the normal tape corridor.
            float extent=Mathf.Lerp(1,.5f,Mathf.InverseLerp(12,21,Mathf.Abs(s.Pitch)));
            for(int n=-90;n<=90;n+=step){
                // The zero line is an optical reference. Never move it
                // inboard to keep an extreme attitude in the ladder.
                float delta=n==0?-s.Pitch:(n-s.Pitch)*extent;
                if(Mathf.Abs(delta)>(n==0?46:upset?17:7.8f))continue;
                float y=1000*Mathf.Tan(delta*Mathf.Deg2Rad);
                if(n==0){
#if UNITY_EDITOR
                    int first=points.Count;
#endif
                    Att(-158,y,158,y,1.85f);
#if UNITY_EDITOR
                    if(points.Count==first+4)horizonVertex=first;
#endif
                    for(int k=-3;k<=3;k++){
                        int tick=Mathf.RoundToInt(s.Heading/5)+k;
                        float x=1000*Mathf.Tan(Mathf.DeltaAngle(s.Heading,tick*5)*Mathf.Deg2Rad);
                        if(Mathf.Abs(x)>155)continue;
                        Att(x,y,x,y+5);
                        if((tick&1)==0)Number(x*cos-(y+13)*sin,x*sin+(y+13)*cos,Hdg(tick*5)/10,2,8);
                    }
                    continue;
                }
                for(int hand=-1;hand<=1;hand+=2){
                    float x=hand*62;
                    if(n>0)Att(hand*28,y,x,y);
                    else for(int m=0;m<3;m++)Att(hand*(28+12*m),y,hand*(37+12*m),y);
                    Att(x,y,x,y-Mathf.Sign(n)*6);
                    Number(x*1.22f*cos-y*sin,x*1.22f*sin+y*cos,Mathf.Abs(n),Mathf.Abs(n)<10?1:2,9);
                }
            }
            if(upset||s.Pitch>28||s.Pitch< -17){
                float dir=s.Pitch>=0?-1:1;
                for(int j=0;j<2;j++){
                    float y=dir*(46+j*24);
                    Att(-52,y-dir*23,0,y,4);Att(0,y,52,y-dir*23,4);
                }
            }
            // Hollow boresight wings leave the scenery visible through the cue.
            for(int side=-1;side<=1;side+=2){
                Line(31*side,2,5*side,2,1.4f);Line(5*side,2,0,-2,1.4f);
                Line(31*side,-2,5*side,-2,1.4f);Line(5*side,-2,0,-6,1.4f);
                Line(31*side,2,31*side,-2,1.4f);
            }
            for(int j=-4;j<=4;j++){
                float a=j*Mathf.PI/18;
                Line(129*Mathf.Sin(a),129*Mathf.Cos(a),136*Mathf.Sin(a),136*Mathf.Cos(a));
            }
            float r=Mathf.Clamp(s.Bank,-45,45)*Mathf.Deg2Rad;
            float bx=-120*Mathf.Sin(r),by=120*Mathf.Cos(r);
            Line(bx-5,by-7,bx,by+1);Line(bx+5,by-7,bx,by+1);Line(bx-5,by-7,bx+5,by-7);
            if(Mathf.Abs(s.Bank)>=35)Line(bx,by-5,bx,by,5);
        }

        void Flight(HudSample s,bool simple,bool takeoff)
        {
            if(!s.Ground&&s.Velocity.z>1){
                float x=Marker.x,y=Marker.y;
                Ring(x,y,10,Limited);
                for(int hand=-1;hand<=1;hand+=2){
                    Line(x+hand*8,y-6,x+hand*15,y-10);
                    Line(x+hand*15,y-10,x+hand*28,y-10);
                }
                if(s.Command||s.ManualCue&&Director){
                    float err=Mathf.Clamp((s.SelSpeed-s.GroundSpeed)*1.2f,-43,43);
                    Line(x-19,y,x-19,y+err,3);
                    if(Director&&s.Radio>50){
                        float lateral=Mathf.Clamp((s.TargetBank-s.Bank)*1.06f,-47,47);
                        float vertical=Mathf.Clamp((s.TargetPath-s.Pitch)*17.453f,-106,106);
                        Ring(Mathf.Clamp(lateral*cos-vertical*sin,-140,140),Mathf.Clamp(lateral*sin+vertical*cos,-118,118),5.4f);
                    }
                }
                float trend=y+Mathf.Clamp(Accel*5.5f,-30,30);
                Line(x-35,trend-4,x-29,trend);Line(x-29,trend,x-35,trend+4);
                if(s.Radio>=0&&s.Radio<2500)
                    Number(x,y-25,Mathf.RoundToInt(s.Radio),s.Radio<100?2:s.Radio<1000?3:4,11);
                if(s.Approach&&s.Radio>70&&s.Radio<2500){
                    float a=Mathf.Clamp((-3-s.Pitch)*Mathf.Deg2Rad,-1,1);
                    float glide=1000*Mathf.Tan(a);
                    for(int i=-6;i<6;i++)Att(i*22,glide,i*22+11,glide);
                    Label(-112,glide*cos-112*sin-11,"-",9);
                    Number(-100,glide*cos-100*sin-11,3,1,9);
                }
            }
            if(takeoff&&s.GroundSpeed>=65){
                float y=(10-s.Pitch)*17.45f;
                for(int i=-4;i<4;i++)Att(i*20,y,i*20+13,y);
            }
            if(s.Ground&&!takeoff&&s.GroundSpeed>20&&Accel<-.2f){
                Label(0,-83,"DECEL");
                Line(-60,-103,60,-103);
                for(int i=0;i<5;i++)Line(30*i-60,-99,30*i-60,-108);
                float mark=Mathf.Clamp(-Accel/1.943844f,0,4)*30-60;
                Line(mark,-95,mark,-111,4);
            }
            if(s.Command||s.ManualCue&&Director){Label(0,173,s.ManualPower||!s.Command?"MAN     HDG    ALT":"SPD     HDG    ALT",11);Line(-33,165,-33,180);Line(31,165,31,180);Label(0,152,s.Command?"A/P":"F/D");}
            if(!s.Ground&&!simple){
                // Partial compass rose. The aircraft index remains fixed as
                // the true-heading card turns underneath it. No reversed bug
                // when a selected course lies outside the displayed sector.
                const float centre=-177f;
                for(int k=-9;k<=9;k++){
                    int tick=Mathf.RoundToInt(s.Heading/10)+k;
                    float angle=Mathf.DeltaAngle(s.Heading,tick*10);
                    if(Mathf.Abs(angle)>85)continue;
                    float a=angle*Mathf.Deg2Rad;
                    float radius=tick%3==0?42:46;
                    Line(Mathf.Sin(a)*51,Mathf.Cos(a)*51+centre,Mathf.Sin(a)*radius,Mathf.Cos(a)*radius+centre);
                    if(tick%3==0)Number(Mathf.Sin(a)*33,Mathf.Cos(a)*33+centre,Hdg(10*tick)/10,2,7.5f);
                }
                Line(-3,centre+58,0,centre+53);Line(0,centre+53,3,centre+58);
                Line(3,centre+58,-3,centre+58);
                Line(0,centre+9,0,centre-9);Line(-8,centre+1,8,centre+1);Line(-3,centre-7,3,centre-7);
                if(s.Command||s.ManualCue&&Director){
                    Label(-108,centre,"SEL HDG",8);Number(-69,centre,Hdg(s.SelHdg),3,9);
                    float delta=Mathf.DeltaAngle(s.Heading,s.SelHdg)*Mathf.Deg2Rad;
                    if(Mathf.Abs(delta)<=85*Mathf.Deg2Rad){
                        float x=Mathf.Sin(delta),y=Mathf.Cos(delta);
                        void Bug(float u,float v,float p,float q)=>Line(u*y+v*x,centre+v*y-u*x,p*y+q*x,centre+q*y-p*x,2);
                        Bug(-6,50,-6,55);Bug(-6,55,-2,55);Bug(-2,55,0,52);
                        Bug(0,52,2,55);Bug(2,55,6,55);Bug(6,55,6,50);
                    }
                }
            }
            Number(0,104,Hdg(s.Heading),3,10);
            if(!string.IsNullOrEmpty(s.Alert)&&s.Alert!="NORMAL"&&Time.unscaledTime%1<.72f){
                Label(0,73,s.Alert,13);Boxed(0,73,12+5*s.Alert.Length,11);
            }
        }

        internal void Draw(Vector3 position,HudSample s,float now,bool force)
        {
            var delta=position-Glass;
            if(Travel>0||Up||Mathf.Abs(delta.x)>.168f||Mathf.Abs(delta.y)>.139f||
               delta.z>-.225f||delta.z<-.88f){
                Renderer.enabled=false;LastSpeed=-1;return;
            }
            if(!force&&LastSpeed>=0&&now<Next&&(delta-eye).sqrMagnitude<.00000036f){
                Renderer.enabled=Mesh.vertexCount>0;
                return;
            }
            float dt=now-(Next-1f/30);
            if(LastSpeed>=0&&dt>.005f&&dt<.45f)
                Accel=Mathf.Lerp(Accel,(s.GroundSpeed-LastSpeed)/dt,1-Mathf.Exp(-dt*3));
            else Accel=0;
            LastSpeed=s.GroundSpeed;
            Next=now+1f/30;
            eye=delta;span=slope*eye.y-eye.z-.002f;
            points.Clear();indices.Clear();
            bool takeoff=s.Ground&&s.Throttle>.72f;
            bool simple=Declutter&&!takeoff;
            bool upset=s.Pitch< -20||s.Pitch>35||Mathf.Abs(s.Bank)>55;
            float limit=simple?210:132;
            Vector3 velocity=s.Velocity*(1000/Mathf.Max(1,s.Velocity.z));
            Marker=new Vector2(Mathf.Clamp(velocity.x,-limit,limit),Mathf.Clamp(velocity.y,-119,91));
            Limited=!s.Ground&&s.Velocity.z>1&&(Mathf.Abs(Marker.x-velocity.x)>.05f||Mathf.Abs(Marker.y-velocity.y)>.05f);
            Attitude(s,upset);
            if(!upset){
                Tapes(s,simple);
                Flight(s,simple,takeoff);
            }
            Mesh.Clear(false);
            Mesh.SetVertices(points);Mesh.SetTriangles(indices,0,true);
            float gain=(.19f+.091f*Bright)*(Manual?1:Mathf.Lerp(.54f,1.26f,s.Ambient));
            var lit=new Color(.12f,1,.518f,1)*gain;lit.a=1;
            Phosphor.color=lit;
            Renderer.enabled=points.Count>0;
        }
    }

    Projector789[] optics789;
    internal bool DirectorRequested789=>b777?station777!=null&&(station777.Fd[0]||station777.Fd[1]):optics789!=null&&(optics789[0].Director||optics789[1].Director);
    internal Vector2 Marker789(int seat)=>optics789[seat].Marker;
    internal bool Limit789(int seat)=>optics789[seat].Limited;
    internal bool Visible789(int seat)=>optics789[seat].Visible;

    internal void HideHud789()
    {
        if(optics789!=null)foreach(var hud in optics789)hud.Renderer.enabled=false;
    }
    internal void ToggleHud789(int seat)
    {
        if(optics789==null||(uint)seat>=2)return;
        var hud=optics789[seat];hud.Up=!hud.Up;
        if(hud.Up)hud.Renderer.enabled=false;
    }
    internal void AdjustHud789(Command action,int seat,int sign=1)
    {
        if(optics789==null||(uint)seat>=2)return;
        var hud=optics789[seat];
        if(action==Command.HudDim789)hud.Change(sign);
        if(action==Command.HudManual789){
            hud.Manual=!hud.Manual;
            hud.Wheel.localPosition+=Quaternion.Euler(-79,0,0)*Vector3.back*(hud.Manual?.014f:-.014f);
        }
        if(action==Command.HudSimple789)hud.Declutter=!hud.Declutter;
        if(action==Command.HudDirector789)hud.Director=!hud.Director;
        hud.Next=0;
    }
    internal void ShowHud789(Vector3 position,HudSample sample,float dt,bool force=false)
    {
        if(b777){
            if(station777!=null&&sample.Command&&!telemetry789.Command)station777.Fd[0]=station777.Fd[1]=true;
            telemetry789=sample;
            return;
        }
        if(optics789==null)return;
        if(sample.Command&&!telemetry789.Command)
            optics789[0].Director=optics789[1].Director=true;
        telemetry789=sample;
        for(int i=0;i<2;i++){
            if(optics789[i].Travel>0||optics789[i].Up)optics789[i].Move(dt);
            sample.Altitude=Baro789(i,telemetry789.Altitude);
            optics789[i].Draw(position,sample,Time.unscaledTime,force);
        }
    }
}
