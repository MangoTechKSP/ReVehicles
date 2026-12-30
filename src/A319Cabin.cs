using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    void A319Cabin()
    {
        const float front=16.54f,end=-6.105f;
        Box(0x394a5a,V(0,-.505f,(front+end)/2),V(3.66f,.05f,front-end));
        Box(0x273642,V(0,-.477f,5.69f),V(.574f,.006f,21.26f));
        AirbusDeckRamp();
        for(int s=-1;s<=1;s+=2){
            Box(0x394a5a,V(1.027f*s,-.505f,16.97f),V(1.27f,.05f,.86f));
            Box(0xb9c8b5,V(.273f*s,-.47f,5.69f),V(.011f,.005f,21.26f));
            Box(0x957e5b,V(.251f*s,-.472f,5.69f),V(.005f,.003f,21.26f));
        }
        CeoCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<A319Seats.Rows;row++){
                int count=A319Seats.Columns(row,s);
                if(count==0)continue;
                bool first=row<2,pair=row==A319Seats.ShortRow;
                float pitch=first?.722f:.5f,z=A319Seats.Row(row);
                Box(Steel,V((pair?1.304f:1.06f)*s,-.141f,z),
                    V(pair?.868f:first?1.303f:1.364f,.054f,.085f));
                for(int n=0;n<count;n++){
                    int id=A319Seats.First(row)+(pair?n:2*n+(s>0?1:0));
                    A319Seats.Seat(id,out float x,out float station);
                    Armrest(x-s*pitch*.5f,station,first,n==0,false);
                    CabinSeat(x,station,first?.575f:.449f,first);
                    if(n==count-1)Armrest(x+s*pitch*.5f,station,first,false,true);
                    if(first)AcfBusinessTrim(x,station);
                }
            }
        }
        Begin("A319 entry and service areas",cabin,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            CeoBulkheads(s);
            AcfExitFittings(s,A319Seats.Exit,false);
        }
        // The third lavatory is across the rear vestibule from the
        // second. This leaves two starboard seats just ahead of the door.
        Galley(1,A319Seats.FrontGalley,1);
        Galley(-1,A319Seats.RearGalley,1);
        AcfWashroom(-1,16.787f,17.39f,1);
        AcfWashroom(-1,A319Seats.RearPartition,A319Seats.RearLav,2);
        AcfWashroom(-1,-6.092f,-5.363f,3);
        CeoJumpseat(-.625f,16.787f);
        CeoJumpseat(-1.096f,16.787f);
        Box(0xdbe1e6,V(0,1.534f,17.229f),V(1.27f,.186f,.04f));
        Legend("FLIGHT DECK",V(0,1.515f,17.206f),.043f,Dark);
        const float wall=A319Seats.RearPartition;
        Box(0xdeddd5,V(1.029f,.197f,wall),V(1.355f,1.354f,.04f));
        Box(0xdeddd5,V(.785f,1.141f,wall),V(.867f,.534f,.04f));
        Box(0x375669,V(.361f,.462f,wall),V(.026f,1.876f,.049f));
        CeoJumpseat(.606f,wall-.021f);
        // Folded single jumpseat with interphone, PA selector and call lights.
        Box(Marker,V(1.075f,.584f,wall-.045f),V(.173f,.423f,.054f));
        Box(0x364860,V(1.075f,.619f,wall-.084f),V(.065f,.208f,.047f));
        for(int j=-1;j<=1;j+=2)Box(Dark,V(1.075f,.619f+j*.106f,wall-.112f),V(.088f,.057f,.057f));
        for(int j=0;j<4;j++)Box(j==0?Annun:Al,V(1.017f+.038f*j,.421f,wall-.082f),V(.025f,.023f,.014f));
        Legend("CABIN",V(1.075f,.768f,wall-.075f),.024f);
        // Close the centre of the aft pressure liner between the two modules.
        Box(0xdeddd5,V(0,.483f,-5.962f),V(.764f,1.926f,.05f));
        Box(0xdeddd5,V(0,1.552f,-5.962f),V(1.25f,.212f,.05f));
        Box(Marker,V(0,.723f,-5.931f),V(.548f,.126f,.018f));
        Legend("CREW ONLY",V(0,.723f,-5.919f),.047f,Letter,0,180);
        BuildCabinShades();
        A320FlightDeck();
    }

    void A319Signs()
    {
        float exit=a318?A318Seats.Exit:A319Seats.Exit;
        float rear=a318?A318Seats.RearPartition:A319Seats.RearPartition;
        foreach(float z in new[]{A319Seats.FrontPartition,exit,rear}){
            Box(0xd6d7d4,V(0,1.666f,z),V(.31f,.157f,.035f));
            ExitSign(z==rear?-1:1,z);
        }
        Box(0xfff4cd,V(0,1.529f,exit+.026f),V(.394f,.109f,.008f));
        Legend("EXIT",V(0,1.529f,exit+.031f),.068f,0xa72824,0,180);
    }

    // One dynamic mesh for all shades. The static airframe meshes discard
    // their CPU buffers, so this mesh keeps its own compact vertex array.
    struct CabinShade
    {
        internal float z,position;
        internal int side;
        internal bool closed;
    }
    const int ShadeBands=8, ShadeStride=2*(ShadeBands+1)+8;
    float ShadeRadiusX=>(six||vintage||er)?1.762f:1.857f;
    float ShadeRadiusY=>(six||vintage||er)?1.822f:1.952f;
    Mesh shadeMesh;
    CabinShade[] shades;
    Vector3[] shadePoints;
    bool shadesMoving;
    internal int ShadeCount=>shades==null?0:shades.Length;
    internal float ShadePosition(int index)=>index>=0&&index<ShadeCount?shades[index].position:0;

    void BuildCabinShades()
    {
        var locations=new List<CabinShade>();
        for(int s=-1;s<=1;s+=2)foreach(float z in xlr?AcfWindows(true):original?OriginalWindows():six?SixWindows():clSeries?ClWindows():classic?ClassicWindows():er?ErWindows():a318?A318Windows():A319Windows()){
            if(xlr){
                if(z==AcfExitFront||z==AcfExitAft||z>15.13f||z< -13.62f)continue;
            }else if(original){
                if(Mathf.Abs(z-OriginalSeats.Exit)<.01f)continue;
            }else if(six){
                if(Mathf.Abs(z-SixSeats.Exit)<.01f)continue;
            }else if(cl500){
                if(Mathf.Abs(z-FiveSeats.Exit)<.01f)continue;
            }else if(cl400){
                if(Mathf.Abs(z-FourSeats.ForwardExit)<.01f||Mathf.Abs(z-FourSeats.AftExit)<.01f)continue;
            }else if(cl300){
                if(Mathf.Abs(z-SevenSeats.Exit)<.01f)continue;
            }else if(classic){
                if(z==ClassicSeats.ForwardExit||z==ClassicSeats.AftExit||z<ClassicSeats.RearLav+.14f)continue;
            }else if(er){
                if(Mathf.Abs(z-ErSeats.ForwardExit)<.01f||Mathf.Abs(z-ErSeats.AftExit)<.01f||
                   Mathf.Abs(z-ErSeats.MidExit)<.01f||z<ErSeats.RearLav+.14f||
                   z>(s<0?ErSeats.FrontLav-.14f:ErSeats.FrontGalley-.63f))continue;
            }else if(Mathf.Abs(z-(a318?A318Seats.Exit:A319Seats.Exit))<.01f||a319n&&Mathf.Abs(z-Neo19Seats.ForwardExit)<.01f)continue;
            locations.Add(new CabinShade{side=s,z=z});
        }
        shades=locations.ToArray();
        shadePoints=new Vector3[ShadeCount*ShadeStride];
        var fabric=new List<int>();
        var grip=new List<int>();
        for(int i=0;i<ShadeCount;i++){
            int start=i*ShadeStride;
            void Strip(List<int> f,int a){
                int b=a+1,c=a+2,d=a+3;
                if(shades[i].side<0){b=a+2;c=a+1;}
                f.Add(a);f.Add(b);f.Add(d);f.Add(a);f.Add(d);f.Add(c);
            }
            for(int k=0;k<ShadeBands;k++)Strip(fabric,start+2*k);
            Strip(grip,start+ShadeStride-8);
            Strip(fabric,start+ShadeStride-4);
            ShapeShade(i);
        }
        var holder=new GameObject(xlr?"A321 XLR sliding shades":a319n?"A319neo sliding shades":a318?"A318 sliding shades":original?"737-200 sliding shades":six?"737-600 sliding shades":clSeries?ClName+" sliding shades":classic?"A321 classic sliding shades":er?"737-900ER sliding shades":"A319 sliding shades").transform;
        holder.SetParent(cabin,false);
        shadeMesh=new Mesh{name=xlr?"A321 XLR window shades":a319n?"A319neo window shades":a318?"A318 window shades":original?"737-200 window shades":six?"737-600 window shades":clSeries?ClName+" window shades":classic?"A321 classic window shades":er?"737-900ER window shades":"A319 window shades"};
        shadeMesh.MarkDynamic();
        shadeMesh.vertices=shadePoints;
        shadeMesh.subMeshCount=2;
        shadeMesh.SetTriangles(fabric,0,false);
        shadeMesh.SetTriangles(grip,1,false);
        shadeMesh.RecalculateNormals();
        shadeMesh.bounds=xlr?new Bounds(V(0,.515f,.7f),V(3.95f,.55f,29.6f)):a318?new Bounds(V(0,.515f,7),V(3.95f,.55f,16.25f)):original?new Bounds(V(0,.46f,6.8f),V(3.8f,.55f,16.7f)):six?new Bounds(V(0,.46f,7),V(3.8f,.55f,16.5f)):cl500?new Bounds(V(0,.46f,7),V(3.8f,.55f,15.5f)):cl400?new Bounds(V(0,.46f,4),V(3.8f,.55f,22f)):cl300?new Bounds(V(0,.46f,6),V(3.8f,.55f,19f)):classic?new Bounds(V(0,.515f,1),V(3.95f,.55f,30f)):er?new Bounds(V(0,.46f,1.5f),V(3.8f,.55f,28f)):new Bounds(V(0,.515f,5.7f),V(3.95f,.55f,20.5f));
        holder.gameObject.AddComponent<MeshFilter>().sharedMesh=shadeMesh;
        holder.gameObject.AddComponent<MeshRenderer>().sharedMaterials=new[]{Paint(original?0xe6ddc4:cl300?0xe3ded0:0xeae7de),Paint(original?0x865d43:cl300?0x8b8071:0x6a737e)};
    }
    void ShapeShade(int i)
    {
        var sheet=shades[i];
        int n=i*ShadeStride;
        float edge=Mathf.Lerp(.334f,.163f,Mathf.SmoothStep(0,1,sheet.position));
        // Match the stock-in-this-project superelliptical window reveal.
        // The moving lower rail stays tangent to the curved fuselage liner.
        void Pair(float a,float width,float lift){
            float x=sheet.side*(ShadeRadiusX-lift)*Mathf.Cos(a),y=(ShadeRadiusY-lift)*Mathf.Sin(a);
            shadePoints[n++]=V(x,y,sheet.z-width);
            shadePoints[n++]=V(x,y,sheet.z+width);
        }
        for(int j=0;j<=ShadeBands;j++){
            float a=Mathf.Lerp(edge,.347f,j/(float)ShadeBands);
            float t=Mathf.Abs((a-.255f)/.097f);
            Pair(a,.1305f*Mathf.Pow(1-Mathf.Pow(t,2/.72f),.36f),0);
        }
        Pair(edge,.054f,.006f);
        Pair(edge+.011f,.054f,.006f);
        Pair(edge+.002f,.042f,.013f);
        Pair(edge+.006f,.042f,.016f);
    }
    internal void ToggleShade(int index)
    {
        if(index<0||index>=ShadeCount)return;
        shades[index].closed=!shades[index].closed;
        shadesMoving=true;
    }
    internal void StepShades(float dt)
    {
        if(!shadesMoving||!shadeMesh||!(dt>0))return;
        shadesMoving=false;
        for(int i=0;i<ShadeCount;i++){
            float target=shades[i].closed?1:0;
            if(shades[i].position==target)continue;
            float value=Mathf.MoveTowards(shades[i].position,target,dt/.42f);
            shades[i].position=value;
            shadesMoving|=value!=target;
            ShapeShade(i);
        }
        shadeMesh.vertices=shadePoints;
        shadeMesh.RecalculateNormals();
    }
    internal bool FindShade(Ray localRay,float maxDistance,out int index,out float distance)
    {
        index=-1;
        distance=maxDistance;
        if(ShadeCount==0)return false;
        // Intersect the inside of the elliptical liner, then reject the
        // gap between adjacent windows and the rounded corners of the rim.
        var p=localRay.origin;
        var d=localRay.direction.normalized;
        float x=p.x/ShadeRadiusX,y=p.y/ShadeRadiusY,u=d.x/ShadeRadiusX,v=d.y/ShadeRadiusY;
        float a=u*u+v*v,b=x*u+y*v,c=x*x+y*y-1;
        float disc=b*b-a*c;
        if(a<1e-8f||disc<0||c>=0)return false;
        float t=(Mathf.Sqrt(disc)-b)/a;
        if(!(t>0&&t<=maxDistance))return false;
        var hit=p+t*d;
        float h=Mathf.Abs((Mathf.Asin(Mathf.Clamp(hit.y/ShadeRadiusY,-1,1))-.255f)/.097f);
        if(h>=1)return false;
        float half=.13f*Mathf.Pow(1-Mathf.Pow(h,2/.72f),.36f);
        for(int i=0;i<ShadeCount;i++){
            if(shades[i].side*hit.x<=0||Mathf.Abs(shades[i].z-hit.z)>half)continue;
            index=i;distance=t;return true;
        }
        return false;
    }
}
