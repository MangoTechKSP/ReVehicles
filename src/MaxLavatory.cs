using UnityEngine;

internal sealed partial class Jet
{
    // The folding pair and its fixtures use the same room-local frame.
    // Fixing the origin to each airframe keeps the handle, sight lines,
    // folding clearance and mirror together in a different vestibule.
    internal bool HasForwardLav=>type==Airliner.Max9||dreamliner||b777;
    internal Vector3 LavCentre9=>b777?V(-.92f,Boeing777.Floor+.48f,Z777(5.79f)):
        dreamliner?V(-.92f,Boeing789.Floor+.48f,Boeing789.Z(5.555f)):V(0,0,15.865f);
    string LavName=>b777?"777":dreamliner?"787":"MAX 9";
    const float LavHinge9=-.379f,LavWidth9=.267f;
    readonly Transform[] lavLeaf9=new Transform[2];
    Transform lavCover9,lavFlow9,lavHandle9,lavFlag9,lavCycle9,lavFlush9;
    internal bool lavOpen9,lavOccupied9,lidOpen9;
    internal float lavTravel9,lidTravel9,tapTime9,flushTime9;
    Transform pump9,soap9,towel9,waste9,discard9;
    internal float soapTime9,wasteTime9,towelTime9;
    internal bool hasTowel9;
    bool disposing9;
    internal Vector3 Lav9(float x,float y,float z=0)=>LavCentre9+V(-x,y,z);
    bool LavThreshold9(float x,float z)=>x<LavCentre9.x-.235f&&x>LavCentre9.x-.72f&&Mathf.Abs(z-LavCentre9.z)<.34f;
    internal bool InForwardRoom(float x,float z)=>x<LavCentre9.x-.239f&&Mathf.Abs(z-LavCentre9.z)<.421f;

    internal bool FitsLav9(float x,float y,float z)
    {
        var c=LavCentre9;
        x-=c.x;y-=c.y;
        if(!HasForwardLav||x>=-.24f||x< -1.073f||y<.609f||y>1.018f)return false;
        float dz=z-c.z;
        if(x<=-.72f)return dz>-.228f&&dz<.118f;
        return lavTravel9>=.98f&&dz>-.155f&&dz<.138f;
    }
    internal bool ToggleLav9(int channel)
    {
        if(!HasForwardLav||!lavLeaf9[0])return false;
        switch(channel){
            case 0:lavOpen9=!lavOpen9;break;
            case 1:
                if(flushTime9>0)return false;
                lidOpen9=!lidOpen9;break;
            case 2:tapTime9=tapTime9>0?0:4.2f;break;
            case 3:
                if(flushTime9>0)return false;
                flushTime9=2.45f;lidOpen9=false;break;
            case 4:
                if(soapTime9>0)return false;
                soapTime9=.46f;break;
            case 5:
                if(hasTowel9||wasteTime9>0)return false;
                towelTime9=.52f;hasTowel9=true;break;
            case 6:
                if(wasteTime9>0||towelTime9>0)return false;
                disposing9=hasTowel9;hasTowel9=false;wasteTime9=.93f;break;
            default:return false;
        }
        return true;
    }

