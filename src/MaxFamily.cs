using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal readonly bool max8;
    float AftShift=>original?JetModel.OriginalTailShift:six?JetModel.SixTailShift:cl500?JetModel.FiveTailShift:cl400?JetModel.FourTailShift:cl300?JetModel.ClTailShift:seven?JetModel.SevenTailShift:shortBoeing?2.65f:0;
    float WingShift=>original?7.61f:six?JetModel.SixWingShift:cl500?7.87f:cl400?4.69f:cl300?JetModel.ClWingShift:er?JetModel.ErWingShift:seven?JetModel.SevenWingShift:shortBoeing?3.27f:1.73f;
    float MaxMainZ=>JetModel.MainStation(type);
    float MaxNoseZ=>JetModel.NoseStation(type);
    Transform StationGroup(string name,float shift)
    {
        if(shift==0)return root;
        var station=new GameObject(name).transform;
        station.SetParent(root,false);
        station.localPosition=Vector3.forward*shift;
        return station;
    }

    // D6-38A004 Rev K, 2-10 and 2-26. Reference distances convert from
    // metres aft of the nose to local coordinates. D6-58325-7 Fig. 2.2.6
    // gives the same length and axle stations for the -800W. Preserve the nose loft
    // and tail profile, shortening only the constant-section pressure barrel.
    static float[,] MaxSections(float aftShift)
    {
        if(aftShift==0)return referenceLoft;
        var table=(float[,])referenceLoft.Clone();
        for(int i=0;i<table.GetLength(0)&&table[i,0]<0;i++)table[i,0]+=aftShift;
        return table;
    }

    // The -800 and standard -8 share a pressure barrel and window fit. A blank bay ahead of the
    // wing and both exit windows are part of the skin, not painted stripes.
    IEnumerable<float> MaxEightWindows()
    {
        for(int i=24;i>=0;i--)yield return 2.607f-.508f*i;
        yield return MaxEightSeats.AftExit;
        yield return MaxEightSeats.ForwardExit;
        for(int i=0;i<20;i++)if(i!=3)yield return 5.128f+.508f*i;
    }
    void EightBarrel(int s)
    {
        float front=DoorStation(s<0?0:2);
        float start=RearDoor+.47f,end=front-.47f;
        Band(s,-21.06f+AftShift,RearDoor-.47f,-.25f,.85f,SkinPaint);
        Band(s,front+.47f,17.36f,-.25f,.85f,SkinPaint);
        Band(s,start,end,-.25f,.088f,SkinPaint);
        Band(s,start,end,.422f,.85f,SkinPaint);
        float cursor=start;
        foreach(float z in MaxEightWindows()){
            if(z-.254f>cursor+.0001f)Band(s,cursor,z-.254f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,.097f);
            cursor=z+.254f;
        }
        Band(s,cursor,end,.088f,.422f,SkinPaint);
        // The -800 and standard MAX 8 do not have the aft mid-cabin exit of the 8-200.
        foreach(float z in new[]{MaxEightSeats.ForwardExit,MaxEightSeats.AftExit}){
            EscapeHatch(s,z);
        }
        if(s>0){
            FreightAccess(12.53f,.644f);
            FreightAccess(-6.91f,.70f);
        }
        var badge=Skin(s,-8.45f,.526f,.02f);
        Legend(ng?"737-800":"737-8",badge,.096f,Title,0,-s*90);
        // Two roof aerials with filleted mounting feet.
        RoofBlades(s,-6.17f,9.1f);
    }
    void EscapeHatch(int s,float z)
    {
        RoundedSeam(s,z,.222f,.319f,.278f,.073f,Steel);
        var p=Skin(s,z,.432f,.018f);
        var angle=Quaternion.Euler(0,0,25*s);
        Box(Al,p,V(.012f,.086f,.219f),angle);
        Box(Guard,p+angle*V(.007f*s,0,0),V(.006f,.041f,.152f),angle);
        Rod(Al,p+angle*V(.014f*s,0,-.055f),p+angle*V(.014f*s,0,.055f),.009f,8);
        RoundedSeam(s,z,.225f,.302f,.265f,.075f,0x8d9da5);
    }
    void RoofBlades(int s,float aft,float fwd)
    {
        if(s<0)foreach(float z in new[]{aft,fwd}){
            Ball(White,V(0,1.94f,z),V(.057f,.018f,.168f),16);
            for(int side=-1;side<=1;side+=2){
                Vector3 P(float f,float t)=>V(side*(.021f-.015f*f),1.949f+.203f*f,z-.093f*f+(.107f-.064f*f)*t);
                Panel(White,P(0,-1),P(1,-1),P(1,1),P(0,1),true);
            }
        }
    }
    void FreightAccess(float z,float half)
    {
        RoundedSeam(1,z,-.595f,half,.293f,.091f,Steel);
        RoundedSeam(1,z,-.595f,half-.022f,.281f,.082f,0xa5afb6);
        var q=Quaternion.Euler(0,0,-39);
        var p=Skin(1,z,-.684f,.02f);
        Box(Al,p,V(.019f,.136f,.29f),q);
        Box(Guard,p+q*V(.011f,0,0),V(.008f,.084f,.217f),q);
        Box(Steel,p+q*V(.018f,.012f,0),V(.009f,.041f,.179f),q);
        for(int j=-2;j<=2;j++){
            var pin=Skin(1,z+j*half*.368f,-.306f,.014f);
            Rod(Pin,pin-V(0,0,.047f),pin+V(0,0,.047f),.009f,8);
        }
    }
}
