using UnityEngine;

internal sealed partial class Jet
{
    // Side, sliding and forward panes have different rakes. Their edges are
    // shared with the lower fairing and crown, leaving a real aperture inside.
    void Nose(int s)
    {
        const float rear=17.36f,front=19.52f;
        float[] lower={.388f,.355f,.585f,Mathf.PI/2};
        float[] upper={.619f,.87f,1.06f,Mathf.PI/2};
        // The crown, pressure barrel and windscreen surround terminate on
        // different station grids. Fit internal splice strips beneath their
        // edges so a sub-pixel T junction cannot reveal cabin parts or sky.
        // Stay behind the finish, clear of the glazing and the door cut-outs.
        if(vintage||er){
            Band(s,14.49f,19.56f,-.263f,-.237f,SkinPaint,-.009f);
            Band(s,14.49f,rear,.837f,.863f,SkinPaint,-.009f);
            Band(s,rear-.017f,rear+.017f,-.259f,lower[0],SkinPaint,-.008f);
            Band(s,rear-.017f,rear+.017f,upper[0],Mathf.PI/2,SkinPaint,-.008f);
        }
        float[] station={rear,18.12f,18.80f,front};
        Vector3[] sill={Skin(s,rear,lower[0]),V(s*1.49f,.504f,18.11f),
            V(s*1.125f,.55f,18.83f),Skin(s,front,Mathf.PI/2)};
        Vector3[] brow={Skin(s,rear,upper[0]),V(s*1.28f,1.065f,17.92f),
            V(s*.91f,.992f,18.42f),V(0,.947f,18.91f)};
        for(int i=0;i<3;i++){
            Vector3 a=sill[i],b=sill[i+1],c=brow[i+1],d=brow[i];
            Vector3 Pane(float u,float v)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v);
            Grid(DeckGlazing,4,3,Pane,s>0);
            for(int inner=0;inner<2;inner++){
                bool inside=inner==1;
                Grid(inside?0x505763:SkinPaint,20,24,(u,v)=>{
                    float z=Mathf.Lerp(station[i],station[i+1],u);
                    float k=Mathf.Lerp(lower[i],lower[i+1],u);
                    var pos=Skin(s,z,Mathf.Lerp(-.25f,k,v));
                    pos+=(Pane(u,0)-Skin(s,z,k))*Mathf.Pow(v,2.3f);
                    return pos+(inside?V(-s*.018f,0,-.018f):Vector3.zero);
                },(s>0)!=inside);
                if((original||six||cl400||cl500)&&i<2)continue; // Glazed crown sections are built around the apertures.
                Grid(inside?0x797e84:SkinPaint,20,18,(u,v)=>{
                    float z=Mathf.Lerp(d.z,c.z,u);
                    float k=Mathf.Lerp(upper[i],upper[i+1],u);
                    var pos=Skin(s,z,Mathf.Lerp(k,Mathf.PI/2,v));
                    pos+=(Pane(u,1)-Skin(s,z,k))*Mathf.Pow(1-v,1.75f);
                    return pos+(inside?V(-s*.016f,-.017f,0):Vector3.zero);
                },(s>0)!=inside);
            }
            Retainer737(s,i,a,b,c,d);
            for(int e=0;e<4;e++){
                Vector3 p=e==0?a:e==1?b:e==2?c:d;
                Vector3 q=e==0?b:e==1?c:e==2?d:a;
                Rod(SkinPaint,p,q,.011f,10);
                var shift=V(-s*.023f,-.004f,-.022f);
                Rod(0x414851,p+shift,q+shift,.023f,10);
            }
        }
        Band(s,front,21.06f,-.25f,Mathf.PI/2,SkinPaint);
        // Radome seam, diverter strips, pressure taps, pitot and angle-of-attack vane.
        Grid(0x6c727b,2,60,(u,v)=>Skin(s,19.689f+.006f*u,Mathf.PI*(v-.5f),.004f),s>0);
        for(int k=0;k<22;k++){
            float theta=(k+.5f)*Mathf.PI/22-Mathf.PI*.5f;
            Rod(0x898989,Skin(s,19.667f,theta,.001f),Skin(s,19.667f,theta,.006f),.0028f,7);
        }
        for(int i=0;i<4;i++){
            float a=-.91f+i*.574f;
            Grid(0xb2bbc4,24,1,(u,v)=>Skin(s,19.701f+u*1.182f,a+.010f*v,.004f),s>0);
        }
        if(s==1){
            var top=V(0,.947f,18.91f);var foot=Skin(s,19.52f,Mathf.PI/2);
            var bias=V(0,.012f,.013f);
            Rod(SkinPaint,top+bias,foot+bias,.027f,14);
            for(int k=0;k<5;k++){
                var pt=Vector3.Lerp(top,foot,.08f+.21f*k);
                Rod(0x898d91,pt+2.45f*bias,pt+2.63f*bias,.0032f,9);
            }
        }
        if(plainNg||er||vintage){SevenProbes(s);return;}
        var pitot=Skin(s,19.23f,.49f,.012f);
        var tip=pitot+V(.123f*s,-.016f,.077f);
        Ball(Al,pitot,V(.019f,.03f,.079f),16);
        Rod(Steel,pitot,tip,.016f);
        Rod(Al,tip,tip+V(0,0,.136f),.008f);
        var vane=Skin(s,19.19f,-.076f);
        Rod(Dark,vane,vane+V(s*.045f,0,0),.061f,20);
        Rod(Steel,vane,vane+V(s*.119f,0,.028f),.014f);
        for(int i=0;i<3;i++){
            var p=Skin(s,17.06f+.089f*i,-.064f,.008f);
            Ball(Steel,p,V(.011f,.014f,.013f),8);
        }
    }
    // The outside retainer and cabin reveal use the same rounded aperture.
    // The two aft corners have much larger radii than the sliding sash.
    void Retainer737(int s,int index,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {
        Vector3 Surface(Vector2 p)=>Vector3.Lerp(Vector3.Lerp(a,b,p.x),Vector3.Lerp(d,c,p.x),p.y);
        Vector3 Normal(Vector2 p)=>s*Vector3.Cross(Vector3.Lerp(d-a,c-b,p.x),Vector3.Lerp(b-a,c-d,p.y)).normalized;
        float w=.5f*((b-a).magnitude+(c-d).magnitude),h=.5f*((a-d).magnitude+(c-b).magnitude);
        var corners=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
        Vector2 Ring(int i,float angle,float inset){
            var corner=corners[i];
            float radius=index==0&&(i==0||i==3)?.113f:index==2?.045f:.051f;
            return corner+new Vector2(((1-2*corner.x)*radius+(radius-inset)*Mathf.Cos(angle))/w,
                ((1-2*corner.y)*radius+(radius-inset)*Mathf.Sin(angle))/h);
        }
        void SkinTile(int paint,Vector3 p,Vector3 q,Vector3 r,Vector3 t,bool both)
        {
            if(p!=q&&r!=t&&q!=r&&p!=t){Panel(paint,p,q,r,t,both);return;}
            if(p==q||q==r)q=t;
            if(p==q||p==r||q==r)return;
            for(int side=0;side<2;side++){
                int v=vertices.Count;
                vertices.Add(p-offset);vertices.Add(q-offset);vertices.Add(r-offset);
                var f=Indices(paint);f.Add(v);f.Add(v+1+side);f.Add(v+2-side);
            }
        }
        void Segment(Vector2 p,Vector2 q,Vector2 r,Vector2 t,Vector2 u,Vector2 v){
            var np=Normal(p);var nq=Normal(q);
            var A=Surface(p);var B=Surface(q);var C=Surface(r);var D=Surface(t);
            var E=Surface(u);var F=Surface(v);
            SkinTile(SkinPaint,A+np*.005f,B+nq*.005f,D+nq*.009f,C+np*.009f,true);
            SkinTile(0x868888,C+np*.009f,D+nq*.009f,F+nq*.01f,E+np*.01f,true);
            SkinTile(0x232930,E+np*.01f,F+nq*.01f,F-nq*.032f,E-np*.032f,true);
            SkinTile(0x454b53,A-np*.023f,E-np*.032f,F-nq*.032f,B-nq*.023f,true);
        }
        const int steps=8;
        for(int i=0;i<4;i++){
            int j=(i+1)%4;
            float th=Mathf.PI*(1+i*.5f),end=th+Mathf.PI*.5f;
            for(int k=0;k<steps;k++){
                float l=Mathf.Lerp(th,end,k/(float)steps),r=Mathf.Lerp(th,end,(k+1f)/steps);
                Segment(corners[i],corners[i],Ring(i,l,.018f),Ring(i,r,.018f),Ring(i,l,.028f),Ring(i,r,.028f));
            }
            var start=Ring(i,end,.018f);var stop=Ring(j,end,.018f);
            var inner=Ring(i,end,.028f);var next=Ring(j,end,.028f);
            Vector2 outerA=start,outerB=stop;
            if(i%2==0){outerA.y=outerB.y=corners[i].y;}else outerA.x=outerB.x=corners[i].x;
            // Triangular infills along the tangents of the rounded corners.
            Segment(corners[i],outerA,start,start,inner,inner);
            Segment(outerB,corners[j],stop,stop,next,next);
            int n=i%2==0?8:5;
            for(int k=0;k<n;k++){
                float l=k/(float)n,r=(k+1f)/n;
                Segment(Vector2.Lerp(outerA,outerB,l),Vector2.Lerp(outerA,outerB,r),
                    Vector2.Lerp(start,stop,l),Vector2.Lerp(start,stop,r),
                    Vector2.Lerp(inner,next,l),Vector2.Lerp(inner,next,r));
                var uv=Vector2.Lerp(outerA,outerB,(l+r)*.5f);
                uv=Vector2.Lerp(uv,Vector2.Lerp(start,stop,(l+r)*.5f),.56f);
                var axis=Normal(uv);var at=Surface(uv);
                Rod(0x7c8085,at+.005f*axis,at+.0087f*axis,.0025f,6);
            }
        }
    }

    // The parallel link keeps the blade close to the curved pane throughout
    // the sweep. The linkage is built on the pressure shell even without IVA.
    readonly Transform[] wipe737=new Transform[2],blade737=new Transform[2];
    readonly float[] sweep737=new float[2];
    void BuildWipers737()
    {
        for(int i=0;i<2;i++){
            int side=i*2-1;
            Vector3 a=V(side*1.125f,.55f,18.83f),b=Skin(side,19.52f,Mathf.PI/2);
            Vector3 c=V(0,.947f,18.91f),d=V(side*.91f,.992f,18.42f);
            Vector3 OnGlass(float u,float v)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v);
            var arm=OnGlass(.13f,.044f);
            var normal=Vector3.Cross(d-a,b-a).normalized*side;
            var pivot=arm+normal*.043f;
            Rod(0x282d32,arm-normal*.012f,pivot,.021f,16);
            var joint=OnGlass(.56f,.136f)+normal*.052f;
            wipe737[i]=Begin("737 wiper arm "+side,root,pivot);
            Rod(Bakelite,pivot,joint,.009f,10);
            Rod(Guard,pivot+(d-a)*.028f,joint+(d-a)*.028f,.004f,8);
            Rod(Steel,pivot,pivot+.01f*normal,.012f,12);
            blade737[i]=Begin("737 wiper blade "+side,wipe737[i],joint,pivot);
            var half=(b-a)*.264f;
            Rod(Rubber,joint-half,joint+half,.008f,10);
            Rod(Dark,joint-half-.011f*normal,joint+half-.011f*normal,.005f,8);
            for(int s=-1;s<=1;s+=2){
                Rod(Guard,joint+.011f*normal,joint+s*.62f*half,.0048f,8);
                Rod(Trim,joint+s*.38f*half,joint+s*.42f*half,.0092f,9);
            }
        }
        Flush();
    }
    internal void Wipers737(float dt)
    {
        if(!wipe737[0]||roof737==null)return;
        for(int i=0;i<2;i++){
            int mode=roof737[i==0?RoofId.WipeL:RoofId.WipeR];
            float t=sweep737[i];
            if(mode==0&&t==0)continue;
            t+=dt*(mode==3?1.21f:.73f);
            if(t>=1&&mode==0)t=0;
            sweep737[i]=Mathf.Repeat(t,mode==1?3.6f:1);
            float angle=24*(1-Mathf.Cos(Mathf.Min(1,sweep737[i])*Tau))*.5f;
            int side=2*i-1;
            var axis=V(.343f*side,.808f,.533f).normalized;
            wipe737[i].localRotation=Quaternion.AngleAxis(-side*angle,axis);
            blade737[i].localRotation=Quaternion.AngleAxis(side*angle*.74f,axis);
        }
    }
}
