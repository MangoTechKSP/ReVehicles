using UnityEngine;

internal sealed partial class Jet
{
    const int Liner388=0xd1cec3,Carpet388=0x404951,Trim388=0xbcb8a9,SeatBlue388=0x23354d,Shell388Seat=0xb9b6ad;
    readonly Transform[] decks388=new Transform[2];
    readonly Transform[] seating388=new Transform[2];
    Transform flightInstruments388;
    static void Visible388(Transform group,bool show)
    {
        if(group&&group.gameObject.activeSelf!=show)group.gameObject.SetActive(show);
    }

    // Keep the pressure shell, landings, stair treads and door visible.
    // At either stairwell the passenger can see both decks simultaneously.
    internal void View388(Vector3 eye,bool facingForward)
    {
        float station=Airbus380.Station(eye.z);
        bool ahead=eye.z>passage.Wall+.08f;
        bool isolated=ahead&&(passage.Travel<=.002f||facingForward);
        bool stairs=station<14.9f||station>50.3f;
        bool upper=eye.y>Airbus380.UpperFloor+.18f;
        for(int d=0;d<2;d++){
            Visible388(decks388[d],!isolated);
            Visible388(seating388[d],stairs||upper==(d==1));
        }
        Visible388(flightInstruments388,ahead||station<9.5f||passage.Travel>.002f);
    }


