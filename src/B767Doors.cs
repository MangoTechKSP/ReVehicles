using UnityEngine;

internal sealed partial class Jet
{
    internal bool EntryOpen763=>System.Array.Exists(entry763,t=>t>.001f);

    void Door763(int index)
    {
        int side=ExitSide763(index);
        float station=ExitStation763(index),height=ExitHeight763(index);
        float sill=Boeing767.Sill(index),half=Boeing767.DoorWidth(index)*.5f;
        bool hatch=index>=4;
        Vector3 P(float z,float y,float inside)=>Skin763(side,station+z,sill+y,inside);
        Begin("767 sealed door frame "+JetModel.EntryNames(type)[index],root,Vector3.zero);
        for(int e=-1;e<=1;e+=2){
            int sign=e;
            Grid(SkinPaint,5,24,(u,v)=>P(sign*(half+.043f*u),v*(height+.065f),0),side<0);
            Grid(0x85898b,7,24,(u,v)=>P(sign*half,v*height,.098f*u),side*e>0);
            if(!hatch){
                Rod(0x6b7176,P(sign*(half-.018f),.154f,.129f),P(sign*(half-.018f),height-.058f,.13f),.018f,13);
                Rod(Al,P(sign*(half-.017f),height-.053f,.13f),P(sign*(half-.017f),height+.24f,.234f),.017f,12);
            }
        }
        Grid(SkinPaint,24,4,(u,v)=>P((2*u-1)*half,height+.065f*v,0),side<0);
        Grid(0x53626e,24,3,(u,v)=>P((2*u-1)*half,.018f*v,.026f),side<0);
        var sillPlate=P(0,.012f,.066f);
        Box(Al,sillPlate,V(.178f,.026f,2*half-.024f));
        for(int i=0;i<5;i++)
            Box(0x6a7278,sillPlate+V((i-2)*.029f,.015f,0),V(.007f,.006f,2*half-.063f));
        if(!hatch){
            var lamp=P(0,height+.045f,.116f);
            Box(Reading,lamp,V(.055f,.041f,.411f));
            Legend("EXIT",lamp+V(-side*.03f,0,0),.039f,0xdde3db,0,side*90);
            Box(0x8e999f,P(0,height-.145f,.105f),V(.075f,.103f,2*half-.055f));
        }

        var pivot=closed763[index]=P(0,height*.50f,.023f);
        var leaf=exits763[index]=Begin("767 "+(hatch?"escape hatch ":"overhead door ")+JetModel.EntryNames(type)[index],root,pivot);
        for(int i=0;i<2;i++){
            int shell=i;
            Grid(i==0?SkinPaint:0xdcdedb,20,24,(u,v)=>{
                float w=half-.008f-.031f*Mathf.Pow(Mathf.Abs(2*v-1),10);
                return P((2*u-1)*w,Mathf.Lerp(.007f,height-.008f,v),shell==0?-.004f:.077f);
            },side>0==(i==1));
            for(int j=-1;j<=1;j+=2){
                int k=j;
                Grid(0x838c90,2,19,(u,v)=>P(k*(half-.013f),Mathf.Lerp(.02f,height-.022f,v),.077f*u),side*k>0);
            }
        }
        var glass=P(.009f,(hatch?.57f:.59f)*height,-.011f);
        Ball(Al,glass,V(.021f,.102f,.104f),24);
        Ball(Glass,glass+V(side*.012f,0,0),V(.016f,.081f,.083f),24);
        var latch=P(-half*.53f,hatch?.742f:.797f,-.018f);
        Box(0x6b7276,latch,V(.018f,.23f,.122f));
        Box(Al,latch+V(side*.013f,0,0),V(.011f,.194f,.041f));
        if(!hatch){
            var pack=P(0,.237f,.154f);
            CastPanel(0xbfc5c7,pack,V(.257f,.395f,2*half-.148f),Quaternion.identity,.039f);
            Box(0xc8a148,pack+V(-side*.131f,.065f,.203f),V(.008f,.049f,.142f));
            for(int s=-1;s<=1;s+=2)
                Rod(0x63717d,pack+V(-side*.121f,-.106f,s*.164f),pack+V(-side*.137f,.126f,s*.158f),.015f,10);
        }
        var grip=P(0,hatch?.73f:1.127f,.117f);
        handles763[index]=Begin("767 internal release "+JetModel.EntryNames(type)[index],leaf,grip,pivot);
        Rod(Steel,grip,grip-V(side*.082f,0,0),.025f,12);
        Box(0x8b3e35,grip-V(side*.079f,0,0),V(.036f,.089f,.268f));
        Flush();
    }

    internal void PoseEntry763(int index,float travel)
    {
        if((uint)index>=(uint)ExitCount763||!exits763[index])return;
        travel=Mathf.Clamp01(travel);
        entry763[index]=travel;
        int side=ExitSide763(index);
        float unlock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.185f,travel));
        float slide=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,1,travel));
        if(index>=4){
            exits763[index].localPosition=closed763[index]+V(-side*.54f*unlock,.082f*unlock-.84f*slide,.41f*slide);
            exits763[index].localRotation=Quaternion.Euler(56*slide,side*103*slide,side*16*slide);
        }else{
            // The main plugs travel overhead along the inner fuselage.
            float curve=slide*slide;
            exits763[index].localPosition=closed763[index]+V(-side*(.164f*unlock+1.12f*slide+.245f*curve),1.52f*slide,0);
            exits763[index].localRotation=Quaternion.Euler(0,0,side*82*slide);
        }
        handles763[index].localRotation=Quaternion.Euler(side*71*unlock,0,0);
    }
}
