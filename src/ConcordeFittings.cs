using UnityEngine;

internal sealed partial class Jet
{
    // All face furniture uses the same panel coordinates as its legend.
    void InstrumentRimC(Vector3 p,Quaternion q,float r)
    {
        Vector3 P(float x,float y,float d)=>p+q*V(x*r,y*r,-d);
        Grid(0x555b55,48,4,(u,v)=>{
            float a=u*Tau,t=.965f+.049f*v;
            return P(t*Mathf.Cos(a),t*Mathf.Sin(a),.0018f*Mathf.Sin(v*Mathf.PI)+.0004f);
        });
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
            var head=P(i*.922f,j*.922f,-.0045f);
            Rod(SatinC,head,head-q*V(0,0,.003f),r*.064f,12);
            Box(FaceC,head-q*V(0,0,.0032f),V(.099f*r,.018f*r,.00055f),q*Quaternion.Euler(0,0,37*i+12*j));
        }
    }

    void AttitudeRimC(Vector3 p)
    {
        for(int i=-6;i<=6;i++){
            float a=10*i;
            var q=Quaternion.Euler(0,0,a);
            float big=i%3==0?.010f:.005f;
            Box(i==0?0xeab564:ScaleC,p+q*V(0,.103f,0)-V(0,0,.005f),V(.0022f,big,.001f),q);
        }
        for(int side=-1;side<=1;side+=2){
            var refMark=p+V(.080f*side,0,-.007f);
            Box(0xe6b36b,refMark,V(.024f,.003f,.002f));
            for(int k=-2;k<=2;k++){
                var pip=p+V(side*.072f,k*.014f,-.007f);
                Ball(ScaleC,pip,V(.0014f,.0014f,.0006f),8);
            }
        }
        Panel(0xf7bd62,p+V(-.005f,.097f,-.006f),p+V(.005f,.097f,-.006f),
            p+V(.001f,.086f,-.006f),p+V(-.001f,.086f,-.006f),true);
    }

    void RudderWellC(float f,float z,Vector3 pin,int side)
    {
        var foot=V(pin.x,f+.012f,pin.z);
        CastPanel(0x5e625c,foot,V(.241f,.022f,.264f),Quaternion.identity,.011f);
        for(int i=-1;i<=1;i+=2){
            var runner=V(pin.x+.138f*i,f+.006f,z+.777f);
            CastPanel(0x434942,runner,V(.205f,.011f,.459f),Quaternion.identity,.004f);
            for(int n=0;n<11;n++)
                Box(0x282e2d,runner+V(0,.006f,(n-5)*.033f),V(.164f,.002f,.006f));
            for(int n=-1;n<=1;n+=2)
                Rod(SatinC,foot+V(.094f*i,.011f,.108f*n),foot+V(.094f*i,.015f,.108f*n),.006f,12);
        }
        // Bellows bridge the fixed floor flange and the moving column pin.
        Grid(0x282822,32,40,(u,v)=>{
            float angle=u*Tau;
            float width=Mathf.Lerp(.093f,.045f,v)+.005f*Mathf.Sin(16*Mathf.PI*v);
            return foot+V(width*Mathf.Cos(angle),.012f+v*(pin.y-foot.y-.012f),width*Mathf.Sin(angle));
        },true);
        for(int n=0;n<3;n++){
            var rail=V(side*(.335f+n*.286f),f+.003f,z+.184f);
            for(int i=0;i<7;i++){
                var bolt=rail-V(0,0,i*.132f);
                Rod(0x9d9d90,bolt,bolt+Vector3.up*.002f,.005f,10);
            }
        }
    }

    void SideConsoleC(float f,float z,int side)
    {
        string[] titles={"AUDIO","WINDOW","RADIO","OXYGEN","LIGHTS"};
        for(int j=0;j<5;j++){
            var origin=V(side*(.982f+j*.014f),f+.531f,z+.604f-.274f*j);
            var turn=Quaternion.Euler(0,-side*3,side*6);
            Vector3 At(float x,float y,float dz)=>origin+turn*V(x,y,dz);
            CastPanel(DeckTrimC,origin,V(.195f,.059f,.269f),turn,.012f);
            CastPanel(DeckPanelC,At(0,.030f,0),V(.184f,.012f,.251f),turn,.004f);
            CastPanel(FaceC,At(0,.037f,0),V(.154f,.004f,.227f),turn,.002f);
            // Rotate the engraved strokes around the same datum as the plate.
            int start=vertices.Count;
            Legend(titles[j],origin+V(0,.040f,.096f),.013f,ScaleC,90);
            for(int k=start;k<vertices.Count;k++)
                vertices[k]=origin+turn*(vertices[k]+offset-origin)-offset;
            for(int n=-1;n<=1;n+=2){
                var knob=At(.039f*n,.040f,-.056f);
                Rod(SatinC,knob,At(.039f*n,.047f,-.056f),.024f,20);
                Rod(0x282929,At(.039f*n,.047f,-.056f),At(.039f*n,.066f,-.056f),.018f,24);
                Box(ScaleC,At(.039f*n,.0664f,-.049f),V(.002f,.001f,.014f),turn);
                for(int i=-4;i<=4;i++){
                    float angle=i*.52f;
                    var p=At(.039f*n+.030f*Mathf.Sin(angle),.040f,-.056f+.030f*Mathf.Cos(angle));
                    Box(ScaleC,p,V(.0016f,.001f,.005f),turn*Quaternion.Euler(0,angle*Mathf.Rad2Deg,0));
                }
                for(int k=-1;k<=1;k+=2)
                    Rod(SatinC,At(.082f*n,.036f,.113f*k),At(.082f*n,.038f,.113f*k),.004f,12);
            }
            for(int i=-1;i<=1;i++){
                var tip=At(.046f*i,.071f,.051f);
                Rod(SatinC,At(.046f*i,.039f,.042f),At(.046f*i,.047f,.042f),.012f,14);
                Rod(0xcac8b7,At(.046f*i,.047f,.042f),tip,.0048f,12);
                Ball(0x8b8b7a,tip,V(.006f,.006f,.006f),10);
            }
        }
    }

    void PedestalFinishC(Transform deck,float f,float z)
    {
        Begin("Concorde pedestal rails and audio selectors",deck,Vector3.zero);
        var bed=V(0,f+.517f,z-.39f);
        CastPanel(DeckPanelC,bed,V(.517f,.044f,.568f),Quaternion.identity,.011f);
        for(int side=-1;side<=1;side+=2){
            var rail=bed+V(side*.250f,.026f,0);
            Rod(SatinC,rail-Vector3.forward*.268f,rail+Vector3.forward*.268f,.004f,10);
            for(int group=0;group<2;group++){
                var p=V(side*.191f,f+.547f,z-.354f-.186f*group);
                CastPanel(0x3c453d,p,V(.108f,.026f,.165f),Quaternion.identity,.006f);
                var face=p+Vector3.up*.013f;
                Legend(group==0?"AUDIO":"MONITOR",face+V(0,.001f,.058f),.011f,ScaleC,90);
                for(int j=0;j<4;j++){
                    var at=face+V((j-1.5f)*.024f,0,.012f);
                    Rod(FaceC,at,at+Vector3.up*.005f,.010f,12);
                    Rod(0x92988c,at+Vector3.up*.005f,at+V(0,.025f,.007f),.005f,10);
                    Legend((j+1).ToString(),at+V(0,.001f,.021f),.009f,ScaleC,90);
                    var dial=at-V(0,0,.049f);
                    Rod(FaceC,dial,dial+Vector3.up*.014f,.010f,14);
                    Box(ScaleC,dial+V(0,.0145f,.005f),V(.002f,.001f,.009f));
                }
                Legend("VOL",face+V(0,.001f,-.064f),.009f,ScaleC,90);
            }
            var rack=bed+V(.193f*side,.032f,.194f);
            CastPanel(FaceC,rack,V(.107f,.021f,.147f),Quaternion.identity,.006f);
            Legend(side<0?"VENT":"HEAT",rack+V(0,.011f,.053f),.011f,ScaleC,90);
            for(int k=-3;k<=3;k++)Box(0x606362,rack+V(0,.012f,.011f*k-.010f),V(.078f,.004f,.005f));
        }
        // The selector guard and communication buttons seat on a common bridge.
        CastPanel(DeckTrimC,bed+V(0,.024f,.051f),V(.239f,.012f,.166f),Quaternion.identity,.006f);
        var list=bed+V(0,.033f,.192f);
        CastPanel(0x212423,list-V(0,.007f,0),V(.238f,.027f,.103f),Quaternion.identity,.004f);
        Legend("BEFORE TAKE OFF",list+V(0,.007f,.030f),.012f,ScaleC,90);
        Legend("TRIM    INTAKES    REHEAT",list+V(0,.007f,.001f),.009f,ScaleC,90);
        Legend("CG    VISOR    CONTROLS",list+V(0,.007f,-.025f),.009f,ScaleC,90);
    }

    void RadioKeyC(Vector3 center,string text,Command action)
    {
        var size=V(.085f,.023f,.056f);
        CastPanel(DeckTrimC,center-Vector3.up*.012f,V(.097f,.022f,.067f),Quaternion.identity,.005f);
        CastPanel(FaceC,center,size,Quaternion.identity,.006f);
        var face=center+Vector3.up*.0115f;
        Legend(text,face+Vector3.up*.0008f,.013f,ScaleC,90);
        Hot(action,text,face,V(size.x,.018f,size.z));
    }

    static readonly string[] RoofTitlesC={"ICE","HEAT","WIPER","HEAT","ICE","PITOT","SIGN","LIGHT","SIGN","PITOT","AIR","FIRE","FUEL","FIRE","AIR"};
    void OverheadFaceC(Vector3 p,int bank,int column)
    {
        Legend(RoofTitlesC[bank*5+column],p+V(0,-.012f,-.137f),.011f,ScaleC,-90);
        for(int i=-1;i<=1;i+=2)
        for(int j=-1;j<=1;j+=2){
            var bolt=p+V(.074f*i,-.011f,.133f*j);
            Rod(SatinC,bolt,bolt-Vector3.up*.003f,.004f,10);
            Box(FaceC,bolt-Vector3.up*.0032f,V(.005f,.0005f,.001f));
        }
    }
    void OverheadCellC(Vector3 p,int bank,int column,int row)
    {
        int kind=(bank+row+Mathf.Abs(column-2))%3;
        CastPanel(FaceC,p,V(.141f,.011f,.058f),Quaternion.identity,.004f);
        if(kind==0){
            for(int n=-1;n<=1;n++){
                var lamp=p+V(n*.041f,-.007f,0);
                CastPanel(0x42453c,lamp,V(.036f,.008f,.024f),Quaternion.identity,.003f);
                CastPanel(n==0?0x5b3527:0x2a3a35,lamp-Vector3.up*.004f,V(.030f,.004f,.018f),Quaternion.identity,.002f);
                Legend((n+2).ToString(),lamp-Vector3.up*.0065f,.008f,ScaleC,-90);
            }
        }else if(kind==1){
            Rod(SatinC,p,p-Vector3.up*.010f,.023f,24);
            Rod(0x1a1f21,p-Vector3.up*.010f,p-Vector3.up*.027f,.018f,18);
            Box(ScaleC,p+V(.001f,-.0276f,-.008f),V(.002f,.001f,.013f));
            Legend("LO",p+V(-.042f,-.006f,0),.010f,ScaleC,-90);
            Legend("HI",p+V(.042f,-.006f,0),.010f,ScaleC,-90);
        }else{
            for(int n=-1;n<=1;n+=2){
                var basePin=p+V(n*.039f,-.006f,0);
                Rod(SatinC,basePin,basePin-Vector3.up*.007f,.013f,17);
                Rod(0xb5b5a9,basePin-Vector3.up*.007f,basePin+V(0,-.026f,.008f),.0043f,12);
                Ball(0xbebaa6,basePin+V(0,-.026f,.008f),V(.006f,.007f,.006f),12);
            }
            Legend("ON",p+V(0,-.006f,-.014f),.008f,ScaleC,-90);
            Legend("OFF",p+V(0,-.006f,.013f),.008f,ScaleC,-90);
        }
    }

    void EngineerRoutingC(Transform deck,float floor,float z)
    {
        Begin("Concorde engineer distribution diagram",deck,Vector3.zero);
        var p=V(.941f,floor+1.323f,z-.073f);
        CastPanel(DeckTrimC,p,V(.027f,.302f,.435f),Quaternion.identity,.007f);
        Legend("ENGINE AIR SUPPLY",p+V(-.015f,.122f,0),.015f,ScaleC,0,90);
        for(int i=0;i<4;i++){
            float station=(1.5f-i)*.099f;
            var valve=p+V(-.018f,.039f,station);
            Rod(0x959281,valve,valve-Vector3.right*.007f,.023f,24);
            Rod(FaceC,valve-Vector3.right*.007f,valve-Vector3.right*.009f,.020f,24);
            Legend((i+1).ToString(),valve-Vector3.right*.010f,.018f,ScaleC,0,90);
            Box(ScaleC,valve-V(0,.057f,0),V(.002f,.065f,.003f));
            Box(ScaleC,valve+V(0,.043f,0),V(.002f,.039f,.003f));
        }
        Box(ScaleC,p+V(-.018f,-.051f,0),V(.002f,.003f,.297f));
        Legend("L PACK     R PACK",p+V(-.018f,-.098f,0),.014f,ScaleC,0,90);
    }
}