    const float UpperEnd388=54.21f,RearWall388=56.63f;
    void Cabin388()
    {
        CabinMaterials388();
        displays=new SeatDisplay[A388Seats.Capacity];
        for(int d=0;d<2;d++){
            bool upper=d==1;
            float floor=Airbus380.Floor(upper),start=upper?11.30f:6.55f,end=upper?UpperEnd388:RearWall388;
            decks388[d]=Begin(upper?"A380 upper passenger deck":"A380 main passenger deck",cabin,Vector3.zero);
            for(float a=start;a<end-.0001f;a=Mathf.Min(a+.69f,end)){
                float b=Mathf.Min(a+.69f,end),mid=.5f*(a+b);
                int hatchEnd=upper?4:7;
                float outer=Skin388(1,mid,floor,.128f).x;
                float fromX=Skin388(1,a,floor,.100f).x,endX=Skin388(1,b,floor,.100f).x;
                float strip=upper?A388Seats.UpperAisle:A388Seats.LowerAisle;
                int gap=StairGap388(upper,mid);
                if(gap==0)
                    Panel(Carpet388,X388(-fromX,floor,a),X388(fromX,floor,a),X388(endX,floor,b),X388(-endX,floor,b));
                else{
                    bool aft=gap==2;
                    float x=A388Seats.StairX(aft,A388Seats.StairFraction(aft,mid)),width=A388Seats.StairHalf(aft)+.036f;
                    Panel(Carpet388,X388(-fromX,floor,a),X388(x-width,floor,a),X388(x-width,floor,b),X388(-endX,floor,b));
                    Panel(Carpet388,X388(x+width,floor,a),X388(fromX,floor,a),X388(endX,floor,b),X388(x+width,floor,b));
                }
                for(int side=-1;side<=1;side+=2){
                    foreach(float edge in new[]{-.224f,.224f})
                        Box(0x839090,X388(side*strip+edge,floor+.005f,mid),V(.011f,.008f,b-a));
                    float lowerY=floor+.788f,upperY=floor+1.391f;
                    bool doorway=false;
                    for(int i=0;i<Airbus380.ExitCount;i++)
                        if(Airbus380.Upper(i)==upper&&Airbus380.Side(i)==side&&
                            Mathf.Abs(mid-Airbus380.DoorStation(i))<Airbus380.DoorWidth(i)*.5f+.33f){doorway=true;break;}
                    if(doorway)continue;
                    Grid(Trim388,6,hatchEnd,(u,v)=>Skin388(side,Mathf.Lerp(a,b,u),Mathf.Lerp(floor+.011f,lowerY,v),.130f),side>0);
                    Grid(Liner388,6,hatchEnd,(u,v)=>Skin388(side,Mathf.Lerp(a,b,u),Mathf.Lerp(upperY,floor+2.21f,v),.130f),side>0);
                    Box(Diffuser,X388(side*(strip+.262f),floor+2.083f,mid),V(.084f,.023f,b-a-.015f));
                    Box(0x737f85,X388(side*(outer-.093f),floor+.118f,mid),V(.042f,.049f,b-a));
                    if(upper&&mid>=14.21f&&mid<=52.39f)
                        CastPanel(0xadafa8,X388(side*Mathf.Min(outer-.158f,2.837f),floor+.453f,mid),
                            V(.33f,.785f,b-a-.013f),Quaternion.identity,.041f);
                }
                int opening=upper?0:StairGap388(true,mid);
                float edgeX=Mathf.Min(outer-.50f,2.28f);
                void Vault(float startX,float stopX){
                    Grid(Liner388,12,2,(u,v)=>{
                        float x=Mathf.Lerp(startX,stopX,u);
                        return X388(x,floor+2.407f-.082f*x*x,Mathf.Lerp(a,b,v));
                    },true);
                }
                if(opening==0)Vault(-edgeX,edgeX);
                else{
                    bool aft=opening==2;
                    float centre=A388Seats.StairX(aft,A388Seats.StairFraction(aft,mid)),w=A388Seats.StairHalf(aft)+.16f;
                    Vault(-edgeX,centre-w);Vault(centre+w,edgeX);
                }
            }
            // A common rear pressure partition spans both decks. The
            // stairwell rises through the intermediate floor ahead of it.
            if(!upper)AftPartition388(end);
            else AftCrown388(end,RearWall388);
            seating388[d]=Begin("A380 passenger furnishings",decks388[d],Vector3.zero);
            int firstBin=JumboBinCount;
            for(int side=-1;side<=1;side+=2){
                Begin("A380 window ribbon "+side,decks388[d],Vector3.zero);
                CabinWindowBand388(side,d,start,end,floor);
                foreach(float station in windowStations388[d]){
                    if(station<start||station>end)continue;
                    CabinPane388(side,station,floor+1.114f);
                }
                Begin("A380 fixed bin liners "+side,seating388[d],Vector3.zero);
                for(float station=upper?13.63f:8.25f;station<end-2;station+=1.15f){
                    bool skip=false;
                    for(int i=0;i<Airbus380.ExitCount;i++)
                        if(Airbus380.Upper(i)==upper&&Mathf.Abs(station-Airbus380.DoorStation(i))<1.16f){skip=true;break;}
                    if(skip)continue;
                    CabinBin388(side,station,floor,upper,false);
                    if(station>(upper?13.5f:16.9f)&&station<(upper?52.5f:52.9f))
                        CabinBin388(side,station,floor,upper,true);
                }
            }
            JumboFinishBins(firstBin,seating388[d]);
            int from=upper?A388Seats.UpperStart:2,to=upper?A388Seats.Capacity:A388Seats.UpperStart;
            for(int i=from;i<to;i+=23){
                Begin("A380 seats "+A388Seats.Seat(i).Label,seating388[d],Vector3.zero);
                for(int j=i;j<Mathf.Min(to,i+23);j++)Chair388(j);
            }
        }
        SuiteLamps388();
        BuildTables388();
        Build388Stairs(false);Build388Stairs(true);
        Service388();
        Deck388();
        Flush();
    }

