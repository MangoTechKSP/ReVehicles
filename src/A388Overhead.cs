using UnityEngine;

internal sealed partial class Jet
{
    readonly Light[] floods388=new Light[3];
    readonly Transform[] toggles388=new Transform[7];
    readonly float[] throw388=new float[7];
    void MoveLighting388(float dt)
    {
        for(int i=0;i<7;i++){
            float angle=systems388.Light[i]?24:-24;
            if(!toggles388[i]||angle==throw388[i])continue;
            throw388[i]=Mathf.MoveTowards(throw388[i],angle,dt*550);
            toggles388[i].localRotation=Quaternion.Euler(throw388[i],0,0);
        }
    }
    void Overhead388(Transform deck)
    {
        Begin("A380 overhead and reading lights",deck,Vector3.zero);
        const float tilt=-81;
        var q=Quaternion.Euler(tilt,0,0);
        var origin=X388(0,1.772f,4.481f);
        Vector3 P(float x,float y,float depth=0)=>origin+q*V(x,y,-depth);
        void Label(string s,float x,float y,float size=.013f,int ink=Ink388)=>Legend(s,P(x,y,.019f),size,ink,tilt);
        void Bay(float x,float y,float w,float h,string name){
            CastPanel(Panel388,P(x,y),V(w,h,.033f),q,.009f);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                Fastener(P(x+a*(w*.5f-.015f),y+b*(h*.5f-.015f),.017f),.0054f,tilt);
            Label(name,x,y+h*.5f-.022f,.014f);
        }
        void Key(float x,float y,string label,int id,int key=Key388)=>
            Keycap388(P(x,y,.020f),.058f,.044f,label,Command.Service388,id,tilt,64+id,key);
        void Line(float x,float y,float w,float h,int col)=>Box(col,P(x,y,.0176f),V(w,h,.0015f),q);
        CastPanel(Glare388,P(0,0,-.059f),V(1.432f,1.822f,.108f),q,.047f);
        Bay(0,.701f,.694f,.352f,"ENG FIRE");
        Bay(0,.402f,.694f,.233f,"HYD");
        Bay(0,.130f,.694f,.298f,"FUEL");
        Bay(0,-.188f,.694f,.323f,"ELEC");
        Bay(0,-.469f,.694f,.225f,"AIR");
        Bay(0,-.736f,.694f,.293f,"EXT LT");
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.15f;
            string n=(i+1).ToString();
            Label("ENG "+n,x,.795f,.016f);
            Keycap388(P(x,.722f,.023f),.107f,.073f,"FIRE "+n,Command.Service388,40+i,tilt,104+i,0x94302a);
            for(int s=-1;s<=1;s+=2){
                Box(0x571f22,P(x+s*.061f,.719f,.037f),V(.008f,.091f,.043f),q);
                var a=P(x+s*.033f,.595f,.021f);
                Box(Guard,a,V(.054f,.044f,.011f),q);
                Legend("AGT"+(s<0?1:2),a+q*Vector3.back*.006f,.010f,Ink388,tilt);
                Lamp388(a+q*V(0,.014f,-.006f),.042f,.006f,tilt,108);
            }
            Line(x,.113f,.003f,.228f,0x82b790);
            for(int j=0;j<4;j++){
                float y=j==0?.120f:j==1?.047f:j==2?-.188f:-.476f;
                Line(x,y,.093f,.003f,0xa3c7ac);
            }
            Key(x,.361f,"ENG "+n,28+i);
            Key(x,.191f,"FEED "+n,20+i);
            Key(x,.110f,"STBY "+n,24+i);
            Key(x,.032f,"X FEED",36+i);
            Key(x,-.088f,new[]{"BAT 1","ESS BAT","BAT 2","APU BAT"}[i],i);
            Key(x,-.191f,"GEN "+n,4+i);
            Key(x,-.289f,"EXT "+n,8+i);
            Key(x,-.495f,"BLD "+n,32+i);
        }
        for(int side=-1;side<=1;side+=2){
            int i=side<0?0:1;
            int ink=side<0?0x91db95:0xf1cb58;
            Line(side*.152f,.398f,.227f,.004f,ink);
            Label(i==0?"GREEN":"YELLOW",side*.177f,.445f,.015f,ink);
            Key(side*.292f,.433f,"ELEC",18+i);
            Key(side*.274f,-.418f,"PACK "+(1+i),16+i);
            Line(side*.15f,-.152f,.225f,.004f,0x9fd6a1);
            Line(side*.15f,-.246f,.225f,.004f,0xa3b5ad);
            Line(side*.142f,-.450f,.271f,.004f,0xa1c7a2);
            for(int j=0;j<4;j++){
                float x=side*(.412f+j*.071f);
                for(int row=0;row<5;row++){
                    float y=.811f-row*.075f;
                    var socket=P(x,y,.021f);
                    Rod(Guard,socket,P(x,y,.035f),.021f,14);
                    Rod(Edge388,P(x,y,.036f),P(x,y+.012f,.058f),.011f,12);
                    if(j==0)Label("RESET",side*.516f,y+.032f,.009f);
                }
            }
            var lamp=new GameObject("A380 chart and instrument flood").AddComponent<Light>();
            lamp.transform.SetParent(deck,false);lamp.transform.localPosition=X388(side*.694f,1.415f,4.059f);
            lamp.color=new Color(1,.77f,.53f);lamp.range=1.657f;lamp.intensity=.52f;lamp.renderMode=LightRenderMode.ForcePixel;
            floods388[i]=lamp;
        }
        Bay(-.524f,.139f,.338f,.571f,"APU");
        Key(-.592f,.312f,"MASTER",12);
        Key(-.463f,.312f,"START",13);
        Key(-.592f,.204f,"GEN",14);
        Key(-.463f,.204f,"BLEED",15);
        Key(-.524f,.064f,"TEST",44,0x843431);
        Label("FIRE",-.524f,.113f);
        Label("PWR AND BLEED",-.524f,-.062f);
        Bay(-.524f,-.405f,.338f,.488f,"COCKPIT");
        Bay(.524f,.136f,.338f,.578f,"ECAM");
        Bay(.524f,-.411f,.338f,.506f,"CABIN");
        for(int j=0;j<3;j++){
            var lamp=P(-.524f,-.276f-.139f*j,.018f);
            Rod(Guard,lamp,lamp+q*V(0,0,-.014f),.034f,16);
            for(int k=-5;k<=5;k++){
                var u=q*V(Mathf.Sin(.4363f*k),Mathf.Cos(.4363f*k),0);
                var a=lamp+q*V(0,0,-.0145f);
                Rod(Ink388,a+u*.027f,a+u*.033f,.00084f,6);
            }
            MovingRotor(lamp,q*Vector3.forward,()=>{
                Rod(Knob,lamp+q*V(0,0,-.014f),lamp+q*V(0,0,-.052f),.023f,32);
                for(int k=0;k<20;k++){
                    var u=V(Mathf.Sin(Tau*k/20),Mathf.Cos(Tau*k/20),0)*.023f;
                    Rod(0xb9b9ac,lamp+q*(u+V(0,0,-.017f)),lamp+q*(u+V(0,0,-.047f)),.0016f,7);
                }
                CastPanel(Knob,lamp+q*V(0,0,-.054f),V(.015f,.041f,.012f),q,.0035f);
                Box(Guard,lamp+q*V(0,.011f,-.0601f),V(.0032f,.017f,.001f),q);
            });
            string name=new[]{"FLOOD LT","CONSOLE","INTEG LT"}[j];
            Label(name,-.524f,-.222f-.139f*j);
            Hot(Command.Rotary388,name,lamp+q*V(0,0,-.031f),V(.089f,.068f,.083f),null,4+j);
        }
        Command[] lights={Command.Strobe757,Command.Beacon,Command.Inspect757,Command.Navigation,
            Command.Landing,Command.Taxi,Command.Lights};
        string[] names={"STROBE","BEACON","WING","NAV","LAND","NOSE","CABIN"};
        for(int i=0;i<7;i++){
            float x=i<6?(i%3-1)*.186f:.529f,y=i<3?-.684f:i<6?-.806f:-.327f;
            var centre=P(x,y,.019f);
            Label(names[i],x,y+.043f);
            Rod(Guard,centre,P(x,y,.034f),.029f,19);
            Rod(Steel,P(x,y,.034f),P(x,y,.037f),.022f,6);
            Rod(Seal388,P(x,y,.037f),P(x,y,.039f),.017f,24);
            Label("OFF",x,y-.045f,.009f);
            Lamp388(P(x+.050f,y,.020f),.017f,.010f,tilt,55+i);
        }
        Keycap388(P(.538f,-.494f,.019f),.139f,.060f,"ENTRANCES",Command.Door,0,tilt,16);
        for(int j=0;j<3;j++)
            Keycap388(P(.518f,.287f-.148f*j,.019f),.187f,.067f,new[]{"DOOR","WHEEL","F/CTL"}[j],Command.Page388,8+j,tilt,48+j);
        for(int i=0;i<7;i++){
            float x=i<6?(i%3-1)*.186f:.529f,y=i<3?-.684f:i<6?-.806f:-.327f;
            var pivot=P(x,y,.038f);
            toggles388[i]=Begin("A380 toggle "+names[i],deck,pivot);
            Hot(lights[i],names[i],P(x,y,i==4||i==5?.085f:.092f),V(.043f,.047f,.046f),toggles388[i]);
            Ball(Guard,pivot,V(.012f,.012f,.012f),20);
            Rod(Steel,pivot,P(x,y,.080f),.0068f,16);
            Rod(0x242628,P(x,y,.067f),P(x,y,.087f),.0104f,18);
            if(i==4||i==5)
                CastPanel(Knob,P(x,y,.085f),V(.032f,.016f,.030f),q,.004f);
            else{
                Rod(i==6?Knob:Glare388,P(x,y,.083f),P(x,y,.098f),.013f,20);
                Rod(i==6?Knob:0x373937,P(x,y,.098f),P(x,y,.100f),.011f,20);
            }
        }
        var centreLamp=new GameObject("A380 pedestal flood").AddComponent<Light>();
        centreLamp.transform.SetParent(deck,false);centreLamp.transform.localPosition=X388(0,.944f,4.756f);
        centreLamp.color=new Color(1,.79f,.561f);centreLamp.range=1.27f;centreLamp.renderMode=LightRenderMode.ForceVertex;
        floods388[2]=centreLamp;
    }
}
