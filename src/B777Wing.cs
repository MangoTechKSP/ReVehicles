using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    enum Surface77w { Spar, Slat, Seal, Flap, Vane, Flaperon, Aileron, Spoiler, Elevator, Rudder, RudderTab }
    sealed class Joint77w
    {
        internal Transform Node;
        internal Vector3 Rest,Axis;
        internal Surface77w Kind;
        internal float Start,End,Chord;
        internal int Side;
        internal bool HighSpeedCut;
    }
    readonly List<Joint77w> joints77w=new List<Joint77w>();
    static readonly float[] wingEdges77w={3.10f,7.12f,10.84f,13.65f,16.82f,20.44f,24.13f,27.31f,29.52f,32.40f};
    internal float AirKnots77w;
    internal bool GroundSpoilers77w;
    float lockoutTravel77w=1;

    float HalfSpan777=>short777?Boeing772.Span*.5f:Boeing777.Span*.5f;
    float Leading77w(float x)
    {
        if(short777)return 26.92f+.675f*(x-3.1f);
        return x<29.52f?26.75f+.679f*(x-3.1f):Mathf.Lerp(44.689f,48.50f,Mathf.InverseLerp(29.52f,32.4f,x));
    }
    float Trailing77w(float x)
    {
        if(x<12.54f)return 42.92f+.151f*(x-3.10f);
        if(x<29.52f||short777)return 44.3454f+.197f*(x-12.54f);
        return Mathf.Lerp(47.6905f,49.11f,Mathf.InverseLerp(29.52f,32.4f,x));
    }
    float Chord77w(float x)=>Trailing77w(x)-Leading77w(x);
    Vector3 Foil77w(int side,float x,float t,float face)
    {
        float span=(x-3.10f)/(HalfSpan777-3.10f);
        float chord=Chord77w(x);
        float chordCamber=.114f*Mathf.Sin(Mathf.PI*t);
        float thickness=(.119f-.038f*span)*chord*2.38f*Mathf.Sqrt(t)*(1-t);
        float y=-.62f+1.84f*span+.15f*span*span+chordCamber+face*thickness-.115f*(t-.4f)*span;
        return V(side*x,y,Boeing777.Z(Leading77w(x)+t*chord));
    }

    Vector3 FoilFinish777(int side,float x,float fraction,int face)
    {
        var point=Foil77w(side,x,fraction,face);
        const float step=.0035f;
        var span=Foil77w(side,Mathf.Min(HalfSpan777,x+.02f),fraction,face)-
            Foil77w(side,Mathf.Max(2.95f,x-.02f),fraction,face);
        var chord=fraction<.0001f
            ?Foil77w(side,x,step,face)-Foil77w(side,x,step,-face)
            :Foil77w(side,x,Mathf.Min(1,fraction+step),face)-Foil77w(side,x,Mathf.Max(0,fraction-step),face);
        flatNormals[vertices.Count]=(side*face*Vector3.Cross(span,chord)).normalized;
        return point;
    }

    Transform JointWing77w(string name,Transform parent,Vector3 origin,Vector3 pivot,Vector3 end,
        int side,Surface77w kind,float start=0,float edge=0,float chord=0,bool lockOut=false)
    {
        var part=Begin(name,parent,pivot,origin);
        joints77w.Add(new Joint77w{Node=part,Rest=part.localPosition,Axis=(end-pivot).normalized*side,
            Kind=kind,Side=side,Start=start,End=edge,Chord=chord,HighSpeedCut=lockOut});
        return part;
    }

    void Wing77w(int side)
    {
        Vector3 origin=Vector3.zero;
        Transform span=root;
        for(int i=0;i<wingEdges77w.Length-1;i++){
            float start=wingEdges77w[i],end=Mathf.Min(wingEdges77w[i+1],HalfSpan777),chord=Chord77w((start+end)*.5f);
            Vector3 pivot=Foil77w(side,start,.315f,0);
            var spar=JointWing77w("777 flexible wing section "+side+" "+i,span,origin,pivot,
                Foil77w(side,end,.315f,0),side,Surface77w.Spar,start,end,chord);
            span=spar;origin=pivot;
            bool active=i<8;
            bool spoiler=active&&i!=2;
            const float leadingHinge=.115f,trailingHinge=.716f,spoilerHinge=.558f;
            float Range(float u)=>Mathf.Lerp(start,end,u);
            for(int f=-1;f<=1;f+=2){
                if(i==0&&f<0)OpenLowerWingBay(side,0xb8bfc7,start,end,TwinMainOuter,TwinBayZ(TwinMainFore),TwinBayZ(TwinMainAft),
                    leadingHinge,trailingHinge,(x,chordwise)=>FoilFinish777(side,x,chordwise,-1));
                else Grid(i==8?Tip:f>0?0xc6cdd0:0xb8bfc7,18,23,
                    (u,v)=>FoilFinish777(side,Range(u),Mathf.Lerp(active?leadingHinge:0,
                        active?f>0&&spoiler?spoilerHinge:trailingHinge:1,v),f),side!=f);
                if(active&&f>0)
                    Grid(0x7d8793,13,2,(u,v)=>Foil77w(side,Range(u),.401f+.0023f*v,1)+V(0,.0038f,0),side<0);
            }
            if(!active){
                Grid(0x97a4ab,7,9,(u,v)=>Foil77w(side,end,Mathf.Lerp(.005f,.995f,u),1-2*v),side<0);
                var nav=Foil77w(side,end-.259f,.18f,0);
                Ball(side<0?RedLens:GreenLens,nav,V(.113f,.078f,.172f),22);
                Ball(WingStrobe,Foil77w(side,end-.248f,.651f,0),V(.082f,.053f,.104f),18);
                continue;
            }

            void Element(string name,Surface77w kind,float a,float b,float front,float back,int color,bool cut=false)
            {
                bool top=kind==Surface77w.Spoiler;
                float height=top?1:0;
                Vector3 p=Foil77w(side,a,front,height);
                JointWing77w("777 "+name+" "+side+" "+i,spar,pivot,p,Foil77w(side,b,front,height),
                    side,kind,start:a,edge:b,chord:chord,lockOut:cut);
                foreach(int f in new[]{-1,1})
                    Grid(color,16,14,(u,v)=>{
                        float lateral=Mathf.Lerp(a,b,u),fraction=Mathf.Lerp(front,back,v);
                        if(!top)return FoilFinish777(side,lateral,fraction,f);
                        return Foil77w(side,lateral,fraction,1)-V(0,.031f*(1-f)*.5f,0);
                    },side!=f);
                if(!top){
                    Grid(0x6f7a84,14,3,(u,v)=>Foil77w(side,Mathf.Lerp(a,b,u),front,2*v-1),side<0);
                    Grid(0x838d93,14,3,(u,v)=>Foil77w(side,Mathf.Lerp(a,b,u),back,2*v-1),side>0);
                }
            }
            Element(i==1?"Krueger seal":"slat",i==1?Surface77w.Seal:Surface77w.Slat,start+.012f,end-.012f,0,leadingHinge-.002f,Al);
            if(spoiler){
                Grid(0x677480,11,7,(u,v)=>Foil77w(side,Range(u),
                    Mathf.Lerp(spoilerHinge,trailingHinge,v),.08f),side<0);
                foreach(float edge in new[]{start,end})
                    Grid(0x78828a,7,4,(u,v)=>Foil77w(side,edge,
                        Mathf.Lerp(spoilerHinge,trailingHinge,u),Mathf.Lerp(.08f,.92f,v)),
                        (edge==start)==(side<0));
                Element("spoiler",Surface77w.Spoiler,start+.014f,end-.014f,spoilerHinge,trailingHinge-.002f,0xc5cacf,i==3);
            }
            if(i==2||i==7){
                Element(i==2?"flaperon":"aileron",i==2?Surface77w.Flaperon:Surface77w.Aileron,
                    start+.015f,end-.014f,trailingHinge,1,0xcdd2d6);
            }else{
                if(i<2)Element("flap vane",Surface77w.Vane,start+.016f,end-.015f,trailingHinge,.805f,0xa6b0b8);
                Element("Fowler flap",Surface77w.Flap,start+.016f,end-.015f,i<2?.807f:trailingHinge,1,0xc4cbd0);
                var track=Foil77w(side,Range(.46f),.75f,-1);
                Begin("777 flap track fairing "+side+" "+i,current,track,offset);
                Grid(0xa7b2b9,28,14,(u,v)=>{
                    float a=Tau*u;
                    float r=Mathf.Sin(Mathf.PI*v);
                    return track+V(.193f*r*Mathf.Cos(a),-.199f+.149f*r*Mathf.Sin(a),.737f-2.51f*v);
                });
            }
            if(i==0){
                Vector3 lens=Foil77w(side,4.76f,.032f,-.29f);
                Begin("777 wing-root landing light "+side,spar,lens,pivot);
                Rod(Al,lens-V(0,0,.071f),lens,.119f,22);
                Ball(LandingLens,lens+Vector3.forward*.025f,V(.104f,.105f,.033f),21);
                Beam(side<0?0:1,spar,lens-pivot,.69f,side*1.9f,123,28);
            }
            if(i==1){
                if(short777)Engine772(side,spar,pivot);else Engine77w(side,spar,pivot);
            }
        }
    }

    void PoseSurfaces77w(float roll,float pitch,float yaw,float flap,float spoiler,JetModel.WingResponse flex,float dt)
    {
        float prior=0,angleFlaps=Boeing777.Trailing(flap),extension=angleFlaps/30,slats=Boeing777.Leading(flap);
        lockoutTravel77w=JetModel.Approach(lockoutTravel77w,Mathf.InverseLerp(270,217,AirKnots77w),dt,.52f);
        foreach(var joint in joints77w){
            var pos=joint.Rest;
            int side=joint.Side;
            float angle;
            switch(joint.Kind){
                case Surface77w.Spar:
                    if(joint.Start<3.2f)prior=0;
                    float load=side<0?flex.left:flex.right;
                    float Bend(float x)=>Mathf.Pow(Mathf.InverseLerp(3.10f,HalfSpan777,x),1.98f)*load;
                    float slope=Mathf.Atan2(Bend(joint.End)-Bend(joint.Start),joint.End-joint.Start)*Mathf.Rad2Deg;
                    joint.Node.localRotation=Quaternion.AngleAxis(side*(slope-prior),Vector3.forward);
                    prior=slope;
                    continue;
                case Surface77w.Slat:
                    angle=-20.3f*slats;pos+=V(0,-.082f*slats,.04f*joint.Chord*slats);
                    break;
                case Surface77w.Seal:
                    angle=-48*slats;pos+=V(0,-.091f*slats,.018f*joint.Chord*slats);
                    break;
                case Surface77w.Vane:
                    angle=-.51f*angleFlaps;pos+=V(0,-.023f*joint.Chord*extension,-.036f*joint.Chord*extension);
                    break;
                case Surface77w.Flap:
                    angle=-angleFlaps;pos+=V(0,-.051f*joint.Chord*extension,-.081f*joint.Chord*extension);
                    break;
                case Surface77w.Flaperon:
                    angle=20*roll*side-extension*16;
                    pos+=V(0,-.091f*extension,-.106f*extension);
                    break;
                case Surface77w.Aileron:
                    float droop=Mathf.Lerp(0,6,Mathf.InverseLerp(0,5,angleFlaps))*(1-Mathf.InverseLerp(20,25,angleFlaps));
                    angle=lockoutTravel77w*(24*roll*side-droop);
                    break;
                case Surface77w.Spoiler:
                    int door=side<0?5:short777?7:8;
                    float action=joint.End<13.66f&&entryTravel77w[door]>.001f
                        ?0:Boeing777.Spoiler(spoiler,roll,side,GroundSpoilers77w);
                    angle=54*action*(joint.HighSpeedCut&&!GroundSpoilers77w?lockoutTravel77w:1);
                    break;
                case Surface77w.Elevator:angle=pitch*25;break;
                case Surface77w.Rudder:angle=-yaw*27;break;
                default:angle=-yaw*25;break;
            }
            joint.Node.localPosition=pos;
            joint.Node.localRotation=Quaternion.AngleAxis(angle,joint.Axis);
        }
        PoseEngines77w(dt);
    }
}
