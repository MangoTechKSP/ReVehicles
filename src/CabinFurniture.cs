using UnityEngine;

internal sealed partial class Jet
{
    // Four radiused corners sampled at their tangencies and 45 degrees.
    // No ring of zero-area triangles at a pole. Flat face triangles share
    // a centre vertex and each perimeter ring closes on its first vertex.
    void Upholstery(int color,Vector3 center,Quaternion q,float width,float height,
                    float depth,float radius,float crown,float topTaper=0)
    {
        const int n=12;
        int start=vertices.Count;
        var f=Indices(color);
        bool woven=(color&0xff000000)==0x30000000;
        float w=width*.5f,h=height*.5f,d=depth*.5f;
        radius=Mathf.Min(radius,Mathf.Min(w,h)*.96f);
        float roll=Mathf.Min(radius*.66f,depth*.42f);
        for(int j=0;j<4;j++)
        {
            float inset=j==0||j==3?roll:0;
            float z=j==0?-d:j==1?-d+roll:j==2?d-roll:d;
            for(int i=0;i<n;i++)
            {
                int corner=i/3;
                float angle=corner*(Tau/4)+(i%3)*(Tau/8);
                float x=(corner==1||corner==2?-1:1)*(w-radius)+(radius-inset)*Mathf.Cos(angle);
                float y=(corner>1?-1:1)*(h-radius)+(radius-inset)*Mathf.Sin(angle);
                x*=1-topTaper*Mathf.Max(0,y/h);
                vertices.Add(center+q*V(x,y,z)-offset);
                if(j==0||woven&&j==2)continue;
                int a=start+n*(j-1)+i,b=start+n*(j-1)+(i+1)%n;
                f.Add(a);f.Add(b);f.Add(b+n);f.Add(a);f.Add(b+n);f.Add(a+n);
            }
        }
        int back=vertices.Count;
        vertices.Add(center+q*V(0,0,-d)-offset);
        vertices.Add(center+q*V(0,0,d+crown)-offset);
        for(int i=0;i<n;i++)
        {
            int a=start+i,b=start+(i+1)%n;
            f.Add(back);f.Add(b);f.Add(a);
            f.Add(back+1);f.Add(a+3*n);f.Add(b+3*n);
        }
        if(woven){
            // A separate cut for the boxing strip prevents a planar warp
            // over the cushion edges. The closing seam repeats the first
            // point with its own UV so the last face never runs backwards.
            CutCloth(start,center,q,.142f);
            int strip=vertices.Count;
            for(int row=0;row<2;row++)for(int i=0;i<=n;i++){
                vertices.Add(vertices[start+(row+1)*n+i%n]);
                if(row==0||i==0)continue;
                int a=strip+i-1,b=a+1;
                f.Add(a);f.Add(b);f.Add(b+n+1);
                f.Add(a);f.Add(b+n+1);f.Add(a+n+1);
            }
            CutCloth(strip,center,q,.142f,n,-2);
        }
    }

    void Armrest(float x,float z,bool premium,bool aisle,bool atWall)
    {
        float side=Mathf.Sign(x);
        if(atWall)x-=side*.012f;
        float w=premium ? .108f:.044f;
        Box(Steel,V(x,.046f,z-.125f),V(.035f,.267f,.088f),Quaternion.Euler(-10,0,0));
        Box(Dark,V(x,.175f,z+.011f),V(w,.043f,.398f));
        // A rolled leading edge and a narrow exposed carrier rail.
        Grid(a319n&&z<16?0x5c6b7a:a318&&z<16?0xa6acb4:original?0x5d4333:six?0x41474c:cl500?0x49515b:cl400?0x252e3e:cl300?0x594f4b:seven?0x455951:ng?0x586775:max8?(premium?0x643943:0x4e4952):0x3b5269,6,1,(u,v)=>V(x+(v-.5f)*w,.194f+.025f*Mathf.Sin(u*Mathf.PI),
            z+.012f+.201f*Mathf.Cos(u*Mathf.PI)),true);
        Box(Al,V(x,.156f,z+.022f),V(w*.83f,.012f,.312f));
        if(aisle)
        {
            Rod(Steel,V(x,.16f,z-.135f),V(x-side*(w*.5f+.004f),.16f,z-.135f),.03f,8);
            Box(0x203248,V(x,.033f,z+.032f),V(w*.78f,.23f,.275f));
        }
        if(!premium)return;
        Box(Navy,V(x,.018f,z+.027f),V(w*.94f,.25f,.328f));
        Box(Dark,V(x,.068f,z+.196f),V(.076f,.077f,.014f));
        Box(Al,V(x,.084f,z+.205f),V(.031f,.012f,.005f));
        Box(Rubber,V(x,.084f,z+.209f),V(.023f,.007f,.004f));
        for(int s=-1;s<=1;s+=2)Box(Al,V(x+s*.011f,.052f,z+.205f),V(.006f,.018f,.004f));
    }

