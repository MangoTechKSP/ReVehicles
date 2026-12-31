using UnityEngine;

internal sealed partial class Jet
{
    const int Liner388=0xd1cec3,Carpet388=0x404951,Trim388=0xbcb8a9,SeatBlue388=0x23354d,Shell388Seat=0xb9b6ad;
    readonly Transform[] decks388=new Transform[2];

    void Cabin388()
    {
        displays=new SeatDisplay[A388Seats.Capacity];
        for(int d=0;d<2;d++){
            bool upper=d==1;
            float floor=Airbus380.Floor(upper),start=upper?11.30f:6.55f,end=upper?54.21f:56.63f;
            decks388[d]=Begin(upper?"A380 upper passenger deck":"A380 main passenger deck",cabin,Vector3.zero);
            for(float a=start;a<end;a+=.69f){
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
                    Grid(Trim388,6,hatchEnd,(u,v)=>Skin388(side,Mathf.Lerp(a,b,u),Mathf.Lerp(floor+.011f,lowerY,v),.108f),side>0);
                    Grid(Liner388,6,hatchEnd,(u,v)=>Skin388(side,Mathf.Lerp(a,b,u),Mathf.Lerp(upperY,floor+2.21f,v),.125f),side>0);
                    Box(Diffuser,X388(side*(strip+.262f),floor+2.083f,mid),V(.084f,.023f,b-a-.015f));
                    Box(0x737f85,X388(side*(outer-.093f),floor+.118f,mid),V(.042f,.049f,b-a));
                    if(upper&&mid>=14.21f&&mid<=52.39f)
                        CastPanel(0xadafa8,X388(side*Mathf.Min(outer-.158f,2.837f),floor+.453f,mid),
                            V(.33f,.785f,b-a-.013f),Quaternion.identity,.041f);
                }
                if(gap==0)Grid(Liner388,19,3,(u,v)=>{
                    float x=(u-.5f)*Mathf.Min(2*outer-1,4.56f);
                    return X388(x,floor+2.407f-.082f*x*x,Mathf.Lerp(a,b,v));
                },true);
            }
            for(int side=-1;side<=1;side+=2){
                CabinWindowBand388(side,d,start,end,floor);
                foreach(float station in windowStations388[d]){
                    if(station<start||station>end)continue;
                    CabinPane388(side,station,floor+1.114f);
                }
                for(float station=upper?13.63f:8.25f;station<end-2;station+=1.15f){
                    bool skip=false;
                    for(int i=0;i<Airbus380.ExitCount;i++)
                        if(Airbus380.Upper(i)==upper&&Mathf.Abs(station-Airbus380.DoorStation(i))<1.16f){skip=true;break;}
                    if(!skip)CabinBin388(side,station,floor,upper);
                }
            }
            int from=upper?A388Seats.UpperStart:2,to=upper?A388Seats.Capacity:A388Seats.UpperStart;
            for(int i=from;i<to;i+=23){
                Begin("A380 seats "+A388Seats.Seat(i).Label,decks388[d],Vector3.zero);
                for(int j=i;j<Mathf.Min(to,i+23);j++)Chair388(j);
            }
        }
        Build388Stairs(false);Build388Stairs(true);
        Service388();
        Deck388();
        Flush();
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
            return Skin388(side,station+c*.171f*scale/norm,height+s*.236f*scale/norm,inset);
        }
        Grid(Liner388,27,6,(u,v)=>Vector3.Lerp(Edge(u,1.34f,.130f,true),Edge(u,.91f,.066f),v),side>0);
        Grid(0x969a90,25,4,(u,v)=>Edge(u,.92f-.092f*v,Mathf.Lerp(.075f,.056f,v)),side>0);
        Grid(0x6d8a9c,25,6,(u,v)=>Edge(u,.83f*(1-v)+.001f,.056f),side>0);
        var handle=Skin388(side,station,height+.236f,.172f);
        Rod(Trim388,handle+V(0,0,-.074f),handle+V(0,0,.074f),.012f,13);
    }

    void CabinBin388(int side,float station,float floor,bool upper)
    {
        float z=Airbus380.Z(station),x=upper?1.723f:1.733f;
        float hinge=floor+2.026f,drop=upper?.319f:.385f;
        Vector3 Front(float u,float v)=>V(side*(x+.265f*u*u),hinge-drop*u,z+(v-.5f)*1.126f);
        var latch=Front(.761f,.50f);
        float back=Skin388(side,station,hinge+.089f,.138f).x;
        ShelfLeaf(side,z,.563f,100,16,Front,latch,()=>{
            Grid(Liner388,15,7,Front,side<0);
            CastPanel(0x909994,latch,V(.042f,.068f,.265f),Quaternion.Euler(0,0,side*21),.012f);
        },structure:new Vector2(back,hinge+.089f));
        float lip=Front(1,.5f).x;
        Box(Trim388,V((lip+back)*.5f,hinge-drop-.021f,z),V(Mathf.Abs(back-lip),.064f,1.123f));
    }

    void Build388Stairs(bool aft)
    {
        Begin(aft?"A380 aft stair and rails":"A380 forward stair and rails",cabin,Vector3.zero);
        float a=aft?A388Seats.AftStart:A388Seats.FrontStart,b=aft?A388Seats.AftEnd:A388Seats.FrontEnd;
        float w=2*A388Seats.StairHalf(aft);
        const int steps=17;
        for(int i=0;i<steps;i++){
            float u=(i+.5f)/steps,y=Mathf.Lerp(Airbus380.MainFloor,Airbus380.UpperFloor,(i+1)/(float)steps);
            float x=A388Seats.StairX(aft,u),z=Mathf.Lerp(a,b,u),depth=Mathf.Abs(b-a)/steps;
            var tread=X388(x,y-.081f,z);
            Box(Carpet388,tread,V(w,.161f,depth+.019f));
            Box(0xafafab,tread+V(0,.087f,aft?-depth*.46f:depth*.46f),V(w,.016f,.025f));
            foreach(int side in new[]{-1,1}){
                var edge=tread+V(side*(w*.5f-.019f),.11f,0);
                var top=edge+V(0,.89f,0);
                if(i%3==0)Rod(Al,edge,top,.024f,20);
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
            Rod(Al,P(x,.029f,-.279f),P(x,.028f,.326f),.019f,12);
            Rod(0x606c73,P(x,.032f,.185f),P(x,.388f,.109f),.024f,13);
            CastPanel(Shell388Seat,P(x,.537f,.070f),V(.055f,.124f,.458f),rotation,.019f);
            CastPanel(0x2e3944,P(x,.605f,.091f),V(.064f,.033f,.428f),rotation,.017f);
        }
        WovenPad(cloth,P(0,.430f,.102f),rotation*Quaternion.Euler(-90,0,0),width,.456f,.116f,.043f,.008f);
        WovenPad(cloth,P(0,.757f,-.163f),rake,width,height,.135f,.041f,.009f,.041f);
        Upholstery(Shell388Seat,P(0,.740f,-.232f),rake,width-.016f,height+.023f,.058f,.039f,.007f,.041f);
        WovenPad(suite?0xe2ddd3:club?0x536375:0x405570,P(0,1.087f,-.163f),rake,width*.821f,.202f,.110f,.044f,.009f,.039f);
        if(suite||club){
            int hand=seat.X>0?1:-1;
            var panelTint=suite?0x646d76:0xb3b4ae;
            CastPanel(panelTint,P(hand*(width*.5f+.026f),.578f,.321f),V(.071f,1.091f,suite?1.442f:1.263f),rotation,.061f);
            CastPanel(suite?0x6a5953:0x878783,P(0,.267f,.782f),V(width+.079f,.166f,.427f),rotation,.065f);
            CastPanel(panelTint,P(0,.738f,.960f),V(width+.118f,.445f,.077f),rotation,.053f);
        }else{
            CastPanel(Shell388Seat,P(0,.581f,-.280f),V(width*.902f,.213f,.024f),rake,.023f);
            Rod(0x5e6871,P(-.053f,.699f,-.305f),P(.053f,.699f,-.305f),.010f,11);
            for(int j=-2;j<=2;j++)
                Rod(0x3c4f63,P(j*width*.151f,.421f,-.312f),P((j+.1f)*width*.151f,.337f,-.279f),.005f,7);
        }
        Legend(seat.Label,P(0,1.157f,-.231f),.026f,0xd6d8d4,0,(int)seat.Yaw);
        float screen=suite?.424f:club?.289f:premium?.262f:.229f;
        Vector3 view=P(0,suite?1.016f:club?.966f:.904f,suite?.922f:club?.838f:premium?.633f:.450f);
        var square=rotation*Quaternion.Euler(suite||club?8:-9,0,0);
        CastPanel(0x616c73,view+square*V(0,0,.020f),V(screen+.034f,screen*.5625f+.032f,.032f),square,.013f);
        Box(0x161f2d,view,V(screen,screen*.5625f,.006f),square);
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
            var point=EntrySill388(i);
            var deck=decks388[Airbus380.Upper(i)?1:0];
            int s=Airbus380.Side(i);
            Begin("A380 boarding threshold "+Airbus380.Doors[i],deck,Vector3.zero);
            var threshold=point-V(s*.26f,.013f,0);
            CastPanel(0xa3aaaa,threshold,V(.536f,.044f,.998f),Quaternion.identity,.016f);
            Legend("EXIT",point+V(-s*.18f,1.99f,0),.05f,0xb9e4c1,0,s*90);
        }
    }
}
