using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    // Span stations at the planform break, pylons and control boundaries.
    // Leading and trailing edges in metres aft of the radome.
    static readonly float[] jqSpan={2.68f,6.2f,9.8f,13.3f,15.32f,18.85f,22.52f,25.2f,28.1f,30.22f,31.45f};
    float JumboLead(float x)=>(intercontinental?22.52f:18.46f)+.917f*Mathf.Min(x,11.68f)+.816f*Mathf.Max(0,x-11.68f);
    float JumboRear(float x)=>(intercontinental?39.96f:34.58f)+.296f*Mathf.Min(x,12.1f)+.609f*Mathf.Max(0,x-12.1f);
    float JumboChord(float x)=>JumboRear(x)-JumboLead(x);
    internal Vector3 JumboFoil(int s,float x,float t,float face)
    {
        float c=JumboChord(x),u=Mathf.Clamp01(t);
        float thick=Mathf.Lerp(.141f,.097f,Mathf.Clamp01((x-3)/19));
        float y=-1.01f+(x-3)*.0505f-.314f*Mathf.Pow(Mathf.Clamp01((x-17)/14.45f),2);
        float incidence=Mathf.Lerp(.048f,-.022f,x/31.45f);
        float camber=c*(.052f*u*(1-u)+incidence*(.36f-t));
        float h=5*c*thick*(.2969f*Mathf.Sqrt(u)-.126f*u-.3516f*u*u+.2843f*u*u*u-.1015f*u*u*u*u);
        return V(s*x,y+camber+face*h,JumboDatum-JumboLead(x)-c*t);
    }

    Vector3 JumboWingNormal(int side,float x,float t,int face)
    {
        float chord=Mathf.Clamp(t,.001f,.999f);
        var across=JumboFoil(side,x+.012f,chord,face)-JumboFoil(side,x-.012f,chord,face);
        var along=JumboFoil(side,x,chord+.001f,face)-JumboFoil(side,x,chord-.001f,face);
        return (side*face)*Vector3.Cross(across,along).normalized;
    }

    Vector3 SmoothJumboSkin(int side,float x,float t,int face)
    {
        flatNormals[vertices.Count]=JumboWingNormal(side,x,t,face);
        return JumboFoil(side,x,t,face);
    }

    sealed class JumboPanelLink
    {
        internal Transform node;
        internal int side,kind;
        internal float t,span;
        internal Vector3 rest,axis;
    }
    const float JumboSparJointWidth=.056f;
    const float JumboLeadingHinge=.027f;
    const float JumboLeadingPanelEnd=.137f;
    sealed class JumboWingJoint
    {
        internal Transform Inboard,Outboard;
        internal Mesh Skin;
        internal Vector3[] Points,Normals,InboardEdge,OutboardEdge,InboardNormals,OutboardNormals;
    }
    readonly List<JumboWingJoint> jumboWingJoints=new List<JumboWingJoint>();
    float lastJumboLeft=float.NaN,lastJumboRight=float.NaN;
    readonly List<JumboPanelLink> jumboSurfaces=new List<JumboPanelLink>();
    readonly Transform[] jumboTips=new Transform[2];
    readonly Transform[] jumboElevator=new Transform[4];
    readonly Transform[] jumboRudder=new Transform[2];

    void JumboWing(int s)
    {
        Transform parent=root;
        Vector3 origin=Vector3.zero;
        var spars=new Transform[jqSpan.Length-1];
        var positions=new Vector3[spars.Length];
        var upperEnd=new float[spars.Length];
        var lowerEnd=new float[spars.Length];
        for(int j=0;j<jqSpan.Length-1;j++){
            float a=jqSpan[j],b=jqSpan[j+1],mid=(a+b)*.5f;
            float X(float u)=>Mathf.Lerp(a,b,u);
            float inner=a+(j==0?0:JumboSparJointWidth),outer=b-(j==jqSpan.Length-2?0:JumboSparJointWidth);
            float ShellX(float u)=>Mathf.Lerp(inner,outer,u);
            Vector3 pivot=JumboFoil(s,a,.372f,0);
            var panel=Begin("747 spar "+s+" "+j,parent,pivot,origin);
            jumboSurfaces.Add(new JumboPanelLink{node=panel,kind=0,side=s,t=a,span=b-a});
            spars[j]=panel;positions[j]=pivot;
            parent=panel;origin=pivot;
            bool flap=j<=6&&j!=3;
            bool aileron=j==3||j==7||j==8;
            bool spoiler=j<=6&&j!=3;
            float hinge=flap?.727f:aileron?.712f:1;
            upperEnd[j]=spoiler?.565f:hinge;
            lowerEnd[j]=hinge;
            for(int face=-1;face<=1;face+=2){
                int skin=face;
                float rear=face>0?upperEnd[j]:lowerEnd[j];
                int color=face>0?0xc0c4c8:0xaeb5bc;
                float Chord(float v)=>JumboLeadingPanelEnd+(rear-JumboLeadingPanelEnd)*v;
                Grid(color,12,24,(u,v)=>SmoothJumboSkin(s,ShellX(u),Chord(v),skin),s!=face);
                Grid(face>0?0xc7cbd0:0xaeb5bc,12,20,(u,v)=>
                    SmoothJumboSkin(s,ShellX(u),JumboLeadingPanelEnd*v*v,skin),s!=face);
                if(face==1){
                    foreach(float line in new[]{.188f,.525f}){
                        Grid(0x80878d,9,1,(u,v)=>JumboFoil(s,ShellX(u),line+.002f*v,1)+V(0,.004f,0),s<0);
                    }
                    Grid(0x868b8b,1,5,(u,v)=>JumboFoil(s,inner+.012f+.009f*u,.188f+.337f*v,1)+V(0,.004f,0),s<0);
                    if(j==1||j==4||j==7){
                        var p=JumboFoil(s,mid,.445f,1);
                        Rod(Al,p,p+Vector3.up*.015f,.154f,32);
                        Rod(Guard,p+Vector3.up*.014f,p+Vector3.up*.018f,.128f,32);
                    }
                }
            }
            Grid(0x60676d,16,3,(u,v)=>JumboFoil(s,X(u),hinge,2*v-1),s>0);
            if(spoiler){
                // Keep the fixed cove visible below the raised panels.
                Grid(0x677077,16,10,(u,v)=>{
                    float x=X(u),t=Mathf.Lerp(.563f,.728f,v);
                    var upper=JumboFoil(s,x,t,1);
                    var lower=JumboFoil(s,x,t,-1);
                    return Vector3.Lerp(lower,upper,.34f)+V(0,.024f,0);
                },s<0);
                Grid(0x7a8287,16,4,(u,v)=>{
                    float x=X(u);
                    return JumboFoil(s,x,.565f,Mathf.Lerp(-.35f,1,v));
                },s>0);
            }
            if(j==2||j==5)JumboEngine(s<0?(j==2?1:0):(j==2?2:3),panel,pivot);

            Transform Move(string label,int kind,float chord,float x1,float x2,float face){
                var p=JumboFoil(s,x1,chord,face);
                var q=JumboFoil(s,x2,chord,face);
                var leaf=Begin(label+" "+s+" "+j,panel,p,pivot);
                jumboSurfaces.Add(new JumboPanelLink{node=leaf,side=s,kind=kind,t=mid,span=JumboChord(mid),rest=leaf.localPosition,axis=(q-p).normalized*s});
                return leaf;
            }
            int pieces=j<2?2:j==2||j==5?3:2;
            for(int k=0;k<pieces;k++){
                float x1=X((float)k/pieces)+.004f,x2=X((float)(k+1)/pieces)-.004f;
                int kind=j<2?1:mid<18.85f?2:3;
                // The wing nose stays fixed. The thin Krueger panels stow
                // against the underside and turn forward around the nose.
                if((j==2||j==5)&&k==1)continue;
                Move(kind==1?"747 Krueger":"747 variable camber Krueger",kind,JumboLeadingHinge,x1,x2,-1);
                if(j==0&&k==1){
                    var lamp=JumboFoil(s,mid+.66f,0,0);
                    for(int n=-1;n<=1;n+=2){
                        var pod=JumboFoil(s,mid+.66f+.14f*n,0,0);
                        Ball(Guard,pod,V(.162f,.145f,.178f),16);
                        Ball(LandingLens,pod+V(0,-.032f,.077f),V(.125f,.089f,.125f),16);
                    }
                    Beam(s<0?0:1,panel,lamp-pivot+V(0,-.124f,.263f),4.2f,s*2.6f,161,23);
                }
                Vector3 P(float u,float v,float face){
                    float t=Mathf.Lerp(.012f,JumboLeadingPanelEnd-.003f,v);
                    float tip=.026f*Mathf.Pow(Mathf.Abs(2*v-1),7f);
                    var p=JumboFoil(s,Mathf.Lerp(x1+tip,x2-tip,u),t,-1);
                    float depth=.010f+.043f*Mathf.Sin(Mathf.PI*v);
                    return p+Vector3.down*(.009f+depth*face);
                }
                Grid(0xbec6ca,11,20,(u,v)=>P(u,v,1),s>0);
                Grid(0x8c959a,11,20,(u,v)=>P(u,v,0),s<0);
                for(int edge=0;edge<=1;edge++){
                    float n=edge;
                    Grid(0x7e888d,20,3,(u,v)=>P(n,u,v),(edge==0)==(s>0));
                    Grid(Al,11,3,(u,v)=>P(u,n,v),(edge!=0)==(s>0));
                }
                foreach(float rib in new[]{.20f,.49f,.80f}){
                    Rod(0x81888d,P(rib,.205f,-.36f),P(rib,.865f,-.36f),.012f,11);
                    var pivotPoint=P(rib,.168f,-.28f);
                    Rod(Steel,pivotPoint-V(.045f,0,0),pivotPoint+V(.045f,0,0),.023f,14);
                }
            }
            if(spoiler){
                for(int k=0;k<2;k++){
                    float x1=X(k*.5f)+.004f,x2=X(k*.5f+.5f)-.004f;
                    Move("747 spoiler",4,.565f,x1,x2,1);
                    for(int f=0;f<2;f++)Grid(f==0?0xb3b8bc:0x737d85,5,6,(u,v)=>
                        JumboFoil(s,Mathf.Lerp(x1,x2,u),.565f+v*.162f,1)-V(0,.027f*f,0),s!=(f==0?1:-1));
                    Grid(0x757e85,6,2,(u,v)=>JumboFoil(s,Mathf.Lerp(x1,x2,u),.727f,1)-V(0,.027f*v,0),s>0);
                    for(int edge=0;edge<2;edge++){
                        float x=edge==0?x1:x2;
                        Grid(0x757e85,10,2,(u,v)=>JumboFoil(s,x,.565f+.162f*u,1)-V(0,.027f*v,0),
                            (edge==0)==(s>0));
                    }
                }
            }
            if(flap||aileron){
                int count=!flap?1:!intercontinental?3:j<=2?2:1;
                for(int k=0;k<count;k++){
                    float start=k==0?hinge:intercontinental?.836f:k==1?.779f:.927f;
                    float end=k+1==count?1:intercontinental?.836f:k==0?.779f:.927f;
                    int kind=aileron?8:intercontinental&&k+1==count?7:5+k;
                    var leaf=Move(aileron?"747 aileron":"747 Fowler "+k,kind,start,a,b,0);
                    for(int f=-1;f<=1;f+=2)Grid(aileron?0xbec4c9:k==0?0xa8afb6:0xd5d7da,9,6,(u,v)=>
                        JumboFoil(s,Mathf.Lerp(a+.007f,b-.007f,u),Mathf.Lerp(start,end-.0009f,v),f),s!=f);
                    for(int f=0;f<2;f++){
                        Grid(0x83898d,8,1,(u,v)=>JumboFoil(s,X(u),f==0?start:end-.0009f,2*v-1),s!=(f==1?1:-1));
                        Grid(0x92999c,8,1,(u,v)=>JumboFoil(s,X(f),Mathf.Lerp(start,end-.0009f,u),2*v-1),s!=(f==0?1:-1));
                    }
                    if(flap&&(intercontinental?k+1==count:k==1)){
                        float x=X(j%2==0?.65f:.42f);
                        var p=JumboFoil(s,x,.822f,-1);
                        float len=JumboChord(x)*.417f;
                        var carriage=Begin("747 flap track "+s+" "+j,leaf,p,pivot+leaf.localPosition);
                        Grid(0xb8bec5,16,19,(u,v)=>{
                            float h=Mathf.Sqrt(Mathf.Max(0,1-(2*v-1)*(2*v-1)));
                            return p+V(.205f*h*Mathf.Sin(u*Tau),-.085f+h*.246f*Mathf.Cos(u*Tau),len*(.43f-v));
                        },true);
                        Rod(Steel,p+V(0,.05f,.12f),p+V(0,-.173f,-.54f),.054f);
                    }
                }
            }
            if(j==jqSpan.Length-2){
                if(intercontinental)JumboRake(s,panel,pivot);
                else JumboWinglet(s,panel,pivot);
            }
        }
        for(int j=1;j<spars.Length;j++){
            for(int face=-1;face<=1;face+=2){
                int surface=face;
                float a=face>0?upperEnd[j-1]:lowerEnd[j-1],b=face>0?upperEnd[j]:lowerEnd[j];
                float limit=Mathf.Min(a,b),station=jqSpan[j];
                BuildJumboWingJoint(s,surface,station,a,b,spars[j-1],positions[j-1],spars[j],positions[j]);
                void ReturnEdge(int index,float from,float to,float chordEnd){
                    if(chordEnd<=limit)return;
                    Begin("747 wing cove edge",spars[index],positions[index],positions[index]);
                    Grid(surface>0?0xc0c4c8:0xaeb5bc,3,15,(u,v)=>
                        SmoothJumboSkin(s,Mathf.Lerp(from,to,u),Mathf.Lerp(limit,chordEnd,v),surface),s!=surface);
                }
                ReturnEdge(j-1,station-JumboSparJointWidth,station,a);
                ReturnEdge(j,station,station+JumboSparJointWidth,b);
            }
        }
        Flush();
    }

    Vector3 JumboSkinEdgeSample(int side,int face,float x,float t,float rear)
    {
        bool leading=t<JumboLeadingPanelEnd;
        int steps=leading?20:24;
        float scaled=leading?Mathf.Sqrt(t/JumboLeadingPanelEnd):Mathf.InverseLerp(JumboLeadingPanelEnd,rear,t);
        int ring=Mathf.Min(steps-1,(int)(scaled*steps));
        float At(int i)=>leading?JumboLeadingPanelEnd*Mathf.Pow(i/(float)steps,2):
            Mathf.Lerp(JumboLeadingPanelEnd,rear,i/(float)steps);
        float a=At(ring),b=At(ring+1);
        return Vector3.Lerp(JumboFoil(side,x,a,face),JumboFoil(side,x,b,face),Mathf.InverseLerp(a,b,t));
    }

    void BuildJumboWingJoint(int side,int face,float x,float inboardRear,float outboardRear,
        Transform inboard,Vector3 originInboard,Transform outboard,Vector3 originOutboard)
    {
        float end=Mathf.Min(inboardRear,outboardRear);
        var chordSamples=new SortedSet<float>{end};
        for(int i=0;i<=20;i++)chordSamples.Add(JumboLeadingPanelEnd*Mathf.Pow(i/20f,2));
        foreach(float rear in new[]{inboardRear,outboardRear})
            for(int i=1;i<=24;i++){
                float station=Mathf.Lerp(JumboLeadingPanelEnd,rear,i/24f);
                if(station<end)chordSamples.Add(station);
            }
        var chords=new float[chordSamples.Count];
        chordSamples.CopyTo(chords);
        int rows=chords.Length-1;
        var skin=Begin("747 flexible wing skin "+side,root,Vector3.zero);
        Grid(face>0?0xc0c4c8:0xaeb5bc,2,rows,(u,v)=>
            JumboFoil(side,x+JumboSparJointWidth*(2*u-1),chords[Mathf.RoundToInt(v*rows)],face),side!=face);
        Flush();
        var mesh=skin.GetComponent<MeshFilter>().sharedMesh;
        mesh.MarkDynamic();
        var joint=new JumboWingJoint{Inboard=inboard,Outboard=outboard,Skin=mesh,Points=mesh.vertices,
            Normals=new Vector3[mesh.vertexCount],InboardEdge=new Vector3[chords.Length],OutboardEdge=new Vector3[chords.Length],
            InboardNormals=new Vector3[chords.Length],OutboardNormals=new Vector3[chords.Length]};
        for(int j=0;j<chords.Length;j++){
            joint.InboardEdge[j]=JumboSkinEdgeSample(side,face,x-JumboSparJointWidth,chords[j],inboardRear)-originInboard;
            joint.OutboardEdge[j]=JumboSkinEdgeSample(side,face,x+JumboSparJointWidth,chords[j],outboardRear)-originOutboard;
            joint.InboardNormals[j]=JumboWingNormal(side,x-JumboSparJointWidth,chords[j],face);
            joint.OutboardNormals[j]=JumboWingNormal(side,x+JumboSparJointWidth,chords[j],face);
        }
        jumboWingJoints.Add(joint);
    }

    void PoseJumboWingJoints(JetModel.WingResponse wings)
    {
        if(wings.left==lastJumboLeft&&wings.right==lastJumboRight)return;
        lastJumboLeft=wings.left;lastJumboRight=wings.right;
        var toRoot=root.worldToLocalMatrix;
        foreach(var joint in jumboWingJoints){
            var a=toRoot*joint.Inboard.localToWorldMatrix;
            var b=toRoot*joint.Outboard.localToWorldMatrix;
            for(int j=0;j<joint.InboardEdge.Length;j++){
                var from=a.MultiplyPoint3x4(joint.InboardEdge[j]);
                var to=b.MultiplyPoint3x4(joint.OutboardEdge[j]);
                int i=j*3;
                joint.Points[i]=from;
                joint.Points[i+1]=Vector3.Lerp(from,to,.5f);
                joint.Points[i+2]=to;
                var leftNormal=a.MultiplyVector(joint.InboardNormals[j]).normalized;
                var rightNormal=b.MultiplyVector(joint.OutboardNormals[j]).normalized;
                joint.Normals[i]=leftNormal;
                joint.Normals[i+1]=(leftNormal+rightNormal).normalized;
                joint.Normals[i+2]=rightNormal;
            }
            joint.Skin.vertices=joint.Points;
            joint.Skin.normals=joint.Normals;
            joint.Skin.RecalculateBounds();
        }
    }

    Vector3 JumboRakePoint(int side,float span,float chord,float skin)
    {
        Vector3 rootPoint=JumboFoil(side,31.45f,chord,skin);
        float blend=span*span;
        Vector3 tip=V(side*(Intercontinental.Span*.5f),.91f,JumboDatum-54.84f-chord*.50f);
        Vector3 point=Vector3.Lerp(rootPoint,tip,span);
        point.z+=1.52f*(span-blend)*(1-chord);
        point.y+=Mathf.Sin(Mathf.PI*span)*skin*.094f;
        return point;
    }
    void JumboRake(int side,Transform parent,Vector3 origin)
    {
        Vector3 anchor=JumboRakePoint(side,0,0,0);
        var tip=Begin("747-8 raked tip "+side,parent,anchor,origin);
        jumboTips[side<0?0:1]=tip;
        for(int face=-1;face<=1;face+=2){
            Grid(Al,24,20,(u,v)=>JumboRakePoint(side,.91f*u,v,face),side!=face);
            Grid(Tip,8,19,(u,v)=>JumboRakePoint(side,.91f+.09f*u,v,face),side!=face);
            Grid(0x868b8d,24,1,(u,v)=>JumboRakePoint(side,.9f*u,.602f+.004f*v,face),side!=face);
        }
        var lead=JumboRakePoint(side,.975f,.163f,0);
        Ball(side<0?RedLens:GreenLens,lead,V(.074f,.052f,.093f),16);
        Ball(WingStrobe,JumboRakePoint(side,.975f,.802f,0),V(.064f,.042f,.062f),16);
    }

    void JumboWinglet(int s,Transform parent,Vector3 origin){
        var rootPoint=JumboFoil(s,31.45f,0,0);
        var tip=Begin("747 winglet "+s,parent,rootPoint,origin);
        jumboTips[s<0?0:1]=tip;
        Vector3 W(float u,float t,float f){
            float h=u*u;
            var lower=JumboFoil(s,31.45f,t,f);
            var upper=V(s*32.22f,1.607f,JumboDatum-49.73f-1.05f*t);
            var p=Vector3.Lerp(lower,upper,h);
            p.x+=s*(.174f*(u-h)+.038f*h*f*Mathf.Sin(t*Mathf.PI));
            return p;
        }
        for(int f=-1;f<=1;f+=2){
            Grid(Tip,20,17,(u,v)=>W(u,v,f),s!=f);
            Grid(StripePaint,5,5,(u,v)=>W(Mathf.Lerp(.688f,.769f,u)+v*.111f,v,f*1.065f),s!=f);
        }
        Ball(s<0?RedLens:GreenLens,W(.227f,.084f,0),V(.088f,.049f,.171f),14);
        Ball(WingStrobe,W(.23f,.979f,0),V(.062f,.046f,.086f),12);
    }

    void JumboSurfaces(float roll,float pitch,float yaw,float flap,float spoiler,float spool,JetModel.WingResponse wings,float dt){
        float a=JumboModel.FlapPosition(flap),b=a/30f;
        float previous=0;
        foreach(var p in jumboSurfaces){
            int s=p.side;
            float x=p.t;
            if(p.kind==0){
                if(x<=2.7f)previous=0;
                float tip=s<0?wings.left:wings.right;
                float Def(float f)=>Mathf.Pow(Mathf.Clamp01((f-2.68f)/29.54f),1.73f)*tip;
                float angle=Mathf.Atan2(Def(x+p.span)-Def(x),p.span)*Mathf.Rad2Deg;
                p.node.localRotation=Quaternion.AngleAxis(s*(angle-previous),Vector3.forward);
                previous=angle;continue;
            }
            float degrees=0;Vector3 translation=Vector3.zero;
            if(p.kind<=3){
                float c=JumboModel.Leading(flap,p.kind<3);
                degrees=-c*(p.kind==1?139:p.kind==2?151:145);
                translation=V(0,-.035f*c,p.span*.007f*c);
            }else if(p.kind==4){
                degrees=52*Mathf.Max(spoiler,Mathf.Max(0,roll*s)*.73f);
            }else if(p.kind==8){
                degrees=roll*s*22-(x<16?b*8:0);
            }else if(intercontinental){
                bool vane=p.kind==5;
                degrees=-a*(vane?.53f:1f);
                translation=V(0,-p.span*b*(vane?.021f:.064f),-p.span*b*(vane?.031f:.069f));
            }else{
                int k=p.kind-5;
                float e=k==0?.42f:k==1?.79f:1.14f;
                degrees=-a*e;
                translation=V(0,-p.span*b*(k==0?.031f:k==1?.057f:.139f),-p.span*b*(k==0?.045f:k==1?.082f:.113f));
            }
            p.node.localPosition=p.rest+translation;
            p.node.localRotation=Quaternion.AngleAxis(degrees,p.axis);
        }
        PoseJumboWingJoints(wings);
        for(int i=0;i<4;i++)jumboElevator[i].localRotation=Quaternion.AngleAxis(pitch*23,jumboTailAxis[i]);
        for(int i=0;i<2;i++)jumboRudder[i].localRotation=Quaternion.AngleAxis(-yaw*(i==0?27:24),jumboTailAxis[4+i]);
        JumboEnginePose(spool,dt);
    }
}
