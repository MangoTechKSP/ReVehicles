using UnityEngine;

internal sealed partial class Jet
{
    // Pre-Sky Interior 737-800W: fixed overhead shelves, top-hinged
    // doors, twin fluorescent channels and a narrow central ceiling arch.
    void NGCabin()
    {
        ShortBoeingFloor(0x364657,0x25384b);
        for(int s=-1;s<=1;s+=2)
            Box(0xb9ccbf,V(.264f*s,-.471f,2.4f),V(.011f,.006f,25.74f));
        NGCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<NGSeats.Rows;row++){
                int count=NGSeats.Columns(row);
                bool first=row<3;
                float z=NGSeats.Row(row),pitch=first?.69f:.49f;
                float width=pitch*count-.123f;
                Box(Steel,V(s*(.353f+width*.5f),-.136f,z),V(width,.05f,.093f));
                for(int col=0;col<count;col++){
                    NGSeats.Seat(NGSeats.First(row)+2*col+(s>0?1:0),out float x,out float seatZ);
                    Armrest(x-s*pitch*.5f,z,first,col==0,false);
                    CabinSeat(x,seatZ,pitch-(first?.12f:.054f),first);
                    if(col==count-1)Armrest(x+s*pitch*.5f,z,first,false,row!=NGSeats.ShortRow);
                }
            }
        }
        Begin("NG vestibules and galley monuments",cabin,Vector3.zero);
        EightPartitions(NGSeats.Divider);
        CrewStation(1,NGSeats.FrontPartition,-1);
        CrewStation(-1,NGSeats.RearPartition);
        Galley(-1,NGSeats.FrontGalley,1);
        Galley(-1,NGSeats.RearGalley);
        // Forward L1 and twin aft lavatories, all with closed folding doors.
        NGLavatory(-1,NGSeats.FrontLav,NGSeats.FrontPartition-.029f,1);
        for(int s=-1;s<=1;s+=2)
            NGLavatory(s,NGSeats.RearPartition+.029f,NGSeats.RearLav,s<0?2:3);
        NGStowage();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        NGDetailPass();
    }

    void NGCeiling()
    {
        upperCabin=Begin("737NG fixed shelves and lights",cabin,Vector3.zero);
        const float front=NGSeats.FrontBulkhead;
        float end=(six?SixSeats.RearGalley:er?ErSeats.RearGalley:seven?SevenSeats.RearGalley:NGSeats.RearGalley)-.463f;
        int segments=six?14:er?21:seven?15:19;
        float step=(front-end)/segments;
        for(int n=0;n<segments;n++){
            float z=front-(n+.5f)*step;
            Grid(CrownWhite,16,1,(u,v)=>{
                float x=(u-.5f)*1.028f;
                return V(x,1.716f-.295f*x*x,z+(v-.5f)*(step-.005f));
            });
            for(int s=-1;s<=1;s+=2){
                var tilt=Quaternion.Euler(0,0,-s*23);
                var rail=V(s*.561f,1.615f,z);
                Box(0x92999d,rail,V(.122f,.029f,step-.006f),tilt);
                Box(seven?EightLens:Diffuser,rail+tilt*V(0,-.018f,0),V(.087f,.012f,step-.042f),tilt);
                Box(0xcac9c1,V(.635f*s,1.573f,z),V(.083f,.059f,step-.005f),tilt);
            }
        }
        for(int s=-1;s<=1;s+=2){
            void Run(float hi,float lo,int bays){
                float length=(hi-lo)/bays;
                for(int i=0;i<bays;i++)NGShelf(s,hi-length*(i+.5f),length-.008f);
            }
            if(six){
                Run(15.141f,SixSeats.Divider+.023f,2);
                Run(SixSeats.Divider-.023f,SixSeats.RearLav+.026f,9);
                for(int row=0;row<SixSeats.Rows;row++)
                    ServiceUnit(s,SixSeats.Row(row),SixSeats.Columns(row)==2,row+1);
                continue;
            }
            if(er){
                Run(s<0?15.024f:14.86f,ErSeats.MidExit+.375f,13);
                Run(ErSeats.MidExit-.375f,ErSeats.RearLav+.036f,4);
                for(int row=0;row<ErSeats.Rows;row++){
                    int n=ErSeats.Columns(row,s);
                    if(n==0)continue;
                    ServiceUnit(s,ErSeats.Row(row),n==2,row+1);
                }
                continue;
            }
            if(seven){
                Run(14.673f,SevenSeats.Divider+.021f,1);
                Run(SevenSeats.Divider-.021f,SevenSeats.RearLav+.027f,10);
                for(int row=0;row<SevenSeats.Rows;row++)
                    ServiceUnit(s,SevenSeats.Row(row),row<2,row+1);
                continue;
            }
            Run(14.465f,NGSeats.Divider+.021f,2);
            Run(NGSeats.Divider-.021f,-8.68f,13);
            for(int row=0;row<NGSeats.Rows;row++)
                ServiceUnit(s,NGSeats.Row(row),NGSeats.Columns(row)==2,row+1);
        }
        if(six){SevenSigns(SixSeats.Exit,SixSeats.RearPartition);return;}
        if(er){ErSigns();return;}
        if(seven){
            SevenSigns();
            return;
        }
        ExitSign(1,NGSeats.ForwardExit);
        ExitSign(-1,NGSeats.AftExit);
        foreach(float z in new[]{NGSeats.FrontPartition,NGSeats.ForwardExit,
                                  NGSeats.AftExit,NGSeats.RearPartition})
            Box(Tray,V(0,1.651f,z),V(.327f,.13f,.032f));
    }

    void NGShelf(int s,float z,float length)
    {
        // A broad door over a rigid horizontal shelf. The rolled lower
        // extrusion carries the recessed latch and the row number plates.
        Vector3 Side(float u,float v){
            float bevel=.008f*Mathf.Pow(Mathf.Abs(2*v-1),12);
            return V(s*(.653f+.125f*u-.034f*Mathf.Sin(Mathf.PI*u)+bevel),
                     1.547f-.417f*u,z+(v-.5f)*length);
        }
        ShelfLeaf(s,z,length*.5f,103f,10,Side,Side(.805f,.5f),()=>{
            Grid(six?0xedece6:seven?0xeae4d6:0xe0dfd9,10,6,Side,s<0);
            var q=Quaternion.Euler(0,0,s*27);
            var latch=Side(.805f,.5f);
            Box(Marker,latch,V(.042f,.073f,.248f),q);
            Box(0xabaeae,latch+q*V(-s*.022f,.007f,0),V(.021f,.041f,.212f),q);
            Box(0xe0dfd9,latch+q*V(-s*.034f,-.008f,0),V(.017f,.014f,.19f),q);
        });
        for(int j=0;j<2;j++){
            var rim=Side(1,j);
            Panel(0xaaaead,Side(0,j),Side(.52f,j),rim,V(1.282f*s,1.196f,rim.z),true);
            Panel(0xcac9c1,Side(0,j),V(1.282f*s,1.196f,rim.z),
                  V(1.18f*s,1.359f,rim.z),V(.938f*s,1.526f,rim.z),true);
        }
        Box(0xadb3b5,V(.678f*s,1.545f,z),V(.05f,.019f,length));
        Box(0xcac9c1,V(.8f*s,1.091f,z),V(.069f,.087f,length));
        Box(0xe0dfd9,V(1.106f*s,1.093f,z),V(.562f,.089f,length));
        Box(0x8a9296,V(1.395f*s,1.027f,z),V(.056f,.047f,length));
        Box(Reading,V(1.395f*s,1.001f,z),V(.037f,.009f,length-.03f));
        Grid(Tray,5,1,(u,v)=>V(s*(1.374f+.24f*u),1.064f-.257f*u*u,z+(v-.5f)*length),s<0);
        if(six){
            Box(0x859ba9,V(.754f*s,1.119f,z),V(.022f,.017f,length-.012f));
            Box(0xf6f5ef,V(.751f*s,1.136f,z),V(.023f,.014f,length-.015f));
        }
    }

    // Invert the actual keel rise, including the non-elliptical aft stations.
    float BarrelEdge(float z,float y)
    {
        float lo=-Mathf.PI*.5f,hi=Mathf.PI*.5f;
        for(int i=0;i<18;i++){
            float a=(lo+hi)*.5f;
            if(Skin(1,z,a).y<y)lo=a;else hi=a;
        }
        return Skin(1,z,(lo+hi)*.5f).x;
    }

    void NGLavatory(int s,float low,float high,int number)
    {
        float mid=(low+high)*.5f,depth=high-low;
        Vector3 P(float x,float y,float d)=>V(s*x,y,mid+d);
        // Follow the curved sidewall rather than cutting a square-cornered
        // monument through the pressure barrel. The aisle face is vertical.
        Vector3 End(float u,float v,float d){
            float y=-.48f+1.926f*v;
            float edge=1.805f*Mathf.Sqrt(1-y*y/(1.855f*1.855f));
            if(original)edge=Mathf.Min(edge,BarrelEdge(mid+d*depth*.5f,y)-.067f);
            return P(Mathf.Lerp(.397f,edge,u),y,d*depth*.5f);
        }
        for(int j=-1;j<=1;j+=2)
            Grid(0xe0dfd9,1,14,(u,v)=>End(u,v,j),j!=s);
        Grid(0xd3d2cf,1,14,(u,v)=>End(1,v,2*u-1),s>0);
        Grid(0xd3d2cf,1,1,(u,v)=>End(u,1,2*v-1),s>0);
        Box(0xd3d2cf,P(.401f,.483f,0),V(.024f,1.926f,depth));
        float aperture=Mathf.Min(.673f,depth-.038f);
        Box(Marker,P(.384f,.449f,0),V(.014f,1.805f,aperture));
        for(int j=-1;j<=1;j+=2){
            float c=j*(aperture-.024f)*.25f;
            Box(0xe8e5dd,P(.371f,.448f,c),V(.018f,1.78f,aperture*.5f-.019f));
            for(int slot=0;slot<8;slot++)
                Box(0x909392,P(.359f,-.376f+.024f*slot,c),V(.007f,.009f,.181f));
            for(int hinge=0;hinge<3;hinge++)
                Box(Al,P(.36f,-.213f+hinge*.664f,j*(aperture*.5f-.021f)),V(.011f,.073f,.022f));
        }
        // Recessed slide latch, grip, occupancy flag and raised placards.
        Box(0x7c878c,P(.355f,.529f,.067f),V(.022f,.225f,.079f));
        Box(Dark,P(.342f,.527f,.067f),V(.007f,.181f,.047f));
        Rod(Al,P(.324f,.449f,.067f),P(.324f,.608f,.067f),.012f,8);
        foreach(float h in new[]{.451f,.606f})Rod(Al,P(.324f,h,.067f),P(.349f,h,.067f),.012f,8);
        Box(Marker,P(.355f,.921f,0),V(.017f,.159f,.401f));
        Legend("LAVATORY "+number,P(.345f,.947f,0),.035f,Letter,0,90*s);
        Box(0x43876f,P(.343f,.884f,0),V(.01f,.037f,.196f));
        Legend("VACANT",P(.336f,.884f,0),.023f,Letter,0,90*s);
        Legend("PUSH",P(.358f,.542f,-.071f),.022f,Dark,0,90*s);
    }

    void NGStowage()
    {
        if(seven){
            // The -700 closet and latches sit directly against the shifted
            // forward galley. Move the complete assembly as a rigid group.
            Begin("737-700 forward wardrobe",cabin,Vector3.zero,V(0,0,NGSeats.FrontGalley-SevenSeats.FrontGalley));
        }
        // Two latched service lockers over the forward worktop.
        for(int n=0;n<2;n++){
            float x=.558f+.327f*n;
            Box(0xe0dfd9,V(x,1.373f,14.986f),V(.323f,.121f,.403f));
            Box(0x657584,V(x,1.371f,15.193f),V(.166f,.045f,.016f));
            Box(Al,V(x,1.369f,15.208f),V(.133f,.018f,.016f));
            Box(0xa72824,V(x+.125f,1.371f,15.196f),V(.019f,.07f,.014f));
        }
        // The forward wardrobe backs onto the first row on the right.
        Box(0xe0dfd9,V(.936f,.176f,14.603f),V(1.09f,1.311f,.208f));
        Box(0xe0dfd9,V(.738f,1.094f,14.603f),V(.694f,.525f,.208f));
        Box(0x345267,V(.937f,.534f,14.494f),V(1.088f,.037f,.011f));
        Box(Marker,V(.742f,.975f,14.487f),V(.431f,.09f,.025f));
        Legend("COAT STOWAGE",V(.742f,.975f,14.471f),.031f);
        for(int s=-1;s<=1;s+=2){
            Box(Steel,V(.74f+s*.292f,.662f,14.489f),V(.02f,1.328f,.013f));
            Rod(Al,V(.74f+s*.04f,.546f,14.468f),V(.74f+s*.04f,.727f,14.468f),.011f,8);
            foreach(float y in new[]{.546f,.727f})
                Rod(Al,V(.74f+s*.04f,y,14.468f),V(.74f+s*.04f,y,14.502f),.011f,8);
        }
    }
}
