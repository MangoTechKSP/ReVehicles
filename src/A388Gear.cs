using UnityEngine;

internal sealed partial class Jet
{
    sealed class GearLeg388
    {
        internal Transform Trunnion,Piston,Truck,UpperLink,LowerLink;
        internal Transform[] Axles=new Transform[3],Wheels=new Transform[3],Doors=new Transform[4];
        internal readonly Vector3[] DoorAxes=new Vector3[4];
        internal Transform[] TiltRam=new Transform[2];
        internal Vector3 Pivot,Hub;
        internal readonly float[] Deflection=new float[3],Speed=new float[3],Spin=new float[3],Steer=new float[3];
    }

    readonly GearLeg388[] gear388=new GearLeg388[5];

    void Build388Gear()
    {
        for(int i=0;i<gear388.Length;i++)Build388Leg(i);
        Flush();
    }

    const float NoseBayHalf388=.805f,BodyBayInner388=1.48f,BodyBayOuter388=3.62f,
        WingBayInner388=2.68f,WingBayOuter388=6.84f;
    static float BayFore388(int i)=>Airbus380.GearZ(i)+(i==0?4.42f:i>=3?1.18f:3.49f);
    static float BayAft388(int i)=>Airbus380.GearZ(i)-(i==0?1.17f:i>=3?5.56f:1.98f);
    static bool BetweenBayEnds388(float station,int i)
    {
        float z=Airbus380.Z(station);
        return z<BayFore388(i)&&z>BayAft388(i);
    }

    static float FairingSpan388(float station)=>2.169f+4.12f*SectionRise(Mathf.InverseLerp(14.37f,50.78f,station),1.46f);

    float Sill388(int index,float x,float z)
    {
        float station=Airbus380.Station(z),width=Mathf.Abs(x);
        if(index==0)return LowerHullAt(station,width);
        float span=FairingSpan388(station),u=width/span;
        float depth=.692f*SectionRise(Mathf.InverseLerp(14.37f,50.78f,station),1.46f);
        float fairing=-2.61f-depth*Mathf.Sqrt(Mathf.Max(0,1-u*u));
        if(index>=3)return Mathf.Min(fairing,LowerHullAt(station,width))-.011f;
        float t=Mathf.InverseLerp(Foil388(1,width,0,-1).z,Foil388(1,width,1,-1).z,z);
        return Mathf.Min(fairing,Foil388(1,width,t,-1).y)-.014f;
    }

