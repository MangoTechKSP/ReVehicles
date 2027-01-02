using UnityEngine;

internal sealed partial class Jet
{
    const int StrutPaint=0xdadbd5,TyreWall=0x212326,Hydraulic=0x364046,Pin=0x88959c;
    readonly Transform[,] scissors=new Transform[3,2];
    void LinkPose(int i)
    {
        if(!scissors[i,0])return;
        // Fixed-length links. Compression moves the floating knee outboard
        // while the lower hinge follows both stroke and steering.
        bool nose=i==1;
        float length=nose?.398f:.477f;
        Vector3 a=neutral[i]+V(0,nose?.703f:.87f,-.114f);
        Vector3 b=axles[i].localPosition+axles[i].localRotation*V(0,nose?.168f:.224f,-.112f);
        Vector3 ab=b-a;
        float rise=Mathf.Sqrt(Mathf.Max(0,length*length-.25f*ab.sqrMagnitude));
        Vector3 k=(a+b)*.5f+Vector3.ProjectOnPlane(Vector3.back,ab).normalized*rise;
        for(int j=0;j<2;j++){
            var t=scissors[i,j];
            t.localPosition=j==0?a:k;
            t.localRotation=Quaternion.LookRotation(j==0?k-a:b-k,Vector3.up);
        }
    }
    void TorqueLinks(int index,Transform leg)
    {
        bool nose=index==1;
        float l=nose?.398f:.477f;
        for(int j=0;j<2;j++){
            scissors[index,j]=Begin("Torque link "+j,leg,Vector3.zero);
            if(!nose&&NgWell)NgTorqueLoom(j==0,l);
            foreach(int side in new[]{-1,1}){
                var a=V((j==0?.078f:.043f)*side,0,0);
                var b=V((j==0?.043f:.068f)*side,0,l);
                Rod(StrutPaint,a,b,.021f,8);
                Rod(Pin,a+V(0,.013f,0),b+V(0,.013f,0),.008f,6);
                Rod(Steel,a-V(.021f,0,0),a+V(.021f,0,0),.037f,14);
                Rod(Al,a+V(side*.021f,0,0),a+V(side*.032f,0,0),.018f,6);
            }
            Rod(StrutPaint,V(-.076f,0,0),V(.076f,0,0),.027f);
            Rod(Pin,V(-.052f,0,l),V(.052f,0,l),.022f);
        }
        LinkPose(index);
    }
    void Hose(int material,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float radius)
    {
        Vector3 At(float t){
            float f=1-t;
            return a*(f*f*f)+b*(3*f*f*t)+c*(3*f*t*t)+d*(t*t*t);
        }
        var last=At(0);
        for(int i=1;i<=9;i++){
            var next=At(i/9f);
            if((next-last).sqrMagnitude>.000001f)Rod(material,last,next,radius,6);
            last=next;
        }
    }
    float StayLength=>vintage?.548f:neo?.88f:.628f;
    readonly Transform[,] sideStays=new Transform[2,2];
    void MakeStays(int s,Transform leg)
    {
        int index=s<0?0:1;
        for(int k=0;k<2;k++){
            sideStays[index,k]=Begin("Folding stay "+k,leg,Vector3.zero);
            var end=Vector3.forward*StayLength;
            Rod(k==0?Steel:StrutPaint,Vector3.zero,end,k==0?.058f:.049f,16);
            Rod(Al,end*.18f,end*.68f,.061f,16);
            for(int j=-1;j<=1;j+=2){
                var edge=V(j*.062f,0,0);
                Rod(StrutPaint,edge,edge+end,.013f,10);
                Rod(Steel,edge,edge+V(j*.031f,0,0),.046f);
                Rod(Al,edge+V(j*.031f,0,0),edge+V(j*.041f,0,0),.026f,6);
            }
            Rod(Pin,V(-.072f,0,0),V(.072f,0,0),.054f,18);
            Rod(Pin,end-V(.067f,0,0),end+V(.067f,0,0),.052f,18);
        }
        if(NgWell)SixDoorPanels(s,leg);
        FoldStay(index,s);
    }
    void FoldStay(int i,int sign)
    {
        var first=sideStays[i,0];
        var second=sideStays[i,1];
        // Express the stationary wing bearing in the rotating leg frame.
        // Compute the knee in the wing plane to avoid an elbow flip near stow.
        var q=first.parent.localRotation;
        var a=vintage?ClStayAnchor(sign):V(-sign*.969f,.069f,.029f);
        var b=q*(neutral[sign+1]+V(0,vintage?ClStayPin:NgPinHeight,0));
        var d=b-a;
        float rise=Mathf.Sqrt(Mathf.Max(0,StayLength*StayLength-.25f*d.sqrMagnitude));
        var bend=Vector3.Cross(Vector3.forward,d).normalized*sign;
        // Fold forward in the shallow Classic root. A vertical fold puts
        // the knee through the top skin before the gear is fully home.
        if(vintage)bend=bend*.4226183f+Vector3.forward*.9063078f;
        if(NgWell||keelDoors){
            // The wing anchor is 29 mm forward of the moving joint. Fold in
            // the plane normal to d so both rigid links keep their length.
            var forward=Vector3.ProjectOnPlane(Vector3.forward,d).normalized;
            if(keelDoors){
                float fold=Quaternion.Angle(Quaternion.identity,q);
                float cant=Mathf.Lerp(45f,107f,JumboEase(36f,81f,fold))*Mathf.Deg2Rad;
                bend=bend*Mathf.Cos(cant)+forward*Mathf.Sin(cant);
            }else bend=bend*.4226183f+forward*.9063078f;
        }
        var knee=(a+b)*.5f+bend*rise;
        var pinAxis=vintage||NgWell||keelDoors?Vector3.Cross(d,bend).normalized:Vector3.forward;
        var inv=Quaternion.Inverse(q);
        first.localPosition=inv*a;
        first.localRotation=inv*Quaternion.LookRotation(knee-a,Vector3.Cross(knee-a,pinAxis));
        second.localPosition=inv*knee;
        if(NgWell)SixDoorPose(i,sign,first.parent,inv*knee,inv*b);
        second.localRotation=inv*Quaternion.LookRotation(b-knee,Vector3.Cross(b-knee,pinAxis));
    }
    void GearMount(int s,Vector3 p)
    {
        // Keep the trunnion and upper fairing attached to the wing in every
        // gear state. The previous leg ended short of the wing lower surface.
        if(s==0)return;
        Begin("Main trunnion "+s,root,p);
        if(vintage){ClMainMount(s,p);return;}
        float height=neo?.238f:.367f;
        var anchor=p+V(-s*.969f,.069f,.029f);
        // The inboard side-stay pin is on a fixed rib below the wing.
        Rod(StrutPaint,anchor,anchor+V(-s*.045f,height*.73f,0),.108f,20);
        Rod(Pin,anchor-V(0,0,.115f),anchor+V(0,0,.115f),.115f,24);
        Rod(Al,anchor-V(0,0,.121f),anchor+V(0,0,.121f),.062f,12);
        for(int j=-1;j<=1;j+=2){
            var bearing=anchor+V(0,0,.087f*j);
            Rod(StrutPaint,bearing,bearing+V(.443f*s,height*.64f,.106f*j),.051f);
            Rod(Steel,bearing,bearing+V(-.132f*s,height,.091f*j),.039f);
        }
        var attach=p+V(0,height,0);
        if(NgWell)NgSaddle(p);
        else Ball(0xaeb8bf,p+V(0,height*.63f,.075f),V(.398f,height*.587f,.64f),22);
        Rod(Steel,p-V(0,0,.358f),p+V(0,0,.362f),.129f,20);
        for(int j=-1;j<=1;j+=2){
            var bolt=p+V(0,0,j*.277f);
            Box(Al,bolt+V(0,.177f,0),V(.284f,.412f,.112f));
            Rod(StrutPaint,bolt,attach+V(-s*.314f,0,j*.277f),.077f);
            Rod(Al,bolt,attach+V(s*.267f,0,j*.277f),.055f);
            Rod(StrutPaint,bolt-V(0,0,.051f),bolt+V(0,0,.051f),.162f,20);
        }
    }
    void UpperGear(int s,Vector3 p,Vector3 hub)
    {
        bool nose=s==0;
        var bottom=hub+V(0,nose?.622f:.763f,0);
        float r=xlr?(nose?.106f:.153f):nose?.098f:.137f;
        Rod(StrutPaint,p,bottom,r,28);
        for(int k=0;k<5;k++){
            var f=Vector3.Lerp(bottom,p,k==0?0:k==1?.075f:k==2?.31f:k==3?.60f:.88f);
            Rod(k==1?Steel:StrutPaint,f,f+V(0,.031f,0),r+.017f,24);
            for(int j=-1;j<=1;j+=2){
                var a=f+V(j*(r+.011f),.016f,0);
                Rod(Pin,a,a+V(j*.017f,0,0),.012f,6);
            }
        }
        Rod(Dark,bottom-V(0,.007f,0),bottom,.091f,24);
        Rod(Steel,bottom+V(0,.076f,0),bottom+V(0,.076f,-.122f),.048f,14);
        // Service placard, grease nipples, paired hard lines and clamps.
        for(int j=-1;j<=1;j+=2){
            var from=p+V(j*(r+.023f),-.019f,0);
            var to=bottom+V(j*(r+.023f),.041f,.032f);
            Rod(Hydraulic,from,to,.009f,8);
            for(int k=1;k<4;k++){
                var clip=Vector3.Lerp(from,to,k*.25f);
                Box(Pin,clip,V(.06f,.019f,.031f));
                Rod(Al,clip,clip+V(j*.034f,0,0),.008f,8);
            }
            Hose(Rubber,to,to+V(j*.047f,-.12f,.085f),bottom+V(j*.14f,.164f,.162f),bottom+V(0,.224f,.092f),.009f);
        }
        var tag=bottom+V(0,.206f,r+.006f);
        Box(White,tag,V(.093f,.113f,.006f));
        Box(0xcb422b,tag+V(0,.039f,.004f),V(.083f,.021f,.002f));
        for(int k=0;k<4;k++)Box(Marker,tag+V(0,.012f-.012f*k,.004f),V(k==3?.045f:.071f,.004f,.002f));
        if(nose){
            if(vintage){ClNoseHead(p,hub);return;}
            var joint=bottom+V(0,.354f,.122f);
            Rod(StrutPaint,joint-V(.14f,0,0),joint+V(.14f,0,0),.065f,16);
            for(int j=-1;j<=1;j+=2){
                var pad=p+V(.323f*j,-.245f,.327f);
                Rod(StrutPaint,joint+V(.055f*j,0,0),pad,.044f);
                Rod(Al,joint+V(.046f*j,0,.032f),pad+V(0,0,.028f),.018f);
                Rod(Steel,pad,p+V(.25f*j,.024f,.21f),.048f);
                var light=bottom+V(j*.147f,.347f,.071f);
                Rod(Steel,light-V(0,0,.047f),light+V(0,0,.044f),.069f,24);
                Rod(Dark,light+V(0,0,.044f),light+V(0,0,.051f),.061f,24);
                for(int k=0;k<9;k++){
                    float a=k*Tau/9;
                    var led=light+V(.041f*Mathf.Sin(a),.041f*Mathf.Cos(a),.052f);
                    Rod(TaxiLens,led,led+V(0,0,.004f),.0108f,8);
                }
            }
            Rod(StrutPaint,joint,p+V(0,-.11f,.553f),.049f,14);
            Rod(Al,p+V(0,-.11f,.553f),p+V(0,0,.612f),.042f,12);
        }else{
            if(vintage){ClMainLeg(s,p,hub);return;}
            Rod(Pin,hub+V(-.134f,NgPinHeight,0),hub+V(.134f,NgPinHeight,0),.061f,18);
            if(!neo){BoeingStrutDoor(s,p);return;}
            if(xlr){XlrLegPanel(s,p,false);return;}
            if(keelDoors){A318LegDoor(s,p);return;}
            var panel=p+V(s*.238f,-.33f,0);
            Box(0xbac6d0,panel,V(.041f,.816f,.657f),Quaternion.Euler(0,0,s*6));
            var angle=Quaternion.Euler(0,0,s*6);
            for(int n=-1;n<=1;n++){
                var point=panel+angle*V(-s*.029f,.278f*n,0);
                Box(0x808b92,point,V(.022f,.036f,.595f),angle);
                Rod(Pin,point,V(p.x,point.y,p.z),.029f,10);
                for(int k=-1;k<=1;k+=2){
                    var screw=point+angle*V(s*.051f,0,.257f*k);
                    Rod(Steel,screw,screw+V(s*.004f,0,0),.009f,8);
                }
            }
        }
    }
    float TyreRadius(bool nose)=>xlr?(nose?.381f:.635f):vintage?(nose?ClNoseRadius:ClMainRadius):NgWell?(nose?.3429f:six||seven?.55245f:.56515f):(nose?.343f:.56f);
    float WheelOffset(bool nose)=>xlr?(nose?.25f:.4635f):vintage?(nose?ClNoseOffset:ClMainOffset):neo?(nose?.25f:.465f):(nose?.205f:.43f);
    void LowerGear(int s,Vector3 hub,float r)
    {
        bool nose=s==0;
        float span=WheelOffset(nose);
        float piston=xlr?(nose?.078f:.108f):nose?.071f:.098f;
        Rod(Al,hub,hub+V(0,nose?.951f:1.095f,0),piston,32);
        Rod(StrutPaint,hub,hub+V(0,nose?.184f:.249f,0),piston+.016f,24);
        Rod(Pin,hub+V(0,nose?.166f:.225f,-.116f),hub+V(0,nose?.166f:.225f,0),.043f,12);
        Rod(Steel,hub-V(span,0,0),hub+V(span,0,0),r*.202f,24);
        for(int j=-1;j<=1;j+=2){
            var stop=hub+V(j*(span-(nose?.067f:.128f)),0,0);
            Rod(StrutPaint,hub,stop,.096f,20);
            if(nose){
                Rod(Al,stop-V(.012f,0,0),stop+V(.012f,0,0),.106f,20);
                continue;
            }
            // Carbon disc pack and calliper stay on the sliding axle.
            if(xlr){XlrBrake(j,hub);continue;}
            float face=span-.138f;
            for(int m=0;m<6;m++){
                var a=hub+V(j*(face-.086f+m*.014f),0,0);
                Rod(m%2==0?Hydraulic:Pin,a,a+V(j*.014f,0,0),.204f,28);
            }
            var block=hub+V(j*(face-.081f),.16f,.024f);
            Box(Pin,block,V(.056f,.073f,.131f));
            Hose(Hydraulic,block,block+V(-j*.096f,.071f,.212f),hub+V(j*.116f,.235f,.21f),hub+V(j*.076f,.202f,.061f),.011f);
        }
    }
    // Profile in units of half-width and unloaded radius. Small steps in
    // the crown form four true circumferential channels with rounded lips.
    static readonly float[] beadX={0,.125f,.146f,.153f,.188f,.195f,.216f,.465f,.486f,.493f,.528f,.535f,.556f,.71f,.813f,.897f,.958f,.994f,1,.989f,.954f,.891f,.826f};
    static readonly float[] beadR={1,1,.997f,.971f,.971f,.996f,.999f,.993f,.989f,.962f,.961f,.986f,.989f,.98f,.961f,.931f,.887f,.825f,.766f,.704f,.646f,.59f,.551f};
    // A retracted 737 leaves the outer wheel face in the airstream.
    // The cover turns with that wheel. The inboard wheel retains its brake face.
    void BoeingWheelCover(int side,Vector3 c,float width,float radius)
    {
        Vector3 Face(float a,float r,float inset=0){
            float depth=1.046f-.128f*Mathf.Pow(r/.55f,3);
            return c+V(side*(width*depth-inset),radius*r*Mathf.Cos(a),radius*r*Mathf.Sin(a));
        }
        void Ring(int paint,float outer,float inner,float inset=0){
            Grid(paint,64,3,(u,v)=>Face(u*Tau,Mathf.Lerp(outer,inner,v),inset),side<0);
        }
        Ring(StrutPaint,.55f,.508f);
        Ring(StrutPaint,.356f,.254f);
        Ring(Pin,.254f,.249f);
        Ring(StrutPaint,.249f,.058f,.0008f);
        Rod(StrutPaint,Face(0,0,.006f),Face(0,0,.0007f),radius*.061f,32);
        for(int i=0;i<8;i++){
            float a=(i+.5f)*Tau/8;
            Rod(Steel,Face(a,.221f,.002f),Face(a,.221f,-.001f),.0053f,8);
            Rod(Al,Face(a,.221f,-.001f),Face(a,.221f,-.0018f),.0032f,6);
        }
        // Two through apertures, one rounded slot and one circular port.
        for(int end=0;end<2;end++){
            float mid=end*Mathf.PI;
            const float half=Mathf.PI/8;
            Grid(StrutPaint,24,4,(u,v)=>Face(mid+half+u*(Mathf.PI-2*half),.508f-.152f*v),side<0);
            Vector3 Port(float u,float edge,float depth){
                float a=Tau*u,x=Mathf.Cos(a),y=Mathf.Sin(a);
                float f=1/Mathf.Max(Mathf.Abs(x),Mathf.Abs(y));
                float slot=end==0?.168f:.091f;
                float shape=end==0?Mathf.Pow(x*x*x*x+y*y*y*y,-.25f):1;
                float angle=mid+x*Mathf.Lerp(slot*shape,half*f,edge);
                float radial=.432f+y*Mathf.Lerp(.04f*shape,.076f*f,edge);
                return Face(angle,radial,depth);
            }
            Grid(StrutPaint,32,4,(u,v)=>Port(u,v,0),side<0);
            Grid(Steel,32,1,(u,v)=>Port(u,0,.013f*v),side>0);
            Grid(Rubber,32,1,(u,v)=>Vector3.Lerp(Face(mid,.432f,.014f),Port(u,0,.013f),v),side<0);
            if(end==0)Rod(Pin,Face(mid,.432f,.015f),Face(mid,.432f,.008f),.009f,12);
        }
        // Moulded rub strips and an out-of-balance mark on the tyre.
        for(int i=0;i<2;i++){
            float rr=.787f+.029f*i;
            Grid(TyreWall,64,4,(u,v)=>c+V(side*width*(.999f-.006f*i+.008f*Mathf.Sin(v*Mathf.PI)),
                radius*(rr+.009f*v)*Mathf.Cos(u*Tau),radius*(rr+.009f*v)*Mathf.Sin(u*Tau)),side>0);
        }
        var dot=c+V(side*width,radius*.741f,0);
        Rod(0xa23920,dot-V(side*.003f,0,0),dot+V(side*.002f,0,0),.009f,12);
    }

