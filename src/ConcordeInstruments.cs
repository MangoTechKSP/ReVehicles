using UnityEngine;

internal sealed partial class Jet
{
    // Four Olympus columns. Axes and windows share the same physical-unit
    // value. A single dynamic mesh serves all sixteen mechanical counters.
    Mesh drumsC;
    Vector2[] drumUvC;
    int[] lastDrumC;
    static int NeedleIndexC(int row,int engine)=>
        (row==0?16:row==1?12:row==2?24:row==3?20:28)+engine;
    static Vector3 PowerFaceC(int row,int engine,float f,float z)=>
        V((engine-1.5f)*.105f,f+.922f-.092f*row,z+.883f);
    static float GaugeSpanC(int row)=>row<2?100:row==2?30:row==3?800:120;
    internal static float PointerAngleC(int row,float displayed)
    {
        float value=Mathf.Clamp(displayed,0,GaugeSpanC(row));
        return row==4?120-2.5f*value:90-180*value/GaugeSpanC(row);
    }

    void OlympusGauges(Transform deck,float f,float z)
    {
        Begin("Olympus panel cases, glass rings and engraved scales",deck,Vector3.zero);
        CastPanel(DeckShadeC,V(0,f+.728f,z+.921f),V(.443f,.503f,.043f),Quaternion.identity,.009f);
        for(int row=0;row<5;row++)
        for(int engine=0;engine<4;engine++){
            var p=PowerFaceC(row,engine,f,z);
            Vector3 P(float x,float y,float d)=>p+V(x,y,-d);
            Vector3 Tick(float value,float radius,float depth){
                float a=PointerAngleC(row,value)*Mathf.Deg2Rad;
                return P(-Mathf.Sin(a)*radius,Mathf.Cos(a)*radius,depth);
            }
            CastPanel(PlateOlympic,p+V(0,0,.012f),V(.103f,.091f,.020f),Quaternion.identity,.008f);
            if(row==0||row==4){
                int color=row==4?0x949486:engine==0?0x354728:engine==3?0x8d6425:0x29465c;
                CastPanel(color,P(.030f,-.029f,.0001f),V(.039f,.035f,.003f),Quaternion.identity,.004f);
                if(row==0)Legend(engine==0?"G":engine==3?"Y":"B",P(.0355f,-.039f,.002f),.005f,ScaleC);
            }
            Rod(SatinC,P(0,0,-.003f),P(0,0,.002f),.0453f,48);
            Rod(DialEdgeC,P(0,0,.002f),P(0,0,.0035f),.0435f,48);
            Rod(FaceC,P(0,0,.0035f),P(0,0,.0048f),.0415f,48);
            for(int s=-1;s<=1;s+=2){
                var head=P(s*.044f,.039f,.001f);
                Rod(0x656866,head,head-V(0,0,.0015f),.0036f,14);
                Box(FaceC,head-V(0,0,.0018f),V(.0052f,.00085f,.0007f),Quaternion.Euler(0,0,s*(25+engine*14)));
            }
            if(row==1||row==3){
                var lens=P(-.0325f,.037f,.003f);
                Rod(FaceC,lens,lens-V(0,0,.0025f),.0046f,16);
                Ball(row==1?0x64261e:0x765322,lens-V(0,0,.0028f),V(.003f,.003f,.002f),12);
            }
            if(row==0||row==1||row==3){
                float start=row==0?60:row==1?39:151;
                float end=GaugeSpanC(row)*(row==3?.814f:.963f);
                for(int i=0;i<24;i++){
                    float v0=Mathf.Lerp(start,end,i/24f),v1=Mathf.Lerp(start,end,(i+1)/24f);
                    Panel(0x528963,Tick(v0,.0367f,.0051f),Tick(v1,.0367f,.0051f),
                        Tick(v1,.0353f,.0051f),Tick(v0,.0353f,.0051f));
                }
            }
            int major=row==2?3:row==3?4:row==4?6:5;
            int divisions=row==4?4:2;
            for(int tick=0;tick<=major*divisions;tick++){
                float value=tick*GaugeSpanC(row)/(major*divisions);
                bool big=tick%divisions==0;
                Rod(ScaleC,Tick(value,.039f,.0056f),Tick(value,big?.033f:.036f,.0056f),big?.00053f:.00036f,6);
                if(!big)continue;
                var mark=Tick(value,row==4?.0273f:value>=100?.0243f:.0265f,.006f);
                string number=Mathf.RoundToInt(row==3?value/100:value).ToString();
                Legend(number,mark,row==4?.0061f:.0065f,ScaleC);
            }
            if(row!=2&&row!=4){
                var line=P(.035f,-.0048f,.006f);
                Box(LimitC,line,V(.011f,.00175f,.0006f),Quaternion.Euler(0,0,-6));
            }
            Legend(engineRowsC[row],P(0,row==4?-.0105f:.0083f,.006f),row==4?.0072f:.0077f,ScaleC);
            if(row!=4){
                CastPanel(0x302e28,P(0,-.0215f,.0056f),V(.047f,.015f,.0012f),Quaternion.identity,.0005f);
                Box(0x0e100e,P(0,-.0215f,.0064f),V(.044f,.013f,.0005f));
                Legend(row<2?"RPM":row==2?"KG/H X1000":"C X100",P(0,-.009f,.006f),.0042f,ScaleC);
            }
        }
        for(int row=0;row<5;row++)
        for(int engine=0;engine<4;engine++){
            int idx=NeedleIndexC(row,engine);
            var pin=PowerFaceC(row,engine,f,z)-Vector3.forward*.008f;
            analogC[idx]=Begin("Concorde instrument pointer "+idx,deck,pin);
            Panel(NeedleC,pin+V(-.0016f,-.003f,0),pin+V(-.00065f,.036f,0),
                pin+V(.00065f,.036f,0),pin+V(.0016f,-.003f,0));
            Rod(FaceC,pin+V(0,0,.0004f),pin-V(0,0,.001f),.0036f,14);
            Rod(0x67543a,pin-V(0,0,.001f),pin-V(0,0,.0015f),.0013f,12);
        }
        BuildDrumsC(deck,f,z);
    }

