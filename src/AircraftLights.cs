using UnityEngine;

internal sealed partial class Jet
{
    const int TaxiLens=0xc0c7cd,LandingLens=0xbec7cc,BeaconLens=0xee3434,
        RedLens=0xe63535,GreenLens=0x2feb94,WingStrobe=0xd6dde5;
    readonly Light[] approach=new Light[4];
    bool MaxLamps=>type==Airliner.Max9||type==Airliner.Max8;
    bool lightsGround=true,tailPulse;
    const int TailFlash=0xcdfebff;
    readonly Vector3[] beaconCenters=new Vector3[2];
    Vector3 aftStrobe;
    readonly Light[] redSpill=new Light[2];

    // The lamp holder and beam use the same local reference. The taxi and
    // turnoff assemblies on a retracting strut move with the oleo structure.
    void GearTurnoffs(Transform parent,Vector3 origin,Vector3 mount)
    {
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            var p=mount+V((jumbo?.243f:.122f)*s,jumbo?.002f:.026f,-.035f);
            var rotation=Quaternion.Euler(jumbo?7.5f:8,s*(jumbo?65:45),0);
            var n=rotation*Vector3.forward;
            Rod(Steel,mount-V(0,0,.073f),p,.043f,12);
            Rod(Guard,p-n*.049f,p+n*.026f,.069f,18);
            Rod(Al,p+n*.025f,p+n*.041f,.071f,22);
            Rod(TurnLens,p+n*.041f,p+n*.049f,.061f,20);
            var l=new GameObject("Nose gear turnoff "+s).AddComponent<Light>();
            l.transform.SetParent(parent,false);
            l.transform.localPosition=p-origin+n*.072f;
            l.transform.localRotation=rotation;
            l.type=LightType.Spot;l.range=jumbo?82:68;l.spotAngle=39;
            l.color=new Color(1,.934f,.832f);l.intensity=3.4f;l.enabled=false;
            extraBeams[i]=l;
            ReVehicles.CloudLightBridge.Register(root,l);
        }
    }

    void BeaconFixture(Vector3 p,int side)
    {
        int slot=side<0?0:1;
        var n=Vector3.up*side;
        Rod(Guard,p-n*.013f,p+n*.019f,.10f,24);
        Rod(Al,p+n*.019f,p+n*.029f,.093f,24);
        Ball(BeaconLens,p+n*.034f,V(.081f,.048f,.081f),20);
        var spill=new GameObject(side<0?"Lower beacon":"Upper beacon").AddComponent<Light>();
        spill.transform.SetParent(root,false);
        spill.transform.localPosition=beaconCenters[slot]=p+n*.098f;
        spill.type=LightType.Point;spill.range=side<0?9:5.5f;spill.intensity=1.15f;
        spill.color=new Color(1,.063f,.024f);
        spill.renderMode=LightRenderMode.ForceVertex;
        spill.shadows=LightShadows.None;spill.enabled=false;
        redSpill[slot]=spill;
    }

    void TailCluster()
    {
        if(a388){
            var tail=X388(0,1.927f,72.72f);
            Ball(RearWhite,tail,V(.061f,.042f,.056f),21);
            aftStrobe=tail+V(0,.131f,.034f);
            Ball(TailFlash,aftStrobe,V(.062f,.045f,.058f),21);
            return;
        }
        if(concorde){
            var lens=C(0,.207f,ConcordeSystems.Length-.037f);
            Ball(RearWhite,lens,V(.042f,.033f,.043f),18);
            aftStrobe=C(0,.712f,59.67f);
            Ball(TailFlash,aftStrobe,V(.057f,.047f,.060f),18);
            return;
        }
        if(a333){
            float airbusTail=Airbus333.Z(ShellEnd333);
            for(int side=-1;side<=1;side+=2){
                var p=V(.194f*side,1.652f,airbusTail);
                Rod(Al,p+V(0,0,.090f),p,.058f,21);
                Ball(RearWhite,p+V(0,0,-.036f),V(.046f,.037f,.045f),19);
            }
            aftStrobe=V(0,1.481f,airbusTail+.012f);
            Ball(TailFlash,aftStrobe,V(.057f,.039f,.049f),18);
            return;
        }
        if(dreamliner){
            float tail=Boeing789.Z(ShellStation787(61.92f));
            for(int side=-1;side<=1;side+=2){
                var mount=V(side*.228f,1.526f,tail);
                Rod(Al,mount+Vector3.forward*.071f,mount,.056f,20);
                Ball(RearWhite,mount-Vector3.forward*.035f,V(.046f,.028f,.046f),18);
            }
            aftStrobe=V(0,1.342f,tail-.067f);
            Ball(TailFlash,aftStrobe,V(.059f,.037f,.061f),19);
            return;
        }
        if(b777){
            float tail=Z777(ShortStation777(72.93f));
            for(int side=-1;side<=1;side+=2){
                var point=V(.331f*side,1.628f,tail);
                Rod(Al,point+Vector3.forward*.081f,point,.058f,23);
                Ball(RearWhite,point-Vector3.forward*.038f,V(.048f,.037f,.053f),19);
            }
            aftStrobe=V(0,1.27f,tail+.056f);
            Ball(TailFlash,aftStrobe,V(.057f,.044f,.078f),18);
            return;
        }
        if(b767){
            float tailZ=Z763(BodyStation763(54.138f));
            for(int side=-1;side<=1;side+=2){
                var mount=V(.128f*side,1.587f,tailZ);
                Rod(Al,mount+Vector3.forward*.067f,mount,.047f,18);
                Ball(RearWhite,mount-Vector3.forward*.032f,V(.041f,.034f,.052f),18);
            }
            aftStrobe=V(0,1.307f,tailZ+.071f);
            Ball(TailFlash,aftStrobe,V(.053f,.043f,.074f),18);
            return;
        }
        if(sevenFiftySeven){
            for(int side=-1;side<=1;side+=2){
                var lens=Skin757(side,ShipStation757(46.83f),1.25f,-.034f);
                Rod(Al,lens-V(.016f*side,0,-.081f),lens,.051f,16);
                Ball(RearWhite,lens+V(.012f*side,0,-.039f),V(.038f,.036f,.047f),16);
            }
            aftStrobe=V(0,1.095f,TailZ757(46.849f));
            Ball(TailFlash,aftStrobe,V(.054f,.042f,.072f),16);
            return;
        }
        if(a318||a319n){
            aftStrobe=V(0,.858f,TailShift19-10.342f);
            return;
        }
        float z=jumbo?JumboZ(JumboDatum+34.404f):neo?-16.326f+NeoAft:-20.878f+AftShift;
        float y=jumbo?2.81f:neo?1.045f:1.18f;
        for(int side=-1;side<=1;side+=2){
            var p=jumbo?JumboSide(side,JumboDatum+34.404f,y+.045f,-.012f):Skin(side,z,.216f,.009f);
            var n=V(side*.48f,0,-.88f);
            Rod(Al,p-.038f*n,p+.046f*n,.052f,18);
            Ball(RearWhite,p+.052f*n,V(.041f,.041f,.057f),16);
        }
        var b=jumbo?V(0,2.637f,z):Skin(1,z,-Mathf.PI*.5f);
        aftStrobe=b+V(0,-.041f,-.087f);
        Rod(Al,b+Vector3.forward*.038f,aftStrobe,.057f,18);
        Ball(TailFlash,aftStrobe,V(.049f,.045f,.071f),16);
    }
    bool landingOn,taxiOn,beaconOn,navigationOn,beaconFlash,litGear;
    float blink;
    bool wingFlash;
    internal delegate bool CloudEmitter(Transform anchor,int slot,Vector3 position,Vector3 direction,
        Color linear,float intensity,float range,float angle);
    readonly Transform[] flashParent=new Transform[2];
    readonly Vector3[] flashOffset=new Vector3[2];
    readonly bool[] strobeFitted=new bool[2];
    readonly Light[] extraBeams=new Light[6];
    bool strobesSelected,logoSelected,separateStrobes;
    const int InspectLens=0x8fffcd0,TurnLens=0x9f3ecd8,LogoLamp=0xafff9d1,RearWhite=0xbfcfcf7;
    void RememberLens(int key,Vector3 p)
    {
        int i=p.x<0?0:1;
        if(strobeFitted[i]||!current||Mathf.Abs(p.x)<9)return;
        flashParent[i]=current;
        flashOffset[i]=p-offset;
        strobeFitted[i]=key==WingStrobe;
    }

    void ExteriorFixtures()
    {
        // Anchor wingtip pulses on their moving parent even on variants
        // whose original light assembly only had a navigation lens.
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            if(flashParent[i]&&!strobeFitted[i]){
                var p=flashOffset[i]+V(.007f*s,0,-.113f);
                Begin("Strobe fairing "+i,flashParent[i],p);
                Ball(Al,p,V(.051f,.045f,.071f),14);
                Ball(WingStrobe,p+Vector3.back*.029f,V(.053f,.043f,.055f),14);
            }
        }
        Begin("External lighting fixtures",root,Vector3.zero);
        TailCluster();
        if(a388){
            BeaconFixture(X388(0,Shell388(26.69f,4),26.69f),1);
            BeaconFixture(X388(0,Shell388(17.49f,3),17.49f),-1);
        }else if(!concorde&&!jumbo&&!sevenFiftySeven&&!b767&&!b777&&!dreamliner&&!a333){
            float crown=neo?4.17f+NeoWing:1.8f;
            float keel=neo?6.07f+NeoWing:5.46f+WingShift;
            BeaconFixture(Skin(1,crown,Mathf.PI*.5f),1);
            BeaconFixture(Skin(1,keel,-Mathf.PI*.5f),-1);
        }
        float tail=jumbo?JumboZ(JumboDatum+34.46f):neo?-16.2f+NeoAft:-20.42f+AftShift;
        void Optical(int slot,Vector3 p,Vector3 target,int lens,float radius,float angle,float range,Transform parent=null){
            var n=(target-p).normalized;
            Rod(Guard,p-n*.051f,p,.98f*radius,18);
            Rod(Al,p,p+.009f*n,radius,20);
            Rod(lens,p+n*.009f,p+n*.017f,radius*.84f,18);
            var lamp=new GameObject(slot<2?"Runway turnoff":slot<4?"Wing inspection":"Tail logo").AddComponent<Light>();
            lamp.transform.SetParent(parent?parent:root,false);
            lamp.transform.localPosition=p+.069f*n;
            lamp.transform.localRotation=Quaternion.LookRotation(n,Vector3.up);
            lamp.type=LightType.Spot;lamp.range=range;lamp.spotAngle=angle;
            lamp.intensity=slot<2?3.4f:slot<4?2.1f:2.8f;
            lamp.color=new Color(1,.921f,.809f);
            lamp.shadows=LightShadows.None;
            lamp.enabled=false;
            extraBeams[slot]=lamp;
            ReVehicles.CloudLightBridge.Register(root,lamp);
        }
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            Vector3 wing=a388?Foil388(s,Airbus380.InnerEngine,.119f,1):concorde?FoilC(s,6.074f,.151f,1):a333?Foil333(s,Airbus333.EngineX,.073f,1):dreamliner?Foil789(s,9.91f,.073f,1):b777?Foil77w(s,10.66f,.078f,1):b767?Foil763(s,8.72f,.071f,1):sevenFiftySeven?Foil757(s,6.6f,.071f,1):jumbo?JumboFoil(s,9.5f,0,0):neo?V(s*6,-.40f,7+NeoWing):V(s*5.2f,-.2f,4.6f+WingShift);
            var p=a388?Skin388(s,17.81f,-.44f,-.036f):concorde?SkinC(s,14.66f,.427f,-.040f):a333?Skin333(s,18.78f,-.115f,-.037f):dreamliner?Skin789(s,17.55f,.181f,-.039f):b777?BodySkin777(s,WingStation777(22.82f),.203f,-.054f):b767?Skin763(s,short767?13.24f:16.31f,.268f,-.05f):sevenFiftySeven?Skin757(s,ShipStation757(14.91f),.302f,-.047f):jumbo?JumboSide(s,17.69f,-.034f,-.034f):Skin(s,12.56f,.074f,.032f);
            Optical(2+i,p,wing,InspectLens,.068f,42,jumbo?28:16);
            if(approach[i]&&!a388&&!concorde&&!jumbo&&!neo&&!sevenFiftySeven&&!b767&&!b777&&!dreamliner){
                var lamp=approach[i].transform;
                var lens=root.InverseTransformPoint(lamp.position)+V(.161f*s,-.045f,.006f);
                Optical(i,lens,lens+V(.69f*s,-.095f,1),TurnLens,.065f,35,78);
            }
            if(a388){
                var lens=X388(s*5.46f,3.02f,61.82f);
                Optical(4+i,lens,X388(.13f*s,10.22f,64.91f),LogoLamp,.088f,61,19);
            }else if(concorde){
                var lens=SkinC(s,52.84f,.762f,-.030f);
                Optical(4+i,lens,TailC(s,.52f,.55f),LogoLamp,.061f,64,13);
            }else if(a333){
                var lens=Horizontal333(s,3.76f,.41f,1)+V(0,.018f,0);
                Optical(4+i,lens,Fin333(.486f,.533f,s),LogoLamp,.080f,62,14);
            }else if(jumbo){
                var p1=JumboStab(s,5.54f,.47f,1)+V(0,.022f,0);
                Optical(4+i,p1,JumboFin(.53f,.48f,s),LogoLamp,.093f,60,14);
            }else if(dreamliner){
                var lens=Stab789(s,4.93f,.43f,1)+V(0,.022f,0);
                Optical(4+i,lens,Fin789(.519f,.47f,s),LogoLamp,.086f,60,16);
            }else if(b777){
                var lens=Stab777(s,5.13f,.404f,1)+V(0,.023f,0);
                Optical(4+i,lens,Fin77w(.551f,.55f,s),LogoLamp,.092f,62,17);
            }else if(b767){
                var lens=Stab763(s,3.84f,.405f,1)+V(0,.023f,0);
                Optical(4+i,lens,Fin763(.54f,.52f,s),LogoLamp,.078f,61,13);
            }else if(sevenFiftySeven){
                var lens=Stab757(s,3.24f,.421f,1)+V(0,.019f,0);
                Optical(4+i,lens,Fin757(.552f,.51f,s),LogoLamp,.069f,63,11);
            }else if(!a318&&!a319n){
                var p1=V(s*3.95f,neo?1.78f:1.54f,tail+2.6f);
                Optical(4+i,p1,V(0,5.05f,tail+1.9f),LogoLamp,.055f,63,9);
            }
        }
        Flush();
    }

    internal void ExtendedLights(bool strobe,bool turn,bool inspect,bool logo,float gear,bool onGround=true)
    {
        lightsGround=(!a388&&!concorde&&!jumbo&&!sevenFiftySeven&&!b767&&!b777&&!dreamliner&&!a333)||onGround;
        separateStrobes=true;strobesSelected=strobe;logoSelected=logo;
        for(int i=0;i<6;i++){
            bool wanted=!distant&&(i<2?turn&&lightsGround&&gear>.985f:i<4?inspect:logo);
            if(i<2&&roof737!=null)wanted&=roof737.On(i==0?RoofId.TurnL:RoofId.TurnR);
            var l=extraBeams[i];
            if(!l||l.enabled==wanted)continue;
            l.enabled=wanted;
            if(i<2&&roof737!=null)Luminous(TurnLens,wanted||extraBeams[1-i]&&extraBeams[1-i].enabled,1.95f);
            else if(i%2==0)Luminous(i==0?TurnLens:i==2?InspectLens:LogoLamp,wanted,1.95f);
        }
    }
    internal int SubmitCloudLights(CloudEmitter emit)
    {
        if(distant||emit==null)return 0;
        int count=0,accepted=0;
        if(wingFlash)for(int i=0;i<2;i++){
            if(!flashParent[i])continue;
            count++;
            if(emit(flashParent[i],10+i,flashOffset[i],Vector3.zero,Color.white,3.1f,40,0))accepted++;
        }
        void Send(Light lamp,int slot){
            if(count>=6||!lamp||!lamp.isActiveAndEnabled)return;
            count++;
            if(emit(lamp.transform,slot,Vector3.zero,Vector3.forward,lamp.color.linear,lamp.intensity,lamp.range,lamp.spotAngle))accepted++;
        }
        // Reserve the two high-energy wing landing beams even during a flash.
        for(int i=0;i<2;i++)Send(approach[i],i);
        if(tailPulse&&count<6){
            count++;
            if(emit(root,14,aftStrobe,Vector3.zero,Color.white,3.3f,37,0))accepted++;
        }
        if(beaconFlash)for(int i=0;i<2&&count<6;i++){
            count++;
            if(emit(root,15+i,beaconCenters[i],Vector3.zero,new Color(1,.012f,.004f),2.1f,27,0))accepted++;
        }
        Send(approach[2],2);Send(approach[3],17);
        for(int i=0;i<6&&count<6;i++)Send(extraBeams[i],3+i);
        Send(a318LeftBeam,12);Send(a318RightBeam,13);
        return accepted;
    }
    void Beam(int index,Transform parent,Vector3 p,float down,float yaw,float range,float angle)
    {
        var light=new GameObject(index>=2?"Taxi beam":"Landing beam").AddComponent<Light>();
        light.transform.SetParent(parent,false);
        light.transform.localPosition=p;
        light.transform.localRotation=Quaternion.Euler(down,yaw,0);
        light.type=LightType.Spot;light.range=range;light.spotAngle=angle;
        light.intensity=index>=2?3.2f:4.5f;
        light.color=new Color(1,.961f,.868f);
        light.shadows=LightShadows.None;light.enabled=false;
        approach[index]=light;
        ReVehicles.CloudLightBridge.Register(root,light);
    }
    void LandingLamp(Transform parent,Vector3 origin,int s)
    {
        Vector3 p=vintage?ClFoil(s,2.55f,.01f,0):Foil(s,2.55f,.01f,0);
        Ball(Guard,p,V(.185f,.097f,.123f));
        Ball(LandingLens,p+V(0,-.008f,.07f),V(.153f,.078f,.071f));
        Beam(s<0?0:1,parent,p-origin+V(0,-.017f,.16f),4,s*1.5f,122,24);
        if(MaxLamps){
            var taxi=p+V(-s*.205f,-.01f,.069f);
            Rod(Guard,taxi-Vector3.forward*.092f,taxi,.084f,18);
            Rod(Al,taxi,taxi+.011f*Vector3.forward,.087f,20);
            Rod(TaxiLens,taxi+.011f*Vector3.forward,taxi+.022f*Vector3.forward,.075f,20);
            Beam(s<0?2:3,parent,taxi-origin+Vector3.forward*.054f,6.5f,s*4.6f,66,34);
        }
    }
    void NoseLamp(Transform parent,Vector3 origin)
    {
        if(MaxLamps)return;
        var p=V(origin.x,(neo?-3.8f:-3.2f)+.343f+.969f,origin.z+.165f);
        Rod(Guard,p-V(0,0,.081f),p,.071f,18);
        Rod(TaxiLens,p,p+V(0,0,.015f),.058f,18);
        Beam(2,parent,p-origin+V(0,0,.04f),7,0,54,41);
        if(neo)GearTurnoffs(parent,origin,p);
    }
    void Luminous(int key,bool on,float power)
    {
        var m=Paint(key);
        m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",on?m.color*power:Color.black);
    }
    internal void SetLights(bool landing,bool taxi,bool beacon,bool nav,float gear)
    {
        bool down=gear>.985f;
        if(concorde)DriveLandingC(landing,Application.isPlaying?Time.deltaTime:2);
        taxi&=lightsGround;
        if(landing!=landingOn||jumbo&&litGear!=down){
            landingOn=landing;
            if(!concorde)Luminous(LandingLens,landing,jumbo&&!down?.92f:2.1f);
            if(jumbo)for(int i=0;i<2;i++)if(approach[i])approach[i].intensity=down?4.5f:1.95f;
        }
        if(taxiOn!=taxi||litGear!=down){
            taxiOn=taxi;litGear=down;Luminous(TaxiLens,taxi&&down,2.2f);
        }
        if(navigationOn!=nav){
            navigationOn=nav;
            if(!a318&&!a319n)Luminous(RearWhite,nav,1.2f);
            Luminous(RedLens,nav,1.3f);Luminous(GreenLens,nav,1.3f);
        }
        beaconOn=beacon;
        for(int i=0;i<approach.Length;i++){
            if(concorde&&i<2)continue;
            bool on=!distant && (i>=2?taxiOn&&litGear:landingOn);
            if(approach[i]&&approach[i].enabled!=on)approach[i].enabled=on;
        }
    }
    void LightStep(float dt)
    {
        blink=Mathf.Repeat(blink+dt,1.22f);
        bool flash=beaconOn&&blink>=.553f&&blink<.680f;
        for(int i=0;i<2;i++)if(redSpill[i]&&redSpill[i].enabled!=(flash&&!distant))
            redSpill[i].enabled=flash&&!distant;
        if(flash!=beaconFlash){beaconFlash=flash;Luminous(BeaconLens,flash,2.2f);}
        if(separateStrobes||jumbo||ceo||a319n||plainNg||vintage){
            // Synchronized single tail pulse. Airbus wings repeat the pulse.
            bool selected=separateStrobes?strobesSelected:navigationOn;
            bool aft=selected&&blink<.059f;
            if(tailPulse!=aft){tailPulse=aft;if(!a318&&!a319n)Luminous(TailFlash,aft,3.4f);}
            bool pulse=aft||selected&&neo&&blink>.152f&&blink<.211f;
            if(wingFlash!=pulse){wingFlash=pulse;Luminous(WingStrobe,pulse,3.1f);}
        }
        if(a318||a319n)A318TailLights();
        if(roof737!=null)Wipers737(dt);
        if(!cabin||!cabin.gameObject.activeInHierarchy)return;
        if(roof737!=null){
            PoseRoof737(dt);
            if(dome737){
                dome737.enabled=roof737[RoofId.Dome]!=0||roof737[RoofId.Panel]!=0;
                dome737.intensity=.66f*roof737[RoofId.Dome]+.15f*roof737[RoofId.Panel]+.04f*roof737[RoofId.Circuit];
            }
        }
        Indicate(0,landingOn,dt);Indicate(1,lampsOn,dt);Indicate(2,taxiOn,dt);
        Indicate(3,indicatedDoor>.001f,dt);Indicate(4,beaconOn,dt);
        Indicate(5,enginesOn,dt);Indicate(6,navigationOn,dt);
    }
}
