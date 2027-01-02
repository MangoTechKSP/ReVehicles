using UnityEngine;

internal sealed partial class Jet
{
    // Local reconstruction of the keel-hinged doors. Stations are referenced
    // to the main axle. The aft lip stops forward of the flap cove.
    internal const float BayHalf=.718f;
    const float Keel=.231f, DoorWidth=2.129f, HingeY=-2.22f;
    readonly Transform[] mainLeaves=new Transform[2];

    Vector3 BaySkin(int s,float u,float dz)
    {
        float x=Keel+DoorWidth*u;
        return V(s*x,HingeY+.45f*u*u*u*u*u,NeoMain+dz);
    }

    void A318Belly()
    {
        for(int s=-1;s<=1;s+=2){
            // Loft from the existing ellipsoid to the straight door edges.
            // Both boundary sections use the same points as the door skins.
            foreach(int end in new[]{-1,1}){
                // Aft of the XLR wheel bay the belly continues under the
                // rear centre tank. Keep the transverse door lip unchanged.
                float reach=xlr&&end<0?7.14f:4.64f;
                float far=4.4f+NeoWing+end*reach;
                float start=NeoMain+end*BayHalf;
                Vector3 Profile(float u,float v){
                    float z=Mathf.Lerp(start,far,v);
                    float q=(z-4.4f-NeoWing)/reach;
                    // Flatten the run until the last panel under the RCT.
                    if(xlr&&end<0)q=Mathf.Lerp(q,-q*q,.72f);
                    float r=Mathf.Sqrt(Mathf.Max(0,1-q*q));
                    float a=u*Mathf.PI;
                    float pad=xlr&&end<0?.067f*Mathf.SmoothStep(0,1,v*4):0;
                    var original=V(s*(1.968f+pad)*r*Mathf.Sin(a),-1.65f-(.566f+pad)*r*Mathf.Cos(a),z);
                    var lip=u<.06f?V(s*Keel*u/.06f,HingeY,z):
                        u<.70f?BaySkin(s,(u-.06f)/.64f,z-NeoMain):
                        Vector3.Lerp(BaySkin(s,1,z-NeoMain),V(1.476f*s,-.81f,z),(u-.70f)/.30f);
                    return Vector3.Lerp(lip,original,Mathf.SmoothStep(0,1,Mathf.Abs(z-start)/1.48f));
                }
                Grid(Belly,50,36,Profile,s*end<0);
                // Fore and aft bay webs and their longitudinal angle sections.
                Grid(0x485460,35,1,(u,v)=>{
                    var edge=Profile(.70f*u,0);
                    return Vector3.Lerp(edge,V(edge.x,-.552f,edge.z),v);
                },s*end>0);
                for(int j=0;j<5;j++){
                    float u=.09f+.188f*j;
                    var foot=BaySkin(s,u,end*(BayHalf-.014f));
                    Rod(0x798792,foot+Vector3.up*.056f,V(foot.x,-.577f,foot.z),.018f,8);
                }
                var p=V(.321f*s,-.817f,NeoMain+end*(xlr?.649f:.616f));
                for(int j=0;j<3;j++){
                    var a=p-Vector3.up*(j*.079f);
                    Hose(j==0?Al:Hydraulic,a,a+V(.859f*s,.12f,0),a+V(1.14f*s,-.36f,0),a+V(1.888f*s,-.194f,0),.014f);
                }
            }
            // A return closes the height change from the well roof to
            // the inboard wing box. The fairing flanks frame the leg skin.
            Vector3 Roof(float t,float f){
                float z=NeoMain-NeoWing+BayHalf*(2*t-1);
                float x=2.208f;
                float k=Mathf.InverseLerp(NeoFoil(s,x,0,0).z,NeoFoil(s,x,1,0).z,z);
                return NeoFoil(s,x,k,f)+Vector3.forward*NeoWing;
            }
            foreach(bool back in new[]{false,true})
                Grid(0x38434d,10,1,(u,v)=>{
                    var p=Roof(u,.98f);
                    return Vector3.Lerp(p,V(s*2.208f,-.54f,p.z),v);
                },back);
            // Roll the two seals up into the airfoil. The leading side
            // has more space to blend than the side next to the flap cove.
            Vector3 Shoulder(float x,float z,float h,float run){
                float t=Mathf.InverseLerp(NeoFoil(s,x,0,0).z,NeoFoil(s,x,1,0).z,z);
                float high=NeoFoil(s,x,t,-1).y+.014f;
                return V(s*x,Mathf.Lerp(h,high,run),z+NeoWing);
            }
            foreach(int end in new[]{-1,1}){
                Vector3 Flank(float u,float v){
                    float x=Mathf.Lerp(2.36f,4.109f,u);
                    float span=end<0?BayHalf-.486f:.47f;
                    float z=NeoMain-NeoWing+end*(.486f+span*v);
                    return Shoulder(x,z,Mathf.Lerp(-1.77f,-1.19f,u),Mathf.SmoothStep(0,1,v));
                }
                Grid(0xbec9cf,16,14,Flank,s*end<0);
                Grid(0x596570,16,1,(u,v)=>{
                    var p=Flank(u,0);
                    return Shoulder(Mathf.Abs(p.x),p.z-NeoWing,p.y,v);
                },s*end>0);
                // Close the wedge where the rolled seal meets the deeper
                // belly web. Its exposed edge follows the door frame,
                // leaving the centre of the bay open for the folded strut.
                Vector3 Corner(float u,float v){
                    var p=Flank(0,u);
                    float z=NeoMain+end*(BayHalf+.368f*u);
                    var lip=V(s*(2.36f-.39f*u),-1.77f+.172f*u,z);
                    return Vector3.Lerp(p,lip,v);
                }
                foreach(bool inside in new[]{false,true})
                    Grid(inside?0x485460:Belly,14,3,Corner,inside^(s*end>0));
                Grid(Belly,14,4,(u,v)=>{
                    var p=Corner(u,1);
                    return Vector3.Lerp(p,V(1.59f*s,-1.46f,p.z),v);
                },s*end<0);
                var tip=Corner(1,0);
                Panel(Belly,tip,Corner(1,1),V(1.59f*s,-1.46f,Corner(1,1).z),
                    V(1.83f*s,-.91f,tip.z),true);
            }
            Grid(0xbec9cf,24,10,(u,v)=>{
                float dz=Mathf.Lerp(-BayHalf,.956f,u);
                float span=dz<0?BayHalf-.486f:.47f;
                float q=Mathf.Clamp01((Mathf.Abs(dz)-.486f)/span);
                float h=Mathf.SmoothStep(0,1,q);
                float x=4.109f+.192f*v;
                return Shoulder(x,NeoMain-NeoWing+dz,-1.19f,Mathf.Max(h,Mathf.SmoothStep(0,1,v)));
            },s>0);
            // The outboard lip under the leg fairing backs the joint
            // between the main leaf and the folding strut fittings.
            Grid(Guard,21,5,(u,v)=>{
                float z=NeoMain+Mathf.Lerp(-BayHalf,BayHalf,u);
                float x=2.36f+.089f*v;
                return V(s*x,-1.756f+.164f*v*v,z);
            },s>0);
            var hinge=BaySkin(s,0,0);
            Box(Belly,V(s*Keel*.5f,HingeY+.032f,NeoMain),V(Keel,.064f,BayHalf*2));
            Box(0x404953,V(.147f*s,-1.368f,NeoMain),V(.143f,1.61f,2*BayHalf));
            Box(0x38434d,V(1.119f*s,-.548f,NeoMain),V(2.238f,.028f,2*BayHalf));
            foreach(int j in new[]{-1,0,1}){
                var p=hinge+Vector3.forward*(.512f*j);
                Rod(Steel,p-Vector3.forward*.091f,p+Vector3.forward*.091f,.027f,12);
                Rod(Al,p-Vector3.forward*.039f,p+Vector3.forward*.039f,.031f,12);
            }
            // A dark gasket marks the gap to the landing gear fairing.
            foreach(int k in new[]{-1,1})
                Grid(Guard,32,1,(u,v)=>BaySkin(s,u,k*(BayHalf-.022f*v))+Vector3.up*.008f,s*k<0);
        }
    }

