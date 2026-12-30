using UnityEngine;

internal sealed partial class Jet
{
    // Airbus A320 AC 2-2-0 sheets 6/7 and 2-3-0 sheet 6, dimensions in metres.
    // Neutral attitude, ground Y = -3.80. Shape between measured stations is a loft,
    // not a production section or a performance model.
    static readonly float[] NeoStations = { 1.935f, 4.31f, 6.07f, 8.56f, 10.44f, 12.83f, 14.61f, 16.29f };
    internal const float NeoFanRadius = 78f * .0254f * .5f;

    internal static Vector3 NeoFoil(int s, float x, float t, float face)
    {
        float k = Mathf.Clamp01((x - 6.07f) / 10.22f);
        float lead = 6.06f - .512f * (x - 6.07f);
        float trail = 2.13f - 2.94f * k;
        float chord = lead - trail;
        float ratio = Mathf.Lerp(.142f, .102f, Mathf.Clamp01((x - 1.78f) / 11.05f));
        float half = 5 * ratio * chord * (.2969f * Mathf.Sqrt(t) - .126f*t - .3516f*t*t
            + .2843f*t*t*t - .1036f*t*t*t*t) + .004f*t;
        float camber = chord * t * (1-t) * (.086f - .042f*t);
        float washout = (.018f - .036f*k) * chord * (.42f-t);
        return V(x*s, -.914f + .106f*(x-1.93f) + camber + washout + face*half, lead - chord*t);
    }

    readonly System.Collections.Generic.List<Joint> aftElements=new System.Collections.Generic.List<Joint>(10);

