using UnityEngine;

internal sealed partial class Jet
{
    // The bay runs forwards under the cockpit. Cut its edges on the
    // actual body section and use the same curve on both pairs of doors.
    internal const float BayFrontC=ConcordeSystems.Nose-4.39f,BayAftC=ConcordeSystems.Nose+.64f;
    const float BaySplitC=ConcordeSystems.Nose-.49f,BayHalfC=.5175f;
    readonly Transform[] rearPanelsC=new Transform[2];
    static float BellyC(float d,float x)
    {
        float f=Mathf.Clamp01(x/SectionC(d,1));
        return Mathf.Lerp(SectionC(d,2),SectionC(d,3),Mathf.Sqrt(1-Mathf.Pow(f,1/.489f)));
    }
    void NoseBayC(ConcordeGear leg)
    {
        const float roof=-.646f;
        var middle=(BayFrontC+BayAftC)*.5f;
        Begin("Concorde lined wheel bay 0",root,Vector3.zero);
        Box(0x6c776e,C(0,roof,middle),V(2*BayHalfC,.029f,BayAftC-BayFrontC));
        for(int j=0;j<2;j++){
            int sign=j*2-1;
            float x=sign*BayHalfC;
            Grid(0x737f76,40,2,(u,v)=>{
                float d=Mathf.Lerp(BayFrontC,BayAftC,u);
                return C(x,Mathf.Lerp(BellyC(d,BayHalfC),roof,v),d);
            },sign>0);
            for(int k=0;k<12;k++){
                float d=Mathf.Lerp(BayFrontC+.08f,BayAftC-.08f,k/11f);
                Rod(0x90988f,C(x*.978f,roof,d),C(x*.978f,BellyC(d,BayHalfC)+.065f,d),.018f,8);
            }
            for(int k=0;k<2;k++){
                float h=-.766f-.05f*k;
                Rod(k==0?Steel:Guard,C(x*.92f,h,BayFrontC+.02f),C(x*.92f,h,BayAftC-.02f),.013f,9);
            }
            float end=j==0?BayFrontC:BayAftC;
            Grid(0x717e75,18,1,(u,v)=>{
                float w=(2*u-1)*BayHalfC;
                return C(w,Mathf.Lerp(BellyC(end,Mathf.Abs(w)),roof,v),end);
            },j==0);
        }
        for(int j=0;j<2;j++)for(int aft=0;aft<2;aft++){
            int sign=j*2-1;
            float from=(aft==0?BayFrontC:BaySplitC)+.004f,to=(aft==0?BaySplitC:BayAftC)-.004f;
            var hinge=C(sign*BayHalfC,-1.457f,(from+to)*.5f);
            var panel=Begin((aft==0?"Concorde gear door 0 ":"Concorde aft nose door ")+j,root,hinge);
            if(aft==0)leg.Doors[j]=panel;else rearPanelsC[j]=panel;
            Vector3 Face(float u,float v,float h){
                float w=Mathf.Lerp(.003f,BayHalfC-.004f,u),d=Mathf.Lerp(from,to,v);
                return C(sign*w,BellyC(d,w)+h,d);
            }
            int count=aft==0?26:9;
            Grid(SkinPaint,10,count,(u,v)=>Face(u,v,0),sign>0);
            Grid(0x889189,10,count,(u,v)=>Face(u,v,.019f),sign<0);
            for(int edge=0;edge<2;edge++){
                Grid(0x5d6666,count,1,(u,v)=>Face(edge,u,v*.019f),(edge==0)!=(sign>0));
                Grid(0x646f6b,10,1,(u,v)=>Face(u,edge,v*.019f),(edge==0)==(sign>0));
            }
            for(int k=0;k<(aft==0?6:3);k++){
                float d=(k+.5f)/(aft==0?6:3);
                for(int i=0;i<4;i++)Rod(0x9ca39b,Face(.1f+i*.2f,d,.021f),Face(.3f+i*.2f,d,.021f),.007f,8);
                Rod(0x6d7876,Face(.96f,d-.034f,.019f),Face(.96f,d+.034f,.019f),.014f,10);
            }
        }
    }

