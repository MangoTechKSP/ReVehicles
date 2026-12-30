using UnityEngine;

internal sealed partial class Jet
{
    // Airbus AC A319 2-12-0, figures 052/053, and 2-2-0 figure 008.
    // The fan cowl joint is the longitudinal datum. Near geometry inherits
    // the wing's barrel shift. Only the hull and the distance mesh add it here.
    internal const float Neo19Axis=-2.04f,Neo19Joint=9.25f;
    internal const int Neo19Blades=18;
    static Vector3 Neo19Centre(int s)=>V(s*5.75f,Neo19Axis,Neo19Joint);

    // Aft to front, then back into the intake. Z, half-width, upper/lower
    // ordinates, lower accessory fairing, lip rake, reverser beam extensions.
    // Maximum envelope 2.60 x 2.52 m. The top and bottom of the inlet lead
    // the joint by 670 and 490 mm. Intermediate profiles are reconstructed.
    static readonly float[,] neo19Rings={
        {-2.89f,.958f,.947f,.948f,0,0,.478f},
        {-2.844f,.974f,.963f,.968f,.004f,0,.441f},
        {-2.54f,1.069f,1.065f,1.095f,.047f,0,.21f},
        {-2.19f,1.159f,1.149f,1.196f,.094f,0,.049f},
        {-1.93f,1.207f,1.197f,1.222f,.138f,0,0},
        {-1.58f,1.255f,1.245f,1.235f,.207f,0,0},
        {-1.25f,1.28f,1.262f,1.245f,.317f,0,0},
        {-.77f,1.30f,1.27f,1.25f,.423f,0,0},
        {-.4f,1.29f,1.264f,1.247f,.39f,0,0},
        {0,1.25f,1.238f,1.234f,.298f,0,0},
        {.127f,1.227f,1.22f,1.226f,.217f,.017f,0},
        {.312f,1.195f,1.192f,1.202f,.098f,.052f,0},
        {.457f,1.163f,1.167f,1.174f,.022f,.077f,0},
        {.546f,1.122f,1.129f,1.132f,0,.087f,0},
        {.58f,1.076f,1.08f,1.081f,0,.09f,0},
        {.565f,1.041f,1.042f,1.042f,0,.087f,0},
        {.514f,1.018f,1.018f,1.018f,0,.079f,0},
        {.395f,1.005f,1.005f,1.005f,0,.06f,0},
        {.209f,1.001f,1.001f,1.001f,0,.037f,0},
        {-.012f,1,1,1,0,.008f,0},
        {-.602f,.998f,.998f,.998f,0,0,0},
        {-.943f,1.002f,1.002f,1.002f,0,0,0}
    };
    static Vector3 Neo19Rim(int i,float x,float y)
    {
        float pad=y<0?neo19Rings[i,4]*y*y:0;
        float beam=Mathf.SmoothStep(1,0,Mathf.Abs(x)/.188f);
        return V(neo19Rings[i,1]*x*(1+pad),neo19Rings[i,y>0?2:3]*y,
            neo19Rings[i,0]+neo19Rings[i,5]*y-neo19Rings[i,6]*beam);
    }
    // Limit each tangent at an extremum to preserve the specified envelope.
    static float Neo19Blend(float a,float b,float c,float d,float t)
    {
        float Slope(float l,float r)=>l*r>0?2*l*r/(l+r):0;
        return b+(c-b)*(3-2*t)*t*t+t*(1-t)*((1-t)*Slope(b-a,c-b)-t*Slope(c-b,d-c));
    }
    internal static Vector3 Neo19Skin(float angle,float section)
    {
        float u=Mathf.Clamp(section,0,21);
        int i=Mathf.Min(20,(int)u);
        float x=Mathf.Cos(angle),y=Mathf.Sin(angle),t=u-i;
        var b=Neo19Rim(i,x,y);
        var c=Neo19Rim(i+1,x,y);
        var a=i>0?Neo19Rim(i-1,x,y):b+(b-c);
        var d=i<20?Neo19Rim(i+2,x,y):c+(c-b);
        return V(Neo19Blend(a.x,b.x,c.x,d.x,t),Neo19Blend(a.y,b.y,c.y,d.y,t),
            Neo19Blend(a.z,b.z,c.z,d.z,t));
    }
    void Neo19SkinRun(Vector3 centre,int key,float start,float end,int count)
    {
        // Match normals across the UV seam and across adjacent paint slots.
        // Going around the lip reverses the axial tangent on the liner.
        Grid(key,112,count,(u,v)=>{
            float a=u==1?0:Tau*u,k=Mathf.Lerp(start,end,v);
            var tangent=Neo19Skin(a+.002f,k)-Neo19Skin(a-.002f,k);
            var along=Neo19Skin(a,k+.014f)-Neo19Skin(a,k-.014f);
            // Unity normalizes vectors shorter than 1e-5 to zero. The
            // unscaled derivative cross product falls below this threshold
            // around the tight radius of the polished leading lip.
            flatNormals[vertices.Count]=Vector3.Cross(tangent.normalized,along.normalized).normalized;
            return centre+Neo19Skin(a,k);
        });
    }

