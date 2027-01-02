using UnityEngine;

internal sealed partial class Jet
{
    void WingRootFairing763()
    {
        Begin("767 wing-to-body fairing",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            void Fairing(float first,float last,int steps)
            {
                Grid(Belly,steps,14,(u,v)=>{
                    float d=Mathf.Lerp(first,last,u);
                    float t=Mathf.InverseLerp(BodyStation763(16.64f),BodyStation763(34.38f),d);
                    float span=SectionRise(t,1.48f);
                    var inner=Skin763(side,d,-2.41f+.36f*v,-.012f);
                    float x=inner.x+side*span*.974f*Mathf.Sin(v*Mathf.PI*.81f);
                    float y=inner.y+(.113f+span*.834f)*v*v;
                    return V(x,y,inner.z);
                },side<0);
            }
            Fairing(BodyStation763(16.64f),TwinMainFore,22);
            Fairing(TwinMainAft,BodyStation763(34.38f),16);
        }
    }
}
