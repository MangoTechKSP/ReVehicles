using UnityEngine;

internal sealed partial class Jet
{
    const int Seal388=0x141922,Edge388=0x394856,LinerDeck388=0x888f93;
    static Quaternion OitAngle388(int side)=>Quaternion.Euler(14,side*34,0);
    static Vector3 Oit388(int side)=>X388(side*1.506f,.578f,3.751f);

    // The interior reveal follows the window boundaries at each station.
    // Close the inboard ends explicitly where the skin loft rolls over the nose.
    void Windshield388()
    {
        const float front=2.057f,end=4.52f;
        Vector3 Rim(int side,float d,bool top)=>
            Skin388(side,d,top?DeckGlassUpper388(d):DeckGlassLower388(d),.161f);
        Vector3 Cross(int side,float t,bool top){
            var p=Rim(side,top?front+.147f:front,top);
            var centre=X388(0,p.y+(top?.12f:.024f),top?2.132f:1.962f);
            return Vector3.Lerp(centre,p,t)+V(0,0,.026f*Mathf.Sin(t*Mathf.PI));
        }
        Vector3 Roof(float u,float d){
            float w=Skin388(1,d,DeckGlassUpper388(d),.161f).x;
            return X388((u*2-1)*w,Mathf.Min(Shell388(d,4)-.14f,1.976f)+.069f*Mathf.Sin(u*Mathf.PI),d);
        }
        Grid(LinerDeck388,40,28,(u,v)=>Roof(u,Mathf.Lerp(front+.147f,6.44f,v)),true);
        foreach(int side in new[]{-1,1}){
            Grid(LinerDeck388,24,5,(u,v)=>Vector3.Lerp(Cross(side,u,true),Roof(.5f+side*u*.5f,front+.147f),v),side>0);
            Grid(Glare388,24,5,(u,v)=>Vector3.Lerp(Cross(side,u,false),
                X388(side*u*1.429f,.827f,3.252f),v),side<0);
            for(int k=0;k<2;k++){
                bool top=k==1;
                for(int j=0;j<14;j++){
                    var a=Cross(side,j/14f,top);var b=Cross(side,(j+1)/14f,top);
                    Rod(Seal388,a,b,.043f,12);
                    Rod(top?LinerDeck388:Glare388,a+V(0,top?.027f:-.025f,-.017f),
                        b+V(0,top?.027f:-.025f,-.017f),.050f,12);
                }
                for(int j=0;j<36;j++){
                    float d=Mathf.Lerp(top?front+.147f:front,end,j/36f);
                    float t=Mathf.Lerp(top?front+.147f:front,end,(j+1)/36f);
                    Vector3 a=Rim(side,d,top),b=Rim(side,t,top),step=V(-.024f*side,top?.038f:-.038f,0);
                    Rod(Seal388,a,b,.029f,10);
                    Rod(top?LinerDeck388:Glare388,a+step,b+step,.043f,12);
                }
            }
            Grid(LinerDeck388,32,8,(u,v)=>{
                float d=Mathf.Lerp(front+.147f,6.44f,u);
                return Vector3.Lerp(Rim(side,d,true)-V(0,.002f,0),Roof(side>0?1:0,d),v);
            },side>0);
            Grid(DeckCasting388,16,12,(u,v)=>{
                float d=Mathf.Lerp(end-.129f*v,6.43f,u);
                return Vector3.Lerp(Rim(side,d,false),Rim(side,d,true),v);
            },side>0);
            for(int i=0;i<4;i++){
                float d=new[]{front,2.78f,3.64f,end}[i];
                var low=Rim(side,d,false);var high=Rim(side,d+(d<3.2f?.147f:-.128f),true);
                Rod(Seal388,low,high,.060f,18);
                var step=V(-.037f*side,0,-.021f);
                Rod(LinerDeck388,low+step,high+step,.053f,16);
                Rod(0x717b82,low+step*1.5f,high+step*1.5f,.034f,16);
            }
            // Padded visor tracks and the folded blind above each windscreen.
            var left=Cross(side,.12f,true);var right=Cross(side,.95f,true);
            Rod(Steel,left+V(0,.051f,-.062f),right+V(0,.051f,-.062f),.014f,14);
            Rod(0x5d646b,left+V(0,.054f,-.065f),right+V(0,.054f,-.065f),.031f,18);
            var blade=Cross(side,.13f,false)+V(0,.052f,0);
            Rod(Seal388,blade,blade+V(.756f*side,.026f,-.044f),.009f,9);
            Rod(Edge388,Cross(side,.79f,false),blade+V(.26f*side,.025f,-.024f),.014f,9);
        }
        var bottom=Cross(1,0,false);var topPoint=Cross(1,0,true);
        Rod(Seal388,bottom,topPoint,.085f,18);
        Rod(DeckCasting388,bottom+V(0,0,-.039f),topPoint+V(0,0,-.039f),.075f,17);
        var eyeRef=Vector3.Lerp(bottom,topPoint,.62f)+V(0,0,-.114f);
        CastPanel(Edge388,eyeRef,V(.152f,.046f,.042f),Quaternion.identity,.008f);
        for(int j=-1;j<=1;j++)Ball(j==0?0xc6312e:0xc2cbcd,eyeRef+V(.045f*j,0,-.025f),V(.015f,.015f,.014f),12);
    }

