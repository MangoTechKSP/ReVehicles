using UnityEngine;

internal sealed partial class Jet
{
    // Dimensions in the flight-deck frame. The face, welt and belts share
    // one surface definition so seams follow the lumbar and thigh contours.
    struct SeatCut
    {
        internal Vector3 centre;
        internal Quaternion frame;
        internal float w,h,depth,corner;
        internal bool back,head,bus;

        internal Vector3 Point(float u,float v,float lift=0)
        {
            float x=u*w,y=v*h;
            float a=Mathf.Max(0,Mathf.Abs(x)-w+corner);
            float b=Mathf.Max(0,Mathf.Abs(y)-h+corner);
            float bend=corner/(corner+.414214f*a*b/corner);
            x-=Mathf.Sign(x)*a*(1-bend);
            y-=Mathf.Sign(y)*b*(1-bend);
            float ax=Mathf.Abs(u);
            float edge=1-Mathf.Pow(ax,8),end=1-Mathf.Pow(Mathf.Abs(v),8);
            float bulge=.012f*edge*end;
            if(!head){
                float channel=(ax-.70f)*15;
                float bolster=Mathf.Exp(-55*(ax-.845f)*(ax-.845f));
                float seam=Mathf.Exp(-channel*channel);
                bulge+=end*((bus?.015f:.011f)*bolster-.005f*seam);
                if(back){
                    x*=1-(bus?.105f:.074f)*Mathf.Max(0,v)-.04f*v*v;
                    bulge+=.022f*Mathf.Exp(-11*(v+.50f)*(v+.50f))*edge*end;
                }else{
                    bulge-=.015f*edge*end*Mathf.Exp(-4*(v-.21f)*(v-.21f));
                    // Clearance around the 737 column at the front of the pan.
                    if(!bus)y+=.061f*Mathf.Exp(-14*u*u)*Mathf.Pow(Mathf.Max(0,-v),4);
                }
                bulge+=.0014f*Mathf.Sin(23*v+5*u)*Mathf.Pow(ax,4)*end;
            }
            return centre+frame*V(x,y,depth+bulge+lift);
        }
    }

    void TailoredPad(SeatCut pad)
    {
        int start=vertices.Count;
        int nx=pad.head?16:28,ny=pad.head?10:24;
        Grid(PilotPad,nx,ny,(u,v)=>pad.Point(2*u-1,2*v-1));
        CutCloth(start,pad.centre,pad.frame,1,nx,pad.head?2:pad.back?0:1);
        int welt=neo?0x203952:0x666569;
        // Front to rear along each edge. Roll the cover over its cord
        // before the leather skirt meets the rigid seat shell.
        for(int side=0;side<4;side++){
            Vector3 Edge(float t,float r){
                float u=side==0?2*t-1:side==1?1:side==2?1-2*t:-1;
                float v=side==0?-1:side==1?2*t-1:side==2?1:1-2*t;
                float angle=r*Mathf.PI;
                var p=pad.Point(u,v);
                var local=Quaternion.Inverse(pad.frame)*(p-pad.centre);
                float roll=.012f*Mathf.Sin(angle);
                return p+pad.frame*V(local.x*roll/pad.w,local.y*roll/pad.h,pad.depth*(Mathf.Cos(angle)-1));
            }
            int steps=side%2==0?nx:ny;
            start=vertices.Count;
            Grid(PilotHide,steps,6,Edge,true);
            var dir=pad.frame*(side%2==0?Vector3.right:Vector3.up);
            CutCloth(start,pad.centre,Quaternion.LookRotation(Vector3.Cross(dir,pad.frame*Vector3.back),pad.frame*Vector3.back),.098f);
            Grid(welt,steps,5,(t,r)=>{
                var p=Edge(t,.128f);
                var axis=(Edge(Mathf.Min(1,t+.004f),.128f)-Edge(Mathf.Max(0,t-.004f),.128f)).normalized;
                return p+.0021f*(Quaternion.AngleAxis(360*r,axis)*(pad.frame*Vector3.forward));
            },true);
        }
        Grid(welt,nx,ny,(u,v)=>{
            var local=Quaternion.Inverse(pad.frame)*(pad.Point(2*u-1,2*v-1)-pad.centre);
            return pad.centre+pad.frame*V(local.x,local.y,-pad.depth);
        },true);
        if(pad.head)return;
        for(int s=-1;s<=1;s+=2){
            // Two parallel lockstitch runs beside each sunken panel seam.
            for(int k=0;k<2;k++){
                float u=s*(.717f+k*.023f);
                int count=Mathf.RoundToInt(pad.h*2/.008f);
                for(int n=0;n<count;n++){
                    float v=-.935f+1.87f*n/count;
                    float v1=v+1.23f/count;
                    Panel(neo?0x98b0bf:0xddd3be,pad.Point(u-.0025f,v,.0014f),pad.Point(u+.0025f,v,.0014f),
                        pad.Point(u+.0025f,v1,.0014f),pad.Point(u-.0025f,v1,.0014f));
                }
            }
        }
    }

