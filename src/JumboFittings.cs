using UnityEngine;

internal sealed partial class Jet
{
    void JumboMonuments()
    {
        // End caps follow the actual loft rather than cutting across the
        // narrowing outer rows. The flight-deck bulkhead is a separate part.
        void EndWall(float d,float floor,float top)
        {
            Grid(JWall,8,14,(u,v)=>{
                float h=Mathf.Lerp(floor,top,v);
                return JPt((2*u-1)*(JumboWidth(d,h)-.059f),h,d);
            },d<4);
            Box(JInk,JPt(0,floor+.084f,d+(d<4?.014f:-.014f)),V(1.69f,.168f,.027f));
        }
        EndWall(2.213f,JMain,1.901f);
        EndWall(58.77f,JMain,2.06f);
        EndWall(26.18f,JUpper,4.32f);
        // Side cabinets on the upper deck taper towards the roof. Project
        // their outer upper corners inside the waterline at each station.
        void Carcass(Vector3 centre,Vector3 size,Quaternion q,float floor)
        {
            int start=vertices.Count;
            Box(JWall,centre,size,q);
            if(floor<0)return;
            for(int i=start;i<vertices.Count;i++){
                var p=vertices[i]+offset;
                float station=JumboSeats.Nose-p.z;
                if(intercontinental)station=Intercontinental.ReferenceStation(station);
                float w=JumboWidth(station,p.y)-.11f;
                p.x=Mathf.Clamp(p.x,-w,w);
                vertices[i]=p-offset;
            }
        }
        void Galley(float x,float d,int carts,float yaw,float floor=JMain,bool shallow=false)
        {
            var q=Quaternion.Euler(0,yaw,0);
            // The aft door-4 service island uses a shallow cabinet behind
            // the same face. Keep the trolley front clear of the cross aisle.
            Vector3 P(float u,float level,float t)=>JPt(x,floor,d)+q*V(u,level,t<0&&shallow?t+.09f:t);
            float width=carts*.322f+.071f,h=floor>0?1.765f:1.982f;
            Carcass(P(0,h*.5f,0),V(width,h,shallow?.532f:.712f),q,floor);
            Box(0x4b5361,P(0,.495f,-.356f),V(width-.052f,.932f,.024f),q);
            Box(0x8a919b,P(0,.97f,-.368f),V(width,.055f,.144f),q);
            Box(JCase,P(0,1.218f,-.361f),V(width-.057f,.436f,.024f),q);
            Box(Reading,P(0,1.429f,-.396f),V(width-.087f,.019f,.048f),q);
            for(int i=0;i<carts;i++){
                float a=(i-(carts-1)*.5f)*.322f;
                Box(0x8995a4,P(a,.492f,-.384f),V(.305f,.834f,.055f),q);
                Box(0x4b596c,P(a,.485f,-.418f),V(.272f,.746f,.017f),q);
                Box(0x748092,P(a,.444f,-.43f),V(.241f,.618f,.014f),q);
                Box(JInk,P(a,.813f,-.439f),V(.191f,.048f,.025f),q);
                Box(0xc1c7ca,P(a,.812f,-.457f),V(.159f,.022f,.019f),q);
                Box(0xb73834,P(a-.099f,.912f,-.433f),V(.103f,.031f,.034f),q);
                for(int s=-1;s<=1;s+=2)Box(JInk,P(a+s*.103f,.049f,-.366f),V(.044f,.092f,.084f),q);
                Box(JSeal,P(a,(h+1.458f)*.5f,-.372f),V(.304f,h-1.458f,.044f),q);
                Box(0xd5d9da,P(a,(h+1.46f)*.5f,-.402f),V(.282f,h-1.495f,.021f),q);
                Box(0x3d4858,P(a,1.537f,-.419f),V(.138f,.039f,.018f),q);
                if(i%2==0){
                    Box(0x4b5059,P(a,1.206f,-.409f),V(.287f,.394f,.086f),q);
                    Box(0x202c39,P(a,1.18f,-.459f),V(.248f,.239f,.021f),q);
                    Box(0xb3b8c1,P(a,1.317f,-.474f),V(.233f,.023f,.03f),q);
                    Box(0x94c4c5,P(a-.061f,1.37f,-.458f),V(.095f,.025f,.014f),q);
                    for(int k=0;k<3;k++)Box(0xd1d3d3,P(a+.025f+.037f*k,1.37f,-.458f),V(.023f,.023f,.016f),q);
                }else{
                    Box(JInk,P(a,1.351f,-.412f),V(.234f,.121f,.092f),q);
                    Box(0x59616c,P(a,1.225f,-.416f),V(.044f,.141f,.081f),q);
                    Rod(0x9da3a5,P(a,1.006f,-.439f),P(a,1.169f,-.439f),.077f,12);
                    Rod(0x353f4a,P(a,1.169f,-.439f),P(a,1.195f,-.439f),.079f,12);
                    Box(JInk,P(a+.092f,1.091f,-.44f),V(.035f,.125f,.026f),q);
                }
            }
        }
        void Lav(float x,float d,float yaw,float floor=JMain,bool locker=false)
        {
            var q=Quaternion.Euler(0,yaw,0);
            Vector3 P(float u,float level,float v)=>JPt(x,floor,d)+q*V(u,level,v);
            float h=floor>0?1.818f:1.983f;
            Carcass(P(0,h*.5f,0),V(.942f,h,.811f),q,floor);
            Box(0x6a737f,P(0,.911f,-.411f),V(.686f,1.722f,.018f),q);
            for(int k=-1;k<=1;k+=2)
                Box(0xd2d3ce,P(k*.168f,.917f,-.429f),V(.329f,1.668f,.019f),q);
            Box(JInk,P(0,.945f,-.449f),V(.16f,.113f,.026f),q);
            Box(0xb6babd,P(-.008f,.951f,-.472f),V(.116f,.022f,.026f),q);
            Box(JInk,P(0,1.476f,-.449f),V(.375f,.138f,.017f),q);
            Legend(locker?"COATS":"LAVATORY",P(0,1.478f,-.46f),.038f,0xf0f0e9,0,yaw);
            if(!locker)Box(0x67b29e,P(0,1.357f,-.445f),V(.137f,.039f,.012f),q);
            Box(JSeal,P(0,.054f,-.442f),V(.693f,.091f,.014f),q);
        }
        void Jump(float x,float d,float yaw,float floor=JMain)
        {
            var q=Quaternion.Euler(0,yaw,0);
            Vector3 P(float u,float h,float v)=>JPt(x,floor,d)+q*V(u,h,v);
            Box(JSeal,P(0,.731f,0),V(.443f,1.362f,.063f),q);
            Upholstery(0x33445b,P(0,1.085f,-.057f),q,.394f,.569f,.084f,.062f,.009f);
            Upholstery(JInk,P(0,.655f,-.095f),q,.415f,.394f,.119f,.04f,.006f);
            for(int s=-1;s<=1;s+=2)
                Box(0x1f2532,P(.096f*s,1.067f,-.109f),V(.04f,.486f,.012f),q*Quaternion.Euler(0,0,-s*12));
            Box(0xc6c6c3,P(0,.86f,-.15f),V(.091f,.046f,.017f),q);
        }
        // Door 1. Split the catering island fore/aft of the cross-aisle.
        Galley(0,10.47f,5,180);Galley(0,11.20f,5,0);
        Lav(-2.16f,10.60f,-90);Lav(-2.16f,11.569f,-90);
        Galley(2.173f,10.63f,2,90);
        Jump(-1.96f,10.082f,180);Jump(2.13f,10.23f,180);
        Galley(0,17.53f,6,0);Lav(-2.235f,17.46f,-90);
        Lav(2.225f,17.49f,90,JMain,true);
        Jump(-2.105f,17.983f,0);Jump(2.11f,18.014f,0);
        // Door 2, with a full-height port stair enclosure and starboard carts.
        Galley(.478f,19.86f,4,180);Galley(.478f,20.60f,4,0);
        for(int s=-1;s<=1;s+=2){
            Galley(s*2.277f,19.983f,3,90*s);
            Lav(s*2.25f,21.196f,90*s);
            Jump(2.28f*s,19.418f,180);
            Lav(s*2.201f,39.419f,90*s);
            Jump(2.28f*s,39.94f,0);
            Lav(s*.491f,56.318f,-s*90);
            Lav(s*.569f,57.34f,-s*90);
            Lav(s*2.016f,56.346f,s*90,JMain,true);
            Jump(2.01f*s,55.839f,180);
        }
        Galley(0,39.382f,5,0);
        Galley(0,41.626f,5,180,JMain,true);
        Box(JWall,JPt(-2.24f,.496f,41.619f),V(1.084f,1.952f,.434f));
        // Upper deck galley, the port wardrobe, and the two lavatories.
        Lav(-.897f,9.596f,-90,JUpper,true);Lav(.897f,9.596f,90,JUpper);
        Lav(1.047f,19.79f,90,JUpper);
        Galley(.994f,21.147f,3,90,JUpper);
        Galley(-1.011f,23.736f,3,-90,JUpper);
        Galley(0,25.776f,5,180,JUpper);
        Carcass(JPt(1.23f,JUpper+.835f,23.51f),V(.407f,1.67f,1.21f),Quaternion.identity,JUpper);
        Jump(.99f,23.51f,90,JUpper);

        void Screen(float x,float d,float w,float h)
        {
            Box(0xd2d4d4,JPt(x,JMain+h*.5f,d),V(w,h,.043f));
            Box(0x626e80,JPt(x,JMain+h-.046f,d),V(w+.012f,.095f,.054f));
            Box(JInk,JPt(x,JMain+.074f,d),V(w,.148f,.059f));
        }
        foreach(float d in new[]{8.968f,22.482f,29.87f,31.316f,35.208f,38.526f,53.957f}){
            bool nose=d<9;
            // 28B/J look directly into the door-3 exit row. Only the
            // centre four in this row have a magazine bulkhead in front.
            if(d!=31.316f)for(int s=-1;s<=1;s+=2)
                Screen((nose?2.037f:2.278f)*s,d,nose?.859f:1.227f,nose?1.37f:1.32f);
            if(d<53)Screen(0,d,nose?1.59f:1.93f,1.362f);
        }
        // Park the concertina curtains at the edges of the divider. Their
        // attachment track spans the aisle above head level.
        foreach(float d in new[]{8.966f,22.482f,29.87f,35.208f}){
            float inner=d<9?.813f:.992f;
            for(int s=-1;s<=1;s+=2){
                Box(JSeal,JPt(s*(inner+.37f),1.613f,d),V(.826f,.026f,.026f));
                Grid(0x42485d,16,6,(u,v)=>JPt(s*(inner+(.104f-.04f*Mathf.Sin(v*Mathf.PI))*u),
                    -.439f+2.049f*v,d+.042f*Mathf.Sin(4*Tau*u+.17f*v)+.013f*v),s<0);
                Box(0x7c7e89,JPt(s*(inner+.034f),.489f,d),V(.079f,.071f,.114f));
            }
        }
    }