    // Close the crown above the curved stairs without bridging the opening.
    void AftCrown388(float start,float end)
    {
        Vector3 Edge(float s,float t){
            float x=s*Mathf.Lerp(2.28f,1.70f,t);
            return X388(x,Airbus380.UpperFloor+2.407f-.082f*x*x,Mathf.Lerp(start,end,t));
        }
        Grid(Liner388,12,12,(u,v)=>Edge(2*u-1,v),true);
        for(int side=-1;side<=1;side+=2){
            Vector3 Side(float u,float v){
                float d=Mathf.Lerp(start,end,u);
                var top=Edge(side,u);
                var wall=Skin388(side,d,Mathf.Lerp(.63f,top.y,v),.134f);
                return Vector3.Lerp(wall,top,v*v*v*v);
            }
            Grid(Trim388,12,16,Side,side>0);
            // Turn the curved liner back into the window belt at the joint.
            Grid(Liner388,3,16,(u,v)=>{
                var lip=Side(0,v);
                var skin=Skin388(side,start,lip.y,.07f);
                return Vector3.Lerp(lip,X388(skin.x,lip.y,start-.032f),u);
            },side<0);
            Rod(Cove,Edge(side*.705f,0)-Vector3.up*.017f,Edge(side*.705f,1)-Vector3.up*.017f,.038f,16);
        }
    }

    void AftPartition388(float end)
    {
        float low=Airbus380.MainFloor-.025f,high=Shell388(end,4)-.103f;
        Grid(Liner388,12,72,(u,v)=>{
            float y=Mathf.Lerp(low,high,v);
            return X388((2*u-1)*Skin388(1,end,y,.064f).x,y,end);
        });
        var landing=X388(.73f,2.18f,end-.026f);
        CastPanel(0x435669,landing,V(1.048f,.262f,.047f),Quaternion.identity,.022f);
        Legend("MAIN DECK",landing+V(.064f,0,.026f),.081f,0xe3e7dd,0,180);
        var arrow=landing+V(-.371f,0,.028f);
        Rod(Reading,arrow+Vector3.up*.066f,arrow-Vector3.up*.066f,.010f,12);
        for(int s=-1;s<=1;s+=2){
            Rod(Reading,arrow-Vector3.up*.066f,arrow+V(.042f*s,-.019f,0),.010f,12);
            var p=X388(s*1.17f,low+1.102f,end-.024f);
            CastPanel(Trim388,p,V(.876f,2.143f,.052f),Quaternion.identity,.024f);
            for(int k=0;k<3;k++){
                var front=p+V(0,.605f-k*.634f,.033f);
                CastPanel(0xb9bdbb,front,V(.798f,.572f,.038f),Quaternion.identity,.019f);
                Rod(Al,front+V(-.133f,-.168f,.035f),front+V(.133f,-.168f,.035f),.013f,12);
                for(int i=-1;i<=1;i+=2)
                    Rod(Al,front+V(.114f*i,-.168f,.035f),front+V(.114f*i,-.168f,.015f),.010f,10);
                Legend("STOWAGE "+(k+1),front+V(0,.117f,.020f),.030f,0x44505b,0,180);
            }
        }
    }

    static int StairGap388(bool upper,float station)
    {
        bool forward=station>=A388Seats.FrontStart&&station<=A388Seats.FrontEnd+.16f;
        bool aft=station<=A388Seats.AftStart+.12f&&station>=A388Seats.AftEnd;
        return upper&&forward?1:upper&&aft?2:0;
    }

    void CabinWindowBand388(int side,int deck,float start,float end,float floor)
    {
        var cuts=new System.Collections.Generic.SortedSet<float>{start,end};
        foreach(float station in windowStations388[deck])
            if(station>start+.23f&&station<end-.23f){cuts.Add(station-.22914f);cuts.Add(station+.22914f);}
        for(int i=0;i<Airbus380.ExitCount;i++)
            if(Airbus380.Upper(i)==(deck==1)&&Airbus380.Side(i)==side){
                float station=Airbus380.DoorStation(i),half=Airbus380.DoorWidth(i)*.5f+.012f;
                if(station-half>start&&station+half<end){cuts.Add(station-half);cuts.Add(station+half);}
            }
        float from=start;
        foreach(float to in cuts){
            float d=(from+to)*.5f;
            if(to>from&&Door388(side,deck==1,d)<0&&!System.Array.Exists(windowStations388[deck],w=>Mathf.Abs(w-d)<.2291f))
                Grid(Liner388,Mathf.CeilToInt((to-from)*5),7,(u,v)=>Skin388(side,Mathf.Lerp(from,to,u),
                    floor+.788f+.603f*v,.130f),side>0);
            from=to;
        }
    }

