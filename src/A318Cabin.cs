using UnityEngine;

internal sealed partial class Jet
{
    const int A318Hide=0x11d2e4d;

    void A318Cabin()
    {
        Paint(A318Hide).SetFloat("_Glossiness",.345f);
        const float front=16.54f,end=-3.705f;
        const float start=15.32f,stop=-2.94f,run=start-stop,mid=(start+stop)*.5f;
        Box(0x485163,V(0,-.505f,(front+end)*.5f),V(3.66f,.05f,front-end));
        Box(0x24324a,V(0,-.477f,mid),V(.57f,.006f,run));
        Box(0x4b5062,V(0,-.59f,16.782f),V(.784f,.061f,.641f),Quaternion.Euler(25,0,0));
        Box(0x404657,V(0,-.839f,17.326f),V(1.93f,.058f,.712f));
        for(int s=-1;s<=1;s+=2){
            Box(0x485163,V(1.027f*s,-.505f,16.97f),V(1.27f,.05f,.86f));
            Box(0xc3cdad,V(.275f*s,-.471f,mid),V(.011f,.005f,run));
            Box(0x8894a7,V(.25f*s,-.472f,mid),V(.004f,.003f,run));
            Box(0xc3cdad,V(.875f*s,-.475f,A318Seats.Exit),V(1.185f,.005f,.013f));
            foreach(float z in new[]{A318Seats.FrontDoor,A318Seats.RearDoor})
                Box(0x737e8a,V(1.063f*s,-.477f,z),V(1.424f,.005f,.795f));
        }
        CeoCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<A318Seats.Rows;row++){
                int count=A318Seats.Columns(row,s);
                if(count==0)continue;
                bool first=row<2;
                float pitch=first?.722f:.5f,z=A318Seats.Row(row);
                Box(Steel,V(1.06f*s,-.141f,z),V(first?1.303f:1.364f,.054f,.085f));
                for(int n=0;n<count;n++){
                    int id=A318Seats.First(row)+(row==A318Seats.ShortRow?n:2*n+(s>0?1:0));
                    A318Seats.Seat(id,out float x,out float station);
                    Armrest(x-s*pitch*.5f,z,first,n==0,false);
                    CabinSeat(x,station,first?.575f:.449f,first);
                    if(n==count-1)Armrest(x+s*pitch*.5f,z,first,false,true);
                    if(first)AcfBusinessTrim(x,z);
                    if(A318Seats.HasTray(id))ErTrayMount(x,z);
                }
            }
        }
        Begin("A318 service modules",cabin,Vector3.zero);
        A318Stations();
        BuildCabinShades();
        BuildErTrays();
        A320FlightDeck();
    }

    void A318Headrest(Vector3 origin,Quaternion lean,float width,bool first)
    {
        // One continuous piece of cloth over the head pad and down the
        // aft face, with a stitched hem and small two-tone woven chevrons.
        Vector3 Cover(float u,float v){
            float x=2*u-1;
            float t=Mathf.Clamp01((v-.25f)*2)*Mathf.PI;
            float y=.688f+.052f*Mathf.Sin(t)-.008f*x*x-
                .38f*Mathf.Max(0,.25f-v)-.23f*Mathf.Max(0,v-.75f);
            float d=.033f+.104f*Mathf.Cos(t)-.003f*x*x;
            return origin+lean*V(x*width*.313f,y-.328f,d);
        }
        Grid(0xf1f0e9,8,12,Cover);
        int accent=first?0xa88b55:0xb52238;
        var lift=lean*V(0,0,.0013f);
        Grid(accent,8,1,(u,v)=>Cover(u,.019f+.039f*v)+lift);
        for(int k=0;k<6;k++){
            float a=.046f+.154f*k;
            Grid(accent,2,1,(u,v)=>Cover(a+.137f*u,.094f+.067f*v+.067f*Mathf.Abs(2*u-1))+lift);
        }
        Grid(accent,8,1,(u,v)=>Cover(u,.923f+.044f*v)-lift);
    }

    void A318Stations()
    {
        for(int s=-1;s<=1;s+=2){
            CeoBulkheads(s);
            AcfExitFittings(s,A318Seats.Exit,false);
        }
        Galley(1,A318Seats.FrontGalley,1);
        AcfWashroom(-1,16.787f,17.39f,1);
        CeoJumpseat(-.625f,16.787f);
        CeoJumpseat(-1.096f,16.787f);
        Box(0xdbe1e6,V(0,1.534f,17.229f),V(1.27f,.186f,.04f));
        Legend("FLIGHT DECK",V(0,1.515f,17.206f),.043f,Dark);

        // The second washroom replaces 19DEF, with its door facing
        // the longitudinal aisle. G2 and lavatory 3 are aft of the doors.
        const float wall=A318Seats.RearPartition;
        AcfWashroom(1,wall,A318Seats.RearLav,2);
        AcfWashroom(-1,-3.692f,-2.963f,3);
        Galley(-1,A318Seats.RearGalley,1);
        Box(0xdeddd5,V(-1.029f,.197f,wall),V(1.355f,1.354f,.04f));
        Box(0xdeddd5,V(-.785f,1.141f,wall),V(.867f,.534f,.04f));
        Box(0x263958,V(-.361f,.462f,wall),V(.026f,1.876f,.049f));
        CeoJumpseat(-.606f,wall-.021f);
        // Aft interphone cradle, handset, call selector and speaker.
        var panel=V(-1.048f,.573f,wall-.048f);
        Box(0x617180,panel,V(.277f,.438f,.055f));
        Box(Marker,panel-V(0,0,.029f),V(.259f,.419f,.008f));
        Box(Dark,panel+V(.055f,.013f,-.067f),V(.053f,.207f,.044f));
        for(int s=-1;s<=1;s+=2)
            Box(Dark,panel+V(.055f,.013f+s*.1f,-.061f),V(.08f,.063f,.067f));
        for(int j=0;j<8;j++)
            Box(Dark,panel+V(-.063f,.079f-j*.012f,-.035f),V(.069f,.005f,.004f));
        for(int j=0;j<4;j++)
            Box(j==0?Annun:Al,panel+V(-.085f+.056f*j,-.172f,-.037f),V(.036f,.022f,.01f));
        Legend("CABIN",panel+V(-.043f,.157f,-.035f),.027f);
        Box(0xdeddd5,V(0,.483f,-3.562f),V(.764f,1.926f,.05f));
        Box(0xdeddd5,V(0,1.552f,-3.562f),V(1.25f,.212f,.05f));
        Box(Marker,V(0,.723f,-3.531f),V(.548f,.126f,.018f));
        Legend("CREW ONLY",V(0,.723f,-3.519f),.047f,Letter,0,180);
    }
}
