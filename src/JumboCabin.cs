using UnityEngine;

internal sealed partial class Jet
{
    const float JMain=JumboSeats.Main,JUpper=JumboSeats.Upper;
    const int JWall=0xe3e2dd,JSeal=0x68727e,JCase=0xb7bcc1,JInk=0x242c40;
    float JZ(float station)=>JumboZ(station);
    Vector3 JPt(float x,float y,float station)=>V(x,y,JZ(station));

    void JumboCabin()
    {
        JumboTextiles();
        Begin("747 carpet and deck",cabin,Vector3.zero);
        JumboCabinFloor(false);
        JumboCabinFloor(true);
        JumboTexturedFlush();
        Begin("747 stairway",cabin,Vector3.zero);
        JumboStairs();
        JumboTexturedFlush();
        Begin("747 cabin furniture",cabin,Vector3.zero);
        JumboMonuments();
        upperCabin=Begin("747 crown",cabin,Vector3.zero);
        JumboCrown(false);
        Begin("747 upper crown",cabin,Vector3.zero);
        JumboCrown(true);
        var mainSeats=Begin("747 main seating",cabin,Vector3.zero);
        var topSeats=Begin("747 upper seating",cabin,Vector3.zero);
        // Each bank has its own bounds. Keep the long aft room split so a
        // forward view does not submit all 299 seat meshes or their IFE.
        void Room(string name,int first,int end)
        {
            Begin(name,first>=JumboSeats.UpperStart?topSeats:mainSeats,Vector3.zero);
            for(int i=first;i<end;i++){
                JumboSeats.Seat(i,out float x,out float z);
                if(i<JumboSeats.PlusStart||i>=JumboSeats.UpperStart)JumboPod(i,x,z);
                else JumboCoach(i,x,z);
            }
            JumboTexturedFlush();
        }
        if(intercontinental){
            IntercontinentalRoom("First 1-3",mainSeats,2,10);
            IntercontinentalRoom("Business 4-11",mainSeats,10,58);
            IntercontinentalRoom("Premium economy 22-25",mainSeats,58,90);
            IntercontinentalRoom("Economy 16-33",mainSeats,90,188);
            IntercontinentalRoom("Economy 34-43",mainSeats,188,288);
            IntercontinentalRoom("Economy 44-49",mainSeats,288,334);
            IntercontinentalRoom("Upper business 81-88",topSeats,334,366);
            return;
        }
        Room("First 1-5",2,16);
        Room("Club 12-14",16,34);
        Room("Club 17-20",34,66);
        Room("World Traveller Plus 28-31",66,96);
        Room("World Traveller 33-36",96,136);
        Room("World Traveller 39-45",136,199);
        Room("World Traveller 46-55",199,281);
        Room("Upper Club 60-64",281,301);
    }

    void JumboTexturedFlush()
    {
        cockpitFinish=true;Flush();cockpitFinish=false;
    }