    void Build388Leg(int index)
    {
        bool nose=index==0,body=index>=3;
        int side=index==0?0:Airbus380.GearX(index)>0?1:-1;
        float x=Airbus380.GearX(index),z=Airbus380.GearZ(index),radius=Airbus380.Tire(index);
        var hub=V(x,Airbus380.Ground+radius,z);
        var pivot=V(x+(body?-side*.208f:side*.23f),nose?-2.06f:body?-2.07f:-1.80f,z+(nose?.10f:body?-.27f:.44f));
        var leg=gear388[index]=new GearLeg388{Hub=hub,Pivot=pivot};
        float left=nose?-NoseBayHalf388:side*(body?BodyBayInner388:WingBayInner388);
        float right=nose?NoseBayHalf388:side*(body?BodyBayOuter388:WingBayOuter388);
        float fore=BayFore388(index),aft=BayAft388(index),bayCentre=(left+right)*.5f;
        float width=Mathf.Abs(right-left),roof=nose?-1.62f:body?-1.50f:-1.32f;
        Begin("A380 detailed wheel bay "+index,root,Vector3.zero);
        Box(0x737976,V(bayCentre,roof,.5f*(fore+aft)),V(width,.071f,fore-aft));
        for(int i=0;i<2;i++){
            float edge=i==0?left:right,back=i==0?fore:aft;
            Grid(0x757f75,32,6,(u,v)=>{
                float along=Mathf.Lerp(aft,fore,u);
                return V(edge,Mathf.Lerp(Sill388(index,edge,along)+.014f,roof,v),along);
            },(i==0)==(side>=0));
            Grid(0x70796f,31,6,(u,v)=>{
                float span=Mathf.Lerp(left,right,u);
                return V(span,Mathf.Lerp(Sill388(index,span,back)+.014f,roof,v),back);
            },(i==0)==(side>=0));
        }
        for(int j=0;j<12;j++){
            float rail=Mathf.Lerp(aft+.14f,fore-.16f,j/11f);
            Rod(0x9da49a,V(left,roof-.048f,rail),V(right,roof-.048f,rail),.035f,11);
        }
        int count=nose?4:2;
        for(int i=0;i<count;i++){
            float edge=i%2==0?left:right;
            float split=nose?z+.63f:aft;
            float start=nose&&i<2?aft:split,end=nose&&i<2?split:fore;
            var hinge=V(edge,Sill388(index,edge,start)+.010f,start);
            var other=V(edge,Sill388(index,edge,end)+.010f,end);
            leg.DoorAxes[i]=(other-hinge).normalized;
            leg.Doors[i]=Begin("A380 gear door "+index+" "+i,root,hinge);
            Vector3 P(float u,float v,float offset){
                float a=Mathf.Lerp(edge,bayCentre,.005f+.987f*u),b=Mathf.Lerp(start+.006f,end-.006f,v);
                return V(a,Sill388(index,a,b)+offset,b);
            }
            bool reverse=bayCentre<edge;
            Grid(SkinPaint,21,32,(u,v)=>P(u,v,0),reverse);
            Grid(0x92998d,21,32,(u,v)=>P(u,v,.046f),!reverse);
            foreach(float rim in new[]{0f,1f}){
                Grid(0x59625e,21,1,(u,v)=>P(u,rim,.046f*v),reverse==(rim!=0));
                Grid(0x59625e,32,1,(u,v)=>P(rim,u,.046f*v),reverse==(rim==0));
            }
            for(int j=0;j<7;j++){
                float row=(j+.5f)/7f;
                for(int k=0;k<8;k++)Rod(0x939a8d,P(.04f+.91f*k/8f,row,.055f),
                    P(.04f+.91f*(k+1)/8f,row,.055f),.019f,11);
            }
        }
        leg.Trunnion=Begin("A380 gear trunnion "+index,root,pivot);
        float size=nose?.176f:body?.284f:.264f;
        Rod(Steel,pivot-V(size*1.6f,0,0),pivot+V(size*1.6f,0,0),size*1.02f,31);
        Rod(0x74828a,pivot,hub+Vector3.up*1.10f,size,38);
        var brace=pivot+V(nose?.31f:side*.60f,-.065f,nose?-.745f:.71f);
        var attach=hub+V(side*.17f,1.47f,nose?-.203f:.35f);
        Rod(Al,brace,attach,size*.47f,24);
        Rod(0x6b757c,Vector3.Lerp(brace,attach,.33f),Vector3.Lerp(brace,attach,.68f),size*.55f,24);
        for(int line=0;line<4;line++){
            float offset=(line-1.5f)*.065f;
            var hoseTop=pivot+V(size*1.12f+offset,-.16f,-.093f);
            var elbow=hub+V(size*1.32f+offset,1.52f,-.217f);
            Rod(line==0?0xdaab4c:0x374042,hoseTop,elbow,.015f,11);
            Rod(0x374042,elbow,hub+V(size*.84f+offset,.436f,-.351f),.016f,12);
        }
        leg.Piston=Begin("A380 oleo "+index,leg.Trunnion,hub,pivot);
        Rod(0xc2ccd1,hub+Vector3.up*.12f,hub+Vector3.up*1.37f,size*.72f,36);
        Rod(0x68757e,hub+Vector3.up*.30f,hub+Vector3.up*.426f,size*1.18f,29);
        if(nose){
            var lamp=hub+V(0,.92f,.259f);
            CastPanel(Steel,lamp,V(.45f,.21f,.145f),Quaternion.identity,.034f);
            Ball(TaxiLens,lamp+V(0,0,.078f),V(.158f,.082f,.0315f),23);
            Beam(2,leg.Piston,lamp-hub+V(0,0,.105f),1.8f,0,106,30);
            GearTurnoffs(leg.Piston,hub,lamp);
        }
        leg.Truck=Begin("A380 bogie beam "+index,leg.Piston,hub,hub);
        if(!nose){
            float bogieLength=(Airbus380.Axles(index)-1)*Airbus380.AxlePitch(index)+.697f;
            CastPanel(0x65717e,hub+Vector3.up*.149f,V(.527f,.426f,bogieLength),Quaternion.identity,.084f);
            for(int j=-3;j<=3;j++){
                float bolt=j*bogieLength*.119f;
                Rod(0x4e555d,hub+V(-.25f,.220f,bolt),hub+V(.25f,.220f,bolt),.042f,17);
            }
        }
        for(int axle=0;axle<Airbus380.Axles(index);axle++){
            var centre=hub+Vector3.forward*AxleOffset388(index,axle);
            leg.Axles[axle]=Begin("A380 steering axle "+index+" "+axle,leg.Truck,centre,hub);
            Rod(Steel,centre-Vector3.right*Airbus380.HalfPair(index),centre+Vector3.right*Airbus380.HalfPair(index),size*.52f,23);
            leg.Wheels[axle]=Begin("A380 tire pair "+index+" "+axle,leg.Axles[axle],centre,centre);
            BuildWheelPair(centre,radius,nose,Airbus380.HalfPair(index),nose?.233f:.285f);
        }
        leg.UpperLink=Begin("A380 upper torque link "+index,leg.Trunnion,pivot,pivot);
        Rod(Steel,pivot,pivot+Vector3.forward,size*.32f,22);
        leg.LowerLink=Begin("A380 lower torque link "+index,leg.Trunnion,pivot,pivot);
        Rod(Al,pivot,pivot+Vector3.forward,size*.28f,21);
        if(!nose){
            leg.TiltRam[0]=Begin("A380 bogie trim actuator barrel "+index,leg.Trunnion,pivot,pivot);
            Rod(0x8a9496,pivot,pivot+Vector3.forward,size*.41f,24);
            leg.TiltRam[1]=Begin("A380 bogie trim actuator rod "+index,leg.Trunnion,pivot,pivot);
            Rod(0xbfcace,pivot,pivot+Vector3.forward,size*.25f,22);
        }
    }