    void CabinPane388(int side,float station,float height)
    {
        Vector3 Edge(float t,float scale,float inset,bool square=false)
        {
            float angle=t*Tau,c=Mathf.Cos(angle),s=Mathf.Sin(angle);
            float norm=square?Mathf.Max(Mathf.Abs(c),Mathf.Abs(s)):
                Mathf.Pow(Mathf.Pow(Mathf.Abs(c),3.38f)+Mathf.Pow(Mathf.Abs(s),3.38f),1/3.38f);
            if(square)return Skin388(side,station+.22914f*c/norm,height-.0245f+.3015f*s/norm,inset);
            return Skin388(side,station+c*.171f*scale/norm,height+s*.236f*scale/norm,inset);
        }
        Grid(Liner388,32,6,(u,v)=>Vector3.Lerp(Edge(u,1.34f,.130f,true),Edge(u,.91f,.066f),v),side>0);
        Grid(0x969a90,25,4,(u,v)=>Edge(u,.92f-.092f*v,Mathf.Lerp(.075f,.056f,v)),side>0);
        // The exterior already carries the transparent pane. Keep the reveal open.
        var handle=Skin388(side,station,height+.236f,.172f);
        Rod(Trim388,handle+V(0,0,-.074f),handle+V(0,0,.074f),.012f,13);
    }

    // Opposite hinges are staggered in both height and reach. Two open
    // doors must clear each other over the same aisle at every angle.
    void CabinBin388(int side,float station,float floor,bool upper,bool centre)
    {
        int dir=centre?-side:side;
        float z=Airbus380.Z(station),x=centre?.911f:upper?1.723f:1.733f;
        float hinge=floor+(centre?2.166f:2.026f),drop=centre?.313f:upper?.319f:.385f,reach=centre?.137f:.265f;
        Vector3 Front(float u,float v)=>V(side*x+dir*reach*u*u,hinge-drop*u,z+(v-.5f)*1.136f);
        var latch=Front(.761f,.50f);
        float back=centre?side*.014f:Skin388(side,station,hinge+.089f,.138f).x;
        float yaw=dir*Mathf.Atan(1.522f*reach/drop)*Mathf.Rad2Deg;
        var frame=Quaternion.Euler(0,0,yaw);
        ShelfLeaf(dir,z,.568f,centre?95:100,12,Front,latch,()=>{
            Grid(Liner388,12,2,Front,dir<0);
            Box(0x606d73,latch+frame*V(-dir*.003f,0,0),V(.013f,.066f,.237f),frame);
            Box(0xbabdbb,latch+frame*V(-dir*.011f,.004f,0),V(.013f,.043f,.206f),frame);
            Box(0x848d97,latch+frame*V(-dir*.019f,-.012f,0),V(.009f,.014f,.166f),frame);
        },structure:new Vector2(back,hinge+.089f));
        float lip=Front(1,.5f).x,baseY=hinge-drop-.019f;
        Box(Trim388,V((lip+back)*.5f,baseY,z),V(Mathf.Abs(back-lip)+.017f,.044f,1.146f));
        for(int k=-1;k<=1;k+=2){
            float edge=z+k*.571f;
            Grid(0x969d9c,9,1,(u,v)=>V(Mathf.Lerp(side*x+dir*reach*u*u,back,v),hinge-drop*u,edge),k*dir<0);
            Box(0x969d9c,V((back+lip)*.5f,baseY-.022f,edge),V(Mathf.Abs(back-lip),.008f,.008f));
        }
        float roof=centre?floor+2.387f:floor+2.182f;
        Grid(0xb5b7ae,6,1,(u,v)=>V(side*x+dir*(.008f+.112f*u*u),
            Mathf.Lerp(hinge+.009f,roof,u),z+(v-.5f)*1.149f),dir>0);
        Box(0x879598,V(side*x,hinge+.01f,z),V(.023f,.013f,1.146f));
        Box(centre?CoveEdge:Cove,V(side*x+dir*.018f,hinge+.048f,z),V(.028f,.026f,1.145f));
        var module=V(lip+dir*.23f,baseY-.025f,z);
        Box(0x969d9c,module,V(.214f,.016f,.808f));
        Box(Liner388,module-Vector3.up*.009f,V(.202f,.012f,.796f));
        // Passenger service strip. The louvers and light cups stay on the
        // fixed shelf even with the locker open.
        for(int j=-1;j<=1;j++){
            var lens=module+V(0,-.016f,.114f*j);
            Rod(0x646e72,lens,lens-Vector3.up*.014f,.042f,10);
            Rod(Reading,lens-Vector3.up*.014f,lens-Vector3.up*.018f,.031f,10);
            Box(0x737c7e,lens+V(dir*.072f,-.003f,0),V(.019f,.010f,.043f));
        }
        for(int j=0;j<5;j++)for(int k=-1;k<=1;k+=2)
            Box(0x737c7e,module+V(0,-.016f,k*(.220f+.024f*j)),V(.130f,.005f,.010f));
    }

