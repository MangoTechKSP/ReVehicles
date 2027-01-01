using UnityEngine;

internal sealed partial class Jet
{
    static int ConsoleSide388(A388Seats.Place p)=>(p.X>0?1:-1)*(Mathf.Abs(p.X)>1?1:-1);
    static Vector3 Shade388(A388Seats.Place p)
    {
        int hand=ConsoleSide388(p);
        return V(p.X+hand*(Mathf.Abs(p.X)>1?.485f:.364f),p.Y+1.097f,p.Z+.176f);
    }
    void FirstSuite388(A388Seats.Place place)
    {
        bool window=Mathf.Abs(place.X)>1;
        int hand=ConsoleSide388(place);
        Vector3 P(float lateral,float y,float z)=>V(place.X+hand*lateral,place.Y+y,place.Z+z);
        var q=Quaternion.identity;
        const int leather=0x304054,walnut=0x755644,rim=0xa59c87,chrome=0xaeb6bc;
        float width=window?.296f:.141f,x=.296f+width*.5f;
        var foot=P(.013f,.283f,.777f);
        CastPanel(0x242933,P(.013f,.153f,.781f),V(.511f,.286f,.449f),q,.039f);
        Box(rim,P(.013f,.069f,.55f),V(.414f,.024f,.013f));
        WovenPad(0x343b4b,foot+V(0,.061f,0),Quaternion.Euler(-90,0,0),.524f,.478f,.136f,.046f,.011f);
        CastPanel(leather,P(0,.626f,.984f),V(.602f,1.246f,.094f),q,.042f);
        CastPanel(0x171d25,P(0,.902f,.932f),V(.504f,.469f,.038f),q,.017f);
        for(int k=-1;k<=1;k+=2)Rod(chrome,P(.234f,.774f,k*.009f+.917f),P(.234f,1.119f,k*.009f+.917f),.008f,9);
        CastPanel(leather,P(x,.364f,.294f),V(width,.718f,1.435f),q,.039f);
        CastPanel(walnut,P(x,.729f,.302f),V(width+.024f,.038f,1.386f),q,.015f);
        Rod(rim,P(.286f,.747f,-.335f),P(.286f,.747f,.924f),.0064f,10);
        Box(0x3a3031,P(x,.751f,.66f),V(width-.019f,.006f,.426f));
        Box(walnut,P(x,.756f,.66f),V(width-.033f,.008f,.414f));
        Rod(0xb5ada2,P(x-.029f,.762f,.537f),P(x+.029f,.762f,.537f),.005f,8);
        var pad=P(x,.754f,.006f);
        CastPanel(0x1a2029,pad,V(.122f,.017f,.233f),q,.008f);
        Rod(chrome,pad+V(0,.008f,.034f),pad+V(0,.023f,.034f),.043f,22);
        Rod(leather,pad+V(0,.023f,.034f),pad+V(0,.026f,.034f),.037f,22);
        for(int a=-1;a<=1;a++)Box(0xb8bec1,pad+V(.031f*a,.010f,-.067f),V(.023f,.005f,.026f));
        var lamp=Shade388(place);
        Rod(0x505053,lamp-Vector3.up*.352f,lamp-Vector3.up*.334f,.057f,20);
        Rod(chrome,lamp-Vector3.up*.334f,lamp,.011f,15);
        for(int a=-1;a<=1;a+=2)
            Rod(0x313a46,lamp+V(0,.073f*a-.003f,0),lamp+V(0,.073f*a+.003f,0),a>0?.061f:.080f,48);
        CastPanel(leather,P(.003f,.574f,-.366f),V(.652f,1.136f,.075f),q,.033f);
        CastPanel(leather,P(-.317f,.533f,-.21f),V(.049f,1.054f,.366f),q,.021f);
        Rod(rim,P(-.317f,1.064f,-.331f),P(-.317f,1.064f,-.049f),.009f,13);
        CastPanel(leather,P(-.311f,.424f,.815f),V(.064f,.837f,.414f),q,.026f);
        Box(0x121d2d,P(-.348f,.681f,.818f),V(.013f,.079f,.141f));
        Legend(place.Label,P(-.357f,.681f,.818f),.033f,0xe9dbbc,0,hand*90);
        if(window){
            CastPanel(leather,P(.621f,.399f,.293f),V(.058f,.792f,1.456f),q,.024f);
            Grid(0x526681,16,7,(u,v)=>P(.586f-.012f*Mathf.Sin(u*Tau*4),.798f+.458f*v,-.343f+.262f*u),hand<0);
        }
    }

    Light[] reading388;
    MeshRenderer[] shades388;
    const int Unlit388=0xb0a58d,Lit388=0x28800a1;
    void SuiteLamps388()
    {
        var silk=Paint(Lit388);
        silk.name="Pleated reading light";
        silk.color=new Color(.69f,.494f,.258f);
        silk.EnableKeyword("_EMISSION");
        silk.SetColor("_EmissionColor",new Color(.464f,.312f,.146f));
        reading388=new Light[16];shades388=new MeshRenderer[16];
        for(int i=2;i<16;i++){
            var place=A388Seats.Seat(i);
            var p=Shade388(place);
            var t=Begin("A380 reading lamp "+place.Label,seating388[0],p);
            Grid(Unlit388,96,6,(u,v)=>{
                float r=.076f-v*.018f+.0028f*Mathf.Cos(u*Tau*24);
                return p+V(r*Mathf.Cos(u*Tau),.146f*(v-.5f),r*Mathf.Sin(u*Tau));
            },true);
            Flush();
            shades388[i]=t.GetComponent<MeshRenderer>();
            var lamp=reading388[i]=t.gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;lamp.range=.93f;lamp.intensity=1.13f;
            lamp.color=new Color(1,.769f,.492f);lamp.renderMode=LightRenderMode.ForceVertex;
            lamp.enabled=false;
        }
    }
    internal bool PickReading388(int seat,Ray ray,float reach,out bool lit)
    {
        lit=false;
        if(reading388==null||seat<2||seat>=reading388.Length)return false;
        var p=Shade388(A388Seats.Seat(seat));
        if(!new Bounds(p,V(.168f,.172f,.168f)).IntersectRay(ray,out float hit)||hit<=0||hit>reach)return false;
        lit=reading388[seat].enabled;
        return true;
    }
    internal void ToggleReading388(int seat)
    {
        if(reading388==null||seat<2||seat>=reading388.Length)return;
        bool active=!reading388[seat].enabled;
        reading388[seat].enabled=active;
        shades388[seat].sharedMaterial=Paint(active?Lit388:Unlit388);
    }
}
