using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Lower contour from the -900ER side elevation, D6-58325-7, 2-16.
    // Keep the window belt, floor sill and shoulder fixed. Apply the same
    // displacement to the belly panels, collision samples and distant shell.
    static float ErRise(float z,float angle)
    {
        float f=Mathf.Clamp01((-Mathf.Sin(angle)-.248f)/.752f);
        if(f<=0)return 0;
        float u=-z;
        float rise;
        if(u<12){
            float t=(u-6.8f)/5.2f;
            rise=t*t*(.997f-.467f*t);
        }else if(u<14)rise=Mathf.Lerp(.53f,.785f,(u-12)*.5f);
        else if(u<16)rise=Mathf.Lerp(.785f,.683f,(u-14)*.5f);
        else if(u<18)rise=Mathf.Lerp(.683f,.443f,(u-16)*.5f);
        else if(u<20)rise=Mathf.Lerp(.443f,.067f,(u-18)*.5f);
        else rise=Mathf.Lerp(.067f,0,(u-20)/1.06f);
        return rise*f*f*(3-2*f);
    }

    // Breaks at the mid exit and the paired overwing hatches. The two
    // frame runs around a door need not be on a common pitch grid.
    internal static IEnumerable<float> ErWindows()
    {
        for(int i=12;i>=0;i--)yield return ErSeats.MidExit-.72f-i*.508f;
        yield return ErSeats.MidExit;
        for(int i=11;i>=0;i--)yield return ErSeats.AftExit-.78f-i*.508f;
        yield return ErSeats.AftExit;
        yield return ErSeats.ForwardExit;
        for(int i=0;i<23;i++)if(i!=4)yield return ErSeats.ForwardExit+.78f+i*.508f;
    }
    void ErBarrel(int s)
    {
        float front=DoorStation(s<0?0:2);
        float start=RearDoor+DoorHalf(s,RearDoor),end=front-DoorHalf(s,front);
        Band(s,-21.06f,RearDoor-DoorHalf(s,RearDoor),-.25f,.85f,SkinPaint);
        Band(s,front+DoorHalf(s,front),17.36f,-.25f,.85f,SkinPaint);
        foreach(float z in new[]{RearDoor,front}){
            float half=DoorHalf(s,z);
            Band(s,z-half,z+half,DoorUpper(s,z),.85f,SkinPaint);
        }
        Band(s,start,end,-.25f,.088f,SkinPaint);
        Band(s,start,end,.422f,.85f,SkinPaint);
        float cursor=start;
        foreach(float z in ErWindows()){
            if(z-.254f>cursor+.0001f)Band(s,cursor,z-.254f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,.097f);
            cursor=z+.254f;
        }
        Band(s,cursor,end,.088f,.422f,SkinPaint);
        EscapeHatch(s,ErSeats.ForwardExit);
        EscapeHatch(s,ErSeats.AftExit);
        const float mid=ErSeats.MidExit;
        RoundedSeam(s,mid,.158f,.371f,.394f,.086f,Steel);
        RoundedSeam(s,mid,.158f,.352f,.385f,.078f,Al);
        var handle=Skin(s,mid,.052f,.018f);
        Box(Steel,handle,V(.011f,.107f,.202f));
        Box(Al,handle+V(.008f*s,0,0),V(.01f,.086f,.183f));
        Rod(Guard,handle+V(s*.016f,0,-.069f),handle+V(s*.016f,0,.066f),.013f);
        for(int j=-1;j<=1;j+=2){
            var p=Skin(s,mid+.318f*j,.076f,.011f);
            Ball(Al,p,V(.008f,.016f,.015f),10);
        }
        if(s>0){
            FreightAccess(12.49f,.644f);
            FreightAccess(-9.75f,.70f);
        }
        Legend("737-900ER",Skin(s,-10.56f,.526f,.025f),.094f,Title,0,-s*90);
        RoofBlades(s,-8.04f,9.64f);
    }

    internal void ErHulls()
    {
        if(!er||contactMeshes.Count!=0)return;
        NgHulls();
        void Body(string name,params float[] z)
        {
            ContactHull("ER "+name,z.Length,20,(r,i)=>Skin(1,z[r],Tau*i/20));
        }
        Body("cone",-21.06f,-20,-19,-18,-17,-16);
        Body("tail",-16,-15.58f,-15,-14,-13,-12);
        Body("aft hold",-12,-11,-10,-9,-8,-6.8f);
        Body("barrel",-6.8f,15);
        Body("flight deck",15,16.6f,17.5f,18.2f,18.95f,19.52f);
        Body("radome",19.52f,19.78f,20.3f,20.55f,20.92f,21.059f);
    }
}
