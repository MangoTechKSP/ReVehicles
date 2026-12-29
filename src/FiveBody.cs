using UnityEngine;

internal sealed partial class Jet
{
    // Airline refit inspired by D-ABJF and D-ABIK. Plugged bays are part
    // of the opaque shell, so there is no shade or open ray behind them.
    void FiveBarrelDetail(int s)
    {
        void Plug(int frame){
            float z=FiveSeats.Exit+.508f*frame;
            Vector3 At(float u,float r,float d){
                float a=Mathf.Cos(u*Tau),b=Mathf.Sin(u*Tau);
                return Skin(s,z+.13f*r*Mathf.Sign(a)*Mathf.Pow(Mathf.Abs(a),.72f),
                    .255f+.095f*r*Mathf.Sign(b)*Mathf.Pow(Mathf.Abs(b),.72f),d);
            }
            Grid(0x818990,36,1,(u,v)=>At(u,1.06f-.058f*v,.005f),s>0);
            Grid(Al,36,1,(u,v)=>At(u,1.003f-.055f*v,.005f+.003f*v),s>0);
            Grid(SkinPaint,36,4,(u,v)=>At(u,.948f*(1-v),.008f-.003f*v),s>0);
        }
        Plug(-18);Plug(-17);Plug(14);
        if(s>0)Plug(15);
        Legend("RV-5C",Skin(s,-1.39f,-.032f,.021f),.147f,Title,0,-s*90);
        // Paired static ports and their surrounding flush skin doublers.
        foreach(float z in new[]{15.035f,15.34f}){
            var a=Skin(s,z,-.10f,.004f);
            var n=(a-Skin(s,z,-.10f)).normalized;
            Rod(Al,a,a+n*.003f,.042f,24);
            Rod(0x43494b,a+n*.003f,a+n*.004f,.028f,20);
            Rod(Steel,a+n*.004f,a+n*.005f,.023f,20);
            for(int k=0;k<6;k++){
                float phi=k*Tau/6;
                var p=a+n*.005f+V(0,.014f*Mathf.Cos(phi),.014f*Mathf.Sin(phi));
                Rod(Guard,p,p+n*.0014f,.0025f,6);
            }
        }
        // The ventral blade bases sit clear of the two main wheel openings.
        if(s==1){
            foreach(float z in new[]{2.03f,11.82f}){
                var b=Skin(1,z,-Mathf.PI/2);
                Ball(Al,b,V(.051f,.018f,.183f),16);
                Vector3 Section(float t,float u,float k){
                    float r=Mathf.Lerp(.027f,.011f,t);
                    return b+V(k*r*Mathf.Sin(u*Mathf.PI),-.012f-.22f*t,
                        Mathf.Lerp(-.143f,.145f,u)*(1-.63f*t)-.116f*t);
                }
                foreach(int face in new[]{1,-1})
                    Grid(0xb2392c,8,5,(u,v)=>Section(v,u,face),face<0);
                Grid(Guard,8,1,(u,v)=>Section(1,u,2*v-1),true);
            }
        }
        // Short-body wing/body seal. Taper the rubber into the fairing at
        // each end of the exposed root, following its chord and dihedral.
        Vector3 Root(float u,float v){
            float a=.044f+.86f*u;
            float width=Mathf.Pow(Mathf.Sin(u*Mathf.PI),2);
            var p=ClFoil(s,1.49f+(.51f+.10f*width)*v,a,1);
            p.y+=.008f+.19f*width*(1-v)*(1-v);
            return p;
        }
        Grid(Al,48,6,Root,s>0);
        Grid(0x505963,48,1,(u,v)=>Root(u,.965f+.035f*v)+Vector3.up*.002f,s>0);
    }