    void A318MainLeaf(int s)
    {
        var pivot=BaySkin(s,0,0);
        mainLeaves[s<0?0:1]=Begin((xlr?"XLR main door ":a319n?"A319neo main door ":a318?"A318 main door ":"Airbus main wheel bay door ")+s,root,pivot);
        Vector3 P(float u,float v,float thickness=0)=>
            BaySkin(s,u,(2*v-1)*(BayHalf-.010f))+Vector3.up*thickness;
        Grid(Belly,32,2,(u,v)=>P(u,v),s<0);
        Grid(0x93a1a7,32,2,(u,v)=>P(u,v,.024f),s>0);
        foreach(int k in new[]{0,1}){
            Grid(Guard,32,1,(u,v)=>P(u,k,.024f*v),(k==0)==(s>0));
            Grid(Steel,2,1,(u,v)=>P(k,u,.024f*v),(k==0)==(s>0));
            float v0=k==0?.052f:.948f;
            Grid(StrutPaint,32,6,(u,v)=>P(.025f+.949f*u,v0+.033f*(v-.5f),.024f+.024f*Mathf.Sin(v*Mathf.PI)),s>0);
            for(int j=0;j<19;j++){
                var p=P(.038f+j*.051f,v0);
                Rod(Pin,p,p-Vector3.up*.003f,.005f,6);
            }
        }
        foreach(float u in new[]{.108f,.327f,.573f,.781f,.943f})
            Grid(0x657581,6,2,(v,t)=>P(u+.026f*(v-.5f),.061f+.878f*t,.024f+.022f*Mathf.Sin(v*Mathf.PI)),s>0);
        foreach(int k in new[]{-1,1}){
            var a=P(.149f,.5f+k*.329f,.024f);
            Rod(Al,a,a+Vector3.up*.029f,.054f,18);
            Rod(Steel,a+Vector3.up*.029f,a+Vector3.up*.034f,.033f,16);
        }
    }

    void A318DoorMotion(float gear)
    {
        float travel=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(gear,1-gear)/.19f));
        for(int i=0;i<2;i++)
            mainLeaves[i].localRotation=Quaternion.AngleAxis((i==0?102:-102)*travel,Vector3.forward);
    }
}
