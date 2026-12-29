using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // A321 before Cabin Flex. The two free cross-aisles have their own
    // small exit panes. There are no overwing hatches in this configuration.
    internal static IEnumerable<float> ClassicWindows()
    {
        for(int j=17;j>=0;j--)yield return -4.778f-j*.534f;
        yield return ClassicSeats.AftExit;
        for(int j=0;j<18;j++)yield return -2.92f+j*.534f;
        yield return ClassicSeats.ForwardExit;
        for(int j=0;j<14;j++)yield return 8.04f+j*.534f;
    }

    void ClassicBarrel(int side)
    {
        float start=RearDoor+DoorHalf(side,RearDoor),end=FrontDoor-DoorHalf(side,FrontDoor);
        Band(side,start,end,-.25f,.088f,SkinPaint);
        Band(side,start,end,.422f,.85f,SkinPaint);
        Band(side,FrontDoor+DoorHalf(side,FrontDoor),16.49f,-.25f,.85f,SkinPaint);
        foreach(float z in new[]{FrontDoor,RearDoor}){
            float half=DoorHalf(side,z);
            Band(side,z-half,z+half,DoorUpper(side,z),.85f,SkinPaint);
        }
        float cursor=start;
        foreach(float z in ClassicWindows()){
            if(z-.267f>cursor+.0001f)Band(side,cursor,z-.267f,.088f,.422f,SkinPaint);
            bool exit=z==ClassicSeats.ForwardExit||z==ClassicSeats.AftExit;
            Window(side,z,.255f,exit?.096f:.132f,exit?.073f:.098f,true);
            cursor=z+.267f;
        }
        Band(side,cursor,end,.088f,.422f,SkinPaint);
        ClassicHatch(side,ClassicSeats.ForwardExit,2);
        ClassicHatch(side,ClassicSeats.AftExit,3);
        if(side>0){
            Hold(12.90f,.893f,.313f);
            Hold(-8.56f,.893f,.313f);
            Hold(-12.16f,.477f,.258f);
        }
    }
    void ClassicHatch(int side,float z,int number)
    {
        float top=AtHeight(side,z,Skin(side,z,-.24f).y+1.52f);
        float mid=(top-.24f)*.5f,h=(top+.24f)*.5f;
        RoundedSeam(side,z,mid,.394f,h,.062f,Steel);
        RoundedSeam(side,z,mid,.377f,h-.009f,.054f,Al);
        // Handle, protective lip, hinge straps and the external rescue arrow.
        Vector3 Patch(float angle,float station,float depth)=>Skin(side,z+station,angle,depth);
        var q=Quaternion.Euler(0,0,side*4.2f);
        var grip=Patch(.073f,-.063f,.019f);
        Box(Al,grip,V(.013f,.109f,.221f),q);
        Box(Guard,grip+q*V(.008f*side,0,0),V(.008f,.065f,.174f),q);
        Rod(StrutPaint,grip+q*V(.015f*side,.006f,-.078f),grip+q*V(.015f*side,.006f,.077f),.013f);
        const int rescue=0xac3a31;
        Vector3 Arc(float a)=>Patch(.073f+.065f*Mathf.Sin(a),-.063f+.138f*Mathf.Cos(a),.029f);
        for(int k=0;k<12;k++)Rod(rescue,Arc(.132f*k),Arc(.132f*(k+1)),.0042f,6);
        for(int j=-1;j<=1;j+=2)Rod(rescue,Arc(1.584f),Arc(1.584f)+q*V(0,j*.016f,.029f),.004f,6);
        foreach(float y in new[]{-.12f,.389f}){
            var hinge=Patch(y,.389f,.022f);
            var rot=Quaternion.Euler(0,0,side*y*Mathf.Rad2Deg);
            Box(Al,hinge,V(.024f,.047f,.132f),rot);
            Rod(Pin,hinge+rot*V(side*.012f,-.035f,0),hinge+rot*V(side*.012f,.035f,0),.012f);
        }
        Legend(number+(side<0?"L":"R"),Patch(.074f,.204f,.021f),.045f,Title,0,-90*side);
        Legend("EXIT",Patch(.421f,0,.024f),.043f,rescue,0,-90*side);
    }
    internal void ClassicHulls()
    {
        if(classic)CeoFuselageHulls();
    }
}