    void BuildDrumsC(Transform deck,float f,float z)
    {
        var node=Begin("Olympus sixteen drum counters",deck,Vector3.zero);
        int count=16*5;
        var points=new Vector3[count*4];
        var triangles=new int[count*6];
        drumUvC=new Vector2[points.Length];
        lastDrumC=new int[16];
        for(int k=0;k<count;k++){
            int window=k/5;
            lastDrumC[window]=-1;
            int a=k*4,b=k*6;
            Vector3 digit=PowerFaceC(window/4,window%4,f,z)+V((k%5-2)*.0079f,-.0215f,-.007f);
            var u=Vector3.right*.0035f;
            var v=Vector3.up*.0049f;
            points[a]=digit-u+v;points[a+1]=digit+u+v;points[a+2]=digit+u-v;points[a+3]=digit-u-v;
            triangles[b]=a;triangles[b+1]=a+1;triangles[b+2]=a+2;
            triangles[b+3]=a;triangles[b+4]=a+2;triangles[b+5]=a+3;
        }
        drumsC=new Mesh{name="Olympus counter glass"};
        drumsC.MarkDynamic();
        drumsC.vertices=points;
        drumsC.triangles=triangles;
        drumsC.RecalculateBounds();
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=drumsC;
        var display=node.gameObject.AddComponent<MeshRenderer>();
        if(!glyphPaintC)CreateGlyphSheetC();
        display.sharedMaterial=glyphPaintC;
        display.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        display.receiveShadows=false;
    }

    bool SetDrumC(int row,int engine,float value)
    {
        int window=row*4+engine;
        // RPM in tenths of a percent, fuel in hundredths of a tonne per
        // hour, EGT in whole degrees C. No strings on the update path.
        int decimals=row<2?1:row==2?2:0;
        int number=Mathf.RoundToInt(value*(decimals==0?1:decimals==1?10:100));
        if(lastDrumC[window]==number)return false;
        lastDrumC[window]=number;
        for(int i=0;i<5;i++){
            int code;
            if(i==decimals&&decimals!=0)code=38;
            else if(number==0&&i>(decimals==0?0:decimals+1))code=40;
            else{code=number%10;number/=10;}
            int k=(window*5+4-i)*4;
            float x=(code%16*32+6)/512f,y=(128+code/16*32+2)/256f;
            drumUvC[k]=new Vector2(x,y+28f/256);
            drumUvC[k+1]=new Vector2(x+20f/512,y+28f/256);
            drumUvC[k+2]=new Vector2(x+20f/512,y);
            drumUvC[k+3]=new Vector2(x,y);
        }
        return true;
    }

    void ShowOlympusC()
    {
        if(!drumsC)return;
        bool changed=false;
        for(int i=0;i<4;i++){
            bool reheat=(ReheatC&(1<<i))!=0;
            float rpm=Mathf.Clamp01(jumboN1[i]);
            for(int row=0;row<5;row++){
                float reading=row==0?100*Mathf.Sqrt(rpm):row==1?100*rpm:
                    row==2?jumboFlow[i]/1000:row==3?800*(.78f*rpm+(reheat?.17f:0)):
                    100*ConcordeSystems.NozzleArea(rpm,ConcordeSystems.Ramp(MachC),reheat,ReverseC);
                if(float.IsNaN(reading)||float.IsInfinity(reading))reading=0;
                if(row<4)changed|=SetDrumC(row,i,Mathf.Clamp(reading,0,GaugeSpanC(row)));
                analogC[NeedleIndexC(row,i)].localRotation=Quaternion.Euler(0,0,PointerAngleC(row,reading));
            }
            annunciatorsC[i].SetColor("_EmissionColor",reheat?new Color(.66f,.35f,.047f):Color.black);
            bool reverseUp=ReverseC>.89f||ReverseC>.014f&&Mathf.Repeat(Time.unscaledTime,1)<.5f;
            annunciatorsC[4+i].SetColor("_EmissionColor",reverseUp?new Color(.098f,.227f,.441f):Color.black);
        }
        if(changed)drumsC.uv=drumUvC;
    }
}
