using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    const int ClothC=0x263a52,LeatherC=0x372e28,FaceC=0x10110f,DeckTrimC=0x404642,DeckPanelC=0x343c39,DeckShadeC=0x10110e;
    const int DeckFloorC=0x393a35,SatinC=0x2d2c26,DialEdgeC=0x303029;
    const int ScaleC=0x9d9d0b9,NeedleC=0x9dad6c9,LimitC=0x9bc5840;
    readonly Transform[] columnsC=new Transform[2];
    readonly Transform[] analogC=new Transform[32],feC=new Transform[18],tapeC=new Transform[4];
    internal ConcordeServices ServicesC;
    internal ConcordeAfcs AfcsC;
    readonly Transform[] serviceHandleC=new Transform[29];
    readonly Material[] serviceStatusC=new Material[29];
    ReadoutC servicePressureC,serviceDifferentialC,serviceBusC,serviceTargetC;
    Transform standbyHorizonC;
    readonly Vector3[] tapeOriginC=new Vector3[4];
    readonly float[] pilotIndicationC=new float[6];
    readonly Material[] modeLampsC=new Material[4];
    readonly Light[] floodC=new Light[2];
    float gaugeLightC=.67f,appliedGaugeLightC=-1;
    bool floodLightC;
    readonly ReadoutC[] afcsValuesC=new ReadoutC[3],afcsModeC=new ReadoutC[4];
    ReadoutC fuelDisplayC,radioDisplayC;
    string afcsSignatureC;
    Transform droopSelectorC;
    readonly Transform[] horizonC=new Transform[2],ladderC=new Transform[2];
    readonly Material[] annunciatorsC=new Material[9];
    internal float TrimC;
    internal int NoseSelectC;
    readonly ReadoutC[] messageC=new ReadoutC[2],machReadoutC=new ReadoutC[2],altitudeReadoutC=new ReadoutC[2];
    int lastDeckMachC=int.MinValue,lastDeckAltitudeC=int.MinValue;
    float nextCabinMessageC;

    void ConcordeCabin()
    {
        const int liner=0xd5ccba;
        Begin("Concorde aisle carpet and cabin window liners",cabin,Vector3.zero);
        float y0=ConcordeSystems.Floor(ConcordeSystems.Z(11)),y1=ConcordeSystems.Floor(ConcordeSystems.Z(50.0f));
        // The tail tapers. Follow the inner shell on both edges instead
        // of pushing a constant-width rectangular slab through the belly.
        for(int side=-1;side<=1;side+=2){
            Vector3 FloorEdge(float u,float v,float depth){
                float d=Mathf.Lerp(10.78f,50.19f,v),y=ConcordeSystems.Floor(ConcordeSystems.Z(d))-depth;
                float span=SkinC(1,d,y,.06f).x;
                return C(side*u*span,y,d);
            }
            Grid(0x4e5664,6,144,(u,v)=>FloorEdge(u,v,0),side<0);
            Grid(0x3e464e,6,144,(u,v)=>FloorEdge(u,v,.042f),side>0);
            Grid(0x4e5664,144,1,(u,v)=>FloorEdge(1,u,.042f*v),side>0);
            Rod(0x9b9a93,C(side*.245f,y0+.011f,11),C(side*.245f,y1+.011f,50),.0075f,10);
            var cuts=new SortedSet<float>{10.8f,50.19f};
            for(float d=11;d<50.19f;d+=.61f)cuts.Add(d);
            foreach(float d in windowsC){cuts.Add(d-CabinWindowC);cuts.Add(d+CabinWindowC);}
            for(int i=0;i<6;i++)if(ConcordeSystems.Side(i)==side){
                cuts.Add(ConcordeSystems.Exit(i)-ConcordeSystems.DoorWidth(i)*.5f-.016f);
                cuts.Add(ConcordeSystems.Exit(i)+ConcordeSystems.DoorWidth(i)*.5f+.016f);
            }
            float a=10.8f;
            foreach(float b in cuts){
                if(b<=a)continue;
                int door=ExitAtC(side,(a+b)*.5f);
                if(door<0)
                    BandC(side,a,b,liner,d=>ConcordeSystems.Floor(ConcordeSystems.Z(d)),d=>CenterWindowC(d)-WindowHalfHeightC,7,.105f,true);
                if(door<0&&!AtWindowC((a+b)*.5f))
                    BandC(side,a,b,liner,d=>CenterWindowC(d)-WindowHalfHeightC,d=>CenterWindowC(d)+WindowHalfHeightC,6,.105f,true);
                float midpoint=(a+b)*.5f;
                bool seatZone=(midpoint>=16.06f&&midpoint<=25.62f)||(midpoint>=28.62f&&midpoint<=43.07f);
                BandC(side,a,b,liner,d=>door<0?CenterWindowC(d)+WindowHalfHeightC:SillC(door)+ConcordeSystems.DoorHeight(door),
                    _=>seatZone?1.051f:4,13,.105f,true);
                a=b;
            }
            foreach(float station in windowsC){
                Vector3 Portal(float u,float outer,float inset){
                    float angle=Tau*u,c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                    float box=1/Mathf.Max(Mathf.Abs(c),Mathf.Abs(s));
                    float round=1/Mathf.Pow(Mathf.Pow(Mathf.Abs(c),3.4f)+Mathf.Pow(Mathf.Abs(s),3.4f),1/3.4f);
                    float scale=Mathf.Lerp(round*.811f,box,outer);
                    float d=station+CabinWindowC*c*scale;
                    return SkinC(side,d,CenterWindowC(d)+WindowHalfHeightC*s*scale,inset);
                }
                // A rolled bead returns into the liner around the window.
                Grid(0xa4a197,48,8,(u,v)=>Portal(u,.62f+.086f*Mathf.Cos(Tau*v),
                    .099f+.012f*Mathf.Sin(Tau*v)),side<0);
                Grid(0xd8ccba,48,10,(u,v)=>Portal(u,v,Mathf.Lerp(.035f,.105f,v)),side<0);
                Grid(0xb5ab9b,48,3,(u,v)=>Portal(u,.072f*v,.036f+.004f*v),side<0);
            }
        }
        Begin("Concorde ceiling panels and recessed light coves",cabin,Vector3.zero);
        for(int i=0;i<53;i++){
            float d=10.88f+i*.741f;
            Grid(i%2==0?0xded7ca:0xe0d9cb,40,4,(u,v)=>{
                float x=2*u-1;
                return C(x*.874f,1.425f-.244f*x*x,d+.741f*v);
            },true);
            for(int side=-1;side<=1;side+=2){
                Grid(0xc0c8cc,10,4,(u,v)=>{
                    float at=d+.741f*v;
                    var wall=SkinC(side,at,1.051f,.105f);
                    float y=Mathf.Lerp(1.181f,wall.y,u)-.039f*Mathf.Sin(u*Mathf.PI);
                    return C(Mathf.Lerp(side*.874f,wall.x,u),y,at);
                },side>0);
                Rod(0x73869a,C(side*.879f,1.172f,d),C(side*.879f,1.172f,d+.741f),.010f,14);
                bool seats=(d>=15.95f&&d<=25.67f)||(d>=28.61f&&d<=43.01f);
                if(seats)continue;
                Rod(0xa9a496,C(side*.915f,1.128f,d),C(side*.915f,1.128f,d+.741f),.022f,12);
                Rod(Diffuser,C(side*.909f,1.112f,d),C(side*.909f,1.112f,d+.739f),.012f,12);
            }
        }
        // Close off the pressure cabin ahead of the tail equipment bay.
        for(int bank=0;bank<2;bank++){
            // ShelfLeaf stores a deferred builder. Capture each side once.
            int side=bank==0?-1:1;
            Grid(liner,12,48,(u,v)=>{
                float y=Mathf.Lerp(y1-.04f,SectionC(50.14f,4),Mathf.Sin(v*Mathf.PI*.5f));
                return C(side*u*SkinC(1,50.14f,y,.04f).x,y,50.14f);
            },side<0);
            foreach(float d in new[]{12.18f,26.60f,49.69f}){
                var p=C(side*.762f,ConcordeSystems.Floor(ConcordeSystems.Z(d))+.84f,d);
                CastPanel(liner,p,V(.895f,1.67f,.096f),Quaternion.identity,.041f);
                Legend("EXIT",p+V(0,.658f,-.052f),.042f,0x8c312c);
            }
            for(int section=0;section<2;section++){
                float a=section==0?16.16f:28.70f,b=section==0?25.56f:43.03f;
                int n=section==0?9:14;
                for(int j=0;j<n;j++){
                    float width=(b-a)/n,station=a+(j+.5f)*width,z=ConcordeSystems.Z(station);
                    Vector3 Lid(float u,float v)=>C(side*(.573f+.228f*u*u),1.213f-.276f*u,station+(v-.5f)*(width-.021f));
                    var grip=Lid(.76f,.5f);
                    ShelfLeaf(side,z,width*.5f-.011f,123,16,Lid,grip,()=>{
                        Grid(0xd6d1c6,24,13,Lid,side>0);
                        foreach(int edge in new[]{0,1}){
                            for(int k=0;k<11;k++){
                                var from=Lid(k/11f,edge)-V(.011f*side,0,0);
                                var to=Lid((k+1)/11f,edge)-V(.011f*side,0,0);
                                Rod(0xa2a196,from,to,.006f,9);
                            }
                        }
                        CastPanel(0x81878b,grip,V(.044f,.071f,.172f),Quaternion.Euler(0,0,side*23),.016f);
                    },structure:new Vector2(side*.895f,1.147f));
                    for(int edge=0;edge<2;edge++){
                        float at=station+(edge-.5f)*(width-.010f);
                        Grid(0xb8b5a9,16,2,(u,v)=>{
                            var p=Lid(u,.5f);
                            return C(Mathf.Lerp(p.x,side*.895f,v),Mathf.Lerp(p.y,1.147f-.21f*u,v),at);
                        },edge==0);
                    }
                    var lower=Lid(1,.5f)-V(0,.053f,0);
                    CastPanel(0xb4aea2,lower+V(.081f*side,0,0),V(.213f,.102f,width-.024f),Quaternion.identity,.028f);
                    Rod(Diffuser,Lid(1,0)-V(.029f*side,.041f,0),Lid(1,1)-V(.029f*side,.041f,0),.018f,14);
                }
            }
        }
        PassengerFittingsC();
        for(int block=3;block<ConcordeSystems.Capacity;block+=16){
            Begin("Concorde passenger seating "+(block-3)/16,cabin,Vector3.zero);
            for(int i=block;i<Mathf.Min(block+16,ConcordeSystems.Capacity);i++){
                ConcordeSystems.Seat(i,out float x,out float z);
                ChairC(V(x,ConcordeSystems.Floor(z),z),0,false);
            }
        }
        foreach(float d in new[]{13.43f,28.39f,44.94f}){
            Begin("Concorde service station "+d,cabin,Vector3.zero);
            float y=ConcordeSystems.Floor(ConcordeSystems.Z(d));
            CastPanel(liner,C(d>40?-.922f:.922f,y+.858f,d),V(.747f,1.716f,.541f),Quaternion.identity,.036f);
            for(int i=0;i<4;i++){
                var p=C(d>40?-.922f:.922f,y+.226f+.357f*i,d+.284f);
                CastPanel(i==1?0x939ba2:0xa7a99d,p,V(.682f,.320f,.038f),Quaternion.identity,.021f);
                Rod(0x6d7375,p+V(-.093f,.059f,-.028f),p+V(.093f,.059f,-.028f),.009f,12);
            }
            if(d>40)continue;
            var pDisplay=C(0,y+1.642f,d+.32f);
            CastPanel(0x42474a,pDisplay+V(0,0,.020f),V(.416f,.101f,.009f),Quaternion.identity,.004f);
            Legend("FASTEN SEAT BELT",pDisplay+V(0,0,.025f),.022f,0xe2c095,0,180);
            for(int s=-1;s<=1;s+=2){
                var post=pDisplay+V(.163f*s,0,0);
                Rod(0x525653,post,C(post.x,1.426f,d+.32f),.015f,12);
            }
            CastPanel(0x30352f,pDisplay,V(.460f,.134f,.035f),Quaternion.identity,.019f);
            Box(0x272f2b,pDisplay-Vector3.forward*.021f,V(.417f,.095f,.014f));
            messageC[d<15?0:1]=new ReadoutC(this,cabin,pDisplay-Vector3.forward*.030f,
                .391f,.046f,"WELCOME TO CONCORDE",false);
        }
        BuildConcordeService();
        Flush();
        BuildErTrays();
        ConcordeDeck();
    }

    void BuildConcordeService()
    {
        foreach(float station in new[]{14.78f,46.45f}){
            bool rear=station>40;
            int side=rear?-1:1;
            float y=ConcordeSystems.Floor(ConcordeSystems.Z(station));
            Begin("Concorde "+(rear?"aft":"forward")+" galley racks",cabin,Vector3.zero);
            var desk=C(.913f*side,y+.887f,station);
            CastPanel(0x89918f,desk,V(.748f,.073f,1.93f),Quaternion.identity,.029f);
            CastPanel(0xa4a6a0,C(.87f*side,y+1.377f,station),V(.254f,.638f,1.932f),Quaternion.identity,.041f);
            for(int i=0;i<5;i++){
                float d=station+(i-2)*.354f;
                var front=C(.614f*side,y+.470f,d);
                if(rear||i!=2){
                    CastPanel(0xaeb1ac,front,V(.150f,.747f,.322f),Quaternion.identity,.023f);
                    Rod(0x737d81,front+V(-side*.082f,.227f,-.101f),front+V(-side*.082f,.227f,.104f),.012f,14);
                    Box(0xaf623d,front+V(-side*.084f,.281f,0),V(.012f,.052f,.083f));
                }
                var high=C(.744f*side,y+1.428f,d);
                CastPanel(i==2?0x686f74:0x8f9694,high,V(.060f,.422f,.323f),Quaternion.identity,.018f);
                Rod(0x243139,high+V(-side*.040f,-.159f,-.092f),high+V(-side*.040f,-.159f,.091f),.009f,14);
            }
            var drain=desk+V(0,.037f,-.581f);
            CastPanel(0x6d787e,drain,V(.386f,.016f,.388f),Quaternion.identity,.025f);
            Rod(Al,drain+V(side*.162f,0,.131f),drain+V(side*.162f,.147f,.131f),.013f,17);
            Rod(Al,drain+V(side*.162f,.147f,.131f),drain+V(side*.018f,.138f,.103f),.010f,14);
            Rod(0x838986,desk+V(-side*.371f,.046f,-.923f),desk+V(-side*.371f,.046f,.909f),.014f,19);
            GalleyFinishC(station,side,y);
        }
        CartDrawerC(C(.614f,ConcordeSystems.Floor(ConcordeSystems.Z(14.78f))+.47f,14.78f));
        WashroomsC();
    }

    void ChairC(Vector3 origin,float yaw,bool crew)
    {
        var rot=Quaternion.Euler(0,yaw,0);
        Vector3 P(float x,float y,float z)=>origin+rot*V(x,y,z);
        int cloth=crew?LeatherC:ClothC;
        foreach(int s in new[]{-1,1}){
            Rod(0x777f80,P(s*.151f,.006f,-.224f),P(s*.151f,.321f,-.144f),.022f,12);
            Rod(0x777f80,P(s*.151f,.006f,.204f),P(s*.151f,.326f,.088f),.022f,12);
            if(crew)CastPanel(0x525961,P(s*.224f,.534f,.030f),V(.040f,.061f,.370f),rot,.016f);
        }
        CastPanel(crew?0x778186:0x414747,P(0,.361f,.021f),V(.442f,.112f,.474f),rot,.049f);
        if(!crew){
            for(int s=-1;s<=1;s+=2){
                Rod(0x929c9e,P(s*.159f,.057f,-.195f),P(s*.159f,.298f,.181f),.021f,14);
                Rod(0x929c9e,P(s*.159f,.057f,-.195f),P(s*.159f,.057f,.196f),.016f,14);
                CastPanel(0x233448,P(s*.214f,.530f,.039f),V(.044f,.072f,.371f),rot,.018f);
                CastPanel(0x525961,P(s*.214f,.571f,.039f),V(.042f,.016f,.365f),rot,.007f);
                CastPanel(0x34373c,P(s*.213f,.448f,.020f),V(.022f,.105f,.098f),rot,.009f);
            }
            Rod(0x7f898e,P(-.151f,.136f,-.258f),P(.151f,.136f,-.258f),.019f,16);
            CastPanel(0x333d46,P(0,.136f,-.281f),V(.342f,.027f,.106f),rot,.012f);
            CastPanel(0x34373c,P(.237f,.521f,-.019f),V(.014f,.046f,.142f),rot,.011f);
            Ball(0x939d9d,P(.240f,.522f,.027f),V(.003f,.014f,.025f),14);
            Rod(0x838d90,P(0,.792f,-.252f),P(0,.741f,-.271f),.014f,11);
        }
        if(crew)Upholstery(cloth,P(0,.419f,.015f),rot*Quaternion.Euler(-90,0,0),.404f,.469f,.084f,.045f,.006f,.057f);
        else WovenPad(0x304761,P(0,.419f,.015f),rot*Quaternion.Euler(-90,0,0),.404f,.469f,.084f,.045f,.006f,.057f);
        WovenPad(cloth,P(0,.738f,-.190f),rot*Quaternion.Euler(-11,0,0),.403f,.589f,.102f,.043f,.008f,.068f);
        Upholstery(crew?0x302e2a:0x28364b,P(0,1.049f,-.208f),rot*Quaternion.Euler(-11,0,0),.382f,.182f,.125f,.052f,.010f,.069f);
        if(crew){
            CastPanel(0x292823,P(0,.732f,-.258f),V(.399f,.558f,.049f),rot*Quaternion.Euler(-11,0,0),.028f);
            CastPanel(0x22211e,P(0,.604f,-.309f),V(.329f,.184f,.019f),rot,.009f);
            for(int side=-1;side<=1;side+=2){
                CastPanel(0x3c3c35,P(side*.216f,.373f,-.028f),V(.047f,.172f,.376f),rot,.016f);
                Rod(0x8a887c,P(side*.220f,.337f,.123f),P(side*.252f,.371f,.172f),.010f,14);
                Vector3 upper=P(side*.117f,.935f,-.151f),lower=P(side*.057f,.551f,-.068f);
                    var cross=rot*Vector3.right*.020f;
                Panel(0x625c4e,upper-cross,upper+cross,lower+cross,lower-cross,true);
                Rod(0x8b8070,upper-cross,lower-cross,.0018f,9);
                Rod(0x8b8070,upper+cross,lower+cross,.0018f,9);
            }
            CastPanel(0xaaa291,P(0,.554f,-.063f),V(.115f,.057f,.019f),rot,.008f);
            CastPanel(0x572b23,P(0,.553f,-.050f),V(.054f,.031f,.009f),rot,.004f);
        }else{
            WovenPad(0x456078,P(0,.724f,-.117f),rot*Quaternion.Euler(-11,0,0),.279f,.462f,.035f,.064f,.005f,.072f);
            SeatFinishC(origin);
            Rod(0x747e8b,P(-.173f,.894f,-.209f),P(-.172f,.984f,-.203f),.009f,11);
            Rod(0x747e8b,P(.173f,.894f,-.209f),P(.172f,.984f,-.203f),.009f,11);
        }
        for(int s=-1;s<=1;s+=2)
            Rod(crew?0x8d9495:0x7f8a95,P(.151f*s,.466f,.049f),P(.198f*s,.507f,-.135f),.013f,9);
        for(int s=-1;s<=1;s+=2){
            var a=P(s*.192f,.468f,-.025f);
            var b=P(.028f+s*.022f,.472f,.066f);
            var across=rot*V(-s*.008f,0,.015f);
            Panel(0x687381,a-across,a+across,b+across,b-across,true);
        }
        CastPanel(Al,P(.028f,.476f,.066f),V(.056f,.012f,.047f),rot,.008f);
        CastPanel(0x414549,P(.028f,.482f,.066f),V(.036f,.003f,.031f),rot,.001f);
        CastPanel(0xbac0bf,P(.022f,.485f,.066f),V(.022f,.004f,.025f),rot,.002f);
        if(!crew)
            CastPanel(0x293340,P(0,.688f,-.244f),V(.371f,.369f,.030f),Quaternion.Euler(-8,0,0),.043f);
    }

    void ConcordeDeck()
    {
        float f=ConcordeSystems.Floor(ConcordeSystems.Pilot),z=ConcordeSystems.Pilot;
        var deck=Begin("Concorde three crew flight deck",cabin,Vector3.zero);
        cockpitFinish=true;
        var doorway=passage;
        Box(DeckFloorC,V(0,f-.031f,z-.61f),V(2.36f,.062f,3.38f));
        foreach(int side in new[]{-1,1})
        for(int rail=0;rail<2;rail++){
            float x=side*(.478f+rail*.34f);
            Box(0x5a5650,V(x,f+.003f,z-.135f),V(.036f,.009f,1.352f));
            for(int k=0;k<12;k++)Box(0x25231f,V(x,f+.008f,z-.745f+.112f*k),V(.011f,.003f,.023f));
        }
        foreach(int side in new[]{-1,1}){
            BandC(side,6.85f,10.83f,0x747769,_=>-.622f,
                d=>DeckSillC(d)-.017f,24,.055f,true);
            Grid(DeckTrimC,100,5,(u,v)=>{
                float d=Mathf.Lerp(7.04f,9.64f,u);
                return Vector3.Lerp(SkinC(side,d,DeckSillC(d)-.017f,.055f),
                    SkinC(side,d,DeckSillC(d)-.057f,.091f),v);
            },side<0);
            for(int segment=1;segment<DeckFrameStationsC.Length;segment++)
                BandC(side,DeckFrameStationsC[segment-1],DeckFrameStationsC[segment],0x9b9885,
                    d=>DeckHeaderC(d)+.015f,_=>2.85f,26,.084f,true);
            BandC(side,9.61f,10.83f,0x878875,_=>.755f,_=>2.85f,23,.058f,true);
            for(int j=5;j<18;j++){
                float a=7.04f+j*.1444f,b=a+.1444f;
                Rod(DeckShadeC,SkinC(side,a,DeckSillC(a)-.023f,.066f),
                    SkinC(side,b,DeckSillC(b)-.023f,.066f),.014f,16);
            }
            CastPanel(DeckTrimC,V(side*1.076f,f+.257f,z-.137f),V(.250f,.513f,1.407f),Quaternion.Euler(0,side*7,0),.031f);
        }
        CastPanel(0x939385,V(0,f+1.897f,z+.017f),V(1.327f,.064f,1.258f),Quaternion.Euler(9,0,0),.027f);
        foreach(int side in new[]{-1,1}){
            CastPanel(DeckTrimC,V(side*.844f,doorway.Mid,doorway.Wall),V(1.01f,doorway.Header-doorway.Floor,.089f),Quaternion.identity,.022f);
            Rod(0x858b85,V(side*.994f,f+.589f,z-1.81f),V(side*.994f,f+.647f,z+.184f),.019f,17);
            ChairC(V(side*.674f,f,z),0,true);
        }
        ChairC(V(.567f,f,ConcordeSystems.Engineer),90,true);
        CastPanel(DeckShadeC,V(0,f+.842f,z+1.048f),V(2.187f,.817f,.166f),Quaternion.Euler(-5,0,0),.038f);
        for(int side=-1;side<=1;side+=2){
            CastPanel(DeckPanelC,V(side*.722f,f+.842f,z+.975f),V(.811f,.724f,.072f),Quaternion.identity,.025f);
            CastPanel(DeckTrimC,V(side*.722f,f+.835f,z+.923f),V(.779f,.693f,.042f),Quaternion.identity,.007f);
        }
        CastPanel(DeckPanelC,V(0,f+.831f,z+.957f),V(.545f,.753f,.096f),Quaternion.identity,.027f);
        CastPanel(DeckShadeC,V(0,f+1.249f,z+1.088f),V(2.294f,.066f,.264f),Quaternion.Euler(-4,0,0),.024f);
        CastPanel(DeckPanelC,V(0,f+.308f,z+1.162f),V(2.096f,.636f,.133f),Quaternion.Euler(9,0,0),.022f);
        CastPanel(DeckShadeC,V(0,f+.149f,z+1.543f),V(1.948f,.335f,.061f),Quaternion.Euler(8,0,0),.024f);
        for(int side=-1;side<=1;side+=2){
            var fan=V(side*.899f,f+1.204f,z+1.202f);
            CastPanel(0x454c42,fan,V(.272f,.033f,.089f),Quaternion.Euler(-6,0,0),.015f);
            for(int vane=0;vane<10;vane++){
                var p=fan+V((vane-4.5f)*.023f,.018f,0);
                Rod(0x242924,p-Vector3.forward*.026f,p+Vector3.forward*.027f,.0041f,9);
            }
        }
        // End the high console before the three INS boxes. The forward
        // bridge sits below the lowest engine row, above the footwell.
        CastPanel(DeckShadeC,V(0,f+.271f,z-.221f),V(.527f,.548f,1.157f),Quaternion.Euler(-4,0,0),.024f);
        CastPanel(DeckShadeC,V(0,f+.227f,z+.578f),V(.505f,.449f,.565f),Quaternion.identity,.019f);
        CastPanel(DeckPanelC,V(0,f+.479f,z+.486f),V(.474f,.103f,.218f),Quaternion.Euler(-21,0,0),.010f);
        ConcordePedestal(deck,f,z);
        Begin("Concorde inertial units",deck,Vector3.zero);
        for(int unit=-1;unit<=1;unit++){
            var p=V(unit*.153f,f+.541f,z+.493f);
            var q=Quaternion.Euler(56,0,0);
            CastPanel(FaceC,p,V(.143f,.210f,.034f),q,.009f);
            CastPanel(0x18241c,p+q*V(0,.065f,-.020f),V(.103f,.060f,.008f),q,.004f);
            Legend("STBY",p+q*V(0,.063f,-.025f),.017f,ScaleC,56);
            for(int i=0;i<4;i++){
                var bolt=p+q*V(i%2==0?.062f:-.062f,i<2?.095f:-.094f,-.018f);
                Rod(SatinC,bolt,bolt-q*V(0,0,.002f),.0042f,12);
                Box(FaceC,bolt-q*V(0,0,.0024f),V(.0055f,.001f,.001f),q);
            }
            for(int row=0;row<4;row++)
            for(int col=-1;col<=1;col++){
                var key=p+q*V(col*.032f,-.083f+row*.028f,-.027f);
                CastPanel(0x9e9f89,key,V(.024f,.020f,.015f),q,.003f);
                string face=row==0?(col<0?"CLR":col>0?"INS":"0"):(3*row-1+col).ToString();
                Legend(face,key-q*V(0,0,.008f),face.Length==1?.011f:.007f,0x1c2123,56);
            }
            Legend("INS "+(unit+2),p+q*V(0,.109f,-.020f),.016f,0xd9d4b8,56);
        }
        PedestalFinishC(deck,f,z);
        ConcordeGlareshield(deck,f,z);
        ConcordeOverhead(deck,f,z);
        for(int side=-1;side<=1;side+=2){
            int pilot=side<0?0:1;
            float[] xPositions={.695f,.907f,.466f,.695f,.466f,.907f};
            float[] yPositions={.998f,1.004f,.997f,.744f,.774f,.785f};
            string[] dials={"ADI","IAS","ALT","HSI","IVSI","MACH"};
            for(int k=0;k<6;k++){
                var p=V(side*xPositions[k],f+yPositions[k],z+.895f);
                if(k==0)HorizonC(deck,p,pilot);
                else GaugeC(deck,p,k==3?.101f:k==5?.065f:k==1?.067f:.075f,dials[k],analogC,pilot*6+k,90);
            }
            ConcordePilotAuxiliary(deck,f,z,side);
            Begin("Concorde instrument mounting rails "+side,deck,Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            for(int k=-1;k<=1;k+=2)
                Fastener(V(side*.705f+s*.384f,f+.828f+k*.309f,z+.904f),.007f);
            for(int s=-1;s<=1;s+=2){
                var pedal=V(side*.650f+s*.124f,f+.155f,z+1.093f);
                CastPanel(0x686c65,pedal,V(.141f,.167f,.029f),Quaternion.Euler(22,0,0),.022f);
                var toe=Quaternion.Euler(22,0,0);
                Rod(0x505450,pedal+V(0,-.036f,.02f),pedal+V(0,-.11f,.18f),.021f,16);
                for(int k=0;k<5;k++)Rod(0xa2a497,pedal+toe*V(-.050f,-.053f+.026f*k,-.015f),
                    pedal+toe*V(.050f,-.053f+.026f*k,-.015f),.0033f,8);
            }
            var columnPivot=V(side*.671f,f+.738f,z+.487f);
            var pin=columnPivot-ColumnArmC;
            RudderWellC(f,z,pin,side);
            columnsC[side<0?0:1]=Begin("Concorde control column "+side,deck,pin);
            Rod(0x353634,columnPivot,pin,.042f,28);
            for(int ring=0;ring<4;ring++){
                float h=ring==0?.02f:ring==1?.068f:ring==2?.76f:.932f;
                Rod(ring==1?SatinC:0x1e2325,pin+ColumnArmC*h,pin+ColumnArmC*(h+.032f),.047f,24);
            }
            var wheel=TwinWheel(side,deck,columnPivot,"Concorde");
            Rod(0x333d37,columnPivot-V(.167f,0,0),columnPivot+V(.167f,0,0),.028f,19);
            for(int hand=-1;hand<=1;hand+=2){
                Vector3 Grip(float u)=>columnPivot+V(hand*(.149f+.037f*Mathf.Sin(u*1.95f)),.139f*u-.023f,-.027f*u);
                Grid(0x333933,24,20,(u,v)=>{
                    var axis=(Grip(v+.003f)-Grip(v-.003f)).normalized;
                    var across=Vector3.Cross(axis,Vector3.forward).normalized;
                    float angle=Tau*u,radius=(.026f-.004f*v)*Mathf.Sqrt(1-Mathf.Pow(v,16));
                    return Grip(v)+(across*Mathf.Cos(angle)+Vector3.Cross(axis,across)*Mathf.Sin(angle))*radius;
                });
                FlightGrip(wheel,Grip(.43f),V(.048f,.101f,.055f),side);
                if(hand==side){
                    var switchPosition=Grip(.95f)+V(hand*.004f,.004f,-.021f);
                    Hot(Command.Disconnect,"Autopilot disconnect",switchPosition,V(.034f,.032f,.028f),wheel);
                    CastPanel(0x782c25,switchPosition,V(.024f,.018f,.010f),Quaternion.identity,.006f);
                }
            }
            CastPanel(FaceC,columnPivot,V(.161f,.082f,.044f),Quaternion.identity,.021f);
            CastPanel(0x353838,columnPivot-V(0,0,.028f),V(.140f,.065f,.017f),Quaternion.identity,.009f);
            Legend("CONCORDE",columnPivot+V(0,.015f,-.037f),.012f,ScaleC);
            Legend("PITCH TRIM",columnPivot+V(0,-.010f,-.037f),.008f,0xb3b59e);
            for(int n=-1;n<=1;n+=2){
                Fastener(columnPivot+V(n*.057f,.012f,-.037f),.0047f);
                Box(0xc59a53,columnPivot+V(n*.046f,-.010f,-.037f),V(.013f,.002f,.002f));
                for(int j=0;j<4;j++){
                    var ring=columnPivot+V(.181f*n,.035f+j*.011f,-.013f);
                    Rod(0x202425,ring,ring+Vector3.up*.003f,.026f,20);
                }
            }
            Flush();
            Begin("Concorde side panels "+side,deck,Vector3.zero);
            SideConsoleC(f,z,side);
        }
        ConcordeEnginePanel(deck,f,z);
        OlympusConsole(deck,f,z);
        var selector=V(.315f,f+1.040f,z+.874f);
        Begin("Concorde nose and visor selector plate",deck,Vector3.zero);
        CastPanel(DeckShadeC,selector+V(0,.005f,.007f),V(.097f,.136f,.034f),Quaternion.identity,.011f);
        Legend("NOSE",selector+V(0,.049f,-.011f),.011f,ScaleC);
        droopSelectorC=Begin("Nose and visor selector",deck,selector);
        Rod(Al,selector,selector+V(0,.055f,-.059f),.011f,15);
        CastPanel(FaceC,selector+V(0,.051f,-.062f),V(.068f,.027f,.037f),Quaternion.identity,.009f);
        Hot(Command.NoseCNext,"Nose and visor down",selector+V(0,.053f,-.069f),V(.081f,.069f,.059f),droopSelectorC);
        Begin("Concorde control selectors",deck,Vector3.zero);
        KeyC(selector+V(0,-.086f,-.013f),.088f,.026f,"NOSE UP",Command.NoseCPrev);
        GearPanelC(deck,V(.315f,f+.684f,z+.886f));
        Begin("Concorde communications keys",deck,Vector3.zero);
        RadioKeyC(V(-.089f,f+.550f,z-.539f),"COM-",Command.RadioDown);
        RadioKeyC(V(.089f,f+.550f,z-.539f),"COM+",Command.RadioUp);
        RadioKeyC(V(0,f+.544f,z-.616f),"SEND",Command.Send);
        ConcordeStandbyControls(deck,f,z);
        var engineer=ConcordeSystems.Engineer;
        ConcordeEngineerRacks(deck,f,engineer);
        ConcordeEngineerServices(deck,f,engineer);
        Begin("Concorde cockpit hood lining and reading lamps",deck,Vector3.zero);
        int warm=0x0900ab5;
        var lens=Paint(warm);
        lens.EnableKeyword("_EMISSION");
        lens.SetColor("_EmissionColor",new Color(.54f,.255f,.075f));
        for(int side=-1;side<=1;side+=2){
            var lamp=V(side*.79f,f+1.746f,z+.553f);
            var aim=V(side*.69f,f+.95f,z+.905f);
            Rod(0x747668,lamp,lamp+(aim-lamp).normalized*.047f,.047f,23);
            Rod(warm,lamp+(aim-lamp).normalized*.047f,lamp+(aim-lamp).normalized*.051f,.037f,22);
            var glow=new GameObject("Concorde instrument panel flood").AddComponent<Light>();
            floodC[side<0?0:1]=glow;
            glow.transform.SetParent(deck,false);
            glow.transform.localPosition=lamp+(aim-lamp).normalized*.070f;
            glow.transform.localRotation=Quaternion.LookRotation(aim-lamp,Vector3.forward);
            glow.type=LightType.Spot;glow.color=new Color(1,.691f,.427f);
            glow.spotAngle=82;glow.range=1.79f;glow.intensity=1.19f;glow.shadows=LightShadows.None;
            for(int u=0;u<5;u++){
                float station=8.62f+.229f*u,height=DeckHeaderC(station)+.073f;
                var p=SkinC(side,station,height,.138f);
                if(Mathf.Abs(p.x)<.391f)continue;
                CastPanel(DeckShadeC,p,V(.068f,.056f,.216f),Quaternion.Euler(4,0,side*24),.022f);
            }
        }
        Begin("Concorde fuel transfer controls",deck,Vector3.zero);
        TransferKey("FWD",engineer+.186f,Command.TrimCForward);
        TransferKey("AUTO",engineer+.079f,Command.TrimCAuto);
        TransferKey("AFT",engineer-.028f,Command.TrimCAft);
        void TransferKey(string text,float position,Command command)
        {
            var key=V(.915f,f+1.002f,position);
            CastPanel(0x4c554d,key,V(.043f,.065f,.087f),Quaternion.identity,.010f);
            Legend(text,key-Vector3.right*.024f,.018f,0xdddcc7,0,90);
            Hot(command,"Trim transfer "+text,key,V(.069f,.081f,.099f));
        }
        AnnunciatorC(8,V(.318f,f+1.139f,z+.896f),V(.092f,.037f,.025f),"VISOR");
        Flush();
        appliedGaugeLightC=-1;
        ConcordeLighting(gaugeLightC,floodLightC);
        cockpitFinish=false;
    }

    internal void ConcordeLighting(float level,bool flood)
    {
        gaugeLightC=level;
        if(!floodC[0]){floodLightC=flood;return;}
        if(Mathf.Abs(level-appliedGaugeLightC)>.0001f){
            appliedGaugeLightC=level;
            foreach(int id in new[]{ScaleC,NeedleC,LimitC}){
                var pigment=Paint(id);
                pigment.EnableKeyword("_EMISSION");
                pigment.SetColor("_EmissionColor",pigment.color*new Color(.279f,.174f,.093f)*level);
            }
        }
        if(floodLightC==flood&&floodC[0].enabled==flood)return;
        floodLightC=flood;
        foreach(var lamp in floodC)if(lamp)lamp.enabled=flood;
    }

    void AnnunciatorC(int index,Vector3 center,Vector3 size,string text)
    {
        int slot=0x0800621+index;
        var lamp=annunciatorsC[index]=Paint(slot);
        lamp.EnableKeyword("_EMISSION");
        lamp.SetColor("_EmissionColor",Color.black);
        CastPanel(slot,center,size,Quaternion.identity,.007f);
        Legend(text,center-Vector3.forward*(size.z*.5f+.001f),size.y*.41f,0xf1e7b7);
    }

    void HorizonC(Transform deck,Vector3 p,int side)
    {
        Begin("Concorde attitude horizon bezel "+side,deck,Vector3.zero);
        Rod(0x6c766e,p+Vector3.forward*.022f,p+Vector3.forward*.004f,.114f,41);
        Rod(0x242b24,p+Vector3.forward*.004f,p,.104f,40);
        AttitudeRimC(p);
        horizonC[side]=Begin("Concorde moving horizon card "+side,deck,p);
        for(int f=-1;f<=1;f+=2){
            int hemisphere=f;
            Grid(hemisphere>0?0x55768b:0x30271e,38,8,(u,v)=>{
                float t=Mathf.PI*u;
                return p+V(.096f*Mathf.Cos(t)*v,.096f*Mathf.Sin(t)*v*hemisphere,-.003f);
            },f<0);
        }
        ladderC[side]=Begin("Concorde moving horizon ladder "+side,horizonC[side],p,p);
        for(int k=-2;k<=2;k++){
            float width=k==0?.134f:.033f-.003f*Mathf.Abs(k);
            Box(0xd9d8c3,p+V(0,.020f*k,-.006f),V(width,.0026f,.0015f));
        }
        Begin("Concorde fixed aircraft symbol "+side,deck,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Rod(0xeee9cd,p+V(s*.016f,0,-.010f),p+V(s*.054f,0,-.010f),.0047f,12);
            Rod(0xeee9cd,p+V(s*.019f,0,-.010f),p+V(s*.019f,-.013f,-.010f),.0042f,12);
        }
        Ball(0xeee9cd,p-Vector3.forward*.011f,V(.006f,.004f,.002f),12);
    }

    void GaugeC(Transform deck,Vector3 p,float radius,string text,Transform[] needles,int index,int plane)
    {
        var q=Quaternion.Euler(0,plane==0?90:0,0);
        Vector3 A(float x,float y,float z)=>p+q*V(x,y,z);
        Begin("Concorde dial "+text,deck,Vector3.zero);
        CastPanel(FaceC,A(0,0,.014f),V(radius*2.11f,radius*2.11f,.019f),q,.007f);
        Rod(DialEdgeC,A(0,0,.014f),A(0,0,.006f),radius+.004f,40);
        Rod(0x25251f,A(0,0,.007f),A(0,0,.002f),radius+.001f,40);
        Rod(0x10120f,A(0,0,.003f),p,radius*.955f,40);
        InstrumentRimC(p,q,radius);
        bool compass=text=="HSI",speed=text=="IAS",vertical=text=="IVSI";
        float sweep=compass||text=="ALT"?360:vertical?260:286;
        int ticks=compass?36:text=="ALT"?50:radius>.065f?30:16;
        for(int i=0;i<=ticks;i++){
            float bearing=(i/(float)ticks-.5f)*sweep;
            float a=bearing*Mathf.Deg2Rad,x=Mathf.Sin(a),y=Mathf.Cos(a);
            int group=compass?3:radius>.065f?5:4;
            bool major=i%group==0;
            float tick=major?.777f:.858f;
            int ink=speed&&i>ticks*.87f?LimitC:ScaleC;
            Rod(ink,A(x*radius*.908f,y*radius*.908f,-.002f),
                A(x*radius*tick,y*radius*tick,-.002f),radius*(major?.015f:.008f),7);
            if(!major||radius<.053f||(sweep==360&&i==ticks))continue;
            string number=compass?((i+18)%36).ToString("00"):
                text=="ALT"?((i/5+5)%10).ToString():speed?((i/group+1)*100).ToString():vertical?(Mathf.Abs(i-15)*2/5).ToString():text=="MACH"?
                (2.4f*i/ticks).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture):(i/group).ToString();
            Legend(number,A(x*radius*.655f,y*radius*.655f,-.003f),radius*(speed?.104f:.133f),ink,0,plane==0?90:0);
        }
        if(compass){
            Rod(0xa5a18b,A(0,-.035f,-.003f),A(0,.027f,-.003f),.0015f,8);
            Rod(0xa5a18b,A(-.030f,0,-.003f),A(.030f,0,-.003f),.0014f,8);
        }else if(text=="ALT"||text=="MACH"){
            CastPanel(0x3d4034,A(0,.015f,-.003f),V(radius*.89f,radius*.295f,.006f),q,.003f);
            var digits=new ReadoutC(this,deck,A(0,.015f,-.007f),radius*.80f,radius*.237f,
                text=="ALT"?"000":"0.00",true);
            digits.transform.localRotation=q;
            if(text=="ALT")altitudeReadoutC[index/6]=digits;
            else machReadoutC[index/6]=digits;
        }
        Legend(text,A(0,-radius*.365f,-.003f),radius*.146f,ScaleC,0,plane==0?90:0);
        if(needles==null)return;
        needles[index]=Begin("Concorde instrument pointer "+index,deck,A(0,0,-.004f));
        Rod(NeedleC,A(0,-radius*.19f,-.004f),A(0,radius*.76f,-.004f),radius*.028f,11);
        Ball(NeedleC,A(0,radius*.681f,-.004f),V(radius*.027f,radius*.080f,radius*.019f),11);
        Ball(0x25251f,A(0,0,-.005f),V(radius*.069f,radius*.069f,.004f),13);
    }

    internal void ConcordePassengerInfo(float metres,float speed)
    {
        if(!messageC[0]||!messageC[0].gameObject.activeInHierarchy||Time.unscaledTime<nextCabinMessageC)return;
        nextCabinMessageC=Time.unscaledTime+.5f;
        string message=speed<18?"WELCOME TO CONCORDE":
            $"MACH {MachC:F2}   {Mathf.RoundToInt(metres*3.28084f):N0} FT";
        foreach(var panel in messageC)if(panel&&panel.text!=message)panel.text=message;
    }

    void ConcordeIndicate(float pitch,float roll,float speed,float alt,float vs,float heading)
    {
        int displayedMach=Mathf.RoundToInt(MachC*100);
        int displayedAltitude=Mathf.RoundToInt(alt*3.28084f);
        if(displayedMach!=lastDeckMachC){
            lastDeckMachC=displayedMach;
            string digits=(displayedMach*.01f).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);
            foreach(var readout in machReadoutC)if(readout)readout.text=digits;
        }
        if(displayedAltitude!=lastDeckAltitudeC){
            lastDeckAltitudeC=displayedAltitude;
            string digits=displayedAltitude.ToString("000",System.Globalization.CultureInfo.InvariantCulture);
            foreach(var readout in altitudeReadoutC)if(readout)readout.text=digits;
        }
        pilotIndicationC[1]=143-286*Mathf.InverseLerp(100,700,equivalentKnots>0?equivalentKnots:speed*1.943844f);
        pilotIndicationC[2]=-360*Mathf.Repeat(alt/304.8f,1);
        pilotIndicationC[3]=-heading;
        pilotIndicationC[4]=Mathf.Clamp(-vs*5.95f,-130,130);
        pilotIndicationC[5]=143-286*Mathf.Clamp01(MachC/2.4f);
        for(int i=0;i<12;i++)
            if(analogC[i])analogC[i].localRotation=Quaternion.Euler(0,0,pilotIndicationC[i%6]);
        if(standbyHorizonC)standbyHorizonC.localRotation=Quaternion.Euler(0,0,roll);
        for(int i=0;i<4;i++)
            if(tapeC[i])tapeC[i].localPosition=tapeOriginC[i]+V(0,Mathf.Clamp(i%2==0?pitch*.0028f:vs*.004f,-.066f,.066f),0);
        for(int i=0;i<2;i++){
            if(!horizonC[i])continue;
            horizonC[i].localRotation=Quaternion.Euler(0,0,roll);
            ladderC[i].localPosition=V(0,Mathf.Clamp(-pitch*.0012f,-.036f,.036f),0);
        }
        ShowOlympusC();
        if(annunciatorsC[8])annunciatorsC[8].SetColor("_EmissionColor",VisorC>.001f&&VisorC<.999f?new Color(.69f,.069f,.035f):Color.black);
        int engineReadouts=jumboN1.Length;
        for(int i=0;i<engineReadouts;i++)
            if(feC[i])feC[i].localRotation=Quaternion.AngleAxis(126-248*jumboN1[i],Vector3.right);
        if(feC[4])feC[4].localRotation=Quaternion.AngleAxis(129-225*Mathf.Clamp01(TrimC/19800),Vector3.right);
        RefreshConcordeServices();
    }

    static readonly Vector3 ColumnArmC=V(0,.491f,.104f);
    void ConcordeDeckPose(float pitch,float roll)
    {
        TwinColumnPose(columnsC,ColumnArmC,-13*pitch,-68*roll);
        OlympusPose();
        MoveAutoflightC();
        droopSelectorC.localRotation=Quaternion.Euler(0,0,-19*NoseSelectC);
    }
}