    // Hispano nose unit. Nominal 31 x 10.75-14 tyres. The rotation axis
    // and oleo stroke belong to the existing truck and suspension.
    void NoseLegC(Vector3 hub,Vector3 pivot)
    {
        const int alloy=0xa5aca9,shade=0x6d7778,edge=0xb6bdba;
        Vector3 P(float x,float y,float z=0)=>hub+V(x,y,z);
        void Collar(float y,float h,float r,int paint)=>Rod(paint,P(0,y),P(0,y+h),r,24);
        Rod(alloy,pivot,P(0,1.08f),.119f,32);
        for(int j=0;j<4;j++)Collar(1.36f+j*.32f,.024f,.139f,shade);
        Collar(1.21f,.45f,.143f,alloy);
        Collar(1.58f,.118f,.169f,edge);
        Collar(.91f,.34f,.138f,alloy);
        Collar(.899f,.127f,.158f,shade);
        Collar(.889f,.027f,.166f,edge);
        Collar(.828f,.071f,.119f,Steel);
        Collar(.80f,.028f,.128f,shade);
        Rod(shade,P(-.423f,1.19f),P(.423f,1.19f),.072f,24);
        for(int s=-1;s<=1;s+=2){
            var basePin=P(s*.122f,1.68f,.024f);
            var anchor=pivot+V(s*.393f,-.039f,.005f);
            Rod(alloy,basePin,anchor,.059f,18);
            Rod(edge,Vector3.Lerp(basePin,anchor,.07f),Vector3.Lerp(basePin,anchor,.19f),.071f,18);
            Rod(shade,basePin-V(0,0,.076f),basePin+V(0,0,.076f),.078f,20);
            Rod(Steel,basePin-V(0,0,.085f),basePin+V(0,0,.085f),.041f,12);
            Rod(edge,P(s*.17f,1.19f),P(s*.407f,1.19f),.078f,20);
            Rod(Guard,P(s*.39f,1.19f),P(s*.402f,1.19f),.081f,20);
            Rod(Steel,P(s*.421f,1.19f),P(s*.436f,1.19f),.055f,16);
            Rod(shade,P(s*.413f,1.19f,-.082f),P(s*.413f,1.19f,.082f),.028f,12);
            for(int j=0;j<2;j++){
                float x=s*(.035f+j*.029f);
                Vector3 prev=pivot+V(x,0,.12f);
                for(int k=0;k<7;k++){
                    var next=P(x,Mathf.Lerp(3.3f,1.39f,k/6f),.15f+.026f*Mathf.Sin(k*.52f));
                    Rod(j==0?Steel:Guard,prev,next,j==0?.009f:.012f,8);
                    if(k%2==1)Box(shade,next,V(.037f,.029f,.048f));
                    prev=next;
                }
                var elbow=P(s*(.215f+.06f*j),1.344f,.087f);
                Rod(Guard,prev,elbow,.011f,9);
                Rod(Guard,elbow,elbow-V(0,.148f,.052f),.011f,9);
                Rod(Steel,elbow-V(0,.067f,.024f),elbow-V(0,.102f,.036f),.018f,8);
            }
        }
        for(int i=0;i<14;i++){
            float a=Tau*i/14;
            var nut=P(.15f*Mathf.Sin(a),1.695f,.15f*Mathf.Cos(a));
            Rod(Steel,nut,nut+Vector3.up*.017f,.011f,6);
        }
    }

    void NoseTruckC(Vector3 hub)
    {
        Vector3 P(float x,float y,float z=0)=>hub+V(x,y,z);
        Rod(0x939c9a,P(0,-.037f),P(0,.289f),.078f,26);
        Rod(0xc3c8c7,P(0,.259f),P(0,.301f),.084f,24);
        Rod(0x737e7f,P(-.088f,0),P(.088f,0),.094f,28);
        // Twin cheek plates and the towing fork sit between the tyres.
        for(int side=-1;side<=1;side+=2){
            float x=.044f*side;
            Rod(0xaab2b0,P(x,.21f,.04f),P(x,.046f,.223f),.022f,10);
            Rod(0x828d8e,P(x,.006f,.036f),P(x,.046f,.223f),.021f,10);
            Rod(Steel,P(x,.05f,.21f),P(x,-.069f,.275f),.014f,10);
        }
        Rod(0x828b8c,P(-.063f,.046f,.218f),P(.063f,.046f,.218f),.026f,16);
        Rod(Steel,P(-.06f,-.069f,.275f),P(.06f,-.069f,.275f),.018f,12);
    }

