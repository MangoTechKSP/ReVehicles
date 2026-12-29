using UnityEngine;

internal sealed partial class Jet
{
    // A small set of convex neutral-shape hulls. Keep visual flex and gear
    // motion out of PhysX cooking. Each generated mesh belongs to this jet.
    void ContactHull(string name,int rows,int sides,System.Func<int,int,Vector3> sample)
    {
        var points=new Vector3[rows*sides];
        var faces=new int[6*((rows-1)*sides+sides-2)];
        int k=0;
        void Tri(int a,int b,int c){faces[k++]=a;faces[k++]=b;faces[k++]=c;}
        for(int r=0;r<rows;r++)for(int i=0;i<sides;i++){
            int a=r*sides+i,b=r*sides+(i+1)%sides;
            points[a]=sample(r,i);
            if(r>0){Tri(a-sides,b-sides,b);Tri(b,a,a-sides);}
        }
        int end=(rows-1)*sides;
        for(int i=1;i<sides-1;i++){Tri(0,i+1,i);Tri(end,end+i,end+i+1);}
        var mesh=new Mesh{name=name,vertices=points,triangles=faces};
        var mount=new GameObject(name).transform;
        mount.SetParent(root,false);
        mount.gameObject.layer=root.gameObject.layer;
        var hull=mount.gameObject.AddComponent<MeshCollider>();
        hull.convex=true;
        hull.sharedMesh=mesh;
        contactMeshes.Add(mesh);
    }
    readonly System.Collections.Generic.List<Mesh> contactMeshes=new System.Collections.Generic.List<Mesh>();
    internal void SevenHulls()
    {
        if(!seven||contactMeshes.Count!=0)return;
        NgHulls();
    }
    void NgHulls()
    {
        for(int s=-1;s<=1;s+=2){
            float[] x=er?new[]{1.35f,3.44f,5.8f,12.9f,16.44f,17.19f}:
                new[]{1.35f,3.44f,5.8f,12.9f,SevenTipRoot,JetModel.SevenSpan/2};
            ContactHull("Wing hull "+s,x.Length,12,(r,i)=>{
                float t=.5f-.5f*Mathf.Cos(Tau*i/12);
                var p=plainNg&&r==x.Length-1?SevenTipPoint(s,1,t,0):Foil(s,x[r],t,i<6?1:-1);
                if(plainNg&&r==x.Length-1)p.y+=.005f*Mathf.Sin(Tau*i/12);
                return p+V(0,0,WingShift);
            });
            if(er){
                // Two hulls preserve the tight transition at the winglet elbow.
                for(int segment=0;segment<2;segment++)
                    ContactHull("ER winglet "+s+" "+segment,5,12,(r,i)=>{
                        float u=segment==0?r*.055f:.22f+.195f*r;
                        float t=.5f-.5f*Mathf.Cos(Tau*i/12);
                        return NgTip(s,u,t,i<6?1:-1)+Vector3.forward*WingShift;
                    });
            }
            var center=V(s*NgEngineX,NgMountY,NgEngineZ+WingShift);
            float[] z={-2.421f,-1.366f,-.96f,-.471f,.991f,1.191f,1.47f};
            float[] rad={.431f,.863f,.972f,1.046f,1.08f,1.065f,.917f};
            float[] flat={0,.007f,.068f,.142f,.171f,.156f,.076f};
            ContactHull("Cowl hull "+s,z.Length,16,(r,i)=>
                center+NgSection(Tau*i/16,rad[r],z[r],flat[r]));
            if(six)continue;
            ContactHull("Tailplane hull "+s,2,4,(r,i)=>{
                bool front=i==0||i==3;
                float y=(r==0?.96f:1.78f)+(i<2?1:-1)*(r==0?.118f:.049f);
                return V(s*(r==0?.5f:7.175f),y,AftShift+(r==0?(front?-14.25f:-19.13f):(front?-19.45f:-20.88f)));
            });
        }
        if(six){SixTailHulls();return;}
        ContactHull("Fin hull",2,4,(r,i)=>{
            bool front=i==0||i==3;
            return V((i<2?-1:1)*(r==0?.24f:.058f),r==0?1.3f:BoeingFinHeight,
                AftShift+(r==0?(front?-11.85f:-20.1f):(front?-18.58f:-20.53f)));
        });
    }
}
