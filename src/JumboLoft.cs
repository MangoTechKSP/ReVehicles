using UnityEngine;
internal sealed partial class Jet
{
    internal const float JumboDatum=35.335f;
    // Nose station, breadth radius, waterline, keel, crown, upper deck blend.
    // Fitted to D6-58326-1 figures 2.2.1, 2.5.2, 2.5.4 and 2.7.1.
    // Local intermediate stations are reconstruction values in metres.
    static readonly float[,] jumboProfile={
        {0,.008f,.04f,.032f,.048f,0},
        {.052f,.327f,.03f,-.255f,.357f,0},
        {.185f,.572f,.02f,-.524f,.681f,0},
        {.49f,.83f,.01f,-.86f,1.008f,0},
        {1f,1.086f,.012f,-1.156f,1.443f,0},
        {1.55f,1.289f,.017f,-1.356f,1.771f,0},
        {2.4f,1.548f,.042f,-1.61f,2.138f,.06f},
        {3.5f,1.84f,.09f,-1.874f,2.523f,.30f},
        {4.62f,2.095f,.133f,-2.085f,3.02f,.72f},
        {5.69f,2.317f,.17f,-2.282f,3.84f,.94f},
        {6.71f,2.508f,.2f,-2.447f,4.184f,1},
        {8.2f,2.739f,.216f,-2.636f,4.407f,1},
        {10.5f,3.001f,.228f,-2.833f,4.551f,1},
        {13.5f,3.186f,.24f,-2.979f,4.60f,1},
        {16.85f,3.25f,.24f,-3.01f,4.60f,1},
        {22.2f,3.25f,.24f,-3.01f,4.582f,1},
        {25.9f,3.25f,.24f,-3.01f,4.449f,.89f},
        {28.5f,3.25f,.24f,-3.01f,4.165f,.58f},
        {30.6f,3.25f,.24f,-3.01f,3.821f,.28f},
        {33.85f,3.25f,.24f,-3.01f,3.50f,0},
        {48.9f,3.25f,.24f,-3.01f,3.49f,0},
        {51.65f,3.245f,.24f,-2.984f,3.49f,0},
        {54.5f,3.123f,.37f,-2.58f,3.484f,0},
        {57.5f,2.84f,.69f,-1.83f,3.48f,0},
        {60,2.425f,1.014f,-1.075f,3.475f,0},
        {62.45f,1.955f,1.377f,-.296f,3.407f,0},
        {64.9f,1.375f,1.873f,.55f,3.214f,0},
        {67.1f,.744f,2.259f,1.478f,3.04f,0},
        {68.75f,.41f,2.567f,2.089f,3.006f,0},
        {69.85f,.188f,2.809f,2.621f,2.997f,0}
    };
    struct JumboSection
    {
        internal readonly float r,c,low,top,hump;
        internal JumboSection(float d)
        {
            var t=jumboProfile;
            int last=t.GetLength(0)-1,j=1;
            while(j<last&&d>t[j,0])j++;
            int i=j-1,p=i>0?i-1:0,k=j<last?j+1:last;
            float u=Mathf.InverseLerp(t[i,0],t[j,0],d),a=t[j,0]-t[i,0];
            float Value(int col){
                if(col!=2&&col!=5&&d<t[3,0])return Dome(t,d,col,3,col==1?1.31f:col==3?1.06f:1.17f);
                float x=t[i,col],y=t[j,col];
                if(x==y)return x;
                float m=a*(y-t[p,col])/(t[j,0]-t[p,0]);
                float n=a*(t[k,col]-x)/(t[k,0]-t[i,0]);
                return Mathf.Clamp(Mathf.Lerp(x,y,u*u*(3-2*u))+u*(1-u)*((1-u)*m-u*n),Mathf.Min(x,y),Mathf.Max(x,y));
            }
            r=Value(1);c=Value(2);low=Value(3);top=Value(4);hump=Value(5);
        }
        internal float Half(float y){
            if(y<low||y>top)return 0;
            float v=(y-c)/(y>c?top-c:c-low);
            float k=Mathf.Clamp01((v-.17f)/.62f);
            return r*Mathf.Sqrt(Mathf.Max(0,1-v*v))*(1-hump*.182f*k*k*(3-2*k));
        }
    }
    internal static float JumboWidth(float d,float y)=>new JumboSection(d).Half(y);
    static float BodyFairing(float d)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(24,30.5f,d))*
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(47,40,d));
    internal static float JumboKeel(float x,float z)
    {
        float d=JumboDatum-z;
        var a=new JumboSection(d);
        float f=Mathf.Abs(x)/a.r;
        float y=a.c+(a.low-a.c)*Mathf.Sqrt(Mathf.Max(0,1-f*f));
        float t=Mathf.Abs(x)/6.03f;
        return Mathf.Lerp(y,-3.23f+1.51f*t*t,BodyFairing(d));
    }
}