    void CabinSeat(float x,float z,float w,bool premium)
    {
        bool eight=max8&&z<16,classic=ng&&z<16;
        int cloth=classic?(premium?0x20384c:0x31566d):eight?(premium?0x502638:0x35323c):0x203248;
        int shell=classic?0xcac9c1:eight?0xbdbbb7:0xc8d4da;
        int bolster=classic?(premium?0x345267:0x29485d):eight?(premium?0x643943:0x4e4952):0x324761;
        if(ceo&&z<16){
            cloth=premium?0x393945:0x324a67;
            shell=0xc9c7bf;
            bolster=premium?0x595461:0x283d56;
        }
        if(seven&&z<16){
            cloth=premium?0x30443e:0x44645f;
            shell=0xc9c9bc;
            bolster=premium?0x3a514a:0x38504b;
        }
        if(a318&&z<16){
            cloth=premium?0x1223652:A318Hide;
            shell=0xb3bac3;
            bolster=premium?0x344467:0x2e4160;
        }
        var lean=Quaternion.Euler(-8,0,0);
        Vector3 origin=V(x,.328f,z-.224f);
        Vector3 P(float u,float y,float d)=>origin+lean*V(u,y-.328f,-d);
        Box(Steel,V(x,-.291f,z-.038f),V(.054f,.37f,.125f),Quaternion.Euler(-12,0,0));
        Box(Steel,V(x,-.452f,z),V(.069f,.049f,.405f));
        bool customPadding=(a319n||six||vintage||er||this.classic&&!premium)&&z<16;
        if(a319n&&z<16)Neo19Slimline(x,z,w);
        else if(original&&z<16)OriginalSeat(x,z,w,premium);
        else if(six&&z<16)SixSeat(x,z,w,premium);
        else if(cl500&&z<16)FiveSeat(x,z,w,premium);
        else if(cl400&&z<16)FourSeat(x,z,w,premium);
        else if(cl300&&z<16)ClSeat(x,z,w,premium);
        else if(customPadding)ErLeather(x,z,w);
        else{
            WovenPad(cloth,V(x,-.057f,z),Quaternion.Euler(-90,0,0),w,.46f,.102f,.065f,.006f);
            WovenPad(cloth,origin,lean,w,.81f,.101f,.086f,.016f,.066f);
            WovenPad(a318&&z<16?cloth:classic?(seven?0x30443e:0x304657):eight?0x772e42:premium?0x735345:0x3b5269,P(0,.606f,-.081f),lean,w*.84f,.207f,.089f,.05f,.008f);
        }
        if(z>16)return;
        // Loose two-piece lap belt. Each webbing has a shallow crown and a
        // folded tail. Keep every vertex above the seat pan and between arms.
        float skew=.016f*Mathf.Sin(x*58.3f+z*8.78f);
        for(int s=-1;s<=1;s+=2){
            Vector3 Strap(float t,float edge){
                float arc=Mathf.Sin(t*Mathf.PI);
                return V(x+s*Mathf.Lerp(w*.466f,.044f,t)+skew*t+.011f*edge,
                    .002f+.012f*arc+.0012f*(1-edge*edge)-.018f*Mathf.Pow(1-t,6),
                    z+Mathf.Lerp(-.116f,(s>0?.077f:.058f)+skew,t)+arc*.023f*s+.024f*edge*s);
            }
            Grid(0x38465a,7,2,(u,v)=>Strap(u,v*2-1));
            for(int j=-1;j<=1;j+=2)
                Grid(0x667184,7,1,(u,v)=>Strap(u,j*(.81f+.055f*v))+V(0,.0007f,0));
            var buckle=Strap(1,0);
            var angle=Quaternion.Euler(0,s*38,0);
            Box(Al,buckle,V(.051f,.007f,.048f),angle);
            if(s<0){
                Box(0x677382,buckle+V(0,.006f,0),V(.045f,.006f,.042f),angle);
                Box(Al,buckle+V(.001f,.011f,.004f),V(.039f,.005f,.03f),angle);
            }else{
                Box(0x293848,buckle+V(.007f,.004f,.006f),V(.017f,.002f,.024f),angle);
            }
            // Seatback stitch channels and shaped lateral padding.
            if(customPadding)continue;
            Grid(bolster,5,6,(u,v)=>{
                float taper=1-.24f*v;
                return P(s*w*(.286f+.194f*u)*taper,.061f+.452f*v,
                    -.049f-.021f*Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI)-.01f*(1-u));
            },s<0);
            Grid(classic?0x95abba:eight?0xb98d71:0x617487,1,6,(u,v)=>P(s*w*(.285f+.007f*u)*(1-.24f*v),.061f+.452f*v,-.061f),s<0);
        }
        if(customPadding)return;
        // Sewn cover draped over the crown and onto the front of the pad.
        if(a318)A318Headrest(origin,lean,w,premium);
        else if(neo||premium||classic){
            Vector3 Cloth(float u,float v){
                float angle=Mathf.Min(1,v*1.85f)*Mathf.PI*.5f;
                float h=.669f+.052f*Mathf.Sin(angle)-.01f*u*u;
                float d=-.075f-.063f*Mathf.Cos(angle)+Mathf.Max(0,v-.54f)*.253f;
                return P(u*w*.322f,h,d);
            }
            int cover=classic?(premium?0xe5e0ce:0x446d81):eight?0xebe0cc:neo?0x447690:0x946c51;
            if(ceo)cover=premium?0xe7d9b7:0xe4e4dd;
            if(seven)cover=premium?0xeae4d6:0x66867c;
            Grid(cover,classic?5:8,classic?5:8,(u,v)=>Cloth(2*u-1,v));
            Grid(ceo?0xa48957:classic?0xbfa077:eight?0x772e42:neo?0x7ac4d9:0xd5b78c,8,1,(u,v)=>Cloth(2*u-1,.033f+.042f*v)+V(0,0,.001f));
        }

