using UnityEngine;

internal sealed partial class Jet
{
    const int TaxiLens=0xc0c7cd,LandingLens=0xbec7cc,BeaconLens=0xee3434,
        RedLens=0xe63535,GreenLens=0x2feb94,WingStrobe=0xd6dde5;
    readonly Light[] approach=new Light[3];
    bool landingOn,taxiOn,beaconOn,navigationOn,beaconFlash,litGear;
    float blink;
    bool wingFlash;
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
        if(ceo||a319n||plainNg||vintage){
            // Paired white flashes on the wingtip, independent of landing lamps.
            bool pulse=navigationOn&&(blink<.059f||(blink>.152f&&blink<.211f));
            if(wingFlash!=pulse){wingFlash=pulse;Luminous(WingStrobe,pulse,3.1f);}
        }
        if(a318||a319n)A318TailLights();
        if(!cabin||!cabin.gameObject.activeInHierarchy)return;
        Indicate(0,landingOn);Indicate(1,lampsOn);Indicate(2,taxiOn);
        Indicate(3,indicatedDoor>.001f);Indicate(4,beaconOn);
        Indicate(5,enginesOn);Indicate(6,navigationOn);
    }
}