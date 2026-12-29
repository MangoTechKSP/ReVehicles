using UnityEngine;

internal sealed partial class Jet
{
    // Short-haul refit with twin escape paths, dark leather, off-white
    // backs and fixed shelves. The service and seating runs live in ClCabin.
    const int FourLeather=0x11d293b, FourInset=0x1354659;
    void FourSeat(float x,float z,float w,bool first)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float h,float y,float d)=>V(x,.328f,z-.224f)+q*V(h,y-.328f,d);
        Upholstery(FourLeather,V(x,-.059f,z),Quaternion.Euler(-90,0,0),w,.464f,.102f,.064f,.009f);
        Upholstery(FourLeather,P(0,.26f,0),q,w,.66f,.091f,.055f,.006f,.027f);
        float seed=x*7.17f+z*5.05f;
        // Compress the padded centre at two horizontal seams. Creases
        // gather towards the stitching and relax over the centre of the pad.
        Vector3 Pad(float u,float v){
            float t=2*u-1,a=Mathf.Abs(t),line=Mathf.Sin(3*Mathf.PI*v);
            float stitch=.011f*Mathf.Exp(-26*line*line);
            float wrinkle=.004f*a*a*Mathf.Sin(seed+24*v+5*t)*Mathf.Sin(v*Mathf.PI);
            return P(w*.362f*t,.012f+.525f*v,.067f+.015f*line*line*(1-t*t)-stitch+wrinkle);
        }
        Grid(first?FourLeather:FourInset,9,18,Pad);
        for(int k=1;k<=2;k++)
            Grid(0x596474,9,1,(u,v)=>Pad(u,k/3f+(v-.5f)*.0034f)+q*V(0,0,.0014f));
        for(int s=-1;s<=1;s+=2){
            Upholstery(FourLeather,P(w*.405f*s,.263f,.051f),q,w*.177f,.546f,.101f,.033f,.009f,.074f);
            if(first){
                Upholstery(FourLeather,P(s*.208f,.552f,.084f),q*Quaternion.Euler(0,-s*22,0),.117f,.247f,.094f,.034f,.005f);
                Box(0xd5d1c6,V(x+s*.283f,.079f,z+.024f),V(.035f,.19f,.311f));
            }
        }
        ErHeadrest(P(0,.616f,.008f),q,w*.968f,seed);
        Upholstery(0xc8c9c3,P(0,.259f,-.046f),q,w*.951f,.536f,.026f,.027f,0);
        // Spring-loaded lower pocket. The top rail clears the table hinge.
        Upholstery(0x2d3a4b,P(0,.045f,-.073f),q,w*.882f,.174f,.054f,.026f,0);
        Box(0xeae3d1,P(.046f,.125f,-.095f),V(.213f,.082f,.009f),q);
        Box(0x904239,P(.046f,.149f,-.101f),V(.196f,.019f,.004f),q);
        for(int j=0;j<2;j++)Box(0x486581,P(.062f,.131f-j*.009f,-.101f),V(.156f,.004f,.004f),q);
        Box(0x435269,P(0,.112f,-.104f),V(w*.896f,.021f,.012f),q);
        for(int k=-4;k<=4;k++)Box(0x546274,P(k*.092f*w,.04f,-.101f),V(.004f,.12f,.003f),q);
    }

    void FourEntry()
    {
        // The -400 has a second catering unit just aft of R1 and an
        // enlarged coat closet aft of L1. Avoid the foremost window bay.
        Galley(-1,FourSeats.FrontGalley,1);
        Box(ClIvory,V(-.97f,.231f,14.83f),V(1.155f,1.422f,.36f));
        Box(ClIvory,V(-.76f,1.173f,14.83f),V(.735f,.462f,.36f));
        Box(0x334558,V(-.383f,.664f,14.83f),V(.021f,1.408f,.335f));
        Box(ClIvory,V(-.364f,.664f,14.83f),V(.018f,1.393f,.314f));
        Box(Al,V(-.348f,.483f,14.766f),V(.021f,.186f,.055f));
        Box(0x38506b,V(-.964f,.558f,14.641f),V(1.135f,.058f,.015f));
        Box(0x38506b,V(-.769f,1.022f,14.641f),V(.55f,.107f,.016f));
        Legend("FIRST",V(-.769f,1.022f,14.63f),.054f,ClIvory);
        // A recessed call panel on the galley side facing the entry aisle.
        Box(Marker,V(.841f,1.374f,15.119f),V(.614f,.122f,.28f));
        for(int i=0;i<5;i++)
            Box(i==0?Annun:ClIvory,V(.621f+i*.11f,1.372f,15.266f),V(.078f,.042f,.017f));
        Legend("CABIN",V(.84f,1.414f,15.263f),.023f,ClIvory,0,180);
        // Two flush photoluminescent paths lead to the overwing handles.
        foreach(float z in new[]{FourSeats.ForwardExit,FourSeats.AftExit}){
            for(int s=-1;s<=1;s+=2){
                Box(0xc8c7a1,V(.941f*s,-.474f,z),V(1.343f,.006f,.018f));
                for(int j=-1;j<=1;j+=2)
                    Box(0xc8c7a1,V(1.567f*s,-.473f,z+j*.027f),V(.103f,.006f,.012f),Quaternion.Euler(0,32*s*j,0));
            }
        }
    }

    void FourSigns()
    {
        ExitSign(1,FourSeats.FrontPartition);
        foreach(float z in new[]{FourSeats.FrontPartition,FourSeats.ForwardExit,FourSeats.AftExit,FourSeats.RearPartition})
            Box(Tray,V(0,1.646f,z),V(.326f,.119f,.033f));
        foreach(float z in new[]{FourSeats.ForwardExit,FourSeats.AftExit}){
            ExitSign(1,z);
            Box(0xfff4cd,V(0,1.529f,z+.026f),V(.394f,.109f,.008f));
            Legend("EXIT",V(0,1.529f,z+.031f),.066f,0xa72824,0,180);
            for(int s=-1;s<=1;s+=2){
                Box(0xa72824,V(s*.15f,1.529f,z+.031f),V(.045f,.009f,.003f));
                for(int k=-1;k<=1;k+=2)
                    Box(0xa72824,V(s*.164f,1.529f+.009f*k,z+.031f),V(.028f,.009f,.003f),Quaternion.Euler(0,0,-42*s*k));
            }
        }
    }

    // Pale blue stepped enamel on a warm ivory shelf, with an original
    // low skyline motif. Sample the actual door facets, including their rake.
    void FourBinTrim(int side,float z,float length,System.Func<float,float,Vector3> surface)
    {
        Vector3 Trim(float t,float v){
            float a=Mathf.Floor(t*8)/8;
            return Vector3.Lerp(surface(a,v),surface(a+.125f,v),8*(t-a))-V(side*.002f,0,0);
        }
        Grid(0xaecad2,1,1,(u,v)=>Trim(.5f+.125f*u,v),side<0);
        Grid(0x87b4c4,1,1,(u,v)=>Trim(.625f+.125f*u,v),side<0);
        Grid(0x6298ad,1,1,(u,v)=>Trim(.75f+.071f*u,v),side<0);
        Grid(0xc6d5d6,1,16,(u,v)=>{
            float ridge=.039f+.048f*Mathf.Abs(Mathf.Sin(v*10+z))+.025f*Mathf.Sin(27*v+z);
            return Trim(.5f-ridge*(1-u),v);
        },side<0);
        for(int j=-1;j<=1;j+=2){
            var p=Trim(.81f,.5f+j*(.5f-.046f/length));
            Rod(Steel,p,p-V(side*.006f,0,0),.007f,8);
        }
    }
}
