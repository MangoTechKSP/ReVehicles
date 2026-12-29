using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    // AC A318 July 2026, sections 2-4-1 and 2-7-0. Glazing is interrupted
    // by the wider frame at the single Type III escape hatch.
    internal static IEnumerable<float> A318Windows()
    {
        for(int i=15;i>=0;i--)yield return 7.37f-i*.534f;
        yield return A318Seats.Exit;
        yield return 9.02f;
        for(int i=0;i<10;i++)yield return 9.81f+i*.534f;
    }

    // The two small baggage doors have different sill heights. The aft
    // station uses the detailed section A-A rather than the overview arrow.
    void A318Cargo()
    {
        foreach(bool front in new[]{true,false}){
            float z=front?13.17f:1.10f;
            float top=front?-.249f:-.265f;
            float low=front?-.948f:-.957f;
            float middle=(top+low)*.5f,extent=(top-low)*.5f;
            RoundedSeam(1,z,middle,.665f,extent,.088f,Guard);
            RoundedSeam(1,z,middle,.641f,extent-.012f,.077f,Al);
            for(int i=-2;i<=2;i++){
                var p=Skin(1,z+.229f*i,top,.024f);
                Rod(Steel,p-Vector3.forward*.091f,p+Vector3.forward*.091f,.012f,12);
                Rod(Pin,p-Vector3.forward*.046f,p+Vector3.forward*.046f,.014f,12);
                for(int k=-1;k<=1;k+=2){
                    var b=p+V(0,0,.069f*k);
                    Rod(Al,b,b+V(.003f,.028f,0),.008f,8);
                }
            }
            foreach(int end in new[]{-1,1}){
                float a=low+.178f;
                var r=Quaternion.Euler(0,0,a*Mathf.Rad2Deg);
                var p=Skin(1,z+end*.414f,a,.017f);
                Box(Al,p,V(.012f,.151f,.214f),r);
                Box(Guard,p+r*V(.007f,0,0),V(.005f,.134f,.194f),r);
                Box(Steel,p+r*V(.012f,-.004f,0),V(.009f,.052f,.172f),r);
                Rod(Al,p+r*V(.018f,-.004f,-.071f),p+r*V(.018f,-.004f,.071f),.009f,10);
                for(int j=0;j<11;j++){
                    float t=Mathf.Lerp(low+.044f,top-.048f,j*.1f);
                    var b=Skin(1,z+.61f*end,t,.012f);
                    Rod(Pin,b,b+V(Mathf.Cos(t),Mathf.Sin(t),0)*.004f,.004f,6);
                }
            }
            var access=Skin(1,z,low+.182f,.015f);
            var tilt=Quaternion.Euler(0,0,(low+.182f)*Mathf.Rad2Deg);
            Box(Guard,access,V(.016f,.083f,.165f),tilt);
            Box(Al,access+tilt*V(.009f,0,0),V(.01f,.068f,.151f),tilt);
            Box(0xb43123,access+tilt*V(.015f,.009f,0),V(.003f,.015f,.111f),tilt);
        }
    }

    // Rolled outer skin and recessed stiffening ribs on the main leg.
    // The fittings move with the upper barrel, clear of the sliding piston.
    void A318LegDoor(int s,Vector3 p)
    {
        Vector3 SkinAt(float u,float v,float inset=0){
            float edge=2*u-1;
            // Design in the stowed position, then unwind the trunnion
            // rotation. The lower edge meets the keel door at the uplock.
            float station=edge*.476f;
            float dx=Mathf.Lerp(.299f,-1.402f,v);
            float dy=-.259f-.567f*v-.014f*(1-edge*edge);
            float side=dx*.14349262f-dy*.98965139f;
            float y=dx*.98965139f+dy*.14349262f;
            return p+V(s*(side-inset),y,station);
        }
        Grid(0xbec9cf,16,18,(u,v)=>SkinAt(u,v),s<0);
        Grid(0x7c888e,16,18,(u,v)=>SkinAt(u,v,.017f),s>0);
        foreach(int j in new[]{0,1}){
            Grid(Al,18,1,(u,v)=>SkinAt(j,u,.017f*v),(s<0)^(j==1));
            Grid(Steel,16,1,(u,v)=>SkinAt(u,j,.017f*v),(s>0)^(j==1));
            float a=j==0?.046f:.954f;
            Grid(StrutPaint,18,1,(u,v)=>SkinAt(a+.019f*v,u,.023f),s<0);
            for(int i=0;i<13;i++){
                var b=SkinAt(a,.06f+i*.073f);
                Rod(Pin,b,b+V(s*.004f,0,0),.006f,8);
            }
        }
        foreach(float v in new[]{.159f,.467f,.838f}){
            for(int j=-1;j<=1;j+=2){
                var q=SkinAt(.5f+.384f*j,v,.031f);
                var foot=p+V(s*.131f,q.y-p.y,.058f*j);
                Rod(StrutPaint,foot,q,.017f,12);
                Rod(Al,q-V(0,.016f,0),q+V(0,.016f,0),.024f,10);
                Rod(Pin,q,foot+V(0,.09f,.006f*j),.009f,8);
            }
            Grid(Al,14,5,(u,t)=>SkinAt(.055f+.89f*u,v+(t-.5f)*.048f,.018f+.025f*Mathf.Sin(t*Mathf.PI)),s>0);
        }
        Grid(Pin,14,1,(u,v)=>SkinAt(u,.506f+.004f*v,-.002f),s<0);
        var hatch=SkinAt(.56f,.338f);
        Rod(Steel,hatch,hatch+V(s*.005f,0,0),.052f,28);
        Rod(Al,hatch+V(s*.005f,0,0),hatch+V(s*.009f,0,0),.048f,28);
        Rod(Guard,hatch+V(s*.009f,0,0),hatch+V(s*.011f,0,0),.012f,12);
        var a0=p+V(-s*.169f,-.22f,-.079f);
        var a1=p+V(-s*.172f,-1.201f,-.083f);
        for(int i=0;i<2;i++){
            var dz=Vector3.back*(.027f*i);
            Hose(Hydraulic,a0+dz,a0+dz+V(-s*.092f,-.32f,.083f),a1+dz+V(-s*.09f,.176f,-.083f),a1+dz,.009f);
            Rod(Al,a1+dz,a1+dz-Vector3.up*.051f,.014f,8);
        }
    }
}
