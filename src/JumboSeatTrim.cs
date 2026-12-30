using UnityEngine;

internal sealed partial class Jet
{
    const int JBlue=0x1395280,JClub=0x1313853,JFirst=0x11c2538,JCarpet=0x1454957,JAisle=0x12f3342;

    // Additional display owners are not extra passenger places. These are
    // 28 BDEFGJ, 29 AK, 33 all, 39 HJK and 40 ABCDEFG in seat-index order.
    internal const int JumboScreenCount=JumboSeats.Capacity+28;
    static readonly int[] jumboArms={
        66,67,68,69,70,71,72,79,
        96,97,98,99,100,101,102,103,104,105,
        136,137,138,139,140,141,142,143,144,145
    };
    static int JumboArmID(int index)
    {
        int slot=System.Array.IndexOf(jumboArms,index);
        return slot<0?-1:JumboSeats.Capacity+slot;
    }

    // Authoritative glass plane, in aircraft-local space. The face visible to
    // the passenger is frame * Vector3.back, not the rear of the casing.
    internal static bool JumboIFE(int ownerIndex,out Vector3 center,out Quaternion frame,out Vector2 size)
    {
        center=Vector3.zero;frame=Quaternion.identity;size=Vector2.zero;
        if(ownerIndex>=JumboScreenCount)return false;
        bool arm=ownerIndex>=JumboSeats.Capacity;
        int seat=arm?jumboArms[ownerIndex-JumboSeats.Capacity]:ownerIndex;
        if(!JumboSeats.Seat(seat,out float x,out float z))return false;
        if(arm){
            bool plus=seat<JumboSeats.EconomyStart;
            float width=plus?.237f:.19f;
            frame=Quaternion.Euler(15,0,0);
            center=V(x,plus?.551f:.562f,z+(plus?.43f:.377f));
            size=new Vector2(width,width*.582f);
        }else if(ownerIndex>=JumboSeats.PlusStart&&ownerIndex<JumboSeats.UpperStart){
            bool plus=ownerIndex<JumboSeats.EconomyStart;
            frame=Quaternion.Euler(plus?-10:-8,0,0);
            float width=plus?.254f:.196f;
            size=new Vector2(width,width*.582f);
            center=V(x,.295f,z-.244f)+frame*V(0,.239f,-.082f);
        }else{
            bool first=ownerIndex<JumboSeats.ClubStart;
            frame=Quaternion.Euler(0,JumboSeats.Yaw(ownerIndex),0);
            float width=first?.343f:.274f;
            size=new Vector2(width,width*.59f);
            center=V(x,JumboSeats.Floor(ownerIndex),z)+frame*V(0,.89f,(first?.804f:.991f)-.024f);
        }
        return true;
    }

    internal static int JumboScreenFor(int passengerIndex)
    {
        if(passengerIndex<2||passengerIndex>=JumboSeats.Capacity)return -1;
        if(passengerIndex<JumboSeats.PlusStart||passengerIndex>=JumboSeats.UpperStart)return passengerIndex;
        int row=JumboSeats.Row(passengerIndex);
        // Bulkheads, 29A/K behind the single seats, and 40A-G next to
        // the staggered 39HJK bank have no fixed backrest in front.
        int arm=JumboArmID(passengerIndex);
        if(arm>=0)return arm;
        string label=JumboSeats.Label(passengerIndex);
        for(int j=passengerIndex-1;j>=JumboSeats.PlusStart&&JumboSeats.Row(j)>=row-1;j--){
            if(JumboSeats.Row(j)!=row-1)continue;
            string other=JumboSeats.Label(j);
            if(other[other.Length-1]==label[label.Length-1])return j;
        }
        return -1;
    }

    void JumboGlassFace(int index,int color)
    {
        if(!JumboIFE(index,out var p,out var q,out var size))return;
        Box(color,p+q*V(0,0,.003f),V(size.x,size.y,.006f),q);
    }

