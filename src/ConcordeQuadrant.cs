using UnityEngine;

internal sealed partial class Jet
{
    // The main shaft and reverse triggers share a frame. The four throttle
    // webs rotate together on KSP's common axis. The HP valves and reheat
    // paddles have independent stops and independent moving pick volumes.
    const int Olympic=0x344559,EdgeOlympic=0x556676,PlateOlympic=0x333f45;
    readonly Transform[] reheatPaddleC=new Transform[4],valveC=new Transform[4],
        testC=new Transform[4],buttonC=new Transform[2];
    Transform gripRailC,reverseRailC,trimWheelC,trimBugC,rollTrimC,yawTrimC,parkC;
    Vector3 parkBaseC;
    int triggersC;
    internal int SelectedReheatC;
    internal Vector3 TrimAxesC;
    internal float ReversePowerC;
    internal readonly float[] ButtonUntilC=new float[2];
    internal readonly float[] TestTimeC=new float[4];

    static Vector3 ReverseAnchorC=>V(0,.091f,-.013f);
    static Vector3 ReverseEndC(int i)=>V((i-1.5f)*.047f,.024f,-.075f);

    void OlympusGrip(Vector3 p,float width,float radius,int index)
    {
        Grid(Olympic,36,24,(u,v)=>{
            float a=u*Tau,d=2*v-1;
            float r=radius*(1+.145f*d*d-.157f*Mathf.SmoothStep(0,1,(Mathf.Abs(d)-.82f)/.18f));
            return p+V(.5f*d*width,r*Mathf.Cos(a),r*Mathf.Sin(a));
        });
        Rod(Olympic,p-V(width*.501f,0,0),p+V(width*.501f,0,0),radius*.992f,36);
        Legend((index+1).ToString(),p+V(0,.854f*radius,-.564f*radius),radius*.55f,0xc9c6ad,57);
    }
    void OlympusConsole(Transform deck,float f,float z)
    {
        var origin=V(0,f+.552f,z+.148f);
        Begin("Olympus quadrant frame and angle scales",deck,Vector3.zero);
        CastPanel(PlateOlympic,origin+V(0,0,-.021f),V(.518f,.069f,.468f),Quaternion.identity,.011f);
        CastPanel(DeckShadeC,origin+V(0,.036f,0),V(.239f,.009f,.232f),Quaternion.identity,.004f);
        Vector3 Arc(float x,float radius,float deg){
            float a=deg*Mathf.Deg2Rad;
            return origin+V(x,radius*Mathf.Cos(a),radius*Mathf.Sin(a));
        }
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.047f;
            Grid(0x161c1f,1,32,(u,v)=>Arc(x+(u-.5f)*.044f,.081f,Mathf.Lerp(-56,58,v)),true);
            for(int s=-1;s<=1;s+=2){
                Grid(PlateOlympic,1,32,(u,v)=>Arc(x+s*(.018f+.004f*u),.082f,Mathf.Lerp(-56,58,v)),s>0);
            }
        }
        for(int side=-1;side<=1;side+=2){
            Grid(FaceC,1,32,(u,v)=>Arc(side*(.093f+.028f*u),.084f,Mathf.Lerp(-56,58,v)),side>0);
            for(int j=0;j<=40;j++){
                float a=-26+j*1.5f,w=j%5==0?.009f:.005f;
                Box(ScaleC,Arc(side*(.119f-.5f*w),.0844f,a),V(w,.0011f,.00072f),Quaternion.Euler(a,0,0));
                if(j%10==0)Legend(j.ToString(),Arc(side*.101f,.085f,a),.0076f,ScaleC,90+a);
            }
        }
        gripRailC=Begin("Olympus throttle webs and four numbered grips",deck,origin);
        for(int i=0;i<4;i++){
            int side=i<2?-1:1;
            float x=(i-1.5f)*.047f;
            var handle=origin+V(x,.176f,0);
            CastPanel(Olympic,origin+V(x,.114f,0),V(.032f,.114f,.048f),Quaternion.identity,.007f);
            CastPanel(EdgeOlympic,origin+V(x,.115f,-.024f),V(.002f,.084f,.001f),Quaternion.identity,.0004f);
            Rod(0x182331,handle-V(.023f,0,0),handle+V(.023f,0,0),.019f,22);
            OlympusGrip(handle,.044f,.031f,i);
            ThrottleGrip(gripRailC,handle,V(.044f,.054f,.054f));
            if(i==0||i==3){
                Rod(Olympic,handle+V(side*.022f,0,0),handle+V(side*.036f,0,0),.021f,30);
                Rod(EdgeOlympic,handle+V(side*.036f,0,0),handle+V(side*.048f,0,0),.016f,24);
                Rod(0x17212a,handle+V(side*.048f,0,0),handle+V(side*.050f,0,0),.014f,24);
                var button=handle+V(side*.055f,0,0);
                Hot(Command.ThrustRelease,"Disconnect autothrottle",button,V(.027f,.033f,.033f),gripRailC,i==0?0:1);
                var p=origin+V(side*.108f,.087f,0);
                CastPanel(EdgeOlympic,p,V(.028f,.006f,.010f),Quaternion.identity,.0015f);
                Box(0xfadf9f,p+V(0,.0036f,0),V(.024f,.0013f,.002f));
            }
        }
        for(int n=0;n<2;n++){
            int s=n*2-1;
            var p=origin+V(s*.1255f,.176f,0);
            buttonC[n]=Begin("Olympus A/T disconnect "+n,gripRailC,p,origin);
            Rod(0xc7bca0,p-V(s*.009f,0,0),p+V(s*.004f,0,0),.011f,24);
            Rod(0xdcd2b8,p+V(s*.004f,0,0),p+V(s*.005f,0,0),.010f,24);
        }
        var hinge=origin+ReverseAnchorC;
        reverseRailC=Begin("Olympus reverse trigger bridge",gripRailC,hinge,origin);
        triggersC=switches.Count;
        for(int i=0;i<4;i++){
            int side=i%2==0?1:-1;
            var grip=hinge+ReverseEndC(i);
            var anchor=grip+V(side*.017f,0,0);
            var bearing=V(anchor.x,hinge.y,hinge.z);
            var elbow=bearing+V(0,.058f,-.026f);
            Rod(EdgeOlympic,bearing,elbow,.0044f,12);
            Rod(Olympic,elbow,anchor,.0047f,12);
            Rod(Al,anchor-V(.002f,0,0),anchor+V(.002f,0,0),.008f,16);
            OlympusGrip(grip,.035f,.0146f,i);
            Hot(Command.OriginalReverse,"Reverse thrust levers",grip,V(.039f,.031f,.031f),gripRailC,i);
        }
        ReheatConsoleC(deck,origin);
        TrimConsoleC(deck,origin);
        HpPanelC(deck,V(0,f+1.739f,z-.035f));
    }

    void ReheatConsoleC(Transform deck,Vector3 origin)
    {
        var panel=origin+V(0,.047f,-.183f);
        Begin("Olympus RHT gate, trip bar and fasteners",deck,Vector3.zero);
        CastPanel(PlateOlympic,panel,V(.237f,.029f,.184f),Quaternion.identity,.007f);
        var edge=panel+V(0,.018f,.051f);
        CastPanel(EdgeOlympic,edge,V(.229f,.012f,.044f),Quaternion.identity,.004f);
        Legend("CTY",edge+V(0,.0065f,.006f),.0085f,ScaleC,90);
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.054f;
            var p=panel+V(x,.018f,0);
            Legend((i+1).ToString(),edge+V(x,.0066f,.009f),.009f,ScaleC,90);
            CastPanel(DeckShadeC,p,V(.049f,.009f,.058f),Quaternion.identity,.0028f);
            Rod(Chrome,p+V(0,.005f,0),p+V(0,.014f,0),.010f,20);
            var lamp=p+V(0,.001f,-.067f);
            CastPanel(FaceC,lamp,V(.053f,.012f,.029f),Quaternion.identity,.003f);
            foreach(int s in new[]{-1,1}){
                var screw=p+V(s*.017f,-.003f,-.042f);
                Rod(0x818181,screw,screw+Vector3.up*.002f,.004f,14);
                Box(FaceC,screw+Vector3.up*.0021f,V(.006f,.0006f,.0013f),Quaternion.Euler(0,14+i*17,0));
            }
        }
        for(int s=-1;s<=1;s+=2){
            var tab=panel+V(.051f*s,.020f,.032f);
            CastPanel(0xb79746,tab,V(.008f,.038f,.014f),Quaternion.identity,.0015f);
            Rod(0x1f2223,tab-V(.011f,0,0),tab+V(.011f,0,0),.0075f,20);
        }
        CastPanel(0xb89648,panel+V(0,.039f,.033f),V(.112f,.009f,.013f),Quaternion.identity,.003f);
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.054f;
            var pivot=panel+V(x,.030f,0);
            var cap=pivot+V(0,.032f,0);
            reheatPaddleC[i]=Begin("Reheat selector "+(i+1),deck,pivot);
            Rod(0xbeb096,pivot,cap,.0067f,14);
            CastPanel(0xddd4b8,cap,V(.049f,.012f,.033f),Quaternion.identity,.003f);
            Box(FaceC,cap+V(0,.0068f,0),V(.012f,.002f,.007f));
            for(int j=0;j<4;j++)Rod(0x232420,cap+V(-.024f,.008f,.006f+j*.0022f),
                cap+V(.024f,.008f,.006f+j*.0022f),.00145f,8);
            Hot((Command)((int)Command.ReheatC1+i),"Reheat "+(i+1)+" | RHT / OFF",cap,V(.049f,.032f,.035f),reheatPaddleC[i],i);
            var lamp=panel+V(x,.027f,-.067f);
            testC[i]=Begin("THROT press to test "+(i+1),deck,lamp);
            int lens=0x502323+i;
            lensThrotC[i]=Paint(lens);
            lensThrotC[i].EnableKeyword("_EMISSION");
            CastPanel(lens,lamp,V(.049f,.008f,.024f),Quaternion.identity,.003f);
            Legend("THROT",lamp+V(0,.0045f,0),.010f,0xe8d5b3,90);
            Hot(Command.ConcordeTest,"THROT "+(i+1)+" | Lamp test",lamp,V(.05f,.019f,.024f),testC[i],i);
        }
    }

    readonly Material[] lensThrotC=new Material[4];
    readonly Transform[] hpOpenC=new Transform[4];

    void HpPanelC(Transform deck,Vector3 center)
    {
        // Face downwards from the aft overhead. A rolling indicator flips
        // between OPEN and SHUT independently of the crew's hand lever.
        var panel=center;
        Begin("Concorde overhead HP valve quadrant",deck,Vector3.zero);
        CastPanel(PlateOlympic,panel,V(.351f,.037f,.161f),Quaternion.identity,.008f);
        Legend("HP VALVE",panel+V(0,-.0194f,.063f),.013f,ScaleC,-90);
        for(int i=0;i<4;i++){
            var p=panel+V((i-1.5f)*.082f,-.021f,-.019f);
            CastPanel(FaceC,p,V(.066f,.012f,.064f),Quaternion.identity,.004f);
            CastPanel(EdgeOlympic,p+V(-.034f,-.013f,0),V(.004f,.033f,.069f),Quaternion.identity,.0016f);
            Legend("SHUT",p+V(0,.0013f,-.047f),.0098f,ScaleC,-90);
            var state=p+V(0,-.001f,.054f);
            CastPanel(0x171d20,state,V(.042f,.011f,.025f),Quaternion.identity,.003f);
            Legend("SHUT",state+V(0,-.0061f,0),.010f,ScaleC,-90);
        }
        for(int i=0;i<4;i++){
            var p=panel+V((i-1.5f)*.082f,-.029f,-.019f);
            var axle=p+V(0,-.025f,0);
            valveC[i]=Begin("HP valve selector "+(i+1),deck,p);
            Rod(0x908565,p,axle,.009f,16);
            CastPanel(0xbcbba2,axle,V(.046f,.020f,.038f),Quaternion.identity,.004f);
            CastPanel(FaceC,axle+V(0,-.012f,-.006f),V(.048f,.008f,.020f),Quaternion.identity,.003f);
            for(int k=0;k<4;k++)Rod(0x292c29,axle+V(-.021f,-.016f,-.013f+.004f*k),
                axle+V(.021f,-.016f,-.013f+.004f*k),.0016f,8);
            Legend((i+1).ToString(),axle+V(0,-.0108f,.011f),.012f,FaceC,-90);
            Hot((Command)((int)Command.JumboFuel1+i),"HP valve "+(i+1)+" | Open / shut",axle,
                V(.058f,.042f,.046f),valveC[i],i);
            var state=p+V(0,-.0004f,.054f);
            hpOpenC[i]=Begin("HP open flag "+(i+1),deck,state);
            Box(FaceC,state,V(.040f,.002f,.022f),Quaternion.identity);
            Legend("OPEN",state+V(0,-.0017f,0),.010f,ScaleC,-90);
        }
    }

    void TrimConsoleC(Transform deck,Vector3 origin)
    {
        var p=origin+V(-.18f,.039f,0);
        Begin("Concorde port trimmer plate",deck,Vector3.zero);
        CastPanel(PlateOlympic,p,V(.149f,.019f,.309f),Quaternion.identity,.005f);
        Legend("PITCH TRIM",p+V(-.006f,.0105f,0),.0085f,ScaleC,90);
        for(int s=-1;s<=1;s+=2){
            var dial=p+V(.009f,.011f,.087f*s);
            Rod(FaceC,dial,dial+Vector3.up*.005f,.048f,36);
            for(int j=-10;j<=10;j++){
                float a=j*13*Mathf.Deg2Rad;
                var index=dial+V(Mathf.Sin(a)*.044f,.006f,Mathf.Cos(a)*.044f);
                Box(ScaleC,index,V(.0014f,.001f,j%5==0?.009f:.004f),Quaternion.Euler(0,j*13,0));
            }
        }
        for(int k=0;k<15;k++){
            var tick=p+V(.046f,.0106f,.044f-.006f*k);
            Box(ScaleC,tick,V(k%2==0?.012f:.006f,.0012f,.0009f));
        }
        for(int s=-1;s<=1;s+=2){
            var dial=p+V(.009f,.013f,.087f*s);
            var trimmer=Begin(s>0?"Concorde yaw trimmer":"Concorde roll trimmer",deck,dial);
            if(s>0)yawTrimC=trimmer;else rollTrimC=trimmer;
            Rod(FaceC,dial,dial+Vector3.up*.032f,.034f,36);
            for(int j=0;j<16;j++){
                float a=Tau*j/16f;
                var side=dial+V(.033f*Mathf.Cos(a),.005f,.033f*Mathf.Sin(a));
                Rod(0x202223,side,side+Vector3.up*.025f,.0042f,10);
            }
            Box(ScaleC,dial+V(0,.0324f,.026f),V(.0028f,.001f,.012f));
            Legend(s>0?"YAW":"ROLL",dial+V(0,.0326f,.007f),.011f,ScaleC,90);
            Legend("TRIM",dial+V(0,.0326f,-.007f),.010f,ScaleC,90);
            Hot(Command.ConcordeTrim,s>0?"Yaw trim | Right / left":"Roll trim | Right / left",
                dial+V(0,.025f,0),V(.075f,.033f,.075f),trimmer,s>0?2:1);
        }
        var bug=p+V(.047f,.012f,0);
        trimBugC=Begin("Concorde pitch index",deck,bug);
        Box(0xe89848,bug,V(.022f,.002f,.0025f));
        var hub=p+V(-.059f,-.018f,0);
        trimWheelC=Begin("Concorde pitch trim wheel",deck,hub);
        Rod(FaceC,hub-V(.009f,0,0),hub+V(.009f,0,0),.089f,64);
        for(int k=0;k<40;k++){
            var point=hub+Quaternion.Euler(9*k,0,0)*V(0,.089f,0);
            CastPanel(k%4==0?0xc0b99c:0x15191d,point,V(.022f,.010f,.014f),Quaternion.Euler(9*k,0,0),.003f);
        }
        Hot(Command.ConcordeTrim,"Pitch trim | Nose up / down",hub+V(0,.081f,0),V(.032f,.042f,.115f));
        var baseP=origin+V(.185f,.036f,-.037f);
        Begin("Concorde parking brake mount",deck,Vector3.zero);
        CastPanel(EdgeOlympic,baseP,V(.11f,.016f,.189f),Quaternion.identity,.006f);
        CastPanel(FaceC,baseP+V(0,.009f,0),V(.028f,.007f,.119f),Quaternion.identity,.003f);
        Legend("PARK",baseP+V(0,.0086f,.077f),.010f,ScaleC,90);
        Legend("ON",baseP+V(0,.0086f,-.077f),.011f,ScaleC,90);
        parkBaseC=baseP+V(0,.009f,0);
        parkC=Begin("Concorde parking brake lever",deck,parkBaseC);
        var hand=parkBaseC+V(0,.069f,0);
        Rod(Chrome,parkBaseC,hand,.007f,18);
        CastPanel(0x212426,hand,V(.083f,.026f,.025f),Quaternion.identity,.007f);
        Legend("BRAKE",hand+V(0,.0136f,0),.012f,ScaleC,90);
        Hot(Command.Brake,"Parking brake",hand,V(.078f,.035f,.036f),parkC);
    }

    void OlympusPose()
    {
        if(!gripRailC)return;
        float travel=Application.isPlaying?Time.deltaTime*350:360;
        float tilt=Mathf.Lerp(-26,34,ReverseC>.001f?0:leverThrust);
        gripRailC.localRotation=Quaternion.Euler(tilt,0,0);
        reverseRailC.localRotation=Quaternion.Euler(ReverseC*(43+12*ReversePowerC),0,0);
        for(int i=0;i<4;i++){
            var pick=switches[triggersC+i];
            pick.center=pick.pivot+ReverseAnchorC+reverseRailC.localRotation*ReverseEndC(i);
            switches[triggersC+i]=pick;
            bool armed=(SelectedReheatC&(1<<i))!=0;
            bool open=enginesOn&&(jumboCutoff&(1<<i))==0;
            reheatPaddleC[i].localRotation=Quaternion.RotateTowards(reheatPaddleC[i].localRotation,
                Quaternion.Euler(armed?12:-44,0,0),travel);
            valveC[i].localRotation=Quaternion.RotateTowards(valveC[i].localRotation,
                Quaternion.Euler(open?-37:37,0,0),travel);
            if(hpOpenC[i].gameObject.activeSelf!=open)hpOpenC[i].gameObject.SetActive(open);
            bool test=TestTimeC[i]>Time.unscaledTime;
            testC[i].localPosition=gripRailC.localPosition+V((i-1.5f)*.054f,test?.071f:.074f,-.250f);
            lensThrotC[i].SetColor("_EmissionColor",test?new Color(.87f,.075f,.018f):Color.black);
        }
        for(int i=0;i<2;i++)
            buttonC[i].localPosition=V((2*i-1)*(ButtonUntilC[i]>Time.unscaledTime?.121f:.1255f),.176f,0);
        trimWheelC.localRotation=Quaternion.Euler(-1440*TrimAxesC.x,0,0);
        trimBugC.localPosition=gripRailC.localPosition+V(-.133f,.051f,TrimAxesC.x*.044f);
        rollTrimC.localRotation=Quaternion.Euler(0,TrimAxesC.y*130,0);
        yawTrimC.localRotation=Quaternion.Euler(0,TrimAxesC.z*130,0);
        parkC.localRotation=Quaternion.RotateTowards(parkC.localRotation,Quaternion.Euler(parked?-38:38,0,0),travel);
    }
}
