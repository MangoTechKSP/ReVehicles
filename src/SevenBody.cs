using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Port-side reference LN-TUF. Blanked frames interrupt the run forward of
    // the single overwing hatch. The starboard blanking is an approximation.
    internal static IEnumerable<float> SevenWindows()
    {
        for(int i=-18;i<=17;i++)
            if(i!=6)yield return SevenSeats.Exit+.508f*i;
    }

    internal float DoorHalf(int s,float z)=>(classic||shortBus)?.405f:(plainNg||er||vintage)?(s<0&&(z>0||clSeries)?.43f:.38f):.47f;
    internal float DoorUpper(int s,float z)
    {
        if(shortBus||classic)return AtHeight(s,z,Skin(s,z,-.25f).y+1.85f);
        if(!plainNg&&!er&&!vintage)return .85f;
        return AtHeight(s,z,Skin(s,z,-.25f).y+(s<0?1.83f:1.65f));
    }
    float AtHeight(int s,float z,float y)
    {
        var center=Skin(s,z,0);
        float height=Skin(s,z,Mathf.PI*.5f).y-center.y;
        return Mathf.Asin(Mathf.Clamp((y-center.y)/height,-1,1));
    }
    internal float OpeningHeight(int s,float z)=>Skin(s,z,DoorUpper(s,z)).y-Skin(s,z,-.25f).y;

    void SevenBarrel(int s)
    {
        float front=DoorStation(s<0?0:2);
        float start=RearDoor+DoorHalf(s,RearDoor),end=front-DoorHalf(s,front);
        Band(s,-21.06f+AftShift,RearDoor-DoorHalf(s,RearDoor),-.25f,.85f,SkinPaint);
        Band(s,front+DoorHalf(s,front),17.36f,-.25f,.85f,SkinPaint);
        foreach(float z in new[]{RearDoor,front}){
            float half=DoorHalf(s,z);
            Band(s,z-half,z+half,DoorUpper(s,z),.85f,SkinPaint);
        }
        Band(s,start,end,-.25f,.088f,SkinPaint);
        Band(s,start,end,.422f,.85f,SkinPaint);
        float cursor=start;
        foreach(float z in original?OriginalWindows():six?SixWindows():clSeries?ClWindows():SevenWindows()){
            if(z-.254f>cursor+.0001f)Band(s,cursor,z-.254f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,.097f);
            cursor=z+.254f;
        }
        Band(s,cursor,end,.088f,.422f,SkinPaint);
        if(original){
            EscapeHatch(s,OriginalSeats.Exit);
            OriginalBarrelDetail(s);
        }else if(six){
            EscapeHatch(s,SixSeats.Exit);
            SixBarrelDetail(s);
        }else if(cl400){
            EscapeHatch(s,FourSeats.ForwardExit);
            EscapeHatch(s,FourSeats.AftExit);
        }else if(cl500){
            EscapeHatch(s,FiveSeats.Exit);
            FiveBarrelDetail(s);
        }else EscapeHatch(s,SevenSeats.Exit);
        if(s>0){
            FreightAccess(original?12.52f:six?13.98f:cl500?13.54f:clSeries?12.52f:12.43f,.644f);
            FreightAccess(original?1.59f:six?1.08f:cl500?1.34f:cl400?-4.10f:clSeries?-1.05f:-1.06f,vintage?.61f:.70f);
        }
        Legend(original?"737-200":six?"737-600":cl500?"737-500":cl400?"737-400":cl300?"737-300":"737-700",Skin(s,original||six||cl500?14.22f:cl400?-6.78f:-3.41f,original||six||cl500?-.024f:.526f,.025f),.096f,Title,0,-s*90);
        RoofBlades(s,original||six||cl500?1.23f:cl400?-3.75f:-1.12f,original||six||cl500?8.89f:11.24f);
    }

    void SevenProbes(int s)
    {
        // Door-sill datum, Boeing 2-35. The mounting flange follows the
        // local loft even on the rapidly tapering radome shoulder.
        float sill=Skin(-1,SevenSeats.ForwardLeft,-.25f).y;
        Vector3 Mount(float z,float offset,float w,float h)
        {
            float angle=AtHeight(s,z,sill+offset);
            Vector3 Patch(float u,float v,float depth)=>Skin(s,z+w*v*Mathf.Cos(Tau*u),
                angle+h*v*Mathf.Sin(Tau*u),depth);
            Grid(Steel,32,3,(u,v)=>Patch(u,v,.008f),s<0);
            Grid(Al,32,1,(u,v)=>Patch(u,.84f+.16f*v,.011f),s<0);
            for(int i=0;i<6;i++){
                var pin=Patch(i/6f,.74f,.011f);
                Ball(Pin,pin,V(.004f,.004f,.004f),8);
            }
            return Skin(s,z,angle,.009f);
        }
        void Pitot(float height){
            var baseplate=Mount(19.49f,height,.095f,.063f);
            var elbow=baseplate+V(.138f*s,.007f,.107f);
            Ball(Al,baseplate,V(.034f,.022f,.061f),16);
            Rod(Steel,baseplate,elbow,.018f,14);
            Rod(Al,elbow-Vector3.forward*.038f,elbow+Vector3.forward*.046f,.017f,16);
            Rod(Steel,elbow+Vector3.forward*.046f,elbow+Vector3.forward*.168f,.011f,16);
            Rod(Dark,elbow+Vector3.forward*.168f,elbow+Vector3.forward*.169f,.0068f,12);
        }
        Pitot(.38f);
        if(s>0)Pitot(.08f);
        else{
            var tat=Mount(17.56f,.41f,.091f,.035f);
            var head=tat+V(-.114f,.003f,.035f);
            Rod(Steel,tat,head,.022f,14);
            Rod(Al,head-Vector3.forward*.037f,head+Vector3.forward*.074f,.018f,16);
            Rod(Dark,head+Vector3.forward*.074f,head+Vector3.forward*.075f,.013f,16);
        }
        var vane=Mount(19.49f,-.15f,.089f,.091f);
        var hub=vane+V(s*.052f,0,0);
        Rod(Guard,vane,hub,.042f,20);
        Rod(Al,hub,hub+V(s*.022f,0,0),.022f,16);
        foreach(int f in new[]{-1,1})
            Grid(Steel,8,8,(u,v)=>hub+V(s*(.018f+.115f*u),f*.006f*Mathf.Sin(v*Mathf.PI),.026f-.047f*u-(.117f-.046f*u)*v),f*s<0);
        for(int i=0;i<3;i++){
            var p=Skin(s,17.06f+.089f*i,-.064f,.008f);
            Ball(Steel,p,V(.011f,.014f,.013f),8);
        }
    }
}
