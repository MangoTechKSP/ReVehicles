using UnityEngine;

internal sealed partial class Jet
{
    // Classic CFM56-3B1 and -3B2. Fan axis at WL 1.35 m above the reference
    // ground, BL 4.83 m, forward lip 9.35, 11.00 or 12.55 m aft of the nose.
    internal Vector3 ClCenter(int s)=>V(s*4.83f,-1.85f,cl500?10.41f:cl400?7.21f:8.76f);
    internal const float ClFanRadius=.762f;
    // Local z, horizontal radius, crown radius, keel depth. Interpolate
    // the two side cheeks separately from the circular acoustic liner.
    static readonly Vector4[] ClEnvelope={
        new Vector4(-3.14f,.40f,.40f,.40f),
        new Vector4(-2.26f,.522f,.522f,.522f),
        new Vector4(-1.83f,.85f,.822f,.77f),
        new Vector4(-1.34f,.983f,.953f,.813f),
        new Vector4(-.54f,1.079f,1.037f,.843f),
        new Vector4(.578f,1.09f,1.067f,.855f),
        new Vector4(1.02f,1.044f,1.028f,.839f),
        new Vector4(1.30f,.921f,.917f,.807f)
    };
    static Vector3 ClCase(float angle,Vector4 section)
    {
        float x=Mathf.Cos(angle),y=Mathf.Sin(angle),low=Mathf.Max(0,-y);
        float d=section.z-section.w;
        // The lower quadrant must approach a horizontal tangent without
        // a double keel. Keep the circular fan free of this deformation.
        float blend=Mathf.Clamp01(d/.211f);
        float bottom=section.w*(1+.25f*blend*(1-low*low)*(1+.46f*(1-low*low)));
        return V(section.y*x*(1+.178f*blend*low*low),y*(y>0?section.z:bottom),section.x);
    }
    // Signed clearance proxy for the upper half of the fan housing.
    // The Krueger panels sweep over the crown and never reach the keel.
    internal static float ClCrownMargin(Vector3 p)
    {
        if(p.z<ClEnvelope[2].x||p.z>ClEnvelope[6].x||p.y<0)return float.PositiveInfinity;
        int i=3;while(i<6&&p.z>ClEnvelope[i].x)i++;
        var a=ClEnvelope[i-1];var b=ClEnvelope[i];
        Vector4 q=Vector4.Lerp(a,b,(p.z-a.x)/(b.x-a.x));
        float scaled=Mathf.Sqrt(p.x*p.x/(q.y*q.y)+p.y*p.y/(q.z*q.z));
        return (scaled-1)*Mathf.Min(q.y,q.z);
    }

    internal static Vector3 ClBlade(float a,float u,float v,float face)
    {
        float r=Mathf.Lerp(.214f,ClFanRadius,v);
        float theta=a+.036f*v-.055f*Mathf.Sin(Mathf.PI*v)+Mathf.Lerp(.358f,.108f,v)*u;
        float z=.717f-.031f*v-.209f*u+.038f*Mathf.Sin(Mathf.PI*u);
        float thickness=.0012f+(.009f-.004f*v)*Mathf.Sin(Mathf.PI*u);
        return V(Mathf.Cos(theta)*r,Mathf.Sin(theta)*r,z+face*thickness);
    }

