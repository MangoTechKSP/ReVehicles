using UnityEngine;

internal sealed partial class Jet
{
    Transform fourShoe;

    // Distance aft of the model origin, keel correction and tangent. The
    // stretched Classic starts its upsweep well ahead of the rear doors.
    // Retain the pressure barrel, deck, sill and window stations above it.
    static readonly float[,] fourKeel={
        {2,0,0},{4,.215f,.16f},{6.91f,.735f,.158f},{8.47f,.856f,.019f},
        {10.14f,.806f,-.12f},{12.33f,.32f,-.273f},{13.70f,.03f,-.105f},{14.17f,0,0}
    };
    static float FourRise(float z,float a)
    {
        if(z>=-2||z<=-14.17f)return 0;
        float k=(-Mathf.Sin(a)-.40f)/.60f;
        if(k<=0)return 0;
        int j=1;
        while(-z>fourKeel[j,0])j++;
        float span=fourKeel[j,0]-fourKeel[j-1,0],t=(-z-fourKeel[j-1,0])/span;
        float lift=Mathf.Lerp(fourKeel[j-1,1],fourKeel[j,1],t*t*(3-2*t))+
            t*(1-t)*span*((1-t)*fourKeel[j-1,2]-t*fourKeel[j,2]);
        // Blend into the side wall without a crease or a fold under the sill.
        return lift*(k<.10f?k*k/.20f:k-.05f)/.95f;
    }

    void FourSkid()
    {
        // 737-400 FCOM 15.20, Tail Skid. The skirt slides into the fixed
        // fairing on impact. It has no hydraulic actuator or gear linkage.
        const float station=FourStrike.Z,bottom=FourStrike.Y,mouth=.224f;
        Begin("737-400 tail skid fairing",root,Vector3.zero);
        Vector3 Flange(float u,float r,float depth){
            float z=station+.345f*r*Mathf.Sin(Tau*u);
            float x=.224f*r*Mathf.Cos(Tau*u);
            float a=Mathf.Asin(x/Skin(1,z,0).x)-Mathf.PI/2;
            return Skin(1,z,a,depth);
        }
        Vector3 Collar(float u,float r,float y){
            float c=Mathf.Cos(Tau*u),s=Mathf.Sin(Tau*u);
            return V(.125f*r*Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.42f),bottom+y,
                     station+.208f*r*Mathf.Sign(s)*Mathf.Pow(Mathf.Abs(s),.42f));
        }
        Grid(Steel,48,2,(u,v)=>Flange(u,1-.084f*v,.003f+.008f*v));
        Grid(Al,48,2,(u,v)=>Flange(u,.916f-.072f*v,.011f+.003f*v));
        for(int i=0;i<16;i++){
            var p=Flange((i+.5f)/16,.906f,.011f);
            Rod(Pin,p+V(0,.004f,0),p-V(0,.005f,0),.0075f,6);
        }
        Grid(Belly,48,8,(u,v)=>Vector3.Lerp(Collar(u,1,mouth+.007f),Flange(u,.844f,.014f),v),true);
        Grid(Steel,48,1,(u,v)=>Collar(u,1,mouth+.007f*v),true);
        Grid(Rubber,48,1,(u,v)=>Collar(u,1-.14f*v,mouth));
        Grid(Dark,48,1,(u,v)=>Collar(u,.86f,mouth+.061f*v));
        Grid(Dark,48,1,(u,v)=>Collar(u,.86f-.74f*v,mouth+.061f));
        Box(Rubber,V(0,bottom+mouth+.044f,station-.172f),V(.126f,.088f,.014f));