    void AirbusWing(int s)
    {
        Transform parent=StationGroup("Airbus wing "+s,NeoWing);
        NeoFillet(s,parent);
        Vector3 last = Vector3.zero;
        for (int i=0; i<7; i++)
        {
            float a=NeoStations[i], b=NeoStations[i+1];
            Vector3 P(float x,float t,float f) => NeoFoil(s,x,t,f);
            var origin=P(a,.4f,0);
            var spar=Begin("Neo spar "+s+"."+i,parent,origin,last);
            flex.Add(new Joint(spar,Vector3.forward,s));
            bool outboard=i>=5;
            const float nose=.094f;
            // Leave the trunnion on the fixed rear spar, including full travel
            // of the rounded leading cap on the first single-slot flap.
            bool xlrInner=xlr&&i<2;
            float Edge(float x)=>xlrInner?XlrEdge(x):
                Mathf.Lerp(.914f,.762f,Mathf.InverseLerp(4.31f,5.26f,x));
            Vector3 Aft(float x,float v,float face)=>P(x,Mathf.Lerp(Edge(x),1,v),face);
            // The moving slat caps the cutout. Back the slot with a curved, dark nose.
            foreach(int f in new[]{1,-1})
            {
                if(keelDoors&&i==0&&f<0){
                    // Split the lower wing skin at the wheel bay. Hold the
                    // cut at fixed fuselage stations across the swept chord.
                    float Limit(float x,int sign){
                        float z=NeoMain-NeoWing+sign*BayHalf;
                        return Mathf.InverseLerp(P(x,0,0).z,P(x,1,0).z,z);
                    }
                    Grid(0x424e56,24,8,(u,v)=>{
                        float x=Mathf.Lerp(a,4.109f,u);
                        var p=P(x,Mathf.Lerp(Limit(x,1),Limit(x,-1),v),.93f);
                        p.y=Mathf.Lerp(-.557f,p.y,Mathf.InverseLerp(2.12f,2.208f,x));
                        return p;
                    },s>0);
                    foreach(int sign in new[]{-1,1})
                        Grid(0xc6cfd6,8,sign>0?13:2,(u,v)=>{
                            float x=Mathf.Lerp(a,4.109f,u),cut=Limit(x,sign);
                            return P(x,sign>0?Mathf.Lerp(nose,cut,v):Mathf.Lerp(cut,Edge(x),v),f);
                        },s*f<0);
                    Grid(0xc6cfd6,2,17,(u,v)=>{
                        float x=Mathf.Lerp(4.109f,b,u);
                        return P(x,Mathf.Lerp(nose,Edge(x),v),f);
                    },s*f<0);
                    foreach(int sign in new[]{-1,1})
                        Grid(0x485460,8,1,(u,v)=>{
                            float x=Mathf.Lerp(a,4.109f,u);
                            return P(x,Limit(x,sign),2*v-1);
                        },s*sign>0);
                    Grid(0x485460,4,1,(u,v)=>P(4.109f,Mathf.Lerp(Limit(4.109f,-1),Limit(4.109f,1),u),2*v-1),s<0);
                }else Grid(0xc6cfd6,8,17,(u,v)=>{
                    float x=Mathf.Lerp(a,b,u);
                    return P(x,Mathf.Lerp(nose,Edge(x),v),f);
                },s*f<0);
                Grid(Steel,4,6,(u,v)=>{
                    float x=Mathf.Lerp(a,b,u);
                    return Vector3.Lerp(P(x,nose,0),P(x,nose,f),Mathf.Sin(v*Mathf.PI*.5f))
                        +Vector3.forward*(.084f*Mathf.Cos(v*Mathf.PI*.5f));
                },s*f<0);
                // Seal the aft beam where the flap cove becomes visible.
                Grid(0x61717c,4,4,(u,v)=>{
                    float x=Mathf.Lerp(a,b,u);
                    var skin=Vector3.Lerp(Aft(x,0,0),Aft(x,0,f),v);
                    return xlrInner?skin+Vector3.forward*(.073f*Mathf.Sqrt(1-v*v)):
                        skin-Vector3.forward*(.055f*(1-v*v));
                },s*f>0);
            }
            // Flush wing panels, inspection ports and a non-slip walkway limit.
            for(int l=0;l<2;l++)
            {
                float t=l==0?.218f:.554f;
                Grid(0x84949e,5,1,(u,v)=>P(Mathf.Lerp(a,b,u),t+.0021f*v,1)+Vector3.up*.004f,s<0);
            }
            Grid(0x9aa9b6,1,12,(u,v)=>P(a+.012f*u,.105f+.451f*v,1)+Vector3.up*.004f,s<0);
            for(int j=0;j<3;j++)
            {
                float x=Mathf.Lerp(a,b,(j+.5f)/3);
                Grid(Steel,20,1,(u,v)=>P(x+.061f*Mathf.Cos(u*Tau)*(.86f+.14f*v),
                    .366f+.024f*Mathf.Sin(u*Tau)*(.86f+.14f*v),1)+Vector3.up*.005f,s>0);
            }
            // Inspection covers and fuel panel seams below the wing. Lay
            // the outlines on the changing aerofoil instead of flat decals.
            if(i<6&&!(keelDoors&&i==0)){
                Grid(0x909da9,6,1,(u,v)=>P(Mathf.Lerp(a,b,u),.559f+.0026f*v,-1)-Vector3.up*.004f,s>0);
                for(int panel=0;panel<3;panel++){
                    float mid=Mathf.Lerp(a,b,(panel+.5f)/3);
                    float chord=P(mid,0,0).z-P(mid,1,0).z;
                    Vector3 Port(float angle,float k)=>P(mid+.161f*k*Mathf.Cos(angle),
                        .449f+.221f*k*Mathf.Sin(angle)/chord,-1)-Vector3.up*.006f;
                    Grid(0x6f7b85,22,1,(u,v)=>Port(u*Tau,.955f+.045f*v),s<0);
                    Grid(0xbac5cb,22,1,(u,v)=>Port(u*Tau,.954f*v),s<0);
                    for(int pin=0;pin<8;pin++){
                        float f=pin*Tau/8;
                        Rod(0x717b84,Port(f,.886f),Port(f,.886f)-Vector3.up*.002f,.006f,5);
                    }
                }
            }
            if(i==0)
            {
                var light=P(2.72f,.19f,-1);
                Ball(Guard,light,V(.149f,.126f,.198f));
                var lens=light+V(0,-.082f,.153f);
                Ball(LandingLens,lens,V(.108f,.081f,.054f));
                Beam(s<0?0:1,spar,lens-origin+V(0,-.04f,.067f),4,s*1.5f,122,24);
            }
            // Five slat groups over seven bending stations. Fixed cuff over the pylon.
            float slatStart=i==0?2.14f:a+.004f;
            float slatEnd=i==1?5.48f:b-.004f;
            void SlatShell(float x0,float x1)
            {
                foreach(int f in new[]{1,-1})
                    Grid(InletMetal,5,12,(u,v)=>P(Mathf.Lerp(x0,x1,u),nose*v*v,f),f*s<0);
                Panel(Steel,P(x0,nose,1),P(x1,nose,1),P(x1,nose,-1),P(x0,nose,-1),true);
                foreach(float x in new[]{x0,x1})
                    Grid(Steel,10,1,(u,v)=>P(x,nose*u*u,2*v-1),x==x0?s>0:s<0);
            }
            if(i==0)SlatShell(a,slatStart);
            if(i==1)SlatShell(slatEnd,b);
            if(i==0)
            {
                // The fixed root rib closes the gap left by the inboard flap.
                foreach(int f in new[]{1,-1})
                    Grid(Al,3,8,(u,v)=>Aft(Mathf.Lerp(a,2.057f,u),v,f),s*f<0);
                Grid(Steel,8,1,(u,v)=>Aft(2.057f,u,2*v-1),s<0);
            }
            var slat=P(slatStart,nose,0);
            slats.Add(new Joint(Begin("Neo slat "+i,spar,slat,origin),(P(slatEnd,nose,0)-slat)*s,1));
            SlatShell(slatStart,slatEnd);
            for(int j=0;j<2;j++)
            {
                var guide=P(Mathf.Lerp(slatStart,slatEnd,j==0?.22f:.78f),.082f,0);
                Rod(Steel,guide,guide+V(0,.016f,-.29f),.017f,8);
            }
            // Five individual lift-dump panels. Preserve the mirrored hinge and
            // sign contract used by JetModel.Spoiler for roll assistance.
            if(!outboard)
            {
                float start=i==0?2.27f:a+.018f,end=b-.018f;
                var p=P(start,.572f,1);
                spoilers.Add(new Joint(Begin("Neo spoiler "+(i+1),spar,p,origin),P(end,.572f,1)-p,s));
                foreach(int side in new[]{-1,1})
                    Grid(side>0?0xaab9c4:Steel,5,6,(u,v)=>P(Mathf.Lerp(start,end,u),.572f+v*.168f,1)
                        +Vector3.up*(.013f+.008f*side),side*s<0);
                var q=P(start,.74f,1);var r=P(end,.74f,1);
                Panel(Steel,q+Vector3.up*.005f,r+Vector3.up*.005f,r+Vector3.up*.021f,q+Vector3.up*.021f,true);
            }
            float left=i==0?2.065f:a+.008f,right=b-.008f;
            var pivot=xlrInner?XlrHinge(s,left):Aft(left,0,0);
            bool doubleSlot=longBus&&!outboard&&!xlrInner;
            var flight=Begin(outboard?"Neo aileron":xlrInner?"XLR inboard flap":doubleSlot?"ACF main flap":"Neo single-slot flap",spar,pivot,origin);
            var partJoint=new Joint(flight,((xlrInner?XlrHinge(s,right):Aft(right,0,0))-pivot)*s,outboard?s:1);
            (outboard?ailerons:flaps).Add(partJoint);
            // Close the main element with a tapered cove. The second element
            // sits on its own tracks in the moving main-flap reference frame.
            Vector3 Main(float x,float t,float face){
                if(xlrInner)return XlrProfile(s,x,t,face);
                if(!doubleSlot)return Aft(x,t,face);
                float bevel=Mathf.SmoothStep(1,.16f,Mathf.InverseLerp(.83f,1,t));
                return Aft(x,.692f*t,face*bevel);
            }
            foreach(int f in new[]{1,-1})
                Grid(0xb9c6ce,xlrInner?18:5,xlrInner?16:10,(u,v)=>Main(Mathf.Lerp(left,right,u),v,f),f*s<0);
            Grid(Al,xlrInner?18:5,xlrInner?16:9,(u,v)=>{
                float x=Mathf.Lerp(left,right,u);
                return Aft(x,0,-Mathf.Cos(v*Mathf.PI))+Vector3.forward*(.064f*Mathf.Sin(Mathf.PI*v));
            },s<0);
            foreach(float x in new[]{left,right})
                Grid(Steel,9,1,(u,v)=>Main(x,u,2*v-1),x==left?s>0:s<0);
            Grid(Steel,5,1,(u,v)=>Main(Mathf.Lerp(left,right,u),1,2*v-1),s<0);
            if(xlrInner)XlrInboardDetail(s,i,left,right);
            if(doubleSlot){
                Vector3 Rear(float x,float t,float face){
                    float thickness=Mathf.Sqrt(Mathf.Clamp01(t*8f));
                    return Aft(x,.696f+.304f*t,face*thickness);
                }
                var hinge=Rear(left,0,0);
                var aft=Begin("ACF aft flap",flight,hinge,pivot);
                aftElements.Add(new Joint(aft,(Rear(right,0,0)-hinge)*s,1));
                foreach(int face in new[]{-1,1})
                    Grid(0xb6c3ca,5,12,(u,v)=>Rear(Mathf.Lerp(left,right,u),v*v,face),face*s<0);
                foreach(float x in new[]{left,right})
                    Grid(Steel,9,1,(u,v)=>Rear(x,u*u,2*v-1),x==left?s>0:s<0);
                Grid(Steel,5,1,(u,v)=>Rear(Mathf.Lerp(left,right,u),1,2*v-1),s<0);
                // Telescoping arms slide back under the main flap at retraction.
                foreach(float u in new[]{.19f,.81f}){
                    float x=Mathf.Lerp(left,right,u);
                    var pin=Rear(x,.18f,-1)-Vector3.up*.012f;
                    Rod(Al,pin,pin+V(0,.014f,.204f),.013f,9);
                    Ball(Steel,pin,V(.023f,.023f,.052f),10);
                }
                // Smaller secondary track fairings alternate with the large
                // main canoes. Leave the hinge pins at the open end visible.
                float station=Mathf.Lerp(left,right,.54f);
                var shoe=Rear(station,.06f,-1)-Vector3.up*.021f;
                AcfShoe(shoe);
                Begin("ACF track carriage",flight,pivot,pivot);
                var rail=Main(station,.54f,-1)-Vector3.up*.031f;
                Rod(Steel,rail,shoe+V(0,-.021f,-.144f),.029f,10);
                Ball(Al,rail,V(.045f,.042f,.098f),12);
            }
            // Airbus AC 2-2-0 gives track centre lines at 4.87, 8.30 and 11.91 m.
            if(xlr&&i==1)XlrInboardTrack(s,spar,origin,flight,pivot);
            else if(i==1||i==2||i==4)
            {
                float x=i==1?4.87f:i==2?8.30f:11.91f;
                var p=P(x,.839f,-1)-Vector3.up*.075f;
                NeoCanoe(p,i==1?1.17f:1);
                Begin("Neo flap track",spar,origin,origin);
                var q=P(x,.69f,-1);
                Rod(Steel,q+V(0,.025f,.14f),p+V(0,-.025f,-.17f),.048f);
                Rod(Al,q+V(.062f,0,.23f),p+V(.062f,.033f,-.24f),.024f);
                Ball(White,q,V(.114f,.118f,.47f),18);
            }
            if(i==1){
                if(a319n||xlr)Neo19Engine(s,spar,origin);
                else if(classic)IaeEngine(s,spar,origin);
                else if(ceo)CeoEngine(s,spar,origin);
                else NeoLeap(s,spar,origin);
            }
            parent=spar;last=origin;
        }
        if(ceo){
            Begin("A320 wingtip fence",parent,last,last);
            CeoFence(s);
            return;
        }
        Begin("Neo blended sharklet",parent,last,last);
        NeoSharklet(s);
    }

