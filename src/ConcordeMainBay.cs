using UnityEngine;

internal sealed partial class Jet
{
    // Common door, sill and fairing stations, in metres from the nose.
    // Fit the doors and returns to both the bogie and the ogival wing.
    const float MainFrontC=ConcordeSystems.Main-1.606f,MainRearC=ConcordeSystems.Main+1.606f;
    const float KeelC=.105f,BreakC=3.165f,OuterC=4.325f;
    const float BayRoofC=-.712f;

    static float WingLeadC(float x)=>StationCurveC(wingC,x,1);
    static float BayFrontAtC(float x)=>Mathf.Max(MainFrontC,WingLeadC(x)+.095f);
    static float FrontFairingStartC(float x)=>Mathf.Max(MainFrontC-3.44f,WingLeadC(x)+.012f);
    static float BayStationC(float x,float u)=>Mathf.Lerp(BayFrontAtC(x),MainRearC,u);

    static float BaySkinC(float x)
    {
        float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.65f,4.95f,x));
        return -2.345f+1.125f*blend+.041f*x*x/18.71f;
    }
    static Vector3 BayPointC(int side,float x,float d,float offset=0)
        =>C(side*x,BaySkinC(x)+offset,d);

    // Cut the lower wing skin at the wheel well instead of drawing an
    // unbroken wing through the landing gear. The top skin is continuous.
    void LowerWingC(int side)
    {
        float End(float x)=>x<1.47f||x>12.56f?1:Mathf.Lerp(.826f,.718f,Mathf.InverseLerp(1.47f,12.56f,x));
        float At(float x,float d)=>Mathf.InverseLerp(StationCurveC(wingC,x,1),StationCurveC(wingC,x,2),d);
        void Strip(float from,float to,int n,bool cut){
            float X(float u)=>Mathf.Lerp(from,to,u);
            float Front(float x)=>cut?At(x,BayFrontAtC(x)):1;
            float Rear(float x)=>cut?At(x,MainRearC):.12f;
            Grid(Al,n,11,(u,v)=>{
                float x=X(u);
                return FoilC(side,x,v*Mathf.Min(.12f,Front(x)),-1);
            },side>0);
            if(cut){
                Grid(SkinPaint,n,22,(u,v)=>{
                    float x=X(u);
                    return FoilC(side,x,Mathf.Lerp(.12f,Mathf.Max(.12f,Front(x)),v),-1);
                },side>0);
                Grid(Al,n,8,(u,v)=>{
                    float x=X(u);
                    return FoilC(side,x,Mathf.Lerp(Rear(x),Mathf.Max(.12f,Rear(x)),v),-1);
                },side>0);
            }
            Grid(SkinPaint,n,53,(u,v)=>{
                float x=X(u);
                return FoilC(side,x,Mathf.Lerp(Mathf.Max(.12f,Rear(x)),End(x),v),-1);
            },side>0);
        }
        Strip(.88f,OuterC,64,true);
        Strip(OuterC,12.78f,72,false);
    }

    void MainBayC(ConcordeGear leg)
    {
        int side=leg.Side;
        const int liner=0x90988e,web=0x738072,seal=0x343e40;
        Begin("Concorde main bay fairing "+side,root,Vector3.zero);
        Vector3 Edge(float x,float d,float h=0)=>BayPointC(side,x,d,h);
        Vector3 Shoulder(float x,float d){
            float lead=StationCurveC(wingC,x,1),end=StationCurveC(wingC,x,2);
            float wing=FoilC(side,x,Mathf.InverseLerp(lead,end,d),-1).y;
            float body=BellyC(d,Mathf.Min(x,SectionC(d,1)));
            return C(side*x,Mathf.Min(wing,body)+.025f,d);
        }
        // Keep every part of the fairing behind the swept wing leading
        // edge. The opening, doors and jambs use the same curved stations.
        const float width=OuterC+.285f;
        float Boundary(float x,int end)=>end==0?BayFrontAtC(x):MainRearC;
        float BlendEnd(float x,int end)=>end==0?FrontFairingStartC(x):MainRearC+4.05f;
        float Outboard(float u)=>OuterC+(width-OuterC)*Mathf.Sin(u*Mathf.PI*.5f);
        Grid(SkinPaint,4,32,(u,v)=>Edge(u*KeelC,BayStationC(u*KeelC,v)),side>0);
        Grid(SkinPaint,12,32,(u,v)=>{
            float x=Outboard(u),d=BayStationC(x,v);
            return Vector3.Lerp(Edge(x,d),Shoulder(x,d),1-Mathf.Cos(u*Mathf.PI*.5f));
        },side>0);
        for(int end=0;end<2;end++){
            int edge=end;
            Vector3 Outside(float x,float v,float blend){
                float d=Mathf.Lerp(Boundary(x,edge),BlendEnd(x,edge),v);
                return Vector3.Lerp(Edge(x,d),Shoulder(x,d),blend);
            }
            Grid(SkinPaint,72,24,(u,v)=>Outside(u*OuterC,v,Mathf.SmoothStep(0,1,v)),(side>0)==(end==1));
            Grid(SkinPaint,12,24,(u,v)=>Outside(Outboard(u),v,
                1-Mathf.Cos(u*Mathf.PI*.5f)*(1-Mathf.SmoothStep(0,1,v))),(side>0)==(end==1));
        }

        // Form a shallow crown over the trunnion, tangent to the wing at
        // the forward and outboard edges of the fairing.
        Grid(SkinPaint,54,76,(u,v)=>{
            float x=Mathf.Lerp(2.10f,width,u),start=FrontFairingStartC(x);
            float d=Mathf.Lerp(start,MainRearC+4.05f,v);
            float span=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.10f,2.88f,x))*
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(width,OuterC,x));
            float rise=Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,BayFrontAtC(x),d))*
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(MainRearC+4.05f,MainRearC,d));
            float chord=Mathf.InverseLerp(WingLeadC(x),StationCurveC(wingC,x,2),d);
            float top=FoilC(side,x,chord,1).y-.012f;
            return C(side*x,Mathf.Lerp(top,-.627f,span*rise),d);
        },side<0);
        Begin("Concorde lined wheel bay "+side,root,Vector3.zero);
        for(int end=0;end<2;end++){
            int edge=end;
            float sign=end==0?-1:1;
            Grid(liner,72,4,(u,v)=>{
                float x=Mathf.Lerp(KeelC,OuterC,u),d=Boundary(x,edge);
                return Vector3.Lerp(Edge(x,d),C(side*x,BayRoofC,d),v);
            },(side>0)==(end==0));
            float wall=end==0?KeelC:OuterC;
            Grid(web,24,3,(u,v)=>{
                float at=BayStationC(wall,u);
                return Vector3.Lerp(Edge(wall,at),C(side*wall,BayRoofC,at),v);
            },(side>0)==(end==1));
            for(int k=0;k<12;k++){
                float x=Mathf.Lerp(.185f,4.25f,k/11f);
                float d=Boundary(x,edge);
                var foot=Edge(x,d-sign*.023f,.047f);
                Rod(web,foot,C(side*x,BayRoofC,d-sign*.023f),.021f,9);
                Rod(Al,foot,foot+Vector3.up*.043f,.026f,12);
            }
            for(int k=0;k<3;k++){
                float y=-.813f-.065f*k;
                for(int n=0;n<12;n++){
                    float a=Mathf.Lerp(.17f,4.22f,n/12f),b=Mathf.Lerp(.17f,4.22f,(n+1)/12f);
                    Rod(k==1?Guard:Steel,C(side*a,y,Boundary(a,edge)-sign*.051f),
                        C(side*b,y,Boundary(b,edge)-sign*.051f),.012f,10);
                }
                for(int n=0;n<7;n++){
                    float x=.34f+n*.61f;
                    var p=C(side*x,y,Boundary(x,edge)-sign*.051f);
                    Rod(Al,p-V(.012f,0,0),p+V(.012f,0,0),.017f,10);
                }
            }
        }
        Grid(liner,72,32,(u,v)=>{
            float x=Mathf.Lerp(KeelC,OuterC,u);
            return C(side*x,BayRoofC,BayStationC(x,v));
        },side>0);
        for(int n=0;n<9;n++){
            float d=MainFrontC+.104f+n*.375f;
            for(int k=0;k<3;k++){
                float from=1.42f+k*.615f,to=from+.615f;
                if(d<BayFrontAtC(to)+.035f)break;
                Box(web,C(side*(from+to)*.5f,BayRoofC-.023f,d),V(to-from,.046f,.053f));
                Box(Al,C(side*(from+to)*.5f,BayRoofC-.046f,d),V(to-from,.009f,.082f));
            }
        }
        // Deep perimeter rebates back the clearance around each leaf.
        for(int j=0;j<2;j++){
            bool outboard=j==1;
            float hinge=outboard?OuterC:KeelC,sign=outboard?-1:1;
            float lo=outboard?BreakC+.004f:KeelC+.004f;
            float hi=outboard?OuterC-.004f:BreakC-.004f;
            var pin=Edge(hinge,BayStationC(hinge,.5f),.012f);
            for(int n=0;!outboard&&n<3;n++){
                float at=BayStationC(hinge,(n+.5f)/3);
                Rod(Al,Edge(hinge,at-.105f,.021f),Edge(hinge,at+.105f,.021f),.024f,14);
                Rod(seal,Edge(hinge,at-.029f,.021f),Edge(hinge,at+.029f,.021f),.026f,14);
            }
            if(outboard)leg.SecondarySeat=pin;
            leg.Doors[j]=Begin("Concorde gear door "+side+" "+j,root,pin);
            Vector3 Face(float u,float v,float h){
                float x=Mathf.Lerp(lo,hi,u);
                return Edge(x,Mathf.Lerp(BayFrontAtC(x)+.005f,MainRearC-.005f,v),h);
            }
            if(outboard)for(int k=0;k<leg.SecondaryMounts.Length;k++){
                var bolt=Face(.66f,.29f+.40f*k,.062f);
                leg.SecondaryMounts[k]=bolt-pin;
                var basePoint=bolt-Vector3.up*.017f;
                Box(web,basePoint,V(.112f,.036f,.149f));
                Rod(0x585e60,bolt-V(0,0,.051f),bolt+V(0,0,.051f),.036f,14);
            }
            Grid(SkinPaint,36,8,(u,v)=>Face(u,v,0),side>0);
            Grid(liner,36,8,(u,v)=>Face(u,v,.032f),side<0);
            for(int k=0;k<2;k++){
                Grid(seal,36,1,(u,v)=>Face(u,k,.032f*v),(k==0)==(side>0));
                Grid(seal,8,1,(u,v)=>Face(k,u,.032f*v),(k==1)==(side>0));
                int end=k;
                Grid(seal,36,1,(u,v)=>{
                    float x=Mathf.Lerp(lo,hi,u),d=Boundary(x,end)+(end==0?1:-1)*.005f*v;
                    return Edge(x,d,.008f);
                },(side>0)==(k==0));
            }
            Grid(seal,1,8,(u,v)=>Edge(hinge+sign*.005f*u,BayStationC(hinge,v),.008f),side*sign>0);
            if(!outboard)Grid(seal,1,8,(u,v)=>Edge(BreakC+.012f*(u-.5f),BayStationC(BreakC,v),.012f),side>0);
            for(int k=0;k<7;k++){
                float at=(k+.5f)/7;
                for(int i=0;i<12;i++)
                    Rod(web,Face(.023f+.954f*i/12,at,.043f),Face(.023f+.954f*(i+1)/12,at,.043f),.015f,9);
                for(int i=0;i<4;i++){
                    var p=Face((i+.5f)/4,at,.055f);
                    Rod(Al,p,p+Vector3.up*.006f,.009f,10);
                }
            }
            for(int i=0;i<3;i++){
                float x=.058f+.442f*i;
                Rod(web,Face(x,.02f,.044f),Face(x,.98f,.044f),.012f,9);
            }
            Flush();
            Begin("Concorde main hinge brackets "+side+" "+j,root,Vector3.zero);
        }
    }
}