    internal void UpdateLav9(float dt,bool walking,Vector3 eye,bool force=false)
    {
        if(!lavLeaf9[0])return;
        bool busy=walking&&eye.x<=LavCentre9.x-.72f&&Mathf.Abs(eye.z-LavCentre9.z)<.339f;
        if(walking&&lavTravel9>0&&LavThreshold9(eye.x,eye.z))lavOpen9=true;
        if(!busy&&mirror9&&mirror9.enabled)mirror9.enabled=false;
        if(!force&&lavOccupied9==busy&&tapTime9<=0&&flushTime9<=0&&soapTime9<=0&&wasteTime9<=0&&towelTime9<=0&&
            lavTravel9==(lavOpen9?1:0)&&lidTravel9==(lidOpen9?1:0))return;
        lavOccupied9=busy;
        lavTravel9=Mathf.MoveTowards(lavTravel9,lavOpen9?1:0,dt/.82f);
        lidTravel9=Mathf.MoveTowards(lidTravel9,lidOpen9?1:0,dt/.56f);
        float angle=Mathf.SmoothStep(0,83.5f,lavTravel9);
        lavLeaf9[0].localRotation=Quaternion.Euler(0,-angle,0);
        lavLeaf9[1].localPosition=lavLeaf9[0].localPosition+lavLeaf9[0].localRotation*V(0,0,LavWidth9);
        lavLeaf9[1].localRotation=Quaternion.Euler(0,angle,0);
        lavCover9.localRotation=Quaternion.Euler(0,0,Mathf.SmoothStep(0,92,lidTravel9));
        tapTime9=Mathf.Max(0,tapTime9-dt);
        flushTime9=Mathf.Max(0,flushTime9-dt);
        lavHandle9.localRotation=Quaternion.Euler(0,0,tapTime9>0?-23:0);
        lavFlow9.gameObject.SetActive(tapTime9>0);
        lavFlag9.gameObject.SetActive(busy);
        soapTime9=Mathf.Max(0,soapTime9-dt);
        wasteTime9=Mathf.Max(0,wasteTime9-dt);
        towelTime9=Mathf.Max(0,towelTime9-dt);
        float pump=Mathf.Sin(soapTime9*Mathf.PI/.46f);
        pump9.localPosition=Lav9(.951f,.522f-.014f*pump,.225f);
        float drop=Mathf.Clamp01((.339f-soapTime9)/.18f);
        soap9.gameObject.SetActive(drop>0&&drop<1);
        soap9.localPosition=Lav9(.951f,.529f-.152f*drop*drop,.177f);
        float pull=1-towelTime9/.52f;
        towel9.localPosition=Lav9(.748f,.907f,-.25f);
        towel9.localRotation=Quaternion.Euler(-11-13*Mathf.Sin(pull*Mathf.PI),0,0);
        towel9.localScale=V(1,1+1.92f*Mathf.Sin(Mathf.PI*pull),1);
        float action=.93f-wasteTime9;
        float flap=Mathf.SmoothStep(0,1,Mathf.Min(Mathf.Clamp01(action/.17f),Mathf.Clamp01(wasteTime9/.37f)));
        waste9.localRotation=Quaternion.Euler(-flap*78,0,0);
        bool visible=disposing9&&action>.14f&&action<.56f;
        discard9.gameObject.SetActive(visible);
        if(visible){
            float f=(action-.14f)/.42f;
            discard9.localPosition=Lav9(.812f,.245f-.019f*f*f,.054f+.122f*f);
            discard9.localRotation=Quaternion.Euler(0,166*f,112*f);
        }
        lavCycle9.gameObject.SetActive(flushTime9>0);
        lavFlush9.localPosition=Lav9(1.318f+(flushTime9>2.21f?.004f:0),.308f,-.222f);
    }