        fourShoe=Begin("737-400 tail skid shoe",root,Vector3.zero);
        // Sliding can and bolted cheek plates. The aft-facing service decal
        // disappears behind the lip by exactly the permanent crush stroke.
        const float split=mouth-FourStrike.CrushTravel;
        Box(StrutPaint,V(0,.190f,0),V(.151f,.244f,.318f));
        Box(Dark,V(0,.154f,-.160f),V(.125f,.140f,.004f));
        Box(0xbc3524,V(0,(split+.087f)*.5f,-.163f),V(.117f,split-.087f,.003f));
        Box(0x298858,V(0,(mouth+split)*.5f,-.163f),V(.117f,mouth-split,.003f));
        for(int s=-1;s<=1;s+=2){
            Box(Al,V(.078f*s,.17f,0),V(.008f,.197f,.273f));
            for(int i=-1;i<=1;i++){
                var p=V(.081f*s,.103f,i*.109f);
                Rod(Steel,p,p+V(.005f*s,0,0),.013f,12);
                Rod(Pin,p+V(.005f*s,0,0),p+V(.010f*s,0,0),.008f,6);
            }
        }
        FourWearBlock();
        FourSkidPose(0);
    }

    void FourWearBlock()
    {
        // The rear bevel rises faster than the runway at the first-contact
        // attitude. A raised toe keeps the forward edge clear as it slides.
        const float half=.082f,run=.112f;
        float Sole(float z){
            float toe=Mathf.Max(0,Mathf.Abs(z)-run);
            return Mathf.Max(0,-.215f*z)+(z>0?6.7f:3.5f)*toe*toe;
        }
        for(int s=-1;s<=1;s+=2){
            float end=s<0?-.170f:.188f;
            Grid(Steel,4,8,(u,v)=>{
                float z=Mathf.Lerp(s*run,end,v);
                return V((2*u-1)*half,Sole(z),z);
            },s<0);
            Grid(Al,4,1,(u,v)=>V((2*u-1)*half,Mathf.Lerp(Sole(end),.080f,v),end),s<0);
            Grid(Steel,18,2,(u,v)=>{
                float t=18*u;
                float z=t<8?Mathf.Lerp(-.170f,-run,t/8):t<10?(t-9)*run:Mathf.Lerp(run,.188f,(t-10)/8);
                return V(s*half,Mathf.Lerp(Sole(z),.080f,v),z);
            },s>0);
            // Four machined wear dimples, recessed from the contact surface.
            for(int side=-1;side<=1;side+=2){
                float x=side*half*.5f,z=s*run*.5f;
                Vector3 Dimple(float u,float r,float depth,bool outer=false){
                    float c=Mathf.Cos(Tau*u),sn=Mathf.Sin(Tau*u);
                    float q=.5f/Mathf.Max(Mathf.Abs(c),Mathf.Abs(sn));
                    float dz=z+sn*(outer?run*q:r);
                    return V(x+c*(outer?half*q:r),Sole(dz)+depth,dz);
                }
                const int segments=24; // multiples of eight include all four corners
                Grid(Steel,segments,1,(u,v)=>Vector3.Lerp(Dimple(u,0,0,true),Dimple(u,.012f,0),v));
                Grid(Al,segments,1,(u,v)=>Dimple(u,.012f-.003f*v,.004f*v));
                Grid(Dark,segments,1,(u,v)=>Dimple(u,.009f,.004f+.006f*v));
                int first=vertices.Count;
                vertices.Add(V(x,Sole(z)+.010f,z)-offset);
                var triangles=Indices(Dark);
                for(int i=0;i<=segments;i++){
                    vertices.Add(Dimple((float)i/segments,.009f,.010f)-offset);
                    if(i==0)continue;
                    triangles.Add(first);triangles.Add(first+i);triangles.Add(first+i+1);
                }
            }
        }
        Box(Al,V(0,.081f,.009f),V(.164f,.002f,.358f));
    }

    internal void FourSkidPose(float compression)
    {
        if(fourShoe)fourShoe.localPosition=V(0,FourStrike.Y+FourStrike.Travel*
            Mathf.Clamp01(compression),FourStrike.Z);
    }
}
