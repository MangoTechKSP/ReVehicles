using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[,] rampsC=new Transform[4,2];
    readonly Transform[,] spillC=new Transform[4,2],bucketsC=new Transform[4,2];
    readonly Transform[] engineCoreC=new Transform[4],plumeC=new Transform[4];
    readonly Material[] heatC=new Material[4];
    readonly float[] fanClockC=new float[4];
    internal int ReheatC;
    internal float ReverseC;
    Texture2D plumeMapC;

    void EnginesC(int side)
    {
        float[] intakeStations={34.59f,35.64f};
        for(int slot=0;slot<2;slot++){
            int i=side<0?1-slot:2+slot;
            float x=ConcordeSystems.Arm(i),at=intakeStations[slot],axis=-1.797f;
            var inlet=C(side*x,axis,at);
            Begin("Olympus 593 intake and nacelle "+(i+1),root,inlet);
            Vector3 D(float u,float v,float station,float w=1,float h=1)
            {
                float curl=Mathf.Pow(Mathf.Abs(u*v),8)*ConcordeSystems.Smooth((station-at)*.62f);
                float rise=.17f*ConcordeSystems.Smooth((station-43.6f)/4.9f);
                return C(side*x+.771f*u*w*(1-.045f*curl),axis+.777f*v*h*(1-.058f*curl)+rise,station);
            }
            for(int f=-1;f<=1;f+=2){
                int wall=f;
                Grid(NacelleC,39,9,(u,v)=>{
                    float shape=ConcordeSystems.Smooth(Mathf.InverseLerp(0,.84f,u));
                    return D(wall,2*v-1,Mathf.Lerp(at+(wall==side?.325f:0),48.22f,u),
                        Mathf.Lerp(1.037f,.939f,shape),Mathf.Lerp(.93f,.994f,shape));
                },f<0);
                Grid(NacelleC,38,14,(u,v)=>D(2*v-1,wall,Mathf.Lerp(at,48.22f,u),1,
                    Mathf.SmoothStep(.93f,.994f,u)),f>0);
                Grid(0x50595b,27,10,(u,v)=>D(.936f*wall,(2*v-1)*.946f,at+.033f+u*3.13f),f>0);
                Grid(0x555c60,27,10,(u,v)=>D((2*v-1)*.939f,.923f*wall,at+u*3.16f),f<0);
            }
            for(int f=-1;f<=1;f+=2){
                int wall=f;
                Grid(0x9da6a5,7,17,(u,v)=>D(wall*(1.038f-u*.103f),2*v-1,at+.029f*u+(wall==side?.325f*(1-u):0)),wall<0);
                Grid(0x8d9899,7,24,(u,v)=>D(2*v-1,wall*(.932f-.010f*u),at+.036f*u),wall>0);
            }
            for(int k=0;k<=5;k++){
                float d=Mathf.Lerp(at+.88f,47.73f,k/5f);
                Grid(0x9ba1a0,28,2,(u,v)=>D(2*u-1,-1.009f,d+.014f*v),false);
            }
            Vector3 Core(float angle,float d,float r)=>C(side*x+r*Mathf.Cos(angle),axis+r*Mathf.Sin(angle),d);
            Grid(0x8d9694,64,31,(u,v)=>{
                float a=Tau*u,c=Mathf.Cos(a),s=Mathf.Sin(a);
                float p=Mathf.Max(Mathf.Abs(c),Mathf.Abs(s));
                return Vector3.Lerp(C(side*x+.732f*c/p,axis+.768f*s/p,47.62f),Core(a,49.82f,.628f),v);
            });
            Grid(0x626763,72,16,(u,v)=>Core(Tau*u,Mathf.Lerp(49.79f,50.33f,v),Mathf.Lerp(.635f,.605f,v)),true);
            Grid(0x30352e,68,22,(u,v)=>Core(Tau*u,Mathf.Lerp(49.81f,51.70f,v),Mathf.Lerp(.510f,.394f,v)));
            for(int shell=0;shell<2;shell++){
                int half=shell;
                float upper=half==0?1:-1;
                var hinge=Core(upper*Mathf.PI*.5f,50.12f,.590f);
                bucketsC[i,half]=Begin("Olympus TRA28 bucket "+(i+1)+" "+half,root,hinge);
                foreach(int face in new[]{-1,1})
                    Grid(face<0?0x565954:0x91938b,37,29,(u,v)=>{
                        float angle=(half*Mathf.PI)+Mathf.Lerp(.016f,Mathf.PI-.016f,u);
                        float d=Mathf.Lerp(50.08f,51.96f,v)-.084f*Mathf.Cos(angle)*Mathf.Cos(angle)*v;
                        float r=Mathf.Lerp(.619f,.548f,v)+.017f*face+.026f*Mathf.Sin(Mathf.PI*v);
                        return Core(angle,d,r);
                    },face>0);
                for(int j=0;j<14;j++){
                    float angle=(half*Mathf.PI)+Mathf.PI*(j+.034f)/14;
                    Grid(0x777a73,2,16,(u,v)=>Core(angle+.009f*u,Mathf.Lerp(50.62f,51.92f,v),Mathf.Lerp(.635f,.564f,v)),true);
                }
                foreach(float a in new[]{half*Mathf.PI,(half+1)*Mathf.PI})
                    Rod(0x60665e,Core(a,50.16f,.626f),Core(a,51.91f,.568f),.018f,13);
            }
            for(int q=0;q<2;q++){
                float start=at+.18f+1.348f*q;
                var center=D(0,.824f,start);
                rampsC[i,q]=Begin("Olympus intake ramp "+(i+1)+" "+q,root,center);
                Grid(0x909698,17,17,(u,v)=>D((2*u-1)*.910f,.824f-.085f*v,start+(1.31f-.144f*q)*v),true);
                for(int j=-1;j<=1;j++)
                    Rod(0x616d70,D(.422f*j,.821f,start),D(.422f*j,.754f,start+1.179f),.014f,12);
                var spill=D(0,-.997f,start+.159f);
                spillC[i,q]=Begin("Olympus auxiliary inlet and spill door "+(i+1)+" "+q,root,spill);
                Grid(NacelleC,18,9,(u,v)=>D((2*u-1)*.650f,-1.000f,start+.16f+.586f*v));
                Rod(0x7c817c,D(-.653f,-1.008f,start+.754f),D(.653f,-1.008f,start+.754f),.013f,12);
            }
            var fan=C(side*x,axis,at+3.37f);
            engineCoreC[i]=Begin("Olympus low pressure compressor "+(i+1),root,fan);
            Rod(0x363b3b,fan+Vector3.forward*.178f,fan-Vector3.forward*.352f,.181f,25);
            for(int j=0;j<32;j++){
                float a=Tau*j/32;
                Grid(0x4b5455,5,4,(u,v)=>Core(a+.183f*v+.079f*u,at+3.39f+.22f*v-.15f*u,Mathf.Lerp(.158f,.658f,u)));
            }
            var exhaust=C(side*x,axis,51.96f);
            Begin("Olympus flameholder "+(i+1),root,exhaust);
            int heat=0x2000521+i;
            heatC[i]=Paint(heat);
            heatC[i].EnableKeyword("_EMISSION");
            heatC[i].SetColor("_EmissionColor",Color.black);
            RbCap(heat,Core(0,51.358f,0),41,a=>Core(a,51.356f,.546f),false);
            for(int j=0;j<24;j++){
                float a=Tau*j/24;
                Rod(0x8f8278,Core(a,51.223f,.246f),Core(a+.024f,51.214f,.548f),.010f,10);
            }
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
                var center=V(0,0,-2.41f*t);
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
            float nozzle=ConcordeSystems.NozzleAngle(n,ramp,hot,ReverseC);
            bucketsC[i,0].localRotation=Quaternion.Euler(-nozzle,0,0);
            bucketsC[i,1].localRotation=Quaternion.Euler(nozzle,0,0);
            heatC[i].SetColor("_EmissionColor",new Color(.392f,.104f,.025f)*(hot?1.51f:.22f*n*n));
            if(plumeC[i].gameObject.activeSelf!=hot)plumeC[i].gameObject.SetActive(hot);
            if(hot)plumeC[i].localScale=V(.948f+.041f*Mathf.Sin(fanClockC[i]),1,
                .95f+.239f*n+.035f*Mathf.Cos(fanClockC[i]));
        }
    }
}