    void Build388Stairs(bool aft)
    {
        Begin(aft?"A380 aft stair and rails":"A380 forward stair and rails",cabin,Vector3.zero);
        float a=aft?A388Seats.AftStart:A388Seats.FrontStart,b=aft?A388Seats.AftEnd:A388Seats.FrontEnd;
        float w=2*A388Seats.StairHalf(aft);
        const int steps=17;
        if(!aft){
            // Upper vestibule liner and satin wall rails. The lower deck
            // ceiling is split around the well, not across the stair flight.
            Grid(Liner388,20,10,(u,v)=>X388((u-.5f)*1.68f,3.481f+.112f*Mathf.Sin(u*Mathf.PI),Mathf.Lerp(a-.37f,11.31f,v)),true);
            for(int s=-1;s<=1;s+=2){
                Grid(Trim388,16,6,(u,v)=>X388(s*(.76f+.10f*v*v),Mathf.Lerp(.87f,3.49f,v),Mathf.Lerp(a-.37f,11.31f,u)),s>0);
                Box(Cove,X388(s*.743f,3.409f,9.56f),V(.038f,.053f,3.49f));
            }
            Box(Liner388,X388(0,2.171f,a-.383f),V(1.728f,2.65f,.044f));
        }
        for(int i=0;i<steps;i++){
            float u=(i+.5f)/steps,y=Mathf.Lerp(Airbus380.MainFloor,Airbus380.UpperFloor,(i+1)/(float)steps);
            float x=A388Seats.StairX(aft,u),z=Mathf.Lerp(a,b,u),depth=Mathf.Abs(b-a)/steps;
            var tread=X388(x,y-.081f,z);
            Box(Carpet388,tread,V(w,.161f,depth+.019f));
            Box(0xafafab,tread+V(0,.087f,aft?-depth*.46f:depth*.46f),V(w,.016f,.025f));
            foreach(int side in new[]{-1,1}){
                var edge=tread+V(side*(w*.5f-.019f),.11f,0);
                var top=edge+V(0,.89f,0);
                if(i%3==0||i==steps-1)Rod(Al,edge,top,.024f,20);
                if(!aft){
                    float h=.714f;
                    CastPanel(0xc0baae,tread+V(side*(w*.5f+.027f),.295f,0),V(.067f,h,depth+.012f),Quaternion.identity,.014f);
                    Box(Reading,tread+V(side*(w*.5f-.01f),.193f,0),V(.016f,.023f,.123f));
                }
                if(i<steps-1){
                    float u2=(i+1.5f)/steps;
                    Rod(0xb8bbc1,top,X388(A388Seats.StairX(aft,u2)+side*(w*.5f-.019f),
                        top.y+(Airbus380.UpperFloor-Airbus380.MainFloor)/steps,Mathf.Lerp(a,b,u2)),.038f,20);
                }
            }
        }
    }

