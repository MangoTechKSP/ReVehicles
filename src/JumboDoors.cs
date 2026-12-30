using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] jumboExtra=new Transform[6],jumboExtraHandles=new Transform[6];
    internal bool JumboOpen {get;private set;}
    internal static float JumboExitZ(int i)=>JumboDatum-jumboExits[i<4?i%2:2+(i-4)%3];
    internal static int JumboExitSide(int i)=>i<2||i>=4&&i<=6?-1:1;
    internal readonly float[] jumboExtraTravel=new float[6];

    void JumboEntry(int s,int j)
    {
        bool upper=j==5;
        float d=upper?15.45f:jumboExits[j],w=upper?.49f:.535f;
        float y0=upper?2.26f:-.48f,y1=upper?4.03f:1.45f;
        float z=JumboDatum-d;
        Vector3 P(float x,float t,float depth)=>JumboSide(s,d+w*x,Mathf.Lerp(y0,y1,t),depth);
        Begin("747 jamb "+(j+1)+(s<0?"L":"R"),root,Vector3.zero);
        for(int k=-1;k<=1;k+=2){
            Grid(Al,1,15,(u,v)=>P(k,v,u*.1f),k==s);
            Grid(Al,10,1,(u,v)=>P(2*u-1,(k+1)*.5f,v*.1f),k!=s);
            Grid(Guard,1,16,(u,v)=>P(k*(1+.033f*u),v,-.003f),k!=s);
            Grid(SkinPaint,1,16,(u,v)=>P(k*(1.033f+.083f*u),v,-.004f),k!=s);
        }
        var center=P(0,.5f,0);
        var leaf=Begin("747 exit "+(upper?"U":(j+1).ToString())+(s<0?"L":"R"),root,center);
        int idx=j+(s<0?0:2);
        if(j<2)doors[idx]=leaf;
        else if(!upper)jumboExtra[(s<0?0:3)+j-2]=leaf;
        Grid(SkinPaint,8,18,(u,v)=>P(1.997f*u-.9985f,v,0),s<0);
        Grid(0xdadad6,8,18,(u,v)=>P(1.997f*u-.9985f,v,.093f),s>0);
        for(int k=-1;k<=1;k+=2){
            Grid(Guard,2,18,(u,v)=>P(.9985f*k,v,.093f*u),s==k);
            Grid(Al,10,1,(u,v)=>P(2*u-1,(k+1)*.5f,v*.093f),s!=k);
            Grid(Rubber,1,18,(u,v)=>P(k*(.978f+.019f*u),v,-.001f),s!=k);
            Grid(Rubber,9,1,(u,v)=>P(2*u-1,Mathf.Abs((k+1)*.5f-.005f*v),-.001f),s<0);
        }
        for(int side=-1;side<=1;side+=2){
            float depth=side>0?.097f:-.007f;
            Vector3 Oval(float theta,float t,float delta)=>P(Mathf.Cos(theta)*t*.201f,.635f+.079f*t*Mathf.Sin(theta),depth+delta*side);
            Grid(Al,36,2,(u,v)=>Oval(Tau*u,1.11f-.12f*v,.009f*v),s==side);
            Grid(Guard,36,1,(u,v)=>Oval(Tau*u,.99f-.12f*v,.009f),s==side);
            Grid(Glass,36,1,(u,v)=>Oval(Tau*u,.87f-.869f*v,.01f),s==side);
            Grid(Al,6,3,(u,v)=>P(-.801f+u*.362f,.402f+v*.083f,depth+.004f*side),s==side);
            var a=P(-.725f,.446f,depth+.022f*side);
            Rod(Guard,a,a+Vector3.back*.129f,.018f,12);
        }
        var outer=P(-.59f,.488f,-.009f);
        for(int k=-1;k<=1;k+=2)Rod(0xba302a,outer,outer+V(0,.014f*k,.041f*s),.005f,8);
        Grid(0xc8c8c4,10,6,(u,v)=>P((u-.5f)*1.74f,.072f+v*.285f,.098f+.147f*Mathf.Sin(v*Mathf.PI*.92f)),s>0);
        var inner=P(.42f,.47f,.164f);
        var hinge=Begin("747 arming lever",leaf,inner,center);
        if(j<2)doorHandles[idx]=hinge;
        else if(!upper)jumboExtraHandles[(s<0?0:3)+j-2]=hinge;
        Rod(Guard,inner,inner+V(0,.24f,.012f),.021f,14);
        Rod(Al,inner+V(0,.22f,0),inner+V(0,.22f,-.15f),.018f,16);
        Box(0xab211e,inner+V(0,.22f,-.096f),V(.04f,.043f,.08f));
        Flush();
    }

    void JumboDoorMotion(float together)
    {
        JumboOpen=false;
        for(int s=-1;s<=1;s+=2)for(int j=0;j<5;j++){
            int index=s<0?j:j+2,aux=(s<0?0:3)+j-2;
            var leaf=j<2?doors[index]:jumboExtra[aux];
            float input=j<2?(individualEntries?entryTravel[index]:together):jumboExtraTravel[aux];
            float unlock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.15f,input));
            JumboOpen|=input>.01f;
            var handle=j<2?doorHandles[index]:jumboExtraHandles[aux];
            handle.localRotation=Quaternion.Euler(-84*unlock,0,0);
            float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.47f,input));
            float move=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,1,input));
            float swell=Mathf.Sin(move*Mathf.PI);
            float d=jumboExits[j];
            float amount=-.022f*unlock+.423f*reach+.34f*swell;
            leaf.localPosition=JumboSide(s,d,.485f)+V(s*amount,.024f*unlock,1.158f*move);
            leaf.localRotation=Quaternion.Euler(0,s*(7*swell-2*(unlock-reach)),0);
        }
    }

    void JumboWindscreen(int s)
    {
        Begin("747 windscreen "+s,root,Vector3.zero);
        // A faceted six-light windscreen. The lower and upper frames have
        // different longitudinal stations. Blend the shell into the frames,
        // keeping the pillar width independent of the curvature of the loft.
        float[] sill={4.48f,5.437f,6.398f,7.56f};
        float[] brow={5.596f,6.026f,6.827f,7.56f};
        Vector3[] bottom={V(0,2.966f,JumboDatum-sill[0]),V(s*1.058f,3.018f,JumboDatum-sill[1]),
            V(s*1.362f,3.028f,JumboDatum-sill[2]),JumboSide(s,7.56f,3.088f)};
        Vector3[] top={V(0,3.698f,JumboDatum-brow[0]),V(s*.919f,3.698f,JumboDatum-brow[1]),
            V(s*1.147f,3.698f,JumboDatum-brow[2]),JumboSide(s,7.56f,3.692f)};
        Vector3 Interior(Vector3 p,float t){
            p.x*=1-.039f*t;p.z-=Mathf.Max(0,1-Mathf.Abs(p.x)*.72f)*.057f*t;
            p.y-=.048f*t;return p;
        }
        for(int k=0;k<3;k++){
            Vector3 Pane(float u,float v)=>Vector3.Lerp(Vector3.Lerp(bottom[k],bottom[k+1],u),
                Vector3.Lerp(top[k],top[k+1],u),v);
            for(int side=0;side<=1;side++){
                int color=side==0?SkinPaint:0x786c60;
                bool reverse=(s<0)!=(side==1);
                Grid(color,24,5,(u,v)=>{
                    float d=Mathf.Lerp(sill[k],sill[k+1],u);
                    var a=JumboSide(s,d,2.966f,.097f*side);
                    var b=Interior(Pane(u,0),side);
                    return Vector3.Lerp(a,b,v);
                },reverse);
                Grid(color,24,12,(u,v)=>{
                    float d=Mathf.Lerp(brow[k],brow[k+1],u);
                    var edge=Pane(u,1);
                    float crown=new JumboSection(d).top;
                    float h=Mathf.Lerp(edge.y,crown,Mathf.Sin(v*Mathf.PI*.5f));
                    var p=JumboSide(s,d,h,.097f*side);
                    var b=Interior(edge,side);
                    var tangent=JumboSide(s,d,edge.y,.097f*side);
                    p.x*=Mathf.Abs(tangent.x)>.00001f?b.x/tangent.x:0;
                    p.z=Mathf.Lerp(b.z,p.z,v);
                    p.y=Mathf.Lerp(b.y,crown-.097f*side,Mathf.Sin(v*Mathf.PI*.5f));
                    return p;
                },reverse);
            }
            float left=k==0?.042f:.04f,right=k==0?.033f:k==1?.04f:.058f;
            Vector3 Inset(float u,float v,float margin,float depth){
                var p=Pane(Mathf.Lerp(left*margin,1-right*margin,u),Mathf.Lerp(.053f*margin,1-.055f*margin,v));
                return Interior(p,depth);
            }
            Grid(Glass,12,8,(u,v)=>Inset(u,v,1,0),s<0);
            for(int side=0;side<4;side++){
                Vector3 Edge(float u,float m,float t)=>side==0?Inset(u,0,m,t):side==1?Inset(1,u,m,t):
                    side==2?Inset(1-u,1,m,t):Inset(0,1-u,m,t);
                Grid(SkinPaint,12,3,(u,v)=>Edge(u,v*.72f,-.079f*Mathf.Sin(v*Mathf.PI)),s<0);
                Grid(Rubber,12,2,(u,v)=>Edge(u,.72f+.28f*v,-.036f),s<0);
                Grid(0x3c3733,12,3,(u,v)=>Edge(u,1,Mathf.Lerp(-.04f,1,v)),s<0);
                Grid(0x50473e,12,3,(u,v)=>Edge(u,v,1),s>0);
                for(int i=0;i<6;i++){
                    var pos=Edge((i+.5f)/6,.38f,-.09f);
                    Ball(0x9b9e9b,pos,V(.004f,.004f,.004f),6);
                }
            }
            if(k==0){
                var pivot=Interior(Pane(.906f,.018f),-.49f);
                var linkage=Interior(Pane(.493f,.120f),-.53f);
                var blade=Interior(Pane(.493f,.135f),-.272f);
                Rod(Guard,pivot,linkage,.012f,10);
                Rod(Al,pivot+Vector3.up*.016f,linkage+Vector3.up*.016f,.006f,8);
                Rod(Guard,linkage,blade,.017f,10);
                Rod(Rubber,Interior(Pane(.119f,.108f),-.25f),Interior(Pane(.857f,.169f),-.26f),.012f,10);
                Ball(Guard,pivot,V(.045f,.024f,.031f),14);
            }
        }
    }

    void JumboBulkhead()
    {
        cockpitFinish=false;
        Begin("Upper flight deck partition",cabin,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            for(int face=-1;face<=1;face+=2){
                float d=9+.016f*face;
                Grid(face>0?0xd8d7d2:0x786355,4,22,(u,v)=>{
                    float y=2.26f+1.88f*v;
                    return V(s*Mathf.Lerp(.371f,JumboWidth(d,y)-.066f,u),y,JumboDatum-d);
                },s!=face);
                Grid(0xc5bcb0,4,10,(u,v)=>{
                    float y=Mathf.Lerp(4.14f,new JumboSection(d).top,v);
                    return V(s*JumboWidth(d,y)*u,y,JumboDatum-d);
                },s!=face);
            }
        }
    }
    void JumboMarks(int s)
    {
        Begin("747 paint and service markings "+s,root,Vector3.zero);
        Titles(s);
        foreach(float d in new[]{2.21f,3.07f,8.6f,18.01f,21.78f,55.97f,59.25f}){
            for(int i=0;i<19;i++){
                float a=.049f+.068f*i;
                var p=JumboSide(s,d,a,-.004f);
                Rod(Al,p,p+Vector3.right*.002f*s,.004f,6);
            }
        }
        for(int j=0;j<3;j++){
            float d=4.1f+j*.37f;var p=JumboSide(s,d,-.196f,-.014f);
            Rod(Steel,p,p+V(.166f*s,0,.063f),.018f,12);
            Rod(Al,p+V(.166f*s,0,.063f),p+V(.166f*s,0,.246f),.011f,12);
        }
        for(int j=0;j<2;j++){
            var p=JumboSide(s,50.35f+j*.482f,.985f,-.008f);
            Box(j==0?0x334e85:0x9e303a,p,V(.025f,.248f,.46f));
        }
        foreach(float d in new[]{13.62f,23.28f,35.29f,48.92f}){
            var a=new JumboSection(d);
            var p=V(.042f*s,a.top-.012f,JumboDatum-d);
            Panel(SkinPaint,p,p+V(0,.253f,-.139f),p+V(0,.243f,-.237f),p+V(0,0,-.391f),true);
        }
    }
}
