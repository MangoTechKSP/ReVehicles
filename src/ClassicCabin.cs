using UnityEngine;

internal sealed partial class Jet
{
    const int ClassicHide=0x127333c, ClassicCover=0x146555c;
    void ClassicCabin()
    {
        Paint(ClassicHide).SetFloat("_Glossiness",.38f);
        Paint(ClassicCover).SetFloat("_Glossiness",.32f);
        const float front=16.54f, rear=ClassicSeats.RearGalley-.50f;
        Box(0x3e4650,V(0,-.505f,(front+rear)/2),V(3.66f,.05f,front-rear));
        Box(0x252d35,V(0,-.477f,.08f),V(.574f,.006f,31.94f));
        Box(0x4b5062,V(0,-.59f,16.782f),V(.784f,.061f,.641f),Quaternion.Euler(25,0,0));
        Box(0x404657,V(0,-.839f,17.326f),V(1.93f,.058f,.712f));
        for(int s=-1;s<=1;s+=2){
            Box(0x3e4650,V(s*1.027f,-.505f,16.97f),V(1.27f,.05f,.86f));
            Box(0xc5cca8,V(s*.273f,-.47f,.08f),V(.012f,.005f,31.94f));
            foreach(float z in new[]{7.38f,-4.41f}){
                Box(0xbfc8a4,V(.856f*s,-.475f,z),V(1.157f,.005f,.014f));
                Box(0xbfc8a4,V(1.427f*s,-.475f,z<0?-4.067f:7.306f),V(.014f,.005f,z<0?.674f:.138f));
            }
        }
        CeoCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<ClassicSeats.Rows;row++){
                int count=ClassicSeats.Columns(row,s);
                bool premium=row<4;
                float pitch=premium?.722f:.5f,z=ClassicSeats.Row(row);
                float inner=row==8&&s>0?.804f:premium?.348f:.304f;
                Box(Steel,V(s*(inner+pitch*count*.5f),-.139f,z),V(pitch*count-.105f,.05f,.092f));
                int n=0;
                for(int id=ClassicSeats.First(row);id<ClassicSeats.First(row+1);id++){
                    ClassicSeats.Seat(id,out float x,out float station);
                    if(s*x<0)continue;
                    Armrest(x-s*pitch*.5f,z,premium,n==0,false);
                    CabinSeat(x,station,premium?.586f:.449f,premium);
                    if(++n==count)Armrest(x+s*pitch*.5f,z,premium,false,Mathf.Abs(x)>1.4f);
                    if(premium)AcfBusinessTrim(x,z);
                    if(ClassicSeats.HasTray(id))ErTrayMount(x,z);
                }
            }
        }
        Begin("A321 classic service modules",cabin,Vector3.zero);
        Galley(1,ClassicSeats.FrontGalley,1);
        AcfWashroom(-1,16.787f,17.39f,1);
        CeoJumpseat(-.625f,16.787f);
        CeoJumpseat(-1.096f,16.787f);
        Box(0xdbe1e6,V(0,1.534f,17.229f),V(1.27f,.186f,.04f));
        Legend("FLIGHT DECK",V(0,1.515f,17.206f),.043f,Dark);
        for(int s=-1;s<=1;s+=2){
            CeoBulkheads(s);
            AcfExitFittings(s,ClassicSeats.ForwardExit,true);
            AcfExitFittings(s,ClassicSeats.AftExit,true);
        }
        // The D2 inboard and D3 outboard stations are both starboard.
        Box(Tray,V(.55f,.232f,6.741f),V(.449f,1.424f,.068f));
        CeoJumpseat(.55f,6.707f);
        AcfThirdStation(1,-3.463f);
        // Two port lavatories and one starboard. The second galley opens
        // onto the rear entry opposite the full-width aft galley.
        AcfWashroom(-1,-14.122f,ClassicSeats.RearLav,2);
        AcfWashroom(-1,ClassicSeats.RearPartition,-14.124f,3);
        AcfWashroom(1,-14.122f,ClassicSeats.RearLav,4);
        Galley(1,-14.645f,1);
        Galley(-1,ClassicSeats.RearGalley);
        CeoJumpseat(-.647f,ClassicSeats.RearPartition);
        // Fold-down position on the inboard end of the galley return.
        Box(Tray,V(.542f,.214f,-14.864f),V(.451f,1.388f,.052f));
        Box(Steel,V(.542f,.937f,-14.774f),V(.414f,.065f,.182f));
        CeoJumpseat(.542f,-14.89f);
        BuildCabinShades();
        BuildErTrays();
        var saved=cabin;
        cabin=Begin("A321 flight deck",saved,DeckOffset);
        cockpitFinish=true;
        AirbusDeck();
        cabin=saved;
    }

    void ClassicLockers(int s)
    {
        // Keep each door surround clear of the hinged fixed-shelf covers.
        void Run(float high,float low,int count){
            float length=(high-low)/count;
            for(int i=0;i<count;i++)CeoLocker(s,high-length*(i+.5f),length-.009f,i%4==1);
        }
        Run(15.202f,ClassicSeats.Divider+.028f,3);
        Run(ClassicSeats.Divider-.028f,7.65f,3);
        Run(6.794f,-3.295f,8);
        Run(-4.161f,-13.448f,7);
        foreach(float z in new[]{ClassicSeats.ForwardExit,ClassicSeats.AftExit}){
            Box(0xdadbd5,V(s*1.119f,1.092f,z),V(.486f,.073f,.872f));
            Box(0xa8aeb0,V(s*.899f,1.313f,z),V(.06f,.441f,.868f),Quaternion.Euler(0,0,s*13));
            Box(Reading,V(s*1.309f,1.048f,z),V(.041f,.014f,.84f));
        }
        for(int row=0;row<ClassicSeats.Rows;row++)
            ServiceUnit(s,ClassicSeats.Row(row),ClassicSeats.Columns(row,s)==2,row+1);
    }
}
