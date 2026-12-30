using UnityEngine;

internal sealed partial class Jet
{
    Transform jumboWheelTemplate;
    void JumboUnit(JumboLeg g)
    {
        bool nose=g.nose;
        string label=nose?"Nose":(g.side<0?"Port ":"Starboard ")+(g.wing?"wing":"body");
        var h=g.hub;
        var p=g.pivot;
        var axle=Vector3.right;
        float radius=nose?.132f:.179f;
        g.arm=Begin(label+" main fitting",root,p);
        var crown=h+Vector3.up*(nose?3.185f:g.wing?3.06f:2.103f);
        var collar=h+Vector3.up*(nose?1.028f:1.126f);
        // Trunnion yoke and the barrel of the oleo. On the body unit the
        // hinge is forward of the piston and has a distinct swept fork.
        var axis=g.wing?Vector3.forward:axle;
        for(int side=-1;side<=1;side+=2){
            var lug=p+axis*(side*(g.wing?.39f:.30f));
            Rod(Steel,lug,crown+axis*(side*radius*.49f),nose?.076f:.103f,12);
            Rod(StrutPaint,lug,crown-Vector3.up*.437f,nose?.055f:.068f,12);
            Rod(Pin,lug-axis*.058f,lug+axis*.058f,nose?.149f:.17f,16);
            Rod(Al,lug-axis*.023f,lug+axis*.023f,nose?.151f:.173f,16);
        }
        Rod(StrutPaint,collar,crown,radius,24);
        Rod(Pin,crown-Vector3.up*.026f,crown+Vector3.up*.063f,radius*1.14f,20);
        Rod(Al,collar-Vector3.up*.048f,collar+Vector3.up*.052f,radius*1.182f,24);
        Rod(Hydraulic,collar-Vector3.up*.064f,collar-Vector3.up*.044f,radius*.963f,20);
        for(int j=0;j<4;j++){
            var band=Vector3.Lerp(collar,crown,.055f+.285f*j);
            Rod(Pin,band-Vector3.up*.018f,band+Vector3.up*.018f,radius+.011f,20);
            for(int s=-1;s<=1;s+=2){
                var clip=band+V((radius+.012f)*s,0,.036f);
                Box(Steel,clip,V(.071f,.026f,.129f));
                Rod(Al,clip,clip+V(.041f*s,0,0),.012f,6);
            }
        }
        // Rigid pipes have a return at the gland and a flexible loop at
        // the trunnion. The jack is pinned separately from the drag brace.
        for(int s=-1;s<=1;s+=2){
            for(int k=0;k<2;k++){
                var off=V(s*(radius+.023f),0,.026f+k*.047f);
                var start=crown+off-Vector3.up*.173f;
                var end=collar+off+Vector3.up*.116f;
                Rod(k==0?Al:Hydraulic,start,end,.011f,8);
                Hose(Hydraulic,start,start+V(.19f*s,.28f,0),p+V(.26f*s,-.13f,.117f),p+axis*(.19f*s),.012f);
                Hose(Hydraulic,end,end-V(0,.25f,.116f),collar+V(.17f*s,.048f,-.194f),collar+V(.14f*s,.17f,-.098f),.013f);
            }
            var braceLug=h+V(.12f*s,nose?.872f:.972f,-.158f);
            Rod(StrutPaint,braceLug,collar+V(.068f*s,.012f,-.046f),.044f,10);
        }
        Rod(Steel,g.lug,h+Vector3.up*(g.lug.y-h.y+.162f),.093f,12);
        Rod(Steel,g.ramEnd,Vector3.Lerp(collar,crown,.78f),.077f,12);
        var placard=collar+V(0,.47f,radius+.003f);
        Box(0x2e3539,placard,V(.116f,.153f,.008f));
        for(int i=0;i<5;i++)
            Box(i==0?0xcac679:Pin,placard+V(-.011f,.055f-i*.024f,.005f),V(i==0?.081f:.063f,.008f,.003f));

        if(nose){
            var light=collar+V(0,.261f,.185f);
            Box(Steel,light-V(0,0,.073f),V(.396f,.157f,.143f));
            for(int k=-1;k<=1;k+=2){
                var centre=light+Vector3.right*k*.102f;
                Rod(Rubber,centre-Vector3.forward*.07f,centre,.083f,20);
                Rod(Al,centre,centre+Vector3.forward*.007f,.077f,24);
                Ball(TaxiLens,centre+Vector3.forward*.011f,V(.068f,.068f,.015f),18);
            }
            Beam(2,g.arm,light-p+V(0,0,.11f),7,0,65,39);
            GearTurnoffs(g.arm,p,light);
        }
        g.slide=Begin(label+" sliding piston",g.arm,h,p);
        Rod(Al,h+V(0,.206f,0),h+V(0,1.54f,0),radius*.736f,24);
        Rod(Pin,h+V(0,.15f,0),h+V(0,.348f,0),radius*.972f,22);
        Rod(StrutPaint,h+V(0,.178f,-.16f),h+V(0,.241f,0),.081f,14);
        Rod(Al,h+V(-.12f,.21f,-.158f),h+V(.12f,.21f,-.158f),.037f,14);
        g.steering=Begin(label+" yaw collar",g.slide,h,h);
        Rod(Steel,h+V(0,.124f,0),h+V(0,.199f,0),radius*1.16f,20);
        Rod(Pin,h+V(0,.098f,0),h+V(0,.13f,0),radius*1.174f,20);
        for(int side=-1;side<=1;side+=2){
            var boss=h+V(side*.158f,0,0);
            Rod(StrutPaint,boss,h+V(side*.076f,.145f,0),.069f,12);
            Rod(Steel,boss,boss+V(side*.037f,0,0),.082f,16);
            if(!g.wing){
                var clevis=h+V(side*.192f,.29f,.064f);
                Rod(Pin,clevis,h+V(0,.217f,.13f),.032f,10);
                Rod(Al,clevis,h+V(.102f*side,.577f,.123f),.026f,10);
                Rod(Steel,h+V(.151f*side,.441f,.10f),h+V(.102f*side,.577f,.123f),.042f,12);
            }
        }
        if(!nose)Rod(Steel,h+V(.216f,.673f,.073f),h+V(0,.704f,0),.045f,12);
        g.truck=Begin(label+" bogie",g.steering,h,h);
        if(!nose){
            Rod(StrutPaint,h-V(0,0,JumboAxle),h+V(0,0,JumboAxle),.134f,20);
            Rod(Steel,h-V(.207f,0,0),h+V(.207f,0,0),.115f,20);
            Rod(Pin,h+V(0,.077f,-.48f),h+V(.223f,.11f,-.48f),.046f,12);
            for(int s=-1;s<=1;s+=2){
                // Brake equaliser bars stay on the beam as it pitches.
                var from=h+V(s*.164f,-.132f,-.667f);
                var to=h+V(s*.164f,-.132f,.667f);
                Rod(Pin,from,to,.032f,12);
                Rod(Steel,from,from+V(-s*.09f,.13f,-.067f),.041f,10);
                Rod(Steel,to,to+V(-s*.09f,.13f,.067f),.041f,10);
                for(int k=-1;k<=1;k+=2){
                    var leg=h+V(s*.117f,-.093f,.534f*k);
                    Rod(Steel,leg,h+V(0,0,k*.735f),.053f,10);
                    Rod(Al,leg,leg+V(.038f*s,0,0),.023f,8);
                }
            }
        }
        int pairs=nose?1:2;
        for(int k=0;k<pairs;k++){
            var c=h+V(0,0,nose?0:(k==0?JumboAxle:-JumboAxle));
            Rod(Steel,c-axle*(nose?.45f:.56f),c+axle*(nose?.45f:.56f),nose?.077f:.103f,16);
            for(int s=-1;s<=1;s+=2){
                var ax=c+V(s*(nose?.19f:.244f),0,0);
                Rod(StrutPaint,c,ax,nose?.092f:.108f,18);
                if(nose){
                    Rod(Al,ax,ax+V(s*.079f,0,0),.131f,18);
                    var tow=c+V(.12f*s,-.026f,.19f);
                    Rod(StrutPaint,ax,tow,.034f,10);
                    Rod(Steel,tow,tow+V(.058f*s,0,0),.043f,12);
                    Box(0xc89a2f,tow+V(.031f*s,0,.045f),V(.045f,.016f,.013f));
                    continue;
                }
                // Fixed carbon brake stacks and four actuator housings.
                for(int n=0;n<8;n++){
                    var pad=c+V(s*(.153f+.022f*n),0,0);
                    Rod((n&1)==0?0x292d31:Steel,pad,pad+V(.022f*s,0,0),.236f,20);
                }
                for(int n=0;n<4;n++){
                    var pod=c+V(s*.151f,.155f*Mathf.Cos(n*Tau/4),.155f*Mathf.Sin(n*Tau/4));
                    Rod(Pin,pod-V(s*.023f,0,0),pod+V(s*.047f,0,0),.049f,10);
                }
                var line=c+V(s*.122f,.182f,.028f);
                Hose(Hydraulic,line,line+V(.103f*s,.15f,0),h+V(.238f*s,.239f,0),h+V(.086f*s,.112f,0),.014f);
            }
        }
        for(int k=0;k<pairs;k++){
            var c=h+V(0,0,nose?0:(k==0?JumboAxle:-JumboAxle));
            string name=label+(nose?" wheels":k==0?" forward wheels":" aft wheels");
            if(nose||!jumboWheelTemplate){
                var t=g.rolls[k]=Begin(name,g.truck,c,h);
                for(int s=-1;s<=1;s+=2)JumboTyre(c,s,nose);
                Flush();
                if(!nose)jumboWheelTemplate=t;
            }else{
                var t=g.rolls[k]=UnityEngine.Object.Instantiate(jumboWheelTemplate,g.truck,false);
                t.name=name;t.localPosition=c-h;
            }
        }
        for(int j=0;j<2;j++){
            g.links[j]=Begin(label+" torque link "+j,g.arm,Vector3.zero);
            JumboFork(nose?.455f:.508f,j==0?.112f:.067f,j==0?.058f:.102f,.022f);
            g.brace[j]=Begin(label+" folding stay "+j,root,Vector3.zero);
            JumboFork(g.braceLength,j==0?.125f:.067f,j==0?.06f:.093f,.035f);
            g.jack[j]=Begin(label+" actuator "+j,root,Vector3.zero);
            JumboRam(j,nose?.059f:.075f);
            if(!nose){
                g.tiltJack[j]=Begin(label+" truck positioner "+j,g.steering,Vector3.zero);
                JumboRam(j,.038f);
            }
        }
    }

