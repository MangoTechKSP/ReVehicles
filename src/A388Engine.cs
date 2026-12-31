using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] fans388=new Transform[4],sleeves388=new Transform[4];
    readonly Vector3[] sleeveRest388=new Vector3[4];
    readonly Material[] coreGlow388=new Material[4];
    readonly float[] rotorTurn388=new float[4];
    static readonly float[,] Trent900Profile={
        {0,1.511f},{.074f,1.657f},{.199f,1.736f},{.410f,1.787f},{1.117f,1.801f},{2.15f,1.770f},
        {3.29f,1.711f},{4.22f,1.630f},{5.19f,1.445f},{5.89f,1.267f}
    };
    void Build388Engine(int index,Transform spar,Vector3 pivot)
    {
        int side=index<2?-1:1;
        float x=Airbus380.EngineX(index);
        var at=X388(side*x,Airbus380.EngineY(index),Airbus380.EngineStation(index));
        coreGlow388[index]=Paint(0x6636740+index);
        coreGlow388[index].EnableKeyword("_EMISSION");
        coreGlow388[index].SetColor("_EmissionColor",Color.black);
        float Radius(float d)=>Loft388(Trent900Profile,d,1);
        Vector3 Ring(float theta,float d,float r)=>at+V(r*Mathf.Cos(theta),r*Mathf.Sin(theta),-d);
        void Wall(int paint,float from,float to,float a,float b,bool interior=false,int count=92)
        {
            Grid(paint,count,9,(u,v)=>Ring(Tau*u,Mathf.Lerp(from,to,v),Mathf.Lerp(a,b,v)),(from<to)!=interior);
        }

        Begin("Trent 970-84 intake lip "+(index+1),spar,at,pivot);
        for(int i=1;i<Trent900Profile.GetLength(0);i++){
            int j=i;
            if(Airbus380.Reverses(index)&&i>=7)break;
            Grid(i<4?InletMetal:Cowl,102,12,(u,v)=>{
                float d=Mathf.Lerp(Trent900Profile[j-1,0],Trent900Profile[j,0],v);
                return Ring(Tau*u,d,Radius(d));
            },true);
        }
        Wall(InletMetal,0,.171f,1.511f,1.484f,true);
        Wall(0x737b7f,.171f,.784f,1.484f,1.482f,true);
        Wall(0x455058,.784f,1.790f,1.482f,1.476f,true);
        Wall(0x353d43,1.790f,2.55f,1.476f,1.416f,true);
        Wall(0x29343c,2.55f,2.918f,1.416f,.359f,true);
        for(int j=0;j<49;j++){
            float angle=Tau*j/49;
            Panel(0x62707a,Ring(angle,2.884f,.359f),Ring(angle+.035f,2.57f,1.419f),
                Ring(angle+.059f,2.731f,1.419f),Ring(angle+.024f,2.921f,.359f),true);
        }
        foreach(float d in new[]{.486f,1.145f,2.464f,3.102f})
            Grid(0x65727b,100,2,(u,v)=>Ring(Tau*u,d+.0053f*v,Radius(d)+.003f),true);
        int sideCut=side>0?1:-1;
        foreach(int n in new[]{-1,1}){
            var p=Ring(n==sideCut?.27f:2.89f,1.548f,Radius(1.548f));
            Panel(0x93a0a9,p,p+V(n*.283f,.089f,-.486f),p+V(n*.157f,.052f,-1.14f),
                p+V(0,0,-.922f),true);
        }

        Begin("Trent 900 separate bypass and core exhaust "+(index+1),spar,at,pivot);
        Wall(0x798089,3.29f,5.81f,1.498f,1.201f);
        Wall(0x555f66,4.68f,5.89f,1.11f,1.287f,true);
        Wall(0xa09d92,4.88f,6.09f,.993f,.887f);
        Wall(0x8d8882,6.09f,7.32f,.887f,.754f);
        Wall(0x76736b,7.32f,7.63f,.754f,.715f);
        Wall(0x6636740+index,7.63f,7.17f,.715f,.282f,true);
        Wall(0x8b877b,6.60f,7.71f,.281f,.192f);
        Wall(0x807b70,7.71f,8.17f,.192f,.018f);
        if(Airbus380.Reverses(index)){
            for(int slice=0;slice<42;slice++){
                float angle=Tau*(slice+.5f)/42;
                for(int bar=0;bar<6;bar++){
                    float d=3.43f+.116f*bar;
                    Panel(0x80858c,Ring(angle-.054f,d,1.501f),Ring(angle+.061f,d,1.501f),
                        Ring(angle+.053f,d+.048f,1.701f),Ring(angle-.061f,d+.048f,1.701f),true);
                }
            }
            sleeves388[index]=Begin("Trent 900 inboard sleeve "+(index+1),spar,at,pivot);
            sleeveRest388[index]=sleeves388[index].localPosition;
            Grid(Cowl,101,41,(u,v)=>{
                float d=Mathf.Lerp(3.29f,5.89f,v);
                return Ring(Tau*u,d,Radius(d)+.003f);
            },true);
            Wall(0x969a9e,5.82f,5.92f,1.289f,1.244f);
        }

        Begin("A380 Trent 900 pylon "+(index+1),spar,at,pivot);
        for(int face=-1;face<=1;face+=2){
            int sign=face;
            Grid(0xb0bac3,46,26,(u,v)=>{
                float d=Mathf.Lerp(.895f,6.89f,u);
                var beam=Foil388(side,x,.068f+.569f*u,-1);
                float width=.283f*Mathf.Pow(Mathf.Sin(u*Mathf.PI),.73f);
                return Vector3.Lerp(Ring(Mathf.PI*.5f,d,Mathf.Max(.744f,Radius(d)-.104f)),beam,v)+
                    Vector3.right*(sign*width*(1+.39f*Mathf.Sin(v*Mathf.PI)));
            },face>0);
        }

        fans388[index]=Begin("Trent 900 24-blade rotor "+(index+1),spar,at,pivot);
        Wall(0x41484d,.70f,.945f,.026f,.156f);
        Wall(0x4e5256,.945f,1.30f,.156f,.310f);
        Wall(0x565958,1.30f,1.76f,.310f,.375f);
        Grid(0xf2f1e2,56,3,(u,v)=>Ring(8.51f*u+.12f*v,.722f+.541f*Mathf.Pow(u,1.76f)+.006f*v,.026f+.269f*u));
        for(int j=0;j<24;j++){
            float a=Tau*j/24;
            for(int sideBlade=-1;sideBlade<=1;sideBlade+=2){
                int lip=sideBlade;
                Grid(lip>0?0x6a737c:0x484f58,29,15,(u,v)=>{
                    float width=Mathf.Lerp(.193f,.116f,u),sweep=.155f*u*u-.225f*u;
                    float depth=1.451f+.153f*u+(v-.5f)*(.280f-.113f*u)+lip*.023f*Mathf.Sin(v*Mathf.PI);
                    return Ring(a+sweep+width*v,depth,Mathf.Lerp(.351f,1.4732f,u));
                },lip>0);
            }
        }
        Flush();
    }

    internal Vector3 TrentSoundPosition388(int i,bool inlet)
    {
        var rotor=fans388[i];
        return rotor.parent.TransformPoint(rotor.localPosition+Vector3.forward*(inlet?1.39f:-4.79f));
    }

    void Pose388Engines(float dt)
    {
        for(int i=0;i<4;i++){
            float n=jumboN1[i];
            rotorTurn388[i]=Mathf.Repeat(rotorTurn388[i]+16440*n*dt,360);
            fans388[i].localRotation=Quaternion.Euler(0,0,rotorTurn388[i]);
            if(sleeves388[i])sleeves388[i].localPosition=sleeveRest388[i]-Vector3.forward*(.764f*Reverse388);
            coreGlow388[i].SetColor("_EmissionColor",new Color(.310f,.109f,.035f)*(.24f*n*n));
        }
    }
}
