using UnityEngine;

// 737-200 Advanced. Mechanical P1/P3, Sperry-style glareshield, twin
// five-instrument JT8D stacks and the later dual control-unit installation.
internal sealed partial class Jet
{
    internal bool originalReverseRequested,originalReverseRecovering;
    internal float originalReverseExtension,originalReversePower;
    Transform reverseHandles;
    int originalReverseKey=-1;
    int originalLeftBug,originalRightBug;
    float originalTestEnd;
    static Vector3 OriginalAxis(int side,int row)=>V(side*.52f,.275f-row*.153f,ClGlass);
    static Vector3 OriginalEngineDial(int engine,int row)=>V(-.1f+.063f*engine,.348f-.063f*row,ClGlass-.005f);
    static Vector3 OriginalOil(int engine,int row)=>V(.026f+.061f*engine,.286f-.063f*row,ClGlass);
    static Vector3 OriginalRevLamp(int i)=>V(-.1f+.063f*i,.393f,18.09f);
    static Vector3 OriginalClock(int s)=>V(.865f*s,.278f,ClGlass);
    static Vector3 OriginalBadge(int s)=>V(.521f*s,.382f,18.097f);
    static Vector3 OriginalTest=>V(-.865f,.134f,18.096f);
    static Vector3 OriginalSpeedSet(int s)=>ClFlightFace(s,0)+V(-.04524f,-.04524f,-.013f);

    internal void OriginalAction(Command action,int sign)
    {
        if(!original)return;
        // Movable speed bugs are crew references. No automatic V-speed
        // calculation, coupling to guidance or default dispatch setting.
        switch(action){
            case Command.OriginalBugL:originalLeftBug=OriginalBug(originalLeftBug,sign);break;
            case Command.OriginalBugR:originalRightBug=OriginalBug(originalRightBug,sign);break;
            case Command.OriginalTest:originalTestEnd=sign>0?Time.time+3:0;break;
            default:return;
        }
        nextInstrument=0;
    }
    static int OriginalBug(int old,int direction)=>direction>0?Mathf.Min(450,old==0?80:old+5):old<=80?0:old-5;
    void OriginalHandle(Vector3 pivot)
    {
        var joint=pivot+V(0,.141f,.009f);
        reverseHandles=Begin("JT8D reverse levers",quadrant,joint,pivot);
        for(int s=-1;s<=1;s+=2){
            var knee=joint+V(s*.029f,.011f,.036f);
            var top=joint+V(s*.029f,.064f,.053f);
            Rod(Chrome,joint+V(.018f*s,0,0),joint+V(.041f*s,0,0),.012f,16);
            Rod(Trim,joint+V(.029f*s,0,0),knee,.008f,10);
            Rod(Slate,knee,top,.009f,12);
            Rod(Trim,top-V(.019f*s,0,0),top+V(.054f*s,0,0),.015f,20);
            Rod(Knob,top-V(.017f*s,0,0),top+V(.05f*s,0,0),.0157f,20);
            Rod(Guard,top+V(.054f*s,0,0),top+V(.055f*s,0,0),.008f,14);
            Box(Plate,top+V(.013f*s,.009f,-.011f),V(.039f,.009f,.0048f));
            Legend("REV",top+V(.013f*s,.009f,-.0138f),.0066f);
        }
        originalReverseKey=switches.Count;
        Hot(Command.OriginalReverse,"Reverse thrust | both JT8D levers",joint+V(0,.064f,.053f),
            V(.145f,.032f,.032f),quadrant);
        OriginalReverseLever(originalReverseExtension);
    }
    void OriginalReverseLever(float extension)
    {
        originalReverseExtension=Mathf.Clamp01(extension);
        if(!reverseHandles)return;
        float travel=originalReverseExtension;
        reverseHandles.localRotation=Quaternion.Euler(-travel*(43+20*Mathf.Clamp01(originalReversePower)),0,0);
        // The common throttle quadrant and reverse paddles pivot separately.
        // Track the grip itself so it cannot mask the adjacent flap handle.
        var key=switches[originalReverseKey];
        key.center=key.pivot+reverseHandles.localPosition+reverseHandles.localRotation*V(0,.064f,.053f);
        switches[originalReverseKey]=key;
    }