    void JumboFork(float length,float widthA,float widthB,float r)
    {
        var e=Vector3.forward*length;
        for(int s=-1;s<=1;s+=2){
            var a=Vector3.right*(s*widthA);
            var b=e+Vector3.right*(s*widthB);
            Rod(StrutPaint,a,b,r,10);
            Rod(Steel,a+Vector3.up*(r*.86f),b+Vector3.up*(r*.86f),r*.33f,6);
            Rod(Pin,a-Vector3.right*r,a+Vector3.right*r,r*1.62f,12);
            Rod(Al,b-Vector3.right*r,b+Vector3.right*r,r*1.57f,12);
        }
        Rod(Steel,V(-widthA-r,0,0),V(widthA+r,0,0),r*.88f,12);
        Rod(Pin,e-V(widthB+r,0,0),e+V(widthB+r,0,0),r*.84f,12);
        float c=Mathf.Lerp(widthA,widthB,.41f);
        Rod(StrutPaint,V(-c,0,length*.41f),V(c,0,length*.41f),r*.72f,8);
    }

    void JumboRam(int part,float r)
    {
        if(part==0){
            Rod(StrutPaint,V(0,0,.027f),V(0,0,.977f),r,16);
            Rod(Steel,V(0,0,.07f),V(0,0,.108f),r*1.14f,16);
            Rod(Pin,V(0,0,.94f),Vector3.forward,r*1.13f,16);
            Rod(Hydraulic,V(0,0,.978f),V(0,0,1.008f),r*.94f,14);
            Rod(Hydraulic,V(r,.006f,.14f),V(r,.006f,.875f),.009f,6);
        }else Rod(Al,Vector3.zero,Vector3.forward,r*.59f,16);
        Rod(Steel,V(-r*1.15f,0,0),V(r*1.15f,0,0),r*1.07f,12);
    }