    void BuildLav9()
    {
        int shell=b777?0xe9e6dc:dreamliner?0xe3e4e5:0xd9d5c9,trim=b777?0x989997:dreamliner?0x828f9b:0x929794;
        const int china=0xf0ece0,floor=0x353a41,edge=0x626a70;
        var p=Lav9(0,0);
        void Case(int rgb,float x,float y,float z,float w,float h,float d,float corner=.008f)
            =>CastPanel(rgb,Lav9(x,y,z),V(w,h,d),Quaternion.identity,
                Mathf.Min(corner,.47f*Mathf.Min(w,Mathf.Min(h,d))));
        Begin(LavName+" forward lavatory",cabin,Vector3.zero);
        Case(floor,.994f,-.463f,0,1.26f,.017f,.66f);
        for(int k=-1;k<=1;k+=2){
            float z=.327f*k;
            Case(shell,1.008f,.149f,z,1.296f,1.256f,.027f);
            Case(shell,.785f,1.052f,z,.851f,.56f,.027f);
            Grid(shell,12,1,(u,v)=>Lav9(Mathf.Lerp(1.207f,1.664f-.457f*u*u,v),.695f+u*.636f,z),k>0);
            Case(trim,.921f,-.424f,z-.018f*k,1.1f,.047f,.018f);
            Case(shell,.384f,.408f,k*.294f,.071f,1.779f,.057f);
            Case(edge,.369f,.406f,k*.266f,.055f,1.782f,.007f,.002f);
        }
        Case(shell,.854f,1.328f,0,1.016f,.038f,.663f);
        Case(shell,.377f,1.302f,0,.093f,.172f,.655f);
        Legend("LAVATORY",Lav9(.328f,1.309f),.041f,0x39424a,0,-90);
        Case(edge,.385f,-.459f,0,.094f,.025f,.538f);
        // Inboard edge follows the fuselage taper above shoulder height.
        Grid(shell,16,3,(u,v)=>Lav9(1.664f-.457f*u*u,.695f+u*.636f,(v-.5f)*.649f),false);
        Case(shell,1.662f,.121f,0,.036f,1.17f,.633f);
        Case(trim,1.413f,.805f,0,.144f,.608f,.612f,.024f);
        Case(shell,1.339f,.778f,0,.036f,.602f,.592f,.014f);
        Case(shell,1.46f,.328f,-.238f,.235f,.372f,.112f);
        Case(edge,1.316f,.525f,0,.012f,.076f,.154f);
        Case(0x282c31,1.308f,.527f,0,.007f,.041f,.125f);
        Case(shell,1.303f,.538f,0,.012f,.02f,.107f);
        Case(Diffuser,.834f,1.301f,.104f,.56f,.023f,.092f);
        Case(0x385840,.325f,1.245f,0,.012f,.037f,.147f);
        Legend("VACANT",Lav9(.318f,1.245f),.019f,0xe4f9dc,0,-90);
        // Identification on the vestibule face and a recessed pull at
        // the fixed jamb, also accessible with the two leaves nested.
        Case(0x324153,.725f,.887f,-.344f,.388f,.119f,.013f);
        Legend("LAVATORY",Lav9(.725f,.89f,-.352f),.045f,0xf3f6f5);
        if(dreamliner||b777){
            // A curved return above the compact room meets the higher cabin liner.
            Case(shell,.887f,1.518f,0,1.024f,.344f,.667f,.065f);
            Case(trim,.364f,1.389f,0,.037f,.039f,.639f);
            Case(Diffuser,.365f,1.417f,0,.021f,.013f,.593f);
            Case(0x31556e,.834f,1.238f,-.343f,.912f,.023f,.008f);
            Case(0x1b5273,.834f,1.189f,-.343f,.912f,.063f,.007f);
            // Door-side grab handle, top and bottom brackets, and floor kick plate.
            Rod(Al,Lav9(1.151f,.253f,-.382f),Lav9(1.151f,1.052f,-.382f),.015f,16);
            for(int k=0;k<2;k++){
                var a=Lav9(1.151f,.253f+k*.799f,-.382f);
                Rod(Al,a,a+V(0,0,.05f),.015f,16);
                Rod(trim,a+V(0,0,.035f),a+V(0,0,.048f),.035f,16);
            }
            Case(trim,.994f,-.372f,-.343f,1.24f,.148f,.011f);
        }
        Case(edge,.373f,.491f,.298f,.082f,.316f,.028f);
        for(int s=-1;s<=1;s+=2){
            var pull=Lav9(.373f+s*.047f,.491f,.293f);
            Rod(Al,pull-V(0,.127f,0),pull+V(0,.127f,0),.009f,14);
        }
        // Grip, tissue ports and the service panel over the bowl.
        for(int k=-1;k<=1;k+=2){
            var stud=Lav9(1.171f,.285f+k*.118f,-.305f);
            Rod(china,stud,stud+V(0,0,.058f),.017f,14);
            Ball(china,stud+V(0,0,.058f),Vector3.one*.018f);
            Ball(edge,Lav9(1.192f,.09f+k*.112f,.303f),V(.113f,.055f,.017f),24);
            Ball(0x212830,Lav9(1.192f,.09f+k*.112f,.291f),V(.102f,.041f,.012f),24);
            Case(china,1.189f,.089f+k*.112f,.277f,.102f,.026f,.014f);
        }
        Rod(china,Lav9(1.171f,.167f,-.247f),Lav9(1.171f,.403f,-.247f),.017f,14);
        // Moulded bowl with an open rim, recessed well and separate cover.
        var bowl=Lav9(1.315f,-.033f,-.012f);
        Vector3 Oval(float u,float x,float z,float y)=>bowl+V(x*Mathf.Cos(Tau*u),y,z*Mathf.Sin(Tau*u));
        Grid(china,44,12,(u,v)=>{
            float flare=Mathf.SmoothStep(0,1,v);
            return Oval(u,.158f+.094f*flare,.129f+.051f*flare,-.423f+.409f*v);
        },true);
        Grid(0xc8c3b9,44,6,(u,v)=>Oval(u,.171f-.115f*v,.116f-.084f*v,-.011f-.234f*v),true);
        Ball(0x333c42,bowl-V(0,.245f,0),V(.064f,.021f,.045f),22);
        Grid(china,44,12,(u,v)=>Oval(u,.212f+.045f*Mathf.Cos(Tau*v),.148f+.034f*Mathf.Cos(Tau*v),
            .022f*Mathf.Sin(Tau*v)),true);
        Rod(trim,Lav9(1.507f,.005f,-.158f),Lav9(1.507f,.005f,.135f),.019f,20);
        // Compact vanity, a concave basin and a touch tap.
        Case(b777?0x46464a:shell,.783f,-.074f,.232f,.445f,.723f,.156f,.039f);
        if(b777){
            Case(0x193670,.934f,.574f,.299f,.816f,.437f,.023f);
            Case(0x48484a,1.166f,-.074f,.265f,.334f,.713f,.091f,.019f);
            Case(china,1.164f,.319f,.224f,.332f,.056f,.172f,.018f);
            for(int j=0;j<67;j++){
                float y=-.411f+j*.01f;
                int grain=j%7==0?0x323236:j%3==0?0x3b3b40:0x535356;
                Box(grain,Lav9(.781f,y,.153f),V(.386f,.0025f,.003f));
                Box(grain,Lav9(1.169f,y,.219f),V(.252f,.0025f,.002f));
            }
            for(int s=-1;s<=1;s+=2){
                Case(china,.805f+s*.243f,.874f,.275f,.031f,.731f,.062f);
                Case(Diffuser,.805f+s*.243f,.874f,.24f,.021f,.646f,.009f);
            }
            Case(trim,1.175f,.842f,.258f,.236f,.704f,.097f,.026f);
            Case(Diffuser,1.175f,.486f,.25f,.187f,.011f,.06f);
            Case(0x343439,1.175f,.587f,.209f,.162f,.039f,.008f);
            Case(china,1.175f,.566f,.2f,.149f,.041f,.02f);
            Case(0x284d96,1.317f,.781f,0,.021f,.211f,.203f);
            Legend("NO WASTE",Lav9(1.304f,.782f),.023f,china,0,-90);
        }
        // The counter and recessed basin share a rounded opening. The
        // drain sits below the rim and the jet lands on its metal strainer.
        var sink=Lav9(.779f,.379f,.194f);
        Vector3 Round(float u,float rx,float rz,float h,float exponent=2){
            float a=Mathf.Cos(u*Tau),b=Mathf.Sin(u*Tau);
            float k=Mathf.Pow(Mathf.Pow(Mathf.Abs(a),exponent)+Mathf.Pow(Mathf.Abs(b),exponent),-1f/exponent);
            return sink+V(rx*a*k,h,rz*b*k);
        }
        Grid(dreamliner?0x343639:trim,64,4,(u,v)=>Round(u,.224f+.012f*Mathf.Sin(Mathf.PI*v*.86f),
            .112f+.008f*Mathf.Sin(Mathf.PI*v*.86f),-.059f+.059f*v,5),true);
        Grid(dreamliner?0x222527:china,64,2,(u,v)=>Vector3.Lerp(Round(u,.2291f,.1154f,0,5),Round(u,.185f,.091f,.003f,b777?5:2),v),true);
        Grid(dreamliner?0x24272a:0xdadad1,64,12,(u,v)=>Round(u,.026f+.159f*Mathf.Cos(v*1.5708f),
            .023f+.068f*Mathf.Cos(v*1.5708f),.003f-.082f*Mathf.Sin(v*1.5708f),b777?5:2),true);
        var drain=Lav9(.779f,.299f,.194f);
        Rod(Al,drain,drain+V(0,.003f,0),.029f,28);
        for(int k=0;k<9;k++){
            float t=k*Tau/9;
            var hole=drain+V(.018f*Mathf.Cos(t),.003f,.018f*Mathf.Sin(t));
            Rod(0x44484a,hole,hole+V(0,.001f,0),.0035f,8);
        }
        if(dreamliner){
            // Dark wraparound counter, rear guard and recessed amenity tray.
            const int stone=0x222527;
            Case(stone,.892f,.413f,.298f,.751f,.069f,.032f);
            Case(stone,1.152f,.362f,.203f,.298f,.039f,.211f,.012f);
            Case(shell,1.152f,.177f,.257f,.301f,.338f,.108f,.025f);
            Case(stone,1.456f,.384f,0,.279f,.046f,.595f);
            Case(china,1.153f,.398f,.249f,.239f,.016f,.105f);
            Case(china,1.153f,.42f,.198f,.239f,.049f,.011f);
            for(int k=0;k<3;k++){
                var bottle=Lav9(1.08f+k*.075f,.406f,.246f);
                int blue=k==1?0x352722:0x163a89;
                int cap=k==1?0x242427:china;
                float h=k==0?.085f:k==1?.107f:.135f;
                Rod(blue,bottle,bottle+V(0,h,0),.027f,22);
                Ball(blue,bottle+V(0,h,0),V(.027f,.013f,.027f),16);
                Rod(cap,bottle+V(0,h+.006f,0),bottle+V(0,h+.024f,0),.017f,20);
                Rod(cap,bottle+V(0,h+.02f,0),bottle+V(0,h+.046f,0),.006f,12);
                Rod(cap,bottle+V(0,h+.045f,0),bottle+V(.017f,h+.046f,-.026f),.006f,12);
                Legend(k==0?"GEL":k==1?"BALM":"MIST",bottle+V(0,.059f,-.027f),.008f,china);
            }
            for(int j=-1;j<=1;j+=2){
                Case(trim,.805f+j*.245f,.863f,.267f,.032f,.727f,.024f);
                Case(Diffuser,.805f+j*.245f,.863f,.252f,.024f,.718f,.009f);
            }
            // Blue and red index dots are fixed to the mixer body.
            Case(Al,.776f,.563f,.204f,.073f,.029f,.046f);
            for(int j=-1;j<=1;j+=2)
                Rod(j<0?0x1058b2:0xcc3432,Lav9(.776f+j*.021f,.566f,.184f),Lav9(.776f+j*.021f,.566f,.179f),.0054f,16);
        }
        Case(trim,.807f,.848f,.297f,.496f,.79f,.036f,.017f);
        Case(0x8da3b1,.805f,.849f,.276f,.459f,.739f,.011f,.004f);
        Case(Diffuser,.807f,1.229f,.268f,.434f,.02f,.024f);
        Rod(Al,Lav9(.776f,.557f,.272f),Lav9(.776f,.557f,.164f),.02f,18);
        Rod(Al,Lav9(.776f,.561f,.164f),Lav9(.776f,.532f,.164f),.018f,18);
        Rod(edge,Lav9(.776f,.535f,.164f),Lav9(.776f,.528f,.164f),.014f,16);
        Case(trim,.963f,.415f,.272f,.061f,.078f,.064f);
        Rod(Al,Lav9(.951f,.417f,.225f),Lav9(.951f,.438f,.225f),.035f,24);
        Rod(dreamliner?0x234383:0xb0d3d8,Lav9(.951f,.387f,.225f),Lav9(.951f,.517f,.225f),.031f,28);
        Rod(dreamliner?0xd6deee:0xcfe9ef,Lav9(.951f,.438f,.225f),Lav9(.951f,.483f,.225f),.032f,28);
        Legend("SOAP",Lav9(.951f,.461f,.192f),.009f,0x154451);
        Rod(Al,Lav9(.951f,.51f,.225f),Lav9(.951f,.522f,.225f),.029f,24);
        pump9=Begin(LavName+" soap pump",cabin,Lav9(.951f,.522f,.225f));
        Rod(china,Lav9(.951f,.514f,.225f),Lav9(.951f,.554f,.225f),.013f,14);
        Rod(china,Lav9(.951f,.556f,.225f),Lav9(.951f,.556f,.176f),.008f,10);
        Rod(china,Lav9(.951f,.556f,.177f),Lav9(.951f,.543f,.177f),.007f,12);
        soap9=Begin(LavName+" soap drop",cabin,Lav9(.951f,.529f,.177f));
        Ball(0x77b2c7,Lav9(.951f,.529f,.177f),V(.004f,.008f,.004f),12);
        Begin(LavName+" hand towel dispenser",cabin,p);
        Case(trim,.748f,.961f,-.293f,.308f,.253f,.039f,.017f);
        Case(china,.748f,.958f,-.271f,.28f,.225f,.009f);
        Case(0x292e30,.748f,.912f,-.264f,.206f,.027f,.012f);
        Legend("TOWELS",Lav9(.748f,1,-.260f),.026f,0x424744,0,180);
        for(int s=-1;s<=1;s+=2)
            Rod(Al,Lav9(.748f+s*.125f,1.051f,-.265f),Lav9(.748f+s*.125f,1.051f,-.26f),.006f,12);
        towel9=Begin(LavName+" folded towel",cabin,Lav9(.748f,.907f,-.25f));
        Case(0xf8f6ed,.748f,.882f,-.25f,.163f,.057f,.004f,.001f);
        Case(0xe1ded9,.747f,.877f,-.247f,.16f,.049f,.003f,.001f);
        Begin(LavName+" waste opening",cabin,p);
        Case(0x1d282c,.812f,.245f,.149f,.22f,.082f,.026f);
        waste9=Begin(LavName+" waste flap",cabin,Lav9(.812f,.281f,.134f));
        Case(0x747b7d,.812f,.245f,.134f,.194f,.072f,.009f);
        Legend("WASTE",Lav9(.812f,.245f,.128f),.022f,0xeef0ec);
        discard9=Begin(LavName+" used towel",cabin,p);
        Ball(0xf5f1ec,p,V(.047f,.024f,.024f),12);
        Ball(0xdddcd2,p+V(.013f,.008f,0),V(.027f,.021f,.022f),9);
        for(int i=0;i<2;i++){
            var anchor=Lav9(-LavHinge9,0,(i-1)*LavWidth9);
            lavLeaf9[i]=Begin(LavName+" lavatory folding leaf "+i,cabin,anchor);
            var centre=anchor+V(0,.388f,LavWidth9*.5f);
            CastPanel(shell,centre,V(.034f,1.647f,LavWidth9-.004f),Quaternion.identity,.009f);
            for(int j=0;j<6;j++)Box(trim,centre+V(0,-.648f+.023f*j,0),V(.037f,.009f,.198f));
            for(int j=-1;j<=1;j+=2){
                CastPanel(edge,centre+V(j*.018f,.064f,0),V(.008f,.242f,.065f),Quaternion.identity,.003f);
                Rod(Al,centre+V(j*.033f,-.024f,0),centre+V(j*.033f,.152f,0),.012f,14);
                for(int k=0;k<2;k++){
                    var pin=centre+V(j*.017f,-.018f+.163f*k,0);
                    Rod(Al,pin,pin+V(j*.018f,0,0),.011f,12);
                }
            }
            for(int k=0;k<4;k++){
                var pin=anchor+V(0,-.305f+k*.427f,0);
                Rod(trim,pin,pin+V(0,.128f,0),.014f,14);
            }
        }
        lavCover9=Begin(LavName+" toilet lid",cabin,Lav9(1.507f,.01f,-.012f));
        var hinge=Lav9(1.507f,.01f,-.012f);
        Vector3 Lid(float u,float scale,float height){
            float a=Mathf.Cos(u*Tau),b=Mathf.Sin(u*Tau);
            float n=a<0?7:2.28f;
            float k=Mathf.Pow(Mathf.Pow(Mathf.Abs(a),n)+Mathf.Pow(Mathf.Abs(b),n),-1/n);
            return hinge+V(.221f+.23f*a*k*scale,height,.18f*b*k*scale);
        }
        Grid(china,56,9,(u,v)=>Lid(u,.949f+.051f*Mathf.Cos((v-.5f)*Mathf.PI),
            .017f*Mathf.Sin((v-.5f)*Mathf.PI)),true);
        for(int s=-1;s<=1;s+=2){
            int side=s;
            Grid(china,56,3,(u,v)=>Lid(u,.949f*(1-.999f*v),side*(.017f+.002f*v)),side>0);
        }
        for(int k=-1;k<=1;k+=2){
            Case(0xc1bfb3,1.497f,.015f,k*.114f-.012f,.051f,.038f,.043f);
            Ball(trim,hinge+V(.317f,-.022f,k*.105f),V(.019f,.006f,.013f));
        }
        lavFlow9=Begin(LavName+" tap stream",cabin,p);
        Rod(0x95dcf4,Lav9(.776f,.528f,.165f),Lav9(.776f,.303f,.184f),.0055f,12);
        lavHandle9=Begin(LavName+" tap control",cabin,Lav9(.77f,.582f,.222f));
        Case(Al,.727f,.587f,.222f,.112f,.016f,.034f);
        lavFlag9=Begin(LavName+" occupied",cabin,p);
        Case(0x902817,.311f,1.245f,0,.009f,.04f,.148f);
        Legend("OCCUPIED",Lav9(.305f,1.245f),.018f,0xffe4cb,0,-90);
        lavFlush9=Begin(LavName+" flush switch",cabin,Lav9(1.318f,.308f,-.222f));
        Case(0x132857,1.311f,.308f,-.222f,.025f,.067f,.14f);
        Case(0xeebe61,1.297f,.308f,-.222f,.006f,.056f,.124f,.002f);
        Case(0x243d7e,1.292f,.308f,-.222f,.006f,.049f,.115f,.002f);
        Legend("FLUSH",Lav9(1.288f,.308f,-.222f),.019f,0xf6eee0,0,-90);
        lavCycle9=Begin(LavName+" flush cycle",cabin,p);
        Rod(Diffuser,Lav9(1.297f,.308f,-.148f),Lav9(1.285f,.308f,-.148f),.009f,16);
        Flush();
        UpdateLav9(0,false,Vector3.zero,true);
    }

