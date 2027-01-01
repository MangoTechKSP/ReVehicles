using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class Jet
{
    // Positions are measured from each model's fan pivot to its core nozzle,
    // not the shorter cold bypass duct. The two Olympus pairs already have
    // reference points at the buckets, independent of the spinning rotors.
    sealed class ExhaustPort
    {
        internal Transform anchor;
        internal float radius,plug,phase,lastN,lastAxial;
        internal bool lastReheat;
        internal MeshRenderer core,wake;
        internal Mesh flow;
        internal Vector3[] points;
    }

    ExhaustPort[] exhaustPorts;
    Material exhaustLight,exhaustMist;
    Texture2D exhaustHeatMap,exhaustWakeMap;
    MaterialPropertyBlock exhaustTint;
    int exhaustTintId,exhaustColorId,exhaustUVId;
    float exhaustClock;
    internal int ExhaustCount=>exhaustPorts==null?0:exhaustPorts.Length;
    internal int ExhaustActiveCount {get;private set;}

    ExhaustPort ExhaustStation(int i)
    {
        // Each anchor stays live for external effects. Its local -Z is aft.
        // Parent it to the flexible pylon/spar, never to the animated fan.
        ExhaustPort Port(Transform datum,float length,float radius,float plug,float dy=0)
        {
            var anchor=new GameObject("RVExhaust"+(i+1)).transform;
            anchor.SetParent(datum.parent,false);
            anchor.localPosition=datum.localPosition+V(0,dy,-length);
            anchor.gameObject.layer=datum.gameObject.layer;
            return new ExhaustPort{anchor=anchor,radius=radius,plug=plug,phase=i*.371f};
        }
        if(concorde)return Port(plumeC[i],0,.455f,.04f);
        if(a388)return Port(fans388[i],7.63f,.715f,.28f);
        if(jumbo)return intercontinental?Port(rbFan[i],5.847f,.555f,.38f):Port(rbFan[i],5.074f,.898f,.04f);
        if(a333)return Port(fan333[i],6.103f,.663f,.40f);
        if(dreamliner)return Port(fan789[i],6.123f,.724f,.36f);
        if(b777)return short777?Port(fans77w[i],6.34f,.688f,.34f):Port(fans77w[i],7.35f,.745f,.36f);
        if(b767)return Port(fans763[i],5.293f,.523f,.41f);
        if(sevenFiftySeven)return Port(rotor757[i],5.238f,.586f,.43f);
        Transform fan=fans[i].pivot;
        if(original)return Port(fan,OriginalCenter(1).z-3.92f,.364f,.04f,OriginalPipeY-OriginalCenter(1).y);
        if(clSeries)return Port(fan,3.14f,.378f,.46f);
        if(ng)return Port(fan,2.421f,.409f,.44f);
        if(classic)return Port(fan,5.26f,.606f,.04f,-.02f);
        if(a319n||xlr)return Port(fan,3.79f,.44f,.72f);
        if(ceo)return Port(fan,4.062f,.325f,.35f);
        if(neo)return Port(fan,2.71f,.474f,.54f);
        return Port(fan,2.42f,.430f,.48f);
    }

    static Shader ExhaustShader(bool additive)
    {
        string[] names=additive
            ?new[]{"Legacy Shaders/Particles/Additive","KSP/Particles/Additive","Particles/Additive"}
            :new[]{"Legacy Shaders/Particles/Alpha Blended","KSP/Particles/Alpha Blended","Particles/Alpha Blended","Sprites/Default","Particles/Standard Unlit"};
        foreach(string name in names){
            Shader s=Shader.Find(name);
            if(s&&s.isSupported)return s;
        }
        return null;
    }

    // Texture X runs around the lip or downstream along the wake. A closed
    // annulus remains visible looking directly up the jet, unlike axial cards.
    static Texture2D ExhaustTexture(bool core)
    {
        const int width=128,height=64;
        var pixels=new Color32[width*height];
        var tex=new Texture2D(width,height,TextureFormat.RGBA32,true){
            name=core?"Core temperature":"Jet mixing layer",
            wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
        };
        if(!core)tex.wrapModeU=TextureWrapMode.Repeat;
        float Turbulence(float u,float v)=>Mathf.PerlinNoise(2.5f*u,7.1f*v)+.48f*Mathf.PerlinNoise(5.1f*u,21*v);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            float u=x/(width-1f),v=y/(height-1f);
            Color color;
            if(core){
                float axial=Mathf.Clamp01((v-1f/3)*1.5f);
                float rim=Mathf.Sin(Mathf.PI*Mathf.Min(v*2.35f,1f));
                float ribs=.92f+.05f*Mathf.Cos(Tau*18*u)+.03f*Mathf.Sin(Tau*(31*u+axial));
                color=Color.Lerp(new Color(1,.42f,.135f),new Color(1,.83f,.52f),rim*rim);
                color=Color.Lerp(color,new Color(.48f,.69f,1),Mathf.Sqrt(axial));
                color.a=ribs*(.28f+.68f*rim)*Mathf.Clamp01(12*v)*(1-axial)*(1-axial);
            }else{
                // Match value and slope at both ends of the travelling noise.
                float noise=Mathf.Lerp(Turbulence(u,v),Turbulence(u-1,v),u*u*(3-2*u));
                float radial=(2*v-1)+.12f*(noise-.74f);
                float fade=Mathf.Clamp01(1-radial*radial);
                color=Color.Lerp(new Color(.93f,.80f,.64f),new Color(.49f,.58f,.67f),Mathf.Clamp01(u*4));
                color.a=fade*fade*(.22f+.65f*noise);
                if(y==0||y==height-1)color.a=0;
            }
            pixels[y*width+x]=color;
        }
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        return tex;
    }

    static Material ExhaustPaint(Shader shader,Texture2D texture,int queue)
    {
        var m=new Material(shader){name=texture.name,mainTexture=texture};
        if(m.HasProperty("_Mode")){
            m.SetFloat("_Mode",2);
            m.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite",0);
            m.EnableKeyword("_ALPHABLEND_ON");
        }
        if(m.HasProperty("_Cull"))m.SetInt("_Cull",(int)CullMode.Off);
        m.renderQueue=queue;
        return m;
    }

    static MeshRenderer ExhaustMesh(ExhaustPort port,Material paint,Mesh mesh,Vector3[] points,Vector2[] uv,int[] faces)
    {
        var obj=new GameObject(paint.name);
        obj.transform.SetParent(port.anchor,false);
        obj.layer=port.anchor.gameObject.layer;
        var colors=new Color32[points.Length];
        bool wake=mesh==port.flow;
        for(int j=0;j<colors.Length;j++){
            // The longitudinal fade stays fixed while the noise moves aft.
            float t=uv[j].x;
            float fade=wake?Mathf.Clamp01(17*t)*(1-t)*(1-t):1;
            colors[j]=new Color32(255,255,255,(byte)Mathf.RoundToInt(255*fade));
            if(wake)uv[j].x+=.137f*(j/(2*(WakeSteps+1)));
        }
        mesh.name=paint.name;
        mesh.vertices=points;
        mesh.colors32=colors;
        mesh.uv=uv;
        mesh.triangles=faces;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.enabled=false;
        renderer.sharedMaterial=paint;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        renderer.lightProbeUsage=LightProbeUsage.Off;
        renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        return renderer;
    }

    static void ExhaustQuad(int[] faces,ref int n,int a,int b,int c,int d)
    {
        faces[n++]=a;faces[n++]=b;faces[n++]=c;
        faces[n++]=c;faces[n++]=b;faces[n++]=d;
    }

    void MakeExhaustCore(ExhaustPort port)
    {
        const int sides=36,rows=12;
        var points=new Vector3[(sides+1)*(rows+1)];
        var uv=new Vector2[points.Length];
        var faces=new int[sides*rows*6];
        int n=0;
        for(int row=0;row<=rows;row++){
            float v=row/(float)rows,t=Mathf.Clamp01((v-1f/3)*1.5f);
            // The disk stops short of both the tail cone and the metal lip.
            // Beyond the lip only the thin outer mixing layer is luminous.
            float r=Mathf.Lerp(port.plug+.025f,.91f,v*3)-.28f*t*t;
            for(int side=0;side<=sides;side++){
                float u=side/(float)sides;
                int j=row*(sides+1)+side;
                points[j]=V(r*Mathf.Cos(u*Tau),r*Mathf.Sin(u*Tau),-.008f-t);
                uv[j]=new Vector2(u,v);
                if(row<rows&&side<sides)ExhaustQuad(faces,ref n,j,j+1,j+sides+1,j+sides+2);
            }
        }
        port.core=ExhaustMesh(port,exhaustLight,new Mesh(),points,uv,faces);
    }

    const int WakeStrips=4,WakeSteps=16;
    void MakeExhaustWake(ExhaustPort port)
    {
        port.points=new Vector3[WakeStrips*2*(WakeSteps+1)];
        var uv=new Vector2[port.points.Length];
        var faces=new int[WakeStrips*WakeSteps*6];
        int n=0;
        for(int s=0;s<WakeStrips;s++)for(int k=0;k<=WakeSteps;k++){
            int j=2*(s*(WakeSteps+1)+k);
            uv[j]=new Vector2(k/(float)WakeSteps,0);
            uv[j+1]=new Vector2(k/(float)WakeSteps,1);
            if(k<WakeSteps)ExhaustQuad(faces,ref n,j,j+1,j+2,j+3);
        }
        port.flow=new Mesh();
        port.flow.MarkDynamic();
        ShapeExhaustWake(port);
        port.wake=ExhaustMesh(port,exhaustMist,port.flow,port.points,uv,faces);
    }

    // Advect two disturbances aft. The mouth stays fixed, the outer sheets
    // grow and twist as the exhaust mixes with ambient air. No particles,
    // generated objects or managed buffers are allocated during animation.
    static void ShapeExhaustWake(ExhaustPort port)
    {
        for(int k=0;k<=WakeSteps;k++){
            float t=k/(float)WakeSteps;
            float a=Tau*(2.4f*t-port.phase),b=Tau*(4.1f*t-2*port.phase);
            float x=Mathf.Sin(a),y=Mathf.Cos(a),eddy=Mathf.Sin(b);
            var center=V(t*(.21f*x+.093f*eddy),t*(.2f*y+.071f*eddy),-t);
            float spread=.92f+t*(1.41f+.18f*eddy+.16f*x);
            for(int s=0;s<WakeStrips;s++){
                float angle=s*(Mathf.PI/WakeStrips)+t*(.46f+.21f*y);
                var span=V(Mathf.Cos(angle),Mathf.Sin(angle),0)*spread;
                int j=2*(s*(WakeSteps+1)+k);
                port.points[j]=center-span;
                port.points[j+1]=center+span;
            }
        }
    }

    internal void BuildJetExhaust()
    {
        if(exhaustPorts!=null)return;
        var smoke=ExhaustShader(false);
        var glow=ExhaustShader(true);
        if(!glow)glow=smoke;
        if(!smoke)smoke=glow;
        if(glow){
            exhaustHeatMap=ExhaustTexture(true);
            exhaustWakeMap=ExhaustTexture(false);
            exhaustLight=ExhaustPaint(glow,exhaustHeatMap,3002);
            exhaustMist=ExhaustPaint(smoke,exhaustWakeMap,3001);
            exhaustTint=new MaterialPropertyBlock();
            exhaustTintId=Shader.PropertyToID("_TintColor");
            exhaustColorId=Shader.PropertyToID("_Color");
            exhaustUVId=Shader.PropertyToID("_MainTex_ST");
        }else Debug.LogWarning("[ReVehicles] No supported transparent particle shader. Native jet exhaust unavailable.");
        exhaustPorts=new ExhaustPort[concorde||jumbo||a388?4:2];
        for(int i=0;i<exhaustPorts.Length;i++){
            var port=exhaustPorts[i]=ExhaustStation(i);
            if(!glow)continue;
            MakeExhaustCore(port);
            MakeExhaustWake(port);
        }
    }

    void ExhaustOpacity(MeshRenderer renderer,float alpha,float phase=-1)
    {
        // Legacy particle shaders double the product of _TintColor and
        // vertex colour. Sprite and standard unlit fallbacks use _Color.
        exhaustTint.SetColor(exhaustTintId,new Color(.5f,.5f,.5f,.5f*alpha));
        exhaustTint.SetColor(exhaustColorId,new Color(1,1,1,alpha));
        exhaustTint.SetVector(exhaustUVId,phase<0?new Vector4(1,1,0,0):new Vector4(2.4f,1,-phase,0));
        renderer.SetPropertyBlock(exhaustTint);
    }

    internal void UpdateJetExhaust(float dt,int runningMask,float reverse,float rpm0,float rpm1,float rpm2=0,float rpm3=0)
    {
        if(exhaustPorts==null||!exhaustLight)return;
        ExhaustActiveCount=0;
        if(!(dt>=0)||float.IsInfinity(dt))dt=0;
        float step=exhaustClock+=Mathf.Min(.1f,dt);
        bool advance=step>=1f/24;
        if(advance)exhaustClock=0;
        float rear=1-Mathf.SmoothStep(0,1,reverse>0?reverse:0);
        for(int i=0;i<exhaustPorts.Length;i++){
            var port=exhaustPorts[i];
            if(!port.core||!port.wake)continue;
            float n=i==0?rpm0:i==1?rpm1:i==2?rpm2:rpm3;
            float axial=a388&&!Airbus380.Reverses(i)?1:rear;
            bool active=!distant&&(runningMask&(1<<i))!=0&&n>.02f&&!float.IsInfinity(n)&&axial>.001f;
            bool changed=port.core.enabled!=active;
            if(changed)port.core.enabled=port.wake.enabled=active;
            if(!active)continue;
            ExhaustActiveCount++;
            n=Mathf.Clamp01(n);
            bool reheat=concorde&&(ReheatC&(1<<i))!=0;
            if(!advance&&!changed&&(dt!=0||port.lastN==n&&port.lastAxial==axial&&port.lastReheat==reheat))continue;
            port.lastN=n;port.lastAxial=axial;port.lastReheat=reheat;
            float power=n*n,heat=Mathf.Clamp01((n-.02f)*6)*axial;
            if(advance)port.phase=Mathf.Repeat(port.phase+step*(.68f+1.41f*n),1);
            float pulse=.964f+.036f*Mathf.Sin(Tau*port.phase);
            float r=port.radius;
            // Leave the original Olympus afterburner in charge of plume
            // length and colour when lit. Retain its end-on hot aperture.
            port.core.transform.localScale=V(r,r,r*(reheat?.32f:.52f+2.1f*power)*pulse*axial);
            port.wake.transform.localScale=V(r,r,r*(3.2f+8*n)*axial);
            ExhaustOpacity(port.core,heat*pulse*(reheat?.93f:.33f+.62f*n));
            ExhaustOpacity(port.wake,heat*(reheat?.038f:.053f+.073f*n),port.phase);
            if(advance){
                ShapeExhaustWake(port);
                port.flow.vertices=port.points;
            }
        }
    }

    internal void ReleaseJetExhaust()
    {
        // Jet.Release owns all MeshFilter meshes under root, including these.
        void DisposeExhaust(UnityEngine.Object value)
        {
            if(!value)return;
            if(Application.isPlaying)UnityEngine.Object.Destroy(value);
            else UnityEngine.Object.DestroyImmediate(value);
        }
        DisposeExhaust(exhaustLight);
        DisposeExhaust(exhaustMist);
        DisposeExhaust(exhaustHeatMap);
        DisposeExhaust(exhaustWakeMap);
        exhaustLight=exhaustMist=null;
        exhaustHeatMap=exhaustWakeMap=null;
        exhaustTint=null;
        exhaustPorts=null;
        exhaustClock=0;
        ExhaustActiveCount=0;
    }
}