    // Shared pairs use one mesh for all 16 main tyres. Hub recesses are
    // bounded openings through the face, with individual inner sidewalls.
    void JumboTyre(Vector3 axle,int side,bool nose)
    {
        var c=axle+Vector3.right*(side*(nose?.455f:.56f));
        float half=nose?.2159f:.2413f, rim=nose?.254f:.2794f;
        int n=beadX.Length-1;
        Grid(Rubber,60,n*2,(u,v)=>{
            int i=Mathf.RoundToInt(v*n*2)-n;
            float r=beadR[Mathf.Abs(i)];
            float d=JumboRadius*r-(JumboRadius*.551f-rim*.964f)*Mathf.InverseLerp(.766f,.551f,r);
            return c+V(Mathf.Sign(i)*half*beadX[Mathf.Abs(i)],d*Mathf.Cos(u*Tau),d*Mathf.Sin(u*Tau));
        });
        Vector3 Ax(float depth)=>c+V(side*half*depth,0,0);
        Vector3 P(float angle,float radius,float depth)=>
            Ax(depth)+V(0,radius*rim*Mathf.Cos(angle),radius*rim*Mathf.Sin(angle));
        void Ring(int colour,float r0,float r1,float a,float b){
            Grid(colour,64,1,(u,v)=>P(Tau*u,Mathf.Lerp(r0,r1,v),Mathf.Lerp(a,b,v)),side<0);
        }
        Rod(Pin,Ax(-.864f),Ax(.46f),rim*.994f,48);
        Rod(Hydraulic,Ax(.46f),Ax(.483f),rim*.914f,48);
        Ring(Al,1.022f,1.061f,.826f,.895f);
        Ring(StrutPaint,1.061f,1.019f,.895f,.918f);
        Ring(Pin,1.019f,.956f,.918f,.896f);
        Ring(Al,.956f,.895f,.896f,.73f);
        Ring(StrutPaint,.895f,.807f,.73f,.699f);
        Ring(Steel,.807f,.807f,.699f,.485f);
        Ring(Steel,.557f,.557f,.484f,.699f);
        Ring(StrutPaint,.557f,.426f,.699f,.743f);
        Ring(Al,.426f,.329f,.743f,.91f);
        Ring(Pin,.329f,.304f,.91f,.919f);
        Rod(StrutPaint,Ax(.491f),Ax(.946f),rim*.305f,32);
        Rod(Al,Ax(.946f),Ax(.969f),rim*.241f,28);
        Rod(Steel,Ax(.969f),Ax(.985f),rim*.17f,22);
        int holes=nose?8:10;
        for(int k=0;k<holes;k++){
            float a=Tau*k/holes,b=Tau/holes;
            // A narrow spoke with chamfered ends either side of each vent.
            float Edge(float t)=>b*(.18f+.12f*Mathf.Pow(2*t-1,4));
            Grid(StrutPaint,5,6,(u,v)=>P(a+(2*u-1)*Edge(v),Mathf.Lerp(.807f,.557f,v),.699f),side<0);
            for(int sign=-1;sign<=1;sign+=2){
                int s=sign;
                Grid(Pin,6,1,(u,v)=>P(a+s*Edge(u),Mathf.Lerp(.807f,.557f,u),Mathf.Lerp(.699f,.48f,v)),(side*s)>0);
            }
            var stud=P(a,.487f,.71f);
            Rod(Steel,stud,stud+V(.023f*side,0,0),.015f,10);
            Rod(Al,stud+V(.023f*side,0,0),stud+V(.038f*side,0,0),.012f,6);
            for(int j=0;j<2;j++){
                var fastener=P(a+b*j*.5f,.846f,.71f);
                Rod(Pin,fastener,fastener+V(.014f*side,0,0),.009f,6);
            }
        }
        // Bead rings and balance dot. The valve stem and coloured plug
        // turn with the rim, while the brake calipers stay on the axle.
        for(int k=0;k<2;k++){
            float d=JumboRadius*(.761f+k*.025f);
            Grid(TyreWall,60,3,(u,v)=>c+V(side*half*(.9995f+.008f*Mathf.Sin(v*Mathf.PI)),
                (d+.007f*v)*Mathf.Cos(u*Tau),(d+.007f*v)*Mathf.Sin(u*Tau)),side>0);
        }
        var valve=P(.011f,.868f,.711f);
        Rod(0x997046,valve,valve+V(.034f*side,.008f,0),.007f,8);
        Rod(Hydraulic,valve+V(.034f*side,.008f,0),valve+V(.046f*side,.008f,0),.008f,8);
        var dot=Ax(.996f)+V(0,JumboRadius*.74f,0);
        Rod(0xb54a32,dot-V(side*.003f,0,0),dot+V(side*.003f,0,0),.013f,10);
        Grid(0xd7d6c9,2,1,(u,v)=>P(3.14f+.032f*u,1.002f-.061f*v,.921f),side<0);
    }
}
