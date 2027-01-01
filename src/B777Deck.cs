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
        var centerLow=GlazingPoint77w(1,0,0,glazing77w[0,1],.105f);
        var centerTop=GlazingPoint77w(1,0,0,glazing77w[0,2],.105f);
        Rod(0x8e8174,centerLow-Vector3.forward*.025f,centerTop-Vector3.forward*.025f,.047f,20);
        CastPanel(Panel77w,V(0,.403f,34.051f),V(3.178f,.829f,.261f),Quaternion.Euler(-5,0,0),.072f);
        CastPanel(0x544d45,V(0,.015f,34.224f),V(2.87f,.99f,.16f),Quaternion.identity,.064f);
        for(int side=-1;side<=1;side+=2)
            Grid(Shroud77w,32,13,(u,v)=>V(side*1.606f*u,.888f-.185f*u*u+.052f*v,33.762f+.444f*v-.126f*u*u),side<0);
        CastPanel(Shroud77w,V(0,.802f,33.786f),V(2.499f,.131f,.184f),Quaternion.identity,.044f);

        void ScreenFrame(Vector3 point,float w,float h,Quaternion tilt)
        {
            CastPanel(0x51483f,point+tilt*V(0,0,.031f),V(w+.080f,h+.065f,.068f),tilt,.028f);
            CastPanel(0x272c32,point+tilt*V(0,0,.012f),V(w+.036f,h+.034f,.031f),tilt,.016f);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                var q=point+tilt*V(i*(w*.5f+.027f),j*(h*.5f+.020f),-.009f);
                Rod(Al,q,q-tilt*V(0,0,.005f),.0056f,11);
            }
        }
        foreach(int side in new[]{-1,1}){
            ScreenFrame(V(side*1.087f,.478f,33.883f),.412f,.329f,Quaternion.identity);
            ScreenFrame(V(side*.581f,.478f,33.883f),.412f,.329f,Quaternion.identity);
        }
        ScreenFrame(V(0,.478f,33.883f),.501f,.329f,Quaternion.identity);
        ScreenFrame(V(0,.103f,33.627f),.406f,.222f,Quaternion.Euler(31,0,0));
        ScreenFrame(V(-.304f,.487f,33.862f),.100f,.091f,Quaternion.identity);
        for(int i=0;i<3;i++){
            float x=(i-1)*.337f;
            var p=V(x,.788f,33.654f);
            Dial(p.x,p.y,p.z,.032f,0xc0b5a6);
            string label=i==0?"IAS":i==1?"HDG":"ALT";
            Legend(label,p+V(0,.069f,-.027f),.0115f,Letter);
            Hot(i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,label,
                p+Vector3.back*.020f,V(.082f,.078f,.055f));
        }
        foreach(int s in new[]{-1,1}){
            Push757(V(s*.688f,.785f,33.654f),V(.103f,.044f,.04f),0x52695d,"AP",Command.AP);
            Push757(V(s*.854f,.785f,33.654f),V(.104f,.047f,.04f),0x77665e,"DISENG",Command.Disconnect);
            for(int i=0;i<5;i++){
                var p=V(s*(1.07f+.080f*(i%2)),.793f-.039f*(i/2),33.663f);
                CastPanel(0x60574e,p,V(.064f,.027f,.037f),Quaternion.identity,.009f);
            }
        }
        Push757(V(.322f,.575f,33.872f),V(.069f,.041f,.047f),0x705e53,"STAT",Command.Panel);
        Push757(V(.320f,.491f,33.871f),V(.068f,.041f,.047f),0x6f6557,"LIGHT",Command.Lights);
        Push757(V(.323f,.414f,33.872f),V(.068f,.041f,.047f),0x736251,"NAV",Command.Navigation);

        CastPanel(Console77w,V(0,-.107f,32.974f),V(.691f,.725f,1.695f),Quaternion.identity,.048f);
        CastPanel(0x8d7f6d,V(0,.223f,33.407f),V(.635f,.163f,.681f),Quaternion.Euler(19,0,0),.035f);
        for(int side=-1;side<=1;side+=2){
            var keybed=V(side*.166f,.266f,33.332f);
            var q=Quaternion.Euler(22,0,0);
            CastPanel(0x625a50,keybed,V(.271f,.058f,.425f),q,.016f);
            Box(0x1d282a,keybed+q*V(0,.031f,.104f),V(.209f,.007f,.123f),q);
            for(int r=0;r<5;r++)for(int k=0;k<5;k++)
                Box(0x89847a,keybed+q*V((k-2)*.041f,.037f,.011f-r*.033f),V(.030f,.014f,.024f),q);
            for(int r=0;r<4;r++)for(int edge=-1;edge<=1;edge+=2)
                Box(0x8e8373,keybed+q*V(edge*.122f,.037f,.058f+.038f*r),V(.023f,.011f,.015f),q);
            Push757(V(side*.125f,.298f,32.928f),V(.104f,.043f,.056f),0x7a6c5a,side<0?"FUEL L":"FUEL R",
                side<0?Command.Fuel757L:Command.Fuel757R);
            Push757(V(side*.189f,.216f,32.623f),V(.088f,.035f,.067f),0x6b7374,side<0?"VHF -":"VHF +",
                side<0?Command.RadioDown:Command.RadioUp);
        }
        Push757(V(0,.208f,32.621f),V(.112f,.039f,.091f),0x637779,"ATC SEND",Command.Send);
        Push757(V(0,.207f,32.426f),V(.106f,.046f,.058f),0x7b6551,"PARK",Command.Brake);
        Push757(V(0,.208f,32.264f),V(.103f,.043f,.064f),0x826654,"ENGINE",Command.Engine);
        CastPanel(Console77w,V(0,1.741f,33.253f),V(.923f,.140f,1.42f),Quaternion.Euler(11,0,0),.046f);
        for(int i=0;i<8;i++)for(int j=-1;j<=1;j++){
            var p=V(j*.257f,1.629f-.018f*i,32.656f+.162f*i);
            CastPanel(0x544d45,p,V(.216f,.029f,.138f),Quaternion.Euler(11,0,0),.009f);
            for(int k=-1;k<=1;k+=2){
                Rod(Al,p+V(k*.055f,-.01f,0),p+V(k*.061f,-.067f,-.017f),.009f,11);
                Box(0xc6bcb0,p+V(k*.063f,-.067f,-.017f),V(.022f,.021f,.026f));
            }
        }
        Push757(V(-.257f,1.523f,32.643f),V(.118f,.05f,.064f),0x756356,"BEACON",Command.Beacon);
        Push757(V(.255f,1.524f,32.641f),V(.118f,.047f,.064f),0x736459,"STROBE",Command.Strobe757);
        Push757(V(-.252f,1.502f,32.824f),V(.107f,.048f,.055f),0x716353,"LAND",Command.Landing);
        Push757(V(.257f,1.504f,32.821f),V(.121f,.049f,.067f),0x796553,"TAXI",Command.Taxi);
        Push757(V(.257f,1.487f,32.983f),V(.114f,.047f,.067f),0x6c634f,"WING",Command.Inspect757);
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
            Ball(0x3b4248,grip,V(.108f,.076f,.067f),21);
            for(int k=-1;k<=1;k+=2){
                var elbow=grip+V(.164f*k,.041f,-.001f);
                var tip=elbow+V(.035f*k,.109f,.027f);
                Rod(Shroud77w,grip,elbow,.038f,16);
                Rod(0x33383c,elbow,tip,.037f,16);
                Ball(0x444548,tip,V(.035f,.063f,.039f),21);
            }
            Hot(Command.Disconnect,"Autopilot disconnect",grip+V(s*.188f,.139f,-.038f),V(.058f,.065f,.053f),wheel);
            ColumnPlate(grip,.068f,.145f);
            Ball(0x973733,grip+V(s*.188f,.139f,-.034f),V(.014f,.013f,.016f),16);
            Begin("777 toe brakes "+s,deck,Vector3.zero);
            for(int f=-1;f<=1;f+=2){
                var pedal=V(s*.709f+f*.152f,-.334f,34.235f);
                CastPanel(0x68747c,pedal,V(.167f,.251f,.041f),Quaternion.Euler(19,0,0),.014f);
                for(int j=0;j<6;j++)Box(0x90979b,pedal+Quaternion.Euler(19,0,0)*V(0,.092f-.036f*j,-.032f),V(.145f,.010f,.023f),Quaternion.Euler(19,0,0));
            }
        }
        var pivot=V(0,.241f,33.634f);
        throttle77w=Begin("777 thrust quadrant",deck,pivot);
        for(int s=-1;s<=1;s+=2){
            var handle=pivot+V(s*.071f,.187f,-.041f);
            Rod(Al,pivot+V(s*.070f,0,0),handle,.021f,17);
            CastPanel(0x57534d,handle,V(.123f,.064f,.114f),Quaternion.Euler(0,s*4,0),.018f);
            Rod(Steel,handle+V(0,.031f,.037f),handle+V(0,.087f,.017f),.011f,15);
        }
        var brakePivot=V(-.237f,.257f,33.599f);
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
        Push757(V(.254f,.335f,33.602f),V(.077f,.041f,.063f),0xc3bcae,"FLAP",Command.FlapDown);
        Push757(V(.256f,.322f,33.484f),V(.067f,.039f,.066f),0xa9a398,"UP",Command.FlapUp);
        Flush();
        cockpitFinish=flightDeckFinish=false;
        AddScreens(deck);
    }

    void Maps77w(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int side=-1;side<=1;side+=2){
            screen(V(side*1.087f,.478f,33.858f),.403f,.318f,side<0?0:960,0,320,240,0);
            screen(V(side*.581f,.478f,33.858f),.403f,.318f,640,0,320,240,0);
        }
        screen(V(0,.478f,33.858f),.488f,.318f,492,6,145,194,0);
        screen(V(0,.111f,33.605f),.390f,.211f,326,6,145,194,31);
        screen(V(-.304f,.487f,33.837f),.092f,.080f,96,72,128,123,0);
        for(int i=0;i<3;i++)screen(V((i-1)*.337f,.833f,33.632f),.089f,.019f,84*(i+1),243,84,30,0);
    }

    void PoseDeck77w(float pitch,float roll,float gear,float brake)
    {
        TwinColumnPose(columns77w,Arm77w,-11*pitch,-75*roll);
        if(throttle77w)throttle77w.localRotation=Quaternion.Euler(32*leverThrust,0,0);
        if(gearSelector77w)gearSelector77w.localRotation=Quaternion.Euler(Mathf.Lerp(-36,37,gear),0,0);
        if(spoilerArm77w)spoilerArm77w.localRotation=Quaternion.Euler(-41*brake,0,0);
    }
}
