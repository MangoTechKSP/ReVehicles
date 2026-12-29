using UnityEngine;

internal sealed partial class Jet
{
    // Keep physics, contact and controller state on the original root. The
    // low-detail shell is used only for small projected screen sizes.
    Renderer[] highRenderers;
    Transform lowShell,lowGear;
    bool distant;
    internal void Range(float pixels,bool exploring)
    {
        bool far=!exploring && pixels<(distant?193:152);
        if(far==distant)return;
        if(!lowShell)BuildDistant();
        distant=far;
        foreach(var r in highRenderers)if(r)r.enabled=!far;
        lowShell.gameObject.SetActive(far);
        if(far)ShowCabin(false);
    }
    void BuildDistant()
    {
        lowShell=Begin("Distant shell",root,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            for(int i=1;i<loft.GetLength(0);i++){
                float z0=loft[i-1,0],z1=loft[i,0];
                Grid(SkinPaint,1,12,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(-.43f,Mathf.PI/2,v)),s>0);
                Grid(Belly,1,6,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(-Mathf.PI/2,-.43f,v)),s>0);
            }
            for(int i=0;i<42;i++){
                float z=13.69f-.612f*i;
                Panel(Glass,Skin(s,z-.135f,.149f,.02f),Skin(s,z+.135f,.149f,.02f),
                    Skin(s,z+.135f,.35f,.02f),Skin(s,z-.135f,.35f,.02f),true);
            }
            Grid(Glass,6,3,(u,v)=>Skin(s,17.37f+1.96f*u,Mathf.Lerp(.34f+1.04f*u*u,.61f+.96f*u,v),.047f),s>0);
            foreach(int face in new[]{1,-1})
                Grid(Al,8,6,(u,v)=>Foil(s,1.26f+15.93f*u,v,face),face*s<0);
            var tip=Foil(s,17.19f,0,0);
            foreach(int up in new[]{1,-1}){
                Vector3 top=tip+V(s*.75f,up>0?2.48f:-1.05f,up>0?-1.56f:-1.18f);
                Panel(Tip,tip,top,top-Vector3.forward*.36f,Foil(s,17.19f,1,0),true);
            }
            Panel(Al,V(s*.5f,.96f,-14.25f),V(s*7.175f,1.78f,-19.45f),
                V(s*7.175f,1.78f,-20.88f),V(s*.5f,.96f,-19.13f),true);
            var engine=V(5.03f*s,-1.68f,3.24f);
            Grid(Cowl,24,1,(u,v)=>engine+CowlPoint(u*Tau,.952f+v*.18f,-1.36f+v*2.56f,.027f+.09f*v));
            Grid(Al,24,1,(u,v)=>engine+CowlPoint(u*Tau,1.132f-v*.14f,1.2f+v*.31f,.117f-.062f*v));
            Grid(Al,24,1,(u,v)=>engine+CowlPoint(u*Tau,.992f-v*.115f,1.51f-v*.021f,.055f*(1-v)));
            Rod(Dark,engine+V(0,0,1.49f),engine+V(0,0,1.51f),.881f,16);
            Rod(Steel,engine-V(0,0,2.4f),engine-V(0,0,1.28f),.525f,12);
            Box(Al,engine+V(0,.827f,-.85f),V(.38f,1.3f,2.8f));
        }
        var a=V(0,1.18f,-11.85f);var b=V(0,9.07f,-18.58f);
        var c=V(0,9.07f,-20.53f);var d=V(0,1.35f,-20.1f);
        Panel(Fin,a,b,c,d,true);
        for(int s=-1;s<=1;s+=2)
            Panel(StripePaint,Vector3.Lerp(a,d,.22f)+V(s*.03f,0,0),Vector3.Lerp(b,c,.27f)+V(s*.03f,0,0),
                Vector3.Lerp(b,c,.48f)+V(s*.03f,0,0),Vector3.Lerp(a,d,.36f)+V(s*.03f,0,0),true);
        lowGear=Begin("Distant gear",lowShell,Vector3.zero);
        foreach(int s in new[]{0,-1,1}){
            var hub=V(s*2.86f,s==0?-2.857f:-2.64f,s==0?15.2f:-1.9f);
            Rod(Steel,hub,hub+Vector3.up*1.82f,.109f,6);
            Rod(Rubber,hub-Vector3.right*.34f,hub+Vector3.right*.34f,s==0?.343f:.56f,10);
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}