using UnityEngine;

internal sealed partial class Jet
{
    Transform legHandleC;
    readonly Material[] gearLightsC=new Material[3];
    internal bool GearUpC,GearNeutralC;
    internal float GearLampTestC;
    void GearPanelC(Transform deck,Vector3 hub)
    {
        Vector3 P(float x,float y,float d)=>hub+V(x,y,-d);
        Begin("Concorde gear selector track",deck,Vector3.zero);
        CastPanel(PlateOlympic,hub,V(.106f,.226f,.027f),Quaternion.identity,.007f);
        CastPanel(DeckShadeC,P(-.004f,.004f,.016f),V(.036f,.132f,.009f),Quaternion.identity,.004f);
        for(int s=-1;s<=1;s+=2){
            Box(EdgeOlympic,P(-.004f+s*.019f,.004f,.021f),V(.002f,.128f,.002f));
            Legend(s>0?"UP":"DOWN",P(-.005f,s>0?.076f:-.095f,.014f),.010f,ScaleC);
        }
        Legend("L GEAR",P(0,.096f,.014f),.013f,ScaleC);
        var neutral=P(.035f,.004f,.022f);
        Rod(FaceC,neutral+V(0,0,.009f),neutral-V(0,0,.006f),.012f,22);
        Legend("N",neutral-V(0,0,.0066f),.012f,ScaleC);
        Hot(Command.NeutralC,"Gear neutral | Stop / resume",neutral,V(.028f,.037f,.024f));
        var guard=P(-.036f,-.054f,.026f);
        CastPanel(GuardC,guard,V(.013f,.057f,.042f),Quaternion.identity,.004f);
        for(int n=-2;n<=2;n++)Box(0x923d38,guard+V(0,.009f*n,-.021f),V(.009f,.0016f,.001f));
        for(int n=-1;n<=1;n+=2)foreach(int t in new[]{1,-1}){
            var corner=P(.042f*n,.102f*t,.014f);
            Rod(SatinC,corner,corner-V(0,0,.002f),.004f,14);
            Box(FaceC,corner-V(0,0,.0025f),V(.0055f,.0009f,.001f));
        }
        var panel=P(0,.168f,.003f);
        CastPanel(PlateOlympic,panel,V(.145f,.092f,.028f),Quaternion.identity,.007f);
        string[] id={"L","N","R","T"};
        int[] lens={0x13451d0d,0x143a1111,0x150a2319};
        for(int i=0;i<3;i++){
            var mat=gearLightsC[i]=Paint(lens[i]);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",Color.black);
        }
        for(int i=0;i<4;i++){
            var p=panel+V((i-1.5f)*.026f-.005f,-.004f,-.017f);
            CastPanel(FaceC,p,V(.025f,.067f,.007f),Quaternion.identity,.003f);
            var warn=p+V(0,.008f,-.004f);
            CastPanel(lens[1],warn,V(.018f,.015f,.004f),Quaternion.identity,.002f);
            Legend(id[i],warn-V(0,0,.0025f),.010f,ScaleC);
            var arrow=p+V(0,-.015f,-.004f);
            Box(lens[2],arrow,V(.009f,.017f,.003f));
            Panel(lens[2],arrow+V(-.010f,-.007f,-.0015f),arrow+V(.010f,-.007f,-.0015f),
                arrow+V(.0004f,-.017f,-.0015f),arrow+V(-.0004f,-.017f,-.0015f));
        }
        for(int i=-1;i<=1;i++){
            var door=panel+V(i*.029f-.005f,.026f,-.021f);
            CastPanel(lens[0],door,V(.024f,.015f,.005f),Quaternion.identity,.002f);
        }
        var test=panel+V(.057f,-.002f,-.022f);
        Rod(Bakelite,test+V(0,0,.008f),test-V(0,0,.003f),.010f,20);
        Rod(Knob,test-V(0,0,.003f),test-V(0,0,.010f),.007f,16);
        Legend("TEST",test+V(0,-.019f,.006f),.007f,ScaleC);
        Hot(Command.GearTestC,"Gear annunciators | Lamp test",test,V(.026f,.032f,.025f));
        var pivot=P(-.004f,.004f,.018f);
        legHandleC=Begin("Concorde landing gear selector and wheel",deck,pivot);
        var axle=pivot-V(0,0,.083f);
        CastPanel(Chrome,pivot-V(0,0,.042f),V(.012f,.014f,.085f),Quaternion.identity,.004f);
        Rod(Al,axle-V(.026f,0,0),axle+V(.026f,0,0),.009f,20);
        for(int side=-1;side<=1;side+=2){
            var wheel=axle+V(.015f*side,0,0);
            Rod(FaceC,wheel-V(.009f,0,0),wheel+V(.009f,0,0),.021f,28);
            Rod(SatinC,wheel+V(.009f*side,0,0),wheel+V(.010f*side,0,0),.012f,24);
            for(int j=-1;j<2;j++){
                var rib=wheel+V(.0057f*j,0,0);
                Rod(0x191b1c,rib-V(.0018f,0,0),rib+V(.0018f,0,0),.022f,30);
            }
        }
        Hot(Command.Gear,"Landing gear",axle,V(.056f,.054f,.055f),legHandleC);
    }

    void MoveGearPanelC(float travel,float dt)
    {
        float step=Application.isPlaying?dt*320:360;
        var position=Quaternion.Euler(GearNeutralC?0:Mathf.Lerp(37,-37,GearLeverPosition(GearUpC?0:1)),0,0);
        legHandleC.localRotation=Quaternion.RotateTowards(legHandleC.localRotation,position,step);
        bool test=Time.unscaledTime<GearLampTestC;
        bool power=ServicesC==null||ServicesC.Essential;
        bool transit=travel>.005f&&travel<.995f;
        bool red=transit||(!GearNeutralC&&(GearUpC?travel>.005f:travel<.995f));
        gearLightsC[0].SetColor("_EmissionColor",power&&(transit||test)?new Color(.86f,.32f,.03f):Color.black);
        gearLightsC[1].SetColor("_EmissionColor",power&&(red||test)?new Color(.91f,.045f,.012f):Color.black);
        gearLightsC[2].SetColor("_EmissionColor",power&&(travel>=.995f||test)?new Color(.012f,.39f,.12f):Color.black);
    }
}
