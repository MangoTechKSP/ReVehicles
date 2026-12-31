using UnityEngine;

internal sealed partial class Jet
{
    struct Door789
    {
        internal Transform Leaf,Handle,Arm,Brace;
        internal Vector3 Pivot,Anchor;
        internal float Travel;
    }
    readonly Door789[] doors789=new Door789[8];

    internal bool EntryOpen789
    {
        get{
            foreach(var door in doors789)if(door.Travel>.001f)return true;
            return false;
        }
    }
    internal Vector3 EntrySill789(int i)=>Skin789(Boeing789.Side(i),EntryStation787(i),Boeing789.Sill(i));
    internal Vector3 DoorPanel789(int index)=>doors789[index].Leaf.localPosition;

    void Entry789(int index)
    {
        int side=Boeing789.Side(index);
        string name=Boeing789.Doors[index];
        float station=EntryStation787(index),sill=Boeing789.Sill(index);
        const float half=Boeing789.DoorWidth*.5f,height=Boeing789.DoorHeight;
        Vector3 P(float z,float y,float inset)=>Skin789(side,station+z,sill+y,inset);
        Begin("787 entry surround "+name,root,Vector3.zero);
        for(int edge=-1;edge<=1;edge+=2){
            int hand=edge;
            Grid(SkinPaint,3,23,(u,v)=>P(hand*(half+.036f*u),height*v,0),side<0);
            Grid(0x637077,6,22,(u,v)=>P(hand*half,height*v,.142f*u),hand*side<0);
            Rod(0x4a5153,P(hand*(half-.012f),.035f,.061f),P(hand*(half-.012f),height-.03f,.059f),.015f,16);
        }
        Grid(SkinPaint,25,4,(u,v)=>P(half*(2*u-1),height+.052f*v,0),side<0);
        var tread=P(0,.014f,.083f);
        CastPanel(0x939da2,tread,V(.208f,.04f,1.036f),Quaternion.identity,.014f);
        for(int j=0;j<7;j++)Box(0x62686d,tread+V((j-3)*.027f,.021f,0),V(.009f,.005f,1.007f));
        var lamp=P(.665f,1.378f,-.003f);
        Rod(0x737e85,lamp,lamp+V(.027f*side,0,0),.039f,18);
        Ball(Reading,lamp+V(.026f*side,0,0),V(.027f,.034f,.036f),18);

        var pivot=P(0,height*.515f,.048f);
        var leaf=Begin("787 translating door "+name,root,pivot);
        for(int j=0;j<2;j++){
            int face=j;
            Grid(face==0?SkinPaint:0xd4d3ce,20,26,(u,v)=>{
                float width=half-.009f-.031f*Mathf.Pow(Mathf.Abs(2*v-1),11);
                return P(width*(2*u-1),.013f+(height-.026f)*v,face==0?-.008f:.103f);
            },side>0==(face==1));
        }
        for(int edge=-1;edge<=1;edge+=2){
            int hand=edge;
            Grid(0x828c91,5,21,(u,v)=>P(hand*(half-.014f),.021f+(height-.042f)*v,.118f*u),side*edge>0);
        }
        var pane=P(.019f,1.339f,-.025f);
        Ball(Al,pane,V(.035f,.094f,.091f),22);
        Ball(Glass,pane+V(.020f*side,0,0),V(.028f,.070f,.068f),21);
        var outside=P(-.253f,1.061f,-.017f);
        CastPanel(0x7a858b,outside,V(.034f,.185f,.167f),Quaternion.identity,.015f);
        Rod(Al,outside+V(.015f*side,-.062f,0),outside+V(.015f*side,.054f,0),.016f,13);
        var cover=P(0,.253f,.174f);
        float pack=DualSlide789(index)?.867f:.731f;
        CastPanel(0xd4d4cc,cover,V(.242f,.435f,pack),Quaternion.identity,.058f);
        Box(0x996b44,cover+V(-side*.126f,.089f,0),V(.011f,.048f,.241f));
        var handle=P(-.196f,1.045f,.133f);
        var lever=Begin("787 entry lever "+name,leaf,handle,pivot);
        Rod(0x8f9698,handle,handle-V(.091f*side,.018f,0),.024f,14);
        CastPanel(0x9d4e3a,handle-V(.091f*side,.012f,0),V(.038f,.053f,.173f),Quaternion.identity,.017f);
        var anchor=P(-.467f,.984f,.104f);
        var arm=Begin("787 door crank "+name,root,anchor);
        Rod(Al,anchor,anchor+Vector3.right,.045f,21);
        var brace=Begin("787 door link "+name,root,anchor);
        Rod(0x8a969e,anchor,anchor+Vector3.right,.032f,18);
        Flush();
        arm.gameObject.SetActive(false);
        brace.gameObject.SetActive(false);
        doors789[index]=new Door789{Leaf=leaf,Handle=lever,Arm=arm,Brace=brace,Pivot=pivot,Anchor=anchor};
    }

    internal static bool DualSlide789(int index)=>index==1||index==3||index==4||index==6;

    internal void PoseEntry789(int index,float travel)
    {
        if((uint)index>=8)return;
        var door=doors789[index];
        travel=Mathf.Clamp01(travel);
        if(!door.Leaf||door.Travel==travel)return;
        int side=Boeing789.Side(index);
        float rise=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.24f,travel));
        float swing=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.70f,travel));
        float translate=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.34f,1,travel));
        door.Leaf.localPosition=door.Pivot+V(side*(-.071f*rise+.56f*swing-.045f*translate),
            .117f*rise,.268f*swing+.966f*translate);
        door.Leaf.localRotation=Quaternion.Euler(0,-side*(12*swing-6*translate),0);
        door.Handle.localRotation=Quaternion.Euler(72*rise*side,0,0);
        Vector3 joint=door.Anchor+V(side*.278f*swing,.089f*rise,.515f*translate);
        var eye=door.Leaf.localPosition+V(-.051f*side,.072f,.350f);
        JumboAim(door.Arm,door.Anchor,joint,true);
        JumboAim(door.Brace,joint,eye,true);
        door.Arm.gameObject.SetActive(travel>.16f);door.Brace.gameObject.SetActive(travel>.16f);
        door.Travel=travel;
        doors789[index]=door;
    }
}
