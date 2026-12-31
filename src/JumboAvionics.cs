using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The 747 replaces the narrow-body atlas layout. Both pilots see the same
// flight data, but the two chronometers, three standby faces and lower EICAS
// have separate regions. One material and one renderer cover all emissive glass.
internal sealed partial class Jet
{
    const int JumboAtlasWidth=1536;
    List<Vector3> jScreenVertices;
    List<Vector2> jScreenUV;
    List<int> jScreenIndices;

    void JScreen(Vector3 p,float width,float height,int x,int y,int w,int h,float tilt)
    {
        if(jScreenVertices==null){
            jScreenVertices=new List<Vector3>(128);
            jScreenUV=new List<Vector2>(128);
            jScreenIndices=new List<int>(192);
        }
        int start=jScreenVertices.Count;
        var q=Quaternion.Euler(tilt,0,0);
        for(int i=0;i<4;i++){
            int u=i/2,v=i==1||i==2?1:0;
            jScreenVertices.Add(p+q*V((u-.5f)*width,(v-.5f)*height,0));
            jScreenUV.Add(new Vector2((x+.5f+u*(w-1))/JumboAtlasWidth,(y+.5f+v*(h-1))/H));
        }
        jScreenIndices.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
    }

    void JumboGlass()
    {
        var displays=new GameObject(intercontinental?"747-8 flight instruments":"747-400 flight instruments");
        displays.transform.SetParent(cabin,false);
        var mesh=new Mesh{name="747 six DUs and auxiliary instruments"};
        mesh.SetVertices(jScreenVertices);
        mesh.SetUVs(0,jScreenUV);
        mesh.SetTriangles(jScreenIndices,0);
        mesh.RecalculateNormals();
        if(Application.isPlaying)mesh.UploadMeshData(true);
        jScreenVertices=null;jScreenUV=null;jScreenIndices=null;
        displays.AddComponent<MeshFilter>().sharedMesh=mesh;
        glassMat=new Material(Shader.Find("Unlit/Texture")??Shader.Find("KSP/Unlit")??Shader.Find("Standard"));
        W=JumboAtlasWidth;
        atlas=new Texture2D(W,H,TextureFormat.RGBA32,false){
            name="747 instruments",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        ink=new Color32[W*H];
        glassMat.mainTexture=atlas;
        var renderer=displays.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=glassMat;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static string JHeading(float degrees)=>(Mathf.RoundToInt(Mathf.Repeat(degrees,360))%360).ToString("000");
    static string JFrequency(int khz)=>(khz/1000f).ToString("F3",CultureInfo.InvariantCulture);
    static string JNumber(float value)=>value>=0&&value<1000000?Mathf.RoundToInt(value).ToString():"---";
    static string JPercent(float value)=>value>=0&&value<=1.3f?(100*value).ToString("F1",CultureInfo.InvariantCulture):"---";
    void JC(int x,int y,string t,int color,int scale=2)=>Word(x+scale/2-t.Length*scale*2,y,t,color,scale);
    void JFrame(int x,int y,int w,int h,int color)
    {
        Fill(x,y,w,1,color);Fill(x,y+h-1,w,1,color);
        Fill(x,y,1,h,color);Fill(x+w-1,y,1,h,color);
    }

    internal void DrawJumbo(float speed,float alt,float vs,float pitch,float bank,float heading,
                            float targetSpeed,float targetAltitude,float targetHeading,bool ap,float spool,int frequency)
    {
        if(!jumbo||!atlas||(Application.isPlaying&&Time.unscaledTime<nextInstrument))return;
        nextInstrument=Time.unscaledTime+.16f;
        Fill(0,0,W,H,Cb);
        float sin=Mathf.Sin(bank*Mathf.Deg2Rad),cos=Mathf.Cos(bank*Mathf.Deg2Rad);
        int gs=Mathf.Clamp(Mathf.RoundToInt(speed*1.943844f),0,999);
        int air=Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999);
        int feet=Mathf.Clamp(Mathf.RoundToInt(alt*3.28084f),-9999,99999);
        int rate=Mathf.Clamp(Mathf.RoundToInt(vs*196.8504f),-9999,9999);
        string bug=JHeading(targetHeading);
        string selectedSpeed=Mathf.Clamp(Mathf.RoundToInt(1.943844f*targetSpeed),0,999).ToString("000");
        string selectedAlt=Mathf.Clamp(Mathf.RoundToInt(3.28084f*targetAltitude),0,99999).ToString("00000");
        JumboPFD(air,feet,rate,pitch,sin,cos,heading,selectedSpeed,selectedAlt,ap);
        JumboND(gs,heading,targetHeading,ap);
        JumboEicas();
        JumboStandby(air,feet,pitch,sin,cos);
        JumboControlDisplays(gs,heading,selectedSpeed,selectedAlt,bug,ap,frequency);
        // The controller holds ground speed. The V/S window shows actual
        // vertical speed; there is no selectable vertical-speed mode.
        JC(54,266,selectedSpeed,Cw,4);
        JC(162,266,bug,Cw,4);
        JC(270,266,(rate>0?"+":"")+rate,Cw,4);
        JC(378,266,selectedAlt,Cw,4);
        Fill(432,262,14,4,ap?Cg:0x262c26);
        JC(514,268,JFrequency(frequency),Ca,4);
        JC(642,268,JFrequency(standbyVhf),Ca,4);
        atlas.SetPixels32(ink);
        atlas.Apply(false,false);
    }

    void JumboPFD(int air,int feet,int rate,float pitch,float sin,float cos,float heading,
                  string targetSpeed,string targetAlt,bool ap)
    {
        const int x=115,y=136;
        const int tape=0x384554;
        JC(42,239,ap?"SPD":"",Cg);
        JC(126,239,ap?"HDG SEL":"",Cg);
        JC(208,239,ap?"ALT HOLD":"",Cg);
        Fill(83,234,1,18,Cw);Fill(166,234,1,18,Cw);
        JC(115,217,ap?"CMD":"MANUAL",ap?Cg:Cw);
        Word(4,216,"GS "+targetSpeed,ap?Cm:0x839198,2);
        JC(206,216,targetAlt,ap?Cm:0x839198);
        var sky=new Color32(28,106,181,255);
        var ground=new Color32(146,78,30,255);
        var horizon=new Color32(244,240,216,255);
        for(int j=-67;j<=67;j++){
            int span=j< -54||j>54?60-(Mathf.Abs(j)-54)/2:60;
            for(int i=-span;i<=span;i++){
                float off=j*cos-i*sin+pitch*2.25f;
                ink[(y+j)*W+x+i]=Mathf.Abs(off)<.9f?horizon:off>0?sky:ground;
            }
        }
        for(int j=-36;j<=36;j++){
            float d=(j*2.5f-pitch)*2.25f;
            if(j==0||Mathf.Abs(d)>42)continue;
            float l=j%4==0?20:j%2==0?11:6;
            float px=x-d*sin,py=y+d*cos;
            Trace(px-l*cos,py-l*sin,px+l*cos,py+l*sin,Cw);
        }
        for(int j=-6;j<=6;j++){
            float a=j*10*Mathf.Deg2Rad;
            float u=Mathf.Sin(a),v=Mathf.Cos(a);
            int r=j%3==0?49:53;
            Trace(x+r*u,y+r*v,x+57*u,y+57*v,Cw);
        }
        float tipX=x-48*sin,tipY=y+48*cos;
        Trace(tipX,tipY,tipX-5*sin+4*cos,tipY+5*cos+4*sin,Cw);
        Trace(tipX,tipY,tipX-5*sin-4*cos,tipY+5*cos-4*sin,Cw);
        for(int s=-1;s<=1;s+=2){
            int start=s>0?x+19:x-47;
            Fill(start,y-2,29,5,Cb);JFrame(start,y-2,29,5,Cw);
            Fill(x+19*s-1,y-7,3,8,Cw);
        }
        Fill(x-3,y-3,7,7,Cb);JFrame(x-3,y-3,7,7,Cw);
        if(caution=="STALL"){Fill(89,158,54,18,0xaf2017);JC(116,162,"STALL",Cw);}
        Fill(5,68,43,138,tape);Fill(183,68,48,138,tape);
        for(int k=-4;k<=4;k++){
            int spd=(air/10+k)*10;
            int a=y+(spd-air)*2;
            if(spd>=0&&a>=74&&a<=201){
                if(spd%20==0)JC(23,a-5,spd.ToString(),Cw);
                Fill(40,a,8,2,Cw);
            }
            int altitude=(feet/100+k)*100;
            int b=y+Mathf.RoundToInt((altitude-feet)*.2f);
            if(b>=74&&b<=201){
                Fill(183,b,6,2,Cw);
                if(altitude%200==0)JC(210,b-4,altitude.ToString(),Cw,1);
            }
        }
        Fill(2,124,49,24,Cb);JFrame(2,124,49,24,Cw);JC(25,129,air.ToString("000"),Cw,3);
        Fill(178,124,55,24,Cb);JFrame(178,124,55,24,Cw);JC(205,131,feet.ToString(),Cw);
        Fill(239,77,11,119,tape);
        for(int k=-3;k<=3;k++)Fill(237,136+k*18,8,2,Cw);
        Trace(250,136,237,136+Mathf.Clamp(rate*.013f,-57,57),Cw);
        Word(3,54,"EAS",Cc,2);JC(209,54,"FT",Cc);
        JC(219,29,"VS "+rate,Cw);
        string mach=jumboMach>=0&&jumboMach<10?jumboMach.ToString("0.000",CultureInfo.InvariantCulture):"---";
        Word(4,32,"M "+mach,Cw);
        Arc(x,-30,76,.54f,2.60f,Cw);
        for(int k=-5;k<=5;k++){
            float a=k*10*Mathf.Deg2Rad;
            Trace(x+69*Mathf.Sin(a),-30+69*Mathf.Cos(a),x+75*Mathf.Sin(a),-30+75*Mathf.Cos(a),Cw);
        }
        JC(x,13,JHeading(heading),Cw,3);JC(x,4,"TRUE",Cc,1);
    }

    void JumboND(int gs,float heading,float target,bool ap)
    {
        const int x=384,y=43;
        Word(263,239,"GS "+gs,Cw,2);JC(x,237,JHeading(heading),Cw,3);
        Word(458,239,"TRUE",Cg,2);
        for(int k=1;k<=3;k++)Arc(x,y,36*k,.12f,Mathf.PI-.12f,k==3?Cw:0x47505c);
        for(int k=0;k<72;k++){
            float off=Mathf.DeltaAngle(heading,k*5);
            if(Mathf.Abs(off)>77)continue;
            float a=off*Mathf.Deg2Rad,u=Mathf.Sin(a),v=Mathf.Cos(a);
            float r=k%2==0?99:104;
            Trace(x+u*r,y+v*r,x+u*109,y+v*109,Cw);
            if(k%6==0)JC(x+Mathf.RoundToInt(118*u),y+Mathf.RoundToInt(118*v)-4,
                k==0?"N":k==18?"E":k==36?"S":k==54?"W":(k/2).ToString(),Cw);
        }
        for(int k=0;k<11;k++)Fill(x,64+8*k,1,5,Cw);
        if(ap){
            float a=Mathf.Clamp(Mathf.DeltaAngle(heading,target),-77,77)*Mathf.Deg2Rad;
            float u=Mathf.Sin(a),v=Mathf.Cos(a);
            for(int k=16;k<=99;k+=10)Trace(x+k*u,y+k*v,x+(k+6)*u,y+(k+6)*v,Cm);
            int q=x+Mathf.RoundToInt(107*u),t=y+Mathf.RoundToInt(107*v);
            JFrame(q-4,t-4,9,9,Cm);
            JC(x,200,"HDG SEL "+JHeading(target),Cm);
        }
        // Heading-up compass only. No invented route, radio beacons or returns.
        Trace(x,y+18,x,y-11,Cw);Trace(x-12,y-2,x+12,y-2,Cw);
        Trace(x-5,y-10,x+5,y-10,Cw);
        JC(x,9,"HDG UP",Cw);
    }

    void JumboEicas()
    {
        bool transit=jGearTravel>.001f&&jGearTravel<.999f;
        bool cautionOn=transit||caution=="GEAR"||indicatedDoor>.01f||jumboCutoff!=0;
        bool warning=caution=="STALL";
        // RB211 installations normally use EPR. No inlet/exhaust pressure
        // sensors are supplied, so the four EPR windows remain unavailable.
        JC(640,238,intercontinental?"GEnx":"EPR",Cc);
        JC(640,198,"N1",Cc);
        JC(640,104,"FF KG/H",Cc);
        for(int i=0;i<4;i++){
            int x=547+i*62;
            bool cut=(jumboCutoff&(1<<i))!=0;
            float n=jumboN1[i];
            JC(x,238,(i+1).ToString(),Cw);
            JFrame(x-21,212,43,19,intercontinental?0x546572:0x635a4b);
            JC(x,216,intercontinental?(cut?"CUT":"N1"):"XX",intercontinental&&!cut?Cg:Ca);
            Arc(x,154,26,-.55f,Mathf.PI+.55f,Cw);
            for(int k=0;k<=10;k++){
                float angle=Mathf.Lerp(Mathf.PI+.55f,-.55f,k*.1f);
                float u=Mathf.Cos(angle),v=Mathf.Sin(angle);
                int r=k%2==0?21:24;
                Trace(x+r*u,154+r*v,x+26*u,154+26*v,Cw);
            }
            if(n>=0&&n<=1.3f){
                float needle=Mathf.Lerp(Mathf.PI+.55f,-.55f,Mathf.Clamp01(n));
                Trace(x,154,x+24*Mathf.Cos(needle),154+24*Mathf.Sin(needle),Cw);
            }
            JFrame(x-23,121,47,17,0x5a6771);
            JC(x,125,JPercent(n),cut?Ca:Cw);
            JC(x,85,JNumber(jumboFlow[i]),Cw);
            if(cut)JC(x,69,"CUTOFF",Ca);
        }
        int slot=Mathf.Clamp(jumboLever,0,6);
        float pos=6*jFlapTravel;
        bool moving=Mathf.Abs(pos-slot)>.01f;
        string gear=transit?"TRANSIT":jGearTravel>.5f?"DOWN":"UP";
        Fill(520,62,240,1,0x606770);
        Word(521,45,"FUEL "+JNumber(jumboFuelKg)+" KG",Cw,2);
        Word(521,27,"GEAR "+gear,transit?Ca:Cw,2);
        Word(669,45,"FLAPS "+(slot==0?"UP":JumboStops[slot].ToString()),moving?Cc:Cg,2);
        for(int k=0;k<=6;k++)Fill(673+13*k,29,2,5,Cw);
        Fill(672+Mathf.RoundToInt(13*pos),25,5,10,moving?Cc:Cg);
        if(warning)Word(521,8,"STALL",0xff3624,2);
        else if(caution=="GEAR")Word(521,8,"CONFIG GEAR",Ca,2);
        else if(indicatedDoor>.01f)Word(521,8,"DOORS",Ca,2);
        else if(parked)Word(521,8,"PARK BRAKE",Cw,2);
        if(jSpoilerTravel>.01f)Word(665,8,"SPEEDBRAKE",Ca,2);
        Fill(1398,112,120,54,transit?0x803520:jGearTravel>.5f?0x13422b:0x101717);
        JC(1458,133,gear,transit?Ca:jGearTravel>.5f?Cg:Cw,3);
        Fill(1398,170,128,26,cautionOn?0xe08516:0x55321f);
        Fill(1398,198,128,26,warning?0xe52b20:0x411a16);
        JC(1462,177,"CAUTION",cautionOn?Cb:0xc39768);
        JC(1462,205,"WARNING",warning?Cw:0xc88779);
        if(lowerPage==LowerPage.Blank)return;
        if(lowerPage==LowerPage.Engine){
            JC(896,234,intercontinental?"GEnx-2B67":"RB211-524",Cw);
            for(int i=0;i<4;i++){
                int x=803+i*62;
                JC(x,210,"ENG "+(i+1),Cw);
                JFrame(x-9,125,18,74,0x566069);
                float n=jumboN1[i];
                if(n>=0&&n<=1.3f)Fill(x-6,127,12,Mathf.RoundToInt(70*Mathf.Clamp01(n)),Cg);
                JC(x,103,JPercent(n),Cg);
                JC(x,62,JNumber(jumboFlow[i]),Cw);
                bool cut=(jumboCutoff&(1<<i))!=0;
                JC(x,22,cut?"CUTOFF":"RUN",cut?Ca:Cw);
            }
            JC(896,85,"N1",Cc);JC(896,44,"FF KG/H",Cc);
            return;
        }
        JC(896,233,"FLIGHT CONTROLS",Cw);
        Fill(830,225,132,1,Cw);
        for(int s=-1;s<=1;s+=2){
            int x=896+104*s;
            JC(x,201,"AIL",Cw);
            Trace(x,121,x,185,Cw);
            Trace(x-6,153,x+6,153,Cw);
            Fill(x-5,151+Mathf.RoundToInt(s*jRoll*30),11,5,Cg);
            int posX=896+54*s;
            JC(posX,184,s<0?"L":"R",Cw);
            // A single speedbrake channel is available; avoid reporting
            // different individual spoiler positions with no measurement.
            JFrame(posX-17,136,35,36,Cw);
            Fill(posX-14,139,29,Mathf.RoundToInt(30*jSpoilerTravel),Cg);
            JC(posX,112,"ELEV",Cw);
            Trace(posX,57,posX,98,Cw);
            Trace(posX-5,78,posX+5,78,Cw);
            Fill(posX-6,76+Mathf.RoundToInt(19*jPitch),13,4,Cg);
        }
        JC(896,148,"SPLR",Cc);
        JC(896,34,"RUDDER",Cw);
        Trace(842,19,950,19,Cw);Trace(896,12,896,26,Cw);
        Fill(894+Mathf.RoundToInt(jYaw*51),13,5,13,Cg);
    }

    void JumboStandby(int air,int feet,float pitch,float sin,float cos)
    {
        // Independent mechanical presentation from the same flight sample.
        const int x=1256;
        for(int j=-38;j<=38;j++)for(int i=-38;i<=38;i++){
            if(i*i+j*j>1444)continue;
            float v=j*cos-i*sin+pitch*1.37f;
            ink[(200+j)*W+x+i]=Mathf.Abs(v)<1?new Color32(255,235,174,255):
                v>0?new Color32(55,120,160,255):new Color32(146,85,45,255);
        }
        for(int k=-2;k<=2;k++){
            float p=(10*k-pitch)*1.37f;
            if(Mathf.Abs(p)>28)continue;
            int t=k%2==0?11:6;
            Trace(x-p*sin-t*cos,200+p*cos-t*sin,x-p*sin+t*cos,200+p*cos+t*sin,Cw);
        }
        Fill(x-24,198,17,4,Ca);Fill(x+8,198,17,4,Ca);Fill(x-2,198,5,4,Ca);
        for(int k=0;k<2;k++){
            int y=40+80*k;
            for(int i=0;i<50;i++){
                float a=Tau*i/50;
                if(k==1&&i>42)continue;
                float u=Mathf.Sin(a),v=Mathf.Cos(a);
                int r=i%5==0?29:33;
                Trace(x+r*u,y+r*v,x+36*u,y+36*v,Cw);
                if(i%5==0){
                    string n=k==0?(i/5).ToString():(i*10).ToString();
                    JC(x+Mathf.RoundToInt(u*24),y+Mathf.RoundToInt(v*24)-2,n,Cw,1);
                }
            }
            float needle=Tau*(k==0?Mathf.Repeat(feet,1000)/1000:Mathf.Clamp(air,0,420)/500f);
            Trace(x,y,x+29*Mathf.Sin(needle),y+29*Mathf.Cos(needle),Cw);
            Fill(x-3,y-3,7,7,Knob);
            Fill(x-13,y-16,27,8,Cb);
            JC(x,y-15,k==0?feet.ToString():air.ToString(),Cw,1);
            JC(x,y+9,k==0?"FT":"KT",Cc,1);
        }
        for(int i=0;i<2;i++){
            int y=48+96*i;
            var clock=i==0?captainClock:officerClock;
            for(int k=0;k<60;k++){
                float a=k*Tau/60,u=Mathf.Sin(a),v=Mathf.Cos(a);
                int r=k%5==0?37:41;
                Trace(1348+r*u,y+r*v,1348+43*u,y+43*v,Cw);
            }
            int time=clock.Seconds(Time.time);
            JC(1348,y+16,clock.Label,Cw);
            JC(1348,y-7,(time/60%100).ToString("00")+" "+(time%60).ToString("00"),Cw,3);
            Fill(1347,y-4,2,2,Cw);Fill(1347,y+3,2,2,Cw);
            JC(1348,y-23,"MIN SEC",Cc,1);
        }
    }

    void JumboControlDisplays(int gs,float heading,string selectedSpeed,string selectedAlt,string bug,bool ap,int frequency)
    {
        Word(1030,111,intercontinental?"747-8      ATC":"747-400    ATC",Cw,2);
        Word(1030,90,"VHF 1",Cc,2);
        Word(1100,90,JFrequency(frequency),Cg,2);
        Word(1030,68,"GS "+gs,Cw,2);
        Word(1110,68,"HDG "+JHeading(heading),Cw,2);
        Word(1030,41,"REQUEST",Cc,2);
        Word(1030,17,"CLEARANCE",Cg,2);
        Word(1030,237,intercontinental?"747-8      PERF":"747-400    PERF",Cw,2);
        Word(1030,215,"FUEL KG",Cc,2);
        Word(1113,215,JNumber(jumboFuelKg),Cw,2);
        Word(1030,194,"GS SEL    "+selectedSpeed,Cw,2);
        Word(1030,173,"HDG SEL   "+bug,Cw,2);
        Word(1030,151,"ALT SEL   "+selectedAlt,Cw,2);
        if(ap)Word(1172,151,"CMD",Cg,2);
    }
}