    // A small off-axis reflection samples only the volume between the
    // mirror and the aft wall. The surface is absent from its own pass.
    Camera vanityCamera9;
    MeshRenderer mirror9;
    Material mirrorPaint9;
    RenderTexture mirrorImage9;
    Vector3 lastMirrorEye9;
    float mirrorNext9;
    bool noMirror9;
    internal bool VanityVisible9=>mirror9&&mirror9.enabled;
    internal void Mirror9(Vector3 eye,Vector3 look)
    {
        var centre=Lav9(.805f,.849f,.269f);
        Vector3 delta=centre-eye;
        if(!lavOccupied9||noMirror9||delta.z<=.05f||delta.z>.64f||
           Mathf.Abs(delta.x)>.36f||look.z<-.16f){
            if(mirror9)mirror9.enabled=false;
            return;
        }
        const float w=.226f,h=.366f;
        if(!vanityCamera9){
            var shader=Shader.Find("Unlit/Texture")??Shader.Find("KSP/Unlit");
            if(!shader||!shader.isSupported){noMirror9=true;return;}
            mirrorImage9=new RenderTexture(256,416,16,RenderTextureFormat.ARGB32){name="Forward lavatory mirror"};
            if(!mirrorImage9.Create()){noMirror9=true;return;}
            mirrorPaint9=new Material(shader){mainTexture=mirrorImage9};
            var obj=new GameObject(LavName+" vanity glass");
            obj.layer=cabin.gameObject.layer;
            obj.transform.SetParent(cabin,false);
            obj.transform.localPosition=centre;
            var glass=new Mesh{name=LavName+" mirror quad",vertices=new[]{V(-w,-h,0),V(-w,h,0),V(w,h,0),V(w,-h,0)},
                uv=new[]{new Vector2(1,0),new Vector2(1,1),new Vector2(0,1),new Vector2(0,0)},
                triangles=new[]{0,1,2,0,2,3}};
            glass.RecalculateNormals();glass.RecalculateBounds();
            obj.AddComponent<MeshFilter>().sharedMesh=glass;
            mirror9=obj.AddComponent<MeshRenderer>();
            mirror9.sharedMaterial=mirrorPaint9;
            mirror9.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            mirror9.receiveShadows=false;
            var rig=new GameObject(LavName+" mirror eye");
            rig.transform.SetParent(cabin,false);
            rig.transform.localRotation=Quaternion.Euler(0,180,0);
            vanityCamera9=rig.AddComponent<Camera>();
            vanityCamera9.enabled=false;
            vanityCamera9.allowHDR=false;vanityCamera9.allowMSAA=false;
            vanityCamera9.clearFlags=CameraClearFlags.SolidColor;
            vanityCamera9.backgroundColor=new Color(.27f,.31f,.33f);
            vanityCamera9.useOcclusionCulling=false;
            vanityCamera9.cullingMask=1|(1<<cabin.gameObject.layer);
            vanityCamera9.targetTexture=mirrorImage9;
        }
        if(mirror9.enabled&&Time.unscaledTime<mirrorNext9&&(eye-lastMirrorEye9).sqrMagnitude<.000025f)return;
        mirror9.enabled=false;
        vanityCamera9.transform.localPosition=eye+Vector3.forward*(2*delta.z);
        vanityCamera9.projectionMatrix=Matrix4x4.Frustum(-delta.x-w,-delta.x+w,
            delta.y-h,delta.y+h,delta.z,delta.z+.8f);
        vanityCamera9.Render();
        lastMirrorEye9=eye;
        mirrorNext9=Time.unscaledTime+.1f;
        mirror9.enabled=true;
    }

