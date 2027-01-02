using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    enum Surface388 { Slat,DroopNose,Flap,Spoiler,Aileron,Elevator,Rudder,Stabilizer }
    struct FlightSurface388
    {
        internal Transform Node;
        internal Vector3 Rest,Axis;
        internal Surface388 Kind;
        internal int Side,Position;
        internal float Chord;
    }
    readonly List<FlightSurface388> surfaces388=new List<FlightSurface388>();
    readonly Transform[,] spar388=new Transform[2,4];
    readonly Transform[] a380Tips=new Transform[2];
    internal float Mach388,Reverse388;
    internal bool GroundSpoilers388;
    static readonly float[,] plan388={
        {3.38f,17.24f,39.03f,-1.84f},{5.39f,18.90f,37.09f,-1.57f},
        {9.36f,22.03f,37.64f,-.96f},{13.49f,25.31f,39.73f,-.32f},
        {17.65f,28.55f,41.54f,.18f},{21.87f,31.93f,43.22f,.57f},
        {25.97f,35.02f,45.11f,.90f},{30.52f,38.82f,47.32f,1.22f},
        {35.60f,43.11f,49.53f,1.54f},{39.73f,46.97f,50.95f,1.77f}
    };
    static readonly float[] beams388={3.38f,13.49f,21.87f,30.52f,39.73f};
    static float WingChord388(float x)=>Loft388(plan388,x,2)-Loft388(plan388,x,1);
    static Vector3 Foil388(int side,float x,float chord,int face)
    {
        float lead=Loft388(plan388,x,1),length=WingChord388(x),u=Mathf.InverseLerp(3.38f,39.73f,x);
        float t=Mathf.Clamp01(chord);
        float depth=length*Mathf.Lerp(.138f,.075f,u)*1.65f*Mathf.Sqrt(t)*(1-t);
        float camber=length*.012f*Mathf.Sin(Mathf.PI*t)-.386f*u*u*(t-.220f);
        return X388(x*side,Loft388(plan388,x,3)+camber+depth*face,lead+length*t);
    }
    Vector3 SmoothFoil388(int side,float x,float t,int face)
    {
        var p=Foil388(side,x,t,face);
        var span=Foil388(side,Mathf.Min(39.73f,x+.022f),t,face)-Foil388(side,Mathf.Max(3.38f,x-.022f),t,face);
        var chord=t<.0001f?Foil388(side,x,.004f,face)-Foil388(side,x,.004f,-face):
            Foil388(side,x,Mathf.Min(1,t+.004f),face)-Foil388(side,x,Mathf.Max(0,t-.004f),face);
        flatNormals[vertices.Count]=(side*face*Vector3.Cross(span,chord)).normalized;
        return p;
    }
    Transform Surface388Leaf(string name,Transform carrier,Vector3 pivot,Vector3 joint,Vector3 outboard,
        Surface388 kind,int side,int position,float chord)
    {
        var part=Begin(name,carrier,joint,pivot);
        surfaces388.Add(new FlightSurface388{Node=part,Rest=part.localPosition,Axis=(outboard-joint).normalized,
            Kind=kind,Side=side,Position=position,Chord=chord});
        return part;
    }
    void Build388Wing(int side)
    {
        const float slat=.145f,flap=.731f,spoiler=.551f;
        var carrier=root;
        var previous=Vector3.zero;
        for(int i=0;i<4;i++){
            float low=beams388[i],high=beams388[i+1];
            var pivot=Foil388(side,low,.288f,0);
            var panel=Begin("A380 elastic wing station "+side+" "+i,carrier,pivot,previous);
            spar388[side<0?0:1,i]=panel;carrier=panel;previous=pivot;
            float X(float u)=>Mathf.Lerp(low,high,u);
            for(int f=-1;f<=1;f+=2){
                int face=f;
                float end=i<3&&f>0?spoiler:flap;
                if(i==0&&f<0){
                    void Draw(float from,float to,int span,int opening){
                        if(from>=to)return;
                        float BayEdge(float x,bool forward){
                            float z=forward?BayFore388(opening):BayAft388(opening);
                            float chord=Mathf.InverseLerp(Foil388(side,x,0,-1).z,Foil388(side,x,1,-1).z,z);
                            return Mathf.Clamp(chord,slat,end);
                        }
                        if(opening<0){
                            Grid(0xb9c1cc,span,32,(u,v)=>SmoothFoil388(side,Mathf.Lerp(from,to,u),Mathf.Lerp(slat,end,v),-1),side>0);
                            return;
                        }
                        for(int strip=0;strip<2;strip++){
                            bool forward=strip==0;
                            Grid(0xb9c1cc,span,24,(u,v)=>{
                                float x=Mathf.Lerp(from,to,u);
                                float chord=forward?Mathf.Lerp(slat,BayEdge(x,true),v):Mathf.Lerp(BayEdge(x,false),end,v);
                                return SmoothFoil388(side,x,chord,-1);
                            },side>0);
                        }
                    }
                    Draw(low,BodyBayOuter388,8,3);
                    Draw(BodyBayOuter388,WingBayOuter388,29,1);
                    Draw(WingBayOuter388,high,29,-1);
                }else Grid(f>0?0xbfc7d2:0xb9c1cc,56,32,(u,v)=>SmoothFoil388(side,X(u),Mathf.Lerp(slat,end,v),face),side!=f);
                if(i<3&&f>0)
                    Grid(0x6b747b,48,9,(u,v)=>Foil388(side,X(u),Mathf.Lerp(spoiler,flap,v),0),side<0);
            }
            // Close the spar nose below the deployed slats. The slot
            // stays between the slat and the rounded fixed lip.
            for(int face=-1;face<=1;face+=2){
                int skin=face;
                Grid(face>0?0xbfc7d2:0xb9c1cc,55,14,(u,v)=>{
                    float x=X(u),t=Mathf.Lerp(.094f,slat,v);
                    float thickness=Mathf.SmoothStep(0,1,v);
                    return Foil388(side,x,t,0)+(Foil388(side,x,t,skin)-Foil388(side,x,t,0))*thickness;
                },side!=face);
            }
            void Move(string label,Surface388 kind,float a,float b,float t0,float t1,int paint,int position=0)
            {
                var p=Foil388(side,a,t0,0);
                Surface388Leaf(label+" "+side+" "+position,panel,pivot,p,Foil388(side,b,t0,0),kind,side,position,WingChord388((a+b)*.5f));
                int first=kind==Surface388.Spoiler?1:-1;
                for(int f=first;f<=1;f+=2){
                    int face=f;
                    Grid(paint,29,16,(u,v)=>SmoothFoil388(side,Mathf.Lerp(a,b,u),Mathf.Lerp(t0,t1,v),face),side!=f);
                }
                foreach(float edge in new[]{a,b})
                    Grid(0x7d858a,6,15,(u,v)=>Vector3.Lerp(Foil388(side,edge,Mathf.Lerp(t0,t1,v),-1),
                        Foil388(side,edge,Mathf.Lerp(t0,t1,v),1),u),(edge==a)==(side>0));
            }
            if(i==0){
                Move("A380 droop nose",Surface388.DroopNose,low+.016f,8.97f,0,slat-.003f,SkinPaint);
                Move("A380 slat",Surface388.Slat,9.01f,high-.021f,0,slat-.003f,Al,1);
            }else for(int j=0;j<2;j++)
                Move("A380 slat",Surface388.Slat,Mathf.Lerp(low,high,j*.5f)+.011f,Mathf.Lerp(low,high,(j+1)*.5f)-.014f,0,
                    slat-.003f,Al,2*i+j);
            if(i<3){
                Move("A380 Fowler flap",Surface388.Flap,low+.044f,high-.046f,flap+.003f,1,0xc0c8cd,i);
                int count=i==2?2:3,baseIndex=i==0?0:i==1?3:6;
                for(int j=0;j<count;j++)
                    Move("A380 spoiler",Surface388.Spoiler,Mathf.Lerp(low,high,j/(float)count)+.045f,
                        Mathf.Lerp(low,high,(j+1)/(float)count)-.048f,spoiler+.003f,flap-.003f,0xc6cdd3,baseIndex+j);
                Begin("A380 flap track fairings "+side+" "+i,panel,pivot,pivot);
                for(int j=0;j<(i==0?2:1);j++){
                    var p=Foil388(side,Mathf.Lerp(low,high,(j+1)/(i==0?3f:2)),.708f,-1);
                    Grid(0xa5afb8,32,21,(u,v)=>{
                        float radius=SectionRise(v,.74f);
                        return p+V(.304f*radius*Mathf.Cos(Tau*u),-.181f+.392f*radius*Mathf.Sin(Tau*u),.88f-4.221f*v);
                    },side<0);
                }
            }else{
                for(int k=0;k<3;k++)
                    Move("A380 aileron",Surface388.Aileron,Mathf.Lerp(low,high,k/3f)+.031f,
                         Mathf.Lerp(low,high,(k+1)/3f)-.039f,flap+.004f,1,0xc1c9d0,k);
                var tip=Foil388(side,39.73f,.265f,0);
                a380Tips[side<0?0:1]=Begin("A380 wing tip fence "+side,panel,tip,pivot);
                Vector3 Fence(float u,float v,int f){
                    var basePoint=Foil388(side,39.73f,.018f+.982f*u,0);
                    float taper=1-.686f*Mathf.Abs(v);
                    return basePoint+V(side*(.145f*Mathf.Abs(v)+f*.073f*Mathf.Sin(Mathf.PI*u)*(1-Mathf.Abs(v))),
                        v*(v>0?1.24f:.681f),(u-.5f)*(1-taper)*3.49f-.51f*Mathf.Abs(v));
                }
                foreach(int f in new[]{-1,1})
                    Grid(Tip,31,40,(u,v)=>Fence(u,2*v-1,f),side==f);
                Ball(side<0?RedLens:GreenLens,tip+V(side*.034f,.027f,.617f),V(.101f,.057f,.131f),24);
                Ball(WingStrobe,tip+V(side*.062f,-.032f,-.785f),V(.072f,.041f,.102f),21);
            }
            if(i==1)Build388Engine(side<0?1:2,panel,pivot);
            if(i==2)Build388Engine(side<0?0:3,panel,pivot);
            if(i==0){
                Begin("A380 wing root landing lights "+side,panel,pivot,pivot);
                var spot=Foil388(side,4.407f,.098f,-1);
                CastPanel(0x6b737a,spot,V(.429f,.223f,.316f),Quaternion.identity,.054f);
                Ball(LandingLens,spot+V(0,-.047f,.141f),V(.139f,.061f,.053f),27);
                Beam(side<0?0:1,panel,spot-pivot+V(0,-.055f,.181f),1.6f,0,114,42);
            }
        }
        Flush();
    }

    void PoseWing388(float pitch,float roll,float yaw,float flap,float brake,JetModel.WingResponse flex)
    {
        for(int h=0;h<2;h++){
            float bend=h==0?flex.left:flex.right,sign=h==0?-1:1;
            for(int i=0;i<4;i++)
                spar388[h,i].localRotation=Quaternion.Euler(0,0,sign*bend*(.96f-.131f*i));
        }
        foreach(var link in surfaces388){
            float angle=0,baseFlap=Airbus380.Trailing(flap),lead=Airbus380.Leading(flap);
            Vector3 surge=Vector3.zero;
            switch(link.Kind){
                case Surface388.DroopNose:angle=lead*.69f;break;
                case Surface388.Slat:angle=lead;surge=V(0,-lead*.006f,lead*.026f);break;
                case Surface388.Flap:angle=baseFlap;surge=V(0,-baseFlap*.017f,-baseFlap*.0031f*link.Chord);break;
                case Surface388.Spoiler:
                    float assisted=link.Position>=2?Mathf.Clamp01((link.Side*roll-.065f)/.935f)*.77f:0;
                    float brakeDemand=GroundSpoilers388?brake:brake*(link.Position>=1&&link.Position<=6?.63f:0);
                    angle=-Mathf.Max(assisted,brakeDemand)*(GroundSpoilers388?56:38);
                    break;
                case Surface388.Aileron:
                    float locked=link.Position==2?1-Mathf.SmoothStep(0,.88f,Mathf.InverseLerp(.54f,.86f,Mach388)):1;
                    angle=baseFlap*.221f+roll*link.Side*22*locked;
                    if(GroundSpoilers388)angle=Mathf.Lerp(angle,-21,brake);
                    break;
                case Surface388.Elevator:angle=pitch*24;break;
                case Surface388.Rudder:angle=yaw*Mathf.Lerp(28,10,Mathf.InverseLerp(.25f,.83f,Mach388));break;
                case Surface388.Stabilizer:angle=-pitch*3.4f;break;
            }
            link.Node.localPosition=link.Rest+surge;
            link.Node.localRotation=Quaternion.AngleAxis(angle*(link.Kind==Surface388.Rudder?1:link.Side),link.Axis);
        }
    }

    // The dorsal fillet begins over the rear stair. Leave its buried
    // edge above the stairwell ceiling until past the pressure partition.
    static float FinRoot388(float station)=>Mathf.Lerp(3.82f,3.48f,Mathf.InverseLerp(56.75f,59.50f,station));
    void A380Tail()
    {
        Vector3 FinShape(int side,float u,float v,int face)
        {
            float y=Mathf.Lerp(3.48f,Airbus380.Ground+Airbus380.Height,v);
            float front=Mathf.Lerp(53.94f,68.02f,v),aft=Mathf.Lerp(65.93f,72.66f,v);
            float thickness=(.615f-.579f*v)*Mathf.Sin(Mathf.PI*u);
            float d=Mathf.Lerp(front,aft,u);
            return X388(side*face*thickness,Mathf.Max(y,FinRoot388(d)),d);
        }
        float split=.509f;
        Begin("A380 swept vertical stabilizer",root,Vector3.zero);
        foreach(int side in new[]{-1,1}){
            Grid(Fin,31,38,(u,v)=>FinShape(side,.713f*u,v,1),side<0);
            Grid(StripePaint,20,36,(u,v)=>{
                float s=.092f+.45f*Mathf.Sin(Mathf.PI*.46f*v);
                return FinShape(side,s+u*(.137f+.051f*v),.116f+.758f*v,1)+V(.009f*side,0,0);
            },side<0);
        }
        for(int k=0;k<2;k++){
            float start=k==0?0:split+.002f,end=k==0?split-.002f:1;
            var p=FinShape(1,.713f,start,0);var q=FinShape(1,.713f,end,0);
            Surface388Leaf("A380 split rudder "+k,root,Vector3.zero,p,q,Surface388.Rudder,1,k,0);
            foreach(int side in new[]{-1,1})
                Grid(Fin,29,26,(u,v)=>FinShape(side,.716f+.284f*u,Mathf.Lerp(start,end,v),1),side<0);
        }
        foreach(int side in new[]{-1,1}){
            Vector3 Tail(float u,float v,int f){
                float x=Mathf.Lerp(2.11f,15.185f,u);
                float lead=Mathf.Lerp(57.50f,68.85f,u),end=Mathf.Lerp(66.84f,72.57f,u);
                return X388(side*x,2.10f+1.08f*u+f*(.341f-.297f*u)*Mathf.Sin(Mathf.PI*v),Mathf.Lerp(lead,end,v));
            }
            var pivot=Tail(0,.278f,0);
            var stab=Surface388Leaf("A380 trimmable tailplane "+side,root,Vector3.zero,pivot,Tail(1,.278f,0),Surface388.Stabilizer,side,0,0);
            foreach(int f in new[]{-1,1})
                Grid(0xc0c8d0,43,26,(u,v)=>Tail(u,.721f*v,f),side!=f);
            for(int k=0;k<2;k++){
                float a=k*.5f+.003f,b=(k+1)*.5f-.004f;
                Surface388Leaf("A380 elevator "+side+" "+k,stab,pivot,Tail(a,.721f,0),
                    Tail(b,.721f,0),Surface388.Elevator,side,k,0);
                foreach(int f in new[]{-1,1})
                    Grid(0xb4c0cb,33,22,(u,v)=>Tail(Mathf.Lerp(a,b,u),.725f+.275f*v,f),side!=f);
            }
        }
        Flush();
    }
}
