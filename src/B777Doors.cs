using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] doorUpper77w=new Transform[10],doorLower77w=new Transform[10];
    readonly Vector3[] doorPivot77w=new Vector3[10];
    internal Vector3 DoorPanel77w(int index)=>entry77w[index].localPosition;
    internal Vector3 EntrySill77w(int index)=>BodySkin777(ExitSide777(index),ExitStation777(index),ExitSill777(index));

    const float DoorLink777=.592f;
    static Vector3 DoorPin77w(int side)=>V(-side*.107f,.021f,-.071f);
    void Door77w(int index)
    {
        int side=ExitSide777(index);
        float station=ExitStation777(index),sill=ExitSill777(index);
        const float half=Boeing777.DoorWidth*.5f,height=Boeing777.DoorHeight;
        string name=(short777?Boeing772.Doors:Boeing777.Doors)[index];
        Vector3 Point(float travel,float y,float depth)=>BodySkin777(side,station+travel,sill+y,depth);
        Begin("777 double seal "+name,root,Vector3.zero);
        foreach(int edge in new[]{-1,1}){
            Grid(SkinPaint,3,21,(u,v)=>Point(edge*(half+.037f*u),height*v,0),side<0);
            Grid(0x77818a,6,19,(u,v)=>Point(edge*half,height*v,.15f*u),edge*side<0);
            Rod(0x303640,Point(edge*(half-.005f),.035f,.028f),Point(edge*(half-.005f),height-.036f,.026f),.013f,13);
            var hinge=Point(edge*(half-.101f),1.045f,.139f);
            CastPanel(0x87939d,hinge,V(.141f,.424f,.195f),Quaternion.identity,.025f);
            for(int i=0;i<4;i++){
                var p=hinge+V(-side*.071f,(i-1.5f)*.081f,.057f*edge);
                Rod(Al,p,p+V(-side*.014f,0,0),.0105f,9);
            }
        }
        Grid(SkinPaint,24,3,(u,v)=>Point(half*(2*u-1),height+.062f*v,0),side<0);
        var tread=Point(0,.014f,.074f);
        Box(Al,tread,V(.205f,.032f,2*half-.015f));
        for(int i=0;i<6;i++)Box(0x626b71,tread+V((i-2.5f)*.027f,.018f,0),V(.006f,.006f,2*half-.047f));
        var esc=Point(0,height+.056f,.176f);
        CastPanel(0xb8bebd,esc,V(.084f,.063f,.473f),Quaternion.identity,.015f);
        Box(Reading,esc+V(-side*.045f,-.009f,0),V(.011f,.029f,.413f));
        Legend("EXIT",esc+V(-side*.053f,0,0),.039f,0xf3f1e9,0,side*90);
        var exitBeam=Point(.676f,1.397f,-.018f);
        Rod(Al,exitBeam,exitBeam+V(side*.033f,-.025f,0),.031f,15);
        Ball(Reading,exitBeam+V(side*.034f,-.021f,0),V(.023f,.026f,.029f),14);

        var pivot=shut77w[index]=Point(0,height*.534f,.023f);
        var leaf=entry77w[index]=Begin("777 translating plug "+name,root,pivot);
        for(int inner=0;inner<=1;inner++){
            int face=inner;
            Grid(face==0?SkinPaint:0xd2d5d4,20,25,(u,v)=>{
                float w=half-.01f-.027f*Mathf.Pow(Mathf.Abs(2*v-1),12);
                return Point(w*(2*u-1),.014f+(height-.024f)*v,face==0?-.008f:.093f);
            },side>0==(face!=0));
        }
        foreach(int edge in new[]{-1,1})
            Grid(0x818c93,3,18,(u,v)=>Point(edge*(half-.010f),.025f+(height-.049f)*v,.095f*u),side*edge>0);
        var glass=Point(-.008f,1.297f,-.015f);
        Ball(Al,glass,V(.029f,.116f,.108f),24);
        Ball(Glass,glass+V(side*.017f,0,0),V(.019f,.089f,.081f),24);
        var outerHandle=Point(-.247f,1.065f,-.016f);
        CastPanel(0x7a848a,outerHandle,V(.031f,.191f,.149f),Quaternion.identity,.012f);
        Rod(Al,outerHandle+V(side*.016f,-.061f,0),outerHandle+V(side*.016f,.062f,0),.015f,13);
        var pack=Point(0,.279f,.177f);
        if(!WingExit777(index)){
            CastPanel(0xc3c9ca,pack,V(.273f,.460f,.881f),Quaternion.identity,.058f);
            Box(0xa88242,pack+V(-side*.138f,.107f,.22f),V(.009f,.044f,.205f));
            for(int s=-1;s<=1;s+=2)
                Rod(0x656e74,pack+V(-side*.091f,-.08f,s*.205f),pack+V(-side*.125f,.081f,s*.213f),.017f,12);
        }else CastPanel(0xcbd0cb,pack,V(.138f,.271f,.753f),Quaternion.identity,.022f);
        var handle=Point(-.144f,1.093f,.138f);
        grip77w[index]=Begin("777 door release "+name,leaf,handle,pivot);
        Rod(0x849197,handle,handle-V(side*.063f,.011f,0),.025f,14);
        CastPanel(0x943c31,handle-V(side*.067f,.007f,0),V(.041f,.074f,.199f),Quaternion.identity,.019f);

        var socket=pivot+DoorPin77w(side);
        CastPanel(0x737c7e,socket+V(side*.038f,0,0),V(.093f,.294f,.14f),Quaternion.identity,.021f);
        Rod(Steel,socket-Vector3.up*.147f,socket+Vector3.up*.147f,.039f,20);
        var anchor=doorPivot77w[index]=Point(-.39f,1.022f,.069f);
        var link=link77w[index]=Begin("777 plug crank "+name,root,anchor);
        var end=anchor+Vector3.forward*DoorLink777;
        Rod(Al,anchor,end,.045f,18);
        Rod(0x71828a,anchor+V(.049f,0,.045f),end+V(.049f,0,-.045f),.023f,15);
        Rod(Steel,end-Vector3.right*.123f,end+Vector3.right*.123f,.031f,20);
        for(int k=-1;k<=1;k+=2){
            var arm=Begin(k>0?"777 upper carrier "+name:"777 lower carrier "+name,root,anchor);
            if(k>0)doorUpper77w[index]=arm;else doorLower77w[index]=arm;
            Rod(k>0?0x64727a:0x677880,anchor,end,.029f,16);
            foreach(var joint in new[]{anchor,end})
                Rod(Al,joint-Vector3.up*.031f,joint+Vector3.up*.031f,.043f,20);
        }
        Flush();
        link.gameObject.SetActive(false);
        doorUpper77w[index].gameObject.SetActive(false);doorLower77w[index].gameObject.SetActive(false);
    }

    internal void PoseEntry77w(int index,float travel)
    {
        if((uint)index>=10||!entry77w[index])return;
        travel=Mathf.Clamp01(travel);
        if(entryTravel77w[index]==travel)return;
        entryTravel77w[index]=travel;
        int side=ExitSide777(index);
        float unlatch=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.24f,travel));
        float swing=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.23f,.70f,travel));
        float forward=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.46f,1,travel));
        var leaf=entry77w[index];
        leaf.localPosition=shut77w[index]+V(side*(-.075f*unlatch+.52f*swing-.075f*forward),
            .138f*unlatch,.25f*swing+1.079f*forward);
        leaf.localRotation=Quaternion.Euler(0,-side*(9*swing-4*forward),0);
        grip77w[index].localRotation=Quaternion.Euler(side*72*unlatch,0,0);
        var anchor=doorPivot77w[index];
        var pin=leaf.localPosition+leaf.localRotation*DoorPin77w(side);
        var span=pin-anchor;
        var flat=V(span.x,0,span.z);
        // Both arms have a fixed length. The first swings horizontally,
        // the parallel pair at the knuckle absorbs the rise of the plug.
        float along=span.sqrMagnitude/(2*Mathf.Max(.0001f,flat.magnitude));
        float offset=Mathf.Sqrt(Mathf.Max(0,DoorLink777*DoorLink777-along*along));
        var joint=anchor+flat.normalized*along+Vector3.Cross(Vector3.up,flat).normalized*(side*offset);
        var gap=Vector3.up*.092f;
        JumboAim(link77w[index],anchor,joint,false,Vector3.up);
        JumboAim(doorUpper77w[index],joint+gap,pin+gap,false);
        JumboAim(doorLower77w[index],joint-gap,pin-gap,false);
        link77w[index].gameObject.SetActive(travel>.20f);
        doorUpper77w[index].gameObject.SetActive(travel>.20f);
        doorLower77w[index].gameObject.SetActive(travel>.20f);
    }
}
