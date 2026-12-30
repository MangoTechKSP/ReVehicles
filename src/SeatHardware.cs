using UnityEngine;

internal sealed partial class Jet
{
    // Seat coordinates are local to the flight deck. Positive lateral
    // distances always point away from the centre pedestal. The seat is
    // shown locked in its flying position, with the cushion at y=-.096.
    void PilotPlinth(float x,int s,bool bus)
    {
        const float z=17.397f;
        Vector3 P(float u,float h,float d)=>V(x+s*u,h,z+d);
        int frame=bus?BusFrame:Slate,trim=bus?BusTrim:Steel;
        float gauge=bus?.147f:.145f;
        for(int j=-1;j<=1;j+=2){
            float r=gauge*j;
            PilotTrack(x,s,r,bus);
            // Two captive roller trucks per track, tied by a bridge.
            for(int k=-1;k<=1;k+=2){
                float d=.126f*k;
                Box(frame,P(r,-.430f,d),V(.059f,.05f,.087f));
                Rod(Guard,P(r-.031f,-.431f,d),P(r+.031f,-.431f,d),.017f,10);
                Rod(Al,P(r-.033f,-.431f,d),P(r+.033f,-.431f,d),.009f,6);
            }
            Box(trim,P(r,-.397f,0),V(.049f,.022f,.362f));
            Box(frame,P(0,-.382f,.129f*j),V(.334f,.023f,.056f));
        }
        if(bus){
            // Enclosed electric lift with overlapping guides, a bellows
            // skirt and a removable rear power-unit access panel.
            Box(BusFrame,P(0,-.312f,0),V(.357f,.136f,.355f));
            Box(BusTrim,P(0,-.239f,0),V(.327f,.06f,.337f));
            Box(Guard,P(0,-.19f,0),V(.309f,.08f,.32f));
            for(int i=0;i<4;i++)
                Box(Bakelite,P(0,-.21f+.016f*i,0),V(.324f,.009f,.337f));
            Box(BusBlue,P(0,-.148f,0),V(.385f,.041f,.393f));
            Box(Guard,P(0,-.312f,-.179f),V(.292f,.108f,.008f));
            Box(BusBlue,P(0,-.312f,-.184f),V(.282f,.098f,.005f));
            for(int j=-1;j<=1;j+=2){
                for(int k=-1;k<=1;k+=2){
                    float h=-.312f+.037f*k;
                    Rod(Al,P(.126f*j,h,-.186f),P(.126f*j,h,-.189f),.0046f,8);
                }
                Box(BusTrim,P(.151f*j,-.305f,-.027f),V(.023f,.223f,.042f));
            }
            for(int i=0;i<5;i++)
                Box(Guard,P(.066f,-.334f+.011f*i,-.187f),V(.071f,.004f,.003f));
            Box(Guard,P(-.057f,-.31f,-.188f),V(.116f,.044f,.004f));
            Legend("POWER",P(-.057f,-.309f,-.191f),.014f,Letter);
            // Outboard control pod. Recessed rockers are set between
            // raised guards, with a separate mechanical override below.
            Box(BusFrame,P(.199f,-.18f,.051f),V(.057f,.082f,.217f));
            for(int j=-1;j<=1;j+=2){
                float d=.054f*j+.051f;
                Box(Bakelite,P(.229f,-.177f,d),V(.008f,.049f,.066f));
                Box(BusLight,P(.236f,-.177f,d),V(.012f,.03f,.049f),Quaternion.Euler(0,j*s*9,0));
                Box(Guard,P(.243f,-.177f,d),V(.003f,.026f,.005f));
            }
            Rod(Steel,P(.154f,-.234f,.018f),P(.222f,-.234f,.018f),.009f,8);
            Rod(BusAmber,P(.222f,-.234f,.018f),P(.222f,-.234f,.114f),.011f,10);
        }else{
            // Open mechanical lift. The links pass on opposite sides of
            // each pivot, leaving the centre clear for the linear jack.
            for(int j=-1;j<=1;j+=2){
                for(int k=-1;k<=1;k+=2){
                    float u=j*(.142f+k*.011f);
                    Box(k<0?Steel:Slate,P(u,-.263f,0),V(.019f,.037f,.356f),
                        Quaternion.Euler(-k*39.3f,0,0));
                    foreach(float h in new[]{-.374f,-.152f}){
                        float d=.135f*k;
                        Rod(Guard,P(.116f*j,h,d),P(.169f*j,h,d),.019f,10);
                        Rod(Al,P(.169f*j,h,d),P(.174f*j,h,d),.01f,6);
                    }
                }
                Rod(Guard,P(.118f*j,-.263f,0),P(.168f*j,-.263f,0),.023f,12);
                Rod(Al,P(.168f*j,-.263f,0),P(.174f*j,-.263f,0),.012f,6);
                Box(Slate,P(0,-.149f,.135f*j),V(.355f,.046f,.051f));
            }
            var lower=P(0,-.37f,.129f);
            var upper=P(0,-.153f,-.135f);
            Rod(Guard,lower,Vector3.Lerp(lower,upper,.61f),.033f,12);
            Rod(Chrome,Vector3.Lerp(lower,upper,.60f),upper,.016f,10);
            Box(Slate,P(.173f,-.165f,.031f),V(.061f,.072f,.296f));
            Rod(Steel,P(.193f,-.165f,-.063f),P(.219f,-.165f,-.063f),.021f,12);
            Rod(Steel,P(.217f,-.165f,-.063f),P(.219f,-.222f,.116f),.009f,8);
            Rod(Guard,P(.219f,-.222f,.103f),P(.219f,-.241f,.178f),.016f,12);
            // The transverse release bar pivots off the two front trucks.
            for(int j=-1;j<=1;j+=2)
                Rod(Steel,P(.146f*j,-.426f,.136f),P(.104f*j,-.349f,.213f),.007f,8);
            Rod(Bakelite,P(-.108f,-.349f,.213f),P(.108f,-.349f,.213f),.013f,10);
        }
        // The shoulder is inset under the pan. Neither lip projects
        // above the cushion datum nor into either console.
        if(bus){
            Box(frame,P(0,-.123f,0),V(.412f,.022f,.421f));
            Box(trim,P(0,-.107f,0),V(.426f,.022f,.440f));
        }else{
            // Return the pressed pan through the column recess. Both lips
            // follow the cover instead of spanning the opening with a box.
            void Stamping(int color,float width,float half,float top,float bottom){
                Vector3 Lip(float u,float y,float t){
                    float a=2*u-1;
                    float notch=.061f*Mathf.Exp(-14*a*a);
                    float round=.019f*Mathf.Pow(a,16);
                    return P(a*width,y,Mathf.Lerp(-half+round,half-round-notch,t));
                }
                Grid(color,32,1,(u,v)=>Lip(u,top,v),s>0);
                Grid(color,32,1,(u,v)=>Lip(u,bottom,v),s<0);
                for(int j=0;j<2;j++){
                    bool reverse=(j==0)==(s>0);
                    Grid(color,32,1,(u,v)=>Lip(u,Mathf.Lerp(bottom,top,v),j),reverse);
                    Grid(color,1,1,(u,v)=>Lip(j,Mathf.Lerp(bottom,top,v),u),!reverse);
                }
            }
            Stamping(frame,.202f,.210f,-.112f,-.134f);
            Stamping(trim,.211f,.222f,-.096f,-.113f);
        }
    }