    void Neo19Engine(int s,Transform wing,Vector3 origin)
    {
        var c=Neo19Centre(s);
        Begin(xlr?"LEAP-1A33X":"LEAP-1A24",wing,c,origin);
        Neo19SkinRun(c,InletMetal,0,1,3);
        Neo19SkinRun(c,Cowl,1,4.982f,16);
        Neo19SkinRun(c,Guard,4.982f,5.014f,1);
        Neo19SkinRun(c,Cowl,5.014f,7,8);
        Neo19SkinRun(c,Cowl,7,8.987f,8);
        Neo19SkinRun(c,Steel,8.987f,9.016f,1);
        Neo19SkinRun(c,Cowl,9.016f,10.957f,8);
        Neo19SkinRun(c,Al,10.957f,11,1);
        Neo19SkinRun(c,InletMetal,11,14,12);
        Neo19SkinRun(c,InletMetal,14,17.45f,15);
        Neo19SkinRun(c,0x84919b,17.45f,18.97f,5);
        Neo19SkinRun(c,Steel,18.97f,19,1);
        Neo19SkinRun(c,0x414b54,19,20,3);
        Neo19SkinRun(c,0x252e36,20,21,2);
        Neo19Exhaust(c);
        Neo19Mount(c,false);
        Neo19Panels(c);
        fans.Add(new Joint(Begin(xlr?"LEAP-1A33X fan":"LEAP-1A24 fan",wing,c,origin),Vector3.forward,1));
        Neo19Rotor(c);
    }

