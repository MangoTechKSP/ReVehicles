using UnityEngine;
internal sealed partial class Jet
{
    readonly Transform[] doors=new Transform[4];
    // Longitudinal stations, half breadth, half height and centreline rise.
    static readonly float[,] loft={
        {-21.06f,.14f,.14f,1.19f},{-20,.40f,.45f,1.09f},{-18,.94f,1.01f,.74f},
        {-16,1.48f,1.52f,.35f},{-14,1.81f,1.85f,.07f},{-12,1.88f,1.94f,0},
        {15,1.88f,1.94f,0},{16.6f,1.83f,1.90f,0},{17.5f,1.73f,1.81f,-.03f},
        {18.2f,1.60f,1.6f,-.15f},{18.95f,1.43f,1.26f,-.35f},
        {19.6f,1.19f,.99f,-.44f},{20.3f,.89f,.77f,-.49f},
        {20.8f,.55f,.50f,-.51f},{21,.28f,.26f,-.52f},{21.06f,.002f,.002f,-.52f}};
    static Vector3 Skin(int side,float z,float a,float dr=0)
    {
        int j=1;while(j<loft.GetLength(0)-1&&z>loft[j,0])j++;
        float t=Mathf.InverseLerp(loft[j-1,0],loft[j,0],z);
        float x=Mathf.Lerp(loft[j-1,1],loft[j,1],t),h=Mathf.Lerp(loft[j-1,2],loft[j,2],t);
        return V(side*(x+dr)*Mathf.Cos(a),Mathf.Lerp(loft[j-1,3],loft[j,3],t)+(h+dr)*Mathf.Sin(a),z);
    }
    void Band(int s,float z0,float z1,float a,float b,int c,float dr=0)
    {
        int n=Mathf.Max(1,Mathf.CeilToInt((z1-z0)*3)),m=Mathf.Max(1,Mathf.CeilToInt((b-a)*34));
        Grid(c,n,m,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(a,b,v),dr),s>0);
        if(dr==0&&b>-.4f)Grid(0xd8dce1,n,m,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(a,b,v),-.055f),s<0);
    }
    void Window(int s,float z,float a,float w,float h)
    {
        for(int i=0;i<32;i++){
            float t=i*Tau/32,b=(i+1)*Tau/32;
            Vector3 p=Skin(s,z+w*Mathf.Cos(t),a+h*Mathf.Sin(t),.016f);
            Vector3 q=Skin(s,z+w*Mathf.Cos(b),a+h*Mathf.Sin(b),.016f);
            Panel(Glass,Skin(s,z,a,.017f),p,q,Skin(s,z,a,.017f),true);
            Rod(Al,p,q,.012f,6);
        }
        // Interior reveals, rubber seal and inset daylight pane.
        Vector3 c=Skin(s,z,a,-.094f);
        Ball(0xf2f3ee,c,V(.055f,.245f,.175f),20);
        Ball(0x8deaff,c-V(s*.04f,0,0),V(.031f,.201f,.137f),20);
    }
    void Shell()
    {
        int d=0;
        foreach(int s in new[]{-1,1}){
            Band(s,-21.06f,21.06f,-Mathf.PI/2,-.47f,Navy);
            Band(s,-21.06f,21.06f,-.47f,-.425f,Aqua);
            Band(s,-21.06f,21.06f,-.425f,-.25f,White);
            Band(s,-21.06f,17.36f,.85f,Mathf.PI/2,White);
            float start=-21.06f;
            foreach(float end in new[]{-13.47f,14.53f,17.36f}){
                Band(s,start,end,-.25f,.85f,White);
                start=end+.94f;
            }
            for(int i=0;i<42;i++)Window(s,13.69f-i*.612f,.255f,.135f,.098f);
            // The front shell is split at the glazing. Only the outer face is tinted.
            float[] zs={17.36f,18.08f,18.61f,18.94f,19.49f};
            float[] low={.295f,.36f,.48f,.64f,1.5707963f};
            float[] high={.589f,.832f,1.078f,1.5707963f,1.5707963f};
            for(int i=0;i<4;i++){
                for(int band=0;band<3;band++){
                    if(band==2&&i==3)continue;
                    int section=band;
                    for(int inner=0;inner<2;inner++){
                        if(inner==1&&band==1)continue;
                        Grid(inner==1?0xc2c9d1:band==1?Glass:White,10,18,(u,v)=>{
                            float z=Mathf.Lerp(zs[i],zs[i+1],u);
                            float k=Mathf.Lerp(low[i],low[i+1],u),h=Mathf.Lerp(high[i],high[i+1],u);
                            return Skin(s,z,Mathf.Lerp(section==0?-.25f:section==1?k:h,section==0?k:section==1?h:Mathf.PI/2,v),inner==0?0:-.024f);
                        },(s>0)!=(inner==1));
                    }
                }
                for(int j=0;j<12;j++){
                    float f=j/12f,g=(j+1)/12f;
                    foreach(var angles in new[]{low,high}){
                        if(i==3&&angles==high)continue;
                        Rod(Steel,Skin(s,Mathf.Lerp(zs[i],zs[i+1],f),Mathf.Lerp(angles[i],angles[i+1],f)),Skin(s,Mathf.Lerp(zs[i],zs[i+1],g),Mathf.Lerp(angles[i],angles[i+1],g)),.019f,8);
                    }
                    if(i<3)Rod(White,Skin(s,zs[i],Mathf.Lerp(low[i],high[i],f)),Skin(s,zs[i],Mathf.Lerp(low[i],high[i],g)),.034f,8);
                }
            }
            Rod(Steel,Skin(s,18.94f,Mathf.PI/2),Skin(s,19.49f,Mathf.PI/2),.025f);
            Band(s,19.49f,21.06f,-.25f,Mathf.PI/2,White);
            // Dorsal livery wraps the aft pressure cone.
            for(int i=0;i<34;i++){
                float z=-20.7f+.23f*i,f=Mathf.InverseLerp(-12.9f,-20.7f,z);
                Band(s,z,z+.231f,-.43f,Mathf.Min(1.56f,-.422f+2.4f*f),Navy,.009f);
                Band(s,z,z+.231f,-.43f+1.72f*f,-.398f+1.72f*f,Aqua,.014f);
            }
        }
        Rod(Steel,V(0,1.19f,-21.06f),V(0,1.19f,-20.99f),.14f,32);
        Ball(White,V(0,1.938f,-3.8f),V(.34f,.15f,.8f));
        Ball(0xee3434,V(0,1.945f,1.8f),V(.08f,.045f,.08f));
        foreach(int s in new[]{-1,1})foreach(float z in new[]{15f,-13f}){
            doors[d++]=Begin("Entry "+s+" "+z,root,Skin(s,z,.24f));
            Band(s,z-.47f,z+.47f,-.25f,.85f,Steel);
            Band(s,z-.45f,z+.45f,-.24f,.838f,White,.009f);
            Window(s,z,.29f,.115f,.068f);
            Rod(Al,Skin(s,z-.23f,.11f,.03f),Skin(s,z+.05f,.11f,.03f),.022f);
            Rod(0xd74833,Skin(s,z-.18f,.12f,-.1f),Skin(s,z+.14f,.12f,-.1f),.031f);
        }
    }
}
