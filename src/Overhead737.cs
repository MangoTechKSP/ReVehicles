using UnityEngine;

// Addresses describe actual fittings, independent of the current visual order.
internal enum RoofId {
    IrsL, IrsR, Record, Voice, Service, Galley, Water, HydA,
    HydB, SpoilerA, SpoilerB, AltFlaps, NavL, NavR, Cross, Fuel1,
    Fuel2, Fuel3, Fuel4, Fuel5, Fuel6, Dc, Ac, Bat,
    Cab, DriveL, Standby, DriveR, Bus, GenL, ApuL, ApuR,
    GenR, Circuit, Panel, Supply, Exhaust, Exit, Belt, Smoke,
    Att, Grd, Dome, Win1, Win2, Win3, Win4, ProbeA,
    ProbeB, Wing, IceL, IceR, Pump1, ElecA, ElecB, Pump2,
    Zone, Temp1, Temp2, Temp3, PackL, Isolation, PackR, BleedL,
    BleedA, BleedR, Pressure, TurnL, TurnR, Apu, Start, StartL,
    StartR, Nav, Strobe, WipeL, WipeR, Oxygen, Fuel, Diff,
    Temp, Duct, Feet, Rate, Count
}

internal sealed class Overhead737
{
    internal sealed class Control
    {
        internal string en,zh;
        internal string[] labels;
        internal int value,first,end,target;
        internal bool rotary,bound;
        internal Vector3 pivot;
        internal float angle=float.NaN;
        internal float pulse;
    }
    internal readonly Control[] items=new Control[(int)RoofId.Count];
    internal int this[RoofId id]=>items[(int)id].value;
    internal bool On(RoofId id)=>this[id]!=0;
    internal float ApuSpeed,BusVolts,PressureA,PressureB,Air,Level,Rate,Fuel,Load,DC,AC;
    readonly float[] degrees={22,22,22};
    internal float Temperature=>degrees[this[RoofId.Zone]];
    internal bool Left,Right;
    internal Overhead737(bool early)
    {
        void Add(RoofId id,string en,string zh,string states,int initial){
            items[(int)id]=new Control{en=en,zh=zh,labels=states.Split(' '),value=initial};
        }
        Add(RoofId.IrsL,"IRS L","左惯导","OFF ALIGN NAV ATT",2);
        Add(RoofId.IrsR,"IRS R","右惯导","OFF ALIGN NAV ATT",2);
        Add(RoofId.Record,"FLT REC","飞行记录器","TEST NORM",1);
        Add(RoofId.Voice,"CVR","话音记录器","TEST NORM",1);
        Add(RoofId.Service,"GROUND SERVICE","地面服务","OFF ON",0);
        Add(RoofId.Galley,"GALLEY","厨房电源","OFF ON",0);
        Add(RoofId.Water,"WATER PUMP","水泵","OFF ON",0);
        Add(RoofId.HydA,"FLT CONTROL A","飞控 A","OFF ON",1);
        Add(RoofId.HydB,"FLT CONTROL B","飞控 B","OFF ON",1);
        Add(RoofId.SpoilerA,"SPOILER A","扰流板 A","OFF ON",1);
        Add(RoofId.SpoilerB,"SPOILER B","扰流板 B","OFF ON",1);
        Add(RoofId.AltFlaps,"ALT FLAPS","备用襟翼","OFF ARM",0);
        Add(RoofId.NavL,"NAV SOURCE L","左导航源","NORMAL ALT",0);
        Add(RoofId.NavR,"NAV SOURCE R","右导航源","NORMAL ALT",0);
        Add(RoofId.Cross,"CROSSFEED","交输阀","CLOSED OPEN",0);
        Add(RoofId.Fuel1,"L AFT PUMP","左后泵","OFF ON",0);
        Add(RoofId.Fuel2,"L FWD PUMP","左前泵","OFF ON",0);
        Add(RoofId.Fuel3,"R FWD PUMP","右前泵","OFF ON",0);
        Add(RoofId.Fuel4,"R AFT PUMP","右后泵","OFF ON",0);
        Add(RoofId.Fuel5,"CTR L PUMP","中央左泵","OFF ON",0);
        Add(RoofId.Fuel6,"CTR R PUMP","中央右泵","OFF ON",0);
        Add(RoofId.Dc,"DC SELECT","直流表","BAT TR1 TR2",0);
        Add(RoofId.Ac,"AC SELECT","交流表","GEN1 APU GEN2",0);
        Add(RoofId.Bat,"BATTERY","电瓶","OFF ON",1);
        Add(RoofId.Cab,"CABIN UTILITY","客舱供电","OFF ON",1);
        Add(RoofId.DriveL,"DRIVE 1","左发传动","DISC NORM",1);
        Add(RoofId.Standby,"STANDBY POWER","备用电源","OFF AUTO",1);
        Add(RoofId.DriveR,"DRIVE 2","右发传动","DISC NORM",1);
        Add(RoofId.Bus,"BUS TRANSFER","汇流条转换","OFF AUTO",1);
        Add(RoofId.GenL,"GEN 1","左发发电机","OFF ON",1);
        Add(RoofId.ApuL,"APU GEN L","辅助电源左","OFF ON",1);
        Add(RoofId.ApuR,"APU GEN R","辅助电源右","OFF ON",1);
        Add(RoofId.GenR,"GEN 2","右发发电机","OFF ON",1);
        Add(RoofId.Circuit,"CB PANEL","断路器照明","OFF DIM MED BRT",2);
        Add(RoofId.Panel,"PANEL LIGHT","面板灯","OFF DIM MED BRT",2);
        Add(RoofId.Supply,"EQUIP SUPPLY","设备供风","NORM ALTN",0);
        Add(RoofId.Exhaust,"EQUIP EXHAUST","设备排风","NORM ALTN",0);
        Add(RoofId.Exit,"EXIT LIGHTS","应急灯","OFF ARM",1);
        Add(RoofId.Belt,"SEAT BELTS","安全带","OFF ON",0);
        Add(RoofId.Smoke,"NO SMOKING","禁止吸烟","OFF ON",1);
        Add(RoofId.Att,"ATTENDANT CALL","呼叫乘务员","IDLE CALL",0);
        Add(RoofId.Grd,"GROUND CALL","呼叫地勤","IDLE CALL",0);
        Add(RoofId.Dome,"DOME","顶灯","OFF DIM BRT",1);
        Add(RoofId.Win1,"L SIDE HEAT","左侧窗加热","OFF ON",0);
        Add(RoofId.Win2,"L FWD HEAT","左风挡加热","OFF ON",0);
        Add(RoofId.Win3,"R FWD HEAT","右风挡加热","OFF ON",0);
        Add(RoofId.Win4,"R SIDE HEAT","右侧窗加热","OFF ON",0);
        Add(RoofId.ProbeA,"PROBE HEAT A","探头加热 A","OFF ON",0);
        Add(RoofId.ProbeB,"PROBE HEAT B","探头加热 B","OFF ON",0);
        Add(RoofId.Wing,"WING ANTI ICE","机翼防冰","OFF ON",0);
        Add(RoofId.IceL,"ENG 1 ANTI ICE","左发防冰","OFF ON",0);
        Add(RoofId.IceR,"ENG 2 ANTI ICE","右发防冰","OFF ON",0);
        Add(RoofId.Pump1,"ENG 1 HYD","左发液压泵","OFF ON",1);
        Add(RoofId.ElecA,"ELEC HYD A","电动泵 A","OFF ON",0);
        Add(RoofId.ElecB,"ELEC HYD B","电动泵 B","OFF ON",0);
        Add(RoofId.Pump2,"ENG 2 HYD","右发液压泵","OFF ON",1);
        Add(RoofId.Zone,"TEMP SOURCE","温度显示","DECK FWD AFT",0);
        Add(RoofId.Temp1,"DECK TEMP","驾驶舱温度","18 20 22 24 26",2);
        Add(RoofId.Temp2,"FWD TEMP","前舱温度","18 20 22 24 26",2);
        Add(RoofId.Temp3,"AFT TEMP","后舱温度","18 20 22 24 26",2);
        Add(RoofId.PackL,"PACK L","左空调组件","OFF AUTO",1);
        Add(RoofId.Isolation,"ISOLATION","隔离活门","CLOSED OPEN",1);
        Add(RoofId.PackR,"PACK R","右空调组件","OFF AUTO",1);
        Add(RoofId.BleedL,"BLEED 1","左发引气","OFF ON",1);
        Add(RoofId.BleedA,"APU BLEED","辅助引气","OFF ON",0);
        Add(RoofId.BleedR,"BLEED 2","右发引气","OFF ON",1);
        Add(RoofId.Pressure,"CABIN PRESS","增压方式","AUTO ALTN MAN",0);
        Add(RoofId.TurnL,"TURNOFF L","左脱离灯","OFF ON",0);
        Add(RoofId.TurnR,"TURNOFF R","右脱离灯","OFF ON",0);
        Add(RoofId.Apu,"APU MASTER","辅助动力","OFF ON",0);
        Add(RoofId.Start,"APU START","启动辅助动力","IDLE START",0);
        Add(RoofId.StartL,"ENG START 1","左发启动","GRD OFF CONT FLT",1);
        Add(RoofId.StartR,"ENG START 2","右发启动","GRD OFF CONT FLT",1);
        Add(RoofId.Nav,"POSITION","航行灯","OFF ON",0);
        Add(RoofId.Strobe,"STROBE","频闪灯","OFF ON",0);
        Add(RoofId.WipeL,"WIPER L","左雨刷","PARK INT LOW HIGH",0);
        Add(RoofId.WipeR,"WIPER R","右雨刷","PARK INT LOW HIGH",0);
        if(early){
            Add(RoofId.IrsL,"COMPASS L","左罗盘","FREE SLAVE",1);
            Add(RoofId.IrsR,"COMPASS R","右罗盘","FREE SLAVE",1);
        }
        for(int i=(int)RoofId.Oxygen;i<items.Length;i++)items[i]=new Control();
    }
    internal bool Dial(int k)=>k>=0&&k<(int)RoofId.Oxygen&&items[k].rotary;
    internal string Hint(int k,bool chinese)
    {
        var c=items[k];
        string result=(chinese?c.zh:c.en)+"  |  "+c.labels[c.value];
        if(k==(int)RoofId.Start||k==(int)RoofId.Apu)result+="   "+Mathf.RoundToInt(100*ApuSpeed)+"%";
        if(k==(int)RoofId.Dc)result+="   "+DC.ToString("0.0")+" V";
        if(k==(int)RoofId.Ac)result+="   "+AC.ToString("0")+" V";
        if(k==(int)RoofId.Start&&!On(RoofId.Apu))result+=chinese?"  ·  先打开辅助动力":"  ·  MASTER first";
        return result;
    }
    bool running;
    internal void Set(RoofId id,bool selected)=>items[(int)id].value=selected?1:0;
    internal void Turn(int k,int sign)
    {
        if(k<0||k>=(int)RoofId.Oxygen)return;
        var c=items[k];
        c.value=(c.value+c.labels.Length+(sign<0?-1:1))%c.labels.Length;
        var id=(RoofId)k;
        if(id==RoofId.Start||id==RoofId.Att||id==RoofId.Grd){
            c.value=1;c.pulse=.36f;
            if(id==RoofId.Start&&On(RoofId.Apu)&&On(RoofId.Bat))running=true;
        }
        if(id==RoofId.Record||id==RoofId.Voice)c.pulse=.8f;
        if(id==RoofId.Apu&&c.value==0)running=false;
    }
    float differential;
    internal void Step(float dt,float left,float right,float height,bool door)
    {
        for(int i=0;i<(int)RoofId.Oxygen;i++){
            var c=items[i];
            if(c.pulse>0&&(c.pulse-=dt)<=0)c.value=i==(int)RoofId.Record||i==(int)RoofId.Voice?1:0;
        }
        if(left>=.18f&&this[RoofId.StartL]==0)Set(RoofId.StartL,true);
        if(right>=.18f&&this[RoofId.StartR]==0)Set(RoofId.StartR,true);
        ApuSpeed=Mathf.MoveTowards(ApuSpeed,running?1:0,dt*(running?.055f:.084f));
        bool apu=ApuSpeed>.94f;
        bool a=left>.14f&&On(RoofId.DriveL)&&On(RoofId.GenL);
        bool b=right>.14f&&On(RoofId.DriveR)&&On(RoofId.GenR);
        bool ext=On(RoofId.Service)&&height<150&&left<.01f&&right<.01f;
        Left=a||apu&&On(RoofId.ApuL)||ext;Right=b||apu&&On(RoofId.ApuR)||ext;
        if(On(RoofId.Bus)&&(Left||Right))Left=Right=true;
        bool ac=Left||Right;
        BusVolts=ac?28:On(RoofId.Bat)?24:0;
        DC=this[RoofId.Dc]==0?(On(RoofId.Bat)?BusVolts:0):(this[RoofId.Dc]==1?Left:Right)?28:0;
        AC=(this[RoofId.Ac]==0?a:this[RoofId.Ac]==1?apu:b)?115:0;
        int pumps=0,heat=0;
        for(int i=(int)RoofId.Fuel1;i<=(int)RoofId.Fuel6;i++)pumps+=items[i].value;
        for(int i=(int)RoofId.Win1;i<=(int)RoofId.ProbeB;i++)heat+=items[i].value;
        Load=ac?2+heat*1.2f+pumps*.7f+4*this[RoofId.Galley]+2*this[RoofId.Cab]+
            6*(this[RoofId.ElecA]+this[RoofId.ElecB])+.3f*(this[RoofId.Supply]+this[RoofId.Exhaust])+
            1.2f*this[RoofId.Water]+.1f*(this[RoofId.Dome]+this[RoofId.Panel]+this[RoofId.Circuit]):0;
        Fuel=ac&&pumps>0?Mathf.Min(32,19+pumps*4)-(On(RoofId.Cross)?1:0):0;
        PressureA=Mathf.MoveTowards(PressureA,(left>.14f&&On(RoofId.Pump1)||Left&&On(RoofId.ElecA))?3000:0,900*dt);
        PressureB=Mathf.MoveTowards(PressureB,(right>.14f&&On(RoofId.Pump2)||Right&&On(RoofId.ElecB))?3000:0,900*dt);
        bool l=left>.14f&&On(RoofId.BleedL)||apu&&On(RoofId.BleedA);
        bool r=right>.14f&&On(RoofId.BleedR);
        if(On(RoofId.Isolation)&&(l||r))l=r=true;
        int packs=(l&&On(RoofId.PackL)?1:0)+(r&&On(RoofId.PackR)?1:0);
        Air=Mathf.MoveTowards(Air,l||r?41-3*packs-4*this[RoofId.Wing]-2*(this[RoofId.IceL]+this[RoofId.IceR]):0,15*dt);
        for(int i=0;i<3;i++)degrees[i]=Mathf.MoveTowards(degrees[i],
            packs>0?18+2*items[(int)RoofId.Temp1+i].value:22,dt*.12f);
        float outside=Mathf.Max(0,height*3.28084f);
        float goal=door||packs==0?outside:this[RoofId.Pressure]==2?
            Mathf.Clamp(Level,Mathf.Max(0,outside-32000),outside):Mathf.Min(8000,outside*.2f);
        float old=Level;
        Level=Mathf.MoveTowards(Level,goal,dt*(door?250:PressureRate(packs)));
        Rate=dt>0?(Level-old)*60/dt:0;
        differential=Mathf.Clamp01((outside-Level)/32000);
    }
    float PressureRate(int packs)=>packs==0?65:this[RoofId.Pressure]==1?6:9;
    internal float Angle(int i)
    {
        var c=items[i];
        if(i<(int)RoofId.Oxygen){
            float t=(float)c.value/(c.labels.Length-1);
            return c.rotary?Mathf.Lerp(105,-105,t):Mathf.Lerp(30,-30,t);
        }
        float n=i==(int)RoofId.Oxygen?.86f:i==(int)RoofId.Fuel?Fuel/40:
            i==(int)RoofId.Diff?differential:i==(int)RoofId.Temp?(Temperature-10)/24:
            i==(int)RoofId.Duct?Air/60:i==(int)RoofId.Feet?Level/12000:.5f+Rate/4000;
        return Mathf.Lerp(121,-121,n);
    }
}