    void Neo19Exhaust(Vector3 c)
    {
        Vector3 R(float a,float z,float r)=>c+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,z);
        void Ring(int key,float z0,float r0,float z1,float r1,int sides=72)
        {
            Grid(key,sides,1,(u,v)=>R(Tau*u,Mathf.Lerp(z0,z1,v),Mathf.Lerp(r0,r1,v)));
        }
        // The 0.98 m plug starts at the same datum as the 0.23 m primary
        // nozzle. Keep a recessed hot annulus around the projecting plug.
        Ring(0x383430,-4.54f,0,-4.54f,.037f);
        Ring(0x706862,-4.54f,.037f,-4.449f,.042f);
        Ring(Steel,-4.449f,.042f,-4.446f,.083f);
        Ring(0x796e64,-4.446f,.083f,-3.984f,.247f);
        Ring(0x625951,-3.984f,.247f,-3.56f,.38f);
        Ring(0x1b191a,-3.56f,.38f,-3.524f,.442f);
        Ring(0x342f2c,-3.524f,.442f,-3.79f,.44f);
        Ring(InletMetal,-3.79f,.44f,-3.79f,.455f);
        Ring(0x746f6c,-3.79f,.455f,-3.57f,.511f);
        Ring(Steel,-3.57f,.511f,-3.56f,.516f);
        Ring(0x90877e,-3.56f,.516f,-3.428f,.61f);
        Ring(0x827c79,-3.428f,.61f,-3.052f,.742f);
        Ring(0x585557,-3.052f,.742f,-3.04f,.743f);
        Ring(0x797372,-3.04f,.743f,-2.718f,.798f);
        Ring(0x4c4b4a,-2.718f,.798f,-2.216f,.784f);
        Ring(0x313338,-2.216f,.784f,-1.81f,.668f);
        Ring(0x212529,-1.81f,.668f,-1.225f,.477f);
        Ring(0x262c30,-1.225f,.477f,-.851f,.371f);
        Ring(0x101417,-.851f,.371f,-.836f,.23f);
        Ring(0x23262a,-.836f,.23f,-.836f,0);
        for(int k=0;k<24;k++){
            float a=k*Tau/24;
            Rod(0x57524e,R(a,-3.555f,.389f),R(a+.042f,-3.546f,.44f),.007f,6);
        }
        // Open bypass duct, including the two extended beams. The fan and
        // stationary vanes have separate axial envelopes and never share a cap.
        Vector3 Exit(float a,float inset){
            var p=Neo19Skin(a,0);
            return c+V(p.x*(1-inset),p.y*(1-inset),p.z);
        }
        Grid(InletMetal,112,1,(u,v)=>Exit(Tau*u,(1-v)*.024f));
        Grid(0x33383c,112,6,(u,v)=>Vector3.Lerp(c+Neo19Skin(Tau*u,21),Exit(Tau*u,.024f),v));
        for(int i=0;i<36;i++){
            float a=Tau*i/36;
            Vector3 Vane(float u,float v){
                float r=Mathf.Lerp(.395f+.059f*u,.999f-.009f*u,v);
                float z=-.970f-.285f*u-.055f*v;
                return R(a+.095f*v+.078f*u-.027f*Mathf.Sin(Mathf.PI*u),z,r);
            }
            Grid(0x3e484d,3,4,Vane,true);
            Grid(0x2b3134,3,4,Vane);
        }
        foreach(int f in new[]{-1,1}){
            Vector3 BeamSkin(float u,float v,float face){
                float z=-3.361f+2.07f*u;
                float low=Mathf.Lerp(.578f,.796f,Mathf.InverseLerp(0,.29f,u))-.357f*Mathf.InverseLerp(.5f,1,u);
                float w=Mathf.Lerp(.024f,.106f,Mathf.InverseLerp(0,.236f,u));
                return c+V(face*w,f*Mathf.Lerp(low,.943f+.068f*u,v),z);
            }
            foreach(int h in new[]{-1,1})Grid(0x696968,14,2,(u,v)=>BeamSkin(u,v,h),h*f>0);
            Grid(Steel,1,5,(u,v)=>BeamSkin(0,v,2*u-1),f>0);
        }
    }

    // Lower and upper ordinates are measured from the engine axis. The
    // narrow crown sits entirely inside the fixed 5.48 to 6.07 m slat cuff.
    static readonly float[,] neo19Mount={
        {-5.70f,1.371f,1.481f,.017f},{-5.43f,1.226f,1.527f,.075f},
        {-4.99f,.979f,1.545f,.128f},{-4.53f,.762f,1.557f,.169f},
        {-4.08f,.719f,1.577f,.19f},{-3.69f,.668f,1.606f,.20f},
        {-3.35f,.566f,1.579f,.202f},{-3.04f,.665f,1.52f,.197f},
        {-2.76f,.846f,1.487f,.187f},{-2.28f,1.058f,1.442f,.178f},
        {-1.73f,1.151f,1.385f,.169f},{-1.18f,1.208f,1.342f,.15f},
        {-.768f,1.233f,1.314f,.103f},{-.537f,1.25f,1.259f,.015f}
    };
    void Neo19Mount(Vector3 c,bool low)
    {
        Vector3 Profile(float a,float k){
            int i=Mathf.Min(12,(int)k);
            float At(int j)=>Neo19Blend(neo19Mount[Mathf.Max(i-1,0),j],neo19Mount[i,j],
                neo19Mount[i+1,j],neo19Mount[Mathf.Min(i+2,13),j],k-i);
            float x=Mathf.Cos(a),y=Mathf.Sin(a);
            return c+V(At(3)*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.72f),
                Mathf.Lerp(At(1),At(2),.5f+.5f*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.656f)),At(0));
        }
        Grid(Al,low?8:36,low?8:52,(u,v)=>Profile(Tau*u,13*v));
        if(low)return;
        foreach(int end in new[]{0,13}){
            var p=(Profile(0,end)+Profile(Mathf.PI,end))*.5f;
            Grid(Al,36,1,(u,v)=>Vector3.Lerp(p,Profile(Tau*u,end),v),end==13);
        }
        foreach(float k in new[]{2f,4.5f,7.18f,8.95f,11f})
            Grid(Steel,36,1,(u,v)=>Profile(u*Tau,k+.024f*v)+V(.002f*Mathf.Cos(u*Tau),.002f*Mathf.Sin(u*Tau),0));
        // Lower heat shield and the two ventilation grilles, fitted to the
        // same curved attachment section as the fasteners.
        Grid(0x68625e,18,18,(u,v)=>Profile(4.12f+1.18f*u,1.10f+5.35f*v)-V(0,.003f,0));
        foreach(int side in new[]{-1,1}){
            Vector3 Cheek(float h,float k)=>Profile(side>0?h:Mathf.PI-h,k)+V(side*.003f,0,0);
            for(int j=0;j<8;j++){
                float station=3.25f+.079f*j;
                Grid(Guard,4,1,(u,v)=>Cheek(-.326f+.501f*u,station+.028f*v+.152f*u),side<0);
            }
            for(int j=0;j<15;j++){
                var p=Cheek(-.85f,2.06f+j*.26f);
                Rod(Steel,p-V(.004f*side,0,0),p,.006f,6);
            }
        }
    }

    void Neo19Panels(Vector3 c)
    {
        Vector3 On(float a,float k,float lift=.002f)=>c+Neo19Skin(a,k)+lift*V(Mathf.Cos(a),Mathf.Sin(a),0);
        // Both nacelles have a port and a starboard strake. Their tips end
        // at the aft fan-cowl joint. The two sides share the same incidence.
        foreach(int h in new[]{-1,1}){
            float A(float a)=>h>0?a:Mathf.PI-a;
            Vector3 Strake(float u,float v,float f){
                float k=Mathf.Lerp(7.87f-1.94f*u,5.28f+.146f*u,v);
                float a=A(.461f-.032f*v);
                var basePoint=On(a,k,-.011f);
                float lift=.408f*u*(1-.027f*v);
                float thick=.004f+.011f*(1-u)*Mathf.Sin(Mathf.PI*v);
                return basePoint+V(h*.835f*lift,.55f*lift+f*thick,0);
            }
            foreach(int f in new[]{-1,1})Grid(Cowl,8,13,(u,v)=>Strake(u,v,f),h*f<0);
            Grid(InletMetal,8,2,(u,v)=>Strake(u,0,2*v-1),h<0);
            Grid(Cowl,8,2,(u,v)=>Strake(u,1,2*v-1),h>0);
            Grid(Cowl,13,1,(u,v)=>Strake(1,u,2*v-1),h<0);
            // Reverser inspection doors. Insets and screws are projected
            // onto the moving-radius cowl instead of floating on flat plates.
            foreach(float k in new[]{.686f,-.731f}){
                Vector3 Hatch(float a,float r)=>On(A(k+.098f*r*Mathf.Cos(a)),3.178f+.32f*r*Mathf.Sin(a),.003f);
                Grid(Steel,28,1,(u,v)=>Hatch(Tau*u,1-.055f*v),h<0);
                for(int j=0;j<8;j++){
                    var p=Hatch(j*Tau/8,.872f);
                    Rod(Al,p-V(h*.004f,0,0),p,.004f,6);
                }
            }
            // Lower clamshell split, recessed latches and locking tabs.
            for(int j=0;j<4;j++){
                float kk=5.45f+.969f*j;
                Grid(Steel,5,2,(u,v)=>On(A(-1.495f+.126f*u),kk+.124f*v,.002f),h<0);
                Grid(Al,4,2,(u,v)=>On(A(-1.476f+.088f*u),kk+.023f+.078f*v,.004f),h<0);
                Grid(0x8b4235,2,2,(u,v)=>On(A(-1.476f+.017f*u),kk+.026f+.071f*v,.005f),h<0);
            }
        }
        // 438BR/448BR engine-oil access, AC figure 5-4-8-991-010. Both
        // engines have the access panel on the aircraft-right side.
        Vector3 Door(float u,float v)=>On(-.398f+.268f*u,6.92f+.89f*v,.0037f);
        foreach(int j in new[]{0,1}){
            Grid(Steel,9,1,(u,v)=>Door(u,.983f*j+.017f*v));
            Grid(Steel,1,9,(u,v)=>Door(.983f*j+.017f*u,v));
        }
        for(int j=0;j<7;j++){
            foreach(float h in new[]{.043f,.957f}){
                var p=Door(h,.064f+.145f*j);
                Rod(Al,p-V(.004f,0,0),p,.0045f,6);
            }
        }
        Grid(Guard,4,1,(u,v)=>On(-.312f+.102f*u,7.007f+.074f*v,.004f));
        Grid(Al,4,1,(u,v)=>On(-.301f+.08f*u,7.023f+.046f*v,.005f));
        // Rolled lip rivets, acoustic panel joints and internal service marks.
        for(int i=0;i<80;i++){
            float a=(i+.5f)*Tau/80;
            Rod(Steel,On(a,11.19f,-.001f),On(a,11.19f,.0018f),.0037f,5);
        }
        for(int k=0;k<16;k++){
            float a=Tau*k/16;
            Grid(0x525e68,1,6,(u,v)=>On(a+.003f*u,17.57f+1.36f*v,-.0017f));
        }
        for(int j=0;j<3;j++){
            float a=3.25f+j*.339f;
            Grid(0xad5539,4,1,(u,v)=>On(a+.061f*u,18.44f+.032f*v,-.002f));
            Grid(0xad5539,1,3,(u,v)=>On(a+.027f+.009f*u,18.313f+.282f*v,-.0022f));
        }
    }

    // 78-inch fan. Increasing chord runs aft and against the rotor's
    // positive-Z rotation. Sweep is strongest just inboard of the tip.
    internal static Vector3 Neo19Blade(float azimuth,float u,float v,float face)
    {
        float r=Mathf.Lerp(.238f,NeoFanRadius,v);
        float skew=.063f*Mathf.Sin(5.85f*v)-.108f*Mathf.Sin(3.1f*v)*v+.064f*v*v;
        float a=azimuth+skew-u*(.439f-.169f*v)-.033f*Mathf.Sin(Mathf.PI*u);
        float h=.0018f+(.012f-.008f*v)*Mathf.Sin(Mathf.PI*u);
        float z=-.226f-.074f*v-.09f*v*v-.337f*u+.046f*Mathf.Sin(Mathf.PI*u);
        return V(r*Mathf.Cos(a),r*Mathf.Sin(a),z+face*h);
    }
    void Neo19Rotor(Vector3 c)
    {
        for(int i=0;i<Neo19Blades;i++){
            Vector3 Blade(float u,float v,float f)=>c+Neo19Blade(i*Tau/Neo19Blades,u,v,f);
            Grid(0x32383e,7,18,(u,v)=>Blade(u,v,1));
            Grid(0x23282f,7,18,(u,v)=>Blade(u,v,-1),true);
            // Titanium sheaths wrap around the leading edges. Keep the
            // radial tip clear of the casing even as the rotor turns.
            Grid(InletMetal,2,18,(u,v)=>Blade(.051f*u,v,1)+Vector3.forward*.0016f);
            Grid(Al,1,18,(u,v)=>Blade(0,v,2*u-1));
            Grid(0x4a5159,1,18,(u,v)=>Blade(1,v,2*u-1),true);
            Grid(Steel,7,1,(u,v)=>Blade(u,1,2*v-1),true);
        }
        Vector3 Hub(float a,float z,float r)=>c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),z);
        float Nose(float r)=>.045f-.534f*r-1.825f*r*r;
        Grid(0x1e2329,80,14,(u,v)=>Hub(Tau*u,Nose(.252f*v),.252f*v),true);
        Grid(Steel,80,1,(u,v)=>Hub(Tau*u,Mathf.Lerp(-.217f,Nose(.252f),v),.252f));
        Grid(0x24292e,80,1,(u,v)=>Hub(Tau*u,Mathf.Lerp(-.829f,-.217f,v),.252f));
        Grid(0x1f2326,80,1,(u,v)=>Hub(Tau*u,-.829f,.252f*v));
        for(int i=0;i<Neo19Blades;i++){
            float a=Tau*(i+.5f)/Neo19Blades;
            Rod(0x70747a,Hub(a,-.219f,.245f),Hub(a,-.212f,.254f),.0053f,6);
        }
        // Compact comma-shaped spinner mark, following the conical surface.
        Grid(White,86,2,(u,v)=>{
            float r=.011f+.14f*u*u+(v-.5f)*(.01f+.024f*Mathf.Sin(Mathf.PI*u));
            return Hub(.19f+Tau*1.131f*(1-u),Nose(r)+.0024f,r);
        });
    }

    internal void Neo19CowlHull(int s)
    {
        var c=Neo19Centre(s)+V(0,0,NeoWing);
        // The convex envelope excludes the strakes and overlapping pylon.
        // Keep the lip's y-dependent longitudinal coordinate in the final row.
        // 7 x 16 = 112 inputs, at most 220 triangular hull faces.
        int[] stations={0,4,7,11,14};
        ContactHull("Cowl hull "+s,stations.Length+2,16,(row,i)=>{
            float a=i*Tau/16;
            if(row<2){
                float r=row==0?.037f:.455f;
                return c+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,row==0?-4.54f:-3.79f);
            }
            return c+Neo19Skin(a,stations[row-2]);
        });
    }
    void Neo19LowEngine(int s)
    {
        var c=Neo19Centre(s)+V(0,0,NeoWing);
        void Surface(int key,int[] rings){
            Grid(key,20,rings.Length-1,(u,v)=>c+Neo19Skin(u*Tau,rings[Mathf.RoundToInt(v*(rings.Length-1))]));
        }
        Surface(Cowl,new[]{0,3,5,7,9,11});
        Surface(InletMetal,new[]{11,13,14,16});
        Surface(Dark,new[]{16,19});
        Grid(0x151a20,20,1,(u,v)=>c+Neo19Skin(u*Tau,19)*v,true);
        Grid(0x292c2d,20,1,(u,v)=>c+Neo19Skin(u*Tau,0)*v);
        Grid(0x777471,16,5,(u,v)=>{
            float z,r;
            switch(Mathf.RoundToInt(v*5)){
                case 0:z=-4.54f;r=.037f;break;
                case 1:z=-3.79f;r=.318f;break;
                case 2:z=-3.79f;r=.455f;break;
                case 3:z=-3.56f;r=.516f;break;
                case 4:z=-3.43f;r=.61f;break;
                default:z=-2.69f;r=.79f;break;
            }
            return c+V(r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u),z);
        });
        Neo19Mount(c,true);
    }
}
