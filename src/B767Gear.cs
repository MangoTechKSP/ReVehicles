using UnityEngine;

internal sealed partial class Jet
{
    void GearWell763(GearUnit757 leg)
    {
        int side=leg.Side;
        bool nose=side==0;
        float near=Z763(BodyStation763(nose?2.65f:24.53f)),far=Z763(BodyStation763(nose?6.10f:29.41f));
        float left=nose?-.702f:side*.37f,right=nose?.702f:side*2.88f;
        float roof=nose?-1.652f:-1.086f,bottom=nose?-2.555f:-2.787f;
        float middle=(left+right)*.5f,z=(near+far)*.5f,width=Mathf.Abs(right-left);
        Begin("767 boxed wheel bay "+side,root,Vector3.zero);
        Box(0x7b8175,V(middle,roof,z),V(width,.061f,near-far));
        for(int i=0;i<2;i++){
            float x=i==0?left:right,end=i==0?far:near;
            Box(0x68706a,V(x,(roof+bottom)*.5f,z),V(.035f,roof-bottom,near-far));
            Box(0x646d66,V(middle,(roof+bottom)*.5f,end),V(width,roof-bottom,.032f));
        }
        for(int i=0;i<7;i++){
            float m=Mathf.Lerp(far,near,(i+.6f)/7.4f);
            Box(0x9aa093,V(middle,roof-.096f,m),V(width,.177f,.058f));
            for(int j=0;j<3;j++){
                float x=Mathf.Lerp(left,right,.19f+.29f*j);
                Rod(Al,V(x,roof-.207f,m),V(x,roof-.153f,m),.019f,9);
            }
        }
        for(int i=0;i<3;i++){
            var a=V(Mathf.Lerp(left,right,.166f+.074f*i),roof-.218f-.086f*i,near-.237f);
            var b=a+V((nose?1:-side)*.254f,.123f,-.281f);
            var c=V(b.x,b.y,far+.344f);
            Rod(i==0?0x394854:Al,a,b,.016f,12);
            Rod(i==0?0x394854:Al,b,c,.016f,12);
            Rod(0x5b6865,c,c+V(.118f,.237f,-.183f),.016f,12);
        }
        for(int i=0;i<2;i++){
            float hinge=i==0?left:right;
            leg.Door[i]=Begin("767 paired wheel bay door "+side+" "+i,root,V(hinge,bottom,z));
            Box(Belly,V((hinge+middle)*.5f,bottom,z),V(width*.5f-.012f,.043f,near-far-.025f));
            for(int j=0;j<6;j++)
                Box(0x727b72,V((hinge+middle)*.5f,bottom+.043f,Mathf.Lerp(far,near,.105f+.155f*j)),
                    V(width*.42f,.068f,.041f));
        }
    }

    void WingRootFairing763()
    {
        Begin("767 wing-to-body fairing",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            Grid(Belly,43,14,(u,v)=>{
                float d=Mathf.Lerp(BodyStation763(16.64f),BodyStation763(34.38f),u);
                float span=Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.48f);
                var inner=Skin763(side,d,-2.41f+.36f*v,-.012f);
                float x=inner.x+side*span*.974f*Mathf.Sin(v*Mathf.PI*.81f);
                float y=inner.y+(.113f+span*.834f)*v*v;
                return V(x,y,inner.z);
            },side<0);
            Grid(0x6a7781,32,3,(u,v)=>{
                float d=Mathf.Lerp(BodyStation763(16.66f),BodyStation763(34.36f),u);
                return Skin763(side,d,-2.412f+.026f*v,-.019f);
            },side<0);
        }
    }
}
