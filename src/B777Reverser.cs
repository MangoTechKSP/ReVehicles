using UnityEngine;

internal sealed partial class Jet
{
    // The translating shell is a child of the flexible engine station.
    // The fan, cascade support, core and exhaust plug stay on the strut.
    sealed class Reverser777
    {
        internal Transform shell;
        internal Vector3 home;
        internal float stroke,angle,lapEnd,sleeveInlet,previous=-1;
        internal readonly Transform[] blocker=new Transform[12];
        internal readonly Vector3[] axis=new Vector3[12];
    }
    readonly Reverser777[] reversers777=new Reverser777[2];
    void BuildReverser777(Transform parent,Vector3 lip,Vector3 origin,int side)
    {
        int id=side<0?0:1;
        bool gx=dreamliner,pw=short777;
        var rev=reversers777[id]=new Reverser777{stroke=gx?.547f:pw?.588f:.683f,angle=gx?74:pw?72:76};
        float[,] profile=gx?genxCowl789:pw?pw4090Cowl:ge90Profile;
        float cut=profile[6,0],rim=profile[6,1];
        float hinge=cut+rev.stroke+.055f;
        float duct=rim-(gx?.244f:pw?.247f:.25f);
        Vector3 At(float a,float d,float r)=>lip+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,-d);
        float Section(float d)=>gx?CowlRadius789(d):pw?PwCowlRadius(d):Radius77w(d);
        string engine=gx?"GEnx-1B ":pw?"PW4090 ":"GE90 ";
        Begin(engine+"fixed reverser cascade "+side,parent,lip,origin);
        Vector3 Rib(float a,float d,float radius)=>At(a,d,radius+Section(d)-rim);
        void Band(float depth,float radius,float width,int ink){
            Grid(ink,112,1,(u,v)=>At(Tau*u,depth+v*width,radius),true);
        }
        Band(cut-.018f,rim+.001f,.018f,0x41484c);
        Grid(0x202529,112,6,(u,v)=>Rib(Tau*u,cut-.005f+v*(rev.stroke+.03f),rim-.066f),true);
        Band(cut+.006f,rim-.023f,.025f,0x666e72);
        Band(cut+rev.stroke-.025f,Section(cut+rev.stroke)-.024f,.026f,0x5b6265);
        Grid(0x6f7476,112,1,(u,v)=>Rib(Tau*u,cut,Mathf.Lerp(duct,rim,v)));
        // Two banks of guide vanes with solid islands at the upper strut
        // and the lower bifurcation. Flutes lean toward the inlet.
        int rows=gx?8:pw?9:11;
        float gap=(rev.stroke-.06f)/rows;
        for(int half=0;half<2;half++)for(int tile=0;tile<8;tile++){
            float Start(float x)=>Mathf.PI*(half+.5f)+.164f+(tile+x)*(Mathf.PI-.328f)/8;
            for(int row=0;row<rows;row++){
                float station=cut+.032f+gap*(row+.47f);
                Grid(0x667076,8,3,(u,v)=>Rib(Start(u),station+gap*(.39f-.63f*v*v),rim-.063f+v*.038f),true);
                Grid(0x91989a,8,1,(u,v)=>Rib(Start(u),station+gap*(-.24f+.17f*v),rim-.025f),true);
            }
            for(int line=0;line<4;line++){
                float a=Start(line*.25f);
                Grid(0x3c454a,1,1,(u,v)=>Rib(a+.009f*u,cut+.023f+(rev.stroke-.046f)*v,rim-.021f),true);
            }
            for(int edge=0;edge<=1;edge++){
                float a=Start(edge);
                Rod(0x6d7578,Rib(a,cut+.011f,rim-.032f),Rib(a,cut+rev.stroke,rim-.032f),.014f,8);
            }
        }
        for(int half=0;half<2;half++){
            float a=(half+.5f)*Mathf.PI;
            Grid(0x50575d,10,1,(u,v)=>Rib(a+(u-.5f)*.328f,cut+rev.stroke*v,rim-.024f),true);
            for(int bolt=-1;bolt<=1;bolt+=2){
                float az=a+bolt*.108f;
                Rod(Steel,Rib(az,cut,rim-.039f),Rib(az,cut+rev.stroke,rim-.039f),.024f,12);
            }
        }
        // Both skins must overlap for the full stroke. The static barrel
        // sits outboard of the sliding acoustic liner, behind the blockers.
        rev.sleeveInlet=cut+.86f;
        rev.lapEnd=rev.sleeveInlet+rev.stroke+.038f;
        Grid(0x282f35,112,2,(u,v)=>At(Tau*u,Mathf.Lerp(cut,hinge,v),duct+.018f));
        Grid(0x515a5e,112,2,(u,v)=>At(Tau*u,Mathf.Lerp(hinge,rev.lapEnd,v),duct+.018f));
        Grid(0x707577,112,1,(u,v)=>At(Tau*u,hinge+.003f+v*.017f,duct+.016f));
        for(int i=0;i<24;i++){
            float azimuth=(i+.5f)*Tau/24;
            Grid(0x343c3f,1,1,(u,v)=>At(azimuth+u*.0035f,Mathf.Lerp(hinge+.021f,rev.lapEnd,v),duct+.0172f));
        }
        float core=gx?.874f:pw?.896f:1.038f;
        // Outlet guide vanes and core fairing. Both extend upstream to the
        // fan frame so there is no open ring when looking into the exhaust.
        float frame=gx?2.072f:pw?2.04f:2.16f;
        float wall=gx?1.449f:pw?1.452f:1.663f;
        float hub=gx?.68f:pw?.716f:.809f;
        Grid(0x343e42,112,3,(u,v)=>At(Tau*u,Mathf.Lerp(frame,cut,v),Mathf.Lerp(wall,duct+.018f,v)));
        Grid(0x414a4e,112,6,(u,v)=>At(Tau*u,Mathf.Lerp(frame,hinge-.30f,v),Mathf.Lerp(hub,core,v*(2-v))),true);
        Grid(0x191e22,112,1,(u,v)=>At(Tau*u,frame+.013f,Mathf.Lerp(wall,hub,v)),true);
        for(int j=0;j<48;j++){
            float a=Tau*j/48;
            foreach(int face in new[]{-1,1})Grid(face>0?0x555f64:0x353c41,3,2,(u,v)=>{
                float d=frame+.025f+.33f*u+.063f*(1-v);
                float r=Mathf.Lerp(hub,Mathf.Max(duct+.018f,wall),v);
                return At(a+.052f*u*(2-u)+v*.037f+face*.006f*u*(1-u),d,r);
            },face<0);
        }
        for(int j=0;j<2;j++){
            float a=(.5f+j)*Mathf.PI;
            // Upper and lower bifurcation fairings.
            foreach(int sideWall in new[]{-1,1})
                Grid(0x4e5559,14,1,(u,v)=>At(a+sideWall*.038f*(1-u*u),Mathf.Lerp(frame+.19f,cut,v*.03f+u*.97f),
                    Mathf.Lerp(hub,duct+.02f,v)),sideWall>0);
        }
        Grid(0x484f53,96,4,(u,v)=>At(Tau*u,Mathf.Lerp(hinge-.30f,gx?4.085f:pw?4.93f:5.64f,v),
            Mathf.Lerp(core,gx?.937f:pw?.982f:1.108f,v)),true);
        for(int k=0;k<rev.blocker.Length;k++){
            float span=Tau/rev.blocker.Length;
            float a=span*(k+.5f);
            var p=At(a,hinge,duct);
            rev.axis[k]=V(-Mathf.Sin(a),Mathf.Cos(a),0);
            rev.blocker[k]=Begin(engine+"blocker "+side+" "+k,parent,p,origin);
            float run=(duct-core-.013f)/Mathf.Sin(rev.angle*Mathf.Deg2Rad);
            // Reduce width toward the closing end to clear adjacent doors.
            Grid(0x353b3e,10,2,(u,v)=>At(a+(u-.5f)*span*(.978f-.36f*v),hinge-run*v,duct),true);
            Grid(0x464c50,10,2,(u,v)=>At(a+(u-.5f)*span*(.978f-.36f*v),hinge-run*v,duct+.008f));
        }
        rev.shell=Begin(engine+"translating sleeve "+side,parent,lip,origin);
        rev.home=rev.shell.localPosition;
        for(int i=6;i<profile.GetLength(0)-1;i++){
            int row=i;
            Grid(Cowl,112,6,(u,v)=>At(Tau*u,Mathf.Lerp(profile[row,0],profile[row+1,0],v),
                Mathf.Lerp(profile[row,1],profile[row+1,1],v*v*(3-2*v))),true);
        }
        Grid(0x5b6267,112,1,(u,v)=>At(Tau*u,cut+.002f,Mathf.Lerp(rim-.019f,rim,v)),true);
        Band(cut,rim+.0004f,.009f,0x83888c);
        foreach(float d in gx?new[]{3.282f,4.61f}:pw?new[]{3.82f,4.88f}:new[]{4.22f,5.42f})Band(d,Section(d)+.0016f,.006f,0x748188);
        for(int k=0;k<2;k++){
            float angle=(.5f+k)*Mathf.PI;
            Grid(0x787f82,1,40,(u,v)=>{
                float d=Mathf.Lerp(cut,gx?4.984f:pw?5.235f:6.01f,v);
                return At(angle+(u-.5f)*.005f,d,Section(d)+.0015f);
            },true);
        }
        for(int j=0;j<8;j++){
            float a=-.89f+.246f*j;
            if(side<0)a=Mathf.PI-a;
            float d=cut+.25f;
            Rod(0x8e969e,At(a,d,Section(d)-.002f),At(a,d,Section(d)+.008f),.011f,10);
        }
        // Inner wall terminates on the bypass exit, independently of the plug.
        Grid(0x656e71,112,2,(u,v)=>At(Tau*u,rev.sleeveInlet+.026f*v,duct+.018f-.024f*v));
        Grid(0x3f474c,112,4,(u,v)=>At(Tau*u,Mathf.Lerp(rev.sleeveInlet+.026f,rev.lapEnd,v),duct-.006f));
        Grid(0x3f474c,112,10,(u,v)=>At(Tau*u,Mathf.Lerp(rev.lapEnd,gx?4.61f:pw?5.11f:5.83f,v),
            Mathf.Lerp(duct-.006f,gx?1.324f:pw?1.323f:1.523f,v*v*(2-v))));
    }
    void TurbineExit777(Vector3 lip,int hot,bool pw)
    {
        // Keep exhaust heat deep in the turbine and expose the annular
        // outlet between the inner liner and the fixed centre body.
        float exit=dreamliner?6.123f:pw?6.34f:7.35f;
        float scale=dreamliner?.724f:pw?.688f:.745f;
        Vector3 Core(float a,float z,float r)=>lip+V(scale*r*Mathf.Cos(a),scale*r*Mathf.Sin(a),-exit-z);
        void Ring(int color,float z0,float r0,float z1,float r1,bool outside=true)=>
            Grid(color,96,2,(u,v)=>Core(Tau*u,Mathf.Lerp(z0,z1,v),Mathf.Lerp(r0,r1,v)),outside);
        Ring(0x9d958c,-.024f,1.02f,0,1);
        Ring(0x9a8e80,-.009f,.974f,0,1,false);
        Ring(0x645d56,-.145f,.927f,-.009f,.974f,false);
        Ring(0x3d3836,-.402f,.878f,-.145f,.927f,false);
        Ring(0x2c2a29,-.816f,.842f,-.402f,.878f,false);
        Ring(0x161616,-.83f,.459f,-.816f,.842f,false);
        Ring(0x4d4741,-.83f,.487f,-.385f,.451f);
        Ring(0x736960,-.385f,.451f,-.228f,.412f);
        Ring(0x494641,-.228f,.412f,-.212f,.409f);
        Ring(0x90867c,-.212f,.409f,.072f,pw?.31f:.343f);
        float neck=dreamliner?.351f:pw?.215f:.377f;
        float radius=dreamliner?.223f:pw?.217f:.251f;
        Ring(0x807567,.072f,pw?.31f:.343f,neck,radius);
        Ring(0xada18e,neck,radius,neck+.007f,radius);
        Ring(0x6b645c,neck+.007f,radius,dreamliner?.592f:pw?.349f:.655f,.061f);
        Ring(0x463f3a,dreamliner?.592f:pw?.349f:.655f,.061f,dreamliner?.627f:pw?.39f:.695f,.023f);
        Ring(0x151311,dreamliner?.627f:pw?.39f:.695f,.023f,dreamliner?.627f:pw?.39f:.695f,0,true);
        for(int i=0;i<64;i++){
            float a=Tau*i/64;
            Grid(hot,3,1,(u,v)=>Core(a+.096f*u-.047f*v,-.803f+.154f*u,.47f+.378f*v),false);
            Grid(0x70655c,1,2,(u,v)=>Core(a+.004f*u,-.15f+.135f*v,.925f+.045f*v));
        }
        for(int i=0;i<(pw?8:10);i++){
            float a=Tau*(i+.5f)/(pw?8:10);
            foreach(int face in new[]{-1,1})
                Grid(face>0?0x5e5953:0x47413c,5,1,(u,v)=>Core(a+face*.094f*u*(1-u),
                    -.6f+.215f*u-.032f*v,.445f+v*.442f),face<0);
        }
    }
    void PositionReverser777(int engine)
    {
        var rig=reversers777[engine];
        if(rig==null||!rig.shell||rig.previous==Reverse777)return;
        float t=Mathf.Clamp01(Reverse777);
        rig.shell.localPosition=rig.home+Vector3.back*(t*rig.stroke);
        for(int i=0;i<rig.blocker.Length;i++)
            rig.blocker[i].localRotation=Quaternion.AngleAxis(-rig.angle*Mathf.SmoothStep(0,1,t),rig.axis[i]);
        rig.previous=Reverse777;
    }
}
