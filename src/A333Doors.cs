using UnityEngine;

internal sealed partial class Jet
{
    struct Entry333
    {
        internal Transform Leaf,Lever,Hinge,Link;
        internal Vector3 Pivot,Mount;
        internal float Travel;
    }
    readonly Entry333[] entries333=new Entry333[8];
    internal bool EntryOpen333
    {
        get{
            foreach(var door in entries333)if(door.Travel>.001f)return true;
            return false;
        }
    }
    internal Vector3 EntrySill333(int i)=>Skin333(Airbus333.Side(i),Airbus333.Entry(i),Airbus333.Sill(i));
    void BuildEntry333(int index)
    {
        int side=Airbus333.Side(index);
        string name=Airbus333.Doors[index];
        bool typeOne=Airbus333.Overwing(index);
        float s=Airbus333.Entry(index),sill=Airbus333.Sill(index),w=Airbus333.DoorWidth(index)*.5f,h=Airbus333.DoorHeight(index);
        Vector3 P(float along,float up,float inset)=>Skin333(side,s+along,sill+up,inset);
        Begin("A330 pressure door surround "+name,root,Vector3.zero);
        for(int edge=-1;edge<=1;edge+=2){
            int e=edge;
            Grid(SkinPaint,4,24,(u,v)=>P(e*(w+.031f*u),h*v,0),side<0);
            Grid(0x75818a,6,23,(u,v)=>P(e*w,h*v,.154f*u),side*e<0);
            Rod(0x4a5358,P(e*(w-.007f),.028f,.039f),P(e*(w-.007f),h-.029f,.046f),.012f,18);
        }
        Grid(SkinPaint,30,4,(u,v)=>P(w*(2*u-1),h+.024f*v,0),side<0);
        var sillTrim=P(0,.005f,.083f);
        CastPanel(0x869298,sillTrim,V(.203f,.049f,2*w-.025f),Quaternion.identity,.018f);
        for(int i=0;i<6;i++)
            Box(0x58626b,sillTrim+V((i-2.5f)*.026f,.026f,0),V(.008f,.007f,2*w-.059f));
        var lamp=P(w+.092f,h*.764f,-.006f);
        Rod(Al,lamp,lamp+V(.028f*side,0,0),.039f,16);
        Ball(Reading,lamp+V(.030f*side,0,0),V(.020f,.030f,.033f),19);

        var p=P(0,h*.531f,.040f);
        var leaf=Begin("A330 lift-out pressure door "+name,root,p);
        for(int face=0;face<2;face++){
            int f=face;
            Grid(f==0?SkinPaint:0xd7d8d1,32,23,(u,v)=>{
                float half=w-.007f-.043f*Mathf.Pow(Mathf.Abs(2*v-1),8.7f);
                return P(half*(2*u-1),.009f+(h-.019f)*v,f==0?-.008f:.116f);
            },(side<0)==(f==0));
        }
        for(int edge=-1;edge<=1;edge+=2){
            int e=edge;
            Grid(0x88929b,6,21,(u,v)=>P(e*(w-.013f),.029f+(h-.055f)*v,.114f*u),side*e>0);
        }
        var window=P(.046f,.737f*h,-.026f);
        Ball(0xc3c6bd,window,V(.030f,.101f,.089f),25);
        Ball(Glass,window+V(.021f*side,0,0),V(.019f,.080f,.071f),23);
        var outside=P(-w*.53f,h*.567f,-.020f);
        CastPanel(0x707a80,outside,V(.043f,.166f,.181f),Quaternion.identity,.021f);
        Rod(0xb8bec3,outside+V(.021f*side,-.053f,0),outside+V(.021f*side,.056f,0),.013f,15);
        var pack=P(0,.232f,.160f);
        CastPanel(0xd8d5cc,pack,V(typeOne?.192f:.277f,.421f,2*w-.142f),Quaternion.identity,.049f);
        Box(0x85483d,pack-V(.156f*side,-.105f,0),V(.014f,.040f,.157f));
        var handle=P(-w*.42f,.574f*h,.145f);
        var lever=Begin("A330 operating handle "+name,leaf,handle,p);
        Rod(0x9c9d93,handle,handle-V(.077f*side,0,.047f),.016f,15);
        Rod(0xc4c2b5,handle-V(.076f*side,0,.044f),handle-V(.074f*side,.022f,-.079f),.023f,17);
        var mount=P(w*.892f,h*.531f,.095f);
        var hinge=Begin("A330 door support arm "+name,root,mount);
        Rod(0x848f94,mount,mount+Vector3.forward,.039f,18);
        var link=Begin("A330 articulated door link "+name,root,mount);
        Rod(Al,mount,mount+Vector3.forward,.029f,17);
        Flush();
        hinge.gameObject.SetActive(false);link.gameObject.SetActive(false);
        entries333[index]=new Entry333{Leaf=leaf,Lever=lever,Hinge=hinge,Link=link,Pivot=p,Mount=mount};
    }

    internal void PoseEntry333(int index,float progress)
    {
        if((uint)index>=8)return;
        var door=entries333[index];
        progress=Mathf.Clamp01(progress);
        if(!door.Leaf||door.Travel==progress)return;
        int side=Airbus333.Side(index);
        float unlock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.006f,.237f,progress));
        float pivot=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.192f,.851f,progress));
        float stow=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.49f,.998f,progress));
        float small=Airbus333.Overwing(index)?.825f:1;
        door.Leaf.localPosition=door.Pivot+V(side*(-.074f*unlock+.610f*pivot-.026f*stow)*small,
            .148f*unlock,.326f*pivot+.916f*stow*small);
        door.Leaf.localRotation=Quaternion.Euler(0,side*(-18*pivot+12*stow),0);
        door.Lever.localRotation=Quaternion.Euler(side*77*unlock,0,0);
        var elbow=door.Mount+V(.289f*side*pivot,.131f*unlock,.332f*stow);
        var link=door.Leaf.localPosition+door.Leaf.localRotation*V(-side*.081f,.099f,-.245f);
        JumboAim(door.Hinge,door.Mount,elbow,true);
        JumboAim(door.Link,elbow,link,true);
        door.Hinge.gameObject.SetActive(progress>.13f);door.Link.gameObject.SetActive(progress>.13f);
        door.Travel=progress;
        entries333[index]=door;
    }
}
