using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int Panel763=0x827161,Console763=0x69594d,Brow763=0x403835;
    readonly Transform[] controls763=new Transform[2];
    Transform throttle763,gearLever763,brakeLever763;

    void Deck763()
    {
        int firstSwitch=switches.Count;
        var deck=Begin("767 flight deck",cabin,Vector3.zero);
        Vector3 shift=short767?Vector3.back*Boeing767Short.ForePlug:Vector3.zero;
        deck.localPosition=shift;
        cockpitFinish=true;
        Box(0x414b50,V(0,-.474f,24.657f),V(2.63f,.047f,2.132f));
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<3;i++){
                int pane=i;
                float start=pane763[pane,0],end=pane763[pane+1,0];
                Vector3 TrimBand(float u,float v,bool upper)
                {
                    float d=Mathf.Lerp(start,end,u);
                    float edge=Mathf.Lerp(pane763[pane,upper?2:1],pane763[pane+1,upper?2:1],u);
                    float y=upper?Mathf.Lerp(edge,Profile763(d,4)-.121f,v):Mathf.Lerp(-.447f,edge,v);
                    return DeckSkin763(side,d,y,.182f);
                }
                Grid(0x817971,12,12,(u,v)=>TrimBand(u,v,false),side>0);
                Grid(0x9b8c79,12,9,(u,v)=>TrimBand(u,v,true),side>0);
            }
            Grid(0x817971,8,14,(u,v)=>DeckSkin763(side,Mathf.Lerp(3.64f,3.83f,u),Mathf.Lerp(-.447f,1.622f,v),.176f),side>0);
            CastPanel(0x7f786d,V(side*1.184f,-.052f,24.74f),V(.283f,.549f,1.404f),Quaternion.Euler(0,side*6,0),.044f);
            CastPanel(0x544e49,V(side*1.224f,.228f,24.589f),V(.203f,.045f,1.008f),Quaternion.Euler(0,side*5,0),.018f);
            for(int i=0;i<8;i++){
                var p=V(side*1.22f,.26f,24.194f+.096f*i);
                Box(0x43494d,p,V(.104f,.026f,.068f));
                Rod(Al,p,p+V(.006f*side,.029f,.016f),.008f,10);
                Box(0xa9a49e,p+V(.006f*side,.039f,.017f),V(.021f,.019f,.029f));
            }
            var sill=V(side*1.363f,.829f,24.8f);
            Rod(0x7f7972,sill+V(0,-.012f,-.415f),sill+V(-.165f*side,-.11f,.313f),.034f,16);
            Rod(0xc6bcae,sill+V(-.055f*side,.061f,-.153f),sill+V(-.111f*side,.055f,.187f),.017f,15);
            for(int j=0;j<3;j++){
                float z=24.052f+.119f*j;
                CastPanel(0x7f7972,V(side*1.281f,.414f,z),V(.084f,.229f,.065f),Quaternion.Euler(0,6*side,0),.023f);
            }
        }

        // Inner crown and thick insulated windshield surrounds.
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<3;i++){
                float d=2.47f+.56f*i;
                var low=DeckSkin763(side,d,.545f+.062f*i,.137f);
                var high=DeckSkin763(side,d,1.037f+.032f*i,.108f);
                var roof=high+V(-side*.096f,.082f,.005f);
                Rod(Brow763,low,high,.032f,14);
                Rod(0x867b69,low+V(-side*.032f,.021f,0),roof,.019f,12);
            }
            for(int i=0;i<4;i++){
                var fastener=DeckSkin763(side,2.43f+.277f*i,1.108f,.148f);
                Rod(0x7d7467,fastener,fastener+V(-side*.009f,-.007f,0),.012f,11);
            }
        }
        for(int side=-1;side<=1;side+=2){
            Vector3 Frame(float t)=>V(side*1.37f*t,1.299f-.188f*t*t,25.105f-.249f*t*t);
            Grid(0x8b7e6d,25,14,(u,v)=>{
                float a=Tau*v;
                return Frame(u)+V(0,.056f*Mathf.Cos(a),.034f*Mathf.Sin(a));
            },side>0);
            Grid(0xa49883,21,10,(u,v)=>Vector3.Lerp(
                Frame(u)+V(0,.048f,.012f),V(side*1.19f*u,1.733f-.115f*u*u,24.43f-.18f*u*u),v),side>0);
            Rod(0x938571,Frame(1),V(side*1.48f,.746f,24.805f),.045f,15);
            Rod(Brow763,V(0,.856f,25.52f),V(side*1.45f,.73f,24.805f),.041f,16);
        }
        Rod(0x968876,V(0,.853f,25.53f),V(0,1.307f,25.101f),.037f,18);
        CastPanel(0x4f4942,V(0,.074f,25.623f),V(2.49f,1.2f,.111f),Quaternion.identity,.08f);
        for(int side=-1;side<=1;side+=2){
            var wall=V(side*1.208f,.188f,25.371f);
            CastPanel(0x7c7064,wall,V(.264f,.438f,.419f),Quaternion.Euler(0,side*14,0),.042f);
            for(int j=0;j<3;j++){
                float h=.04f*j;
                Rod(0x65594f,wall+V(-side*.147f,h,-.183f),wall+V(-side*.147f,h,.14f),.010f,12);
            }
        }
        CastPanel(Panel763,V(0,.389f,25.421f),V(2.586f,.867f,.258f),Quaternion.Euler(-4,0,0),.066f);
        // Curved glare shield drops near the outboard trims to follow the
        // lower edge of the forward windscreens.
        for(int side=-1;side<=1;side+=2)
            Grid(Brow763,27,11,(u,v)=>{
                float x=side*1.306f*u;
                return V(x,.851f-.206f*u*u+.037f*v,25.014f+.414f*v-.157f*u*u);
            },side<0);
        CastPanel(Brow763,V(0,.776f,25.09f),V(1.837f,.123f,.138f),Quaternion.identity,.028f);
        for(int row=0;row<2;row++)for(int i=0;i<8;i++){
            float x=(i<4?-1:1)*(.715f+(i%4)*.157f);
            var p=V(x,.701f+.035f*row,25.151f);
            CastPanel(0x494138,p,V(.146f,.029f,.036f),Quaternion.identity,.006f);
            for(int j=-1;j<=1;j++)Box(j==0?0x8b8276:0x696053,p+V(j*.042f,0,-.021f),V(.024f,.018f,.011f));
        }
        for(int i=0;i<3;i++){
            var p=V((i-1)*.301f,.769f,24.995f);
            Dial(p.x,p.y,p.z,.027f,0xa7a399);
            string label=i==0?"IAS":i==1?"HDG":"ALT";
            Legend(label,p+V(0,.048f,-.006f),.018f,0xe8e3d4);
            Hot(i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,label,p+Vector3.back*.016f,V(.072f,.074f,.048f));
        }
        Push757(V(.529f,.772f,25.004f),V(.093f,.043f,.041f),0x638271,"CMD",Command.AP);
        Push757(V(-.528f,.773f,25.003f),V(.091f,.04f,.043f),0x665b55,"DISENG",Command.Disconnect);
        for(int s=-1;s<=1;s+=2){
            Bezel763(V(s*.711f,.567f,25.277f),.284f,.232f);
            Bezel763(V(s*.711f,.291f,25.257f),.284f,.234f);
            for(int i=0;i<2;i++){
                var p=V(s*.999f,.548f-i*.269f,25.259f);
                Rod(0x453f3b,p,p+Vector3.back*.036f,.086f,35);
                Rod(0x233038,p+Vector3.back*.036f,p+Vector3.back*.041f,.072f,32);
                for(int j=0;j<14;j++){
                    float a=Tau*j/14;
                    var l=V(Mathf.Sin(a),Mathf.Cos(a),0);
                    Rod(0xd8d6ca,p+l*.061f-Vector3.forward*.044f,p+l*.069f-Vector3.forward*.044f,.0019f,7);
                }
                Rod(0xdbd7c2,p+V(.039f,-.019f,-.047f),p+V(-.028f,.012f,-.047f),.0035f,9);
            }
            Push757(V(s*.938f,.718f,25.115f),V(.093f,.045f,.032f),0x9c7654,"CAUTION",Command.Panel);
        }
        Bezel763(V(0,.539f,25.291f),.322f,.212f);
        Bezel763(V(0,.268f,25.264f),.322f,.212f);
        Bezel763(V(-.322f,.596f,25.288f),.113f,.082f);
        Push757(V(-.324f,.424f,25.208f),V(.067f,.043f,.043f),0x747a7a,"NAV",Command.Navigation);
        Push757(V(.327f,.424f,25.206f),V(.068f,.043f,.044f),0x66767d,"LDG",Command.Landing);
        Push757(V(-.326f,.346f,25.206f),V(.067f,.038f,.043f),0x5d716d,"TAXI",Command.Taxi);
        Push757(V(.328f,.344f,25.203f),V(.067f,.039f,.043f),0x66757f,"CAB",Command.Lights);

        CastPanel(Console763,V(0,-.134f,24.347f),V(.499f,.615f,.885f),Quaternion.identity,.042f);
        CastPanel(0x736a61,V(0,.191f,24.708f),V(.446f,.138f,.514f),Quaternion.Euler(12,0,0),.034f);
        CastPanel(0x645b53,V(0,.146f,24.086f),V(.422f,.105f,.371f),Quaternion.identity,.018f);
        for(int s=-1;s<=1;s+=2){
            var hud=V(s*.133f,.172f,24.511f);
            var rotation=Quaternion.Euler(36,0,0);
            CastPanel(0x837a70,hud,V(.203f,.054f,.283f),rotation,.011f);
            Box(0x1a2429,hud+rotation*V(0,.032f,.061f),V(.165f,.01f,.097f),rotation);
            for(int j=0;j<4;j++){
                for(int k=0;k<5;k++)
                    Box(0x8f9185,hud+rotation*V((k-2)*.031f,.033f,-.016f-j*.023f),V(.023f,.016f,.017f),rotation);
                for(int hand=-1;hand<=1;hand+=2)
                    Box(0x61685f,hud+rotation*V(hand*.088f,.035f,.035f+.022f*j),V(.014f,.012f,.014f),rotation);
            }
            Push757(V(s*.107f,.212f,24.267f),V(.081f,.03f,.062f),0x7c6b58,s<0?"FUEL L":"FUEL R",s<0?Command.Fuel757L:Command.Fuel757R);
            Push757(V(s*.12f,.189f,24.104f),V(.084f,.032f,.066f),0x627178,s<0?"TUNE":"SEND",s<0?Command.RadioUp:Command.Send);
        }

        CastPanel(Console763,V(0,1.559f,24.608f),V(.681f,.129f,1.028f),Quaternion.Euler(12,0,0),.045f);
        for(int row=0;row<7;row++)for(int col=-1;col<=1;col++){
            float z=24.182f+.131f*row;
            var p=V(col*.166f,1.498f-.022f*row,z);
            CastPanel(0x4f514e,p,V(.142f,.021f,.115f),Quaternion.Euler(12,0,0),.009f);
            Rod(Al,p-V(.034f,.014f,0),p-V(.041f,.064f,.026f),.008f,11);
            Box(0xbbb7aa,p-V(.04f,.064f,.027f),V(.024f,.019f,.021f));
        }
        Push757(V(-.158f,1.450f,24.264f),V(.091f,.043f,.066f),0x655b54,"BEACON",Command.Beacon);
        Push757(V(.158f,1.451f,24.264f),V(.095f,.045f,.065f),0x665a54,"STROBE",Command.Strobe757);
        Push757(V(.160f,1.431f,24.408f),V(.092f,.043f,.066f),0x676365,"WING",Command.Inspect757);
        Flush();

        for(int s=-1;s<=1;s+=2){
            var chair=Begin("767 pilot seat "+s,deck,Vector3.zero);
            CrewChair(s);
            Flush();
            chair.localPosition=V(.087f*s,.036f,Boeing767Seats.PilotZ-17.52f);
            var pivot=V(s*.618f,-.358f,25.008f);
            controls763[s<0?0:1]=Begin("767 column "+s,deck,pivot);
            var grip=pivot+V(0,.67f,-.258f);
            Rod(0x394047,pivot,grip,.045f,19);
            Ball(0x272d31,grip,V(.071f,.063f,.06f),20);
            for(int k=-1;k<=1;k+=2){
                var b=grip+V(.141f*k,.028f,0);
                var c=b+V(.033f*k,.112f,.022f);
                Rod(0x2d3338,grip,b,.026f,15);
                Rod(0x262c31,b,c,.031f,17);
                Ball(0x303639,c,V(.029f,.043f,.031f),20);
            }
            Hot(Command.Disconnect,"CMD disconnect",grip+V(.154f,.123f,-.037f),V(.062f,.052f,.044f),controls763[s<0?0:1]);
            for(int k=-1;k<=1;k+=2){
                var p=V(s*.63f+k*.149f,-.29f,25.467f);
                CastPanel(0x69747b,p,V(.119f,.253f,.033f),Quaternion.Euler(17,0,0),.011f);
                for(int i=0;i<6;i++)Box(0x8f9288,p+V(0,.092f-.037f*i,-.025f),V(.108f,.007f,.013f));
            }
        }

        Begin("767 pedestal details",deck,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<7;i++){
                float z=23.974f+i*.102f;
                var p=V(s*.233f,-.001f,z);
                Rod(0x9d9384,p,p+V(s*.005f,0,0),.009f,10);
            }
            Rod(0x817566,V(s*.249f,-.027f,23.949f),V(s*.249f,-.027f,24.701f),.011f,10);
            Rod(Brow763,V(s*.063f,.272f,24.651f),V(s*.063f,.292f,24.953f),.028f,12);
        }
        for(int i=0;i<4;i++){
            float z=24.045f+.049f*i;
            var p=V(0,.203f,z);
            CastPanel(0x584c41,p,V(.081f,.026f,.038f),Quaternion.identity,.007f);
            Box(0x394345,p+V(0,.02f,0),V(.047f,.018f,.026f));
        }
        var axis=V(.379f,.17f,25.212f);
        gearLever763=Begin("767 gear lever",deck,axis);
        Rod(Al,axis,axis-V(0,0,.137f),.014f,14);
        Rod(0xbdbab0,axis+V(-.032f,0,-.138f),axis+V(.034f,0,-.138f),.036f,20);
        Hot(Command.Gear,"Landing gear",axis-Vector3.forward*.133f,V(.097f,.081f,.091f),gearLever763);
        var quadrant=V(0,.256f,24.891f);
        throttle763=Begin("767 twin thrust levers",deck,quadrant);
        for(int s=-1;s<=1;s+=2){
            var center=quadrant+V(s*.063f,.142f,-.058f);
            Rod(Al,quadrant+V(s*.063f,0,0),center,.015f,16);
            CastPanel(0x33363a,center,V(.098f,.05f,.102f),Quaternion.Euler(5,0,0),.016f);
            Rod(Steel,center+V(0,.022f,.044f),center+V(0,.062f,.018f),.009f,12);
        }
        brakeLever763=Begin("767 speedbrake lever",deck,V(-.182f,.258f,24.808f));
        Rod(Al,V(-.182f,.258f,24.808f),V(-.193f,.377f,24.758f),.012f,12);
        CastPanel(0x7f786c,V(-.193f,.377f,24.758f),V(.065f,.042f,.042f),Quaternion.identity,.013f);
        Hot(Command.Spoilers,"Speed brake",V(-.193f,.377f,24.758f),V(.081f,.062f,.071f),brakeLever763);
        Begin("767 flap gates",deck,Vector3.zero);
        Push757(V(.191f,.333f,24.883f),V(.069f,.046f,.071f),0xc6bdb0,"FLAP",Command.FlapDown);
        Push757(V(.192f,.324f,24.779f),V(.063f,.034f,.055f),0x8f8b7e,"UP",Command.FlapUp);
        Push757(V(-.103f,.274f,24.315f),V(.082f,.031f,.056f),0x876852,"BRAKE",Command.Brake);
        Push757(V(.114f,.267f,24.315f),V(.08f,.031f,.056f),0xa17a62,"ENG",Command.Engine);
        Flush();
        cockpitFinish=false;
        AddScreens(deck);
        if(short767)for(int i=firstSwitch;i<switches.Count;i++){
            var button=switches[i];
            button.shift+=shift;
            switches[i]=button;
        }
    }

    void Bezel763(Vector3 p,float w,float h)
    {
        CastPanel(0x81766c,p+Vector3.forward*.025f,V(w+.041f,h+.037f,.055f),Quaternion.identity,.025f);
        CastPanel(0x34383b,p,V(w+.016f,h+.015f,.031f),Quaternion.identity,.014f);
        for(int side=-1;side<=1;side+=2){
            Vector3 a=p+V(side*(w*.5f+.013f),.017f,-.016f);
            Rod(Steel,a,a-Vector3.forward*.008f,.0053f,8);
        }
    }

    void Maps763(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int side=-1;side<=1;side+=2){
            screen(V(side*.711f,.567f,25.258f),.276f,.223f,side<0?0:960,0,320,240,0);
            screen(V(side*.711f,.291f,25.238f),.276f,.223f,640,0,320,240,0);
        }
        screen(V(0,.539f,25.272f),.316f,.203f,492,6,145,194,0);
        screen(V(0,.268f,25.245f),.316f,.203f,326,6,145,194,0);
        screen(V(-.322f,.596f,25.266f),.104f,.072f,96,72,128,123,0);
        for(int i=0;i<3;i++)screen(V((i-1)*.301f,.807f,24.975f),.081f,.018f,84*(i+1),243,84,30,0);
    }

    void PoseDeck763(float pitch,float roll,float gear,float brake)
    {
        foreach(var c in controls763)if(c)c.localRotation=Quaternion.Euler(-12*pitch,0,-74*roll);
        if(throttle763)throttle763.localRotation=Quaternion.Euler(33*leverThrust,0,0);
        if(gearLever763)gearLever763.localRotation=Quaternion.Euler(Mathf.Lerp(-39,34,gear),0,0);
        if(brakeLever763)brakeLever763.localRotation=Quaternion.Euler(-38*brake,0,0);
    }
}
