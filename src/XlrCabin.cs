using UnityEngine;

internal sealed partial class Jet
{
    void XlrCabin()
    {
        XlrTrim();
        Box(0x494548,V(0,-.505f,-.06f),V(3.66f,.05f,33.20f));
        Box(0x302e32,V(0,-.477f,0),V(.574f,.006f,31.66f));
        AirbusDeckRamp();
        for(int s=-1;s<=1;s+=2){
            Box(0x494548,V(1.027f*s,-.505f,16.903f),V(1.27f,.05f,.726f));
            Box(0xbec5a4,V(.276f*s,-.471f,0),V(.012f,.005f,31.66f));
            foreach(float z in new[]{XlrSeats.ForwardExit,XlrSeats.AftExit})
                Box(0xbec5a4,V(s*.912f,-.475f,z),V(1.257f,.005f,.014f));
        }
        XlrCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<XlrSeats.Rows;row++){
                int index=XlrSeats.First(row)+(s>0?1:0);
                if(row<XlrSeats.BusinessRows){XlrSuite(index);continue;}
                float z=XlrSeats.Row(row);
                Box(Steel,V(1.054f*s,-.133f,z),V(1.36f,.065f,.081f));
                for(int j=0;j<3;j++){
                    int id=index+2*j;
                    XlrSeats.Seat(id,out float x,out float station);
                    Armrest(x-.25f*s,z,false,j==0,false);
                    if(j==2)Armrest(x+.25f*s,z,false,false,true);
                    XlrCoach(id,x,station);
                }
            }
            // Dress the whole bank once. Keep the small hardware on the
            // ordinary cabin mesh path rather than tessellating every box.
            cockpitFinish=true;
            Flush();
            cockpitFinish=flightDeckFinish=false;
        }
        Begin("A321 XLR service modules",cabin,Vector3.zero);
        XlrStations();
        cockpitFinish=true;
        Flush();
        cockpitFinish=flightDeckFinish=false;
        BuildCabinShades();
        BuildErTrays();
        var saved=cabin;
        cabin=Begin("A321 flight deck",saved,DeckOffset);
        cockpitFinish=flightDeckFinish=true;
        AirbusDeck();
        cabin=saved;
    }

    void XlrCoach(int id,float x,float z)
    {
        int row=XlrSeats.Number(id);
        float s=Mathf.Sign(x);
        float w=(row==37||row==38||row>=47)?.431f:.444f;
        var q=ErLean;
        Vector3 P(float u,float h,float d)=>V(x,.328f,z-.224f)+q*V(u,h-.328f,d);
        Box(Steel,V(x,-.291f,z-.038f),V(.055f,.37f,.113f),Quaternion.Euler(-12,0,0));
        Box(XlrMocha,V(x,-.45f,z),V(.069f,.06f,.397f));
        XlrPad(XlrCloth,V(x,-.051f,z),Quaternion.Euler(-90,0,0),w,.444f,.094f,.061f,.005f);
        Upholstery(XlrStone,P(0,.321f,-.028f),q,w,.781f,.052f,.062f,0,.111f);
        XlrPad(XlrCloth,P(0,.268f,.024f),q,w-.014f,.594f,.076f,.063f,.012f,.09f);
        XlrPad(XlrHead,P(0,.61f,.047f),q,.348f,.194f,.083f,.048f,.007f,.08f);
        for(int k=-1;k<=1;k+=2){
            var tilt=q*Quaternion.Euler(0,-k*15,0);
            XlrPad(XlrHead,P(k*.145f,.61f,.087f),tilt,.059f,.15f,.039f,.019f,.003f);
            Grid(0x998e82,1,5,(u,v)=>P(k*(.149f+.002f*u-.015f*v),.054f+.44f*v,.068f),k<0);
            int first=vertices.Count;
            Grid(XlrWeb,5,1,(u,v)=>V(x+k*(.205f-.17f*u)+.014f*(v-.5f),
                .001f+.012f*Mathf.Sin(Mathf.PI*u),z-.112f+.19f*u+.044f*k*(v-.5f)));
            CutCloth(first,V(x,0,z),Quaternion.Euler(-90,0,0),.105f);
            Box(k<0?Steel:Al,V(x+.035f*k,.007f,z+.081f),V(.049f,.012f,.046f),Quaternion.Euler(0,k*34,0));
        }
        if(row<48){
            XlrMonitor(id+6,P(0,.607f,-.064f),0,-8,false,false);
            Box(Guard,P(.105f,.492f,-.057f),V(.067f,.023f,.008f),q);
            Box(Al,P(.092f,.492f,-.062f),V(.018f,.007f,.002f),q);
            Box(Al,P(.119f,.492f,-.062f),V(.01f,.004f,.002f),q);
        }
        // Dual literature pockets below the hinge. The two exit rows and
        // bulkhead row carry a split tray in the arm on the aisle side.
        Box(XlrMocha,P(0,.045f,-.059f),V(.32f,.179f,.013f),q);
        Box(XlrIvory,P(-.036f,.093f,-.068f),V(.191f,.114f,.006f),q);
        Box(0xaf2338,P(-.036f,.134f,-.073f),V(.191f,.016f,.005f),q);
        Box(0x696362,P(0,.034f,-.074f),V(.326f,.143f,.008f),q);
        Box(XlrMocha,P(.033f,.007f,-.083f),V(.208f,.092f,.008f),q);
        Box(XlrStone,P(0,.104f,-.08f),V(.331f,.01f,.005f),q);
        if(XlrSeats.HasTray(id)){
            ErTrayMount(x,z);
            for(int k=-1;k<=1;k+=2)
                Box(XlrStone,V(x+k*.192f,.077f,z-.248f),V(.032f,.06f,.045f),q);
        }
        if(row==21||row==28||row==29){
            Box(XlrMocha,V(x-.25f*s,.04f,z+.055f),V(.054f,.226f,.298f));
            Box(Al,V(x-.25f*s,.112f,z+.206f),V(.042f,.043f,.008f));
        }
    }

    void XlrCeiling()
    {
        upperCabin=Begin("A321 XLR ceiling",cabin,Vector3.zero);
        const float pitch=1.536f;
        for(int i=0;i<22;i++){
            float z=17.18f-pitch*(i+.5f);
            Vector3 Roof(float x,float v)=>V(x,1.752f-.26f*x*x,z+(pitch-.004f)*(v-.5f));
            Grid(CrownWhite,16,1,(u,v)=>Roof(.918f*(u-.5f),v));
            for(int s=-1;s<=1;s+=2){
                Grid(Cove,6,1,(u,v)=>Roof(s*(.459f+.157f*u),v),s<0);
                Box(XlrMocha,V(s*.557f,1.653f,z),V(.095f,.019f,1.526f));
                Box(Reading,V(s*.536f,1.638f,z),V(.036f,.012f,1.52f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            void Run(float front,float aft,int count){
                float step=(front-aft)/count;
                for(int i=0;i<count;i++)AirbusBin(s,front-step*(i+.5f),step-.011f);
            }
            Run(XlrSeats.FrontPartition-.03f,XlrSeats.Divider+.034f,5);
            Run(XlrSeats.Divider-.034f,XlrSeats.RearLav+.032f,15);
            for(int r=0;r<XlrSeats.Rows;r++){
                int id=XlrSeats.First(r);
                ServiceUnit(s,XlrSeats.Row(r),r<XlrSeats.BusinessRows,XlrSeats.Number(id));
            }
        }
        foreach(float z in new[]{XlrSeats.FrontPartition,XlrSeats.ForwardExit,XlrSeats.AftExit,XlrSeats.RearPartition}){
            Box(XlrStone,V(0,1.666f,z),V(.31f,.16f,.035f));
            ExitSign(z>=XlrSeats.ForwardExit?1:-1,z);
        }
    }

    void XlrStations()
    {
        Galley(1,XlrSeats.FrontGalley,1);
        AcfWashroom(-1,16.605f,17.243f,1);
        Box(XlrIvory,V(0,1.537f,17.225f),V(1.37f,.195f,.039f));
        for(int s=-1;s<=1;s+=2){
            AcfExitFittings(s,XlrSeats.ForwardExit,false);
            AcfExitFittings(s,XlrSeats.AftExit,false);
            foreach(float z in new[]{XlrSeats.FrontPartition,XlrSeats.Divider}){
                Box(XlrIvory,V(1.041f*s,.185f,z),V(1.362f,1.33f,.04f));
                Box(XlrIvory,V(.814f*s,1.134f,z),V(.908f,.568f,.04f));
                Box(XlrMocha,V(.366f*s,.466f,z),V(.022f,1.891f,.049f));
                Box(XlrWood,V(.39f*s,.463f,z),V(.009f,1.88f,.046f));
            }
            const float div=XlrSeats.Divider;
            for(int n=0;n<3;n++)XlrMonitor(XlrSeats.FirstEconomy+(s>0?1:0)+n*2,V(s*(.554f+.5f*n),.628f,div-.032f),0,0,false,true);
            // The folded bassinet fixtures align with seats 21B and 21E.
            Box(XlrStone,V(1.054f*s,.254f,div-.035f),V(.547f,.202f,.031f));
            for(int k=-1;k<=1;k+=2)Box(Steel,V(1.054f*s+.21f*k,.277f,div-.055f),V(.046f,.076f,.017f));
            Rod(Al,V(.052f*s,1.469f,div),V(.52f*s,1.469f,div),.012f,8);
            Vector3 Fold(float u,float v){
                float waist=Mathf.Exp(-72*(v-.36f)*(v-.36f));
                return V(s*(.32f-.063f*(1-waist)*u),.04f+1.423f*v,div+.035f*Mathf.Sin(5*Tau*u));
            }
            Grid(XlrMocha,20,8,Fold);Grid(XlrMocha,20,8,Fold,true);
            Box(XlrWood,V(.314f*s,.55f,div),V(.027f,.056f,.074f));
        }
        Box(XlrMocha,V(.901f,.766f,15.256f),V(.736f,.219f,.024f));
        Legend("BIENVENIDOS",V(.901f,.766f,15.27f),.052f,XlrLight,0,180);
        CeoJumpseat(-.621f,XlrSeats.FrontPartition+.021f,true);
        CeoJumpseat(-1.094f,XlrSeats.FrontPartition+.021f,true);
        // Door 3 is plugged. One lavatory is ahead of the rear left door.
        AcfWashroom(-1,XlrSeats.RearPartition,XlrSeats.RearLav,2);
        Box(XlrIvory,V(.987f,.152f,-14.2775f),V(1.226f,1.264f,.975f));
        Box(XlrIvory,V(.825f,1.087f,-14.2775f),V(.902f,.607f,.975f));
        for(int j=0;j<2;j++){
            Box(XlrStone,V(.368f,.399f,-14.505f+.45f*j),V(.015f,1.681f,.438f));
            Box(Steel,V(.354f,.393f,-14.316f+.072f*j),V(.019f,.104f,.036f));
        }
        CeoJumpseat(.635f,XlrSeats.RearPartition);
        CeoJumpseat(1.088f,XlrSeats.RearPartition);
        Galley(-1,XlrSeats.RearGalley,1);
        Box(XlrStone,V(.357f,.444f,-16.36f),V(.055f,1.848f,.593f));
        Box(XlrIvory,V(-.04f,1.477f,-16.135f),V(1.889f,.22f,.101f));
        // Two adjacent forward-facing lavatory doors in the tail module.
        for(int i=0;i<2;i++){
            float x=-1.071f+.936f*i;
            Box(XlrIvory,V(x,.136f,-16.351f),V(.934f,1.232f,.642f));
            Box(XlrIvory,V(i==0?-.906f:x,1.061f,-16.351f),V(i==0?.604f:.934f,.618f,.642f));
            float door=i==0?-.901f:x;
            Box(Marker,V(door,.441f,-16.024f),V(.573f,1.756f,.021f));
            for(int j=-1;j<=1;j+=2)
                Box(XlrIvory,V(door+.139f*j,.441f,-16.009f),V(.271f,1.723f,.012f));
            Box(Steel,V(door-.057f,.43f,-15.984f),V(.039f,.145f,.052f));
            Box(XlrMocha,V(door,.824f,-15.993f),V(.304f,.124f,.022f));
            Legend("LAV "+(i+3),V(door,.824f,-15.978f),.045f,Letter,0,180);
        }
    }
}
