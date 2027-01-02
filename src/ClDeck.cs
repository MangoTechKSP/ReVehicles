using UnityEngine;

// Classic EFIS, conventional 737-300 or dual electronic -400/-500 engine panel.
// All centres are shared between the fitted cases and the atlas glass.
internal sealed partial class Jet
{
    const float ClGlass=18.084f;
    bool ClEis=>cl400||cl500;
    string ClModel=>cl500?"737-500":cl400?"737-400":"737-300";
    string ClEngineType=>cl400?"CFM56-3B2":"CFM56-3B1";
    static Vector3 ClTube(int s,int row)=>V(.52f*s,.282f-.171f*row,ClGlass);
    static Vector3 ClFlightFace(int s,int i)=>V(.52f*s+(i%2==0?-.156f:.156f),
        i<2?.257f:.125f,ClGlass);
    static float ClFlightRadius(int i)=>i==0?.058f:i==1?.047f:i==2?.045f:.043f;
    static Vector3 ClEngineFace(int column,int row)=>V(-.099f+column*.064f,
        .300f-row*.065f,ClGlass-.006f);
    static Vector3 ClSpare(int i)=>V(-.268f+i*.086f,.254f,ClGlass);
    static Vector3 ClFlapFace=>V(.116f,.367f,ClGlass);
    static Vector3 ClLeadingLamp(int row)=>V(.264f,.365f-.027f*row,18.095f);
    static Vector3 ClCaution(int s,int i)=>V(s*(.312f+i*.040f),.373f,18.098f);
    void ClDetailPass()
    {
        MaxDetailPass();
        if(cl500)FiveFittings();
        for(int s=-1;s<=1;s+=2){
            var plate=V(s*.867f,.282f,18.126f);
            Box(Plate,plate,V(.118f,.156f,.054f));
            SevenClock(s,plate);
            var p=V(.868f*s,.134f,18.123f);
            Box(Plate,p,V(.112f,.12f,.051f));
            Legend("INSTRUMENT",p+V(0,.045f,-.027f),.007f);
            Legend("SOURCE",p+V(0,.034f,-.027f),.006f);
            Dial(p.x,p.y,18.095f,.012f,Trim);
            Legend("BOTH 1    BOTH 2",p+V(0,-.038f,-.027f),.0057f);
            Legend("NORMAL",p+V(0,.023f,-.027f),.0052f);
        }
    }
    void ClCase(Vector3 p,float r,bool adjust=false)
    {
        // Raised rim, recessed black dial surround and circular glass mask.
        float a=r+.0046f;
        Box(Plate,p+V(0,0,.019f),V(2*a,2*a,.027f));
        Rod(Trim,p+V(0,0,.007f),p+V(0,0,.0035f),r+.0038f,24);
        Rod(Bakelite,p+V(0,0,.0035f),p+V(0,0,.0006f),r+.0024f,28);
        RoundMask(p,r);
        if(original)OriginalBezel(p,r,adjust);
        if(!adjust)return;
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Fastener(p+V(i*r*.91f,j*r*.91f,.0052f),.0028f);
        var k=p+V(-r*.78f,-r*.78f,.002f);
        Rod(Bakelite,k,k-V(0,0,.008f),.0074f,14);
        Rod(Trim,k-V(0,0,.008f),k-V(0,0,.017f),.0053f,12);
    }
    void ClCrt(int s,int row)
    {
        var p=ClTube(s,row);
        Box(Trim,p+V(0,0,.042f),V(.18f,.167f,.073f));
        Box(Plate,p+V(0,0,.008f),V(.174f,.16f,.012f));
        Box(Guard,p+V(0,0,.003f),V(.16f,.15f,.004f));
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){
            Fastener(p+V(.083f*a,.075f*b,.0018f),.003f);
            // Rounded corners on the inner CRT aperture, not on the bezel.
            Grid(Guard,8,1,(u,v)=>{
                float theta=Mathf.PI*.5f*u,x=Mathf.Cos(theta),y=Mathf.Sin(theta);
                float r=Mathf.Lerp(.011f,.0116f/Mathf.Max(x,y),v);
                return p+V(a*(.062f+x*r),b*(.057f+y*r),-.0007f);
            },a*b<0);
        }
        Box(Bakelite,p+V(0,.074f,-.001f),V(.14f,.004f,.009f));
        Box(Trim,p+V(0,-.075f,.001f),V(.046f,.005f,.005f));
        for(int j=-1;j<=1;j+=2)Box(Guard,p+V(.018f*j,-.075f,-.002f),V(.009f,.003f,.002f));
    }
    void ClMainPanel()
    {
        for(int s=-1;s<=1;s+=2){
            Box(Slate,V(.537f*s,.214f,18.138f),V(.535f,.38f,.056f));
            for(int j=0;j<2;j++)ClCrt(s,j);
            // Airspeed and RMI always sit left of the CRT stack, altitude
            // and vertical speed right of it, including on the F/O side.
            for(int i=0;i<4;i++)ClCase(ClFlightFace(s,i),ClFlightRadius(i),true);
            for(int i=0;i<3;i++){
                var p=ClCaution(s,i);
                Box(Plate,p+V(0,0,.01f),V(.04f,.043f,.019f));
                Box(Guard,p+V(0,0,.002f),V(.034f,.029f,.003f));
                if(!cl500)Legend(i==0?"A/P":i==1?"A/T":"FMC",p+V(0,-.004f,-.0004f),.006f,Trim);
            }
            var id=V(.695f*s,.364f,18.108f);
            Box(Bakelite,id,V(.126f,.037f,.012f));
            Legend(ClModel,id+V(0,.006f,-.0065f),.0092f);
            Legend(ClEngineType,id+V(0,-.007f,-.0065f),.0074f);
            for(int j=-1;j<=1;j+=2)Fastener(id+V(.055f*j,0,-.0064f),.0024f);
            Box(Guard,V(.522f*s,.38f,18.11f),V(.129f,.019f,.015f));
            if(!cl500)Legend(s<0?"SPEED BRAKE ARMED":"SPEED BRAKE EXT",V(.522f*s,.38f,18.102f),.0062f,Trim);
        }
        // Standby airspeed/altitude and artificial horizon to the left of P2.
        Box(Slate,V(-.228f,.219f,18.13f),V(.156f,.36f,.05f));
        ClCase(ClSpare(0),.038f,true);
        ClCase(ClSpare(1),.038f,true);
        ClCase(V(-.182f,.148f,ClGlass),.033f);
        Box(Guard,V(-.264f,.154f,18.101f),V(.071f,.08f,.011f));
        Legend("FLAP DETENTS",V(-.264f,.18f,18.095f),.0055f);
        for(int j=0;j<4;j++)Legend(JetModel.Positions[2*j+1]+"  /  "+JetModel.Positions[2*j+2],
            V(-.264f,.167f-.012f*j,18.095f),.005f);
        if(ClEis)FourEnginePanel();else ClEnginePanel();
        ClGearPanel();
    }
    void ClGearPanel()
    {
        for(int i=0;i<2;i++)
            Box(Guard,ClLeadingLamp(i)+V(0,0,.011f),V(.049f,.025f,.021f));
        Box(Slate,V(.192f,.225f,18.13f),V(.098f,.346f,.052f));
        for(int i=-1;i<=1;i++){
            var p=NGGearLight(i);
            Box(Bakelite,p+V(0,0,.01f),V(.028f,.019f,.017f));
            Legend(i==0?"N":i<0?"L":"R",p+V(0,.012f,.004f),.005f);
        }
        Legend("LANDING GEAR",V(.192f,.324f,18.102f),.0068f);
        Box(Guard,V(.192f,.19f,18.098f),V(.032f,.194f,.016f));
        for(int i=-1;i<=1;i++){
            var p=V(.192f,.187f+.062f*i,18.095f);
            Legend(i<0?"DN":i==0?"OFF":"UP",p+V(.031f,0,0),.007f);
            Box(Letter,p-V(.021f,0,0),V(.008f,.002f,.001f));
        }
        Legend("OVRD",V(.194f,.074f,18.102f),.006f);
        Dial(.163f,.087f,18.101f,.0075f,Knob);
        // No lower multifunction display. Aft-facing switch bank and
        // manual stabilizer cutout guards between the two control units.
        var q=Quaternion.Euler(50,0,0);
        Box(Slate,NGLower(0,-.023f,0),V(.328f,.179f,.049f),q);
        for(int j=-1;j<=1;j+=2){
            var p=NGLower(.059f*j,.018f,.032f);
            Box(Guard,p,V(.091f,.047f,.009f),q);
            Legend(j<0?"STAB TRIM":"AUTOPILOT",p+q*V(0,.014f,-.005f),.006f,Letter,50);
            for(int i=-1;i<=1;i+=2)
                Box(Trim,p+q*V(.021f*i,-.005f,-.009f),V(.021f,.015f,.015f),q);
        }
    }
    void ClEnginePanel()
    {
        for(int j=0;j<2;j++){
            var plate=V(-.067f+.128f*j,.2f,18.129f);
            Box(j==0?Trim:Plate,plate,V(.127f,.274f,.059f));
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                Fastener(plate+V(.058f*a,.132f*b,-.03f),.0027f);
        }
        for(int c=0;c<4;c++)for(int r=0;r<4;r++)
            ClCase(ClEngineFace(c,r),c<2?.0268f:.025f);
        var plateTop=V(-.023f,.366f,18.126f);
        Box(Slate,plateTop,V(.207f,.061f,.049f));
        Legend("ENG 1      ENG 2",plateTop+V(-.042f,.02f,-.025f),.006f);
        for(int j=0;j<2;j++){
            var p=plateTop+V(-.076f+j*.065f,-.003f,-.029f);
            Box(Guard,p,V(.059f,.019f,.008f));
            Legend("REVERSER",p-V(0,0,.0045f),.0054f,Trim);
        }
        Dial(.041f,.365f,18.101f,.009f);
        Legend("N1 SET",V(.041f,.343f,18.10f),.0058f);
        ClCase(ClFlapFace,.031f);
    }

    void ClModePanel()
    {
        Box(0x68737d,Mcp(0,.469f,17.998f),V(.787f,.122f,.048f));
        for(int j=-2;j<=2;j++){
            float x=.148f*j;
            bool course=Mathf.Abs(j)==2;
            Box(Guard,Mcp(x,.491f,17.972f),V(.084f,.031f,.009f));
            Legend(course?"COURSE":j<0?"IAS / MACH":j==0?"HEADING":"ALTITUDE",Mcp(x,.518f,17.973f),.007f);
            Dial(x,.444f,17.973f+McpDepth,course?.013f:.015f,course?Trim:Knob);
            for(int k=0;k<8;k++){
                float t=Tau*k/8;
                Box(Bakelite,Mcp(x+.015f*Mathf.Sin(t),.444f+.015f*Mathf.Cos(t),17.953f),
                    V(.0017f,.0017f,.015f),Quaternion.Euler(0,0,-45*k));
            }
        }
        string[] labels={"N1","SPEED","LVL CHG","HDG SEL","VOR LOC","APP","ALT HLD","V/S","CMD A","DISC"};
        for(int i=0;i<labels.Length;i++){
            float x=(i/2-2)*.148f+(i%2==0?-.048f:.048f);
            var key=Mcp(x,.442f,17.963f);
            Box(Trim,key,V(.038f,.034f,.017f));
            Box(Bakelite,key-V(0,0,.009f),V(.034f,.03f,.014f));
            Legend(labels[i],key-V(0,.004f,.0166f),.0055f);
            Box(Plate,key+V(0,.008f,-.0166f),V(.022f,.0035f,.001f));
        }
        for(int s=-1;s<=1;s+=2){
            for(int i=-1;i<=1;i+=2)Fastener(Mcp(.382f*s,.469f+.049f*i,17.973f),.0036f);
            var p=Mcp(.418f*s,.462f,17.983f);
            Box(Plate,p,V(.046f,.095f,.033f));
            Legend("F/D",p+V(0,.034f,-.017f),.0062f);
            Rod(Trim,p-V(0,0,.016f),p+V(0,-.014f,-.038f),.0045f,10);
            Box(Knob,p+V(0,-.014f,-.038f),V(.015f,.009f,.009f));
            for(int j=0;j<6;j++){
                var w=Mcp(s*(.618f+.046f*(j%3)),.45f+.025f*(j/3),18.002f);
                Box(Guard,w,V(.044f,.024f,.02f));
                Legend(new[]{"FLT CTL","ELEC","IRS","FUEL","HYD","AIR"}[j],w-V(0,0,.011f),.0059f,0xb49c71);
            }
        }
        Hot(Command.Guide,"Aircraft tutorial",Mcp(-.668f,.465f,17.992f),V(.14f,.066f,.031f));
    }

    void ClEfisControls(int s)
    {
        // Keep both live EFIS dimmers clear of the inboard CDU lip.
        string[] legends={"MAP","ADI","HSI","CTR","PANEL","FLOOD"};
        for(int i=0;i<6;i++){
            float x=s*(.468f+.083f*i+(i==1?.039f:0));
            var p=V(x,-.04f,18.11f);
            Legend(legends[i],p+V(0,.036f,0),.0072f);
            if(i==3){
                Box(Guard,p-V(0,0,.006f),V(.043f,.034f,.018f));
                Legend("ARC",p-V(0,.004f,.0156f),.007f);
                Hot(s<0?Command.ClMapL:Command.ClMapR,"EHSI | arc / full compass",p-V(0,0,.014f),V(.05f,.044f,.026f));
                continue;
            }
            bool dimmer=i==1||i==2;
            Dial(x,p.y,p.z,.013f,dimmer?Knob:Trim);
            Legend("BRT",p-V(0,.035f,0),.006f);
            if(dimmer){
                var action=i==1?(s<0?Command.ClAdiL:Command.ClAdiR):(s<0?Command.ClHsiL:Command.ClHsiR);
                Hot(action,(s<0?"Captain ":"F/O ")+legends[i]+" brightness",p-V(0,0,.018f),V(.053f,.046f,.034f));
            }
        }
    }

    void ClElectricMeters(float x)
    {
        for(int i=-1;i<=1;i+=2){
            var p=RoofPoint(x+.032f*i,16.966f,.005f);
            Box(Guard,p,V(.058f,.011f,.059f));
            Rod(Trim,p-V(0,.005f,0),p-V(0,.008f,0),.026f,16);
            Rod(Bakelite,p-V(0,.008f,0),p-V(0,.01f,0),.024f,20);
            for(int j=-5;j<=5;j++){
                float t=j*.216f;
                Box(Knob,p+V(.02f*Mathf.Sin(t),-.0106f,-.02f*Mathf.Cos(t)),
                    V(.0014f,.0009f,.004f),Quaternion.Euler(0,-t*Mathf.Rad2Deg,0));
            }
            Legend(i<0?"DC":"AC",p+V(0,-.0108f,.006f),.006f,Knob,-90);
        }
    }
    void ClPressureRollers(float x)
    {
        var p=RoofPoint(x,17.468f,.005f);
        Box(Guard,p,V(.077f,.011f,.027f));
        for(int j=-2;j<=2;j++){
            Box(Plate,p+V(j*.014f,-.006f,0),V(.012f,.003f,.021f));
            Box(Trim,p+V(j*.014f,-.008f,0),V(.007f,.001f,.0015f));
        }
    }
}
