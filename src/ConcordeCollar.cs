using UnityEngine;

internal sealed partial class Jet
{
    // The aft lip and the first fixed frame must have identical sampling
    // to the two neighbouring meshes. Leave sliding room below the hinge.
    const float NoseLipC=6.553f;
    const int RingC=64,CollarStepsC=8;
    Mesh collarC;
    Vector3 collarPivotC;
    Vector3[] collarPointsC;
    float collarAngleC=-1;
    static Vector3 NoseRingC(int side,float d,float v)
    {
        float low=SectionC(d,3),high=SectionC(d,4);
        float y=v<=0?low:v>=1?high:Mathf.Lerp(low,high,.5f-.5f*Mathf.Cos(Mathf.PI*v));
        return SkinC(side,d,y);
    }

    static Vector3 FixedRingC(int side,float d,int i)
    {
        float lo=DeckSillC(d),hi=DeckHeaderC(d);
        float y=i<24?Mathf.Lerp(SectionC(d,3),lo,1-Mathf.Cos(i/24f*Mathf.PI*.5f)):
            i<48?Mathf.Lerp(lo,hi,(i-24)/24f):
            i<62?Mathf.Lerp(hi,SectionC(d,4),Mathf.Sin((i-48)/14f*Mathf.PI*.5f)):SectionC(d,4);
        return SkinC(side,d,y);
    }

    void BuildCollarC(Vector3 pivot)
    {
        collarPivotC=pivot;
        Begin("Concorde fixed windshield apron",root,Vector3.zero);
        // Adapt the circular nose stations to the sill, pane and crown
        // samples without a T-junction across the pressure bulkhead.
        foreach(int side in new[]{-1,1}){
            Grid(SkinPaint,8,RingC,(u,v)=>{
                float d=Mathf.Lerp(NoseJointC,7.04f,u);
                int i=Mathf.RoundToInt(v*RingC);
                int k=Mathf.RoundToInt(i*62f/RingC);
                if(u==1)return FixedRingC(side,7.04f,k);
                var point=NoseRingC(side,d,v);
                float y=Mathf.Lerp(point.y,FixedRingC(side,d,k).y,u*u);
                return SkinC(side,d,y);
            },side<0);
        }
        Flush();
        var node=new GameObject("Concorde sliding nose collar");
        node.transform.SetParent(root,false);
        collarC=new Mesh{name=node.name};
        collarC.MarkDynamic();
        collarPointsC=new Vector3[(CollarStepsC+1)*RingC*2];
        var indices=new int[CollarStepsC*RingC*12];
        int n=0;
        for(int k=0;k<CollarStepsC;k++)for(int i=0;i<RingC*2;i++){
            int a=k*RingC*2+i,b=k*RingC*2+(i+1)%(RingC*2);
            indices[n++]=a;indices[n++]=a+RingC*2;indices[n++]=b;
            indices[n++]=b;indices[n++]=a+RingC*2;indices[n++]=b+RingC*2;
        }
        FitCollarC();
        collarC.triangles=indices;
        collarC.RecalculateNormals();
        node.AddComponent<MeshFilter>().sharedMesh=collarC;
        node.AddComponent<MeshRenderer>().sharedMaterial=Paint(SkinPaint);
    }

    void FitCollarC()
    {
        if(collarAngleC==NoseC)return;
        collarAngleC=NoseC;
        for(int k=0;k<=CollarStepsC;k++){
            float t=k/(float)CollarStepsC;
            var turn=Quaternion.Euler(NoseC*(1-t),0,0);
            float d=Mathf.Lerp(NoseLipC,NoseJointC,t);
            for(int i=0;i<RingC*2;i++){
                float v=i<=RingC?i/(float)RingC:(2*RingC-i)/(float)RingC;
                var p=NoseRingC(i<=RingC?1:-1,d,v);
                collarPointsC[k*RingC*2+i]=collarPivotC+turn*(p-collarPivotC);
            }
        }
        collarC.vertices=collarPointsC;
        collarC.RecalculateBounds();
        collarC.RecalculateNormals();
    }

    void WiperC(int side)
    {
        Vector3 Sweep(float t,float gap){
            float d=7.477f+.342f*t;
            return SkinC(side,d,Mathf.Lerp(DeckSillC(d),DeckHeaderC(d),.14f+.68f*t),-gap);
        }
        var axle=SkinC(side,7.358f,DeckSillC(7.358f)-.026f,-.016f);
        var cap=axle+V(side*.014f,.016f,0);
        Rod(0x4c5355,axle,cap,.026f,18);
        Rod(Al,cap,cap+Vector3.up*.008f,.010f,12);
        Vector3 Arm(float t){
            float d=Mathf.Lerp(7.358f,7.648f,t);
            float y=Mathf.Lerp(DeckSillC(d)-.026f,Mathf.Lerp(DeckSillC(d),DeckHeaderC(d),.48f),t);
            return SkinC(side,d,y,-.032f);
        }
        for(int j=0;j<20;j++){
            float a=j/20f,b=(j+1)/20f;
            Rod(Dark,Arm(a),Arm(b),.009f,10);
            Rod(0x24282a,Sweep(a,.010f),Sweep(b,.010f),.0065f,10);
            Rod(0x4b5355,Sweep(a,.018f),Sweep(b,.018f),.004f,8);
        }
        Rod(Dark,Sweep(.5f,.014f),Arm(1),.011f,12);
    }
}
