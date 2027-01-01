using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    // One shared, low-frequency instrument atlas. Dimensions are independent
    // of the player's screen resolution. Its backing store is reused in flight.
    int W=1280;
    int H=320;
    Texture2D atlas;
    Color32[] ink;
    Material glassMat;
    float nextInstrument;
    const int Cw=0xedf4fa,Cg=0x56f996,Cm=0xec7cfa,Ca=0xffb454,Cb=0x050a12,Cc=0x60dfe9;
    static readonly string[] alphabet={
        "75557","26227","71747","71717","55711","74717","74757","71111","75757","75717",
        "25755","65656","74447","65556","74647","74644","74557","55755","72227","11152",
        "55655","44447","57755","57775","75557","75744","75573","75655","74717","72222",
        "55557","55552","55775","55255","55222","71247","00700","00002","11244","00000","02720","51245"};
    void Fill(int x,int y,int w,int h,int rgb)
    {
        Color32 c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        int right=Mathf.Min(W,x+w),bottom=Mathf.Min(H,y+h);
        for(int j=Mathf.Max(0,y);j<bottom;j++)
            for(int i=Mathf.Max(0,x);i<right;i++)ink[j*W+i]=c;
    }
    void Word(int x,int y,string t,int color,int size=1)
    {
        if(dreamliner&&size>1&&size<=4){Text789(x,y,t,color,size);return;}
        foreach(char c in t){
            int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='.'?37:c=='/'?38:c=='+'?40:c=='%'?41:39;
            for(int j=0;j<5;j++)for(int i=0;i<3;i++)
                if(((alphabet[k][j]-'0')&(4>>i))!=0)Fill(x+i*size,y+(4-j)*size,size,size,color);
            x+=4*size;
        }
    }
    void Trace(float x,float y,float a,float b,int c)
    {
        int n=Mathf.CeilToInt(Mathf.Max(Mathf.Abs(a-x),Mathf.Abs(b-y)));
        for(int i=0;i<=n;i++){
            float t=(float)i/Mathf.Max(1,n);
            Fill((int)Mathf.Lerp(x,a,t),(int)Mathf.Lerp(y,b,t),2,2,c);
        }
    }
    void Arc(int x,int y,int r,float a,float b,int c)
    {
        for(float u=a;u<b;u+=.013f)Fill(x+(int)(r*Mathf.Cos(u)),y+(int)(r*Mathf.Sin(u)),2,2,c);
    }
    void AddScreens(Transform parent)
    {
        // One additional atlas column for the two independent CDU pages and
        // integrated standby display. No additional renderer or material.
        if(a388){W=1536;H=560;}
        else if(a333||b777){W=1600;H=544;}
        else if(dreamliner)W=2048;
        else if(b767||sevenFiftySeven)H=492;
        else if(er||six||maxPanel)W=1440;
        var verts=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
        void Surface(Vector3 p,float w,float h,int x,int y,int width,int height,Quaternion angle)
        {
            int start=verts.Count;
            if(motion!=null&&motion.lenses.TryGetValue(p,out var cap))cap.lamp=start;
            if((b767||sevenFiftySeven)&&y==325){
                // Crop the two dials to the inside of the turned bezels.
                const int segments=52;
                verts.Add(p);uv.Add(new Vector2((x+width*.5f)/W,(y+height*.5f)/H));
                for(int i=0;i<segments;i++){
                    float a=Tau*i/segments;
                    float u=Mathf.Sin(a)*.5f,v=Mathf.Cos(a)*.5f;
                    verts.Add(p+V(w*u,h*v,0));
                    uv.Add(new Vector2((x+width*(.5f+u))/W,(y+height*(.5f+v))/H));
                    indices.Add(start);indices.Add(start+i+1);indices.Add(start+(i+1)%segments+1);
                }
                return;
            }
            for(int i=0;i<4;i++){
                int u=i/2,v=(i==1||i==2)?1:0;
                verts.Add(p+angle*V((u-.5f)*w,(v-.5f)*h,0));
                uv.Add(new Vector2((x+.5f+(width-1)*u)/W,(y+.5f+(height-1)*v)/H));
            }
            indices.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
        }
        void Screen(Vector3 p,float w,float h,int x,int y,int width,int height,float tilt=0)=>
            Surface(p,w,h,x,y,width,height,Quaternion.Euler(tilt,0,0));
        if(a388)Screens388(Surface);
        else if(a333)Screens333(Screen);
        else if(dreamliner){
            Maps789(Screen);
            foreach(int side in new[]{-1,1}){
                var angle=EfbRotation789(side);
                Surface(EfbPosition789(side)+angle*Vector3.back*.018f,.219f,.174f,438,246,185,69,angle);
            }
        }else if(b777)Maps77w(Screen);
        else if(b767)Maps763(Screen);
        else if(sevenFiftySeven)Maps757(Screen);
        else if(neo)AirbusScreens(Screen);
        else{
            if(original)OriginalScreens(Screen);
            else if(clSeries)ClScreens(Screen);
            else if(ng)NGScreens(Screen);
            else for(int j=0;j<4;j++)
                Screen(V((j<2?-1:1)*(j==0||j==3?.684f:.268f),.205f,18.098f),.376f,.281f,j*320,0,320,240);
            if(maxPanel){maxLensIndex=verts.Count+28;MaxWindows(Screen);}
            else if(!vintage)for(int j=-2;j<=2;j++)Screen(Mcp(j*.148f,.494f,17.966f),.08f,.026f,84*(j+2),243,84,30);
            if(!ng&&!vintage)Screen(V(0,.322f,18.064f),.088f,.082f,96,72,128,123);
            for(int s=-1;s<=1;s+=2)
                Screen(V(.302f*s,-.04f,17.967f)+Quaternion.Euler(50,0,0)*V(0,.071f,-.043f),.149f,.11f,
                    er?1282:440,er?(s<0?0:80):242,156,78,50);
            if(!ng&&!vintage)for(int i=-1;i<=1;i++)
                Screen(V(i*.034f,.222f+(i==0?.03f:0),18.066f),.028f,.015f,607,245,60,27);
            for(int s=-1;s<=1;s+=2){
                if(maxPanel){
                    int row=s<0?0:138;
                    Screen(V(.084f*s-.039f,.1295f,17.353f),.066f,.025f,1282,row,154,48,90);
                    Screen(V(.084f*s+.039f,.1295f,17.353f),.066f,.025f,1282,row+50,154,48,90);
                    Screen(V(.084f*s-.053f,.1358f,17.325f),.026f,.0035f,1285,row+104,144,14,90);
                }else if(plainNg||er||vintage)Screen(V(.09f*s,.135f,17.35f),.115f,.028f,679,s<0?244:282,165,36,90);
                else Screen(V(.084f*s,.127f,17.356f),.119f,.032f,679,244,165,36,90);
                Screen(Mcp((vintage?.493f:.684f)*s,.466f,17.972f),.042f,.034f,862,244,89,60);
                Screen(Mcp((vintage?.547f:.738f)*s,.466f,17.972f),.042f,.034f,962,244,89,60);
            }
            if(!vintage&&!maxPanel)for(int i=-2;i<=2;i++)
                Screen(Mcp(i*.148f+.052f,.451f,17.952f),.019f,.0034f,1062,244,35,10);
        }
        var t=new GameObject("Flight displays").transform;t.SetParent(parent,false);
        var mesh=new Mesh{name="Display atlas"};mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
        if(maxPanel){maxLensMesh=mesh;maxLensPoints=verts;}
        if(motion!=null){
            motion.atlas.Attach(mesh,verts);
            motion.lenses.Clear();
        }
        if(six){sixMesh=mesh;sixUv=uv;SixRoute();}
        if(neoSystems&&!a333){neo19Mesh=mesh;neo19Uv=uv;Neo19Route();}
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var shader=Shader.Find("Unlit/Texture")??Shader.Find("KSP/Unlit")??Shader.Find("Standard");
        glassMat=new Material(shader);
        atlas=new Texture2D(W,H,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        ink=new Color32[W*H];glassMat.mainTexture=atlas;
        var renderer=t.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=glassMat;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        DrawInstruments(0,0,0,0,0,0,0,0,0,false,0,118000);
    }
    internal void DrawInstruments(float speed,float alt,float vs,float pitch,float bank,float heading,
        float selectedSpeed,float selectedAlt,float selectedHeading,bool ap,float n1,int frequency)
    {
        if(concorde){
            ConcordeIndicate(pitch,bank,speed,alt,vs,heading);
            if(!Application.isPlaying||Time.unscaledTime>=nextInstrument){
                nextInstrument=Time.unscaledTime+.16f;
                RefreshConcordePanel(selectedSpeed,selectedAlt,selectedHeading,ap,frequency);
            }
            return;
        }
        if(atlas==null||(Application.isPlaying && Time.unscaledTime<nextInstrument))return;
        nextInstrument=Time.unscaledTime+.2f;
        if(a388){
            Draw388(speed,alt,vs,pitch,bank,heading,selectedSpeed,selectedAlt,selectedHeading,ap,frequency);
            atlas.SetPixels32(ink);atlas.Apply(false,false);
            return;
        }
        Fill(0,0,W,H,Cb);
        int kt=Mathf.RoundToInt(speed*1.943844f),ft=Mathf.RoundToInt(alt*3.28084f),rate=Mathf.RoundToInt(vs*196.85f);
        int bug=Mathf.RoundToInt(selectedHeading)%360;
        string hdg=Mathf.RoundToInt(heading).ToString("000");
        int digits=seven||clSeries||twinRmp?Ca:Cw;
        bool transit=indicatedGear>.001f && indicatedGear<.999f;
        bool cautionOn=maxPanel&&caution=="ENG SHUTDOWN" || caution=="GEAR" || indicatedDoor>.01f || transit || skidLamp;
        bool warningOn=caution=="STALL";
        if(!a333)CommonIndicators(hdg,selectedSpeed,bug,selectedAlt,digits,ap,frequency,transit,cautionOn,warningOn,rate);
        float sin=Mathf.Sin(bank*Mathf.Deg2Rad),cos=Mathf.Cos(bank*Mathf.Deg2Rad);
        if(vintage){
            if(original)OriginalDraw(kt,ft,rate,pitch,sin,cos,heading,bug,ap,n1,frequency);
            else ClDraw(kt,ft,rate,pitch,sin,cos,heading,bug,ap,n1,frequency);
            atlas.SetPixels32(ink);atlas.Apply(false,false);
            return;
        }
        for(int x=0;x<=(ng?0:960);x+=960){
            int baro=dreamliner||b777?Mathf.RoundToInt(Baro789(x/960,ft)):ft;
            if(maxPanel)baro+=(maxEfis[x/960].Baro-1013)*27;
            if(a333){
                var station=avionics333.Pilot[x/960];
                if(!station.Standard)baro+=(station.Baro-1013)*27;
            }
            int tape=maxPanel?Mathf.Clamp(Mathf.RoundToInt(MaxCas),0,999):a333||(sevenFiftySeven||b767||b777||dreamliner)||six||a318||neoSystems?Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999):kt;
            Word(x+15,218,"GS "+kt,Cw,2);if(!maxPanel)Word(x+111,218,ap?"CMD    HDG    ALT":"FLT DIR   MANUAL",Cg,2);
            for(int y=-65;y<=65;y++)for(int i=-73;i<=73;i++){
                float horizon=y*cos-i*sin+pitch*2.8f;
                ink[(y+136)*W+x+160+i]=Mathf.Abs(horizon)<1?new Color32(245,245,243,255):
                    horizon>0?new Color32(32,107,187,255):new Color32(137,82,35,255);
            }
            for(int j=-18;j<=18;j++){
                float off=(j*5-pitch)*2.8f;
                if(Mathf.Abs(off)>53)continue;
                float l=j%2==0?22:10;
                Trace(x+160-sin*off-l*cos,136+cos*off-l*sin,x+160-sin*off+l*cos,136+cos*off+l*sin,Cw);
            }
            if(warningOn){Fill(x+126,159,68,19,0xe82d1e);Word(x+131,161,"STALL",Cw,3);}
            Fill(x+128,134,22,4,Ca);Fill(x+171,134,22,4,Ca);Fill(x+158,134,5,4,Ca);
            for(int k=-1;k<=1;k+=2){
                int u=x+(k<0?26:238);
                Fill(u,66,56,138,0x344457);
                for(int j=-3;j<=3;j++){
                    int value=k<0?tape+j*10:baro+j*100;
                    if(k<0&&value<0)continue;
                    Word(u+5,132+j*20,value.ToString(),Cw,j==0?2:1);
                    Fill(u+46,135+j*20,9,2,Cw);
                }
            }
            int color=ap?Cm:0x667287;
            if(!maxPanel){
            Word(x+(a333||six||a318||neoSystems?15:27),202,(a333||six||a318||neoSystems?"GS ":"")+Mathf.RoundToInt(selectedSpeed*1.943844f).ToString("000"),color,2);
            Word(x+243,202,Mathf.RoundToInt(selectedAlt*3.28084f).ToString("00000"),color,2);
            }
            for(int j=-3;j<=3;j++){
                float a=j*.174533f;
                int length=j==0?8:4;
                Trace(x+160+Mathf.Sin(a)*55,136+Mathf.Cos(a)*55,x+160+Mathf.Sin(a)*(55+length),136+Mathf.Cos(a)*(55+length),Cw);
            }
            Fill(x+16,126,63,18,Cb);Word(x+25,128,tape.ToString("000"),Cg,3);
            Fill(x+241,126,69,18,Cb);Word(x+243,128,baro.ToString("00000"),Cg,3);
            Word(x+21,44,(sevenFiftySeven||b767||b777||dreamliner)||xlr||a333||maxPanel?"CAS KT":six||a318||neoSystems?"EAS KT":"GS KT",Cc,2);if(!maxPanel)Word(x+233,44,"ALT FT",Cc,2);
            Word(x+228,21,"VS "+rate,Cg,2);
            Arc(x+160,-32,87,.63f,2.52f,Cw);Word(x+146,27,hdg,Cw,2);
        }
        if(a333){
            Ecam333();
            ControlScreens333(heading,kt,ft,rate,selectedHeading,Mathf.RoundToInt(selectedSpeed*1.943844f),
                Mathf.RoundToInt(selectedAlt*3.28084f),frequency,ap,warningOn,cautionOn);
            atlas.SetPixels32(ink);atlas.Apply(false,false);
            return;
        }
        for(int k=ng||(sevenFiftySeven||b767||b777||dreamliner)?1:0;k<2;k++){
            if(maxPanel){MaxNavigation(k,heading,bug,kt,ft,ap);continue;}
            if(six){SixNavigation(heading,bug,kt,ap);continue;}
            int x=k==0?407:800;
            Word(x-69,219,"HDG  "+hdg,Cw,2);
            Word(x+26,219,"TRUE",Cg,2);
            for(int i=1;i<=3;i++)Arc(x,29,i*(k==0?28:47),.38f,2.76f,i==3?Cw:0x34566c);
            for(int i=-5;i<=5;i++){
                float t=i*.17453f;
                int r=k==0?84:141;
                Trace(x+r*Mathf.Sin(t),29+r*Mathf.Cos(t),x+(r-7)*Mathf.Sin(t),29+(r-7)*Mathf.Cos(t),Cw);
            }
            float e=Mathf.Clamp(Mathf.DeltaAngle(heading,bug),-60,60)*Mathf.Deg2Rad;
            if(ap)Trace(x,28,x+Mathf.Sin(e)*125,28+Mathf.Cos(e)*125,Cm);
            Trace(x,41,x-6,23,Cw);Trace(x,41,x+6,23,Cw);Trace(x-6,23,x+6,23,Cw);
            Word(x-61,6,"GS "+kt,Cc,2);
        }
        if(ng)NGInstruments(n1,kt,ft,hdg,heading);
        else{
            Word(507,191,short777?"EPR    EPR":"N1      N1",Cw,2);
            for(int i=0;i<2;i++){
                int x=524+i*67;Arc(x,149,27,-2.6f,2.6f,Cw);
                float fan=(sevenFiftySeven||b767||b777||dreamliner)?N1757[i]:maxPanel?MaxN1(i,n1):n1;
                float a=(.82f-fan*1.45f)*Mathf.PI;
                Trace(x,149,x+25*Mathf.Cos(a),149+25*Mathf.Sin(a),Cg);
                Word(x-13,103,short777?Boeing772.Epr(fan).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture):
                    Mathf.RoundToInt(fan*100).ToString("00"),Cg,2);
                if(sevenFiftySeven||b767||b777||dreamliner)Word(x-17,178,((Power757Cutoff&(1<<i))!=0?"CUT":Mathf.RoundToInt(FuelFlow757[i]).ToString("0000")),Cg,1);
            }
            if(dreamliner&&Reverse777>0)Word(499,86,Reverse777<1?"REV TRANS":"REV",Reverse777<1?Ca:Cg,2);
            else if(sevenFiftySeven||b767||b777||dreamliner)Word(499,86,enginesOn?"FUEL KG/H":"ENG OFF",enginesOn?Cg:Ca,2);
            else if(maxPanel&&maxFuelMask>0&&maxFuelMask<3)
                Word(499,86,maxFuelMask==1?"1 CUT 2 RUN":"1 RUN 2 CUT",Ca,2);
            else if(maxPanel&&maxReverse>.01f)Word(499,86,maxReverse<1?"REV TRANS":"REV",maxReverse<1?Ca:Cg,2);
            else Word(499,86,enginesOn?"ENG RUN":"FUEL CUTOFF",enginesOn?Cg:Ca,2);
            Word(499,65,"FLAPS "+((sevenFiftySeven||b767||b777||dreamliner)?(dreamliner?Boeing789.Flaps[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*9),0,9)]:
                (b777?Boeing777.Flaps:b767?Boeing767.Flaps:Boeing757.Flaps)[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*6),0,6)]):
                Mathf.RoundToInt(JetModel.FlapPosition(indicatedFlaps,true)).ToString()),Cw,2);
            Word(499,46,indicatedSpoilers>.03f?"SPD BRK EXT":(dreamliner||maxPanel)&&brakeRequest737==1?"SPD BRK ARM":"SPD BRK DN",indicatedSpoilers>.03f?Ca:Cg,2);
            if(dreamliner){
                if(!Boeing777.TrimAvailable(StabMask777))Word(499,10,"STAB CUTOUT",Ca,2);
                else Word(499,10,AutoPower789?ap?"A/T SPD":"A/T ARM":"A/T OFF",AutoPower789?Cg:Cw,2);
            }
            Word(499,28,parked?"PARK BRAKE":lampsOn?"CABIN ON":"CABIN OFF",parked?Ca:Cc,2);
            if(sevenFiftySeven||b767||b777||dreamliner){
                Word(335,176,"EICAS STATUS",Cg,2);
                Word(335,147,enginesOn?"ENG RUN":"ENG OFF",Cg,2);
                Word(335,123,indicatedGear>=.999f?"GEAR DOWN":transit?"GEAR TRANSIT":"GEAR UP",transit?Ca:Cg,2);
                Word(335,99,indicatedDoor>.01f?"DOORS OPEN":"DOORS CLOSED",indicatedDoor>.01f?Ca:Cg,2);
                Word(335,76,parked?"PARK BRAKE":"BRAKE OFF",parked?Ca:Cg,2);
                if(!string.IsNullOrEmpty(caution)&&caution!="NORMAL")
                    Word(335,43,caution.Substring(0,Mathf.Min(caution.Length,16)).ToUpperInvariant(),warningOn?0xff3923:Ca,2);
            }
            if(warningOn||cautionOn)Word(499,8,warningOn?"STALL":caution=="GEAR"?"GEAR":transit?"TRANSIT":maxPanel&&caution=="ENG SHUTDOWN"?"ENG OUT":"DOOR",warningOn?0xff3923:Ca,2);
            if(neo&&!a388)AirbusInstruments(n1,ap,vs);
            if(twinRmp)A319Readouts(frequency,ft,heading,pitch,sin,cos);
        }
        if(dreamliner||b777)Displays789(heading,kt,ft,frequency,ap);
        if(b777)Displays777(kt,ft,frequency,ap,Mathf.RoundToInt(selectedSpeed*1.943844f),bug,Mathf.RoundToInt(selectedAlt*3.28084f));
        if(maxPanel){MaxVhfReadouts(frequency);MaxIndications(pitch,bank,vs,kt,ft,ap,bug,selectedAlt);}
        if(er||six)ErReadouts(ft,pitch,sin,cos,frequency);
        atlas.SetPixels32(ink);atlas.Apply(false,false);
    }

    void CommonIndicators(string hdg,float selectedSpeed,int bug,float selectedAlt,int digits,
        bool ap,int frequency,bool transit,bool cautionOn,bool warningOn,int rate)
    {
        Word(12,249,hdg,digits,3);Word(96,249,Mathf.RoundToInt(selectedSpeed*1.943844f).ToString("000"),digits,3);
        Word(181,249,bug.ToString("000"),digits,3);Word(260,249,Mathf.RoundToInt(selectedAlt*3.28084f).ToString("00000"),digits,3);
        Word(345,249,ap?"CMD":"OFF",ap?Cg:Ca,3);
        Word(444,306,dualVhf&&transmitTwo?"REVEHICLES   COM 2":"REVEHICLES   COM 1",Cw,2);
        Word(445,288,(frequency/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Cc,2);
        Word(445,271,enhancedDeck?CeoType+" "+CeoEngineType:ng?NgModel+" "+NgPowerplant:dreamliner?(stretch787?"787-10 GENX-1B76":short787?"787-8 GENX-1B70":"787-9 GENX-1B74"):b777?(short777?"777-200ER PW4090":"777-300ER GE90-115B"):short767?"767-200ER CF6-80C2":b767?"767-300ER CF6-80C2":sevenFiftySeven?(long757?"757-300     PW2043":"757-200     PW2037"):max8?"737-8      LEAP 1B":"737-9      LEAP 1B",Cg,2);
        Word(445,251,"ATC        REQUEST",Cw,2);
        Fill(607,245,60,27,indicatedGear>=.999f?0x145b31:transit?0x981e16:0x101619);
        if(indicatedGear>.001f)Word(614,253,transit?"TRANS":"DOWN",transit?0xffd29a:Cg,2);
        Word(plainNg||er||vintage?707:685,255,(frequency/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,4);
        Fill(862,244,89,60,cautionOn?0xf8911f:0x553525);
        Fill(962,244,89,60,0x471d1a);
        Word(871,279,"MASTER",cautionOn?Cb:0xd59c70,3);
        Word(866,253,"CAUTION",cautionOn?Cb:0xd59c70,3);
        Word(984,279,"FIRE",0xc38170,3);
        Word(984,253,"WARN",0xc38170,3);
        if(sevenFiftySeven||b767){
            TwinModeLights(warningOn,cautionOn,ap);
            TwinRoundFaces(Mathf.RoundToInt(equivalentKnots),rate);
        }
        Fill(1062,244,35,10,ap?Cg:0x343b40);
    }
}
