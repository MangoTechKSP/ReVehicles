using UnityEngine;

internal sealed partial class Jet
{
    Vector3 JumboStab(int s,float x,float t,float f)
    {
        float span=x/11.085f;
        float chord=Mathf.Lerp(11.22f,3.97f,span);
        float h=chord*(.062f-.017f*span)*Mathf.Sqrt(Mathf.Max(0,t))*(1-t)*2.59f;
        float station=54.8f+11.9f*span+chord*t;
        if(intercontinental){
            x*=21.99f/22.17f;
            station-=.165f*span*t;
        }
        return V(x*s,2.43f+.93f*span+f*h,JumboZ(station));
    }
    Vector3 JumboFin(float u,float t,float f)
    {
        float leading=58.3f+9.16f*u-6.25f*Mathf.Pow(Mathf.Clamp01(1-u*4.1f),3);
        float c=67.42f+2.41f*u-leading;
        float h=c*.129f*Mathf.Sqrt(Mathf.Max(0,t))*(1-t);
        return V(f*h,2.68f+11.22f*u,JumboZ(leading+c*t));
    }
    readonly Vector3[] jumboTailAxis=new Vector3[6];
    void JumboTail()
    {
        const float joint=.709f;
        for(int s=-1;s<=1;s+=2){
            Begin("747 stabilizer "+s,root,Vector3.zero);
            for(int f=-1;f<=1;f+=2){
                Grid(0xb4bbc0,19,19,(u,v)=>JumboStab(s,11.085f*u,Mathf.Lerp(.086f,joint,v),f),s!=f);
                Grid(Al,20,10,(u,v)=>JumboStab(s,11.085f*u,.086f*v*v,f),s!=f);
                Grid(0x80878c,18,2,(u,v)=>JumboStab(s,11.085f*u,.529f+.003f*v,f*1.016f),s!=f);
            }
            Grid(Steel,25,2,(u,v)=>JumboStab(s,11.085f,u*joint,2*v-1),s<0);
            Grid(0x5e6771,18,1,(u,v)=>JumboStab(s,11.085f*u,joint,2*v-1),s>0);
            for(int i=0;i<2;i++){
                int j=(s<0?0:2)+i;
                float a=i==0?.677f:6.51f,b=i==0?6.49f:11.085f;
                var pivot=JumboStab(s,a,joint,0);
                jumboTailAxis[j]=(JumboStab(s,b,joint,0)-pivot).normalized*s;
                jumboElevator[j]=Begin("747 elevator "+j,root,pivot);
                Vector3 E(float u,float v,float f)=>JumboStab(s,Mathf.Lerp(a,b,u),Mathf.Lerp(joint+.003f,1,v),f);
                for(int f=-1;f<=1;f+=2){
                    Grid(0xd0d3d6,14,9,(u,v)=>E(u,v,f),s!=f);
                    Grid(0x838b91,9,1,(u,v)=>E(f<0?0:1,u,2*v-1),s!=f);
                }
                Grid(Steel,16,3,(u,v)=>E(u,0,2*v-1),s<0);
                for(int n=0;n<3;n++){
                    var p=E(.80f+.075f*n,1,0);
                    Rod(Dark,p,p-Vector3.forward*.258f,.008f,6);
                }
            }
        }
        const float seam=.737f;
        Begin("747 vertical stabilizer",root,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Grid(Fin,41,21,(u,v)=>JumboFin(u,seam*v*v,s),s>0);
            Grid(Al,38,6,(u,v)=>JumboFin(u,.034f*v*v,1.018f*s),s>0);
            Grid(StripePaint,24,7,(u,v)=>JumboFin(.178f+.50f*u+.131f*v,.164f+.552f*u-.058f*v,s*1.02f),s<0);
            Grid(SkinPaint,22,5,(u,v)=>JumboFin(.341f+.447f*u+.036f*v,.129f+.482f*u-.018f*v,s*1.02f),s<0);
            var p=JumboFin(.96f,.47f,s);
            Rod(Fin,p+V(0,0,.524f),p-V(0,0,.566f),.067f,16);
        }
        Grid(Fin,22,2,(u,v)=>JumboFin(1,u*seam,2*v-1),true);
        Grid(Steel,22,2,(u,v)=>JumboFin(u,seam,2*v-1));
        for(int j=0;j<2;j++){
            float a=j==0?.03f:.532f,b=j==0?.53f:1;
            var p=JumboFin(a,seam,0);
            jumboRudder[j]=Begin("747 rudder "+j,root,p);
            jumboTailAxis[4+j]=(JumboFin(b,seam,0)-p).normalized;
            Vector3 R(float u,float v,float f)=>JumboFin(Mathf.Lerp(a,b,u),Mathf.Lerp(seam+.003f,1,v),f);
            for(int s=-1;s<=1;s+=2){
                Grid(Fin,24,13,(u,v)=>R(u,v,s),s>0);
                Grid(Fin,12,1,(u,v)=>R(s>0?1:0,u,2*v-1),s>0);
            }
            Grid(0x636970,20,1,(u,v)=>R(u,0,2*v-1),true);
            for(int n=0;n<3;n++){
                var wick=R(.78f+.087f*n,1,0);
                Rod(Dark,wick,wick-Vector3.forward*.291f,.01f,6);
            }
        }
    }