    void NeoFillet(int s,Transform mount)
    {
        // The fairing is fixed to the fuselage. It overlaps only the fixed rib
        // and never follows the track of the moving inboard Fowler flap.
        Begin("Neo wing body fairing",mount,Vector3.zero);
        const float skin=1.975f, shoulder=2.039f;
        Vector3 Fair(float t,float v)
        {
            var top=NeoFoil(s,shoulder,t,1);
            var low=NeoFoil(s,shoulder,t,-1);
            float crown=top.y+.022f;
            float bodyX=skin*Mathf.Sqrt(Mathf.Max(0,1-crown*crown/(2.07f*2.07f)))-.015f;
            // Keep the upper seal within the thickness of the pressure shell.
            if(crown>-.53f)bodyX=Mathf.Max(1.912f,bodyX);
            if(v<.25f)
            {
                float u=v*4;
                return V(s*Mathf.Lerp(bodyX,shoulder,Mathf.Sqrt(u)),
                    Mathf.Lerp(crown+.053f,top.y-.009f,u)+.018f*(1-u),top.z);
            }
            if(v<.5f)
                return Vector3.Lerp(top-Vector3.up*.009f,low+Vector3.up*.006f,(v-.25f)*4);
            float d=(v-.5f)*2;
            float z=low.z+(1.15f-2.20f*t)*d*d;
            float q=(z-4.4f)/4.64f;
            float x=Mathf.Max(1.105f,1.968f*Mathf.Sqrt(Mathf.Max(0,1-q*q))-.037f);
            return V(s*Mathf.Lerp(shoulder,x,d*d),Mathf.Lerp(low.y+.006f,-1.645f,d),z);
        }
        // Cosine spacing resolves both the nose radius and the aft break.
        float T(float u)=>.5f-.5f*Mathf.Cos(u*Mathf.PI);
        Grid(SkinPaint,42,6,(u,v)=>Fair(T(u),.25f*v),s>0);
        if(keelDoors){
            foreach(int sign in new[]{-1,1}){
                Grid(Belly,32,17,(u,v)=>{
                    float h=.25f+.75f*v;
                    float limit=NeoMain-NeoWing+sign*BayHalf;
                    float cut=Mathf.InverseLerp(Fair(0,h).z,Fair(1,h).z,limit);
                    return Fair(sign>0?T(u)*cut:Mathf.Lerp(cut,1,T(u)),h);
                },s>0);
            }
        }else{
            Grid(Belly,42,5,(u,v)=>Fair(T(u),.25f+.25f*v),s>0);
            Grid(Belly,42,12,(u,v)=>Fair(T(u),.5f+.5f*v),s>0);
        }
        foreach(float t in new[]{0f,1f})
        {
            Grid(Belly,14,3,(u,v)=>{
                var p=Fair(t,u);
                float inner=1.975f*Mathf.Sqrt(Mathf.Max(0,1-p.y*p.y/(2.07f*2.07f)))-.028f;
                return Vector3.Lerp(p,V(inner*s,p.y,p.z+(t==0?.40f:-.44f)),v);
            },(t==0)==(s>0));
        }
    }