    void OriginalModePanel()
    {
        Box(0x5a6266,Mcp(0,.469f,17.998f),V(.787f,.122f,.048f));
        for(int j=-2;j<=2;j++){
            float x=.148f*j;
            var p=Mcp(x,.467f,17.973f);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                Fastener(p+V(.068f*a,.051f*b,0),.0027f);
            if(j<2)Box(Plate,p+V(.074f,0,0),V(.0018f,.119f,.0014f));
            if(Mathf.Abs(j)==2){
                Legend(j<0?"FLIGHT DIRECTOR":"AUTOPILOT",p+V(0,.045f,0),.007f);
                for(int k=-1;k<=1;k+=2){
                    var slot=p+V(.036f*k,0,0);
                    Rod(Guard,slot,slot-V(0,0,.009f),.018f,16);
                    Box(Bakelite,slot-V(0,0,.009f),V(.021f,.055f,.008f));
                    Rod(Trim,slot,slot+V(0,-.013f,-.032f),.0051f,10);
                    Box(Knob,slot+V(0,-.014f,-.035f),V(.029f,.011f,.012f));
                    Legend(j<0?k<0?"MODE":"NAV":k<0?"CMD":"DISC",slot+V(0,-.04f,0),.0066f);
                }
            }else{
                Legend(j<0?"SPEED GS":j==0?"HEADING":"ALTITUDE",p+V(0,.046f,0),.007f);
                Box(Guard,p+V(0,.024f,-.002f),V(.085f,.032f,.009f));
                Dial(x,.444f,17.973f+McpDepth,.015f);
                for(int k=-3;k<=3;k++){
                    var q=Quaternion.Euler(0,0,k*28);
                    Box(Knob,p+V(0,-.023f,0)+q*V(0,.025f,0),V(.0016f,.004f,.001f),q);
                }
                for(int k=-1;k<=1;k+=2){
                    var key=p+V(.049f*k,-.02f,-.005f);
                    Box(Plate,key,V(.027f,.029f,.015f));
                    Box(Guard,key-V(0,0,.008f),V(.023f,.023f,.01f));
                    Legend(k<0?"SEL":"HOLD",key-V(0,.0023f,.0135f),.0056f);
                }
            }
        }
        for(int s=-1;s<=1;s+=2){
            var rail=Mcp(.662f*s,.467f,18.004f);
            Box(Plate,rail,V(.144f,.072f,.025f));
            for(int i=0;i<6;i++){
                var p=rail+V(.044f*((i%3)-1),.024f*(i/3)-.012f,-.014f);
                Box(Guard,p,V(.042f,.021f,.009f));
                Legend(new[]{"FLT CTL","ELEC","FUEL","ICE","HYD","AIR"}[i],p-V(0,0,.005f),.0061f,0xab8855);
            }
        }
        Hot(Command.Guide,"Aircraft tutorial",Mcp(-.662f,.467f,17.987f),V(.144f,.071f,.032f));
    }

