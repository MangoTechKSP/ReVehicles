using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Slide the exposed portion along the tapered nose rails. The portion
    // inside the pocket ends at the slot instead of crossing the windscreen.
    const int RailC=96,ArcC=48;
    Vector3[] trackC,exposedC;
    Mesh frameC,frameBackC,outerGlassC,innerGlassC;
    float lastVisorC=-1;

    void BuildVisorC()
    {
        trackC=new Vector3[(RailC+1)*(ArcC+1)];
        exposedC=new Vector3[trackC.Length];
        var frame=new List<int>();
        var reverseFrame=new List<int>();
        var outer=new List<int>();
        var inner=new List<int>();
        for(int i=0;i<=RailC;i++){
            float u=(float)i/RailC,d=Mathf.Lerp(6.16f,8.34f,u);
            for(int j=0;j<=ArcC;j++){
                int index=i*(ArcC+1)+j;
                int side=j<=ArcC/2?1:-1;
                float arc=Mathf.Clamp01((j-1f)/(ArcC-2));
                float y=Mathf.Lerp(.498f+.293f*u,SectionC(d,4),Mathf.Sin(arc*Mathf.PI));
                float clearance=.039f+.039f*u;
                if(j==0||j==ArcC||i==0)clearance=.001f;
                trackC[index]=SkinC(side,d,y,-clearance)-collarPivotC;
                if(i==0||j==0)continue;
                bool rim=i<=3||i>RailC-3||i%32==0||i%32==1||j<=2||j>ArcC-2||j==ArcC/2||j==ArcC/2+1;
                int a=index-ArcC-2,b=index-1,c=index,e=a+1;
                var front=rim?frame:outer;
                var back=rim?reverseFrame:inner;
                front.Add(a);front.Add(b);front.Add(c);front.Add(a);front.Add(c);front.Add(e);
                back.Add(a);back.Add(c);back.Add(b);back.Add(a);back.Add(e);back.Add(c);
            }
        }
        Mesh Surface(string label,int color,List<int> indices,bool glass){
            var paint=Paint(color);
            if(glass&&paint.renderQueue<3000)return null;
            var node=new GameObject(label);
            node.transform.SetParent(visorC,false);
            var mesh=new Mesh{name=label};
            mesh.MarkDynamic();
            mesh.vertices=trackC;
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=node.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=paint;
            if(glass){
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                cockpitWindows.Add(renderer);
            }
            return mesh;
        }
        frameC=Surface("Concorde visor bows",0x40423e,frame,false);
        frameBackC=Surface("Concorde visor backing",0x25282a,reverseFrame,false);
        outerGlassC=Surface("Concorde visor exterior",DeckGlazing,outer,true);
        innerGlassC=Surface("Concorde visor interior",VisorInsideC,inner,true);
        SlideVisorC();
    }

    void SlideVisorC()
    {
        bool visible=VisorC<1&&NoseC==0;
        if(lastVisorC==VisorC&&visorC.gameObject.activeSelf==visible)return;
        lastVisorC=VisorC;
        if(visorC.gameObject.activeSelf!=visible)visorC.gameObject.SetActive(visible);
        if(!visible)return;
        float travel=ConcordeSystems.Smooth(VisorC)*RailC;
        for(int i=0;i<=RailC;i++){
            float pos=Mathf.Max(0,i-travel);
            int column=Mathf.Min(RailC-1,(int)pos);
            for(int j=0;j<=ArcC;j++){
                int a=column*(ArcC+1)+j;
                var p=Vector3.Lerp(trackC[a],trackC[a+ArcC+1],pos-column);
                if(i==RailC&&pos>0){
                    var surface=p+collarPivotC;
                    float d=ConcordeSystems.Station(surface.z);
                    float arc=Mathf.Clamp01((j-1f)/(ArcC-2));
                    float y=Mathf.Lerp(.498f+.293f*pos/RailC,SectionC(d,4),Mathf.Sin(arc*Mathf.PI));
                    p=SkinC(j<=ArcC/2?1:-1,d,y,-.002f)-collarPivotC;
                }
                exposedC[i*(ArcC+1)+j]=p;
            }
        }
        void Apply(Mesh mesh){
            if(!mesh)return;
            mesh.vertices=exposedC;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
        }
        Apply(frameC);Apply(frameBackC);Apply(outerGlassC);Apply(innerGlassC);
    }
}