    void JumboArmDisplay(int seat,float x,float z,float span)
    {
        int owner=JumboArmID(seat);
        if(owner<0||!JumboIFE(owner,out var p,out var q,out var size))return;
        // Deployed display on a two-link folding arm. The lower link runs
        // outside the cushion; the second link clears the passenger's lap.
        var pivot=V(x-span,.218f,z+.125f);
        var elbow=V(x-span+.009f,.433f,z+.281f);
        var mount=p+q*V(-size.x*.325f,-.026f,.034f);
        Box(0x586273,pivot-V(0,.009f,0),V(.045f,.047f,.102f));
        Rod(0x88949f,pivot,elbow,.013f,8);
        Rod(0x6c7983,elbow,mount,.012f,8);
        foreach(var point in new[]{pivot,elbow,mount}){
            Rod(JInk,point-V(.017f,0,0),point+V(.017f,0,0),.021f,10);
            Rod(0xb8bbc2,point+V(.017f,0,0),point+V(.019f,0,0),.011f,8);
        }
        Upholstery(0x3d4551,p+q*V(0,0,.016f),q,size.x+.032f,size.y+.036f,.027f,.014f,.001f);
        JumboGlassFace(owner,0x172134);
        Box(0x7c8998,p+q*V(0,-size.y*.5f-.009f,.001f),V(.051f,.005f,.004f),q);
    }

