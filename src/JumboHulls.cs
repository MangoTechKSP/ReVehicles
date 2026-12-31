using UnityEngine;

internal sealed partial class Jet
{
    // The single rigid body uses conservative fitted sections. Leave the
    // five spring rays unobstructed and avoid per-seat or animated colliders.
    internal void JumboHulls()
    {
        void Section(float a,float b,float radius,float baseY,float top){
            var p=new GameObject("747 fuselage hull").transform;
            p.SetParent(root,false);
            p.gameObject.layer=root.gameObject.layer;
            p.localPosition=V(0,(baseY+top)*.5f,(JumboZ(a)+JumboZ(b))*.5f);
            var col=p.gameObject.AddComponent<CapsuleCollider>();
            col.direction=2;col.radius=radius;col.height=JumboZ(a)-JumboZ(b);
        }
        void BoxHull(string label,Vector3 p,Vector3 size,Quaternion rot){
            var node=new GameObject(label).transform;
            node.SetParent(root,false);
            node.gameObject.layer=root.gameObject.layer;
            node.localPosition=p;node.localRotation=rot;
            node.gameObject.AddComponent<BoxCollider>().size=size;
        }
        Section(.075f,5.51f,1.09f,-1.09f,1.22f);
        Section(1.77f,13.8f,1.924f,-1.86f,2.19f);
        Section(5.26f,21.5f,2.553f,-2.42f,2.86f);
        Section(10.04f,56.55f,3.207f,-2.983f,3.457f);
        Section(4.71f,31.55f,1.581f,1.245f,4.41f);
        Section(50.89f,60.5f,2.55f,-1.74f,3.36f);
        Section(55.5f,64.98f,1.773f,-.219f,3.36f);
        Section(62.1f,68.8f,.83f,1.39f,3.05f);
        BoxHull("747 centre wing box",V(0,-2.5f,JumboZ(JumboDatum-.8f)),V(4.97f,1.19f,10.25f),Quaternion.identity);
        BoxHull("747 fin hull",V(0,8,JumboZ(JumboDatum+28.81f)),V(.36f,11.31f,3.18f),Quaternion.Euler(-28,0,0));
        for(int i=0;i<4;i++){
            var p=JumboLip(i);
            var node=new GameObject("747 engine hull "+(i+1)).transform;
            node.SetParent(root,false);
            node.gameObject.layer=root.gameObject.layer;
            node.localPosition=p-Vector3.forward*(intercontinental?2.65f:2.216f);
            var col=node.gameObject.AddComponent<CapsuleCollider>();
            col.direction=2;col.radius=intercontinental?1.52f:1.236f;col.height=intercontinental?5.15f:4.384f;
        }
        for(int s=-1;s<=1;s+=2){
            for(int k=0;k<5;k++){
                float a=jqSpan[2*k],b=jqSpan[2*k+2];
                var p=JumboFoil(s,a,.448f,0);var q=JumboFoil(s,b,.448f,0);
                var axis=(q-p).normalized*s;
                var rot=Quaternion.LookRotation(Vector3.Cross(axis,Vector3.up),Vector3.up);
                float chord=JumboChord(b);
                BoxHull("747 wing hull "+s+"/"+k,(p+q)*.5f,V((p-q).magnitude,.077f*chord,chord*.511f),rot);
            }
            BoxHull("747 stabilizer hull "+s,JumboStab(s,5.79f,.46f,0),V(12.5f,.294f,2.77f),Quaternion.Euler(0,s*36,s*5));
        }
    }
}
