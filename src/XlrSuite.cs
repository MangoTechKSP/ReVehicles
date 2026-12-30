using UnityEngine;

internal sealed partial class Jet
{
    const int XlrCloth=0x1656261,XlrWool=0x14e4748,XlrHead=0x191192a,XlrHide=0x1463b39;
    const int XlrIvory=0xe8e4dd,XlrStone=0xbfb8b3,XlrMocha=0x524748,XlrWood=0x1ddb589;
    const int XlrWeb=0x184786e,XlrLiner=0x1aa9f94,XlrPearl=0xede8de,XlrPiping=0xc7b397;
    const int XlrDisplay=0x1253444,XlrLight=0x1ffdeaa,XlrWash=0x1fffafa;

    void XlrTrim()
    {
        // One tileable broken twill for all 182 seats. The cockpit cloth
        // atlas has harness shadows, which must not tile across the cabin.
        const int n=128;
        var yarn=new Color32[n*n];
        var relief=new Color32[n*n];
        var surface=new float[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float warp=Mathf.Sin(Tau*(x+.5f)/4),weft=Mathf.Sin(Tau*(y+.5f)/4);
            float ridge=((x/4-y/4)&3)<2?warp:weft;
            float noise=Nap((x+.5f)/n,(y+.5f)/n,32,173);
            surface[y*n+x]=.34f*ridge+.23f*noise;
            byte b=(byte)(215+27*ridge+12*noise);
            yarn[y*n+x]=new Color32(b,b,b,255);
        }
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            var t=V(surface[y*n+((x-1)&127)]-surface[y*n+((x+1)&127)],
                surface[((y-1)&127)*n+x]-surface[((y+1)&127)*n+x],1.9f).normalized;
            relief[y*n+x]=new Color32((byte)(127.5f+127.5f*t.x),(byte)(127.5f+127.5f*t.y),
                (byte)(127.5f+127.5f*t.z),255);
        }
        var cloth=SeatMap("XLR twill",n,yarn,false);
        var normal=SeatMap("XLR twill relief",n,relief,true);
        var hide=new Color32[n*n];var bump=new Color32[n*n];var ash=new Color32[n*n];var wash=new Color32[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float u=x/(float)n,v=y/(float)n;
            float fleck=Nap(u,v,64,913),fine=Nap(u,v,32,513);
            float pores=.55f*fleck+.45f*fine;
            byte value=(byte)(227+24*pores);
            hide[y*n+x]=new Color32(value,value,value,255);
            bump[y*n+x]=new Color32((byte)(128+51*fleck),(byte)(128+37*fine),249,255);
            float wave=.008f*Mathf.Sin(Tau*(u+2*v))+.003f*Nap(u,v,4,112);
            float ring=Tau*(v+wave);
            float vessels=Mathf.Pow(Mathf.Abs(Mathf.Cos(17*ring)),12);
            byte wood=(byte)(220-31*vessels+9*Mathf.Sin(11*ring)+8*Mathf.Cos(3*ring)+9*fine);
            ash[y*n+x]=new Color32(wood,wood,(byte)(wood-4),255);
            float band=Mathf.Exp(-Mathf.Abs(v-.90f)*10)*Mathf.Pow(Mathf.Sin(Mathf.PI*u),.45f);
            wash[y*n+x]=new Color32((byte)(149+105*band+6*fine),(byte)(132+76*band+6*fine),
                (byte)(120+29*band+6*fine),255);
        }
        var leather=SeatMap("XLR leather",n,hide,false);
        var leatherNormal=SeatMap("XLR leather relief",n,bump,true);
        void Finish(int key,string label,Texture2D tile,Texture2D reliefMap,float gloss){
            var skin=Paint(key);skin.name="XLR "+label;skin.mainTexture=tile;
            skin.SetFloat("_Glossiness",gloss);
            if(reliefMap&&skin.HasProperty("_BumpMap")){
                skin.SetTexture("_BumpMap",reliefMap);
                skin.SetFloat("_BumpScale",.58f);
                skin.EnableKeyword("_NORMALMAP");
            }
        }
        Finish(XlrCloth,"economy weave",cloth,normal,.22f);
        Finish(XlrWool,"suite weave",cloth,normal,.22f);
        Finish(XlrWeb,"lap belt",cloth,normal,.18f);
        Finish(XlrHead,"red headrest",leather,leatherNormal,.29f);
        Finish(XlrHide,"bolster",leather,leatherNormal,.31f);
        Finish(XlrLiner,"console lining",leather,leatherNormal,.16f);
        Finish(XlrWood,"ash veneer",SeatMap("XLR ash",n,ash,false),null,.39f);
        Finish(XlrWash,"lit alcove",SeatMap("XLR console light",n,wash,false),leatherNormal,.26f);
        Paint(XlrLight).name="XLR warm accent";
        Paint(XlrDisplay).name="XLR welcome";
        foreach(int key in new[]{XlrDisplay,XlrLight}){
            var m=Paint(key);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor",m.color*(key==XlrLight?.67f:.45f));
        }
        // One mipmapped welcome card for the whole aircraft. Distant
        // ridges, sky and a sunrise are baked once, not per-screen meshes.
        var art=new Color32[256*144];
        for(int i=0;i<256;i++){
            float u=(i+.5f)/256;
            float ridge=.342f+.04f*Mathf.Sin(17*u)+.02f*Mathf.Sin(42*u)+.011f*Mathf.Sin(118*u);
            float coast=.234f+.065f*Mathf.Sin(6*u-1)+.015f*Mathf.Sin(51*u);
            for(int j=0;j<144;j++){
                float v=(j+.5f)/144;
                float radius=(u-.787f)*(u-.787f)+.316f*(v-.437f)*(v-.437f);
                float sun=1/(1+radius*220);
                float gold=Mathf.Exp(-9*Mathf.Abs(v-.38f));
                var colour=new Color(.075f+.51f*gold+.34f*sun,.139f+.279f*gold+.195f*sun,.205f+.16f*gold+.08f*sun);
                if(radius<.001f)colour=new Color(1,.873f,.647f);
                if(v<ridge)colour=new Color(.235f+.19f*sun,.263f+.083f*sun,.339f);
                if(v<coast)colour=new Color(.07f,.126f,.189f);
                art[i+j*256]=colour;
            }
        }
        var card=SeatMap("XLR horizon",256,art,false);
        var display=Paint(XlrDisplay);
        display.mainTexture=card;display.color=Color.white;
        if(display.HasProperty("_EmissionMap")){
            display.SetTexture("_EmissionMap",card);
            display.SetColor("_EmissionColor",Color.white*.34f);
        }
    }

    void XlrPad(int key,Vector3 p,Quaternion q,float w,float h,float d,float radius,float rise,float taper=0)
    {
        int begin=vertices.Count;
        Upholstery(key,p,q,w,h,d,radius,rise,taper);
        CutCloth(begin,p,q,key==XlrWood?.542f:key==XlrHead||key==XlrHide?.175f:.205f);
    }

    // The screen faces the negative local Z axis. The dimensions here
    // refer to the active 16:9 picture; an extra rim carries the controls.
    void XlrMonitor(int viewer,Vector3 origin,float yaw,float tilt,bool large,bool title)
    {
        var q=Quaternion.Euler(tilt,yaw,0);
        float w=large?.4096f:.2657f,h=w*9/16;
        RecordDisplay(viewer,origin,q,w);
        Vector3 P(float u,float v,float depth)=>origin+q*V(w*u,h*v,-depth);
        if(large){
            Upholstery(Steel,origin+q*V(0,0,.005f),q,w+.039f,h+.04f,.023f,.02f,0);
            Upholstery(Bakelite,origin,q,w+.027f,h+.029f,.019f,.013f,0);
        }else Upholstery(Guard,origin,q,w+.025f,h+.026f,.019f,.016f,0);
        void Quad(int c,float l,float r,float y0,float y1,float d){
            Panel(c,P(l,y1,d),P(r,y1,d),P(r,y0,d),P(l,y0,d));
        }
        int first=vertices.Count;
        Grid(XlrDisplay,1,1,(u,v)=>P(u-.5f,v-.5f,.010f),true);
        CutCloth(first,P(0,-.5f,.010f),q,h,1);
        // Original static welcome card: a sunrise above a curved horizon,
        // language selector and a short two-colour carrier stripe.
        Panel(0x873347,P(-.5f,.5f,.0105f),P(-.17f,.5f,.0105f),P(-.33f,-.5f,.0105f),P(-.5f,-.5f,.0105f));
        Panel(0xe0a250,P(-.172f,.5f,.0107f),P(-.145f,.5f,.0107f),P(-.305f,-.5f,.0107f),P(-.332f,-.5f,.0107f));
        Quad(0xd3e2e3,-.064f,.289f,-.278f,-.258f,.0116f);
        Quad(XlrLight,.02f,.198f,-.367f,-.313f,.0117f);
        if(title)Legend("HOLA",P(.057f,.14f,.012f),w*.111f,Letter,tilt,yaw);
        else{
            // A single in-flight route symbol on the economy welcome card.
            Quad(Letter,.059f,.182f,.108f,.131f,.0112f);
            Panel(Letter,P(.088f,.238f,.0115f),P(.121f,.238f,.0115f),P(.144f,.119f,.0115f),P(.116f,.119f,.0115f));
            Panel(Letter,P(.116f,.12f,.0115f),P(.144f,.12f,.0115f),P(.121f,.002f,.0115f),P(.088f,.002f,.0115f));
        }
        Quad(Steel,-.036f,.036f,-.548f,-.526f,.0103f);
        if(large){
            Quad(0x80b7a0,.423f,.438f,-.541f,-.529f,.0104f);
            Quad(Steel,-.421f,-.334f,-.541f,-.535f,.0104f);
            for(int i=0;i<5;i++)
                Quad(Guard,-.409f+.016f*i,-.401f+.016f*i,-.546f,-.53f,.0107f);
        }
    }

    void XlrSuite(int index)
    {
        XlrSeats.Seat(index,out float x,out float z);
        int s=x<0?-1:1;
        float yaw=XlrSeats.Yaw(index);
        var q=Quaternion.Euler(0,yaw,0);
        var origin=V(x,0,z);
        Vector3 P(float u,float y,float d)=>origin+q*V(s*u,y,d);
        void Part(int c,float u,float y,float d,float w,float h,float l)=>
            Box(c,P(u,y,d),V(w,h,l),q);
        var lean=q*Quaternion.Euler(-11,0,0);
        var pan=q*Quaternion.Euler(-90,0,0);
        // Dedicated track, seat carriage, lower riser and radiused shell.
        Part(Steel,0,-.458f,-.013f,.424f,.044f,.557f);
        Part(XlrMocha,0,-.263f,-.013f,.443f,.35f,.472f);
        Part(XlrStone,0,-.098f,.024f,.516f,.042f,.497f);
        Upholstery(XlrIvory,P(0,.31f,-.365f),q,.567f,1.04f,.047f,.058f,0,.14f);
        XlrPad(XlrWool,P(0,-.042f,.022f),pan,.485f,.495f,.103f,.066f,.008f);
        XlrPad(XlrWool,P(0,.312f,-.222f),lean,.478f,.719f,.109f,.078f,.015f,.083f);
        XlrPad(XlrHide,P(0,.599f,-.211f),lean,.446f,.206f,.111f,.052f,.008f,.063f);
        // Upholstered wrap, sewn ribs and the over-shoulder belt lie
        // behind the eye point. Taper the outer corner against the liner.
        int rib=vertices.Count;
        Grid(XlrLiner,7,24,(u,v)=>P(.246f-.024f*v-.009f*Mathf.Cos(12*Tau*v),
            .389f+.386f*v-.035f*u*u,-.326f+.449f*u),s<0);
        CutCloth(rib,P(.24f,.395f,-.314f),q*Quaternion.Euler(0,90,0),.16f);
        var strap=P(-.158f,.364f,-.143f);
        XlrPad(XlrWeb,strap,lean,.037f,.401f,.009f,.004f,0);
        Box(Al,P(-.158f,.531f,-.168f),V(.046f,.038f,.023f),lean);
        Box(XlrHide,P(-.158f,.532f,-.155f),V(.027f,.01f,.003f),lean);
        // Soft pack in the window corner, as arranged for boarding.
        var pillow=lean*Quaternion.Euler(0,-s*10,5*s);
        var pack=P(.044f,.158f,-.034f);
        Upholstery(XlrPearl,pack,pillow,.369f,.227f,.127f,.055f,.022f);
        Grid(0xc09462,3,8,(u,v)=>pack+pillow*V((u-.5f)*.091f,(v-.5f)*.225f,
            .063f+.024f*(1-Mathf.Abs(2*v-1))),false);
        for(int j=-1;j<=1;j+=2){
            float u=.269f*j;
            Part(XlrStone,u,-.089f,-.014f,.04f,.707f,.573f);
            XlrPad(XlrHide,P(u,.267f,-.024f),pan,.069f,.509f,.047f,.023f,.003f);
            var a=P(.21f*j,.014f,-.102f);
            var b=P(.043f*j,.019f,.098f);
            var width=q*V(.02f,0,-.014f*s*j);
            int from=vertices.Count;
            Panel(XlrWeb,a-width,a+width,b+width,b-width,true);
            CutCloth(from,a,pan,.107f);
            Part(j<0?Steel:Al,.042f*j,.023f,.099f,.053f,.012f,.045f);
        }
        // Tall outboard privacy blade tapers in towards the curved liner.
        Grid(XlrIvory,10,4,(u,v)=>P(.288f-.047f*v*v,.245f+v*(.58f-.24f*u*u),
            -.355f+.647f*u),s>0);
        Grid(XlrMocha,10,4,(u,v)=>P(.279f-.047f*v*v,.245f+v*(.58f-.24f*u*u),
            -.355f+.647f*u),s<0);
        Grid(XlrStone,10,1,(u,v)=>P(.232f+.009f*v,.825f-.24f*u*u,-.355f+.647f*u),s<0);
        // Light, side shelf, wired handset and flush control buttons.
        Part(XlrMocha,.246f,.068f,.384f,.088f,.482f,.278f);
        XlrPad(XlrWood,P(.205f,.317f,.409f),pan,.181f,.34f,.021f,.046f,0);
        Upholstery(Guard,P(.237f,.33f,.388f),pan,.071f,.211f,.009f,.016f,0);
        for(int k=0;k<4;k++)
            Part(k==0?XlrLight:Steel,.237f,.335f,.322f+.044f*k,.039f,.003f,.023f);
        Rod(Al,P(.214f,.632f,-.36f),P(.182f,.628f,-.191f),.014f,10);
        Rod(XlrLight,P(.182f,.629f,-.194f),P(.181f,.616f,-.176f),.019f,12);
        // Open toe box. The leg well stays hollow right up to the far wall.
        Part(XlrMocha,0,-.434f,.981f,.427f,.092f,.33f);
        for(int j=-1;j<=1;j+=2){
            var turn=q*Quaternion.Euler(0,90*s*j,0);
            Upholstery(XlrStone,P(.208f*j,-.089f,.955f),turn,.351f,.735f,.027f,.052f,0);
            Rod(Steel,P(.187f*j,-.39f,.86f),P(.187f*j,-.12f,1.058f),.014f,8);
            Rod(Al,P(.171f*j,-.357f,.874f),P(.198f*j,-.357f,.874f),.016f,8);
        }
        Part(XlrMocha,0,-.115f,.973f,.411f,.026f,.292f);
        XlrPad(XlrWool,P(0,-.053f,.981f),pan,.389f,.273f,.105f,.029f,.003f);
        XlrPad(XlrWood,P(0,.291f,.942f),pan,.459f,.347f,.024f,.059f,0);
        Upholstery(XlrMocha,P(0,.271f,.939f),pan,.448f,.332f,.021f,.055f,0);
        Upholstery(XlrIvory,P(0,.486f,1.083f),q,.489f,.453f,.076f,.058f,0);
        XlrMonitor(index,P(0,.518f,1.037f),yaw,0,true,true);
        Upholstery(XlrMocha,P(0,.346f,1.036f),q,.351f,.065f,.029f,.019f,0);
        Part(Bakelite,0,.351f,1.02f,.274f,.028f,.006f);
        Part(Al,0,.355f,1.016f,.218f,.007f,.005f);
        Part(XlrLight,-.152f,.346f,1.02f,.009f,.006f,.004f);
        XlrConsole(index,P,q,pan,yaw,s);
    }

    // The aisle view sees the next passenger's storage niche on the
    // reverse of the monitor. Return the shell around both vertical edges
    // instead of projecting a full-width rectangular shelf into the aisle.
    void XlrConsole(int id,System.Func<float,float,float,Vector3> p,Quaternion q,Quaternion pan,float yaw,int s)
    {
        bool first=XlrSeats.Number(id)==1;
        var back=q*Quaternion.Euler(0,180,0);
        var side=q*Quaternion.Euler(0,s*90,0);
        Vector3 Shell(float u,float v,float offset){
            float t=2*u-1,k=Mathf.Pow(Mathf.Abs(t),8);
            float h=Mathf.Lerp(-.461f,.732f-.051f*k,v);
            return p(t*(.226f+.017f*v),h,1.148f-.063f*k+offset);
        }
        Grid(XlrLiner,16,5,(u,v)=>Shell(u,v,0),s<0);
        Grid(XlrStone,16,1,(u,v)=>Shell(u,.032f+.014f*v,.002f),s<0);
        for(int k=0;k<2;k++){
            Grid(XlrIvory,2,6,(u,v)=>Shell(k,v,-.046f*u),k==0?s>0:s<0);
            Grid(XlrStone,2,5,(u,v)=>Shell(k==0?.026f*u:1-.026f*u,v,.001f),k==0?s<0:s>0);
        }
        Grid(XlrIvory,16,1,(u,v)=>Shell(u,1,-.055f*v),s<0);
        // The warm cove wash is baked into one reusable tile, no per-seat light.
        int from=vertices.Count;
        Grid(XlrWash,8,1,(u,v)=>p((u-.5f)*.402f,.31f+v*.385f,1.152f-.02f*Mathf.Pow(Mathf.Abs(2*u-1),8)),s<0);
        CutCloth(from,p(0,.309f,1.152f),q,.39f,8);
        Upholstery(XlrIvory,p(0,.713f,1.112f),pan,.46f,.135f,.047f,.052f,0);
        Box(XlrLight,p(0,.689f,1.166f),V(.337f,.007f,.018f),q);
        // Bevelled cheek and an inlaid, backlit identifier on each return.
        string number=XlrSeats.Number(id).ToString()+XlrSeats.Letter(id);
        var badge=p(-.225f,.224f,.933f);
        Upholstery(Steel,badge,side,.169f,.078f,.012f,.018f,0);
        Upholstery(XlrMocha,badge+side*V(0,0,-.007f),side,.158f,.067f,.005f,.014f,0);
        Legend(number,badge+side*V(0,0,-.011f),.04f,XlrLight,0,yaw+s*90);
        var cap=p(-.055f,.737f,1.102f);
        Upholstery(XlrMocha,cap,pan,.101f,.071f,.005f,.009f,0);
        Legend(number,cap+V(0,.003f,0),.031f,XlrLight,90,yaw+180);
        // Shorter table ahead of row one, which abuts the forward monument.
        float span=first?.075f:.222f;
        Vector3 Edge(float u,float v,float h){
            float k=2*u-1;
            float depth=1.123f+v*(span-.025f*Mathf.Pow(Mathf.Abs(k),10));
            float outer=Mathf.Max(-.202f,(depth-1.148f)*.936f-.19f);
            return p(Mathf.Lerp(outer,.218f,u),h,depth);
        }
        from=vertices.Count;
        Grid(XlrWood,12,5,(u,v)=>Edge(u,v,.278f),s>0);
        CutCloth(from,p(0,.278f,1.14f),pan,.525f);
        Grid(XlrStone,12,1,(u,v)=>Edge(u,1,.249f+.029f*v),s<0);
        Grid(XlrMocha,12,5,(u,v)=>Edge(u,v,.249f),s<0);
        for(int k=0;k<2;k++)
            Grid(XlrStone,5,1,(u,v)=>Edge(k,u,.249f+.029f*v),k==0?s<0:s>0);
        // Raised retaining rail, universal socket, two charge ports.
        Upholstery(XlrIvory,p(0,.358f,1.181f),back,.391f,.079f,.026f,.018f,0);
        Box(Guard,p(.115f,.358f,1.196f),V(.074f,.055f,.007f),q);
        for(int j=-1;j<=1;j+=2){
            Box(Steel,p(.115f+j*.013f,.365f,1.2f),V(.006f,.016f,.003f),q);
            Box(Guard,p(.035f,.356f+j*.011f,1.196f),V(.025f,.009f,.005f),q);
        }
        // Headset suspended from its hook. Both earpads meet the band.
        var hook=p(.061f,.651f,1.173f);
        Box(Steel,hook,V(.032f,.032f,.053f),q);
        Grid(Guard,18,1,(u,v)=>{
            float a=(u*1.18f-.09f)*Mathf.PI;
            return p(.061f+(.073f+.009f*v)*Mathf.Cos(a),.559f+(.092f+.009f*v)*Mathf.Sin(a),1.198f);
        },s>0);
        for(int j=-1;j<=1;j+=2){
            var e=p(.061f+.055f*j,.517f,1.195f);
            Upholstery(Guard,e,back,.071f,.098f,.031f,.034f,.003f);
            Upholstery(Steel,e+q*V(0,0,.017f),back,.045f,.074f,.012f,.022f,.001f);
        }
        Box(0x992c30,p(.061f,.558f,1.205f),V(.04f,.022f,.012f),q);
    }
}
