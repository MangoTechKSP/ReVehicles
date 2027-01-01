using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class Jet
{
    // A shared strip holds one column per window. The first row colours
    // both faces and five smaller rows drive the in-cabin status lights.
    static readonly Color[] tintColors789={
        new Color(.35f,.53f,.62f,.057f),new Color(.115f,.258f,.315f,.32f),
        new Color(.041f,.1f,.137f,.604f),new Color(.015f,.036f,.052f,.81f),
        new Color(.004f,.008f,.015f,.944f)
    };
    const int Darkest789=4,GlassRows789=8;
    readonly byte[] tint789;
    Transform glassControls789;
    Texture2D tintMap789;
    Material tintGlass789;
    float[] darkness789;
    Color32[] tintPixels789;
    bool tintChanging789;
    float tintElapsed789;
    internal int WindowCount789=>tint789.Length;
    internal int WindowTint789(int index)=>tint789[index];
    internal float TintDisplayed789(int index)=>darkness789[index];

    internal Vector3 WindowButton789(int index)
    {
        int columns=Windows789.Length,side=index<columns?-1:1;
        return Skin789(side,Windows789[index%columns],.419f,.162f);
    }

    void WindowControls789()
    {
        glassControls789=Begin("787 electronic window controls",cabin,Vector3.zero);
        for(int i=0;i<tint789.Length;i++){
            int side=i<Windows789.Length?-1:1;
            var p=WindowButton789(i);
            // The bezel returns into the sidewall. The two halves are
            // recessed behind the raised lip, clear above and dark below.
            void Rim(int color,float r0,float r1,float x0,float x1)
            {
                Grid(color,40,1,(u,v)=>{
                    float r=Mathf.Lerp(r0,r1,v);
                    return p+V(-side*Mathf.Lerp(x0,x1,v),r*Mathf.Sin(Tau*u),side*r*Mathf.Cos(Tau*u));
                });
            }
            Rim(0xb4afa7,.045f,.044f,-.034f,.003f);
            Rim(0xeae7de,.044f,.041f,.003f,.006f);
            Rim(0xe7e5dd,.041f,.037f,.006f,.006f);
            Rim(0x989795,.037f,.033f,.006f,.001f);
            Rim(0x625f59,.033f,.0001f,.001f,.001f);
            for(int j=-1;j<=1;j+=2){
                int sign=j;
                Grid(j<0?0x242729:0xd8d6cc,18,3,(u,v)=>{
                    float r=.0255f*(1-v);
                    return p+V(-side*(.002f+.0015f*v),sign*(.0008f+Mathf.Sin(u*Mathf.PI)*r),
                        side*(Mathf.Cos(u*Mathf.PI)*r-.0025f));
                },j<0);
            }
        }
        Flush();
        if(tintGlass789)TintSurface789(true);
    }

    internal bool UpperSwitch789(Ray ray,int i)
    {
        if(Mathf.Abs(ray.direction.x)<.01f)return false;
        Vector3 p=WindowButton789(i);
        Vector3 point=ray.GetPoint((p.x-ray.origin.x)/ray.direction.x)-p;
        return point.y>.001f&&point.sqrMagnitude<=.059f*.059f;
    }

    internal bool PickTint789(Ray ray,float limit,out int index,out float hit)
    {
        index=-1;hit=limit;
        if(!dreamliner||!tintGlass789||!glassControls789||!glassControls789.gameObject.activeInHierarchy)return false;
        for(int i=0;i<tint789.Length;i++){
            float station=Windows789[i%Windows789.Length];
            if(Mathf.Abs(Boeing789.Z(station)-ray.origin.z)>hit+.2f)continue;
            int side=i<Windows789.Length?-1:1;
            if(side*ray.direction.x<=.01f)continue;
            var key=new Bounds(WindowButton789(i),V(.132f,.145f,.148f));
            if(key.IntersectRay(ray,out float d)&&d>.001f&&d<hit){index=i;hit=d;}
            var pane=new Bounds(Skin789(side,station,WindowY789,.085f),V(.138f,.533f,.315f));
            if(pane.IntersectRay(ray,out d)&&d>.001f&&d<hit){index=i;hit=d;}
        }
        return index>=0;
    }

    internal void AdjustTint789(int index,int delta)
    {
        if((uint)index>=tint789.Length)return;
        byte next=(byte)Mathf.Clamp(tint789[index]+delta,0,Darkest789);
        if(next==tint789[index])return;
        tint789[index]=next;
        tintChanging789=true;
    }
    internal void ResetTint789(int level)
    {
        byte next=(byte)Mathf.Clamp(level,0,Darkest789);
        for(int i=0;i<tint789.Length;i++)if(tint789[i]!=next){
            tint789[i]=next;
            tintChanging789=true;
        }
    }
    internal string SaveTint789()
    {
        var value=new char[tint789.Length];
        int used=0;
        for(int i=0;i<tint789.Length;i++){
            value[i]=(char)('0'+tint789[i]);
            if(tint789[i]!=0)used=i+1;
        }
        return new string(value,0,used);
    }
    internal void RestoreTint789(string saved)
    {
        for(int i=0;i<tint789.Length;i++){
            int value=i<(saved?.Length??0)?saved[i]-'0':0;
            tint789[i]=(byte)(value>=0&&value<=Darkest789?value:0);
        }
        tintElapsed789=0;
        if(tintMap789)RefreshTint789(4);
    }

    internal void AdvanceTint789(float dt)
    {
        if(!tintChanging789||!tintMap789||!(dt>0))return;
        tintElapsed789+=dt;
        if(tintElapsed789<.05f)return;
        RefreshTint789(tintElapsed789*1.6f);
        tintElapsed789=0;
    }

    void RefreshTint789(float step)
    {
        int w=tintMap789.width;
        tintChanging789=false;
        for(int i=0;i<tint789.Length;i++){
            float t=darkness789[i]=Mathf.MoveTowards(darkness789[i],tint789[i],step);
            if(t!=tint789[i])tintChanging789=true;
            int lower=(int)t;
            tintPixels789[i]=Color.Lerp(tintColors789[lower],tintColors789[Mathf.Min(lower+1,Darkest789)],t-lower);
            for(int n=0;n<5;n++)tintPixels789[i+(n+1)*w]=tint789[i]==n?
                new Color32(116,237,254,255):new Color32(51,66,68,255);
        }
        tintMap789.SetPixels32(tintPixels789);
        tintMap789.Apply(false,false);
    }

    // Static UVs and geometry. Each change updates a small texture only.
    // The outer film stays above the stock dark backing in the shell.
    // The separate inward face looks through an open cabin aperture.
    void InstallTint789()
    {
        Shader shader=Shader.Find("Standard")??Shader.Find("Legacy Shaders/Transparent/Specular")??
            Shader.Find("KSP/Alpha/Translucent");
        if(!shader)return;
        var m=tintGlass789=new Material(shader){name="787 electrochromic glazing"};
        if(!Glazing(m,.1f)||!m.HasProperty("_MainTex")){
            if(Application.isPlaying)UnityEngine.Object.Destroy(m);
            else UnityEngine.Object.DestroyImmediate(m);
            tintGlass789=null;
            return;
        }
        int w=Mathf.NextPowerOfTwo(tint789.Length);
        tintMap789=new Texture2D(w,GlassRows789,TextureFormat.RGBA32,false){
            name="787 glass and indicators",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        darkness789=new float[tint789.Length];
        tintPixels789=new Color32[w*GlassRows789];
        m.color=Color.white;
        m.mainTexture=tintMap789;
        if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.44f);
        if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",0);
        RefreshTint789(4);
        TintSurface789(false);
    }

    void TintSurface789(bool indicators)
    {
        int sides=indicators?12:48,per=indicators?5:2;
        int elements=per*tint789.Length;
        var points=new Vector3[(sides+1)*elements];
        var uv=new Vector2[points.Length];
        var indices=new int[3*sides*elements];
        int t=0;
        for(int i=0;i<tint789.Length;i++){
            int cols=Windows789.Length,side=i<cols?-1:1;
            float station=Windows789[i%cols];
            for(int f=0;f<per;f++){
                int start=(i*per+f)*(sides+1);
                bool inside=indicators||f!=0;
                float inset=inside?.069f:.024f;
                float angle=(2-f)*.267f;
                var centre=indicators?WindowButton789(i)+V(-side*.002f,.030f*Mathf.Sin(angle),side*.030f*Mathf.Cos(angle)):
                    Skin789(side,station,WindowY789,inset);
                points[start]=centre;
                uv[start]=new Vector2((i+.5f)/tintMap789.width,((indicators?1+f:0)+.5f)/GlassRows789);
                bool reverse=(side<0)!=inside;
                for(int j=0;j<sides;j++){
                    int a=start+j+1,b=start+1+(j+1)%sides;
                    float u=(float)j/sides;
                    points[a]=indicators?centre+V(0,.0023f*Mathf.Sin(Tau*u),-.0023f*Mathf.Cos(Tau*u)):
                        WindowPoint789(side,station,u,inside?.854f:.86f,inset,false);
                    uv[a]=uv[start];
                    indices[t++]=start;
                    indices[t++]=reverse?b:a;
                    indices[t++]=reverse?a:b;
                }
            }
        }
        var node=new GameObject(indicators?"787 tint selectors":"787 electrochromic panes");
        node.layer=root.gameObject.layer;
        node.transform.SetParent(indicators?glassControls789:root,false);
        var mesh=new Mesh{name=node.name,vertices=points,uv=uv,triangles=indices};
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        node.AddComponent<MeshFilter>().sharedMesh=mesh;
        var display=node.AddComponent<MeshRenderer>();
        display.shadowCastingMode=ShadowCastingMode.Off;
        display.receiveShadows=false;
        display.sharedMaterial=tintGlass789;
        if(Application.isPlaying)mesh.UploadMeshData(true);
    }
}
