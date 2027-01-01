using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int Panel77w=0x827264,Console77w=0x68584c,Shroud77w=0x3d3936;
    static readonly Vector3 Arm77w=V(0,.746f,-.159f);
    readonly Transform[] columns77w=new Transform[2];
    Transform throttle77w,gearSelector77w,spoilerArm77w;

    void FlightDeck77w()
    {
        var deck=Begin("777 flight deck",cabin,Vector3.zero);
        deck.localPosition=DeckOffset;
        cockpitFinish=flightDeckFinish=true;
        float z=Boeing777Seats.PilotZ;
        Box(0x414951,V(0,Boeing777.Floor-.022f,33.106f),V(3.61f,.063f,2.46f));
        for(int side=-1;side<=1;side+=2){
            for(int pane=0;pane<3;pane++){
                int k=pane;
                float start=glazing77w[k,0],end=glazing77w[k+1,0];
                Vector3 Liner(float u,float v,bool above)
                {
                    float edge=Mathf.Lerp(glazing77w[k,above?2:1],glazing77w[k+1,above?2:1],u);
                    if(k==0)return GlazingPoint77w(side,k,u,above?Mathf.Lerp(edge,1.625f,v):Mathf.Lerp(.37f,edge,v),.105f);
                    float station=Mathf.Lerp(start,end,u);
                    return Skin77w(side,station,above?Mathf.Lerp(edge,Profile77w(station,4)-.03f,v):
                        Mathf.Lerp(Boeing777.Floor,edge,v),.125f);
                }
                Grid(0xafa393,16,12,(u,v)=>Liner(u,v,false),side>0);
                Grid(0x756f66,16,10,(u,v)=>Liner(u,v,true),side>0);
                var bottom=Liner(1,1,false);
                var top=Liner(1,0,true);
                Rod(0x7e756b,bottom,top,.037f,17);
                Rod(Shroud77w,bottom+V(-side*.032f,.013f,0),top+V(-side*.032f,-.014f,0),.018f,13);
                for(int i=0;i<4;i++){
                    var p=Liner((i+.5f)/4,.06f,true);
                    Rod(0xb1a491,p,p+V(-side*.012f,0,0),.01f,10);
                }
            }
            Grid(0x756f66,21,12,(u,v)=>{
                float station=Mathf.Lerp(GlazingCenter77w(1.625f),glazing77w[1,0],u);
                return Skin77w(side,station,Mathf.Lerp(1.625f,Profile77w(station,4),Mathf.Sin(v*Mathf.PI*.5f)),.105f);
            },side>0);
            CastPanel(0x857e71,V(side*1.521f,-.067f,33.206f),V(.411f,.713f,1.88f),Quaternion.Euler(0,side*9,0),.061f);
            CastPanel(0x5d544b,V(side*1.544f,.31f,33.068f),V(.326f,.062f,1.415f),Quaternion.Euler(0,side*8,0),.024f);
            for(int i=0;i<6;i++){
                var p=V(side*1.512f,.356f,32.561f+.168f*i);
                CastPanel(0x4b443d,p,V(.167f,.027f,.107f),Quaternion.identity,.011f);
                Rod(Al,p,p+V(0,.042f,.014f),.011f,13);
                Box(0xab9b89,p+V(0,.049f,.015f),V(.033f,.019f,.036f));
            }
        }
        LowerLiners777();
        var centerLow=GlazingPoint77w(1,0,0,glazing77w[0,1],.105f);
        var centerTop=GlazingPoint77w(1,0,0,glazing77w[0,2],.105f);
        // Bridge the triangular joins between the upper window liner and
        // the crown. Both variants use the same nose stations before offset.
        Grid(0x756f66,32,40,(u,v)=>{
            float zc=Mathf.Lerp(32.012f,34.375f-.29f*Mathf.Pow(2*u-1,2),v);
            float s=Boeing777.Station(zc),mid=Profile77w(s,2);
            float x=(u-.5f)*1.448f,t=x/(Profile77w(s,1)-.081f);
            float y=mid+(Profile77w(s,4)-mid-.081f)*Mathf.Sqrt(1-t*t);
            return V(x,y,zc);
        });
        Post777(centerLow,centerTop);
        Rod(0x8e8174,centerLow-Vector3.forward*.025f,centerTop-Vector3.forward*.025f,.047f,20);
        CastPanel(Panel77w,V(0,.403f,34.051f),V(3.178f,.829f,.261f),Quaternion.Euler(-5,0,0),.072f);
        CastPanel(0x544d45,V(0,.015f,34.224f),V(2.87f,.99f,.16f),Quaternion.identity,.064f);
        for(int side=-1;side<=1;side+=2)
            Grid(Shroud77w,32,13,(u,v)=>V(side*1.606f*u,1.003f-.135f*u*u+.052f*v,33.762f+.444f*v-.126f*u*u),side<0);
        CastPanel(Shroud77w,V(0,.905f,33.786f),V(2.499f,.210f,.184f),Quaternion.identity,.029f);
        void ScreenFrame(Vector3 point,float w,float h,Quaternion tilt)
        {
            bool standby=w<.12f;
            CastPanel(0x51483f,point+tilt*V(0,0,.031f),V(w+(standby?.017f:.070f),h+.065f,.068f),tilt,.028f);
            CastPanel(0x272c32,point+tilt*V(0,0,.012f),V(w+(standby?.012f:.036f),h+.034f,.031f),tilt,.016f);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                var q=point+tilt*V(i*(w*.5f+(standby?-.012f:.024f)),j*(h*.5f+.020f),-.009f);
                Fastener(q,.0063f,tilt.eulerAngles.x);
            }
        }
        foreach(int side in new[]{-1,1}){
            ScreenFrame(V(side*1.087f,.478f,33.883f),.412f,.329f,Quaternion.identity);
            ScreenFrame(V(side*.581f,.478f,33.883f),.412f,.329f,Quaternion.identity);
        }
        ScreenFrame(V(0,.478f,33.883f),.501f,.329f,Quaternion.identity);
        ScreenFrame(V(0,.314f,33.561f),.246f,.211f,Quaternion.Euler(60,0,0));
        ScreenFrame(V(-.304f,.487f,33.862f),.100f,.091f,Quaternion.identity);
        Panel777();
        Pedestal777();

        Overhead777(deck);
        Flush();

        for(int s=-1;s<=1;s+=2){
            var chair=Begin("777 pilot chair "+s,deck,Vector3.zero);
            CrewChair(s);
            Flush();
            chair.localPosition=V(.173f*s,-.039f,z-17.52f);
            var axis=V(s*.704f,-.467f,z+.479f);
            columns77w[s<0?0:1]=Begin("777 control column "+s,deck,axis);
            var grip=axis+Arm77w;
            Rod(Shroud77w,axis,grip,.052f,22);
            var wheel=TwinWheel(s,deck,grip,"777");
            for(int hand=-1;hand<=1;hand+=2)FlightGrip(wheel,grip+V(hand*.178f,.079f,-.009f),V(.058f,.089f,.055f),s);
            Ball(0x3b4248,grip,V(.108f,.076f,.067f),21);
            for(int k=-1;k<=1;k+=2){
                var elbow=grip+V(.164f*k,.041f,-.001f);
                var tip=elbow+V(.035f*k,.109f,.027f);
                Rod(Shroud77w,grip,elbow,.038f,16);
                Rod(0x33383c,elbow,tip,.037f,16);
                Ball(0x444548,tip,V(.035f,.063f,.039f),21);
            }
            RedPlunger(wheel,grip+V(s*.188f,.139f,-.021f),Vector3.back,.013f,Command.Disconnect,"Autopilot disconnect",0);
            ColumnPlate(grip,.068f,.145f);
            Begin("777 toe brakes "+s,deck,Vector3.zero);
            for(int f=-1;f<=1;f+=2){
                var pedal=V(s*.709f+f*.152f,-.318f,33.929f);
                CastPanel(0x68747c,pedal,V(.167f,.251f,.041f),Quaternion.Euler(19,0,0),.014f);
                for(int j=0;j<6;j++)Box(0x90979b,pedal+Quaternion.Euler(19,0,0)*V(0,.092f-.036f*j,-.032f),V(.145f,.010f,.023f),Quaternion.Euler(19,0,0));
            }
        }
        var pivot=V(0,.284f,33.117f);
        throttle77w=Begin("777 thrust quadrant",deck,pivot);
        for(int s=-1;s<=1;s+=2){
            var handle=pivot+V(s*.071f,.187f,-.041f);
            ThrottleGrip(throttle77w,handle,V(.123f,.064f,.114f));
            RedPlunger(throttle77w,handle+V(s*.066f,0,0),V(s,0,0),.012f,Command.Mode777,"Autothrust disconnect",12);
            Rod(Al,pivot+V(s*.070f,0,0),handle,.021f,17);
            CastPanel(0xddd6be,handle,V(.123f,.064f,.114f),Quaternion.Euler(0,s*4,0),.018f);
            Rod(Steel,handle+V(0,.031f,.037f),handle+V(0,.087f,.017f),.011f,15);
            CastPanel(0x25282b,handle+V(0,.085f,.014f),V(.095f,.028f,.035f),Quaternion.identity,.009f);
            Rod(0x393c41,pivot+V(s*.068f,0,0),handle-V(0,.030f,0),.028f,22);
        }
        var brakePivot=V(-.237f,.272f,33.122f);
        spoilerArm77w=Begin("777 speedbrake lever",deck,brakePivot);
        Rod(Al,brakePivot,brakePivot+V(-.029f,.168f,-.061f),.014f,16);
        Box(0x75716b,brakePivot+V(-.03f,.173f,-.06f),V(.094f,.045f,.058f));
        Hot(Command.Spoilers,"Speed brake",brakePivot+V(-.03f,.172f,-.059f),V(.091f,.064f,.081f),spoilerArm77w);
        var gear=V(.329f,.337f,33.858f);
        gearSelector77w=Begin("777 gear selector",deck,gear);
        Rod(Al,gear,gear+V(0,-.038f,-.134f),.017f,17);
        Rod(0xc7c1b6,gear+V(-.045f,-.038f,-.134f),gear+V(.045f,-.038f,-.134f),.036f,20);
        Hot(Command.Gear,"Landing gear",gear+V(0,-.038f,-.137f),V(.112f,.093f,.086f),gearSelector77w);
        Begin("777 flap controls",deck,Vector3.zero);
        Keycap388(V(.245f,.286f,33.164f),.091f,.048f,"FLAP",Command.FlapDown,0,90);
        Keycap388(V(.245f,.286f,33.028f),.083f,.044f,"UP",Command.FlapUp,0,90);
        AssembleConsole(deck);
        cockpitFinish=flightDeckFinish=false;
        AddScreens(deck);
    }

    void Maps77w(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int side=-1;side<=1;side+=2){
            screen(V(side*1.087f,.478f,33.858f),.403f,.318f,side<0?0:960,0,320,240,0);
            screen(V(side*.581f,.478f,33.858f),.403f,.318f,side<0?640:1280,0,320,240,0);
        }
        screen(V(0,.478f,33.858f),.488f,.318f,1248,308,350,233,0);
        screen(compass777,.085f,.041f,790,458,122,57,0);
        screen(V(0,.327f,33.554f),.239f,.204f,320,0,160,200,60);
        screen(V(-.304f,.487f,33.837f),.092f,.080f,96,72,128,123,0);
        ScreenMap777(screen);
    }

    void LowerLiners777()
    {
        // Extend the under-window lining forward and down around the toe
        // brakes. The outer margin follows the nose cross sections.
        for(int side=-1;side<=1;side+=2){
            Vector3 Rim(float u,float y){
                float station=Mathf.Lerp(5.02f,2.38f,u);
                return Skin77w(side,station,y,.094f);
            }
            Grid(0x645c54,41,16,(u,v)=>Rim(u,Mathf.Lerp(Boeing777.Floor-.009f,.510f,v)),side<0);
            Grid(0x393c40,41,12,(u,v)=>{
                float f=Boeing777.Floor-.006f;
                var p=Rim(u,f);
                p.x*=v;
                return p;
            },side<0);
            Grid(0x49433f,24,15,(u,v)=>{
                float y=Mathf.Lerp(Boeing777.Floor-.006f,.476f,v);
                var p=Rim(1,y);
                p.x*=u;
                return p;
            },side>0);
            // The stepped shoulder covers the open return between the
            // instrument mask, sun shield and the side ledge.
            CastPanel(Panel77w,V(side*1.517f,.411f,33.994f),V(.390f,.675f,.267f),
                Quaternion.Euler(0,side*9,0),.042f);
            CastPanel(Shroud77w,V(side*1.430f,.735f,33.877f),V(.389f,.108f,.412f),
                Quaternion.Euler(-4,side*9,side*-12),.046f);
            CastPanel(Console77w,V(side*1.425f,.467f,33.841f),V(.139f,.319f,.076f),
                Quaternion.Euler(0,side*9,0),.012f);
            var n=Quaternion.Euler(0,side*9,0);
            for(int k=0;k<2;k++){
                var p=V(side*1.418f,.536f-k*.128f,33.795f);
                Rod(Bakelite,p,p+n*Vector3.back*.011f,.045f,27);
                for(int j=-4;j<=4;j++){
                    float w=.073f-.007f*Mathf.Abs(j);
                    Box(0x767368,p+n*V(0,.008f*j,-.013f),V(w,.0028f,.003f),n);
                }
            }
            var pos=V(side*.714f,-.045f,34.111f);
            CastPanel(Panel77w,pos,V(.664f,.469f,.122f),Quaternion.Euler(12,0,0),.045f);
            CastPanel(0x242627,pos+V(0,-.027f,-.073f),V(.564f,.331f,.058f),Quaternion.Euler(12,0,0),.024f);
            for(int j=-1;j<=1;j+=2){
                var p=V(side*.714f+j*.146f,-.253f,33.934f);
                Rod(Steel,p+V(0,.129f,.101f),p,.022f,15);
                Rod(Bakelite,p+V(-.078f,.118f,.084f),p+V(.078f,.118f,.084f),.026f,17);
            }
            for(int i=0;i<20;i++){
                Box(0x1a2023,V(side*.704f+(i-9.5f)*.034f,Boeing777.Floor+.013f,33.665f),
                    V(.022f,.008f,.589f));
            }
        }
    }

    void PoseDeck77w(float pitch,float roll,float gear,float brake)
    {
        MoveOverhead777();
        TwinColumnPose(columns77w,Arm77w,-11*pitch,-75*roll);
        if(throttle77w)throttle77w.localRotation=Quaternion.Euler(32*leverThrust,0,0);
        if(gearSelector77w)gearSelector77w.localRotation=Quaternion.Euler(Mathf.Lerp(-36,37,gear),0,0);
        if(spoilerArm77w)spoilerArm77w.localRotation=Quaternion.Euler(-41*brake,0,0);
    }
}