    void PilotTrack(float x,int s,float r,bool bus)
    {
        // Swept flanges follow the 737's outboard J return. The Airbus
        // carriage uses straight runners beneath its enclosed actuator.
        const float start=17.682f,knee=17.192f,radius=.103f;
        int steps=bus?1:8;
        Vector3 Rail(float lateral,float h,float t){
            if(bus)return V(x+s*(r+lateral),h,Mathf.Lerp(start,17.065f,t));
            float theta=Mathf.Max(0,t*steps-1)*(1.255f/(steps-1));
            float u=r+radius-(radius-lateral)*Mathf.Cos(theta);
            float z=t==0?start:knee-(radius-lateral)*Mathf.Sin(theta);
            return V(x+s*u,h,z);
        }
        for(int j=-1;j<=1;j+=2){
            Grid(Steel,1,steps,(u,v)=>Rail(j*.024f,-.48f+.026f*u,v),s*j>0);
            Grid(Al,1,steps,(u,v)=>Rail(j*(.008f+.016f*u),-.454f,v),s*j<0);
        }
        Grid(Guard,1,steps,(u,v)=>Rail((u-.5f)*.016f,-.454f,v),s<0);
        for(int k=0;k<2;k++)
            Panel(Steel,Rail(-.024f,-.48f,k),Rail(.024f,-.48f,k),
                Rail(.024f,-.454f,k),Rail(-.024f,-.454f,k),true);
        for(int j=-1;j<=1;j+=2){
            var p=j<0?Rail(0,-.451f,1):V(x+s*r,-.451f,17.656f);
            var yaw=j<0&&!bus?-s*1.255f*Mathf.Rad2Deg:0;
            Box(Guard,p,V(.047f,.013f,.022f),Quaternion.Euler(0,yaw,0));
            Rod(Al,p+V(0,.006f,0),p+V(0,.009f,0),.005f,6);
        }
    }
}