    void Sidewall388(int side)
    {
        Vector3 p=Oit388(side);var q=OitAngle388(side);
        CastPanel(DeckCasting388,X388(side*1.571f,-.002f,4.708f),V(.665f,.644f,2.221f),Quaternion.identity,.053f);
        CastPanel(Edge388,X388(side*1.533f,.307f,4.69f),V(.586f,.061f,2.056f),Quaternion.identity,.026f);
        Grid(DeckCasting388,28,8,(u,v)=>{
            float d=Mathf.Lerp(3.21f,5.93f,u);
            var sill=Skin388(side,d,DeckGlassLower388(d),.16f);
            return Vector3.Lerp(X388(side*1.779f,.324f,d),sill,v);
        },side>0);
        CastPanel(Glare388,p+q*V(0,0,.115f),V(.558f,.506f,.215f),q,.037f);
        CastPanel(Panel388,p,V(.471f,.353f,.052f),q,.018f);
        CastPanel(Seal388,p+q*V(0,0,-.025f),V(.423f,.304f,.017f),q,.008f);
        for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2){
            var screw=p+q*V(.216f*i,.155f*k,-.026f);
            Rod(Steel,screw,screw+q*Vector3.back*.004f,.006f,9);
        }
        Hot(Command.Panel388,"Onboard information terminal",p+q*V(0,0,-.04f),V(.32f,.245f,.032f),null,side<0?10:11);
        var basePoint=X388(side*1.495f,.342f,4.549f);
        for(int k=0;k<5;k++)CastPanel(k%2==0?0x607084:0x364557,basePoint+V(0,.014f*k,0),
            V(.281f-.035f*k,.022f,.248f-.031f*k),Quaternion.identity,.010f);
        var pivot=X388(side*1.508f,.343f,4.112f);
        Rod(Guard,pivot,pivot+V(0,.031f,0),.098f,28);
        Rod(Edge388,pivot+V(0,.028f,0),pivot+V(0,.049f,0),.082f,24);
        CastPanel(Glare388,pivot+V(0,.063f,0),V(.179f,.037f,.050f),Quaternion.identity,.017f);
        Legend("N/W STRG",pivot+V(0,.084f,0),.012f,Ink388,90);
        for(int j=0;j<4;j++){
            var r=basePoint+V(-side*.182f,0,.201f+j*.064f);
            Rod(Edge388,r,r+V(0,.018f,0),.023f,15);
            Rod(Knob,r+V(0,.018f,0),r+V(0,.044f,0),.015f,11);
        }
    }

    void MainPanel388()
    {
        var tilt=Face388(0);
        CastPanel(DeckCasting388,X388(0,.454f,3.285f),V(2.84f,.813f,.289f),Quaternion.identity,.051f);
        CastPanel(Edge388,X388(0,.648f,3.399f),V(2.74f,.435f,.105f),tilt,.021f);
        for(int i=0;i<8;i++){
            var p=DisplayPosition388(i);var q=Face388(i);
            CastPanel(DeckCasting388,p+q*V(0,0,.028f),V(.319f,.403f,.085f),q,.013f);
            CastPanel(0x7c8891,p,V(.303f,.383f,.044f),q,.013f);
            CastPanel(Seal388,p+q*V(0,0,-.018f),V(.279f,.359f,.019f),q,.009f);
            for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)
                Fastener(p+q*V(.145f*x,.181f*y,-.022f),.0048f,Lower388(i)?39:6);
        }
        for(int side=-1;side<=1;side+=2){
            var bay=X388(side*.351f,.656f,3.467f);
            var trim=X388(side*1.285f,.655f,3.460f);
            CastPanel(Panel388,bay,V(.357f,.402f,.079f),tilt,.012f);
            CastPanel(DeckCasting388,trim,V(.180f,.394f,.064f),tilt,.012f);
            for(int i=-1;i<=1;i+=2){
                CastPanel(Panel388,bay+tilt*V(0,i*.093f,-.04f),V(.341f,.178f,.017f),tilt,.006f);
                for(int k=-1;k<=1;k+=2)Fastener(bay+tilt*V(k*.162f,i*.181f,-.047f),.005f,6);
                var speaker=trim+tilt*V(0,-.076f,-.034f);
                if(i==1){
                    Rod(Guard,speaker,speaker+tilt*V(0,0,-.008f),.075f,32);
                    for(int j=-9;j<=9;j++){
                        float half=Mathf.Sqrt(.00484f-j*j*.000049f);
                        Box(Edge388,speaker+tilt*V(0,j*.007f,-.009f),V(2*half,.003f,.003f),tilt);
                    }
                }
                for(int row=0;row<2;row++){
                    var r=trim+tilt*V(i*.043f,.052f+row*.077f,-.033f);
                    Dial(r.x,r.y,r.z,.017f,Knob);
                    Legend(row==0?(i<0?"PFD":"ND"):(i<0?"MFD":"OIT"),r+V(0,.032f,-.005f),.010f,Ink388,6);
                    Hot(Command.Rotary388,"Display brightness",r+V(0,0,-.021f),V(.05f,.045f,.035f),
                        null,8+(side>0?4:0)+row*2+(i>0?1:0));
                }
            }
            var tray=X388(side*.866f,.401f,3.536f);
            CastPanel(Glare388,tray,V(.66f,.088f,.16f),Quaternion.identity,.020f);

            CastPanel(Edge388,X388(side*.87f,-.133f,3.509f),V(.16f,.359f,.78f),Quaternion.identity,.036f);
        }
        for(int j=0;j<2;j++){
            var p=X388(-.273f,.744f-.179f*j,3.539f+.018f*j);
            CastPanel(Edge388,p,V(.165f,.166f,.047f),tilt,.012f);
            CastPanel(Seal388,p+tilt*V(0,0,-.021f),V(.143f,.142f,.018f),tilt,.007f);
            Dial(p.x+.076f,p.y-.059f,p.z-.029f,.010f,Knob);
        }
        for(int i=-1;i<=1;i++){
            var p=X388(-.44f,.647f+.111f*i,3.554f-i*.011f);
            Dial(p.x,p.y,p.z,.024f,Knob);
            Legend(i<0?"FLOOD":i==0?"CONSOLE":"INTEG LT",p+V(0,.041f,-.006f),.013f,Ink388);
            Hot(Command.Rotary388,"Flight deck lighting",p+V(0,0,-.016f),V(.059f,.063f,.045f),null,5+i);
        }
        var gear=X388(.295f,.560f,3.536f);
        CastPanel(Edge388,gear,V(.101f,.172f,.030f),Quaternion.identity,.01f);
        Box(Guard,gear+V(0,0,-.016f),V(.026f,.137f,.006f));
        Legend("UP",gear+V(.029f,.058f,-.021f),.011f,Ink388);
        Legend("DN",gear+V(.029f,-.059f,-.021f),.011f,Ink388);
        Legend("L/G",X388(.29f,.823f,3.531f),.015f,Ink388);
        for(int i=0;i<5;i++){
            var p=X388(i==0?.289f:.174f+i*.046f,.755f+(i==0?.031f:-.019f),3.54f);
            Box(Guard,p,V(.039f,.029f,.022f));
            Lamp388(p+V(0,0,-.012f),.029f,.016f,0,20+i);
        }
        var clock=X388(.429f,.571f,3.552f);
        CastPanel(Glare388,clock,V(.142f,.151f,.056f),Quaternion.identity,.02f);
        for(int side=-1;side<=1;side+=2)Dial(.429f+side*.056f,.517f,clock.z-.027f,.011f,Trim);
        var gauge=X388(.441f,.766f,3.537f);
        Rod(Seal388,gauge,gauge+V(0,0,-.018f),.060f,28);
        for(int j=-4;j<=4;j++){
            var turn=Quaternion.Euler(0,0,j*26);
            Box(Ink388,gauge+turn*V(0,.045f,-.020f),V(.003f,.012f,.002f),turn);
        }
        Rod(Knob,gauge+V(0,0,-.023f),gauge+V(.025f,.033f,-.023f),.003f,9);
        Legend("ACCU",gauge+V(0,-.023f,-.022f),.011f,Ink388);
    }
}
