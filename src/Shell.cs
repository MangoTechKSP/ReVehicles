using UnityEngine;
internal sealed partial class Jet
{
    readonly Transform[] doors=new Transform[4];
    internal Vector3 DoorPosition(int i)=>doors[i].localPosition;
    // Longitudinal stations, half breadth, half height and centreline rise.
    static readonly float[,] loft={
        {-21.06f,.14f,.14f,1.19f},{-20,.40f,.45f,1.09f},{-18,.94f,1.01f,.74f},
        {-16,1.48f,1.52f,.35f},{-14,1.81f,1.85f,.07f},{-12,1.88f,1.94f,0},
        {15,1.88f,1.94f,0},{16.6f,1.83f,1.90f,0},{17.5f,1.73f,1.81f,-.03f},
        {18.2f,1.60f,1.6f,-.15f},{18.95f,1.43f,1.26f,-.35f},
        {19.52f,1.17f,1.004f,-.434f},{19.78f,1.066f,.895f,-.45f},{20.3f,.795f,.657f,-.49f},
        {20.55f,.638f,.536f,-.508f},{20.79f,.471f,.399f,-.52f},{20.92f,.343f,.29f,-.52f},{21,.231f,.197f,-.52f},{21.045f,.116f,.098f,-.52f},{21.06f,.002f,.002f,-.52f}};
    static float LoftAt(int j,int col,float t)
    {
        int l=j-1,p=Mathf.Max(0,l-1),n=Mathf.Min(j+1,loft.GetLength(0)-1);
        float span=loft[j,0]-loft[l,0],a=loft[l,col],b=loft[j,col];
        float m0=span*(b-loft[p,col])/(loft[j,0]-loft[p,0]);
        float m1=span*(loft[n,col]-a)/(loft[n,0]-loft[l,0]);
        if(a==b)return a;
        return Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m0-t*m1);
    }
    static Vector3 Skin(int side,float z,float a,float dr=0)
    {
        int j=1;while(j<loft.GetLength(0)-1&&z>loft[j,0])j++;
        float t=Mathf.InverseLerp(loft[j-1,0],loft[j,0],z);
        float x=LoftAt(j,1,t), h=LoftAt(j,2,t);
        if(z>20.55f){
            float k=Mathf.Sqrt(Mathf.Max(0,(21.06f-z)/.51f));
            x=.638f*k;h=.536f*k;
        }
        return V(side*(x+dr)*Mathf.Cos(a),Mathf.Lerp(loft[j-1,3],loft[j,3],t)+(h+dr)*Mathf.Sin(a),z);
    }
    void Band(int s,float z0,float z1,float a,float b,int c,float dr=0)
    {
        int n=Mathf.Max(1,Mathf.CeilToInt((z1-z0)*3))+(z1>19?85:0),m=Mathf.Max(1,Mathf.CeilToInt((b-a)*34));
        Grid(c,n,m,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(a,b,v),dr),s>0);
        if(dr==0&&b>-.4f)Grid(0xd8dce1,n,m,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(a,b,v),-.055f),s<0);
    }
    void Window(int s,float z,float a,float w,float h)
    {
        // Concentric rolled lips, flattened sides and radiused corners.
        Vector3 Rim(float u,float scale,float depth)
        {
            float x=Mathf.Cos(u*Tau),y=Mathf.Sin(u*Tau);
            return Skin(s,z+w*scale*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.72f),
                a+h*scale*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.72f),depth);
        }
        bool passenger=w>.12f;
        if(passenger){
            Vector3 Surround(float u,float depth){
                float x=Mathf.Cos(u*Tau),y=Mathf.Sin(u*Tau);
                float r=1/Mathf.Max(Mathf.Abs(x),Mathf.Abs(y));
                return Skin(s,z+.306f*x*r,a+.167f*y*r,depth);
            }
            Grid(SkinPaint,24,3,(u,v)=>Vector3.Lerp(Surround(u,0),Rim(u,1.08f,.006f),v),s>0);
            Grid(0xd8dce1,24,3,(u,v)=>Vector3.Lerp(Surround(u,-.055f),Rim(u,1.45f,-.055f),v),s<0);
        }
        Grid(Al,24,1,(u,v)=>Rim(u,1.08f-.11f*v,.006f+.012f*v),s>0);
        Grid(Dark,24,1,(u,v)=>Rim(u,.97f-.07f*v,.018f-.005f*v),s>0);
        Grid(Glass,24,1,(u,v)=>Rim(u,.9f*(1-v),.013f+.009f*v),s>0);
        Grid(0xe4e7ee,24,4,(u,v)=>Rim(u,1.45f-.43f*v,-.055f-.088f*Mathf.Sin(v*2.2f)),s<0);
        Grid(0xabbcce,24,1,(u,v)=>Rim(u,1.02f-.10f*v,-.126f+.021f*v),s<0);
        if(passenger)Grid(0x576776,24,1,(u,v)=>Rim(u,.92f-.02f*v,-.105f+.118f*v),s<0);
        else Grid(0x8deaff,24,1,(u,v)=>Rim(u,.92f*(1-v),-.104f),s<0);
    }
    void Shell()
    {
        int d=0;
        foreach(int s in new[]{-1,1}){
            Band(s,-21.06f,15f,-Mathf.PI/2,-.47f,Belly);
            Band(s,-21.06f,15f,-.47f,-.425f,StripePaint);
            Band(s,-21.06f,15f,-.425f,-.25f,SkinPaint);
            for(int k=0;k<3;k++){
                Grid(k==0?Belly:k==1?StripePaint:SkinPaint,64,k==1?2:32,(u,v)=>{
                    float z=15+4.6f*u,f=Mathf.SmoothStep(0,1,u);
                    float low=Mathf.Lerp(-.47f,-Mathf.PI/2,f),high=Mathf.Lerp(-.425f,-Mathf.PI/2,f);
                    return Skin(s,z,Mathf.Lerp(k==0?-Mathf.PI/2:k==1?low:high,k==0?low:k==1?high:-.25f,v));
                },s>0);
            }
            Band(s,19.6f,21.06f,-Mathf.PI/2,-.25f,SkinPaint);
            Band(s,-21.06f,17.36f,.85f,Mathf.PI/2,SkinPaint);
            float start=-21.06f;
            foreach(float end in new[]{-13.47f,14.53f,17.36f}){
                if(end==14.53f){
                    const float z0=13.69f-41*.612f-.306f,z1=13.69f+.306f;
                    Band(s,start,z0,-.25f,.85f,SkinPaint);
                    Band(s,z1,end,-.25f,.85f,SkinPaint);
                    Band(s,z0,z1,-.25f,.088f,SkinPaint);
                    Band(s,z0,z1,.422f,.85f,SkinPaint);
                }else Band(s,start,end,-.25f,.85f,SkinPaint);
                start=end+.94f;
            }
            for(int i=0;i<42;i++)Window(s,13.69f-i*.612f,.255f,.135f,.098f);
            Nose(s);
            Titles(s);
            foreach(float entry in new[]{-13f,15f}){
                foreach(int edge in new[]{-1,1}){
                    float k=entry+.47f*edge;
                    Grid(Al,22,1,(u,v)=>Skin(s,k,Mathf.Lerp(-.25f,.85f,u),-.145f*v),s*edge>0);
                    Grid(Al,22,1,(u,v)=>Skin(s,k,Mathf.Lerp(-.25f,.85f,u),-.145f*v),s*edge<0);
                    float angle=edge==1?.85f:-.25f;
                    Grid(Al,6,1,(u,v)=>Skin(s,entry+u*.94f-.47f,angle,-.15f*v),s*edge<0);
                    Grid(Al,6,1,(u,v)=>Skin(s,entry+u*.94f-.47f,angle,-.15f*v),s*edge>0);
                }
                Box(Steel,V(s*1.697f,-.491f,entry),V(.237f,.029f,.948f));
            }
            // The rising tail stripe follows a continuous curve.
            for(int layer=0;layer<2;layer++){
                Grid(layer==0?Belly:StripePaint,66,18,(u,v)=>{
                    float f=1-u;
                    float top=Mathf.Min(1.562f,-.422f+2.4f*f);
                    return Skin(s,-20.7f+7.82f*u,layer==0?Mathf.Lerp(-.43f,top,v):-.43f+1.72f*f+.035f*v,.01f+.007f*layer);
                },s>0);
            }
        }
        Rod(Steel,V(0,1.19f,-21.06f),V(0,1.19f,-20.99f),.14f,32);
        Ball(SkinPaint,V(0,1.938f,-3.8f),V(.34f,.15f,.8f));
        Ball(0xee3434,V(0,1.945f,1.8f),V(.08f,.045f,.08f));
        foreach(int s in new[]{-1,1})foreach(float z in new[]{15f,-13f}){
            doors[d++]=Begin("Entry "+s+" "+z,root,Skin(s,z,.24f));
            for(int k=0;k<1;k++){
                float dist=k==0?.47f:.431f;
                for(int j=0;j<4;j++){
                    float a=j*Tau/4;
                    for(int v=0;v<5;v++){
                        float t=a+v*Tau/20,t2=t+Tau/20;
                        float zc=z+Mathf.Sign(Mathf.Cos(a+.7f))*(dist-.14f);
                        float ac=.30f+Mathf.Sign(Mathf.Sin(a+.7f))*.47f;
                        Rod(k==0?Steel:Al,Skin(s,zc+.14f*Mathf.Cos(t),ac+.068f*Mathf.Sin(t),.015f),Skin(s,zc+.14f*Mathf.Cos(t2),ac+.068f*Mathf.Sin(t2),.015f),.009f,6);
                    }
                }
            }
            Band(s,z-.47f,z+.47f,-.25f,.85f,SkinPaint);
            foreach(int edge in new[]{-1,1}){
                for(int n=0;n<15;n++){
                    float a=-.17f+n*.062f;
                    Rod(Steel,Skin(s,z+.47f*edge,a,.015f),Skin(s,z+.47f*edge,a+.062f,.015f),.009f,6);
                }
                Rod(Steel,Skin(s,z-.33f,.3f+edge*.538f,.016f),Skin(s,z+.33f,.3f+edge*.538f,.016f),.009f,6);
                Grid(Al,18,1,(u,v)=>Skin(s,z+edge*.47f,-.25f+u*1.1f,-.12f*v),s*edge>0);
            }
            Box(0xced4dc,Skin(s,z,.16f,-.102f),V(.083f,.139f,.326f));
            Box(0x992216,Skin(s,z,.16f,-.149f),V(.038f,.051f,.192f));
            Band(s,z-.45f,z+.45f,-.24f,.838f,SkinPaint,.009f);
            Window(s,z,.29f,.115f,.068f);
            Rod(Al,Skin(s,z-.23f,.11f,.03f),Skin(s,z+.05f,.11f,.03f),.022f);
            Rod(0xd74833,Skin(s,z-.18f,.12f,-.1f),Skin(s,z+.14f,.12f,-.1f),.031f);
        }
    }
}
