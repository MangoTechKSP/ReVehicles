using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Airbus A321 AC 2-7-0, Fig. 047. ACF has no forward Door 2.
    const float AcfThird=AcfSeats.ThirdDoor, AcfExitAft=AcfSeats.AftExit, AcfExitFront=AcfSeats.ForwardExit;
    internal static IEnumerable<float> AcfWindows(bool plug=false)
    {
        // Nonuniform blank bays separate the door plugs from the windows.
        for(int i=0;i<13;i++)yield return -13.274f+.534f*i;
        if(!plug)yield return AcfThird;
        for(int i=0;i<11;i++)yield return -4.628f+.534f*i;
        yield return AcfExitAft;
        yield return AcfExitFront;
        for(int i=0;i<23;i++)yield return 3.162f+.534f*i;
    }

    void AcfBarrel(int s)
    {
        float cursor=RearDoor+.47f,end=FrontDoor-.47f;
        Band(s,cursor,end,-.25f,.088f,SkinPaint);
        Band(s,cursor,end,.422f,.85f,SkinPaint);
        foreach(float z in AcfWindows(xlr)){
            if(z-.267f>cursor+.0001f)Band(s,cursor,z-.267f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,z==AcfThird?.075f:.098f);
            cursor=z+.267f;
        }
        Band(s,cursor,end,.088f,.422f,SkinPaint);
        foreach(float z in new[]{AcfThird,AcfExitAft,AcfExitFront}){
            bool mid=z==AcfThird;
            if(xlr&&mid){
                // In the 182-seat layout the third pair of doors is plugged.
                // A flush panel remains visible, with no lever or glazing.
                RoundedSeam(s,z,.216f,.413f,.439f,.073f,0xbac2ca);
                continue;
            }
            float a=mid?.216f:.244f,w=mid?.416f:.345f,h=mid?.445f:.315f;
            RoundedSeam(s,z,a,w,h,.079f,Steel);
            RoundedSeam(s,z,a,w-.021f,h-.011f,.071f,0xadb7bf);
            float angle=mid?.104f:.465f;
            var p=Skin(s,z,angle,.017f);
            var q=Quaternion.Euler(0,0,s*angle*Mathf.Rad2Deg);
            Box(Al,p,V(.017f,.119f,.223f),q);
            Box(0x354554,p+q*V(s*.009f,0,0),V(.006f,.067f,.176f),q);
            Rod(White,p+q*V(s*.017f,.012f,-.079f),p+q*V(s*.017f,.012f,.079f),.014f,10);
            if(mid){
                foreach(float at in new[]{-.131f,.384f})
                    Box(Al,Skin(s,z+.396f,at,.018f),V(.032f,.056f,.119f),Quaternion.Euler(0,0,s*at*Mathf.Rad2Deg));
                Legend(s<0?"3L":"3R",Skin(s,z-.263f,.107f,.026f),.046f,Title,0,-90*s);
            }
        }
        if(s>0){
            Hold(12.50f,.893f,.313f);
            Hold(-8.96f,.893f,.313f);
            Hold(-12.16f,.477f,.258f);
        }
    }
    void Hold(float z,float half,float height)
    {
        const float a=-.622f;
        RoundedSeam(1,z,a,half,height,.102f,Steel);
        RoundedSeam(1,z,a,half-.022f,height-.011f,.082f,0xaeb5bc);
        var angle=Quaternion.Euler(0,0,(a-.08f)*Mathf.Rad2Deg);
        var plate=Skin(1,z,a-.08f,.025f);
        Box(Al,plate,V(.018f,.183f,.297f),angle);
        Box(Guard,plate+angle*V(.012f,0,0),V(.008f,.072f,.201f),angle);
        Rod(White,plate+angle*V(.018f,0,-.084f),plate+angle*V(.018f,0,.084f),.015f,12);
        for(int n=-2;n<=2;n++){
            var pin=Skin(1,z+n*half*.346f,a+height,.017f);
            Rod(Al,pin-V(0,0,.065f),pin+V(0,0,.065f),.012f,8);
        }
    }
}