    void Chair388(int i)
    {
        var seat=A388Seats.Seat(i);
        bool suite=seat.Cabin==A388Seats.Service.First,club=seat.Cabin==A388Seats.Service.Club,
            premium=seat.Cabin==A388Seats.Service.Premium;
        var rotation=Quaternion.Euler(0,seat.Yaw,0);
        Vector3 P(float a,float b,float c)=>V(seat.X,seat.Y,seat.Z)+rotation*V(a,b,c);
        float width=suite?.557f:club?.506f:premium?.478f:.454f;
        float height=club||suite?.724f:.674f;
        var rake=rotation*Quaternion.Euler(suite?-12:club?-11:-9,0,0);
        int cloth=suite?0x222d39:club?0x293a51:premium?0x404960:SeatBlue388;
        for(int side=-1;side<=1;side+=2){
            float x=side*width*.446f;
            // The lower deck narrows rapidly at the aft economy rows.
            // Keep the rail inboard of the lining at both ends of the foot.
            float rail=x;
            if(!seat.Upper&&Mathf.Abs(seat.X)>2.6f&&Airbus380.Station(seat.Z)>46){
                float room=Skin388(1,Airbus380.Station(seat.Z)+.30f,seat.Y,.135f).x;
                rail=Mathf.Sign(seat.X)*((side*seat.X>0?room:room-.30f)-Mathf.Abs(seat.X));
                if(Mathf.Abs(seat.X)+.23f<room)rail=x;
            }
            Rod(Al,P(rail,.029f,-.279f),P(rail,.028f,.326f),.019f,12);
            Rod(0x606c73,P(rail,.032f,.185f),P(x,.388f,.109f),.024f,13);
            CastPanel(Shell388Seat,P(x,.537f,.070f),V(.055f,.124f,.458f),rotation,.019f);
            CastPanel(0x2e3944,P(x,.605f,.091f),V(.064f,.033f,.428f),rotation,.017f);
        }
        WovenPad(cloth,P(0,.430f,.102f),rotation*Quaternion.Euler(-90,0,0),width,.456f,.116f,.043f,.008f);
        WovenPad(cloth,P(0,.757f,-.163f),rake,width,height,.135f,.041f,.009f,.041f);
        Upholstery(Shell388Seat,P(0,.740f,-.232f),rake,width-.016f,height+.023f,.058f,.039f,.007f,.041f);
        WovenPad(suite?0xe2ddd3:club?0x536375:0x405570,P(0,1.087f,-.163f),rake,width*.821f,.202f,.110f,.044f,.009f,.039f);
        if(suite||club){
            int hand=seat.X>0?1:-1;
            if(suite)FirstSuite388(seat);
            else{
                CastPanel(0xb3b4ae,P(hand*(width*.5f+.018f),.578f,.303f),V(.057f,1.091f,1.231f),rotation,.026f);
                CastPanel(0x626974,P(0,.136f,.722f),V(width,.227f,.366f),rotation,.053f);
                WovenPad(0x676c76,P(0,.279f,.724f),rotation*Quaternion.Euler(-90,0,0),width,.362f,.106f,.044f,.009f);
                CastPanel(0xb3b4ae,P(0,.664f,.949f),V(width,.952f,.067f),rotation,.029f);
                Box(0x555f6a,P(0,.962f,.926f),V(.266f,.141f,.038f),rotation);
            }
        }else{
            // A soft wrap crosses the headrest crown. Fold the hem below
            // the upholstery and leave the side bolsters uncovered.
            var head=P(0,1.087f,-.163f);
            Vector3 Drape(float u,float v){
                float t=v*Mathf.PI;
                float fold=.0028f*Mathf.Sin(6.283f*u*3.12f)*Mathf.Pow(Mathf.Abs(v-.5f)*2,3);
                return head+rake*V((u-.5f)*width*.607f,.012f+.095f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t)),.43f),
                    (.064f+fold)*Mathf.Sign(Mathf.Cos(t))*Mathf.Pow(Mathf.Abs(Mathf.Cos(t)),.49f));
            }
            Grid(premium?0xd3d6d3:0xe1e2df,7,12,Drape);
            for(int j=-1;j<=1;j+=2){
                var wing=head+rake*V(j*width*.361f,0,.039f);
                Upholstery(0x324653,wing,rake*Quaternion.Euler(0,-j*19,0),.082f,.171f,.075f,.028f,.003f);
                Box(0x303f53,P(.135f*j,.493f,.026f),V(.038f,.008f,.182f),Quaternion.Euler(0,-j*23,0));
                Box(0xb0b4b2,P(.102f*j,.499f,.109f),V(.041f,.011f,.055f),Quaternion.Euler(0,-j*23,0));
            }
            Box(0x243343,P(0,.366f,-.270f),V(width*.77f,.132f,.038f),rake);
            Box(0xa29170,P(0,.433f,-.275f),V(.203f,.062f,.009f),rake);
            Box(0xb37463,P(0,.452f,-.279f),V(.203f,.013f,.009f),rake);
            for(int j=-3;j<=3;j++)
                Rod(0x58606a,P(j*width*.115f,.421f,-.301f),P((j+.1f)*width*.115f,.313f,-.279f),.0034f,6);
            TrayMount(TrayPivot388(i));
            bool backed=false;
            float fore=seat.Z+Pitch388(seat);
            for(int j=i-1;j>=Mathf.Max(2,i-20);j--){
                var other=A388Seats.Seat(j);
                if(other.Upper==seat.Upper&&Mathf.Abs(other.X-seat.X)<.134f&&Mathf.Abs(other.Z-fore)<.025f){backed=true;break;}
            }
            if(!backed){
                // A floor mounted shell carries the screen at bulkheads.
                CastPanel(Shell388Seat,P(0,.565f,Pitch388(seat)-.22f),V(width-.01f,1.125f,.103f),rake,.027f);
                Box(0x687781,P(0,.072f,Pitch388(seat)-.157f),V(width-.032f,.121f,.129f),rotation);
            }
        }
        // Seat ID on the arm end rather than painted across the headrest.
        Legend(seat.Label,P(.446f*width,.54f,-.161f),.0125f,0x444e56,0,(int)seat.Yaw);
        float screen=suite?.424f:club?.289f:premium?.262f:.229f;
        Vector3 view=P(0,suite?1.016f:club?.966f:.904f,suite?.899f:club?.892f:Pitch388(seat)-.344f);
        var square=rotation*Quaternion.Euler(suite||club?8:-9,0,0);
        CastPanel(0x616c73,view+square*V(0,0,.020f),V(screen+.034f,screen*.5625f+.032f,.032f),square,.013f);
        Box(0x161f2d,view,V(screen,screen*.5625f,.006f),square);
        if(!suite&&!club){
            Vector3 Bezel(float x,float y,float z)=>view+square*V(x,y,z);
            float edge=screen*.5f+.039f;
            Box(0x35414c,Bezel(edge,0,.014f),V(.043f,.143f,.027f),square);
            Box(0x81898c,Bezel(edge,.028f,-.001f),V(.020f,.010f,.004f),square);
            Box(0x121a26,Bezel(edge,.028f,-.004f),V(.016f,.006f,.003f),square);
            Rod(0x141d24,Bezel(edge,-.022f,.002f),Bezel(edge,-.022f,-.006f),.007f,10);
            Box(0x86bc93,Bezel(edge,.051f,-.002f),V(.012f,.003f,.003f),square);
            Box(0x495257,Bezel(0,0,.045f),V(.201f,.105f,.031f),square);
        }
        RecordDisplay(i,view,square,screen);
    }

    void Service388()
    {
        void Lav(bool upper,float x,float d,int direction,bool wide=false)
        {
            Begin("A380 lavatory",decks388[upper?1:0],Vector3.zero);
            Lav77w(x,d,direction,wide,X388(x,Airbus380.Floor(upper),d));
        }
        void Kitchen(bool upper,float x,float d,int direction,int carts)
        {
            Begin("A380 galley carts, ovens and lockers",decks388[upper?1:0],Vector3.zero);
            Galley77w(x,d,carts,direction,X388(x,Airbus380.Floor(upper),d));
        }
        foreach(int side in new[]{-1,1}){
            Lav(false,side*2.23f,7.43f,-90*side);
            Lav(false,side*2.54f,30.41f,-90*side);
            Lav(false,side*2.54f,31.62f,-90*side,side<0);
            Lav(false,side*2.43f,52.42f,-90*side);
            Lav(false,side*2.29f,54.54f,-90*side);
            Lav(true,side*2.02f,12.41f,-90*side);
            Lav(true,side*2.29f,39.44f,-90*side);
            Lav(true,side*2.19f,48.62f,-90*side);
            Kitchen(false,side*2.18f,15.31f,-90*side,3);
            Kitchen(false,side*2.38f,44.04f,-90*side,3);
            Kitchen(false,side*2.18f,55.36f,-90*side,3);
            Kitchen(true,side*2.16f,20.04f,-90*side,3);
            Kitchen(true,side*2.27f,40.88f,-90*side,2);
        }
        Lav(true,2.19f,21.49f,-90);
        Kitchen(false,0,32.01f,180,4);
        Kitchen(true,0,38.38f,0,4);
        for(int i=0;i<Airbus380.ExitCount;i++){
            var deck=decks388[Airbus380.Upper(i)?1:0];
            int s=Airbus380.Side(i);
            Begin("A380 boarding threshold "+Airbus380.Doors[i],deck,Vector3.zero);
            var jamb=EntryJamb388(i);
            CastPanel(0x545d62,jamb+V(s*.022f,0,0),V(.049f,.236f,.123f),Quaternion.identity,.017f);
            CastPanel(0xc6c8bb,jamb-V(s*.006f,.017f,0),V(.018f,.054f,.088f),Quaternion.identity,.009f);
            Legend("CLOSE",jamb+V(-s*.007f,.062f,0),.018f,0xfffada,0,s*90);
            Legend(Airbus380.Doors[i],jamb+V(-s*.007f,-.079f,0),.018f,0xfffada,0,s*90);
            float station=Airbus380.DoorStation(i),height=Airbus380.Sill(i);
            // Follow the sill along the curved fuselage. At the upper deck
            // the lintel is considerably farther inboard than the floor.
            for(int k=0;k<10;k++){
                float d=station+(.1f*k-.45f)*Airbus380.DoorWidth(i);
                var lip=Skin388(s,d,height-.013f);
                CastPanel(0xa3aaaa,lip-V(s*.292f,0,0),V(.532f,.044f,Airbus380.DoorWidth(i)*.10f),Quaternion.identity,.003f);
            }
            var sign=Skin388(s,station,height+Airbus380.DoorHeight(i)+.072f);
            sign.x-=s*.169f;
            CastPanel(0x334541,sign,V(.027f,.10f,.263f),Quaternion.identity,.012f);
            Legend("EXIT",sign-V(s*.014f,0,0),.046f,0xb9e4c1,0,s*90);
        }
    }
}
