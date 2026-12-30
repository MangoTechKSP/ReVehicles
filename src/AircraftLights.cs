using UnityEngine;

internal sealed partial class Jet
{
    const int TaxiLens=0xc0c7cd,LandingLens=0xbec7cc,BeaconLens=0xee3434,
        RedLens=0xe63535,GreenLens=0x2feb94,WingStrobe=0xd6dde5;
    readonly Light[] approach=new Light[3];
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
        float tail=jumbo?-34.46f:neo?-16.2f+NeoAft:-20.42f+AftShift;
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
            Vector3 wing=jumbo?JumboFoil(s,9.5f,0,0):neo?V(s*6,-.40f,7+NeoWing):V(s*5.2f,-.2f,4.6f+WingShift);
            var p=jumbo?JumboSide(s,17.69f,-.034f,-.034f):Skin(s,12.56f,.074f,.032f);
            Optical(2+i,p,wing,InspectLens,.068f,42,jumbo?28:16);
            if(approach[i]){
                var lamp=approach[i].transform;
                var lens=root.InverseTransformPoint(lamp.position)+V(.161f*s,-.045f,.006f);
                Optical(i,lens,lens+V(.69f*s,-.095f,1),TurnLens,.065f,35,78);
            }
            if(jumbo){
                var p1=JumboStab(s,5.54f,.47f,1)+V(0,.022f,0);
                Optical(4+i,p1,JumboFin(.53f,.48f,s),LogoLamp,.093f,60,14);
                Ball(RearWhite,V(.197f*s,2.86f,tail+.04f),V(.043f,.044f,.082f),14);
            }else if(!a318&&!a319n){
                var p1=V(s*3.95f,neo?1.78f:1.54f,tail+2.6f);
                Optical(4+i,p1,V(0,5.05f,tail+1.9f),LogoLamp,.055f,63,9);
            }
        }
        Flush();
    }

    internal void ExtendedLights(bool strobe,bool turn,bool inspect,bool logo,float gear)
    {
        separateStrobes=true;strobesSelected=strobe;logoSelected=logo;
        for(int i=0;i<6;i++){
            bool wanted=!distant&&(i<2?turn&&gear>.985f:i<4?inspect:logo);
            var l=extraBeams[i];
            if(!l||l.enabled==wanted)continue;
            l.enabled=wanted;
            if(i%2==0)Luminous(i==0?TurnLens:i==2?InspectLens:LogoLamp,wanted,1.95f);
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
        for(int i=0;i<3;i++)Send(approach[i],i);
        for(int i=0;i<6&&count<6;i++)Send(extraBeams[i],3+i);
        Send(a318LeftBeam,12);Send(a318RightBeam,13);
        return accepted;
    }
    void Beam(int index,Transform parent,Vector3 p,float down,float yaw,float range,float angle)
    {
        var light=new GameObject(index==2?"Taxi beam":"Landing beam").AddComponent<Light>();
        light.transform.SetParent(parent,false);
        light.transform.localPosition=p;
        light.transform.localRotation=Quaternion.Euler(down,yaw,0);
        light.type=LightType.Spot;light.range=range;light.spotAngle=angle;
        light.intensity=index==2?3.2f:4.5f;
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
    }
    void NoseLamp(Transform parent,Vector3 origin)
    {
        var p=V(origin.x,(neo?-3.8f:-3.2f)+.343f+.969f,origin.z+.165f);
        Rod(Guard,p-V(0,0,.081f),p,.071f,18);
        Rod(TaxiLens,p,p+V(0,0,.015f),.058f,18);
        Beam(2,parent,p-origin+V(0,0,.04f),7,0,54,41);
    }
    void Luminous(int key,bool on,float power)
    {
        var m=Paint(key);
        m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",on?m.color*power:Color.black);
    }
    internal void SetLights(bool landing,bool taxi,bool beacon,bool nav,float gear)
    {
        bool down=gear>.985f;
        if(landing!=landingOn){
            landingOn=landing;Luminous(LandingLens,landing,2.1f);
        }
        if(taxiOn!=taxi||litGear!=down){
            taxiOn=taxi;litGear=down;Luminous(TaxiLens,taxi&&down,2.2f);
        }
        if(navigationOn!=nav){
            navigationOn=nav;
            if(jumbo)Luminous(RearWhite,nav,1.2f);
            Luminous(RedLens,nav,1.3f);Luminous(GreenLens,nav,1.3f);
        }
        beaconOn=beacon;
        for(int i=0;i<3;i++){
            bool on=!distant && (i==2?taxiOn&&litGear:landingOn);
            if(approach[i]&&approach[i].enabled!=on)approach[i].enabled=on;
        }
    }
    void LightStep(float dt)
    {
        blink=Mathf.Repeat(blink+dt,1.22f);
        bool flash=beaconOn&&blink<.127f;
        if(flash!=beaconFlash){beaconFlash=flash;Luminous(BeaconLens,flash,2.2f);}
        if(separateStrobes||jumbo||ceo||a319n||plainNg||vintage){
            // Paired white flashes on the wingtip, independent of landing lamps.
            bool pulse=(separateStrobes?strobesSelected:navigationOn)&&(blink<.059f||(blink>.152f&&blink<.211f));
            if(wingFlash!=pulse){wingFlash=pulse;Luminous(WingStrobe,pulse,3.1f);}
        }
        if(a318||a319n)A318TailLights();
        if(!cabin||!cabin.gameObject.activeInHierarchy)return;
        Indicate(0,landingOn);Indicate(1,lampsOn);Indicate(2,taxiOn);
        Indicate(3,indicatedDoor>.001f);Indicate(4,beaconOn);
        Indicate(5,enginesOn);Indicate(6,navigationOn);
    }
}