    void BoeingStrutDoor(int s,Vector3 p)
    {
        // A shallow upper overlap and turned lip on the lower panel leave
        // the entire tyre envelope clear at maximum oleo compression.
        Vector3 Point(float u,float v,float inset=0){
            float f=2*u-1;
            float rolled=Mathf.Clamp01((v-.645f)/.355f);
            float x=.21f+.069f*v+.14f*rolled*rolled+.009f*(1-f*f);
            float y=.041f-.79f*v+.091f*f*f*rolled;
            return p+V(s*(x-inset),y,f*(.304f+.075f*v));
        }
        Grid(0xc8d1d7,18,16,(u,v)=>Point(u,v),s<0);
        Grid(0x87959f,18,16,(u,v)=>Point(u,v,.014f),s>0);
        for(int j=0;j<2;j++){
            Grid(Steel,16,1,(u,v)=>Point(j,u,.014f*v),(s<0)^(j==1));
            Grid(Al,18,1,(u,v)=>Point(u,j,.014f*v),(s>0)^(j==1));
        }
        Grid(0xd6dde0,12,7,(u,v)=>Point(u,.46f*v,-.009f),s<0);
        Grid(Pin,18,1,(u,v)=>Point(u,.46f,-.009f+.01f*v),s<0);
        var boss=Point(.48f,.238f,-.009f);
        Ball(0xc5cfd5,boss,V(.018f,.074f,.125f),18);
        var access=Point(.146f,.353f,-.011f);
        Rod(Steel,access,access+V(s*.006f,0,0),.029f,18);
        Rod(Al,access+V(s*.006f,0,0),access+V(s*.009f,0,0),.021f,16);
        foreach(float level in new[]{.106f,.492f,.697f}){
            var rib=Point(.5f,level,.025f);
            Box(Pin,rib,V(.032f,.026f,.59f));
            Rod(StrutPaint,rib,V(p.x,rib.y,p.z),.032f);
            for(int j=-1;j<=1;j+=2){
                var end=rib+V(0,0,j*.252f);
                Rod(Al,end,V(p.x,rib.y+.065f,p.z),.016f);
            }
        }
        for(int j=0;j<2;j++)for(int k=1;k<=10;k++){
            float v=k/11f;
            var q=Point(j==0?.055f:.945f,v,v<.46f?-.009f:0);
            Rod(Pin,q-V(.002f*s,0,0),q+V(.002f*s,0,0),.005f,8);
        }
    }

