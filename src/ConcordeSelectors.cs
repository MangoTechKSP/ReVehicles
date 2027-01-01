using UnityEngine;

internal sealed partial class Jet
{
    const int AfcsPlate=0x25323b,AfcsCap=0xb2afa2,AfcsShell=0x182126;
    readonly Transform[] afcsHandC=new Transform[19];
    readonly Material[] afcsBarC=new Material[19];
    readonly Vector3[] afcsRestC=new Vector3[19];
    readonly float[] afcsKeyTimeC=new float[19];
    readonly float[] afcsAnglesC=new float[19];

    internal void PressAfcsC(int id,int sign)
    {
        if(id<0||id>=afcsHandC.Length)return;
        afcsKeyTimeC[id]=Time.unscaledTime+.16f;
        afcsAnglesC[id]=Mathf.Repeat(afcsAnglesC[id]+sign*18,360);
    }
    void AfcsHardwareC(Transform deck,float f,float z)
    {
        var plate=V(0,f+1.230f,z+.856f);
        Vector3 P(float x,float y,float d=0)=>plate+V(x,y,-d);
        Begin("Concorde automatic flight control face",deck,Vector3.zero);
        CastPanel(AfcsPlate,plate,V(1.091f,.205f,.042f),Quaternion.identity,.010f);
        for(int n=-1;n<=1;n+=2){
            var border=P(n*.534f,0,.024f);
            CastPanel(AfcsShell,border,V(.016f,.207f,.023f),Quaternion.identity,.005f);
            foreach(int h in new[]{-1,0,1}){
                var head=border+V(0,.086f*h,-.012f);
                Rod(EdgeOlympic,head,head-Vector3.forward*.003f,.006f,16);
                Box(FaceC,head-V(0,0,.0034f),V(.009f,.0015f,.0008f),Quaternion.Euler(0,0,32-24*n*h));
            }
            Box(0x635445,P(0,n*.099f,.022f),V(1.05f,.002f,.003f));
        }
        // The selector windows, mode annunciators and legends remain fixed
        // while the piano keys, latching buttons and knobs move below them.
        float[] locations={-.317f,-.112f,.241f};
        string[] legends={"SPEED SELECT","HEADING","ALTITUDE"};
        for(int i=0;i<3;i++){
            var p=P(locations[i],-.017f,.025f);
            CastPanel(0x090e11,p,V(.117f,.029f,.015f),Quaternion.identity,.004f);
            afcsValuesC[i]=new ReadoutC(this,deck,p-V(0,0,.008f),.098f,.020f,"---",false);
            Legend(legends[i],p+V(0,-.020f,-.0001f),.008f,ScaleC);
        }
        for(int i=0;i<4;i++){
            var p=P(-.435f+.094f*i,.081f,.026f);
            int slot=0x7103927+i;
            modeLampsC[i]=Paint(slot);
            modeLampsC[i].EnableKeyword("_EMISSION");
            CastPanel(slot,p,V(.087f,.021f,.011f),Quaternion.identity,.003f);
            afcsModeC[i]=new ReadoutC(this,deck,p-V(0,0,.0065f),.076f,.014f,
                i==0?"AT":i==1?"HDG":i==2?"ALT":"AP",false);
        }
        Legend("AUTOTHROTTLE",P(-.451f,.002f,.022f),.011f,ScaleC);
        Legend("AUTOPILOT",P(.036f,.002f,.022f),.011f,ScaleC);
        Legend("VERT SPEED",P(.355f,-.014f,.022f),.010f,ScaleC);
        Legend("INST",P(.469f,-.014f,.022f),.010f,ScaleC);
        for(int i=0;i<4;i++){
            float x=i<2?-.482f+.061f*i:.005f+.061f*(i-2);
            var anchor=P(x,-.025f,.028f);
            CastPanel(0x0b1016,anchor-V(0,.027f,0),V(.055f,.085f,.016f),Quaternion.identity,.004f);
            Rod(EdgeOlympic,anchor-V(.024f,0,.014f),anchor+V(.024f,0,-.014f),.007f,16);
        }
        for(int i=0;i<4;i++){
            float x=i<2?-.482f+.061f*i:.005f+.061f*(i-2);
            string label=(i<2?"AT":"AP")+(1+i%2);
            var hinge=P(x,-.025f,.042f);
            var tip=hinge+V(0,-.044f,-.012f);
            var key=afcsHandC[i]=Begin("Concorde "+label+" piano key",deck,hinge);
            CastPanel(FaceC,hinge+V(0,-.022f,-.006f),V(.039f,.057f,.017f),Quaternion.Euler(16,0,0),.004f);
            CastPanel(AfcsCap,tip,V(.046f,.026f,.025f),Quaternion.identity,.004f);
            Legend(label,tip-V(0,0,.013f),.012f,FaceC);
            Hot(Command.ConcordeAfcs,label+" | Engage / release",tip,V(.047f,.038f,.029f),key,i);
        }
        void Push(ConcordeMode mode,float x,float y,string first,string second)
        {
            int id=(int)mode;
            var p=P(x,y,.039f);
            string title=mode==ConcordeMode.Disconnect?"Disconnect autopilot and autothrottle":first+" "+second;
            Begin("AFCS bezel "+title,deck,Vector3.zero);
            CastPanel(AfcsShell,p+V(0,0,.010f),V(.081f,.043f,.020f),Quaternion.identity,.004f);
            afcsRestC[id]=p;
            var push=afcsHandC[id]=Begin("AFCS key "+title,deck,p);
            bool disc=mode==ConcordeMode.Disconnect;
            CastPanel(disc?0x813c34:AfcsCap,p,V(.074f,.036f,.019f),Quaternion.identity,.004f);
            int ink=disc?ScaleC:0x191c20;
            Legend(first,p+V(0,.004f,-.0102f),.010f,ink);
            Legend(second,p+V(0,-.008f,-.0102f),.010f,ink);
            int lens=0x620171b+id;
            afcsBarC[id]=Paint(lens);
            afcsBarC[id].EnableKeyword("_EMISSION");
            CastPanel(lens,p+V(0,.013f,-.010f),V(.046f,.004f,.002f),Quaternion.identity,.0007f);
            Hot(Command.ConcordeAfcs,title,p,V(.078f,.039f,.024f),push,id);
        }
        Push(ConcordeMode.MachHold,-.474f,.039f,"MACH","HOLD");
        Push(ConcordeMode.IasHold,-.381f,.039f,"IAS","HOLD");
        Push(ConcordeMode.IasAcquire,-.288f,.039f,"IAS","ACQ");
        Push(ConcordeMode.HeadingHold,-.185f,.039f,"HDG","HOLD");
        Push(ConcordeMode.HeadingSelect,-.092f,.039f,"HDG","SEL");
        Push(ConcordeMode.RollHold,.001f,.039f,"ROLL","HOLD");
        Push(ConcordeMode.PitchHold,.099f,.039f,"PITCH","HOLD");
        Push(ConcordeMode.AltitudeHold,.193f,.039f,"ALT","HOLD");
        Push(ConcordeMode.AltitudeSelect,.286f,.039f,"ALT","SEL");
        Push(ConcordeMode.VerticalSpeed,.379f,.039f,"VERT","SPEED");
        Push(ConcordeMode.Disconnect,.472f,.039f,"AP AT","DISC");
        Begin("Concorde mode separators",deck,Vector3.zero);
        foreach(float x in new[]{-.236f,-.027f,.106f,.307f,.412f})
            Box(0x172026,P(x,-.046f,.023f),V(.002f,.091f,.003f));
        Legend("FLIGHT CONTROL",P(.251f,.081f,.022f),.011f,ScaleC);
        for(int i=0;i<5;i++){
            var p=P(i<3?locations[i]:i==3?.355f:.469f,-.066f,.038f);
            int id=(int)ConcordeMode.AirspeedSelector+i;
            var knob=Begin("Concorde selector "+i,deck,p);
            if(i<4)afcsHandC[id]=knob;
            Rod(FaceC,p+V(0,0,.012f),p-V(0,0,.023f),.024f,32);
            for(int j=0;j<20;j++){
                float a=j*Tau/20;
                var ridge=p+V(.024f*Mathf.Cos(a),.024f*Mathf.Sin(a),0);
                Rod(0x393b39,ridge+V(0,0,.006f),ridge-V(0,0,.020f),.0025f,8);
            }
            Rod(0x1e2224,p-V(0,0,.023f),p-V(0,0,.026f),.021f,32);
            Box(ScaleC,p+V(0,.012f,-.0265f),V(.003f,.014f,.001f));
            if(i==4){
                dimControlC=knob;
                Hot(Command.ConcordeInstrumentDim,"Instrument lighting dimmer",p,V(.053f,.055f,.063f),knob);
            }else Hot(Command.ConcordeAfcs,i==3?"Vertical speed selector":i==0?"IAS selector":
                i==1?"HDG selector":"ALT selector",p,V(.054f,.055f,.063f),knob,id);
        }
    }
    Transform dimControlC;
    void MoveAutoflightC()
    {
        var state=AfcsC;
        bool at=state!=null&&state.Throttles!=0,ap=state!=null&&state.Autopilot!=0;
        float dt=Application.isPlaying?Time.deltaTime:1;
        for(int i=0;i<4;i++){
            bool active=i<2?at&&(state.Throttles&(1<<i))!=0:ap&&state.Autopilot==i-1;
            var t=afcsHandC[i];
            t.localRotation=Quaternion.RotateTowards(t.localRotation,Quaternion.Euler(active?55:-6,0,0),dt*580);
        }
        for(int i=4;i<19;i++){
            var t=afcsHandC[i];
            if(i>=14&&i<=17){
                t.localRotation=Quaternion.RotateTowards(t.localRotation,Quaternion.Euler(0,0,-afcsAnglesC[i]),dt*340);
                continue;
            }
            bool selected=i<=6?at&&(int)state.SpeedMode==i-4:
                i<=9?ap&&(int)state.Lateral==(i==9?0:i-6):
                i<=13&&ap&&(int)state.Vertical==(i==13?0:i-9);
            bool pressed=afcsKeyTimeC[i]>Time.unscaledTime;
            var to=afcsRestC[i]+Vector3.forward*(pressed?.007f:selected?.002f:0);
            t.localPosition=Vector3.MoveTowards(t.localPosition,to,dt*.12f);
            afcsBarC[i].SetColor("_EmissionColor",selected?new Color(.85f,.46f,.11f):Color.black);
        }
        dimControlC.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(125,-125,gaugeLightC));
    }
}