    void AcfShoe(Vector3 center)
    {
        Vector3 Pin(float u,float v){
            float r=.058f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*v)),.62f);
            return center+V(r*Mathf.Cos(u*Tau),r*1.27f*Mathf.Sin(u*Tau)-.025f,-.401f+.625f*v);
        }
        Grid(0xa7b2bc,14,14,Pin);
        Grid(Steel,14,1,(u,v)=>Pin(u,.62f+.015f*v)-Vector3.up*.0014f);
    }

    void NeoCanoe(Vector3 p,float scale)
    {
        Grid(White,22,21,(u,v)=>{
            float r=.132f*Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Clamp(v,.0001f,.9999f)),.68f)*(.6f+.75f*v);
            return p+scale*V(r*Mathf.Cos(Tau*u),r*1.1f*Mathf.Sin(Tau*u)-.057f*(1-v),-1.25f+1.87f*v);
        });
    }

    // LEAP-1A at BL 5.75 m, nose-to-lip 11.14 m. Separate smooth bypass
    // and core nozzles. No MAX-style chevrons or flattened lower inlet.
    void NeoLeap(int s,Transform wing,Vector3 origin)
    {
        var c=V(s*5.75f,-2,8.20f);
        Begin("Neo LEAP-1A",wing,c,origin);
        // Pylon station ordinates are relative to the fan axis. The aft
        // attachment disappears into the wing lower skin, ahead of the gear.
        float[] station={-4.22f,-3.92f,-3.55f,-3.08f,-2.59f,-2.13f,-1.77f,-1.32f,-.52f,.05f,.48f};
        float[] lower={1.26f,1.039f,.873f,.654f,.455f,.494f,.564f,.80f,1.074f,1.19f,1.289f};
        float[] upper={1.42f,1.51f,1.56f,1.59f,1.614f,1.56f,1.50f,1.447f,1.397f,1.36f,1.311f};
        float[] half={.022f,.083f,.162f,.22f,.24f,.232f,.217f,.203f,.187f,.13f,.023f};
        Vector3 Pylon(float theta,int i)
        {
            float x=Mathf.Cos(theta), y=Mathf.Sin(theta);
            return c+V(half[i]*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.70f),
                Mathf.Lerp(lower[i],upper[i],.5f+.5f*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.62f)),station[i]);
        }
        Grid(Al,32,20,(u,v)=>{
            int i=Mathf.Min(9,Mathf.FloorToInt(v*10));
            return Vector3.Lerp(Pylon(Tau*u,i),Pylon(Tau*u,i+1),v*10-i);
        });
        foreach(int i in new[]{0,10})
            Grid(Steel,32,1,(u,v)=>Vector3.Lerp(c+V(0,(lower[i]+upper[i])*.5f,station[i]),Pylon(Tau*u,i),v),i==10);
        for(int j=3;j<=7;j+=2)
            Grid(Steel,28,1,(u,v)=>Pylon(u*Tau,j)+V(Mathf.Cos(u*Tau)*.002f,.002f*Mathf.Sin(u*Tau),v*.012f));

        // Radii run continuously from the tail cone back up the nozzle
        // interiors and around the nacelle to the inlet acoustic liner.
        Vector3 RingPoint(float a,float z,float r)=>c+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,z);
        void Ring(int key,float z0,float r0,float z1,float r1,int n=112)
        {
            Grid(key,n,1,(u,v)=>RingPoint(Tau*u,Mathf.Lerp(z0,z1,v),Mathf.Lerp(r0,r1,v)));
        }
        Ring(0x595654,-3.24f,.008f,-3.036f,.139f);
        Ring(0x655e59,-3.036f,.139f,-2.728f,.245f);
        Ring(0x413c39,-2.728f,.245f,-2.36f,.311f);
        Ring(0x171819,-2.36f,.311f,-2.335f,.451f);
        Ring(0x2c3032,-2.335f,.451f,-2.71f,.474f);
        Ring(Al,-2.71f,.474f,-2.71f,.494f);
        Ring(0x716e69,-2.71f,.494f,-2.445f,.556f);
        Ring(0x827f7a,-2.445f,.556f,-2.104f,.605f);
        Ring(Steel,-2.104f,.605f,-1.57f,.663f);
        Ring(Dark,-1.57f,.663f,-.931f,.712f);
        Ring(Rubber,-.931f,.712f,-.915f,1.039f);
        Ring(0x333b42,-.915f,1.039f,-1.782f,1.004f);
        Ring(InletMetal,-1.782f,1.004f,-1.782f,1.029f);
        Ring(Al,-1.782f,1.029f,-1.731f,1.045f);
        Ring(Cowl,-1.731f,1.045f,-1.312f,1.15f);
        Ring(Cowl,-1.312f,1.15f,-.945f,1.222f);
        Ring(Steel,-.945f,1.222f,-.935f,1.223f);
        Ring(Cowl,-.935f,1.223f,-.487f,1.276f);
        Ring(Dark,-.487f,1.276f,-.474f,1.277f);
        Ring(Cowl,-.474f,1.277f,-.012f,1.306f);
        Ring(Cowl,-.012f,1.306f,.449f,1.313f);
        Ring(Cowl,.449f,1.313f,.918f,1.298f);
        Ring(Steel,.918f,1.298f,.931f,1.297f);
        Ring(Cowl,.931f,1.297f,1.272f,1.267f);
        Ring(Al,1.272f,1.267f,1.286f,1.265f);

        // A single rolled inlet lip, with continuous normals between stations.
        float[] axial={1.286f,1.495f,1.612f,1.682f,1.716f,1.708f,1.666f,1.598f,1.487f,1.306f};
        float[] radius={1.265f,1.235f,1.202f,1.163f,1.119f,1.077f,1.041f,1.021f,1.008f,1.003f};
        Grid(InletMetal,112,36,(u,v)=>{
            int n=Mathf.Min(8,Mathf.FloorToInt(v*9));
            float t=9*v-n;
            Vector3 At(int index)=>RingPoint(Tau*u,axial[index],radius[index]);
            Vector3 p=At(n),q=At(n+1);
            float d=(q-p).magnitude;
            var m0=(q-At(Mathf.Max(0,n-1))).normalized*d;
            var m1=(At(Mathf.Min(9,n+2))-p).normalized*d;
            return Vector3.Lerp(p,q,t*t*(3-2*t))+t*(1-t)*((1-t)*m0-t*m1);
        });
        Ring(0x65717c,1.306f,1.003f,1.294f,1.003f);
        Ring(0x879299,1.294f,1.003f,1.066f,1.001f);
        Ring(0x394147,1.066f,1.001f,.573f,1.0f);
        // Acoustic liner panel joins and guide vanes behind the rotating fan.
        for(int k=0;k<12;k++)
        {
            float angle=Tau*k/12;
            Rod(Steel,RingPoint(angle,1.288f,1.001f),RingPoint(angle,1.065f,.999f),.003f,5);
        }
        Rod(0x080d10,c+V(0,0,.401f),c+V(0,0,.432f),1.003f,80);
        for(int i=0;i<36;i++)
        {
            float a=Tau*i/36;
            Panel(0x232933,RingPoint(a,.439f,.32f),RingPoint(a+.036f,.466f,.32f),
                RingPoint(a+.071f,.534f,1.001f),RingPoint(a+.054f,.441f,1.001f),true);
        }
        // Inboard vortex strake, joint strips, latch handles and access panels.
        Vector3 Cheek(float y,float z,float w)=>c+V(-s*(Mathf.Sqrt(1.303f*1.303f-y*y)+w),y,z);
        Panel(Cowl,Cheek(.386f,.804f,-.018f),Cheek(.442f,.275f,.263f),
            Cheek(.435f,-.251f,.134f),Cheek(.356f,-.336f,-.028f),true);
        Rod(Al,Cheek(.386f,.804f,-.018f),Cheek(.442f,.275f,.263f),.008f,7);
        for(int i=0;i<68;i++)
        {
            float a=Tau*(i+.5f)/68;
            Rod(Steel,RingPoint(a,1.288f,1.264f),RingPoint(a,1.288f,1.268f),.0042f,5);
        }
        for(int k=0;k<4;k++)
        {
            float z=.804f-k*.26f;
            float r=1.314f-.037f*Mathf.Abs(z-.449f);
            Box(Steel,c+V(0,-r,z),V(.138f,.012f,.058f));
            Box(Al,c+V(0,-r-.009f,z),V(.094f,.008f,.035f));
        }
        float side=s>0?0:Mathf.PI;
        Grid(Steel,28,1,(u,v)=>{
            float a=side+.102f*Mathf.Sin(Tau*u)*(1-.072f*v);
            float z=.43f+.158f*Mathf.Cos(Tau*u)*(1-.071f*v);
            return RingPoint(a,z,1.316f-.025f*Mathf.Abs(z-.449f));
        });

        fans.Add(new Joint(Begin("Neo fan",wing,c,origin),Vector3.forward,1));
        // 18 swept blades with a separate leading edge and finite thickness.
        for(int j=0;j<18;j++)
        {
            float angle=Tau*j/18;
            Vector3 Blade(float chord,float span,float depth)
            {
                float r=Mathf.Lerp(.207f,NeoFanRadius,span);
                float a=angle+.226f*span-.126f*Mathf.Sin(5.42f*span)+(.365f-.133f*span)*chord;
                float z=.609f+.265f*(1-chord)-.06f*span+.065f*Mathf.Sin(Mathf.PI*chord);
                return RingPoint(a,z+depth*(.011f-.007f*span),r);
            }
            Grid(0x323943,6,19,(u,v)=>Blade(u,v,1),true);
            Grid(0x252e34,6,19,(u,v)=>Blade(u,v,-1));
            Grid(InletMetal,3,19,(u,v)=>Blade(.051f*u,v,1)+Vector3.forward*.002f,true);
            Grid(Al,1,19,(u,v)=>Blade(0,v,2*u-1));
            Grid(Dark,6,1,(u,v)=>Blade(u,1,2*v-1));
        }
        Ball(0x131921,c+V(0,0,.733f),V(.257f,.257f,.411f),44);
        Grid(White,94,2,(u,v)=>{
            float r=.017f+.193f*u*u+(v-.5f)*(.007f+.033f*Mathf.Sin(u*2.4f));
            return RingPoint(.82f+Tau*1.19f*u,.737f+.411f*Mathf.Sqrt(1-r*r/(.257f*.257f)),r);
        },true);
    }

    internal static Vector3 SharkletPoint(int s,float u,float t,float f)
    {
        float r=1-u;
        float x=17.90f-1.61f*Mathf.Pow(r,2.45f);
        float rise=2.87f-NeoFoil(s,16.29f,0,0).y-.106f*1.61f;
        float dx=3.9445f*Mathf.Pow(r,1.45f), dy=.106f*dx+1.85f*rise*Mathf.Pow(u,.85f);
        Vector3 n=V(-s*dy,dx,0).normalized;
        var start=NeoFoil(s,16.29f,t,0);
        float width=NeoFoil(s,16.29f,t,1).y-start.y;
        float y=Mathf.Lerp(start.y,NeoFoil(s,16.29f,0,0).y,u*u)+.106f*(x-16.29f)+rise*Mathf.Pow(u,1.85f);
        float z=Mathf.Lerp(start.z,-1.89f-.50f*t,.54f*u+.46f*u*u);
        float edge=Mathf.Clamp01((17.90f-x)/.051f);
        return V(s*x,y,z)+n*(width*f*(1-.72f*u)*edge);
    }
    void NeoSharklet(int s)
    {
        // The main-plane section rolls through a compound radius to a nearly
        // vertical tip. Thickness is measured normal to the local span tangent.
        Vector3 Surface(float u,float t,float f)=>SharkletPoint(s,u,t,f);
        foreach(int f in new[]{1,-1})
        {
            Grid(Tip,30,18,(u,v)=>Surface(u,v*v,f),s*f<0);
            Grid(StripePaint,4,18,(u,v)=>Surface(.54f+.096f*u+.19f*v,v,f*1.041f),s*f<0);
            Grid(InletMetal,26,3,(u,v)=>Surface(u,.034f*v*v,f*1.063f),s*f<0);
        }
        if(a319n||xlr){
            // Two recessed strobes and the lamp access cover on the
            // outboard shoulder. The lights flex with the last spar.
            var housing=Surface(.109f,.117f,1);
            Ball(Guard,housing,V(.125f,.06f,.111f),16);
            for(int j=-1;j<=1;j+=2){
                var lens=housing+V(.078f*s,.024f,.042f*j);
                Ball(Al,lens,V(.044f,.038f,.039f),14);
                Ball(WingStrobe,lens+V(.023f*s,.018f,.007f),V(.033f,.029f,.03f),14);
            }
            foreach(int f in new[]{-1,1}){
                foreach(float u in new[]{.24f,.814f})
                    Grid(0x697886,2,12,(v,t)=>Surface(u+.0027f*v,t,f*1.034f),s*f<0);
                for(int j=0;j<12;j++){
                    float v=.107f+.068f*j;
                    var p=Surface(.247f,v,f*1.02f);
                    Rod(Steel,p,p+V(-s*f*.003f,f*.004f,0),.004f,6);
                }
            }
        }
        var lamp=Surface(.047f,.023f,0);
        Ball(Guard,lamp,V(.135f,.052f,.094f));
        Ball(s<0?RedLens:GreenLens,lamp+V(s*.066f,0,.042f),V(.097f,.046f,.079f));
        for(int i=0;i<3;i++)
        {
            var p=Surface(.42f+.119f*i,1,0);
            Rod(Dark,p,p-V(0,0,.129f),.006f,6);
        }
    }
}