    void ClEngine(Transform spar,Vector3 origin,int s)
    {
        var c=ClCenter(s);
        Begin(cl400?"CFM56-3B2":"CFM56-3B1",spar,c,origin);
        float[] rail={-3.41f,-3.05f,-2.59f,-2.16f,-1.80f,-1.34f,-.89f,-.55f,-.27f};
        float[] height={.82f,1.04f,1.18f,1.19f,1.19f,1.21f,1.175f,1.114f,1.042f};
        float[] low={.756f,.392f,.376f,.398f,.551f,.822f,.912f,.983f,1.022f};
        float[] width={.018f,.096f,.173f,.211f,.223f,.192f,.14f,.092f,.015f};
        Grid(Al,32,40,(u,v)=>{
            int i=Mathf.Min(7,(int)(v*8));
            float t=v*8-i;
            float At(float[] a)=>Mathf.Lerp(a[i],a[i+1],t);
            float ca=Mathf.Cos(u*Tau),sn=Mathf.Sin(u*Tau);
            float dx=At(width)*Mathf.Sign(ca)*Mathf.Pow(Mathf.Abs(ca),.67f),x=Mathf.Abs(c.x+dx);
            float lead=ClFoil(s,x,0,0).z,z=c.z+At(rail);
            float f=Mathf.InverseLerp(lead,ClFoil(s,x,1,0).z,z);
            float limit=ClFoil(s,x,f,1).y-.036f+.21f*Mathf.Max(0,z-lead);
            float y=Mathf.Min(c.y+At(height),limit);
            return V(c.x+dx,Mathf.Lerp(Mathf.Min(y-.012f,c.y+At(low)),y,
                .5f+.5f*Mathf.Sign(sn)*Mathf.Pow(Mathf.Abs(sn),.63f)),z);
        });
        void Ring(int color,float z0,float r0,float z1,float r1){
            Grid(color,96,1,(u,v)=>{
                float r=Mathf.Lerp(r0,r1,v);
                return c+V(r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u),Mathf.Lerp(z0,z1,v));
            });
        }
        Ring(Steel,-3.445f,.015f,-3.399f,.084f);
        Ring(0x74604d,-3.399f,.084f,-2.853f,.234f);
        Ring(Rubber,-2.853f,.234f,-2.853f,.365f);
        Ring(Guard,-2.853f,.365f,-3.14f,.378f);
        Ring(Al,-3.14f,.378f,-3.14f,.40f);
        Ring(0x7e756d,-3.14f,.40f,-2.743f,.494f);
        Ring(Steel,-2.743f,.494f,-2.67f,.509f);
        Ring(0x82776d,-2.67f,.509f,-1.517f,.566f);
        Ring(Rubber,-1.517f,.566f,-1.517f,.781f);
        for(int i=0;i<28;i++){
            float a=Tau*i/28;
            Vector3 At(float r,float z,float t)=>c+V(r*Mathf.Cos(a+t),r*Mathf.Sin(a+t),z);
            Panel(Steel,At(.557f,-1.72f,0),At(.788f,-1.72f,.056f),
                At(.78f,-1.52f,.104f),At(.54f,-1.52f,.054f),true);
        }
        void Case(int paint,Vector4 a,Vector4 b,int steps=2)=>
            Grid(paint,112,steps,(u,v)=>c+ClCase(Tau*u,Vector4.Lerp(a,b,v)));
        Case(Guard,new Vector4(-1.517f,.785f,.781f,.731f),new Vector4(-1.83f,.831f,.804f,.752f));
        Case(Al,new Vector4(-1.83f,.831f,.804f,.752f),ClEnvelope[2]);
        Case(Al,ClEnvelope[2],new Vector4(-1.762f,.873f,.841f,.778f));
        Case(Cowl,new Vector4(-1.762f,.873f,.841f,.778f),ClEnvelope[3]);
        Case(Cowl,ClEnvelope[3],ClEnvelope[4],5);
        Case(Cowl,ClEnvelope[4],ClEnvelope[5],6);
        Case(Cowl,ClEnvelope[5],ClEnvelope[6],5);
        // Long fan cowl, fixed reverser sleeve, split line and warning stripe.
        foreach(var pair in new[]{new Vector2(-1.33f,.013f),new Vector2(-.55f,.022f),new Vector2(-.31f,.013f),new Vector2(.574f,.012f),new Vector2(.997f,.008f)}){
            int i=3;while(ClEnvelope[i].x<pair.x)i++;
            Vector4 Section(float z){
                Vector4 a=ClEnvelope[i-1],b=ClEnvelope[i];
                return Vector4.LerpUnclamped(a,b,(z-a.x)/(b.x-a.x))+new Vector4(0,.003f,.003f,.003f);
            }
            Case(pair.x==-.31f?0xb1372f:Steel,Section(pair.x),Section(pair.x+pair.y),1);
        }
        Vector4[] lip={ClEnvelope[6],new Vector4(1.13f,1.026f,1.013f,.834f),
            new Vector4(1.213f,.996f,.983f,.827f),new Vector4(1.27f,.961f,.951f,.819f),ClEnvelope[7],
            new Vector4(1.292f,.878f,.871f,.795f),new Vector4(1.261f,.836f,.837f,.784f),
            new Vector4(1.197f,.803f,.811f,.779f),new Vector4(1.124f,.782f,.786f,.775f),
            new Vector4(1.041f,.773f,.773f,.773f)};
        Vector3 Lip(float a,float h){
            int i=Mathf.Min(8,(int)h);
            float t=h-i;
            Vector3 P(int j)=>ClCase(a,lip[j]);
            Vector3 p=P(i),q=P(i+1);
            float d=(p-q).magnitude;
            Vector3 m=d*(q-P(Mathf.Max(0,i-1))).normalized,n=d*(P(Mathf.Min(9,i+2))-p).normalized;
            return c+Vector3.Lerp(p,q,t*t*(3-2*t))+t*(1-t)*(m*(1-t)-n*t);
        }
        Grid(InletMetal,144,36,(u,v)=>Lip(Tau*u,9*v));
        for(int j=0;j<3;j++){
            float a=j*Tau/3-Mathf.PI*.5f;
            Grid(Steel,1,28,(u,v)=>Lip(a+.003f*u,9*v)+Vector3.forward*.002f);
        }
        for(int j=0;j<66;j++){
            var p=Lip(Tau*j/66,.21f);
            Ball(Steel,p,V(.004f,.004f,.004f),6);
        }
        Ring(0x949fa2,1.041f,.773f,.984f,.772f);
        Ring(0x545c62,.984f,.772f,.77f,.769f);
        Ring(Guard,.77f,.769f,.425f,.769f);
        Rod(0x0e1119,c+V(0,0,.404f),c+V(0,0,.425f),.769f,72);
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<4;j++){
                float z=-.428f+j*.281f;
                var sec=Vector4.Lerp(ClEnvelope[4],ClEnvelope[5],(z+.54f)/1.118f);
                var p=c+ClCase(-Mathf.PI*.5f+side*.323f,sec);
                var angle=Quaternion.Euler(0,0,side*10);
                Box(Al,p,V(.081f,.012f,.051f),angle);
                Box(Guard,p-V(0,.006f,0),V(.062f,.009f,.038f),angle);
                Box(Steel,p-V(0,.009f,0),V(.046f,.011f,.021f),angle);
            }
            // Recessed handles and engine service covers.
            var q=c+V(side*1.085f,.021f,.212f);
            Box(Steel,q,V(.012f,.076f,.128f));
            Box(Cowl,q+V(side*.006f,0,0),V(.009f,.066f,.117f));
            Box(Guard,q+V(side*.011f,.016f,0),V(.004f,.016f,.064f));
        }
        if(cl500)FiveCowl(c,s);
        fans.Add(new Joint(Begin("CFM56-3 fan",spar,c,origin),Vector3.forward,1));
        for(int i=0;i<38;i++){
            float a=i*Tau/38;
            foreach(int f in new[]{-1,1})Grid(0x3c444b,5,15,(u,v)=>c+ClBlade(a,u,v,f),f>0);
            Grid(InletMetal,1,15,(u,v)=>c+ClBlade(a,.035f*u,v,1)+Vector3.forward*.0009f,true);
            Grid(Al,1,15,(u,v)=>c+ClBlade(a,0,v,2*u-1));
            Grid(Steel,5,1,(u,v)=>c+ClBlade(a,u,1,2*v-1));
            // Part-span shroud joining the neighbouring narrow-chord blades.
            var p=c+ClBlade(a,.42f,.61f,0);
            var q=c+ClBlade(a+Tau/38,.42f,.61f,0);
            Rod(0x6c757c,p,q,.0096f,7);
        }
        Rod(0x394047,c+V(0,0,.45f),c+V(0,0,.706f),.224f,56);
        Ball(0x171b22,c+V(0,0,.695f),V(.203f,.203f,.323f),44);
        Grid(White,104,3,(u,v)=>{
            float a=.47f+Tau*1.37f*u,r=.012f+.146f*u*u+(v-.5f)*(.003f+.023f*u);
            return c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),.697f+.323f*Mathf.Sqrt(1-r*r/(.203f*.203f)));
        },true);
    }
}
