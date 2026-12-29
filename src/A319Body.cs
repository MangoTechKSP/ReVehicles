using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Standard single escape hatch at FR47. Retain the glazed bay where
    // the optional higher-capacity forward hatch would be fitted.
    internal static IEnumerable<float> A319Windows()
    {
        for(int i=18;i>=0;i--)
            if(i!=14)yield return 6.58f-.534f*i;
        yield return A319Seats.Exit;
        yield return 8.23f;
        for(int i=0;i<11;i++)yield return 9.02f+i*.534f;
    }

    void ShortBarrel(int s)
    {
        float front=FrontDoor-DoorHalf(s,FrontDoor),aft=RearDoor+DoorHalf(s,RearDoor);
        Band(s,aft,front,-.25f,.088f,SkinPaint);
        Band(s,aft,front,.422f,.85f,SkinPaint);
        // The nose glazing starts at 16.49. Close the strip ahead of the
        // narrower doorway and the eyebrow between the door and crown.
        Band(s,FrontDoor+DoorHalf(s,FrontDoor),16.49f,-.25f,.85f,SkinPaint);
        foreach(float z in new[]{RearDoor,FrontDoor}){
            float half=DoorHalf(s,z);
            Band(s,z-half,z+half,DoorUpper(s,z),.85f,SkinPaint);
        }
        float cursor=aft;
        foreach(float z in a318?A318Windows():A319Windows()){
            if(z-.267f>cursor+.0001f)Band(s,cursor,z-.267f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,.098f);
            cursor=z+.267f;
        }
        Band(s,cursor,front,.088f,.422f,SkinPaint);
        float hatch=a318?A318Seats.Exit:A319Seats.Exit;
        void Escape(float hatchZ){
            RoundedSeam(s,hatchZ,.221f,.317f,.252f,.079f,Steel);
            RoundedSeam(s,hatchZ,.221f,.298f,.241f,.074f,0x8998a1);
            var q=Quaternion.Euler(0,0,s*25);
            var p=Skin(s,hatchZ,.425f,.016f);
            Box(Al,p,V(.014f,.088f,.208f),q);
            Box(Guard,p+q*V(s*.009f,0,0),V(.006f,.056f,.166f),q);
            Rod(Steel,p+q*V(.014f*s,0,-.06f),p+q*V(.014f*s,0,.06f),.01f,10);
            if(!a319n)return;
            for(int j=-1;j<=1;j+=2){
                var stop=Skin(s,hatchZ+j*.253f,.389f,.023f);
                Rod(Pin,stop,stop+V(s*.006f,0,0),.009f,10);
                for(int k=0;k<8;k++){
                    var rivet=Skin(s,hatchZ+j*.305f,.126f+.043f*k,.016f);
                    Rod(Al,rivet,rivet+V(s*.004f,0,0),.005f,7);
                }
            }
        }
        Escape(hatch);
        if(a319n)Escape(Neo19Seats.ForwardExit);
        if(s>0){
            if(a318){A318Cargo();return;}
            // Forward and aft compartment doors from the A319 AC sheets.
            foreach(float z in new[]{12.90f,.50f}){
                RoundedSeam(1,z,-.627f,.91f,.303f,.096f,Steel);
                RoundedSeam(1,z,-.627f,.889f,.293f,.089f,0x89949c);
                for(int i=-2;i<=2;i++){
                    var hinge=Skin(1,z+.351f*i,-.326f,.012f);
                    Rod(Al,hinge-V(0,0,.094f),hinge+V(0,0,.094f),.014f,10);
                }
                foreach(int side in new[]{-1,1}){
                    var well=Skin(1,z+side*.595f,-.773f,.028f);
                    var tilt=Quaternion.Euler(0,0,-44);
                    Box(Al,well,V(.016f,.135f,.227f),tilt);
                    Box(Guard,well+tilt*V(.01f,0,0),V(.009f,.099f,.189f),tilt);
                    Box(Steel,well+tilt*V(.018f,.012f,0),V(.012f,.036f,.16f),tilt);
                }
            }
            RoundedSeam(1,-2.45f,-.62f,.52f,.262f,.076f,Steel);
        }
    }

    internal void A319Hulls()
    {
        if(shortBus)CeoContactHulls();
    }
    void CeoContactHulls()
    {
        if(contactMeshes.Count!=0)return;
        for(int s=-1;s<=1;s+=2){
            if(a319n){
                ContactHull("Wing hull "+s,NeoStations.Length,12,(r,i)=>{
                    float t=.5f-.5f*Mathf.Cos(Tau*i/12);
                    return NeoFoil(s,NeoStations[r],t,i<6?1:-1)+Vector3.forward*NeoWing;
                });
                // Separate convex sections avoid a phantom triangular face
                // between the near-vertical blade and the outer wing.
                for(int section=0;section<4;section++){
                    int k=section;
                    ContactHull("Sharklet hull "+s+"."+k,5,8,(r,i)=>{
                        float u=Mathf.Lerp(k*.25f,k==3?.995f:(k+1)*.25f,r*.25f);
                        float t=i<4?.025f+.311f*i:.025f+.311f*(7-i);
                        return SharkletPoint(s,u,t,i<4?1:-1)+V((i<4?-1:1)*s*.01f,0,NeoWing);
                    });
                }
                Neo19CowlHull(s);
                continue;
            }
            ContactHull("Wing hull "+s,NeoStations.Length+1,12,(r,i)=>{
                float t=.5f-.5f*Mathf.Cos(Tau*i/12);
                int side=i<6?1:-1;
                var p=r==NeoStations.Length?CeoCap(s,1,t,side):NeoFoil(s,NeoStations[r],t,side);
                return p+V(0,0,NeoWing);
            });
            ContactHull("Fence hull "+s,4,4,(r,i)=>{
                float u=r==0?0:r==1?4f/13:r==2?7f/13:1;
                var p=FencePoint(s,u,i==0||i==3?.01f:.99f,0);
                return p+V(i<2?.024f:-.024f,0,NeoWing);
            });
            if(classic)IaeHull(s);
            else{
                float[] z={-4.062f,-2.521f,-1.31f,-.426f,.516f,.821f};
                float[] rad={.341f,.865f,1.033f,1.059f,1.027f,.943f};
                float[] low={0,0,.073f,.11f,.059f,.014f};
                var axis=V(s*5.75f,CeoAxis,8.95f+NeoWing);
                ContactHull("Cowl hull "+s,z.Length,20,(r,i)=>
                    axis+CeoRing(Tau*i/20,z[r],rad[r],low[r],r==5?.099f:r==4?.055f:0));
            }
            if(a318)continue;
            ContactHull("Tailplane hull "+s,2,4,(r,i)=>{
                bool front=i==0||i==3;
                float y=(r==0?.886f:1.527f)+(i<2?1:-1)*(r==0?.154f:.047f);
                return V(s*(r==0?.38f:6.225f),y,NeoAft+(r==0?(front?-10.353f:-14.652f):(front?-14.01f:-15.799f)));
            });
        }
        if(a318||a319n){A318TailHulls();return;}
        ContactHull("Fin hull",2,4,(r,i)=>{
            bool front=i==0||i==3;
            return V((i<2?-1:1)*(r==0?.23f:.046f),r==0?1.566f:classic?8.076f:7.931f,
                NeoAft+(r==0?(front?-7.69f:-16.31f):(front?-13.457f:-16.139f)));
        });
    }
}
