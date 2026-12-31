using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class Jet
{
    static readonly Color[] tintColors789={
        new Color(.45f,.68f,.84f,.12f),new Color(.23f,.43f,.66f,.36f),
        new Color(.10f,.26f,.51f,.66f),new Color(.05f,.118f,.28f,.86f),new Color(.019f,.039f,.109f,.98f)
    };
    const int Darkest789=4;
    readonly Material[] tintMaterials789=new Material[5];
    readonly byte[] tint789=new byte[Windows789.Length*2];
    Transform glassControls789;
    MeshRenderer[] windowGlazing789;

    internal int WindowCount789=>tint789.Length;
    internal int WindowTint789(int index)=>tint789[index];

    internal Vector3 WindowButton789(int index)
    {
        int columns=Windows789.Length,side=index<columns?-1:1;
        return Skin789(side,Windows789[index%columns],.419f,.185f);
    }

    void WindowControls789()
    {
        glassControls789=Begin("787 electronic window controls",cabin,Vector3.zero);
        windowGlazing789=new MeshRenderer[tint789.Length];
        for(int i=0;i<tint789.Length;i++){
            int side=i<Windows789.Length?-1:1;
            var p=WindowButton789(i);
            CastPanel(0xd2d0c8,p,V(.03f,.086f,.119f),Quaternion.identity,.014f);
            Rod(0x6d767b,p-Vector3.right*side*.017f+V(0,0,-.033f),
                p-Vector3.right*side*.021f+V(0,0,.033f),.016f,17);
            for(int n=-2;n<=2;n++)
                Ball(n==0?0xa9ccd9:0x6c8a9c,p+V(-side*.021f,-.028f,n*.014f),V(.004f,.003f,.003f),8);
        }
        Flush();
        for(int i=0;i<tint789.Length;i++)
            if(tint789[i]!=0)ApplyTint789(i);
    }

    internal bool PickTint789(Ray ray,float limit,out int index,out float hit)
    {
        index=-1;hit=limit;
        if(!b789||!glassControls789||!glassControls789.gameObject.activeInHierarchy)return false;
        for(int i=0;i<tint789.Length;i++){
            float station=Windows789[i%Windows789.Length];
            if(Mathf.Abs(Boeing789.Z(station)-ray.origin.z)>limit+.06f)continue;
            var bounds=new Bounds(WindowButton789(i),V(.142f,.159f,.153f));
            if(bounds.IntersectRay(ray,out float d)&&d>.001f&&d<hit){
                index=i;hit=d;
            }
        }
        return index>=0;
    }

    internal void AdjustTint789(int index,int delta)
    {
        if((uint)index>=tint789.Length)return;
        byte next=(byte)Mathf.Clamp(tint789[index]+delta,0,Darkest789);
        if(next==tint789[index])return;
        tint789[index]=next;
        if(glassControls789)ApplyTint789(index);
    }
    internal void ResetTint789(int level)
    {
        byte next=(byte)Mathf.Clamp(level,0,Darkest789);
        for(int i=0;i<tint789.Length;i++){
            if(tint789[i]==next)continue;
            tint789[i]=next;
            if(glassControls789)ApplyTint789(i);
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
            byte next=(byte)(value>=0&&value<=Darkest789?value:0);
            if(next==tint789[i])continue;
            tint789[i]=next;
            if(glassControls789)ApplyTint789(i);
        }
    }

    Material TintMaterial789(int i)
    {
        if(tintMaterials789[i])return tintMaterials789[i];
        var material=tintMaterials789[i]=new Material(Shader.Find("Standard")??Shader.Find("Transparent/Diffuse"));
        material.SetOverrideTag("RenderType","Transparent");
        material.SetFloat("_Mode",2);
        material.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite",0);
        material.EnableKeyword("_ALPHABLEND_ON");
        material.renderQueue=(int)RenderQueue.Transparent;
        material.color=tintColors789[i];
        material.SetFloat("_Glossiness",.38f);
        return material;
    }

    void ApplyTint789(int index)
    {
        int level=tint789[index];
        var renderer=windowGlazing789[index];
        if(level==0){
            if(renderer)renderer.enabled=false;
            return;
        }
        if(!renderer){
            int count=Windows789.Length,side=index<count?-1:1;
            float station=Windows789[index%count];
            var pane=new GameObject("787 variable tint "+index).transform;
            pane.SetParent(glassControls789,false);
            pane.gameObject.layer=root.gameObject.layer;
            const int sides=32;
            var vertices=new Vector3[sides+1];
            var indices=new int[sides*3];
            vertices[0]=Skin789(side,station,WindowY789,.074f);
            for(int j=0;j<sides;j++){
                vertices[j+1]=WindowPoint789(side,station,(float)j/sides,.833f,.063f,false);
                indices[j*3]=0;
                indices[j*3+1]=side>0?1+(j+1)%sides:j+1;
                indices[j*3+2]=side>0?j+1:1+(j+1)%sides;
            }
            var mesh=new Mesh{name="787 window tint membrane",vertices=vertices,triangles=indices};
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            pane.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=windowGlazing789[index]=pane.gameObject.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            if(Application.isPlaying)mesh.UploadMeshData(true);
        }
        renderer.sharedMaterial=TintMaterial789(level);
        renderer.enabled=true;
    }
}
