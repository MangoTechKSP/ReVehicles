using UnityEngine;

internal sealed partial class Jet
{
    float TailOffset787=>stretch787?5.49f:short787?-6.09f:0;

    Vector3 Stab789(int side,float x,float t,int face)
    {
        float u=x/9.905f,c=Mathf.Lerp(7.685f,2.34f,u);
        float d=Mathf.Lerp(52.72f,60.23f,u);
        float section=c*Mathf.Lerp(.072f,.039f,u)*2.18f*Mathf.Sqrt(t)*(1-t);
        return V(side*x,1.213f+.568f*u+face*section,Boeing789.Z(d+t*c+TailOffset787));
    }
    Vector3 Fin789(float height,float t,int face)
    {
        float leading=Mathf.Lerp(49.36f,59.92f,height)-1.48f*Mathf.Pow(Mathf.Clamp01(1-3.1f*height),2.12f);
        float trailing=Mathf.Lerp(60.28f,Boeing789.Length,height);
        float thickness=(trailing-leading)*Mathf.Lerp(.091f,.054f,height)*2.21f*Mathf.Sqrt(t)*(1-t);
        float y=Mathf.Lerp(2.398f,DreamlinerGround+(short787?Boeing788.Height:Boeing789.Height),height);
        return V(face*thickness,y,Boeing789.Z(Mathf.Lerp(leading,trailing,t)+TailOffset787));
    }
    void Tail789()
    {
        const float hinge=.735f,rudder=.712f;
        for(int side=-1;side<=1;side+=2){
            Begin("787 stabilizer reinforcement "+side,root,Vector3.zero);
            foreach(int f in new[]{-1,1})
                Grid(0xbec7ce,43,23,(u,v)=>Stab789(side,u*9.905f,hinge*v,f),side!=f);
            var pivot=Stab789(side,1.28f,hinge,0);
            SurfaceNode789("787 elevator "+side,root,Vector3.zero,pivot,Stab789(side,9.84f,hinge,0),
                side,Surface789.Elevator);
            foreach(int f in new[]{-1,1})
                Grid(0xc4cbd0,38,18,(u,v)=>Stab789(side,Mathf.Lerp(1.32f,9.862f,u),
                    Mathf.Lerp(hinge+.003f,1,v),f),side!=f);
        }
        Begin("787 swept vertical stabilizer",root,Vector3.zero);
        foreach(int s in new[]{-1,1}){
            Grid(Fin,49,30,(u,v)=>Fin789(u,rudder*v,s),s>0);
            Grid(StripePaint,22,11,(u,v)=>Fin789(.208f+.696f*u,.291f+.149f*u+.026f*v,s)+
                Vector3.right*(s*.006f),s>0);
        }
        var start=Fin789(.065f,rudder,0);
        SurfaceNode789("787 rudder",root,Vector3.zero,start,Fin789(.987f,rudder,0),1,Surface789.Rudder);
        foreach(int s in new[]{-1,1})
            Grid(Fin,38,21,(u,v)=>Fin789(u,Mathf.Lerp(rudder+.003f,1,v),s),s>0);
        Flush();
    }

    void WingFairing789()
    {
        Begin("787 wing body fairing",root,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            int side=s;
            void Draw(float from,float to)
            {
                Grid(Belly,26,25,(u,v)=>{
                    float station=Mathf.Lerp(from,to,u);
                    var skin=Skin789(side,station,-2.862f+.74f*v,-.013f);
                    float t=Mathf.InverseLerp(MainWingStation787(19.75f),MainWingStation787(42.36f),station);
                    float rise=SectionRise(t,1.88f)*Mathf.Sin(Mathf.PI*.86f*v);
                    return skin+V(side*1.301f*rise,.744f*rise*v,0);
                },side<0);
            }
            Draw(MainWingStation787(19.75f),MainWingStation787(MainBayFore789));
            Draw(MainWingStation787(MainBayAft789),MainWingStation787(42.36f));
        }
        Flush();
    }
}