    void CrewChair(int s)
    {
        float x=s*(neo?.53f:.52f);
        PilotPlinth(x,s,neo);
        var tilt=Quaternion.Euler(neo?-7:-8,0,0);
        int body=neo?BusFrame:0x464b50;
        var pan=new SeatCut{centre=V(x,-.053f,17.397f),frame=Quaternion.Euler(-90,0,0),
            w=.214f,h=.225f,depth=.043f,corner=.045f,bus=neo};
        var back=new SeatCut{centre=V(x,.309f,17.184f),frame=tilt,
            w=.205f,h=.302f,depth=.048f,corner=.051f,back=true,bus=neo};
        var head=new SeatCut{centre=V(x,.716f,17.159f),frame=tilt,
            w=neo?.145f:.157f,h=.089f,depth=.054f,corner=.043f,head=true,bus=neo};
        var shell=V(x,.309f,17.11f);
        Upholstery(body,shell,tilt,.449f,.697f,.072f,.065f,0,.103f);
        // Each guide terminates inside a saddle on the rear of the head
        // restraint. A straight post alone stops short of the inclined pad.
        var bracket=head.centre+tilt*V(0,.003f,-.060f);
        CastPanel(body,bracket,V(.213f,.053f,.023f),tilt,.007f);
        for(int j=-1;j<=1;j+=2){
            var pin=V(x+j*.076f,.564f,17.086f);
            var socket=bracket+tilt*V(j*.076f,0,-.005f);
            Rod(Steel,pin,socket,.009f,16);
            Rod(Rubber,pin+V(0,.076f,0),pin+V(0,.104f,0),.014f,16);
            Rod(Trim,socket-tilt*V(0,.028f,0),socket+tilt*V(0,.014f,0),.013f,12);
            var nut=bracket+tilt*V(j*.046f,0,-.011f);
            Rod(Al,nut,nut-tilt*V(0,0,.003f),.0065f,14);
            Box(Guard,nut-tilt*V(0,0,.0033f),V(.008f,.0015f,.001f),tilt);
        }
        TailoredPad(pan);TailoredPad(back);TailoredPad(head);
        // Moulded rear shroud, inspection hatch, adjustment dial and pocket.
        Vector3 Rear(float u,float v,float z)=>shell+tilt*V(u,v,z);
        Upholstery(body,Rear(0,.08f,-.037f),tilt,.342f,.352f,.025f,.04f,0,.09f);
        for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
            var bolt=Rear(.124f*j,.08f+.146f*k,-.049f);
            Rod(Steel,bolt,bolt-tilt*V(0,0,.003f),.005f,8);
        }
        for(int i=0;i<6;i++)Box(Guard,Rear(0,.145f+i*.011f,-.050f),V(.137f,.004f,.002f),tilt);
        int start=vertices.Count;
        Upholstery(PilotHide,Rear(0,-.086f,-.053f),tilt,.344f,.193f,.037f,.022f,0);
        CutCloth(start,shell,tilt,.098f);
        Rod(Guard,Rear(-.17f,.003f,-.070f),Rear(.17f,.003f,-.070f),.004f,8);
        var adjust=Rear(.128f*s,.086f,-.044f);
        Rod(Guard,adjust,adjust-tilt*V(0,0,.028f),.025f,20);
        Rod(Trim,adjust-tilt*V(0,0,.028f),adjust-tilt*V(0,0,.03f),.019f,20);
        Box(Bakelite,adjust-tilt*V(0,0,.031f),V(.004f,.032f,.003f),tilt);
        for(int a=-1;a<=1;a+=2){
            var arm=V(x+a*(neo&&a==s?.234f:.247f),.208f,17.215f);
            bool raised=a==-s&&JetModel.RaisedArm(type);
            var fold=Quaternion.Euler(raised?-78:0,0,0);
            Box(Steel,arm-V(0,.112f,0),V(.03f,.242f,.054f));
            Box(body,arm+fold*V(0,0,.155f),V(.055f,.048f,.336f),fold);
            var frame=fold*Quaternion.Euler(-90,0,0);
            var c=arm+fold*V(0,.034f,.155f);
            start=vertices.Count;
            Upholstery(PilotHide,c,frame,.063f,.337f,.036f,.024f,.003f);
            CutCloth(start,c,frame,.098f);
            Rod(Trim,arm-V(.031f,0,0),arm+V(.031f,0,0),.024f,16);
            Rod(Guard,arm+V(.031f*a,0,0),arm+V(.034f*a,0,0),.017f,14);
            Rod(Steel,arm+V(.034f*a,0,0),arm+V(.036f*a,0,0),.007f,8);
            CrewHarness(back,pan,a);
        }
    }
}