    void JumboTextiles()
    {
        // The warp and the irregular interrupted lozenges tile independently.
        // All banks share a single set of mipmapped cloth and carpet tiles.
        const int n=128;
        var yarn=new Color32[n*n];var nap=new Color32[n*n];var floor=new Color32[n*n];
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            int k=j*n+i;
            float u=i/(float)n,v=j/(float)n;
            float noise=Nap(u,v,64,402),fibre=Nap(u,v,32,905);
            float twill=Mathf.Sin((i+(j/16%2==0?j:-j))*Tau/4f);
            int dx=Mathf.Abs((i+8*(j/16%2))%16-8),dy=Mathf.Abs(j%16-8);
            int fleck=(dx+dy==5&&dy<4?28:0)+(dx<=1&&dy<=1?16:0);
            byte c=(byte)Mathf.Clamp(202+fleck+13*twill+12*noise,0,255);
            yarn[k]=new Color32(c,c,(byte)Mathf.Min(c+4,255),255);
            nap[k]=new Color32((byte)(128+22*twill+13*noise),(byte)(128-15*twill+21*fibre),251,255);
            byte tuft=(byte)(207+24*noise+12*fibre+7*Mathf.Sin(i*Tau/8f)+(j%16==2?5:0));
            floor[k]=new Color32(tuft,tuft,tuft,255);
        }
        var cloth=SeatMap("747 broken diamond",n,yarn,false);
        var pile=SeatMap("747 loop pile",n,floor,false);
        var normal=SeatMap("747 thread relief",n,nap,true);
        foreach(int key in new[]{JBlue,JClub,JFirst,JCarpet,JAisle}){
            var mat=Paint(key);
            mat.name=key==JBlue?"747 blue moquette":key==JClub?"747 Club weave":
                key==JFirst?"747 First hide":key==JCarpet?"747 carpet":"747 runner";
            mat.mainTexture=key==JBlue||key==JClub?cloth:pile;
            mat.SetFloat("_Glossiness",key==JFirst?.39f:key==JBlue||key==JClub?.19f:.085f);
            if(mat.HasProperty("_BumpMap")){
                mat.SetTexture("_BumpMap",normal);mat.SetFloat("_BumpScale",key==JFirst?.24f:.56f);
                mat.EnableKeyword("_NORMALMAP");
            }
        }
    }

    void JumboPad(int key,Vector3 p,Quaternion q,float w,float h,float depth,float radius,float crown,float taper=0)
    {
        int at=vertices.Count;
        Upholstery(key,p,q,w,h,depth,radius,crown,taper);
        CutCloth(at,p,q,key==JBlue?.236f:.153f);
    }

    void JumboBelt(Vector3 centre,Quaternion q,float span)
    {
        Vector3 P(float x,float y,float z)=>centre+q*V(x,y,z);
        for(int s=-1;s<=1;s+=2){
            Grid(0x20263a,4,1,(u,v)=>P(s*(span-(span-.024f)*u)+.013f*(v-.5f),
                .016f*Mathf.Sin(Mathf.PI*u)+.002f,.16f*u-.081f+.04f*s*(v-.5f)),false);
        }
        Box(0x9b9fa6,P(0,.004f,.079f),V(.071f,.014f,.043f),q);
        Box(0x565f73,P(-.009f,.014f,.079f),V(.034f,.008f,.036f),q);
    }

    void JumboCoach(int index,float x,float z)
    {
        int row=JumboSeats.Row(index);
        string label=JumboSeats.Label(index);
        char letter=label[label.Length-1];
        bool plus=row<33;
        int cloth=plus?JClub:JBlue;
        float w=plus?.482f:.442f,span=plus?.28f:.2465f;
        var q=Quaternion.Euler(plus?-10:-8,0,0);
        Vector3 Back(float u,float v,float t)=>V(x,.295f,z-.244f)+q*V(u,v,t);
        Box(0x6e7581,V(x,-.285f,z-.043f),V(.052f,.382f,.095f),Quaternion.Euler(-12,0,0));
        Box(0x434957,V(x,-.454f,z-.012f),V(.076f,.052f,.395f));
        Box(JSeal,V(x,-.124f,z),V(w,.054f,.313f));
        JumboPad(cloth,V(x,-.049f,z),Quaternion.Euler(-90,0,0),w,.444f,.105f,.068f,.007f);
        JumboBelt(V(x,.012f,z),Quaternion.identity,w*.448f);
        Upholstery(plus?0x555e71:0x777f8c,Back(0,.014f,-.028f),q,w,.785f,.051f,.062f,0,.084f);
        JumboPad(cloth,Back(0,-.042f,.026f),q,w-.009f,.637f,.077f,.065f,.014f,.092f);
        JumboPad(plus?JFirst:cloth,Back(0,.311f,.043f),q,w-.064f,.196f,.096f,.044f,.01f,.053f);
        // Loose cotton antimacassar turns over the top of the bolster.
        float cover=plus?.275f:.251f;
        // Keep the entire front of the cloth above the 101 mm peak of the
        // crowned pad. Turn over the radius before dropping down its back.
        Vector3 Cloth(float u,int k){
            float inset=(u-.5f)*(u-.5f);
            float ripple=.0011f*Mathf.Sin(u*Tau*2);
            float h=k==0?.258f+.004f*inset:k==1?.382f:k==2?.403f:k==3?.415f:k==4?.415f:.376f;
            float t=k<2?.105f-.005f*inset+ripple:k==2?.099f:k==3?.077f:k==4?-.061f:-.063f;
            return Back((u-.5f)*cover,h,t);
        }
        Grid(0xf0ede6,4,5,(u,v)=>Cloth(u,Mathf.RoundToInt(v*5)));
        Grid(0xd2d3d2,4,1,(u,v)=>Cloth(u,0)+q*V(0,.004f*v,.0008f));
        if(plus){
            for(int s=-1;s<=1;s+=2)
                Upholstery(0x252e47,Back(s*.187f,.3f,.084f),q*Quaternion.Euler(0,-21*s,0),.059f,.168f,.064f,.024f,.008f);
            Box(JSeal,V(x,-.229f,z+.221f),V(.326f,.04f,.072f),Quaternion.Euler(17,0,0));
        }
        // Adjacent economy places share a single arm casting. The rightmost
        // seat in a bank always gets the outboard end cap, even on short rows.
        bool last=!JumboSeats.Seat(index+1,out float nx,out float nz)||nx<=x||nx-x>.636f||Mathf.Abs(nz-z)>.02f;
        for(int k=-1;k<=1;k+=2){
            if(k>0&&!last)continue;
            float ax=x+k*span;
            Box(JSeal,V(ax,.077f,z-.148f),V(plus?.063f:.037f,.29f,.089f),Quaternion.Euler(-12,0,0));
            Box(plus?0x303a51:0x56647a,V(ax,.183f,z-.007f),V(plus?.081f:.045f,.053f,.392f));
            Box(0x8e99a6,V(ax,.165f,z+.174f),V(plus?.075f:.043f,.029f,.036f));
        }
        JumboArmDisplay(index,x,z,span);
        // Seat-back insert and folded tray are in the inclined shell frame.
        float sw=plus?.254f:.196f,sh=sw*.582f;
        Box(0x393f4c,Back(0,.235f,-.063f),V(sw+.052f,sh+.05f,.028f),q);
        JumboGlassFace(index,0x172134);
        Box(0x778b9d,Back(0,.22f-sh*.5f,-.079f),V(.061f,.009f,.005f),q);
        Box(0xaab0b9,Back(0,-.045f,-.063f),V(w-.058f,.217f,.021f),q);
        Box(0xd0d2d3,Back(0,-.043f,-.076f),V(w-.082f,.196f,.009f),q);
        Box(0x485569,Back(0,.069f,-.087f),V(.042f,.044f,.022f),q);
        for(int s=-1;s<=1;s+=2)
            Box(JSeal,Back(s*(w*.5f-.023f),-.169f,-.061f),V(.021f,.135f,.025f),q);
        Box(0x333e55,Back(0,-.272f,-.061f),V(w-.069f,.141f,.042f),q);
        Box(0xdcdacb,Back(-.021f,-.193f,-.066f),V(.211f,.039f,.009f),q);
        Box(0xb53e49,Back(-.082f,-.187f,-.072f),V(.068f,.019f,.004f),q);
        Box(0x647084,Back(0,-.207f,-.088f),V(w-.067f,.016f,.015f),q);
        if(letter=='C'||letter=='D'||letter=='G'||letter=='H'||plus){
            Box(JInk,Back(.131f,.347f,-.057f),V(.071f,.031f,.009f),q);
            Legend(label,Back(.131f,.347f,-.063f),.019f,0xf1eff0,plus?-10:-8);
        }
    }

    void JumboPod(int index,float x,float z)
    {
        bool first=index<JumboSeats.ClubStart,reverse=JumboSeats.Yaw(index)==180;
        float yaw=JumboSeats.Yaw(index),floor=JumboSeats.Floor(index);
        var q=Quaternion.Euler(0,yaw,0);
        Vector3 P(float u,float h,float t)=>V(x,floor,z)+q*V(u,h,t);
        float s=Mathf.Sign(x),half=first?.356f:.286f;
        float width=first?.519f:.486f;
        int fabric=first?JFirst:JClub;
        var lean=q*Quaternion.Euler(-9,0,0);
        Box(0x343c4a,P(0,.183f,-.024f),V(width,.357f,.443f),q);
        JumboPad(fabric,P(0,.414f,0),q*Quaternion.Euler(-90,0,0),width,.474f,.126f,.077f,.009f);
        JumboBelt(P(0,.488f,0),q,width*.443f);
        JumboPad(fabric,P(0,.782f,-.224f),lean,width,.716f,.128f,.067f,.015f,.07f);
        JumboPad(JFirst,P(0,1.084f,-.253f),lean,width-.039f,.204f,.116f,.053f,.014f);
        Upholstery(first?0xf1ede2:0xd4cfc5,P(0,1.12f,-.18f),lean,.312f,.133f,.018f,.023f,.003f);
        for(int k=-1;k<=1;k+=2){
            Box(first?JInk:0xb4b3ae,P(k*(half-.026f),.336f,.024f),V(.05f,.65f,.551f),q);
            Upholstery(0x353848,P(k*(half-.035f),.662f,.047f),q*Quaternion.Euler(-90,0,0),.061f,.529f,.062f,.028f,.005f);
        }
        // Compound wrap-around head shell, with a separate soft inner wall
        // and a narrow rim closing the top, sides and bottom of the return.
        Vector3 Shell(float u,float v,float face){
            // A flat back and tangent quarter-round returns make room for
            // the reclined shoulder pad. The former half ellipse cut through
            // both upper corners of each Club World seat.
            float side=u<.5f?-1:1,k=Mathf.Min(u,1-u)*16;
            float radius=first?.096f:.076f;
            float h=(first?1.311f:1.242f)-.078f*Mathf.Pow(Mathf.Max(0,1-k*.39f),2);
            float arc=Mathf.Clamp01((k-2)*.25f)*Mathf.PI*.5f;
            float lateral=half-radius+(radius-face)*Mathf.Cos(arc);
            float depth=-.394f+radius-(radius-face)*Mathf.Sin(arc);
            if(k<2)depth=Mathf.Lerp(.067f-.087f*v*v,-.394f+radius,k*.5f);
            if(k>6)lateral*=.5f*(8-k);
            return P(side*lateral,.41f+v*(h-.41f),depth);
        }
        int outer=first?0x232e45:0xb4b3af;
        Grid(outer,16,4,(u,v)=>Shell(u,v,0),true);
        Grid(first?0xbcb3a6:0xd5d3ca,16,4,(u,v)=>Shell(u,v,.02f));
        Grid(0xddd8cf,16,1,(u,v)=>Shell(u,1,v*.02f),true);
        Grid(JSeal,16,1,(u,v)=>Shell(u,0,v*.02f));
        Grid(first?0xae9d86:0x939897,16,1,(u,v)=>Shell(u,.98f+.014f*v,-.0012f),true);
        for(int k=0;k<=1;k++)Grid(JCase,1,4,(u,v)=>Shell(k,v,.02f*u),k==1);
        Box(outer,P(0,.206f,-.303f),V(2*half-.097f,.414f,.165f),q);
        Box(0x626873,P(0,.073f,-.388f),V(2*half-.111f,.08f,.012f),q);
        float foot=first?.703f:.874f;
        Box(JSeal,P(0,.18f,foot),V(.113f,.355f,.12f),q);
        Box(0x3e434c,P(0,.031f,foot),V(.287f,.062f,.182f),q);
        JumboPad(fabric,P(0,.394f,foot),q*Quaternion.Euler(-90,0,0),first?.366f:.314f,.172f,.102f,.041f,.006f);
        if(first){
            // Navy walls, bone-coloured side shelf, shaded lamp and rotary control.
            Box(JInk,P(s*.289f,.35f,.493f),V(.118f,.70f,.437f),q);
            Upholstery(0xdbd7ce,P(s*.284f,.704f,.492f),q*Quaternion.Euler(-90,0,0),.14f,.463f,.027f,.024f,.002f);
            Box(0x4a515e,P(s*.303f,.829f,.638f),V(.057f,.24f,.044f),q);
            Rod(Al,P(s*.298f,.932f,.639f),P(s*.223f,.932f,.639f),.012f,8);
            Rod(Reading,P(s*.226f,.832f,.639f),P(s*.226f,.954f,.639f),.046f,16);
            Rod(JInk,P(s*.279f,.718f,.365f),P(s*.279f,.741f,.365f),.036f,12);
            Rod(Cove,P(s*.279f,.741f,.365f),P(s*.279f,.744f,.365f),.023f,12);
            for(int t=0;t<3;t++)Box(JSeal,P(s*.277f,.722f,.444f+.033f*t),V(.053f,.007f,.018f),q);
        }else if(!reverse){
            // One lowered translucent-looking divider per opposing pair.
            float side=Mathf.Abs(x)>.95f||index>=JumboSeats.UpperStart?s:-s;
            float u=side*(index>=JumboSeats.UpperStart?.305f:Mathf.Abs(x)>.95f?.3075f:.296f);
            Box(0x999b9d,P(u,.449f,.326f),V(.017f,.898f,1.103f),q);
            Box(0xe1e1d6,P(u,.984f,.326f),V(.014f,.179f,.803f),q);
            for(int n=0;n<3;n++)Box(0xb5b8b5,P(u,.90f+.085f*n,.326f),V(.021f,.009f,.804f),q);
            Box(0x656b76,P(u,.859f,.326f),V(.032f,.043f,.81f),q);
            for(int n=0;n<4;n++)Box(0xc1c7c8,P(u-.019f*side,.778f,.096f+.046f*n),V(.009f,.021f,.03f),q);
        }
        float screen=first?.804f:.991f;
        float sw=first?.343f:.274f;
        // Rear cable cover and stop on the common arm. Keep these aft of
        // the glass in the display frame, including on rear-facing seats.
        Box(0x707784,P(0,.664f,screen+.018f),V(.056f,.564f,.033f),q);
        if(first){
            Upholstery(0x333a48,P(0,.619f,screen+.024f),q,.321f,.693f,.029f,.042f,.003f);
            Box(0x929190,P(0,.658f,screen+.042f),V(.254f,.022f,.008f),q);
            Box(JInk,P(0,.595f,screen+.042f),V(.202f,.082f,.01f),q);
        }else{
            Box(0x919799,P(0,.82f,screen+.035f),V(.176f,.11f,.009f),q);
            Box(0x49505a,P(0,.839f,screen+.041f),V(.122f,.025f,.005f),q);
        }
        Upholstery(0x424954,P(0,.89f,screen),q,sw+.04f,sw*.59f+.041f,.036f,.023f,.002f);
        JumboGlassFace(index,0x152138);
        Box(0x788595,P(0,.877f-sw*.295f,screen-.022f),V(.067f,.007f,.004f),q);
        var label=P(0,1.076f,-.398f);
        Box(JInk,label,V(.118f,.052f,.011f),q);
        Legend(JumboSeats.Label(index),P(0,1.076f,-.405f),.029f,0xece8df,0,yaw);
    }
}