    void JumboDistant()
    {
        for(int s=-1;s<=1;s+=2){
            for(int i=1;i<jumboProfile.GetLength(0);i++){
                Vector3 Surface(float u,float v){
                    float d=Mathf.Lerp(jumboProfile[i-1,0],jumboProfile[i,0],u);
                    var a=new JumboSection(d);
                    float t=Mathf.Sin(v);
                    return JumboSide(s,d,a.c+t*(t<0?a.c-a.low:a.top-a.c));
                }
                Grid(SkinPaint,1,9,(u,v)=>Surface(u,Mathf.Lerp(-.22f,Mathf.PI*.5f,v)),s<0);
                Grid(Belly,1,5,(u,v)=>Surface(u,Mathf.Lerp(-Mathf.PI*.5f,-.22f,v)),s<0);
            }
            Grid(Glass,7,3,(u,v)=>JumboSide(s,4.61f+2.92f*u,2.98f+.74f*v,-.069f),s<0);
            for(int f=-1;f<=1;f+=2){
                Grid(Al,9,6,(u,v)=>JumboFoil(s,Mathf.Lerp(2.68f,31.45f,u),v,f),s!=f);
                Grid(Al,4,4,(u,v)=>JumboStab(s,u*11.085f,v,f),s!=f);
            }
            Grid(Fin,8,5,(u,v)=>JumboFin(u,v,s),s>0);
            if(intercontinental){
                for(int face=-1;face<=1;face+=2)
                    Grid(Tip,3,3,(u,v)=>JumboRakePoint(s,u,v,face),face!=s);
            }else Panel(Tip,JumboFoil(s,31.45f,0,0),V(s*32.22f,1.607f,-14.395f),V(s*32.22f,1.607f,-15.445f),JumboFoil(s,31.45f,1,0),true);
            for(int j=0;j<2;j++){
                if(intercontinental){
                    var genx=JumboLip(s<0?1-j:2+j);
                    Rod(Cowl,genx,genx-Vector3.forward*4.48f,1.526f,16);
                    Rod(Dark,genx,genx+Vector3.forward*.04f,1.325f,16);
                    Rod(Steel,genx-Vector3.forward*4.52f,genx-Vector3.forward*5.97f,.62f,12);
                    Box(Al,genx+V(0,1.66f,-3.26f),V(.482f,1.52f,4.31f));
                }else{
                    var p=V(s*(j==0?11.68f:21),j==0?-3.365f:-2.625f,j==0?11.285f:2.565f);
                    Rod(Cowl,p,p-Vector3.forward*3.52f,1.266f,16);
                    Rod(Dark,p,p+Vector3.forward*.04f,1.09f,16);
                    Rod(Steel,p-Vector3.forward*3.42f,p-Vector3.forward*5.45f,.785f,12);
                    Box(Al,p+V(0,1.44f,-3.24f),V(.457f,1.52f,3.91f));
                }
            }
        }
        lowGear=Begin("Distant gear",lowShell,Vector3.zero);
        foreach(var leg in jumboLegs){
            var p=leg.hub;
            Rod(Steel,p,p+Vector3.up*2.98f,.148f,6);
            int n=leg.nose?0:1;
            for(int i=-n;i<=n;i+=2){
                var q=p+Vector3.forward*JumboAxle*i;
                Rod(Rubber,q-Vector3.right*.655f,q+Vector3.right*.655f,JumboRadius,12);
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