    internal static float AxleOffset388(int station,int axle)=>
        ((Airbus380.Axles(station)-1)*.5f-axle)*Airbus380.AxlePitch(station);

    internal void SetAxle388(int station,int axle,float travel,float steer,float speed)
    {
        var leg=gear388[station];
        leg.Deflection[axle]=Mathf.Clamp(travel,-.141f,.416f);
        leg.Steer[axle]=steer;leg.Speed[axle]=speed;
    }

    internal void ClearGear388(float dt)
    {
        foreach(var leg in gear388)
            for(int a=0;a<leg.Deflection.Length;a++){
                leg.Deflection[a]=Mathf.MoveTowards(leg.Deflection[a],-.134f,dt*1.45f);
                leg.Steer[a]=Mathf.MoveTowards(leg.Steer[a],0,dt*21);
            }
    }

    void Pose388Gear(float gear,float dt)
    {
        for(int index=0;index<gear388.Length;index++){
            var leg=gear388[index];
            bool nose=index==0,body=index>=3;
            int side=Airbus380.GearX(index)<0?-1:1;
            float swing=JumboEase(.026f,.225f,gear);
            float closed=swing*(1-JumboEase(.83f,.994f,gear));
            for(int i=0;i<(nose?4:2);i++){
                float sign=(i%2==0?-1:1)*(nose?1:side);
                leg.Doors[i].localRotation=Quaternion.AngleAxis(sign*91f*(nose&&i<2?swing:closed),leg.DoorAxes[i]);
            }
            float extension=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.80f,gear));
            var axis=nose||body?Vector3.right:Vector3.forward;
            leg.Trunnion.localRotation=Quaternion.AngleAxis((1-extension)*(nose?-95:body?93:side*-107),axis);
            int last=Airbus380.Axles(index)-1;
            float mid=(leg.Deflection[0]+leg.Deflection[last])*.5f;
            leg.Piston.localPosition=leg.Hub-leg.Pivot+Vector3.up*(extension*mid+(1-extension)*(nose?.25f:body?.22f:.49f));
            if(!nose){
                float length=AxleOffset388(index,0)-AxleOffset388(index,last);
                float pitch=Mathf.Atan2(leg.Deflection[last]-leg.Deflection[0],length)*Mathf.Rad2Deg;
                float free=1-Mathf.InverseLerp(-.102f,.031f,mid);
                leg.Truck.localRotation=Quaternion.Euler(Mathf.Lerp(body?-92f:7.5f,
                    Mathf.Lerp(Mathf.Clamp(pitch,-11,11),body?-7.5f:8.1f,free),extension),0,0);
                var ram=leg.Hub-leg.Pivot+V(side*.19f,1.03f,.109f);
                var pin=leg.Piston.localPosition+leg.Truck.localRotation*V(side*.18f,.228f,.61f);
                JumboRamPose(leg.TiltRam,ram,pin,.68f);
            }
            for(int a=0;a<=last;a++){
                leg.Axles[a].localRotation=Quaternion.Euler(0,extension*leg.Steer[a],0);
                leg.Spin[a]=Mathf.Repeat(leg.Spin[a]+leg.Speed[a]*dt*Mathf.Rad2Deg/Airbus380.Tire(index),360);
                leg.Wheels[a].localRotation=Quaternion.Euler(leg.Spin[a],0,0);
                leg.Speed[a]=Mathf.MoveTowards(leg.Speed[a],0,dt*(extension<.9f?35:1.2f));
            }
            Vector3 aPin=leg.Hub-leg.Pivot+V(0,.956f,-.215f),bPin=leg.Piston.localPosition+V(0,.279f,-.21f);
            Vector3 knee=(aPin+bPin)*.5f-Vector3.forward*Mathf.Sqrt(Mathf.Max(0,.46f*.46f-(aPin-bPin).sqrMagnitude*.25f));
            JumboAim(leg.UpperLink,aPin,knee,true);JumboAim(leg.LowerLink,knee,bPin,true);
        }
    }
}
