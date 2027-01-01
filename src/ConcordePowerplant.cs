using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[,] rampsC=new Transform[4,2];
    readonly Transform[,] spillC=new Transform[4,2],bucketsC=new Transform[4,2];
    readonly Transform[] primaryC=new Transform[4],engineCoreC=new Transform[4],plumeC=new Transform[4];
    readonly Material[] heatC=new Material[4];
    readonly float[] fanClockC=new float[4];
    internal int ReheatC;
    internal float ReverseC;
    Texture2D plumeMapC;

    // Production Olympus installation. Distances increase aft from the nose.
    // The top and bottom lips share the sweep of the common centre splitter.
    const float Axis593=ConcordeSystems.Axis593, Hinge593=ConcordeSystems.BucketPivot;
    static float Lip593(float x)=>ConcordeSystems.IntakeStation(x);
    void EnginesC(int side)
    {
        for(int slot=0;slot<2;slot++){
            int i=side<0?1-slot:2+slot;
            float x=side*ConcordeSystems.Arm(i),at=Lip593(x);
            Begin("Olympus 593 intake and nacelle "+(i+1),root,C(x,Axis593,at));
            // Rounded corners develop downstream of the knife-edge mouth.
            Vector3 D(float u,float v,float d,float inset=0)
            {
                float t=Mathf.Clamp01((d-at)/3.45f);
                float roll=ConcordeSystems.Smooth((d-39.8f)/4.8f);
                float radius=.018f+.104f*t+.165f*roll;
                float half=.769f-inset;
                float roof=Mathf.Lerp(-1.278f,-1.088f,ConcordeSystems.Smooth((d-36)/8));
                float keel=-2.378f-.219f*ConcordeSystems.Smooth(t)+.044f*roll;
                float high=.5f*(roof-keel)-inset;
                float ax=Mathf.Abs(u)*half,ay=Mathf.Abs(v)*high;
                var corner=new Vector2(Mathf.Max(0,ax-half+radius),Mathf.Max(0,ay-high+radius));
                if(corner.magnitude>radius){
                    corner-=corner.normalized*radius;
                    ax-=corner.x;ay-=corner.y;
                }
                return C(x+Mathf.Sign(u)*ax,(roof+keel)*.5f+Mathf.Sign(v)*ay,d);
            }
            float Lip(float u,float v)=>Lip593(x+.769f*u)+.471f*(1-v);
            for(int k=0;k<4;k++){

                bool vertical=k<2,flip=k==0||k==3;
                int sign=k%2==0?-1:1;
                float U(float t)=>vertical?sign:2*t-1;
                float Vv(float t)=>vertical?2*t-1:sign;
                Vector3 Skin(float t,float d,float inset=0)=>D(U(t),Vv(t),d,inset);
                float Start(float t)=>Lip(U(t),Vv(t));
                void Course(float first,float last,int color,int sections,bool fromLip=false){
                    Grid(color,sections,32,(u,v)=>Skin(v,Mathf.Lerp(fromLip?Start(v):first,last,u)),flip);
                }
                Course(0,38.60f,NacelleC,12,true);
                Course(38.60f,40.25f,NacelleC,6);
                Course(40.25f,43.230f,NacelleC,22);
                Course(43.230f,44.740f,0xafa99c,8);
                Grid(0x383c3e,15,32,(u,v)=>Skin(v,Mathf.Lerp(Start(v)+.067f,at+2.78f,u),.061f),!flip);
                Grid(0xb8bdbd,6,32,(u,v)=>Skin(v,Start(v)+.067f*u,.061f*u),!flip);
                Grid(0x8b918f,2,32,(u,v)=>Skin(v,Start(v)+u*.066f,-.003f),flip);
                // Inspection joints, latches and doublers.
                foreach(float station in new[]{38.6f,40.25f,40.77f,41.61f,42.46f,43.12f,43.230f,44.170f})
                    Grid(station<43?0x8c9497:0x655f55,1,26,(u,v)=>Skin(v,station+.014f*u,-.005f),flip);
                if(vertical&&sign*side==(slot==0?-1:1)){
                    foreach(float q in new[]{.22f,.73f}){
                        Grid(0x909699,31,1,(u,v)=>Skin(q+.006f*v,Mathf.Lerp(39.2f,43.230f,u),-.005f),flip);
                        for(int j=0;j<8;j++)
                            Box(0x757a79,Skin(q+.023f,39.6f+j*.478f,-.009f),V(.014f,.031f,.097f));
                    }
                }
            }
            // A continuous saddle laps the wing underside as the delta flexes.
            foreach(int s in new[]{-1,1}){
                Grid(NacelleC,28,4,(u,v)=>{
                    float d=Mathf.Lerp(Lip(s,.92f)+.23f,44.38f,u);
                    var sill=D(s,.86f,d);
                    float top=-.919f-.08f*Mathf.Sin(Mathf.PI*u);
                    return Vector3.Lerp(sill,C(x+s*.571f,top,d),v);
                },s<0);
            }
            // Continuous diffuser into the circular compressor, no open corners.
            Vector3 Core(float a,float d,float r)=>C(x+r*Mathf.Cos(a),Axis593+r*Mathf.Sin(a),d);
            Vector3 Square(float a,float d,float inset){
                float u=Mathf.Cos(a),v=Mathf.Sin(a),m=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));
                return D(u/m,v/m,d,inset);
            }
            Grid(0x3e4243,96,10,(u,v)=>Vector3.Lerp(Square(Tau*u,at+2.78f,.061f),Core(Tau*u,at+4.04f,.598f),v));
            for(int q=0;q<2;q++){
                float start=at+.42f+q*1.11f;
                var center=D(0,.818f,start);
                rampsC[i,q]=Begin("Olympus intake ramp "+(i+1)+" "+q,root,center);
                Grid(0x7c8281,12,6,(u,v)=>D(1.80f*u-.90f,Mathf.Lerp(.819f,.719f,v),start+1.09f*v),true);
                for(int j=-1;j<=1;j++)
                    Rod(0x515656,D(.422f*j,.818f,start),D(.422f*j,.712f,start+1.081f),.012f,9);
                var spill=D(0,-1.002f,38.63f+q*.812f);
                spillC[i,q]=Begin("Olympus auxiliary inlet and spill door "+(i+1)+" "+q,root,spill);
                Box(0x666d70,spill+V(0,0,-.352f),V(1.152f,.024f,.706f));
                Box(0xc3c6c4,spill+V(0,-.015f,-.352f),V(1.119f,.017f,.675f));
            }
            // The stationary annulus is slightly wider than the moving disc.
            // An overlap behind the ramps keeps daylight out of the diffuser.
            Grid(0x2d3031,72,6,(u,v)=>Core(Tau*u,at+3.96f+v*.36f,.595f));
            Rod(0x181b1d,Core(0,at+4.33f,0),Core(0,at+4.36f,0),.694f,64);
            var fan=Core(0,at+4.12f,0);
            engineCoreC[i]=Begin("Olympus low pressure compressor "+(i+1),root,fan);
            Rod(0x161a1c,fan-V(0,0,.1f),fan-V(0,0,.14f),.631f,48);
            Rod(0x555c5d,fan+Vector3.forward*.152f,fan-Vector3.forward*.093f,.186f,28);
            Grid(0x505758,40,12,(u,v)=>Core(Tau*u,at+3.846f+.128f*v,.025f+.161f*Mathf.Sqrt(v)),true);
            Rod(0x262a2b,Core(0,at+3.839f,0),Core(0,at+3.851f,0),.025f,18);
            for(int j=0;j<36;j++){
                float a=Tau*j/36;
                Grid(j%2==0?0x515656:0x5d6261,5,5,(u,v)=>Core(a+.139f*v+.227f*u,
                    at+4.03f+.108f*v-.014f*u-.014f*Mathf.Sin(v*Mathf.PI),Mathf.Lerp(.165f,.610f,u)));
                Grid(0x858786,5,1,(u,v)=>Core(a+.008f*v+.227f*u,at+4.029f-.014f*u,Mathf.Lerp(.187f,.588f,u)));
            }
            // Metal heat shield transitions to a circular shroud. Leave the
            // annulus ahead of the secondary buckets open to entrained air.
            Begin("Olympus secondary duct "+(i+1),root,Core(0,44.81f,0));
            Grid(0x8e8579,80,15,(u,v)=>Vector3.Lerp(Square(Tau*u,44.740f,0),Core(Tau*u,46.190f,.754f),v),true);
            Grid(0x585552,80,4,(u,v)=>Core(Tau*u,46.190f+.12f*v,.754f-.035f*v),true);
            Grid(0x3e3835,80,8,(u,v)=>Core(Tau*u,45.320f+.99f*v,.648f+.071f*v));
            for(int j=0;j<48;j++){
                float a=Tau*j/48;
                var p=Core(a,46.165f,.756f);
                Rod(0x57514b,p,p+V(Mathf.Cos(a)*.006f,Mathf.Sin(a)*.006f,0),.011f,6);
            }
            foreach(int cheek in new[]{-1,1}){
                Grid(0x504d4b,11,22,(u,v)=>{
                    float a=Mathf.Lerp(-1.02f,1.02f,v)+(cheek>0?0:Mathf.PI);
                    return Core(a,46.189f+u*(.826f-.495f*Mathf.Abs(Mathf.Sin(a))),.754f+.011f*u);
                });
                Grid(0x736e68,11,22,(u,v)=>{
                    float a=Mathf.Lerp(-1.02f,1.02f,v)+(cheek>0?0:Mathf.PI);
                    return Core(a,46.189f+u*(.826f-.495f*Mathf.Abs(Mathf.Sin(a))),.741f+.011f*u);
                },true);
                var pin=C(x+cheek*.691f,Axis593,Hinge593);
                Rod(0x353436,pin,pin+V(cheek*.076f,0,0),.151f,28);
                Rod(0x8d8882,pin+V(cheek*.076f,0,0),pin+V(cheek*.079f,0,0),.093f,24);
                for(int j=0;j<8;j++){
                    float a=Tau*j/8;
                    var stud=pin+V(cheek*.078f,.115f*Mathf.Cos(a),.115f*Mathf.Sin(a));
                    Rod(0x99948d,stud,stud+V(.005f*cheek,0,0),.013f,6);
                }
            }
            // Scalloped inner cheek plates, silver heads and transverse seals.
            foreach(int sign in new[]{-1,1}){
                float start=sign==1?0:Mathf.PI;
                for(int t=-1;t<=1;t+=2){
                    Vector3 Flank(float u,float v){
                        float a=start+t*(.08f+.64f*u);
                        return Core(a,46.194f+(.62f-.14f*u)*v,.71f-.037f*Mathf.Sin(v*Mathf.PI));
                    }
                    Grid(0x443f3d,14,6,(u,v)=>Flank(u,v),t<0);
                    for(int k=0;k<6;k++){
                        var head=Flank(.14f+.141f*k,.56f);
                        Rod(0x878078,head,head+V(-sign*.008f,0,0),.016f,7);
                    }
                }
            }
            int heat=0x2000521+i;
            // Shoulder blocks around the individual primary nozzle actuators.
            for(int j=0;j<18;j++){
                float a=Tau*(j+.25f)/18;
                var p=Core(a,46.21f,.588f);
                Box(0x655e55,p,V(.076f,.115f,.112f),Quaternion.Euler(0,0,a*Mathf.Rad2Deg));
                Rod(0xb4a58e,p-V(0,0,.055f),p-V(0,0,.068f),.016f,8);
            }
            heatC[i]=Paint(heat);
            heatC[i].color=new Color(.048f,.044f,.039f);
            heatC[i].EnableKeyword("_EMISSION");
            heatC[i].SetColor("_EmissionColor",Color.black);
            Rod(heat,Core(0,44.819f,0),Core(0,44.850f,0),.591f,64);
            Grid(0x292929,80,9,(u,v)=>Core(Tau*u,Mathf.Lerp(44.830f,45.655f,v),.579f));
            for(int j=0;j<32;j++){
                float a=Tau*j/32;
                Grid(j%2==0?0x4d4841:0x433f3a,3,4,(u,v)=>Core(a+.138f*u+.185f*v,44.885f+.09f*v,.148f+.417f*u),true);
            }
            foreach(float r in new[]{.095f,.158f,.292f,.487f}){
                Grid(0x71685c,64,3,(u,v)=>Core(Tau*u,45.045f+.019f*v,r-.014f*v),true);
            }
            Grid(0x605b51,54,5,(u,v)=>Core(u*Tau,44.968f+.046f*v,.182f+.006f*v));
            for(int j=0;j<28;j++){
                float a=Tau*j/28;
                Rod(0x887e6c,Core(a,44.994f,.186f),Core(a,45.005f,.186f),.008f,6);
            }
            Rod(0x535151,Core(0,44.828f,0),Core(0,44.952f,0),.088f,24);
            for(int j=0;j<12;j++){
                float a=Tau*j/12;
                Rod(0x514d46,Core(a,44.980f,.147f),Core(a+.024f,45.030f,.555f),.009f,7);
            }
            // 18 actuator/follower pairs on one transform per engine.
            primaryC[i]=Begin("Olympus primary nozzle "+(i+1),root,Core(0,45.81f,0));
            for(int j=0;j<36;j++){
                float a=Tau*j/36;
                bool driven=(j&1)==0;
                int shade=driven?0x827b72:0x57524f;
                float Rad(float v)=>Mathf.Lerp(.589f,driven?.478f:.473f,v);
                Grid(shade,5,6,(u,v)=>Core(a+.176f*u,45.570f+.777f*v,Rad(v)));
                Grid(0x504f4c,5,6,(u,v)=>Core(a+.176f*u,45.570f+.777f*v,Rad(v)+.024f),true);
                Grid(0xb8a997,5,1,(u,v)=>Core(a+.176f*u,46.347f,Rad(1)+.024f*v));
                if(!driven)continue;
                float mid=a+.088f;
                Rod(0x45433f,Core(mid,45.926f,.59f),Core(mid,46.324f,.539f),.036f,9);
                Rod(0xa79d8f,Core(mid,46.287f,.541f),Core(mid,46.350f,.531f),.022f,8);
            }
            for(int half=0;half<2;half++){
                int sign=half==0?1:-1;
                var hinge=Core(0,Hinge593,0);
                bucketsC[i,half]=Begin("Olympus TRA28 bucket "+(i+1)+" "+half,root,hinge);
                // Scalloped lips terminate on the reverse closure plane. The
                // halves meet across the diameter when rotated to the stop.
                Vector3 Leaf(float u,float v,float inset=0){
                    float a=Mathf.Lerp(.018f,Mathf.PI-.018f,u);
                    float s=Mathf.Sin(a),c=Mathf.Cos(a);
                    float radius=.721f+.013f*Mathf.Sin(v*Mathf.PI)+inset;
                    float d=Hinge593+Mathf.Lerp(-.241f,.721f*1.30323f,v)*s;
                    return C(x+radius*c,Axis593+sign*radius*s,d);
                }
                Grid(0x554e47,56,17,(u,v)=>Leaf(u,v),sign>0);
                Grid(0x302f2d,56,17,(u,v)=>Leaf(u,v,-.018f),sign<0);
                foreach(float q in new[]{0f,1f}){
                    Grid(0xa49b8a,56,2,(u,v)=>Leaf(u,q,-.018f*v),(sign>0)==(q>0));
                    Grid(0x887c69,56,1,(u,v)=>Leaf(u,q+(q==0?1:-1)*v*.016f,.0012f),sign>0);
                }
                for(int j=1;j<25;j++){
                    float p=j/25f;
                    Grid(j%4==0?0x847665:0x5c554d,1,11,(u,v)=>Leaf(p+.002f*u,v,.0018f),sign>0);
                    Grid(0x46413a,1,11,(u,v)=>Leaf(p+.004f*u,v,-.020f),sign<0);
                }
                foreach(float q in new[]{.16f,.77f}){
                    Grid(0x756a5c,42,1,(u,v)=>Leaf(u,q+v*.008f,.0014f),sign>0);
                    for(int j=0;j<25;j++){
                        float t=.035f+.93f*j/24;
                        Rod(0x9b907e,Leaf(t,q,.001f),Leaf(t,q,.004f),.008f,6);
                    }
                }
                foreach(float edge in new[]{.116f,.884f}){
                    var p=Leaf(edge,.22f,-.023f);
                    var e=Leaf(edge,.863f,-.023f);
                    var vane=V(edge<.5f?-.146f:.146f,-sign*.031f,0);
                    Panel(0x948c7c,p,e,e+vane*.67f,p+vane,true);
                }
            }
            var exhaust=Core(0,47.685f,0);
            plumeC[i]=Begin("Olympus reheat plume "+(i+1),root,exhaust);
            BuildPlumeC(plumeC[i]);
            plumeC[i].gameObject.SetActive(false);
        }
        Flush();
    }

    void BuildPlumeC(Transform plume)
    {
        if(!plumeMapC){
            const int w=192,h=64;
            var pixels=new Color32[w*h];
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++){
                float t=x/(float)(w-1),r=2*y/(float)(h-1)-1;
                float edge=1-ConcordeSystems.Smooth(Mathf.Abs(r));
                float fall=Mathf.Pow(1-t,1.95f)*ConcordeSystems.Smooth(t/.028f);
                float diamond=.68f+.32f*Mathf.Pow(.5f+.5f*Mathf.Cos(Tau*(t*5.16f-Mathf.Abs(r)*.55f)),2.6f);
                float core=Mathf.Exp(-r*r*13)*(1-t);
                var color=Color.Lerp(new Color(.33f,.425f,.69f),new Color(1,.613f,.359f),core);
                color.a=fall*edge*diamond*.70f;
                pixels[x+y*w]=color;
            }
            plumeMapC=new Texture2D(w,h,TextureFormat.RGBA32,true){
                name="Olympus reheat gradients",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
            };
            plumeMapC.SetPixels32(pixels);plumeMapC.Apply(true,true);
            seatMaps.Add(plumeMapC);
        }
        var glow=Paint(0x7203671);
        glow.shader=Shader.Find("Legacy Shaders/Particles/Additive")??Shader.Find("Particles/Additive")??glow.shader;
        glow.mainTexture=plumeMapC;
        glow.color=new Color(1,.92f,.86f,.45f);
        if(glow.HasProperty("_TintColor"))glow.SetColor("_TintColor",new Color(1,.83f,.64f,.38f));
        glow.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glow.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.One);
        glow.SetInt("_ZWrite",0);
        glow.renderQueue=3020;
        const int planes=5,parts=24,strip=2*(parts+1);
        var verts=new Vector3[planes*strip];
        var uv=new Vector2[verts.Length];
        var tri=new int[planes*parts*6];
        for(int plane=0;plane<planes;plane++){
            float angle=Mathf.PI*plane/planes;
            var across=V(Mathf.Cos(angle),Mathf.Sin(angle),0);
            for(int j=0;j<=parts;j++){
                float t=j/(float)parts;
                float radius=Mathf.Lerp(.438f,.18f,t)*(.948f+.052f*Mathf.Sin(Tau*5.15f*t));
                var center=V(0,0,.81f-3.22f*t);
                int n=plane*strip+j*2;
                verts[n]=center-across*radius;verts[n+1]=center+across*radius;
                uv[n]=new Vector2(t,0);uv[n+1]=new Vector2(t,1);
                if(j==parts)continue;
                int at=(plane*parts+j)*6;
                tri[at]=n;tri[at+1]=n+1;tri[at+2]=n+2;
                tri[at+3]=n+1;tri[at+4]=n+3;tri[at+5]=n+2;
            }
        }
        var mesh=new Mesh{name="Olympus reheat plume"};
        mesh.vertices=verts;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateBounds();
        plume.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=plume.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=glow;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }

    void PoseOlympusC(float dt)
    {
        float ramp=ConcordeSystems.Ramp(MachC);
        for(int i=0;i<4;i++){
            float n=jumboN1[i];
            rampsC[i,0].localRotation=Quaternion.Euler(-5.75f*ramp,0,0);
            rampsC[i,1].localRotation=Quaternion.Euler(-15.35f*ramp,0,0);
            spillC[i,0].localRotation=Quaternion.Euler(27*ConcordeSystems.Smooth(n*(1-MachC)*1.71f),0,0);
            spillC[i,1].localRotation=Quaternion.Euler(18*ConcordeSystems.Smooth((MachC-1.08f)*1.82f),0,0);
            fanClockC[i]=Mathf.Repeat(fanClockC[i]+n*14200*dt,360);
            engineCoreC[i].localRotation=Quaternion.Euler(0,0,fanClockC[i]);
            bool hot=(ReheatC&(1<<i))!=0;
            float nozzle=ConcordeSystems.BucketDegrees(MachC,ReverseC);
            float aperture=.925f+.093f*ConcordeSystems.NozzleArea(n,ramp,hot,0);
            primaryC[i].localScale=V(aperture,aperture,1);
            bucketsC[i,0].localRotation=Quaternion.Euler(-nozzle,0,0);
            bucketsC[i,1].localRotation=Quaternion.Euler(nozzle,0,0);
            heatC[i].SetColor("_EmissionColor",new Color(.392f,.104f,.025f)*(hot?1.51f:.22f*n*n));
            if(plumeC[i].gameObject.activeSelf!=hot)plumeC[i].gameObject.SetActive(hot);
            if(hot)plumeC[i].localScale=V(.948f+.041f*Mathf.Sin(fanClockC[i]),1,
                .95f+.239f*n+.035f*Mathf.Cos(fanClockC[i]));
        }
    }
}
