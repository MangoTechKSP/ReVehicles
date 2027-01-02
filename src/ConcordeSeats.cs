using UnityEngine;

internal sealed partial class Jet
{
    static Vector3 TablePivotC(float x,float z)=>V(x,ConcordeSystems.Floor(z)+.544f,z-.279f);

    void SeatFinishC(Vector3 p)
    {
        var tilt=Quaternion.Euler(-11,0,0);
        Vector3 Cushion(float x,float y,float f)=>p+V(0,.724f,-.117f)+tilt*V(x,y,f);
        // Follow the rolled fabric edge around the lumbar insert.
        for(int side=-1;side<=1;side+=2){
            Rod(0x8195a2,Cushion(side*.128f,-.162f,.017f),Cushion(side*.119f,.158f,.017f),.0017f,6);
            for(int k=0;k<5;k++){
                float h=-.144f+.071f*k;
                var a=Cushion(side*.102f,h,.0184f);
                Rod(0x344e68,a,Cushion(side*.124f,h,.017f),.0015f,6);
            }
            Rod(0x7291a5,p+V(side*.177f,.453f,-.072f),p+V(side*.174f,.453f,.195f),.002f,6);
            var pin=p+V(side*.214f,.525f,-.126f);
            Rod(0x98a1aa,pin-V(.023f,0,0),pin+V(.023f,0,0),.014f,12);
        }
        WovenPad(0x344b62,p+V(0,1.043f,-.145f),tilt,.303f,.143f,.023f,.038f,.005f);
        // Give the moving table a fixed axle, latch housing and foot links.
        var hinge=TablePivotC(p.x,p.z);
        TrayMount(hinge);
        var pouch=p+V(0,.423f,-.238f);
        CastPanel(0x1e3045,pouch,V(.335f,.151f,.028f),Quaternion.identity,.013f);
        CastPanel(0xd7d3c3,pouch+V(-.018f,.077f,.006f),V(.242f,.028f,.005f),Quaternion.identity,.002f);
        CastPanel(0x8e3033,pouch+V(-.018f,.084f,.003f),V(.225f,.005f,.001f),Quaternion.identity,.0004f);
        Rod(0x506778,pouch+V(-.16f,.067f,-.014f),pouch+V(.16f,.067f,-.014f),.004f,8);
    }

    void GalleyFinishC(float station,int side,float y)
    {
        Vector3 At(float x,float h,float d=0)=>C(x*side,y+h,station+d);
        CastPanel(0x565c61,At(.845f,.048f),V(.525f,.113f,1.883f),Quaternion.identity,.012f);
        for(int n=-2;n<=2;n++){
            float d=n*.354f;
            var plate=At(.709f,1.552f,d);
            CastPanel(0x374450,plate,V(.014f,.060f,.238f),Quaternion.identity,.005f);
            Legend((side>0?"FWD ":"AFT ")+"G"+(n+3),At(.701f,1.552f,d),.021f,0xeee6d8,0,side*90);
            for(int j=-1;j<=1;j+=2){
                var pin=At(.714f,1.269f,d+j*.086f);
                Rod(Al,pin,pin-Vector3.right*.014f*side,.013f,12);
            }
            if(n==0&&side>0)continue;
            CastPanel(0x45525c,At(.534f,.521f,d),V(.013f,.084f,.181f),Quaternion.identity,.006f);
            Legend("LOCK",At(.526f,.521f,d),.020f,0xe8d8ab,0,side*90);
            for(int i=0;i<5;i++)
                Box(0x626b6f,At(.537f,.218f+i*.018f,d),V(.005f,.008f,.196f));
        }
        var sill=At(0,.001f,.875f);
        Box(0x818887,sill,V(.482f,.006f,.069f));
        for(int n=-1;n<=1;n++)Box(0x515961,sill+V(0,.0032f,n*.019f),V(.473f,.001f,.005f));
    }

    void PassengerFittingsC()
    {
        Begin("Concorde row service panels and aisle trim",cabin,Vector3.zero);
        // One pair of gaspers, call lamps and a row identifier per pair.
        for(int row=0;row<ConcordeSystems.Passengers/4;row++){
            ConcordeSystems.Seat(3+row*4,out _,out float z);
            string number=(row+(row>=12?2:1)).ToString();
            for(int side=-1;side<=1;side+=2){
                var p=V(side*.869f,.825f,z-.095f);
                CastPanel(0x838a8f,p,V(.142f,.019f,.352f),Quaternion.identity,.009f);
                CastPanel(0xc4c2b8,p-Vector3.up*.010f,V(.127f,.008f,.340f),Quaternion.identity,.004f);
                foreach(int n in new[]{-1,1}){
                    var port=p+V(.008f*side,-.013f,.117f*n);
                    Rod(0x5c6465,port,port-Vector3.up*.007f,.034f,16);
                    Rod(0xbfc2bc,port-Vector3.up*.007f,port-Vector3.up*.014f,.027f,18);
                    Rod(0x343738,port-Vector3.up*.014f,port-Vector3.up*.015f,.017f,16);
                    var lamp=p+V(.030f*side,-.014f,.041f*n);
                    Rod(0x686865,lamp,lamp-Vector3.up*.006f,.019f,16);
                    Ball(Reading,lamp-Vector3.up*.007f,V(.014f,.005f,.014f),16);
                    var call=p+V(-.016f*side,-.015f,.041f*n);
                    Rod(0x3b5063,call,call-Vector3.up*.003f,.012f,12);
                    Rod(0xd4b772,call-Vector3.up*.003f,call-Vector3.up*.005f,.006f,12);
                }
                var plaque=p+V(-.096f*side,.044f,.002f);
                CastPanel(0x263749,plaque,V(.012f,.049f,.142f),Quaternion.identity,.005f);
                Legend(side<0?"A "+number+" B":"C "+number+" D",plaque-V(.0068f*side,0,0),.019f,0xeee7d6,0,90*side);
            }
        }
        for(int side=-1;side<=1;side+=2){
            var a=C(side*.26f,ConcordeSystems.Floor(ConcordeSystems.Z(11))+.003f,11);
            var b=C(side*.26f,ConcordeSystems.Floor(ConcordeSystems.Z(50))+.003f,50);
            Rod(0x26384b,a,b,.004f,8);
        }
    }
}
