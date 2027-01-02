using UnityEngine;
internal sealed partial class Jet
{
    float BoeingFinHeight=>vintage?7.91f:seven?9.345f:ng?9.325f:9.07f;
    void Tail(int s)
    {
        Transform mount=StationGroup("Tail station "+s,AftShift);
        Begin("Empennage "+s,mount,Vector3.zero);
        var a=V(.37f*s,1.18f,-11.85f);var b=V(.065f*s,BoeingFinHeight,-18.58f);
        var c=V(.045f*s,BoeingFinHeight,-19.98f);var d=V(.19f*s,1.35f,-18.27f);
        Grid(Fin,8,14,(u,v)=>Vector3.Lerp(Vector3.Lerp(a,d,u),Vector3.Lerp(b,c,u),v),s<0);
        for(int i=0;i<2;i++){
            float f=.27f+i*.2f;
            Panel(i==0?StripePaint:White,Vector3.Lerp(a,d,f)+V(s*.028f,0,0),
                Vector3.Lerp(b,c,f+.05f)+V(s*.028f,0,0),Vector3.Lerp(b,c,f+.32f)+V(s*.028f,0,0),
                Vector3.Lerp(a,d,f+.14f)+V(s*.028f,0,0),true);
        }
        Rod(Al,a,b,.041f);
        if(s==1){
            Panel(Fin,a,b,V(-b.x,b.y,b.z),V(-a.x,a.y,a.z),true);
            Panel(Fin,b,c,V(-c.x,c.y,c.z),V(-b.x,b.y,b.z),true);
            rudder=Begin("Rudder",mount,V(0,1.35f,-18.27f));
            Panel(Fin,V(0,1.35f,-18.27f),V(0,BoeingFinHeight,-19.98f),V(0,BoeingFinHeight,-20.53f),V(0,1.35f,-20.1f),true);
        }
        Begin("Stabilizer",mount,Vector3.zero);
        var h=V(s*.5f,.96f,-17.88f);var k=V(s*7.175f,1.78f,-20.46f);
        Panel(0xbcc7d1,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),k,h,true);
        Rod(Al,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),.045f);
        elevators.Add(new Joint(Begin("Elevator",mount,h),(k-h)*s,1));
        Panel(Al,h,k,k-V(0,0,.42f),h-V(0,0,1.25f),true);
    }
    // Ordering matches the three contact rays: port main, nose, starboard main.
    readonly Transform[] axles=new Transform[3],tires=new Transform[3];
    readonly Vector3[] neutral=new Vector3[3];
    readonly float[] spin=new float[3],rate=new float[3];
    int loadedAxles;
    float lastTrunnion=-1;
    internal void Contact(int index,float compression,float steer,float speed)
    {
        loadedAxles|=1<<index;
        rate[index]=speed*Mathf.Rad2Deg/TyreRadius(index==1);
        PositionAxle(index,Mathf.Clamp(compression,-.20f,.25f),steer);
    }
    void PositionAxle(int i,float stroke,float angle)
    {
        var target=neutral[i]+Vector3.up*stroke;
        var turn=Quaternion.AngleAxis(angle,Vector3.up);
        var axle=axles[i];
        if((axle.localPosition-target).sqrMagnitude<1e-10f&&Quaternion.Dot(turn,axle.localRotation)>.9999999f)return;
        axle.localPosition=target;
        axle.localRotation=turn;
        LinkPose(i);
    }
    // In flight defer the unloaded pose until the three ground samples
    // are known. Never solve droop and compression in the same tick.
    internal void FinishContacts()
    {
        for(int i=0;i<3;i++)if((loadedAxles&(1<<i))==0)PositionAxle(i,-.20f,0);
    }
    internal void ResetContacts(float dt,bool deferred=false,float extension=1,bool raising=false)
    {
        if(a388){ClearGear388(dt);return;}
        if(jumbo){JumboResetContacts(dt);return;}
        if(b777){ClearGearContacts77w(dt);return;}
        if(dreamliner){ClearGear789(dt);return;}
        if(concorde){ClearContactC(dt);return;}
        if(a333){ClearContacts333(dt);return;}
        if(sevenFiftySeven||b767){Reset757Contacts(dt);return;}
        loadedAxles=0;
        for(int i=0;i<3;i++){
            if(rate[i]==0)continue;
            // Main brake pressure arrests spin during retraction. The nose
            // pair coasts to the snubbers near the top of its travel.
            bool arrest=NgWell&&(i==1?extension<.40f:raising);
            float next=extension<=.001f?0:Mathf.MoveTowards(rate[i],0,dt*(arrest?(i==1?16400:9200):120));
            spin[i]=Mathf.Repeat(spin[i]+(rate[i]+next)*(.5f*dt),360);
            tires[i].localRotation=Quaternion.AngleAxis(spin[i],Vector3.right);
            rate[i]=next;
        }
        if(!deferred)FinishContacts();
    }
    readonly Transform[] bayDoors=new Transform[2],forwardLeaves=new Transform[2];
    float WellStart=>neo?15.73f:MaxNoseZ-.26f;
    float WellEnd=>WellStart+2.76f;
    float WellAngle(float z,float x)=>-Mathf.Acos(x/Mathf.Abs(Skin(1,z,0).x));

    // Trim all three colour bands to the nose wheel opening. The well edge
    // stays at constant lateral offset as the fuselage starts to taper.
    void Chin(int s,float start,float end)
    {
        float[] stations={WellStart,start,WellEnd,end};
        for(int row=0;row<3;row++){
            float a=stations[row],b=stations[row+1];
            for(int k=0;k<(row==0?1:3);k++){
                int slices=Mathf.Max(2,Mathf.CeilToInt((b-a)*20));
                Grid(k==0?Belly:k==1?StripePaint:SkinPaint,slices,k==1?2:22,(u,v)=>{
                    float z=Mathf.Lerp(a,b,u);
                    float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,z));
                    float lower=a319&&s<0&&row==0?-.80f:Mathf.Lerp(-.47f,-Mathf.PI/2,t);
                    float upper=Mathf.Lerp(-.425f,-Mathf.PI/2,t);
                    float baseAngle=row<2?WellAngle(z,.402f):-Mathf.PI/2;
                    float angle=Mathf.Lerp(k==0?baseAngle:k==1?lower:upper,
                        k==0?lower:k==1?upper:-.25f,v);
                    angle=Mathf.Max(angle,baseAngle);
                    var position=Skin(s,z,angle);
                    return neo&&z>=16.49f?NeoFinish(s,z,angle,position):position;
                },s>0);
            }
        }
        const float ceiling=-.568f;
        if(vintage){ClNoseLiner(s,ceiling);return;}
        Vector3 Edge(float z)=>Skin(s,z,WellAngle(z,.402f));
        Grid(0x42494c,28,1,(u,v)=>{
            float z=Mathf.Lerp(WellStart,WellEnd,u);
            return Vector3.Lerp(Edge(z),V(.402f*s,ceiling,z),v);
        },s<0);
        for(int i=0;i<7;i++){
            float z=WellStart+.125f+.418f*i;
            var edge=Edge(z);
            Rod(Pin,edge+V(0,.022f,0),V(.39f*s,ceiling,z),.012f,8);
            Rod(Hydraulic,V(.373f*s,ceiling-.079f,z),edge+V(-.021f*s,.183f,0),.0075f,6);
        }
        if(s<0)return;
        Box(0x252e33,V(0,ceiling,(WellStart+WellEnd)*.5f),V(.812f,.024f,2.762f));
        foreach(float z in new[]{WellStart,WellEnd}){
            Grid(0x41494d,16,1,(u,v)=>{
                float x=2*u-1;
                float y=Skin(1,z,WellAngle(z,Mathf.Abs(x)*.402f)).y;
                return V(.402f*x,Mathf.Lerp(y,ceiling,v),z);
            },z==WellEnd);
        }
        for(int j=-1;j<=1;j+=2)
            for(int i=0;i<3;i++){
                var a=V((.163f+.056f*i)*j,ceiling-.033f,WellStart);
                Rod(i==1?Hydraulic:Pin,a,a+V(0,0,2.76f),.012f,8);
            }
    }
    readonly Vector3[] hingeAxes=new Vector3[2];
    void NoseBay()
    {
        // Each leaf hinges on the pressure shell, independently of the
        // trunnion. The A320 forward pair recloses after extension.
        for(int side=-1;side<=1;side+=2){
            var hinge=Skin(side,WellStart,WellAngle(WellStart,.406f));
            hingeAxes[side<0?0:1]=(Skin(side,WellEnd,WellAngle(WellEnd,.406f))-hinge).normalized;
            bayDoors[side<0?0:1]=Begin("Nose bay "+side,root,hinge);
            if(vintage)ClNoseLeaf(side);
            for(int i=0;i<12;i++){
                if(neo&&i==4)
                    forwardLeaves[side<0?0:1]=Begin("Forward bay "+side,root,hinge);
                float z0=WellStart+i*.23f,z1=z0+.23f;
                Vector3 Leaf(float z,float span,float inset){
                    float x=side*(.407f-.403f*span);
                    return Skin(side,z,WellAngle(z,Mathf.Abs(x)),.012f-inset);
                }
                Grid(neo?Belly:SkinPaint,4,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),u,0),side>0);
                Grid(vintage?ClPrimer:0x919ca4,4,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),u,.026f),side<0);
                foreach(float edge in new[]{0f,1f})
                    Panel(Steel,Leaf(z0,edge,0),Leaf(z1,edge,0),Leaf(z1,edge,.026f),Leaf(z0,edge,.026f),true);
                if(i==1||i==10)
                    Rod(Al,Leaf(z0,.14f,.026f),Leaf(z0,.86f,.026f),.014f,8);
                if(i==2||i==3)
                    Grid(0xb73228,1,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),.62f+.065f*u,-.004f),side>0);
            }
        }
    }
    // Boeing 737 MAX and NG airport planning data, section 7.2.1.
    // Stations and dimensions are metres. The uplock angle and cutout
    // are a fit to the swept envelope rather than published rigging data.
    internal bool NgWell=>ng||JetModel.IsMax(type);
    internal const float NgUplock=81f,NgThroat=.70f;
    internal float NgWheelX=>2.86f-(2.38f-TyreRadius(false))*Mathf.Sin(NgUplock*Mathf.Deg2Rad);
    float NgPinHeight=>NgWell?1.549f-TyreRadius(false):.989f;
    float NgWidth(bool nose)=>nose?.098425f:six||seven?.2032f:.20955f;
    void Gear(int s)
    {
        bool nose=s==0;
        var p=vintage?V(ClHalfTrack*s,nose?-1.06f:ClTrunnionY,nose?MaxNoseZ:MaxMainZ):
            neo?V(3.795f*s,nose?-1.582f:-.94f,nose?15.99f:NeoMain):V(2.86f*s,-1.02f,nose?MaxNoseZ:MaxMainZ);
        if(nose)NoseBay();else GearMount(s,p);
        if(!nose&&keelDoors)A318MainLeaf(s);
        var g=Begin(nose?"Nose gear":"Main gear",root,p);
        wheels.Add(new Joint(g,nose?Vector3.right:Vector3.forward,nose?-1:-s));
        float r=TyreRadius(nose);
        var hub=V(p.x,(neo?-3.80f:-3.2f)+r,p.z);
        if(nose&&!vintage)NoseLamp(g,p);
        UpperGear(s,p,hub);
        var axle=axles[s+1]=Begin("Oleo "+s,g,hub,p);
        neutral[s+1]=axle.localPosition;
        LowerGear(s,hub,r);
        if(xlr&&!nose){
            Begin("A321XLR sliding strut fairing "+s,axle,hub,hub);
            XlrLegPanel(s,p,true);
        }
        tires[s+1]=Begin("Wheel pair "+s,axle,hub,hub);
        for(int side=-1;side<=1;side+=2)Wheel(s,side,hub,r);
        TorqueLinks(s+1,g);
        if(!nose)MakeStays(s,g);
        else if(vintage)ClMakeNoseBrace(g);
    }
    // Slope changes sampled at the seven spar midpoints, normalized
    // so integrating the slopes over the spans recovers tip displacement.
    static class BendProfile
    {
        internal static readonly float[] slope=BuildSlopes(spans),cl=BuildSlopes(ClSpans),early=BuildSlopes(OriginalSpans),plain=BuildSlopes(PlainStations()),airbus=BuildSlopes(NeoStations);
    }
    static float[] PlainStations()
    {
        var stations=(float[])spans.Clone();
        stations[7]=SevenTipRoot;
        return stations;
    }
    static float[] BuildSlopes(float[] spans){
        float[] weights=new float[7];
        float integral=0,previous=0;
        for(int i=0;i<7;i++){
            float t=((spans[i]+spans[i+1])*.5f-spans[0])/(spans[7]-spans[0]);
            float derivative=t*(2-t);
            integral+=derivative*(spans[i+1]-spans[i]);
            weights[i]=derivative-previous;
            previous=derivative;
        }
        for(int i=0;i<7;i++)weights[i]*=Mathf.Rad2Deg/integral;
        return weights;
    }
    internal float leverThrust;
    internal bool handOnColumn;
    internal float handPitch,handRoll;
    internal int FlapSelector=-1;
    readonly float[] entryTravel=new float[4];
    bool individualEntries;
    internal void SetEntries(float l1,float l2,float r1,float r2,int requested=0)
    {
        if(classic||a318||a319n)commandedDoors=requested&15;
        individualEntries=true;
        entryTravel[0]=l1;entryTravel[1]=l2;entryTravel[2]=r1;entryTravel[3]=r2;
    }
    internal void Pose(float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,JetModel.WingResponse wings,float dt)
    {
        LightStep(dt);
        if(original)OriginalHeat(spool,dt);
        if(distant){
            if(lowGear.gameObject.activeSelf!=(gear>.5f))lowGear.gameObject.SetActive(gear>.5f);
            return;
        }
        if(cabin&&cabin.gameObject.activeInHierarchy)JumboStepBins(dt);
        float stickPitch=handOnColumn?handPitch:pitch,stickRoll=handOnColumn?handRoll:roll;
        if(a388){
            Pose388Doors();Pose388Gear(gear,dt);PoseWing388(pitch,roll,yaw,flap,spoiler,wings);Pose388Engines(dt);
            if(cabin&&cabin.gameObject.activeInHierarchy){PoseDeck388(stickRoll,stickPitch,gear,flap,spoiler,dt);StepTrays(dt);}
            return;
        }
        if(concorde){
            GearPoseC(gear,dt);PoseC(pitch,roll,yaw,wings,dt);
            if(cabin&&cabin.gameObject.activeInHierarchy){ConcordeDeckPose(stickPitch,stickRoll);MoveGearPanelC(gear,dt);MoveLightRailC(dt);StepTrays(dt);}
            return;
        }
        if(a333){
            PoseGear333(gear,dt);PoseWing333(roll,pitch,yaw,flap,spoiler,wings);PoseEngines333(dt);
            if(cabin&&cabin.gameObject.activeInHierarchy)PoseDeck333(stickPitch,stickRoll,gear,flap,spoiler);
            return;
        }
        if(dreamliner){
            PoseGear789(gear,dt);PoseWing789(roll,pitch,yaw,flap,spoiler,wings,dt);PoseGEnx789(dt);
            if(cabin&&cabin.gameObject.activeInHierarchy)PoseDeck789(stickPitch,stickRoll,gear,spoiler,dt);
            return;
        }
        if(b777){
            PoseGear77w(gear,dt);
            PoseSurfaces77w(roll,pitch,yaw,flap,spoiler,wings,dt);
            if(cabin&&cabin.gameObject.activeInHierarchy){
                StepSuite77w(dt);
                PoseDeck77w(stickPitch,stickRoll,gear,spoiler,dt);
            }
            return;
        }
        if(b767){
            Heat763(dt);
            PoseGear757(gear,dt);
            PoseWing763(roll,pitch,yaw,flap,spoiler,wings,dt);
            if(cabin&&cabin.gameObject.activeInHierarchy)PoseDeck763(stickPitch,stickRoll,gear,spoiler);
            return;
        }
        if(sevenFiftySeven){
            Heat757(dt);
            PoseGear757(gear,dt);
            if(long757)PoseSkid753(gear,SkidCompression753);
            PoseWing757(roll,pitch,yaw,flap,spoiler,wings,dt);
            if(cabin&&cabin.gameObject.activeInHierarchy)PoseDeck757(stickPitch,stickRoll,leverThrust,gear);
            return;
        }
        if(jumbo){
            PoseJumboGear(gear,dt);
            JumboSurfaces(roll,pitch,yaw,flap,spoiler,spool,wings,dt);
            JumboDoorMotion(door);
            if(cabin&&cabin.gameObject.activeInHierarchy)PoseJumboDeck(stickRoll,stickPitch,yaw,flap,spoiler,gear,spool,dt);
            return;
        }
        if((xlr||shortBus||six||er||classic||vintage)&&cabin&&cabin.gameObject.activeInHierarchy){
            StepShades(dt);
            if(xlr||a318||a319n||six||er||classic||vintage)StepTrays(dt);
        }
        if(neo&&cabin&&cabin.gameObject.activeInHierarchy)AirbusMotion(stickRoll,stickPitch,leverThrust,a318&&(steepLever||steepActive)?1:spoiler,FlapSelector<0?flap:FlapSelector/4f,gear,dt);
        else if(yokes[0]&&yokes[0].gameObject.activeInHierarchy){
        if(er)ErShadeMotion(dt);
        var rake=Quaternion.Euler(-10*stickPitch,0,0);
        for(int i=0;i<2;i++){
            HornMotion737(i,dt);
            columns737[i].localRotation=rake;
            yokes[i].localPosition=columns737[i].localPosition+rake*V(0,.609f,-.123f);
            yokes[i].localRotation=rake*Quaternion.Euler(0,0,-stickRoll*76);
        }
        // Control levers move to the command before the surfaces finish
        // their hydraulic travel. The gear lamps still follow actual travel.
        float handTime=Application.isPlaying?dt:1;
        MoveLever737(gearLever,Mathf.Lerp(42,-42,GearSelection<0?gear:GearSelection),handTime,300);
        MoveLever737(flapLever,32-68*(FlapSelector<0?JetModel.FlapPosition(flap,false):FlapSelector/8f),handTime,195);
        MoveLever737(brakeLever,brakeRequest737<0?29-68*spoiler:BrakeAngle737(brakeRequest737),handTime,235);
        float lever=original&&(originalReverseRequested||originalReverseRecovering||originalReverseExtension>.001f)?0:leverThrust;
        quadrant.localRotation=Quaternion.Euler(-31+63*lever,0,0);
        if(maxPanel)MaxQuadrantPose(dt);
        }
        for(int i=0;i<flex.Count;i++)
            flex[i].Turn((flex[i].sign<0?wings.left:wings.right)*(neo?BendProfile.airbus:original?BendProfile.early:clSeries?BendProfile.cl:plainNg?BendProfile.plain:BendProfile.slope)[i%7]);
        for(int i=0;i<slats.Count;i++){
            var a=slats[i];
            float lead=longBus?JetModel.AcfSlat(flap):neo?JetModel.NeoSlat(flap):JetModel.Leading(flap,i%7<2);
            if(vintage){
                bool krueger=i%7<2;
                a.Turn((krueger?-128:24)*lead);
                a.pivot.localPosition=a.origin+(krueger?V(0,-.04f,.054f):V(0,-.106f*lead,.238f))*lead;
                continue;
            }
            float extension=neo?.171f:i%7<2?.078f:.155f;
            a.Turn((neo?27:i%7<2?32:21)*lead);
            a.pivot.localPosition=a.origin+V(0,-.085f,extension)*lead;
        }
        foreach(var a in ailerons)a.Turn(a.sign*JetModel.Aileron(roll,a.sign));
        float fowler=1-(1-flap)*(1-flap);
        float deflection=xlr?JetModel.XlrTrailing(flap,acfCleanOne,xlrTakeoffMix):
            shortBus?JetModel.A318Trailing(flap,acfCleanOne):classic?JetModel.ClassicTrailing(flap,acfCleanOne):acf?JetModel.AcfTrailing(flap,acfCleanOne):ceo?JetModel.CeoTrailing(flap,acfCleanOne):neo?JetModel.NeoTrailing(flap,acfCleanOne):JetModel.FlapPosition(flap,true);
        float flapTravel=flap;
        if(neo){
            // Configuration 1 can be slats only. Extension and the aft slot
            // must disappear along with main flap deflection in this state.
            flapTravel*=1-Mathf.Clamp01(acfCleanOne)*Mathf.Clamp01(2-4*flap);
            fowler=1-(1-flapTravel)*(1-flapTravel);
            float opening=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,classic?25:34,deflection));
            foreach(var element in aftElements){
                element.Turn(-12*opening);
                element.pivot.localPosition=element.origin+V(0,-.038f,-.123f)*opening;
            }
        }
        if(vintage)ClSlotMotion(flap);
        foreach(var a in flaps){
            a.Turn(vintage?-deflection*.95f:-deflection);
            a.pivot.localPosition=a.origin+V(0,-.126f*flapTravel,(vintage?-.353f:-.56f)*fowler);
        }
        if(xlr)XlrTrackPose();
        if(vintage)ClTrackPose(flap,wings.left,wings.right);
        foreach(var a in elevators)a.Turn(pitch*((a318||a319n)?(pitch>=0?30:15):23));
        for(int i=0;i<spoilers.Count;i++){
            var panel=spoilers[i];
            // Five panels per A318 wing, numbered from the inboard end.
            // Superimpose roll demand before applying the travel limits.
            float demand=a318?JetModel.A318Panel(spoiler,roll,panel.sign,i%5,steepExtension):
                JetModel.Spoiler(spoiler,roll,panel.sign);
            panel.Turn(48*demand);
        }
        if(maxPanel)foreach(var joint in maxSleeves)if(joint!=null)
            joint.pivot.localPosition=joint.origin-Vector3.forward*(maxReverse*.425f);
        foreach(var a in fans){
            float rpm=maxPanel?MaxN1(a.sign<0?0:1,spool):spool;
            a.pivot.Rotate(Vector3.forward,rpm*dt*1630);
        }
        if(!NgWell||lastTrunnion!=gear){
            lastTrunnion=gear;
            float doorsOpen=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.32f,gear));
            float forwardOpen=doorsOpen*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.79f,1,gear)));
            for(int i=0;i<2;i++){
                bayDoors[i].localRotation=Quaternion.AngleAxis((i==0?-1:1)*doorsOpen*96,hingeAxes[i]);
                if(neo)forwardLeaves[i].localRotation=Quaternion.AngleAxis((i==0?-1:1)*forwardOpen*96,hingeAxes[i]);
            }
            if(keelDoors)A318DoorMotion(gear);
            foreach(var a in wheels){
                bool nose=a.axis.x>.9f;
                float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(nose||keelDoors?.19f:0,!nose&&keelDoors?.81f:1,gear));
                a.Turn((1-travel)*(nose?92:xlr?XlrUplock:keelDoors?81.75f:neo?94:vintage?90:NgWell?NgUplock:88));
                if(!nose){
                    int side=a.origin.x<0?-1:1;
                    if(xlr)XlrLegPose(side,travel);
                    FoldStay(side<0?0:1,side);
                }else if(vintage)ClNoseBrace(a.pivot);
                bool visible=gear>.001f||((vintage||NgWell||keelDoors)&&!nose);
                if(a.pivot.gameObject.activeSelf!=visible)a.pivot.gameObject.SetActive(visible);
            }
        }
        rudder.localRotation=Quaternion.AngleAxis(-yaw*((a318||a319n)?30:26),(a318||a319n)?A318RudderAxis:original?OriginalRudderAxis:six?SixRudderAxis:clSeries?ClRudderAxis:neo?V(0,a319?6.365f:6.51f,-1.2f):V(0,BoeingFinHeight-1.35f,-1.71f));
        for(int i=0;i<4;i++){
            int s=i<2?-1:1;
            float z=DoorStation(i);
            float fraction=individualEntries?entryTravel[i]:door;
            if(a319&&i==0){
                StairPose(AirstairsSelected?Mathf.InverseLerp(.45f,1,fraction):0);
                if(AirstairsSelected)fraction=Mathf.Clamp01(fraction/.45f);
            }
            float unlock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.14f,fraction));
            if(doorHandles[i])doorHandles[i].localRotation=Quaternion.Euler(-90*unlock,0,0);
            float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,1,fraction));
            float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.45f,fraction));
            float arc=Mathf.Sin(travel*Mathf.PI);
            float outward=-.026f*unlock+.367f*reach+.324f*arc;
            doors[i].localPosition=Skin(s,z,.24f)+V(s*outward,.026f*unlock,travel*1.08f);
            doors[i].localRotation=Quaternion.Euler(0,s*(7*arc-2*(unlock-reach)),0);
        }
    }
}