    void JumboCabinFloor(bool upper)
    {
        float y=upper?JUpper:JMain,thickness=upper?.118f:.058f;
        float Width(float d)=>Mathf.Min(JumboWidth(d,y),JumboWidth(d,y-thickness))-.079f;
        void Slab(float start,float end,float lo,float hi)
        {
            int n=Mathf.CeilToInt((end-start)/.48f);
            for(int i=0;i<n;i++){
                float d=Mathf.Lerp(start,end,i/(float)n),e=Mathf.Lerp(start,end,(i+1f)/n);
                float w=Width(d),v=Width(e);
                Vector3 a=JPt(Mathf.Max(-w,lo),y,d),b=JPt(Mathf.Min(w,hi),y,d),
                    c=JPt(Mathf.Min(v,hi),y,e),f=JPt(Mathf.Max(-v,lo),y,e);
                Vector3 down=Vector3.down*thickness;
                Panel(JCarpet,a,b,c,f);
                Panel(JWall,f+down,c+down,b+down,a+down);
                Panel(JSeal,a,f,f+down,a+down,true);
                Panel(JSeal,b,c,c+down,b+down,true);
                // The side lining is set in from the shell along its local
                // normal. Close the short return at each floor edge even
                // as the aft waterline and the upper wall start to curve.
                for(int s=-1;s<=1;s+=2){
                    if((s<0&&lo>-4)||(s>0&&hi<4))continue;
                    Vector3 Edge(float t,float width)=>JPt(s*(width-.035f),y+.001f,t);
                    Vector3 Liner(float t)=>JPt(s*(JumboWidth(t,y+.051f)-.078f),y+.051f,t);
                    Panel(JCase,Edge(d,w),Edge(e,v),Liner(e),Liner(d),true);
                }
            }
        }
        if(upper){
            Slab(9,19.44f,-4,4);
            Slab(19.44f,22.12f,-4,-1.227f);
            Slab(19.44f,22.12f,-.333f,4);
            Slab(22.12f,26.35f,-4,4);
            foreach(float d in new[]{19.44f,22.12f})
                Box(JCase,JPt(-.78f,y-.061f,d),V(.899f,.121f,.014f));
        }else Slab(2.10f,59.25f,-4,4);

        void Stripe(float a,float b,float u,float v,float w,int c,float h)
        {
            Panel(c,JPt(u-w,y+h,a),JPt(u+w,y+h,a),JPt(v+w,y+h,b),JPt(v-w,y+h,b));
        }
        void Aisle(float a,float b,float from,float to,float radius)
        {
            Stripe(a,b,from,to,radius,JAisle,.002f);
            for(int s=-1;s<=1;s+=2)
                Stripe(a,b,from+s*radius,to+s*radius,.006f,0xb2b69e,.003f);
        }
        if(upper)Aisle(9,25.54f,0,0,.246f);
        else{
            Aisle(2.26f,3.4f,0,0,.244f);
            for(int s=-1;s<=1;s+=2){
                Panel(JAisle,JPt(0,y+.002f,3.4f),JPt(s*.244f,y+.002f,3.4f),
                    JPt(s*1.473f,y+.002f,6.54f),JPt(s*1.007f,y+.002f,6.54f),true);
                Stripe(3.4f,6.54f,s*.244f,s*1.473f,.006f,0xb2b69e,.003f);
                Aisle(6.54f,9.5f,s*1.24f,s*1.24f,.233f);
                Aisle(9.5f,10.6f,s*1.24f,s*1.45f,.247f);
                Aisle(10.6f,30.20f,s*1.45f,s*1.45f,.247f);
                Aisle(30.2f,31.24f,s*1.45f,s*1.35f,.248f);
                Aisle(31.24f,34.96f,s*1.35f,s*1.35f,.248f);
                Aisle(34.96f,35.39f,s*1.35f,s*1.28f,.245f);
                Aisle(35.39f,58.15f,s*1.28f,s*1.28f,.245f);
            }
        }
        foreach(float d in upper?new[]{15.45f}:new[]{9.50f,18.8f,30.61f,40.74f,55.14f}){
            float w=Width(d)-.085f;
            for(int s=-1;s<=1;s+=2){
                float begin=upper?.266f:1.60f;
                Box(0xb9c1a5,JPt((begin+w)*.5f*s,y+.004f,d),V(w-begin,.005f,.015f));
                Box(JSeal,JPt((w-.078f)*s,y+.003f,d),V(.174f,.009f,.964f));
                for(int j=0;j<3;j++)Box(0xb9bec3,JPt((w-.03f-j*.047f)*s,y+.009f,d),V(.013f,.004f,.89f));
            }
        }
    }

