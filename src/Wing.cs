using UnityEngine;
using System.Collections.Generic;
internal sealed partial class Jet
{
    class Joint
    {
        internal Transform pivot;
        internal Vector3 axis,origin;
        internal float sign;
        internal Joint(Transform p,Vector3 a,float s){pivot=p;origin=p.localPosition;axis=a.normalized;sign=s;}
        internal void Turn(float angle){pivot.localRotation=Quaternion.AngleAxis(sign*angle,axis);}
    }
    readonly List<Joint> flex=new List<Joint>(),flaps=new List<Joint>(),ailerons=new List<Joint>(),
        spoilers=new List<Joint>(),elevators=new List<Joint>(),wheels=new List<Joint>(),fans=new List<Joint>();
    readonly List<Joint> slats=new List<Joint>();
    Transform rudder;
    static Vector3 Foil(int s,float x,float t,float face)
    {
        float lead=4.62f-.515f*x,trail=x<5.8f?-3.2f:-3.2f-(x-5.8f)*.288f;
        float chord=lead-trail;
        float thick=.57f*chord*(.2969f*Mathf.Sqrt(t)-.126f*t-.3516f*t*t+.2843f*t*t*t-.1015f*t*t*t*t);
        return V(s*x,-.87f+.104f*x+chord*.064f*t*(1-t)+face*thick,lead-t*chord);
    }
    static readonly float[] spans={1.35f,4.3f,5.8f,8.2f,10.6f,12.9f,15,17.19f};
    void Wing(int s)
    {
        Vector3 last=Vector3.zero;
        Transform parent=root;

        for(int i=0;i<spans.Length-1;i++){
            float a=spans[i],b=spans[i+1];
            var origin=Foil(s,a,.4f,0);
            var w=Begin("Spar "+s+"."+i,parent,origin,last);
            flex.Add(new Joint(w,Vector3.forward,s));
            foreach(int face in new[]{1,-1}){
                // Leave the nose of the section to the moving leading-edge device.
                Grid(Steel,3,2,(u,v)=>Foil(s,Mathf.Lerp(a,b,u),.046f+.021f*v,face),face*s<0);
                Grid(0xc6cfd6,3,15,(u,v)=>Foil(s,Mathf.Lerp(a,b,u),.067f+.655f*v,face),face*s<0);
            }
            Panel(Steel,Foil(s,a,.046f,1),Foil(s,a,.046f,-1),Foil(s,b,.046f,-1),Foil(s,b,.046f,1),true);
            Panel(Steel,Foil(s,a,.722f,1),Foil(s,a,.722f,-1),Foil(s,b,.722f,-1),Foil(s,b,.722f,1),true);
            var slat=Foil(s,a,.067f,0);
            var leading=new Joint(Begin(i<2?"Inboard leading edge":"Slat",w,slat,origin),
                (Foil(s,b,.067f,0)-slat)*s,1);
            slats.Add(leading);
            foreach(int face in new[]{1,-1})
                Grid(Al,4,10,(u,v)=>Foil(s,Mathf.Lerp(a,b,u),.067f*v*v,face)+Vector3.up*face*.005f,face*s<0);
            Panel(Steel,Foil(s,a,.067f,1),Foil(s,b,.067f,1),Foil(s,b,.067f,-1),Foil(s,a,.067f,-1),true);
            if(i>0&&i<5){
                var p=Foil(s,a,.54f,1);
                var axis=(Foil(s,b,.54f,1)-p)*s;
                spoilers.Add(new Joint(Begin("Lift dump",w,p,origin),axis*s,s));
                Grid(Steel,4,5,(u,v)=>Foil(s,Mathf.Lerp(a+.04f,b-.04f,u),.54f+v*.175f,1)+Vector3.up*.012f,s>0);
                Grid(Al,4,5,(u,v)=>Foil(s,Mathf.Lerp(a+.04f,b-.04f,u),.54f+v*.175f,1)+Vector3.up*.012f,s<0);
            }
            Vector3 hinge=Foil(s,a,.722f,0);
            bool outer=i>=5;
            var joint=new Joint(Begin(outer?"Aileron":"Fowler flap",w,hinge,origin),
                (Foil(s,b,.722f,0)-hinge)*s,outer?s:1);
            (outer?ailerons:flaps).Add(joint);
            foreach(int f in new[]{1,-1})
                Grid(0xbac6ce,3,8,(u,v)=>Foil(s,Mathf.Lerp(a+.007f,b-.007f,u),.722f+.278f*v,f),f*s<0);
            Panel(Steel,Foil(s,a,.722f,1),Foil(s,b,.722f,1),Foil(s,b,.722f,-1),Foil(s,a,.722f,-1),true);
            if(!outer){
                for(int l=0;l<2;l++){
                    var track=Foil(s,Mathf.Lerp(a,b,l==0?.24f:.76f),.731f,-1);
                    Rod(Steel,track+V(0,-.012f,0),track+V(0,-.029f,.65f),.032f,8);
                }
            }
            if(i==1)Engine(w,origin,s);
            if(i>0&&i<=4){
                Begin("Track fairing",w,origin,origin);
                Ball(White,Foil(s,b-.32f,.82f,-1)+V(0,-.065f,0),V(.115f,.126f,1.05f),24);
            }
            last=origin;parent=w;
        }
        Begin("Advanced technology tip",parent,last,last);
        foreach(int up in new[]{-1,1}){
            Vector3 nose=Foil(s,17.19f,0,0),back=Foil(s,17.19f,1,0);
            Vector3 top=nose+V(.75f*s,up>0?2.48f:-1.05f,up>0?-1.56f:-1.18f);
            for(int i=0;i<12;i++){
                float f=i/12f,g=(i+1)/12f;
                Panel(i==9?StripePaint:Tip,Vector3.Lerp(nose,top,f),Vector3.Lerp(nose,top,g),
                    Vector3.Lerp(back,top-Vector3.forward*.36f,g),Vector3.Lerp(back,top-Vector3.forward*.36f,f),true);
            }
        }
        Ball(s<0?0xe63535:0x2feb94,Foil(s,17.15f,.04f,0),V(.054f,.05f,.1f));
    }
    void Engine(Transform w,Vector3 pivot,int s)
    {
        Vector3 c=V(5.03f*s,-1.68f,3.24f);
        Begin("LEAP-1B",w,c,pivot);
        Ball(Al,c+V(0,.94f,-.91f),V(.23f,.68f,2.02f),28);
        float[] z={-2.85f,-2.33f,-2.29f,-1.79f,-1.38f,-1.21f,-.88f,-.84f,.85f,.91f,1.32f,1.48f,1.53f,1.48f,1.23f,.79f};
        float[] r={.075f,.32f,.47f,.55f,.72f,.91f,1.01f,1.02f,1.11f,1.11f,1.045f,.993f,.94f,.90f,.88f,.876f};
        int[] col={Steel,Dark,Steel,Dark,Steel,Cowl,Al,Cowl,Steel,Cowl,Al,Al,Al,Steel,Dark};
        for(int j=1;j<z.Length;j++){
            Grid(col[j-1],96,3,(u,v)=>{
                float a=u*Tau,rad=Mathf.Lerp(r[j-1],r[j],v);
                float serration=(j==5?v:j==6?1-v:0)*.18f*Mathf.Cos(16*a);
                return c+V(Mathf.Cos(a)*rad,Mathf.Sin(a)*rad,Mathf.Lerp(z[j-1],z[j],v)+serration);
            });
        }
        Rod(Rubber,c+V(0,0,.69f),c+V(0,0,.72f),.88f,64);
        fans.Add(new Joint(Begin("Fan",w,c,pivot),Vector3.forward,1));
        for(int i=0;i<18;i++){
            float a=i*Tau/18;
            Grid(0x536272,5,14,(u,v)=>{
                float t=a+u*.28f+v*v*.52f,rad=.195f+.68f*v;
                return c+V(rad*Mathf.Cos(t),rad*Mathf.Sin(t),.83f+.16f*(1-u)-v*.045f);
            },true);
            var p=c+V(.22f*Mathf.Cos(a),.22f*Mathf.Sin(a),.99f);
            var q=c+V(.87f*Mathf.Cos(a+.52f),.87f*Mathf.Sin(a+.52f),.947f);
            Rod(Al,p,q,.006f,6);
        }
        Ball(Dark,c+V(0,0,.91f),V(.228f,.228f,.36f),36);
        for(int i=0;i<32;i++){
            float a=i*.23f,d=.0038f*i;
            Ball(White,c+V(d*Mathf.Cos(a),d*Mathf.Sin(a),.917f+.36f*Mathf.Sqrt(1-d*d/.052f)),V(.016f,.016f,.01f),6);
        }
    }
}