    void Wheel(int s,int side,Vector3 hub,float r)
    {
        bool nose=s==0;
        var c=hub+V(side*WheelOffset(nose),0,0);
        float width=xlr?XlrHalfWidth(nose):vintage?(nose?ClNoseHalfWidth:ClMainHalfWidth):NgWell?NgWidth(nose):nose?.103f:.188f;
        int n=beadX.Length-1;
        Grid(Rubber,56,n*2,(u,v)=>{
            float a=u*Tau;
            int t=Mathf.RoundToInt(v*n*2)-n,b=Mathf.Abs(t);
            float profile=beadR[b];
            if(xlr)profile-=(nose?.051f:.111f)*Mathf.InverseLerp(.766f,.551f,profile);
            if(vintage&&!nose)profile-=.085f*Mathf.Clamp01((.766f-profile)/.215f);
            return c+V(Mathf.Sign(t)*width*beadX[b],r*profile*Mathf.Cos(a),r*profile*Mathf.Sin(a));
        });
        if(xlr){XlrRim(nose,side,c,r,width);return;}
        if(vintage){ClRim(s,side,c,r,width);return;}
        Vector3 Ax(float h)=>c+V(side*h*width,0,0);
        Rod(Pin,Ax(-.875f),Ax(.69f),r*.571f,44);
        Rod(Hydraulic,Ax(.69f),Ax(.715f),r*.53f,44);
        Rod(StrutPaint,Ax(.712f),Ax(.749f),r*.492f,44);
        void Bevel(int m,float h0,float h1,float r0,float r1){
            Grid(m,48,1,(u,v)=>{
                float a=u*Tau,d=r*Mathf.Lerp(r0,r1,v);
                return Ax(Mathf.Lerp(h0,h1,v))+V(0,d*Mathf.Cos(a),d*Mathf.Sin(a));
            },side<0);
        }
        Bevel(StrutPaint,.68f,.928f,.567f,.592f);
        Bevel(Al,.928f,.963f,.592f,.55f);
        if(!neo&&!nose&&s==side){
            Bevel(Pin,.963f,.918f,.55f,.544f);
            BoeingWheelCover(side,c,width,r);
            return;
        }
        Bevel(Pin,.963f,.722f,.55f,.496f);
        Bevel(StrutPaint,.742f,.894f,.32f,.246f);
        Bevel(Pin,.894f,.894f,.246f,.174f);
        Rod(StrutPaint,Ax(.849f),Ax(1.011f),r*.178f,24);
        Rod(Steel,Ax(1.011f),Ax(1.041f),r*.115f,18);
        for(int i=0;i<(nose?8:10);i++){
            float step=Tau/(nose?8:10),a=step*i;
            Vector3 At(float f,float d)=>V(0,Mathf.Cos(f)*d*r,Mathf.Sin(f)*d*r);
            var lug=At(a,.345f);
            Rod(Pin,Ax(.742f)+lug,Ax(.816f)+lug,r*.045f,12);
            Rod(Steel,Ax(.816f)+lug,Ax(.886f)+lug,r*.033f,6);
            var hole=At(a+step*.5f,.405f);
            Rod(Pin,Ax(.748f)+hole,Ax(.762f)+hole,r*.076f,12);
            Rod(0x273038,Ax(.761f)+hole,Ax(.773f)+hole,r*.057f,12);
        }
        // Raised sidewall bead and red balance dot by the valve stem.
        Bevel(TyreWall,.974f,.978f,.683f,.66f);
        var valve=V(0,r*.47f,0);
        Rod(Hydraulic,Ax(.742f)+valve,Ax(.952f)+valve,.006f,8);
        Rod(0xaf4026,Ax(.989f)+V(0,r*.741f,0),Ax(1.006f)+V(0,r*.741f,0),.009f,10);
    }
}