    void JumboStairs()
    {
        const float x=JumboSeats.StairX,a=JumboSeats.StairStart,b=JumboSeats.StairEnd;
        const int steps=14;
        float run=(b-a)/steps,rise=(JUpper-JMain)/steps;
        for(int j=0;j<steps;j++){
            float d=a+run*j,h=JMain+rise*(j+1);
            Box(JCase,JPt(x,h-rise*.5f,d+.009f),V(.847f,rise,.021f));
            Box(JCarpet,JPt(x,h-.015f,d+run*.5f),V(.841f,.03f,run));
            Box(0xbab7a8,JPt(x,h-.009f,d),V(.844f,.024f,.032f));
            Box(0x3c434b,JPt(x,h+.004f,d+.017f),V(.834f,.004f,.009f));
            if(j%2==0)for(int s=-1;s<=1;s+=2)
                Box(Reading,JPt(x+s*.359f,h-.089f,d-.003f),V(.063f,.019f,.006f));
        }
        // The underside is closed. Landing rails turn away from the head
        // of the stairs; no rail or soffit crosses the route at the top.
        Panel(JSeal,JPt(x-.432f,JMain,a),JPt(x+.432f,JMain,a),
            JPt(x+.432f,JUpper-.23f,b),JPt(x-.432f,JUpper-.23f,b),true);
        for(int s=-1;s<=1;s+=2){
            float side=x+s*.435f;
            for(int k=-1;k<=1;k+=2){
                float u=side+k*.012f;
                Panel(k*s>0?JWall:0xd1cfc6,JPt(u,JMain,a),JPt(u,JMain,b),
                    JPt(u,JUpper+.82f,b),JPt(u,JUpper+.82f,a),true);
            }
            Box(JCase,JPt(side,(JMain+JUpper+.82f)*.5f,a),V(.029f,JUpper+.82f-JMain,.026f));
            Box(JCase,JPt(side,(JMain+JUpper+.82f)*.5f,b),V(.029f,JUpper+.82f-JMain,.026f));
            Box(JInk,JPt(side,JUpper+.826f,(a+b)*.5f),V(.05f,.035f,b-a+.03f));
            float hand=x+s*.374f;
            Rod(Al,JPt(hand,JMain+.926f,a),JPt(hand,JUpper+.926f,b),.022f,12);
            // Rounded rail returns finish at the walls instead of leaving
            // exposed ends in the lower entrance or the upper landing.
            foreach(float end in new[]{a,b}){
                float h=(end==a?JMain:JUpper)+.926f;
                Rod(Al,JPt(hand,h,end),JPt(side,h,end),.021f,10);
                Ball(Al,JPt(hand,h,end),V(.022f,.022f,.022f),8);
            }
            Rod(0x313641,JPt(side,JUpper+.917f,a),JPt(side,JUpper+.917f,b),.024f,12);
            for(int i=0;i<=4;i++){
                float d=Mathf.Lerp(a,b,i*.25f),y=Mathf.Lerp(JMain,JUpper,i*.25f);
                Rod(Al,JPt(hand,y+.921f,d),JPt(side,y+.86f,d),.013f,8);
                Rod(Al,JPt(side,JUpper+.826f,d),JPt(side,JUpper+.917f,d),.012f,8);
            }
        }
        // Guard the forward edge of the well above the lower entrance.
        Box(JWall,JPt(x,JUpper+.398f,19.445f),V(.893f,.812f,.036f));
        Box(JInk,JPt(x,JUpper+.813f,19.445f),V(.92f,.036f,.051f));
        Box(JWall,JPt(x,1.856f,19.447f),V(.876f,.373f,.033f));
        Box(JInk,JPt(x,JMain+2.15f,19.43f),V(.894f,.142f,.052f));
        Legend("UPPER DECK",JPt(x,JMain+2.15f,19.402f),.047f,Letter,0,180);
        for(int s=-1;s<=1;s+=2){
            var p=JPt(x+s*.351f,1.668f,19.399f);
            Rod(Reading,p-V(0,.025f,0),p+V(0,.021f,0),.0035f,6);
            for(int k=-1;k<=1;k+=2)Rod(Reading,p+V(.018f*k,.004f,0),p+V(0,.023f,0),.0035f,6);
        }
        Box(JInk,JPt(x,JUpper+.529f,19.468f),V(.67f,.127f,.017f));
        Legend("MAIN DECK",JPt(x,JUpper+.529f,19.479f),.044f);
    }
}