    internal const float LinkC=.443f;
    Transform lowerLinkC,upperLinkC;
    void SteeringLinksC(ConcordeGear leg)
    {
        var rootPin=leg.Hub+V(0,.226f,-.063f);
        for(int i=0;i<2;i++){
            var link=Begin("Concorde torque link "+i,leg.Truck,rootPin,leg.Hub);
            if(i==0)lowerLinkC=link;else upperLinkC=link;
            var end=rootPin+Vector3.up*LinkC;
            for(int s=-1;s<=1;s+=2){
                var a=rootPin+V(s*(i==0?.042f:.024f),0,0);
                var b=end+V(s*(i==0?.036f:.077f),0,0);
                Rod(0x9aa49e,a,b,.015f,10);
                Rod(0xb8bfbb,Vector3.Lerp(a,b,.16f),Vector3.Lerp(a,b,.27f),.021f,10);
            }
            Rod(0x929b9c,rootPin-Vector3.right*.066f,rootPin+Vector3.right*.066f,.027f,16);
            Rod(Steel,rootPin-Vector3.right*.074f,rootPin+Vector3.right*.074f,.016f,10);
            if(i==1)Rod(0x727c7d,end-Vector3.right*.094f,end+Vector3.right*.094f,.03f,16);
        }
    }
    void PoseLinksC(float stroke)
    {
        // The top pin is fixed to the steering collar, the lower to the
        // axle casting. Equal links fold aft as the oleo compresses.
        float rise=Mathf.Clamp((.861f-.226f-stroke)*.5f,0,LinkC);
        float angle=Mathf.Acos(rise/LinkC)*Mathf.Rad2Deg;
        lowerLinkC.localRotation=Quaternion.AngleAxis(-angle,Vector3.right);
        upperLinkC.localRotation=Quaternion.AngleAxis(angle,Vector3.right);
        upperLinkC.localPosition=lowerLinkC.localPosition+lowerLinkC.localRotation*(Vector3.up*LinkC);
    }

    void NoseWheelsC(Vector3 axle)
    {
        const float half=.221f,bead=.1778f;
        const int wall=0x191c20,tread=0x232529;
        Rod(Steel,axle-V(.311f,0,0),axle+V(.311f,0,0),.053f,22);
        for(int s=-1;s<=1;s+=2){
            Vector3 P(float x,float r,float a=0)=>axle+V(s*(half+x),r*Mathf.Cos(a),r*Mathf.Sin(a));
            void Band(int colour,float x0,float r0,float x1,float r1,int segments=48)=>
                Grid(colour,segments,1,(u,v)=>P(Mathf.Lerp(x0,x1,v),Mathf.Lerp(r0,r1,v),Tau*u),s<0);
            for(int side=-1;side<=1;side+=2){
                bool inside=side<0;
                Grid(wall,56,9,(u,v)=>{
                    float a=Mathf.PI*.5f*v;
                    return P(side*(.104f+.032525f*Mathf.Sin(a)),Mathf.Lerp(bead,.301f,v),Tau*u);
                },inside?s<0:s>0);
                Grid(tread,56,7,(u,v)=>{
                    float a=Mathf.PI*.5f*v;
                    return P(side*(.068f+.068525f*Mathf.Cos(a)),.301f+.089f*Mathf.Sin(a),Tau*u);
                },inside?s<0:s>0);
            }
            float Crown(float x)=>NoseRadiusC-.0037f*(x/.068f)*(x/.068f);
            float last=-.068f;
            for(int j=-2;j<=2;j++){
                float a=j*.027f-.0035f,b=a+.007f;
                Band(tread,last,Crown(last),a,Crown(a),56);
                Band(0x111419,a,Crown(a),a+.001f,Crown(a)-.0065f,56);
                Band(0x141619,a+.001f,Crown(a)-.0065f,b-.001f,Crown(b)-.0065f,56);
                Band(0x171a1d,b-.001f,Crown(b)-.0065f,b,Crown(b),56);
                last=b;
            }
            Band(tread,last,Crown(last),.068f,Crown(.068f),56);
            // Rolled outer edge, recessed dished web and axle cap.
            Band(0x60696c,-.103f,0,-.103f,bead);
            Band(0x8d9794,-.103f,bead,.107f,bead);
            Band(0xc4cbc6,.107f,bead,.117f,.172f);
            Band(0xb7bdb7,.117f,.172f,.117f,.161f);
            Band(0x888e89,.117f,.161f,.073f,.15f);
            Band(0x646d6b,.073f,.15f,.055f,.124f);
            Band(0x9ea6a3,.055f,.124f,.051f,.093f);
            Band(0x959d99,.051f,.093f,.095f,.065f);
            Band(0xbdc4c0,.095f,.065f,.121f,.06f);
            Band(0x737d7c,.121f,.06f,.121f,.047f);
            Rod(0x697473,P(.088f,0),P(.133f,0),.046f,24);
            Rod(0xa1aaa6,P(.132f,0),P(.143f,0),.036f,12);
            for(int k=0;k<12;k++){
                float a=Tau*k/12;
                Rod(Guard,P(.05f,.11f,a),P(.061f,.11f,a),.012f,10);
                Rod(0xc8ccc6,P(.061f,.11f,a),P(.071f,.11f,a),.0084f,6);
            }
            Rod(Guard,P(.063f,.145f,.29f),P(.099f,.142f,.29f),.0065f,8);
            Rod(Steel,P(.098f,.142f,.29f),P(.109f,.142f,.29f),.007f,8);
        }
    }
}