    void JumboCrown(bool upper)
    {
        // The stairwell is cut in both the structural deck and the lower
        // ceiling. A pair of separate reveals closes the gap between them.
        void Canopy(float start,float end,int cut)
        {
            int count=Mathf.CeilToInt((end-start)/1.393f);
            for(int j=0;j<count;j++){
                float a=Mathf.Lerp(start,end,j/(float)count),b=Mathf.Lerp(start,end,(j+1f)/count);
                Vector3 Roof(float u,float v){
                    float d=Mathf.Lerp(a,b,v);
                    float peak=Mathf.Min(upper?4.328f:1.962f,new JumboSection(d).top-.214f);
                    float drop=upper?.648f:.492f;
                    float half=JumboWidth(d,peak-drop)-.056f;
                    float x=Mathf.Lerp(cut==1?-.333f:-half,cut==-1?-1.227f:half,u);
                    float r=x/half;
                    float y=peak-drop*r*r;
                    return JPt(Mathf.Sign(x)*Mathf.Min(Mathf.Abs(x),JumboWidth(d,y)-.05f),y,d);
                }
                Grid(CrownWhite,16,3,Roof,true);
                Grid(JCase,16,1,(u,v)=>Roof(u,v*.004f)-V(0,.003f,0),true);
                if(cut!=0)Grid(JWall,1,2,(u,v)=>Vector3.Lerp(Roof(cut>0?0:1,v),
                    JPt(cut>0?-.333f:-1.227f,JUpper-.116f,Mathf.Lerp(a,b,v)),u),cut<0);
            }
        }
        if(upper)Canopy(9,26.20f,0);
        else{
            Canopy(2.18f,19.44f,0);Canopy(19.44f,22.12f,-1);
            Canopy(19.44f,22.12f,1);Canopy(22.12f,58.82f,0);
            foreach(float d in new[]{19.44f,22.12f})
                Box(JWall,JPt(-.78f,2.008f,d),V(.896f,.279f,.021f));
        }

        int firstBin=JumboBinCount;
        var binParent=current;
        void Racks(float a,float b,int bays,bool centre=false)
        {
            float pitch=(b-a)/bays;
            for(int i=0;i<bays;i++)for(int s=-1;s<=1;s+=2){
                float d=a+pitch*(i+.5f),half=(JZ(d-pitch*.5f)-JZ(d+pitch*.5f)-.012f)*.5f;
                JumboBay(upper?JBinKind.Upper:centre?JBinKind.Centre:JBinKind.Side,s,d,half);
                float x=centre?.704f:upper?1.114f:2.477f;
                float y=centre?1.365f:upper?3.644f:1.202f;
                Box(JCase,JPt(x*s,y,d),V(.233f,.063f,.653f));
                Box(0xcfd1d1,JPt(x*s,y-.034f,d),V(.214f,.012f,.624f));
                for(int k=-1;k<=1;k++){
                    if(upper&&k==0)continue;
                    var p=JPt(x*s,y-.041f,d+k*.117f);
                    for(int j=-1;j<=1;j+=2){
                        var o=p+V(.042f*j,0,0);
                        Rod(j<0?JSeal:Reading,o,o-V(0,.013f,0),.029f,8);
                        if(j<0)Box(0x252e3f,o-V(0,.014f,0),V(.034f,.003f,.008f));
                    }
                }
                for(int k=0;k<4;k++)Box(JSeal,JPt(x*s,y-.041f,d+.188f+.014f*k),V(.153f,.005f,.006f));
            }
        }
        if(upper){
            Racks(10.24f,14.879f,intercontinental?4:3);Racks(16.049f,19.069f,intercontinental?3:2);
            // Raised bins cover the wedge below the upper-deck windows.
            // Each lid and recessed catch stops before the exit hatch.
            for(int s=-1;s<=1;s+=2)for(int i=0;i<10;i++){
                float d=i<6?10.237f+(i+.5f)*.769f:16.075f+(i-6+.5f)*.754f;
                float w=Mathf.Min(JumboWidth(d-.383f,2.895f),JumboWidth(d+.383f,2.895f))-.134f;
                float edge=1.517f;
                if(w<=edge+.05f)continue;
                Box(0xbabcb9,JPt(s*(w+edge)*.5f,2.561f,d),V(w-edge,.602f,.74f));
                Box(0xdad9d4,JPt(s*(w+edge)*.5f,2.881f,d),V(w-edge+.009f,.041f,.736f));
                Box(JSeal,JPt(s*(edge+.063f),2.904f,d),V(.048f,.009f,.132f));
                Box(0xc8c9c7,JPt(s*(edge+.067f),2.91f,d),V(.026f,.007f,.098f));
            }
        }else{
            Racks(12.086f,16.398f,intercontinental?4:3);Racks(12.12f,15.86f,intercontinental?4:3,true);
            Racks(22.565f,29.91f,5);Racks(22.565f,29.91f,5,true);
            Racks(31.24f,38.416f,6);Racks(31.24f,38.416f,6,true);
            Racks(42.01f,53.615f,intercontinental?10:9);Racks(42.135f,54.471f,intercontinental?11:10,true);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<5;j++){
                    JumboBay(JBinKind.Nose,s,3.52f+j*1.205f,.5965f);
                }
            }
        }
        foreach(float d in upper?new[]{15.45f}:new[]{9.5f,18.8f,30.61f,40.74f,55.14f}){
            float y=upper?4.103f:1.607f;
            for(int s=-1;s<=1;s+=2){
                if(upper&&s>0)continue;
                float x=upper?0:s*(d<12?1.187f:1.365f);
                Box(JWall,JPt(x,y+.104f,d),V(.321f,.235f,.058f));
                for(int k=-1;k<=1;k+=2){
                    Box(0x33695c,JPt(x,y+.026f,d+k*.036f),V(.279f,.104f,.017f));
                    Legend("EXIT",JPt(x,y+.026f,d+k*.047f),.059f,Letter,0,k>0?0:180);
                }
            }
        }
        JumboFinishBins(firstBin,binParent);
    }
}
