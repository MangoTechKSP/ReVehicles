using UnityEngine;

internal sealed partial class Jet
{
    // Early -200 upholstery and sculpted overhead panels, before the
    // later 757-derived interior. The service door is on the right.
    const int Birch=0xd7c4a1, Oak=0x7c5338, Sand=0xebe3d0;
    void OriginalCabin()
    {
        ShortBoeingFloor(0x674839,0x493730);
        const float start=OriginalSeats.RunnerStart,end=OriginalSeats.RunnerEnd;
        for(int s=-1;s<=1;s+=2){
            Box(0xd8bb84,V(.257f*s,-.471f,(start+end)/2),V(.014f,.005f,start-end));
            Box(0x926039,V(.234f*s,-.472f,(start+end)/2),V(.009f,.004f,start-end));
        }
        OriginalRoof();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            foreach(float center in OriginalWindows())Window(s,center,.255f,.132f,.097f,insideOnly:true);
            for(int row=0;row<OriginalSeats.Rows;row++){
                int count=OriginalSeats.Columns(row,s);
                if(count==0)continue;
                bool first=row<4;
                float pitch=first?.69f:.49f,z=OriginalSeats.Row(row);
                int col=0;
                for(int id=OriginalSeats.First(row);id<OriginalSeats.First(row+1);id++){
                    OriginalSeats.Seat(id,out float x,out float station);
                    if(x*s<=0)continue;
                    if(col==0){
                        float mid=x+s*(count-1)*pitch*.5f;
                        Box(Steel,V(mid,-.138f,z),V(pitch*count-.12f,.054f,.088f));
                    }
                    Armrest(x-s*pitch*.5f,station,first,col==0,false);
                    CabinSeat(x,station,first?.573f:.438f,first);
                    if(++col==count)Armrest(x+s*pitch*.5f,z,first,false,first||count==3);
                    if(OriginalSeats.HasTray(id))ErTrayMount(x,z);
                }
            }
        }
        Begin("737-200 service modules",cabin,Vector3.zero);
        EightPartitions(OriginalSeats.Divider);
        ClForwardService();
        OriginalService();
        BuildCabinShades();
        BuildErTrays();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        OriginalDetailPass();
    }

    void OriginalSeat(float x,float z,float w,bool first)
    {
        // Rust, ochre and walnut with selected woven medallion inserts.
        int phase=Mathf.Abs(Mathf.RoundToInt(z*7.43f)+Mathf.RoundToInt(x*6.74f))%5;
        int fabric=first?0x783b2c:phase==0?0xa76a29:phase==1?0x5f3b2d:phase==2?0x855033:phase==3?0xb75026:0x633b26;
        int edge=first?0xb68459:phase==0?0xd6a85e:0xa27c58;
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float u,float h,float d)=>V(x,.328f,z-.224f)+q*V(u,h-.328f,d);
        WovenPad(fabric,V(x,-.058f,z),Quaternion.Euler(-90,0,0),w,.465f,.106f,.054f,.009f);
        WovenPad(fabric,P(0,.289f,0),q,w,.702f,.105f,.048f,.008f,.018f);
        WovenPad(fabric,P(0,.612f,.008f),q,w*.974f,.222f,.135f,.032f,0);
        for(int j=-1;j<=1;j+=2){
            WovenPad(fabric,P(.408f*w*j,.266f,.049f),q,.156f*w,.518f,.091f,.031f,.008f,.064f);
            Rod(edge,P(.318f*w*j,.019f,.063f),P(.318f*w*j,.505f,.063f),.0022f,5);
            if(first){
                Upholstery(0x683629,P(j*.235f,.573f,.094f),q*Quaternion.Euler(0,-j*19,0),.098f,.228f,.089f,.036f,.005f);
                Box(Birch,P(j*.237f,.431f,.074f),V(.042f,.029f,.038f),q);
            }
        }
        Grid(fabric,8,9,(u,v)=>P((u-.5f)*w*.649f,.015f+.493f*v,
            .064f+.023f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*v)));
        // The pattern lies on the two flat faces between the rolled edges.
        // Each rosette uses one strip, so all seats keep a shared palette.
        if(phase==0||phase==1||first){
            for(int face=-1;face<=1;face+=2){
                for(int k=-2;k<=2;k++){
                    float dx=k*w*.158f,h=.624f+(k%2==0?.03f:-.021f);
                    float depth=.008f+face*.0687f;
                    int tint=phase==0?0xd7a55a:first?0xb97f53:0x9d7956;
                    Grid(tint,30,1,(u,v)=>{
                        float a=Tau*u;
                        float r=.009f+v*(.016f+.009f*Mathf.Cos(5*a+k));
                        return P(dx+r*Mathf.Cos(a),h+r*Mathf.Sin(a),depth);
                    },face>0);
                    Grid(edge,8,1,(u,v)=>P(dx+(.002f+.004f*v)*Mathf.Cos(Tau*u),
                        h+(.002f+.004f*v)*Mathf.Sin(Tau*u),depth),face>0);
                }
            }
        }
        Upholstery(0x78543b,P(0,.26f,-.048f),q,w*.967f,.527f,.027f,.025f,0);
        Upholstery(0x57392a,P(0,.047f,-.075f),q,w*.875f,.17f,.049f,.022f,0);
        Box(0xe8e0c8,P(.041f,.132f,-.094f),V(.201f,.066f,.009f),q);
        Box(0xb23923,P(.041f,.151f,-.1f),V(.193f,.013f,.004f),q);
        Box(edge,P(0,.114f,-.104f),V(w*.875f,.018f,.012f),q);
        for(int j=-4;j<=4;j++)Box(Oak,P(j*w*.09f,.04f,-.101f),V(.004f,.117f,.004f),q);
        if(first){
            Upholstery(Birch,P(0,.344f,-.078f),q,.41f,.268f,.024f,.024f,0);
            Box(Oak,P(0,.476f,-.095f),V(.066f,.033f,.012f),q);
            Rod(Al,P(-.182f,.213f,-.088f),P(.182f,.213f,-.088f),.009f,8);
        }
    }

    void OriginalRoof()
    {
        upperCabin=Begin("737-200 sculpted ceiling and luggage shelves",cabin,Vector3.zero);
        const int bays=14;
        const float start=OriginalSeats.FrontBulkhead,step=(start-OriginalSeats.RearWall)/bays;
        for(int i=0;i<bays;i++){
            float z=start-(i+.5f)*step;
            Box(0x968d77,V(0,1.682f,z),V(.089f,.044f,step-.006f));
            for(int s=-1;s<=1;s+=2){
                Grid(Sand,9,8,(u,v)=>{
                    float x=.044f+.462f*u;
                    float crown=.039f*Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI);
                    return V(s*x,1.682f-.06f*u*u+crown,z+(step-.007f)*(v-.5f));
                },s<0);
                // Strips behind the opal lens wash the sculpted top panel.
                Grid(EightCove,5,1,(u,v)=>V(s*(.425f+.054f*u),1.635f-.024f*u*u,
                    z+(step-.026f)*(v-.5f)),s>0);
                Box(EightEdge,V(.477f*s,1.611f,z),V(.015f,.009f,step-.024f));
                Box(EightLens,V(.512f*s,1.604f,z),V(.093f,.043f,step-.024f),Quaternion.Euler(0,0,-26*s));
                Box(0xaea58e,V(s*.026f,1.654f,z),V(.015f,.016f,step-.009f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            float hi=s<0?OriginalSeats.LeftPartition:OriginalSeats.FrontPartition;
            void Run(float front,float rear,int n){
                float length=(front-rear)/n;
                for(int i=0;i<n;i++)OriginalRack(s,front-(i+.5f)*length,length-.01f);
            }
            Run(hi-.024f,OriginalSeats.Divider+.023f,3);
            Run(OriginalSeats.Divider-.023f,OriginalSeats.RearPartition+.026f,10);
            for(int row=0;row<OriginalSeats.Rows;row++){
                int count=OriginalSeats.Columns(row,s);
                if(count>0)ClPsu(s,row,OriginalSeats.Row(row),count);
            }
        }
        SevenSigns(OriginalSeats.Exit,OriginalSeats.RearPartition);
    }

    void OriginalRack(int s,float z,float length)
    {
        Vector3 Face(float u,float v)=>V(s*(.535f+.215f*u-.027f*Mathf.Sin(u*Mathf.PI)),
            1.601f-.492f*u,z+(v-.5f)*length);
        ShelfLeaf(s,z,length*.5f,99f,10,Face,Face(.362f,.5f),()=>{
            Grid(0xe5ddc9,10,1,Face,s<0);
            for(int j=0;j<=1;j++)
                Grid(Birch,10,1,(u,v)=>Face(u,j==0?.01f+.008f*v:.982f+.008f*v)-V(s*.002f,0,0),s<0);
            var q=Quaternion.Euler(0,0,s*26);
            var latch=Face(.362f,.5f);
            Box(0xbbaf96,latch,V(.033f,.109f,.177f),q);
            Box(0x453a30,latch+q*V(-.019f*s,0,0),V(.016f,.073f,.147f),q);
            Box(Al,latch+q*V(-.025f*s,-.012f,0),V(.019f,.03f,.126f),q);
        });
        for(int j=0;j<=1;j++){
            float d=z+(j-.5f)*length;
            Panel(0xc1b79f,Face(0,j),Face(.56f,j),Face(1,j),V(s*1.194f,1.121f,d),true);
            Panel(0xc1b79f,Face(0,j),V(s*1.194f,1.121f,d),V(s*1.117f,1.34f,d),V(s*.904f,1.56f,d),true);
        }
        Box(Sand,V(s*1.093f,1.064f,z),V(.707f,.075f,length));
        Box(Oak,V(s*.753f,1.102f,z),V(.049f,.039f,length));
        Box(0xb99b70,V(s*.746f,1.071f,z),V(.03f,.02f,length));
        Box(Reading,V(s*1.438f,1.023f,z),V(.056f,.014f,length-.025f));
    }

    void OriginalService()
    {
        const float rear=OriginalSeats.RearPartition;
        for(int s=-1;s<=1;s+=2){
            OriginalWindscreen(s,s<0?OriginalSeats.LeftPartition:OriginalSeats.FrontPartition,true);
            OriginalWindscreen(s,rear,false);
            SevenHatch(s,OriginalSeats.Exit);
            Box(0xc3b782,V(.915f*s,-.475f,OriginalSeats.Exit),V(1.282f,.005f,.018f));
        }
        // Double jumpseats against the forward lavatory and aft port screen.
        foreach(float z in new[]{16.674f,rear-.023f}){
            Box(Sand,V(-.858f,.216f,z+.021f),V(.951f,1.392f,.045f));
            for(int n=0;n<2;n++)CeoJumpseat(-.634f-n*.449f,z);
        }
        ExitSign(-1,rear);
        // The aft service area has a port lavatory and starboard stowage.
        // The only galley in this configuration is forward of door R1.
        const float end=OriginalSeats.RearWall,face=OriginalSeats.RearLav;
        NGLavatory(-1,end,face,2);
        Box(Sand,V(0,.465f,end-.022f),V(.81f,1.89f,.044f));
        Box(Sand,V(0,1.503f,end-.022f),V(1.162f,.198f,.043f));
        Box(Sand,V(.947f,.203f,(face+end)*.5f),V(1.108f,1.366f,face-end));
        Box(Sand,V(.773f,1.14f,(face+end)*.5f),V(.76f,.51f,face-end));
        Box(Oak,V(.936f,.165f,face+.008f),V(1.038f,1.239f,.016f));
        for(int j=0;j<2;j++){
            float x=.678f+.516f*j;
            Box(Birch,V(x,.163f,face+.019f),V(.507f,1.224f,.012f));
            Box(Oak,V(x,.533f,face+.029f),V(.443f,.017f,.006f));
            float grip=x+(j==0?.188f:-.188f);
            Rod(Al,V(grip,.254f,face+.057f),V(grip,.472f,face+.057f),.011f,8);
            for(int k=0;k<2;k++)
                Rod(Al,V(grip,.261f+.203f*k,face+.024f),V(grip,.261f+.203f*k,face+.057f),.01f,8);
        }
        Box(Oak,V(.772f,1.044f,face+.012f),V(.512f,.108f,.025f));
        Legend("STOWAGE",V(.772f,1.044f,face+.027f),.041f,Sand,0,180);
    }

    void OriginalWindscreen(int s,float z,bool front)
    {
        // Rounded stepped shoulder follows the sidewall taper. Wood-grain
        // bands are confined to the vestibule face of each fixed screen.
        int outward=front?1:-1;
        Vector3 Face(float u,float v,float d){
            float h=-.48f+1.481f*v;
            float edge=1.741f*Mathf.Sqrt(1-h*h/(1.865f*1.865f));
            return V(s*Mathf.Lerp(.369f,edge,u),h,z+d);
        }
        foreach(int j in new[]{-1,1}){
            Grid(j==outward?Birch:Sand,1,14,(u,v)=>Face(u,v,.02f*j),j!=s);
            Grid(Oak,1,14,(u,v)=>Face(j>0?1:0,v,.04f*(u-.5f)),s==j);
        }
        Box(Birch,V(.548f*s,1.249f,z),V(.352f,.496f,.04f));
        Box(Oak,V(.369f*s,.497f,z),V(.023f,1.95f,.051f));
        for(int k=0;k<3;k++)
            Grid(k==1?0x9a552e:Oak,1,1,(u,v)=>Face(u,.582f+.022f*k+.016f*v,.0214f*outward),s!=outward);
        if(!front&&s<0)return;
        Box(Oak,V(.849f*s,.799f,z+.023f*outward),V(.662f,.114f,.011f));
        Legend(front?"FIRST CLASS":"CABIN",V(.849f*s,.799f,z+.031f*outward),.043f,Sand,0,front?180:0);
    }
}
