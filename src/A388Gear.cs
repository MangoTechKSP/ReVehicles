using UnityEngine;

internal sealed partial class Jet
{
    sealed class GearLeg388
    {
        internal Transform Trunnion,Piston,Truck,UpperLink,LowerLink;
        internal Transform[] Axles=new Transform[3],Wheels=new Transform[3],Doors=new Transform[2];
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

    void Build388Leg(int index)
    {
        bool nose=index==0,body=index>=3;
        int side=index==0?0:Airbus380.GearX(index)>0?1:-1;
        float x=Airbus380.GearX(index),z=Airbus380.GearZ(index),radius=Airbus380.Tire(index);
        var hub=V(x,Airbus380.Ground+radius,z);
        var pivot=V(x+(body?-.208f:side*.23f),nose?-2.06f:body?-2.07f:-1.80f,z+(nose?.10f:body?-.27f:.44f));
        var leg=gear388[index]=new GearLeg388{Hub=hub,Pivot=pivot};
        float bayCentre=nose?0:body?x:x-1.62f*side;
        float fore=z+(nose?1.17f:body?2.14f:3.49f);
        float aft=z-(nose?4.42f:body?5.21f:2.58f);
        float width=nose?1.61f:body?2.67f:4.38f;
        float skin=nose?-2.47f:body?-3.15f:-2.84f,roof=skin+1.26f;
        Begin("A380 detailed wheel bay "+index,root,Vector3.zero);
        Box(0x737976,V(bayCentre,roof,.5f*(fore+aft)),V(width,.071f,fore-aft));
        for(int i=0;i<2;i++){
            float edge=bayCentre+(i-.5f)*width,back=i==0?fore:aft;
            Box(0x757f75,V(edge,.5f*(skin+roof),.5f*(fore+aft)),V(.045f,roof-skin,fore-aft));
            Box(0x70796f,V(bayCentre,.5f*(skin+roof),back),V(width,roof-skin,.042f));
        }
        for(int j=0;j<12;j++){
            float rail=Mathf.Lerp(aft+.14f,fore-.16f,j/11f);
            Rod(0x9da49a,V(bayCentre-width*.49f,roof-.048f,rail),
                V(bayCentre+width*.49f,roof-.048f,rail),.035f,11);
        }
        for(int i=0;i<2;i++){
            float edge=bayCentre+(i-.5f)*width,center=(edge+bayCentre)*.5f;
            leg.Doors[i]=Begin("A380 gear door "+index+" "+i,root,V(edge,skin,.5f*(fore+aft)));
            CastPanel(SkinPaint,V(center,skin,.5f*(fore+aft)),V(width*.491f,.078f,(fore-aft)*.987f),
                Quaternion.identity,.078f);
            for(int j=0;j<6;j++){
                float rail=Mathf.Lerp(aft+.16f,fore-.16f,j/5f);
                Rod(0x939a8d,V(edge,skin+.050f,rail),V(Mathf.Lerp(edge,bayCentre,.93f),skin+.050f,rail),.033f,11);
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
            float closed=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.03f,.23f,gear))*
                (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.80f,.99f,gear)));
            for(int i=0;i<2;i++)leg.Doors[i].localRotation=Quaternion.Euler(0,0,(i==0?-96:96)*closed);
            float extension=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.80f,gear));
            var axis=nose||body?Vector3.right:Vector3.forward;
            leg.Trunnion.localRotation=Quaternion.AngleAxis((1-extension)*(nose?-87:body?-91:side*-104),axis);
            int last=Airbus380.Axles(index)-1;
            float mid=(leg.Deflection[0]+leg.Deflection[last])*.5f;
            leg.Piston.localPosition=leg.Hub-leg.Pivot+Vector3.up*(extension*mid+(1-extension)*.22f);
            if(!nose){
                float length=AxleOffset388(index,0)-AxleOffset388(index,last);
                float pitch=Mathf.Atan2(leg.Deflection[last]-leg.Deflection[0],length)*Mathf.Rad2Deg;
                float free=1-Mathf.InverseLerp(-.102f,.031f,mid);
                leg.Truck.localRotation=Quaternion.Euler(Mathf.Lerp(body?-9.2f:7.5f,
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