internal sealed partial class Jet
{
    internal Overhead737 roof737;
    int nextRoof=-1;
    Light dome737;
    internal Vector3 RoofSpeaker737=>V(0,1.04f,RoofStation737);
    Transform roofBatch;
    Mesh roofMesh;
    Vector3[] roofRest,roofNormals,roofWork,roofNormalWork;
    // Keep the rear lip clear of the .026 m cockpit door and its lintel.
    const float RoofScale=.681f,RoofAnchor=17.912f;
    static Vector3 RoofMap(Vector3 p)=>V(p.x,p.y,RoofAnchor+RoofScale*(p.z-RoofAnchor));
    void FitRoof(Transform t){
        t.localScale=V(1,1,RoofScale);
        t.localPosition=RoofMap(Vector3.zero);
    }
    void RegisterRoof(Vector3 p,bool rotary,RoofId gauge=RoofId.Count)
    {
        int k=gauge==RoofId.Count?nextRoof++:(int)gauge;
        var c=roof737.items[k];
        if(c.bound)throw new System.InvalidOperationException("Duplicate roof address "+(RoofId)k);
        c.bound=true;c.rotary=rotary;c.pivot=p;
        if(gauge!=RoofId.Count)return;
        c.target=switches.Count;
        Hot(Command.Roof737,c.en,RoofMap(p-V(0,.029f,0)),V(rotary?.042f:.031f,.042f,.031f),null,k);
    }
    void BuildRoofMotion(Transform parent)
    {
        roofBatch=Begin("737 overhead controls",parent,Vector3.zero);
        FitRoof(roofBatch);
        for(int i=0;i<roof737.items.Length;i++){
            var c=roof737.items[i];var p=c.pivot;
            if(!c.bound)throw new System.InvalidOperationException("Missing roof address "+(RoofId)i);
            c.first=vertices.Count;
            if(i>=(int)RoofId.Oxygen){
                Rod(0xffbf72,p-V(0,.013f,0),p+V(0,-.013f,-.022f),.0016f,6);
                Rod(Trim,p-V(0,.012f,0),p-V(0,.015f,0),.0035f,10);
            }else if(c.rotary){
                Rod(Knob,p-V(0,.011f,0),p-V(0,.029f,0),.011f,16);
                Box(Knob,p-V(0,.03f,0),V(.012f,.009f,.032f));
                Box(Guard,p-V(0,.035f,.007f),V(.0022f,.0012f,.016f));
                Box(Letter,p-V(0,.035f,.015f),V(.004f,.0013f,.0025f));
            }else{
                Rod(Chrome,p-V(0,.006f,0),p-V(0,.026f,0),.0036f,8);
                Rod(Knob,p-V(0,.022f,0),p-V(0,.035f,0),.0054f,9);
                Rod(Trim,p-V(0,.034f,0),p-V(0,.036f,0),.0043f,8);
            }
            c.end=vertices.Count;
        }
        BuildIndicators737();
        Flush();
        roofMesh=roofBatch.GetComponent<MeshFilter>().sharedMesh;
        roofRest=roofMesh.vertices;roofNormals=roofMesh.normals;
        roofWork=(Vector3[])roofRest.Clone();roofNormalWork=(Vector3[])roofNormals.Clone();
        PoseRoof737(0);
    }
    internal bool PoseRoof737(float dt)
    {
        if(!roofMesh)return false;
        bool changed=MoveIndicators737();
        for(int i=0;i<roof737.items.Length;i++){
            var c=roof737.items[i];float target=roof737.Angle(i);
            if(c.angle==target)continue;
            c.angle=dt<=0||float.IsNaN(c.angle)?target:Mathf.MoveTowards(c.angle,target,dt*690);
            var q=Quaternion.AngleAxis(c.angle,c.rotary?Vector3.up:Vector3.right);
            var pivot=c.pivot-V(0,c.rotary?0:.008f,0);
            // The batched mesh has one transform for the entire roof.
            // Move each pick centre with its own knob before compressing Z.
            if(i<(int)RoofId.Oxygen){
                var targetSwitch=switches[c.target];
                targetSwitch.center=RoofMap(pivot+q*V(0,c.rotary?-.029f:-.021f,0));
                switches[c.target]=targetSwitch;
            }
            for(int v=c.first;v<c.end;v++){
                roofWork[v]=pivot+q*(roofRest[v]-pivot);
                roofNormalWork[v]=q*roofNormals[v];
            }
            changed=true;
        }
        if(changed){roofMesh.vertices=roofWork;roofMesh.normals=roofNormalWork;}
        return changed;
    }
    internal float RoofStation737=>RoofMap(V(0,0,17.313f)).z;
    void CanopyRails()
    {
        // Recessed edge channels, clip blocks, Dzus screws, vents, cable
        // covers and paired grab handles follow the panel instead of the door.
        for(int s=-1;s<=1;s+=2){
            var p=RoofPoint(.439f*s,17.294f,-.027f);
            Box(0x36404d,p,V(.084f,.088f,1.221f));
            Box(0x202832,p-V(0,.043f,0),V(.061f,.009f,1.175f));
            for(int k=0;k<8;k++){
                var edge=p+V(.034f*s,-.047f,.151f*(k-3.5f));
                Fastener(edge,.0049f,-90);
                Box(0x57616a,edge-V(.034f*s,0,0),V(.05f,.006f,.009f));
            }
            for(int k=0;k<9;k++)Box(0x828c92,p+V(0,-.052f,-.208f+k*.012f),V(.042f,.009f,.004f),Quaternion.Euler(18,0,0));
            for(int k=0;k<2;k++){
                float z=17.56f+.218f*k;
                var foot=RoofPoint(.44f*s,z,.047f);
                Rod(Trim,foot,foot+V(0,.037f,0),.009f,12);
                Box(Guard,foot+V(0,.022f,0),V(.034f,.012f,.039f));
                if(k==0)Rod(Bakelite,foot,foot+V(0,0,.218f),.012f,14);
            }
            var w=RoofPoint(.439f*s,17.31f,.023f);
            Box(Slate,w+V(0,.003f,0),V(.065f,.009f,.13f));
            Legend("WIPER",w+V(0,-.003f,-.046f),.008f,Letter,-90);
            Legend("PARK",w+V(0,-.003f,.046f),.006f,Letter,-90);
            CeilingDial(w,false);
        }
    }
    // Front soffit: seams follow the sloping brow, leaving both eyebrow
    // apertures clear on early airframes. No geometry below the glass line.
    void Header737()
    {
        for(int s=-1;s<=1;s+=2){
            Vector3 Header(float u,float v,float recess=0){
                var front=Vector3.Lerp(V(0,.947f,18.91f),V(s*.91f,.992f,18.42f),u);
                var back=V(s*.94f,1.145f,17.936f);
                var p=Vector3.Lerp(V(back.x*u,back.y,back.z),front-V(.018f*s*u,0,.039f),v);
                p.y+=.019f*Mathf.Sin(Mathf.PI*v)-recess;
                return p;
            }
            Grid(0x393f48,20,16,(u,v)=>Header(u,v),s>0);
            Grid(0x333944,20,16,(u,v)=>Header(u,v),s<0);
            for(int b=0;b<3;b++){
                float u=b==0?.009f:b==1?.353f:.983f;
                for(int k=0;k<8;k++){
                    var p=Header(u,k*.125f,.001f);var q=Header(u,(k+1)*.125f,.001f);
                    Rod(0x202833,p,q,.0044f,8);
                    if(k%2==1)Fastener(p,.0045f,-90);
                }
            }
            for(int j=0;j<3;j++){
                float v=j==0?.43f:j==1?.865f:.945f;
                for(int k=0;k<12;k++){
                    var p=Header(k/12f,v,.003f);var q=Header((k+1)/12f,v,.003f);
                    Rod(j==0?0x20272d:j==1?0x535d66:0x232a31,p,q,j==0?.0032f:.0085f,9);
                    if(k%3==1)Fastener(Header(k/12f,v+.032f,.007f),.0035f,-90);
                }
            }
            for(int k=0;k<9;k++){
                float x=.4f+.017f*k;
                var a=Header(x,.563f,.003f);var b=Header(x,.757f,.003f);
                Rod(0x191e24,a,b,.0052f,7);
                Rod(0x737980,a+V(.005f*s,-.003f,0),b+V(.005f*s,-.003f,0),.0013f,6);
            }
            var at=Header(.737f,.66f,.003f);
            var down=V(0,-1,-.21f).normalized;
            Rod(0x171d22,at-down*.009f,at+down*.012f,.044f,24);
            Rod(0x656f79,at+down*.012f,at+down*.016f,.038f,24);
            Rod(0x333940,at+down*.016f,at+down*.021f,.033f,20);
            Rod(Knob,at+down*.021f,at+down*.023f,.026f,20);
            for(int k=-1;k<=1;k++)Rod(Bakelite,at+down*.024f+V(.012f*k,0,-.022f),
                at+down*.024f+V(.012f*k,0,.022f),.0017f,7);
            var post=V(s*.027f,.94f,18.85f);
            Rod(Slate,post,V(s*.027f,.581f,19.441f),.018f,10);
            for(int j=0;j<5;j++){
                var pin=Vector3.Lerp(post,V(s*.027f,.581f,19.441f),.082f+.205f*j);
                Rod(0x828990,pin-V(0,.009f,.012f),pin-V(0,.013f,.016f),.0033f,8);
            }
        }
    }
    struct Indication737
    {
        internal int first,end,source;
        internal bool lit;
    }
    Indication737[] bulbs737;
    void BuildIndicators737()
    {
        var targets=new System.Collections.Generic.List<Indication737>();
        void Flag(float x,float z,int source,int color,float w=.021f){
            int i=vertices.Count;
            Vector3 p=RoofPoint(x,z,.0084f);
            Panel(color,p+V(-w*.5f,0,-.005f),p+V(w*.5f,0,-.005f),
                p+V(w*.5f,0,.005f),p+V(-w*.5f,0,.005f),true);
            targets.Add(new Indication737{first=i,end=vertices.Count,source=source,lit=true});
        }
        const int amber=0xf2a34e,blue=0x589de3,green=0x81d481;
        for(int i=0;i<4;i++){
            Flag(-.307f+.036f*(i-1.5f),17.472f,i,amber);
            Flag(.103f+.035f*(i-1.5f),16.937f,4+i,green);
            Flag(.103f+.035f*(i-1.5f),17.248f,8+i,amber);
        }
        for(int i=0;i<3;i++){
            Flag(-.149f+.04f*(i-1),17.437f,12+i,amber);
            Flag(-.149f+.04f*(i-1),17.464f,15+i,blue);
            Flag(.292f+.057f*(i-1),17.315f,18+i,amber,.032f);
        }
        Flag(-.0435f,17.527f,21,blue);Flag(-.0085f,17.527f,22,blue);
        Flag(-.175f,17.57f,23,blue);Flag(-.123f,17.57f,24,blue);
        for(int i=0;i<12;i++)Flag(.103f+(i%3-1)*.039f,17.406f+i/3*.031f,25+i,amber);
        if(!vintage){
            // Each meter is a group of low-cost seven-segment faces in
            // the switch mesh. There is no per-frame texture allocation.
            for(int digit=0;digit<6;digit++)for(int j=0;j<7;j++){
                int start=vertices.Count;
                var p=RoofPoint(-.149f+(digit<3?-.027f:.027f)+(digit%3-1)*.012f,16.965f,.009f);
                bool horizontal=j==0||j==3||j==6;
                float w=horizontal?.004f:.0009f,h=horizontal?.001f:.005f;
                p+=V(horizontal?0:j==1||j==4?-.004f:.004f,0,j==0?-.012f:j<3?-.006f:j==3?0:j<6?.006f:.012f);
                Panel(0xcbdc84,p+V(-w,0,-h),p+V(w,0,-h),p+V(w,0,h),p+V(-w,0,h),true);
                targets.Add(new Indication737{first=start,end=vertices.Count,source=37+digit*7+j,lit=true});
            }
        }
        bulbs737=targets.ToArray();
    }
    static readonly int[] digit737={119,36,93,109,46,107,123,37,127,111};
    bool Lit737(int k){
        var p=roof737;
        if(p.BusVolts<1)return false;
        if(k<4)return !(k<2?p.Left:p.Right)||!p.On(RoofId.Fuel1+k);
        if(k<8)return (k<6?p.Left:p.Right)&&p.On(RoofId.Win1+(k-4));
        if(k<12)return (k==8||k==9?p.PressureA:p.PressureB)<1600;
        if(k<15)return k==12?!p.Left:k==14?!p.Right:!p.On(RoofId.Bus);
        if(k<18)return k==15?!p.On(RoofId.GenL):k==17?!p.On(RoofId.GenR):p.ApuSpeed>.94f;
        if(k<21)return k==19?!p.On(RoofId.Isolation):p.Air<5&&p.On(k==18?RoofId.PackL:RoofId.PackR);
        if(k<23)return p.On(k==21?RoofId.Att:RoofId.Grd);
        if(k<25)return k==23?p.Left:p.Right;
        if(k<37)return indicatedDoor>.001f&&(k-25)%3!=1;
        int d=(k-37)/7;
        int val=Mathf.RoundToInt(d<3?p.DC:p.AC);
        int div=d%3==0?100:d%3==1?10:1;
        return (div==1||val>=div)&&(digit737[val/div%10]&(1<<((k-37)%7)))!=0;
    }
    bool MoveIndicators737(){
        bool any=false;
        for(int k=0;k<bulbs737.Length;k++){
            var item=bulbs737[k];
            bool on=Lit737(item.source);
            if(item.lit==on)continue;
            bulbs737[k].lit=on;any=true;
            for(int v=item.first;v<item.end;v++)
                roofWork[v]=roofRest[v]+(on?Vector3.zero:Vector3.up*.016f);
        }
        return any;
    }
}