    // The instrument glass is set below a rolled lip. Keep a clear aperture
    // for the printed scales and use the same baked mesh as the dial case.
    void OriginalBezel(Vector3 p,float radius,bool adjust)
    {
        int n=radius>.04f?64:40;
        Vector3 Rim(float u,float r,float depth)=>p+V(r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u),depth);
        float inside=radius*.96f,outer=radius+.0021f;
        Grid(Bakelite,n,5,(u,v)=>{
            float a=(v-.5f)*Mathf.PI;
            float r=Mathf.Lerp(inside,outer,.5f+.5f*Mathf.Sin(a));
            return Rim(u,r,-.0003f-.0023f*Mathf.Cos(a));
        });
        Grid(0x696c68,n,1,(u,v)=>Rim(u,inside+.00035f+.00047f*v,-.00235f));
        if(!adjust){
            for(int side=-1;side<=1;side+=2)
                Fastener(p+V(radius*.91f*side,radius*.91f,.0049f),.00185f);
        }
    }

    void OriginalPanel()
    {
        for(int s=-1;s<=1;s+=2){
            Box(0x525962,V(.537f*s,.214f,18.138f),V(.535f,.38f,.056f));
            for(int row=0;row<2;row++){
                var p=OriginalAxis(s,row);
                CastPanel(Plate,p+V(0,0,.023f),V(.147f,.148f,.042f),Quaternion.identity,.008f);
                ClCase(p,.065f,true);
                Rod(Guard,p+V(.052f,-.052f,.003f),p+V(.052f,-.052f,-.012f),.0072f,16);
                Rod(Trim,p+V(.052f,-.052f,-.012f),p+V(.052f,-.052f,-.017f),.0064f,16);
                for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                    Fastener(p+V(.067f*a,.067f*b,.0013f),.0023f);
            }
            for(int i=0;i<4;i++)ClCase(ClFlightFace(s,i),ClFlightRadius(i),true);
            var peg=OriginalSpeedSet(s);
            Rod(Knob,peg,peg-V(0,0,.01f),.0068f,16);
            Hot(s<0?Command.OriginalBugL:Command.OriginalBugR,
                (s<0?"Captain":"F/O")+" EAS reference | 5 kt",peg,V(.04f,.04f,.041f));
            var badge=OriginalBadge(s);
            Box(Guard,badge+V(0,0,.006f),V(.143f,.033f,.011f));
            for(int k=-1;k<=1;k++)Box(Plate,badge+V(k*.046f,0,0),V(.044f,.028f,.003f));
            var id=V(s*.692f,.365f,18.102f);
            Box(Plate,id,V(.123f,.046f,.013f));
            Legend("737-200 ADV",id+V(0,.008f,-.007f),.009f,Knob);
            Legend("JT8D-17",id+V(0,-.008f,-.007f),.0075f,Knob);
            for(int j=-1;j<=1;j+=2)Fastener(id+V(.053f*j,0,-.007f),.0025f);
        }
        Box(Slate,V(-.225f,.219f,18.132f),V(.157f,.36f,.048f));
        ClCase(ClSpare(0),.038f,true);
        ClCase(ClSpare(1),.038f,true);
        ClCase(V(-.182f,.148f,ClGlass),.033f);
        ClCase(V(-.264f,.148f,ClGlass),.033f);
        Box(Guard,V(-.222f,.343f,18.102f),V(.136f,.05f,.014f));
        Legend("STANDBY",V(-.222f,.351f,18.094f),.0073f);
        Legend("AIR DATA    ATT",V(-.222f,.334f,18.094f),.0061f);
        Box(0x8a8782,V(-.0685f,.229f,18.128f),V(.133f,.368f,.056f));
        Box(Plate,V(.057f,.229f,18.128f),V(.118f,.345f,.055f));
        for(int i=0;i<2;i++){
            for(int j=0;j<5;j++)ClCase(OriginalEngineDial(i,j),.0265f);
            for(int j=0;j<4;j++)ClCase(OriginalOil(i,j),.024f);
            var p=OriginalRevLamp(i);
            Box(Bakelite,p+V(0,0,.006f),V(.061f,.024f,.011f));
            for(int j=-1;j<=1;j+=2)Fastener(V(-.0685f+.06f*j,.054f+.346f*i,18.0985f),.0023f);
        }
        ClCase(ClFlapFace,.031f);
        ClGearPanel();
    }
    void OriginalDetailPass()
    {
        MaxDetailPass();
        for(int s=-1;s<=1;s+=2){
            var clock=OriginalClock(s);
            Box(Plate,clock+V(0,0,.052f),V(.128f,.163f,.062f));
            ClCase(clock,.051f,true);
            var key=clock+V(.038f,-.061f,.008f);
            Rod(Guard,key,key-V(0,0,.015f),.01f,14);
            Rod(Knob,key-V(0,0,.015f),key-V(0,0,.021f),.008f,16);
            Legend("CHR",key+V(-.028f,0,.012f),.008f);
            Hot(s<0?Command.NgClockLeft:Command.NgClockRight,
                (s<0?"Captain":"F/O")+" CHR | start / stop / reset",key-V(0,0,.013f),V(.042f,.034f,.033f));
            var p=V(.865f*s,.134f,18.116f);
            Box(Plate,p,V(.128f,.118f,.038f));
            if(s<0){
                Legend("LIGHTS",p+V(0,.036f,-.02f),.008f);
                Legend("TEST",p+V(0,-.035f,-.02f),.008f);
                Rod(Trim,OriginalTest,OriginalTest-V(0,0,.009f),.017f,16);
                Rod(Knob,OriginalTest-V(0,0,.009f),OriginalTest-V(0,0,.021f),.013f,22);
                Hot(Command.OriginalTest,"Panel lights test | 3 seconds",OriginalTest-V(0,0,.015f),V(.048f,.047f,.034f));
            }else{
                Legend("INSTRUMENTS",p+V(0,.039f,-.02f),.0069f);
                Dial(p.x,p.y,18.095f,.013f);
                Legend("NORMAL",p+V(0,.026f,-.02f),.0056f);
                Legend("BOTH 1    BOTH 2",p+V(0,-.036f,-.02f),.0058f);
            }
        }
    }
    void OriginalLights(int s)
    {
        string[] lights={"PANEL","FLOOD","COMPASS","MAP","CHART","FOOT"};
        for(int i=0;i<6;i++){
            var p=V(s*(.468f+.083f*i),-.04f,18.11f);
            Legend(lights[i],p+V(0,.036f,0),.0073f);
            Dial(p.x,p.y,p.z,.013f,i<2?Knob:Trim);
            Legend("BRT",p-V(0,.035f,0),.006f);
        }
    }
}