    internal bool PickLav9(Ray ray,float limit,out int channel,out float hit,out string label)
    {
        channel=-1;hit=limit;label=null;
        if(!HasForwardLav||!lavLeaf9[0]||!lavLeaf9[0].gameObject.activeInHierarchy||
            Mathf.Abs(ray.origin.z-LavCentre9.z)>.97f||ray.origin.x>LavCentre9.x+.78f)return false;
        int choice=-1;
        float best=Mathf.Min(limit,1.35f);
        void Check(int index,Ray local,Vector3 centre,Vector3 size)
        {
            if(!new Bounds(centre,size).IntersectRay(local,out float distance)||distance<=.001f||distance>=best)return;
            choice=index;best=distance;
        }
        Ray Local(Transform node){
            Quaternion inverse=Quaternion.Inverse(node.localRotation);
            return new Ray(inverse*(ray.origin-node.localPosition),inverse*ray.direction);
        }
        foreach(var panel in lavLeaf9)
            Check(0,Local(panel),V(0,.388f,LavWidth9*.5f),V(.079f,1.65f,LavWidth9));
        // A fixed strip stays reachable when the two leaves are folded flat.
        Check(0,ray,Lav9(.379f,.481f,.282f),V(.114f,1.3f,.073f));
        if(ray.origin.x<=LavCentre9.x-.72f&&Mathf.Abs(ray.origin.z-LavCentre9.z)<.325f){
            Check(1,Local(lavCover9),V(.216f,0,0),V(.469f,.088f,.358f));
            Check(2,ray,Lav9(.765f,.557f,.193f),V(.212f,.172f,.164f));
            Check(3,ray,Lav9(1.3f,.308f,-.222f),V(.104f,.124f,.161f));
            Check(4,ray,Lav9(.951f,.481f,.217f),V(.083f,.206f,.104f));
            Check(5,ray,Lav9(.748f,.954f,-.274f),V(.309f,.219f,.069f));
            if(b777)Check(5,ray,Lav9(1.175f,.576f,.199f),V(.193f,.092f,.051f));
            Check(6,ray,Lav9(.812f,.245f,.126f),V(.231f,.102f,.037f));
        }
        if(choice<0)return false;
        channel=choice;hit=best;
        label=choice==0?(lavOpen9?"Close lavatory door":"Open lavatory door"):
            choice==1?(lidOpen9?"Lower lid":"Lift lid"):
            choice==2?(tapTime9>0?"Turn off tap":"Run tap"):
            choice==3?(flushTime9>0?"Flushing":"Flush"):
            choice==4?"Dispense soap":
            choice==5?(hasTowel9?"Towel taken. Use WASTE below the basin.":"Take hand towel"):
            hasTowel9?"Discard towel":"Push waste flap";
        return true;
    }
}