    void FiveCowl(Vector3 c,int s)
    {
        // Safety bands and lower inspection covers follow the fan case.
        // Preserve its non-circular bottom instead of projecting a cylinder.
        Vector3 On(float a,float z,float d){
            int k=2;
            while(k<ClEnvelope.Length-1&&ClEnvelope[k].x<z)k++;
            var l=ClEnvelope[k-1];var r=ClEnvelope[k];
            var section=Vector4.Lerp(l,r,Mathf.InverseLerp(l.x,r.x,z));
            section.y+=d;section.z+=d;section.w+=d;
            return c+ClCase(a,section);
        }
        const int warning=0xae352b;
        // The triangular ingestion marker points at the intake.
        foreach(int f in new[]{-1,1}){
            float baseAngle=f<0?Mathf.PI:0;
            Vector3 Decal(float z,float a,float depth)=>On(baseAngle+f*a,z,depth);
            Grid(warning,14,3,(u,v)=>Decal(-.302f+.109f*u,-.287f+.041f*(2*v-1)*(1-u),.008f),f>0);
            Grid(warning,3,14,(u,v)=>Decal(-.334f+.051f*u,-.308f+.249f*v,.007f),f>0);
            for(int k=0;k<2;k++){
                float z=-.69f-.37f*k;
                Vector3 Cover(float u,float v,float d){
                    float a=Tau*u;
                    float x=Mathf.Cos(a),y=Mathf.Sin(a);
                    return Decal(z+.117f*v*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.49f),
                        -.52f+.084f*v*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.49f),d);
                }
                Grid(Steel,28,2,(u,v)=>Cover(u,1-.071f*v,.006f),f>0);
                Grid(Cowl,28,3,(u,v)=>Cover(u,.93f*(1-v),.008f),f>0);
                foreach(float t in new[]{.125f,.375f,.625f,.875f})
                    Rod(Pin,Cover(t,.818f,.007f),Cover(t,.818f,.011f),.005f,6);
            }
        }
        float face=s<0?Mathf.PI:0;
        float z0=.815f;
        var q=On(face,z0,.009f);
        // Recessed filler access with a visible spring latch.
        Grid(Al,36,2,(u,v)=>On(face+.071f*(1-.12f*v)*Mathf.Sin(Tau*u),
            z0+.07f*(1-.12f*v)*Mathf.Cos(Tau*u),.007f),s>0);
        Rod(Guard,q,q+Vector3.right*(s*.003f),.052f,28);
        Rod(Cowl,q+Vector3.right*(s*.003f),q+Vector3.right*(s*.005f),.046f,28);
        Box(Al,q+V(.006f*s,0,0),V(.004f,.011f,.048f));
    }

    // Paint follows both curved nose doors through the complete bay cycle.
    void FiveGearId(int s)
    {
        const string mark="5C";
        Vector3 Ink(float z,float x)=>Skin(s,z,WellAngle(z,x),.0185f);
        for(int k=0;k<2;k++){
            int glyph=k==0?5:12;
            for(int row=0;row<7;row++)for(int col=0;col<5;col++){
                if((stencil[glyph][row]&(16>>col))==0)continue;
                Grid(Navy,1,1,(u,v)=>Ink(18.294f+s*(k*6+col+u-mark.Length*3+.5f)*.031f,
                    .318f-(row+v)*.031f));
            }
        }
    }

    // Details share the rolling mesh and never move with the stationary
    // brake carrier. Leave the crown and wheel-well envelope unchanged.
    void FiveWheelFace(int side,Vector3 c,float bead,float width,bool cover)
    {
        Vector3 Face(float a,float rad,float x)=>c+V(side*x,rad*Mathf.Cos(a),rad*Mathf.Sin(a));
        float r=bead*(cover?.78f:.665f);
        float z=width*(cover?.977f:.931f);
        if(cover){
            for(int k=0;k<10;k++){
                float a=Tau*k/10;
                var p=Face(a,r,z);
                var axis=Vector3.right*side;
                Rod(0x4c5359,p-axis*.003f,p+axis*.002f,.009f,10);
                Rod(Al,p+axis*.002f,p+axis*.006f,.006f,6);
            }
            Grid(0x888e91,52,1,(u,v)=>Face(u*Tau,bead*(.36f+.015f*v),width*1.024f),side>0);
        }
        // A painted index mark straddles the rim and tyre bead.
        float a0=cover?2.42f:1.45f;
        Grid(0xdbbc5d,3,6,(u,v)=>Face(a0+.025f*u,bead*(1.01f+.052f*v),width*.951f),side>0);
    }
}
