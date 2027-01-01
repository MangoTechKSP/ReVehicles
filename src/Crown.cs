using UnityEngine;

internal sealed partial class Jet
{
    const int Cove=0x9ac7ff,CoveEdge=0x759ce7,Diffuser=0xe2f3ff,Tray=0xc5cdd7,
        Reading=0xfff3cf,Marker=0x354252,CrownWhite=0xdde4ef;
    const int EightCove=0xf7dab3,EightEdge=0xda997c,EightLens=0xfff0d6;
    Transform upperCabin;
    void CabinCrown()
    {
        upperCabin=Begin("Sky interior",cabin,Vector3.zero);
        // Broad recessed light washes terminate in thin, shadowed reveal lines.
        int bays=max8?18:19;
        float start=max8?MaxEightSeats.FrontBulkhead:15.79f;
        float spacing=max8?(start-MaxEightSeats.RearGalley+.47f)/bays:1.56f;
        for(int b=0;b<bays;b++){
            float z=start-b*spacing;
            Vector3 Roof(float x,float v){
                float d=Mathf.Abs(x);
                return V(x,1.729f-.185f*x*x-.014f*Mathf.Pow(d/.59f,6),z-(spacing-.005f)*(1-v));
            }
            Grid(CrownWhite,14,4,(u,v)=>Roof((u-.5f)*.85f,v));
            for(int s=-1;s<=1;s+=2){
                Grid(max8?EightCove:Cove,4,3,(u,v)=>Roof(s*(.425f+.084f*u),v),s<0);
                Grid(max8?EightEdge:CoveEdge,3,3,(u,v)=>Roof(s*(.509f+.087f*u),v),s<0);
                Grid(Tray,3,2,(u,v)=>V(s*(.586f-.065f*u),1.59f+.015f*u*u,z-(spacing-.006f)*(1-v)),s>0);
                Box(max8?EightLens:Diffuser,V(.527f*s,1.609f,z-(spacing-.006f)/2),V(.018f,.014f,spacing-.006f));
            }
        }
        if(max8){EightBins();return;}
        for(int s=-1;s<=1;s+=2){
            Box(0x99d4d9,V(.265f*s,-.471f,.8f),V(.012f,.006f,27.6f));
            Box(0x536273,V(.595f*s,1.569f,.995f),V(.028f,.02f,29.56f));
            for(int bay=0;bay<17;bay++){
                float z=13.25f-1.56f*bay,half=bay==16?.54f:.775f;
                if(bay==16)z+=.235f;
                Bin(s,z,half);
            }
            for(int row=0;row<31;row++){
                bool front=row<4;
                float z=front?13.55f-row*1.05f:9.2f-(row-4)*.79f;
                ServiceUnit(s,z,front,row+1);
            }
        }
    }
    void Bin(int side,float z,float half)
    {
        Vector3 Edge(float u,float v){
            float k=1-u,rim=Mathf.Pow(Mathf.Abs(v),12)*.013f;
            return V(side*(.565f*k*k+1.295f*k*u+1.403f*u*u+rim),
                1.564f*k*k+2.066f*k*u+1.025f*u*u+rim,z+half*v);
        }
        Vector3 Bucket(float u,float v)=>Edge(u*.653f,2*v-1);
        Grid(max8?0xe5e3dd:0xdbe1e6,8,6,(u,v)=>Edge(.653f+.347f*u,2*v-1),side<0);
        ShelfLeaf(side,z,half,0f,12,Bucket,Edge(.406f,0),()=>{
            Grid(max8?0xe5e3dd:0xdbe1e6,12,8,Bucket,side<0);
            var joint=Edge(.406f,0);
            var q=Quaternion.Euler(0,0,-side*47);
            Box(Marker,joint+q*V(0,-.009f,0),V(.078f,.026f,.241f),q);
            Box(0x909ead,joint+q*V(0,-.02f,0),V(.055f,.021f,.212f),q);
            Box(0xeaeff6,joint+q*V(.014f*side,-.034f,0),V(.032f,.019f,.181f),q);
        },true);
        for(int t=-1;t<=1;t+=2){
            Grid(0x9aa5b2,7,1,(u,v)=>Edge(.653f+.347f*u,t)+V(side*.015f*v,.017f*v,t*.004f*v),t*side<0);
            Panel(Tray,Edge(.653f,t),Edge(.84f,t),Edge(1,t),V(side*1.087f,1.415f,z+half*t),true);
        }
        Grid(Tray,6,3,(u,v)=>V(side*(1.40f+.225f*u),1.024f-.173f*u*u,z+half*(2*v-1)),side<0);
        Box(max8?EightLens:Diffuser,V(1.418f*side,.995f,z),V(.036f,.009f,2*half-.014f));
        Box(0x738499,V(1.388f*side,1.006f,z),V(.014f,.023f,2*half-.012f));
    }
    void ServiceUnit(int s,float z,bool first,int row)
    {
        float x=1.122f*s;
        Box(Tray,V(x,1.047f,z),V(.294f,.076f,.518f));
        Box(0x8897a8,V(x,1.007f,z),V(.277f,.014f,.482f));
        Box(0xdbe1e6,V(x,.999f,z),V(.267f,.011f,.472f));
        int count=first?2:3;
        for(int i=0;i<count;i++){
            float dz=(i-(count-1)*.5f)*.102f;
            for(int j=-1;j<=1;j+=2){
                var p=V(x+s*j*.058f,.994f,z+dz-.024f);
                // Annular bezels and a recessed air jet or flush diffuser.
                Grid(0x8091a6,12,1,(u,v)=>p+V(Mathf.Cos(Tau*u)*(.036f-.007f*v),-.008f*v,Mathf.Sin(Tau*u)*(.036f-.007f*v)),true);
                Grid(j<0?Marker:Reading,12,1,(u,v)=>p+V(Mathf.Cos(Tau*u)*.029f*v,-.008f,Mathf.Sin(Tau*u)*.029f*v),true);
                if(j<0)Box(0x94a4b4,p-V(0,.009f,0),V(.039f,.004f,.008f));
            }
        }
        for(int i=0;i<5;i++)Box(0x8592a3,V(x,.992f,z-.17f-.011f*i),V(.161f,.003f,.004f));
        Box(Marker,V(x,.992f,z+.175f),V(.177f,.01f,.054f));
        for(int i=-1;i<=1;i++)
            Box(i==0?0xfbb057:0x84d8de,V(x+.047f*i,.986f,z+.175f),V(.022f,.004f,.015f));
        // The earlier fixed shelf has a vertical inboard lip. Its row
        // marker mounts on that lip instead of the pivoting bin's curve.
        if(ng){
            var marker=V(.765f*s,1.09f,z+.159f);
            Box(Marker,marker,V(.019f,.052f,.131f));
            Legend(row.ToString(),marker-V(.011f*s,0,0),.027f,Letter,0,s*90);
            return;
        }
        var sign=V(.908f*s,1.065f,z+.159f);
        Box(Marker,sign,V(.058f,.048f,.122f),Quaternion.Euler(0,0,s*26));
        Legend(row.ToString(),sign-V(.028f*s,.0135f,0),.024f,Letter,-26,s*90);
    }
    bool lastLight=true;
    float cabinLevel=1;
    internal void SetCabinLevel(float ratio)
    {
        if(!(a319n||a318||original||six||cl400||cl500)||float.IsNaN(ratio))return;
        float value=Mathf.Clamp(ratio,.15f,1);
        if(Mathf.Abs(value-cabinLevel)<.0001f)return;
        cabinLevel=value;
        if(cabin)CabinLighting(lastLight);
    }
    internal void SyncCabinLight(bool on){
        if(cabin && lastLight!=on){
            foreach(var lamp in cabin.GetComponentsInChildren<Light>(true))if(lamp.name=="Indirect light")lamp.enabled=on;
            CabinLighting(on);
        }
    }
    internal void CabinLighting(bool on)
    {
        lastLight=lampsOn=on;
        if((concorde||a388)&&cabin)
            foreach(var lamp in cabin.GetComponentsInChildren<Light>(true))
                if(lamp.name=="Indirect light")lamp.enabled=on;
        if((a319n||a318||original||six||cl400||cl500)&&cabin){
            foreach(var lamp in cabin.GetComponentsInChildren<Light>(true)){
                if(lamp.name!="Indirect light")continue;
                lamp.enabled=on;
                lamp.intensity=1.34f*cabinLevel;
                lamp.color=a319n?new Color(.817f,.923f,1):a318?new Color(.978f,.968f,1):original?new Color(1,.905f,.742f):six?new Color(.925f,.957f,1):cl500?new Color(.94f,.954f,1):new Color(1,.91f,.795f);
            }
        }
        foreach(int id in new[]{max8||original?EightCove:Cove,max8||original?EightEdge:CoveEdge,max8||seven||vintage?EightLens:Diffuser,Reading,CrownWhite}){
            var material=Paint(id);
            float energy=id==CrownWhite?.25f:(id==CoveEdge||id==EightEdge)?.44f:(id==Cove||id==EightCove)?.55f:.89f;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",material.color*(on?energy*cabinLevel:.017f));
        }
    }
}