        // Outer shell, headrest, pouch and tray all share the recline pivot.
        Upholstery(premium?(eight||classic?bolster:0x3b5269):shell,P(0,.324f,.051f),lean,w*.977f,.69f,.024f,.059f,0,.046f);
        if(classic){
            // Ribbed handhold and a recessed safety placard, before tablet ledges.
            Box(0x586775,P(0,.608f,.067f),V(w*.72f,.039f,.013f),lean);
            Box(Al,P(0,.612f,.076f),V(w*.641f,.015f,.008f),lean);
            Box(0xe5e0ce,P(0,.553f,.065f),V(.151f,.042f,.005f),lean);
            for(int j=0;j<3;j++)
                Box(j==0?0xa72824:Marker,P(0,.562f-.009f*j,.068f),V(.132f-.015f*j,.003f,.002f),lean);
        }else if(eight){
            // Stowed device ledge, rubber insert and two recessed hinge pins.
            Box(Dark,P(0,.589f,.066f),V(w*.67f,.111f,.012f),lean);
            Box(bolster,P(0,.595f,.074f),V(w*.60f,.075f,.008f),lean);
            Box(Steel,P(0,.551f,.081f),V(w*.61f,.016f,.021f),lean);
            Box(Rubber,P(0,.558f,.091f),V(w*.48f,.009f,.006f),lean);
            for(int s=-1;s<=1;s+=2)Box(Al,P(w*.28f*s,.554f,.094f),V(.014f,.013f,.006f),lean);
        }else{
            Box(Dark,P(0,.596f,.066f),V(w*.61f,.025f,.011f),lean);
            Box(Steel,P(0,.599f,.073f),V(w*.52f,.011f,.007f),lean);
        }
        if(a318&&!premium)
        {
            // The movable mesh is shared by every eligible seatback.
            // Mounts are added in A318Cabin after checking the row behind.
            Box(0x374456,P(-.116f,.55f,.066f),V(.055f,.03f,.005f),lean);
            Box(Al,P(-.116f,.55f,.069f),V(.019f,.009f,.002f),lean);
            Box(Dark,P(-.116f,.55f,.071f),V(.016f,.006f,.002f),lean);
            Box(Reading,P(-.097f,.55f,.07f),V(.003f,.003f,.002f),lean);
        }
        else if(!premium)
        {
            // Recessed lip, stowed table, latch spindle and twin folding links.
            Upholstery(Steel,P(0,.342f,.065f),lean,w*.904f,.302f,.013f,.027f,0);
            Upholstery(classic?0xe5e0ce:0xe1e5e6,P(0,.34f,.076f),lean,w*.86f,.274f,.018f,.023f,0);
            Box(Dark,P(0,.493f,.082f),V(.071f,.046f,.017f),lean);
            Rod(Al,P(0,.494f,.09f),P(0,.494f,.102f),.016f,8);
            Box(Steel,P(0,.471f,.103f),V(.028f,.052f,.009f),lean);
            for(int side=-1;side<=1;side+=2)
            {
                float a=side*w*.411f;
                Box(Steel,P(a,.164f,.072f),V(.018f,.118f,.014f),lean);
                Box(shell,P(a,.217f,.086f),V(.029f,.031f,.014f),lean);
            }
        }
        else
        {
            // On the wider seats the table lives in the arm, leaving a tall
            // leather literature pouch and a folding foot bar below it.
            WovenPad(cloth,P(0,.305f,.082f),lean,w*.85f,.394f,.035f,.038f,0);
            for(int side=-1;side<=1;side+=2)
                Box(Steel,P(side*.164f,-.055f,.135f),V(.017f,.247f,.024f),Quaternion.Euler(18,0,0));
            Box(Dark,P(0,-.17f,.173f),V(.365f,.031f,.103f),lean);
        }
        float top=premium ? .461f:.124f;
        float depth=premium ? .11f:.084f;
        float half=w*.383f;
        Box(Dark,P(0,top-.06f,depth),V(half*2,.141f,.014f),lean);
        Box(White,P(-.033f,top-.025f,depth+.009f),V(.18f,.152f,.006f),lean);
        Box(eight?0x772e42:Aqua,P(-.033f,top+.039f,depth+.013f),V(.18f,.019f,.003f),lean);
        Box(0x3b5269,P(.088f,top-.013f,depth+.014f),V(.103f,.094f,.008f),lean);
        Box(cloth,P(0,top,depth+.019f),V(half*2,.018f,.012f),lean);
        // Camera-facing double-bias weave. Thin ribbons avoid cylindrical
        // mesh on every thread, and the opaque backing hides their reverse.
        for(int s=-1;s<=1;s+=2)for(int i=0;i<10;i++)
        {
            float a=(i/10f-.5f)*half*1.82f;
            Vector3 t=P(s*a,top-.007f,depth+.02f),b=P(s*(a+half*.16f),top-.121f,depth+.021f);
            var dx=V(.003f,0,0);
            Panel(0x3b5269,t-dx,t+dx,b+dx,b-dx);
        }
    }
}
