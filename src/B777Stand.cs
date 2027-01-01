using UnityEngine;

internal sealed partial class Jet
{
    const int Enamel777=0x17e4dec4, Handle777=0x17292829, Alloy777=0x17979b9c;
    int Walnut777=>dreamliner?0x3c4346:0x634e40;
    int Lip777=>dreamliner?0x53595c:0x796456;
    string StandFamily=>dreamliner?"787":"777";
    static readonly float[] FlapNotches789={34,26,18,10,3,-4,-11,-18,-25,-32};
    float[] StandNotches=>dreamliner?FlapNotches789:FlapNotches777;
    internal bool AutoPower789=true;
    Vector3 Stand777=>dreamliner?V(0,.269f,27.801f):V(0,.146f,33.107f);
    internal Vector3 StandView777(int seat)=>Stand777+DeckOffset+V(seat==0?-.086f:.086f,1.065f,-.385f);
    internal Vector3 StandAim777=>Stand777+DeckOffset+V(0,.253f,-.035f);
    static readonly float[] FlapNotches777={34,23,12,1,-10,-21,-32};
    Transform flapArm777,parkHandle777,alternate777;
    readonly Transform[] fuelHandles777=new Transform[2],reverseHandles777=new Transform[2];
    readonly Vector3[] reverseHinges777=new Vector3[2];
    Vector3 parkSocket777;
    float trimReturn777,trimSense777;
    internal float Reverse777;
    internal int FuelSelected777,StabMask777;
    readonly Transform[] stabGuards777=new Transform[2],stabSwitch777=new Transform[2];
    Vector3 Track777(float x,float angle,float radius)=>
        Stand777+Quaternion.Euler(angle,0,0)*V(x,radius,0);
    float HandleAngle777(bool flaps,int index)=>flaps?
        StandNotches[Mathf.Clamp(index,0,StandNotches.Length-1)]:index==0?31:index==1?18:index==2?-12:-32;

    void Arch777(float x,float width,float radius,int colour,float start=-46,float stop=46)
    {
        // The lever pivots share the centre of curvature of the gate drum.
        Vector3 Point(float u,float v)=>Track777(x+width*(u-.5f),Mathf.Lerp(start,stop,v),radius);
        Grid(colour,1,52,Point,true);
        for(int side=-1;side<=1;side+=2){
            float u=side<0?0:1;
            Grid(colour,52,1,(t,h)=>{
                var point=Point(u,t);
                return V(point.x,Mathf.Lerp(Stand777.y+.106f,point.y,h),point.z);
            },side>0);
        }
        foreach(float v in new[]{0f,1f}){
            var a=Point(0,v);var b=Point(1,v);
            Panel(colour,a,b,V(b.x,.252f,b.z),V(a.x,.252f,a.z),true);
        }
    }
    void BuildStand777(Transform deck)
    {
        Begin(StandFamily+" control stand and detent plates",deck,Vector3.zero);
        Arch777(0,.615f,.228f,Bakelite);
        Arch777(-.276f,.056f,.239f,Lip777);
        if(dreamliner){
            // Two separate cheeks leave a recessed track for the brake stalk.
            Arch777(-.211f,.026f,.239f,Walnut777);
            Arch777(-.146f,.055f,.239f,Walnut777);
            Arch777(-.186f,.019f,.231f,0x14181d,-39,38);
            for(int hand=-1;hand<=1;hand+=2)
                Arch777(-.186f+hand*.011f,.002f,.238f,0x62676b,-39,38);
        }else Arch777(-.17f,.105f,.239f,Walnut777);
        Arch777(-.082f,.043f,.239f,Lip777);
        Arch777(0,.051f,.239f,Walnut777);
        Arch777(.151f,.181f,.239f,Walnut777);
        Arch777(.281f,.046f,.239f,Lip777);
        for(int side=-1;side<=1;side+=2){
            Arch777(side*.309f,.009f,.242f,0x362c29);
            foreach(float a in dreamliner&&side>0?new[]{-41f,42f}:new[]{-40f,-13f,16f,41f})
                Fastener(Track777(side*.291f,a,.240f),.0058f,90+a);
            // Serrated slot edges, dark guide strips and end stops.
            for(int j=-1;j<=1;j+=2)
                Arch777(side*.046f+j*.013f,.003f,.237f,0x302826);
            for(int k=0;k<4;k++)
                Box(Ink777,Track777(side*.016f,-17+10*k,.240f),V(.013f,.0013f,.0025f),Quaternion.Euler(-17+10*k,0,0));
        }
        for(int i=0;i<StandNotches.Length;i++){
            float a=StandNotches[i];
            var q=Quaternion.Euler(a,0,0);
            Legend((dreamliner?Boeing789.Flaps:Boeing777.Flaps)[i],Track777(.285f,a,.241f),.011f,Ink777,90+a);
            Box(Ink777,Track777(.265f,a,.240f),V(.012f,.0016f,.003f),q);
            // Interrupted metal rail beside the flap slot, with deeper
            // detents at the ends of the takeoff and landing ranges.
            var slot=Track777(.231f,a,.245f);
            CastPanel(Alloy777,slot,V(.014f,.012f,.024f),q,.0028f);
            if(i+1==StandNotches.Length)continue;
            float angle=.5f*(a+StandNotches[i+1]);
            CastPanel(Alloy777,Track777(.231f,angle,.25f),
                V(.014f,i==2||i==(dreamliner?7:4)?.034f:.021f,dreamliner?.014f:.025f),Quaternion.Euler(angle,0,0),.003f);
        }
        for(int i=0;i<4;i++){
            float a=HandleAngle777(false,i);
            Legend(i==0?"DOWN":i==1?"ARM":i==2?"FLT":"UP",Track777(-.275f,a,.241f),.0095f,Ink777,90+a);
            Box(Ink777,Track777(-.255f,a,.240f),V(.009f,.0014f,.0026f),Quaternion.Euler(a,0,0));
        }
        if(!dreamliner){
            Legend("NOSE",Track777(-.164f,-26,.2405f),.010f,Ink777,64);
            Legend("UP",Track777(-.164f,-30,.2405f),.010f,Ink777,60);
            Legend("NOSE DN",Track777(-.164f,35,.2405f),.010f,Ink777,125);
        }
        FuelPanel777(deck);
        var brake=Stand777+Vector3.left*(dreamliner?.186f:.236f);
        spoilerArm77w=Begin(StandFamily+" speed brake",deck,brake);
        CastPanel(dreamliner?0x33383a:Alloy777,brake+V(0,.273f,0),V(.009f,.117f,.035f),Quaternion.identity,.003f);
        var grip=brake+Vector3.up*.354f;
        CastPanel(Enamel777,grip,V(.034f,.099f,.054f),Quaternion.Euler(7,0,0),.012f);
        CastPanel(Enamel777,grip+V(0,.035f,.004f),V(.043f,.047f,.062f),Quaternion.Euler(7,0,0),.016f);
        Box(Handle777,grip+V(0,-.008f,-.0285f),V(.008f,.059f,.002f),Quaternion.Euler(7,0,0));
        Legend("SPEED",grip+V(0,.045f,-.028f),.0061f,Bakelite,7);
        Legend("BRAKE",grip+V(0,.035f,-.029f),.0061f,Bakelite,7);
        Hot(Command.Spoilers,"Speed brake",grip,V(.058f,.098f,.066f),spoilerArm77w);

        var flap=Stand777+Vector3.right*.248f;
        flapArm777=Begin(StandFamily+" flap selector",deck,flap);
        CastPanel(Alloy777,flap+V(0,.274f,0),V(.012f,.121f,.031f),Quaternion.identity,.003f);
        CastPanel(Enamel777,flap+V(0,.336f,0),V(.071f,.031f,.047f),Quaternion.identity,.010f);
        Legend("FLAP",flap+V(0,.352f,0),.011f,Bakelite,90);
        Hot(Command.FlapDown,"Flap handle",flap+V(0,.337f,0),V(.078f,.049f,.055f),flapArm777);

        if(dreamliner){
            var pin=Stand777+V(-.197f,.092f,-.287f);
            Begin("787 alternate pitch trim well",deck,Vector3.zero);
            CastPanel(0x22282d,pin,V(.091f,.028f,.087f),Quaternion.identity,.008f);
            CastPanel(0x14191c,pin+V(0,.014f,0),V(.077f,.009f,.066f),Quaternion.identity,.006f);
            Legend("ALTN PITCH",pin+V(0,.015f,.036f),.0075f,Letter,90);
            Legend("NOSE UP",pin+V(0,.015f,-.036f),.0072f,Letter,90);
            alternate777=Begin("787 alternate pitch trim",deck,pin);
            for(int side=-1;side<=1;side+=2){
                var tab=pin+V(side*.017f,.023f,0);
                CastPanel(0x232429,tab,V(.032f,.022f,.055f),Quaternion.identity,.0045f);
                for(int k=-2;k<=2;k++)Box(0x44454c,tab+V(0,.011f,k*.005f),V(.026f,.002f,.002f));
            }
            Hot(Command.YokeTrim,"Alternate pitch trim",pin+Vector3.up*.032f,V(.068f,.028f,.055f),alternate777,0);
        }else{
            var trim=Stand777+Vector3.left*.139f;
            alternate777=Begin(StandFamily+" alternate pitch trim",deck,trim);
            for(int side=-1;side<=1;side+=2){
                var tab=trim+V(side*.016f,.285f,0);
                CastPanel(Enamel777,tab,V(.030f,.080f,.074f),Quaternion.identity,.010f);
                CastPanel(Enamel777,tab+V(0,.021f,-.016f),V(.030f,.043f,.064f),Quaternion.identity,.013f);
                Legend(side<0?"AL":"TN",tab+V(-side*.007f,.043f,-.014f),.007f,Bakelite,90);
                string line=side<0?"PITCH":"TRIM ";
                for(int i=0;i<5;i++)if(line[i]!=' ')Legend(line[i].ToString(),tab+V(0,.022f-.012f*i,i<3?-.0487f:-.0378f),.0095f,Bakelite);
            }
            Hot(Command.YokeTrim,"Alternate pitch trim",trim+Vector3.up*.303f,V(.064f,.052f,.079f),alternate777,0);
        }
        PowerLevers777(deck);
    }

    void FuelPanel777(Transform deck)
    {
        var q=Quaternion.Euler(50,0,0);
        var center=Stand777+V(0,.158f,-.198f);
        Vector3 PanelAt(float x,float y,float d)=>center+q*V(x,y,-d);
        CastPanel(Walnut777,center,V(.487f,.144f,.028f),q,.009f);
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Fastener(PanelAt(i*.227f,j*.055f,.015f),.0056f,50);
        Legend("FUEL CONTROL",PanelAt(.081f,.053f,.015f),.009f,Ink777,50);
        Legend("L",PanelAt(.015f,.053f,.015f),.010f,Ink777,50);
        Legend("R",PanelAt(.147f,.053f,.015f),.010f,Ink777,50);
        Legend("RUN",PanelAt(.081f,.014f,.015f),.009f,Ink777,50);
        Legend("CUTOFF",PanelAt(.081f,-.032f,.015f),.008f,Ink777,50);
        for(int side=-1;side<=1;side+=2){
            var foot=PanelAt(.081f+side*.093f,0,.016f);
            Rod(Lip777,foot-q*V(0,.042f,0),foot+q*V(0,.003f,-.055f),.007f,12);
            Rod(Lip777,foot+q*V(0,.033f,0),foot+q*V(0,.035f,-.055f),.007f,12);
            Rod(Lip777,foot+q*V(0,.003f,-.055f),foot+q*V(0,.035f,-.055f),.007f,12);
        }
        Legend(dreamliner?"L2 STAB R2":"C STAB R",PanelAt(-.105f,.054f,.015f),.011f,Ink777,50);
        Legend("NORM",PanelAt(-.189f,.029f,.015f),.008f,Ink777,50);
        Legend("CUTOUT",PanelAt(-.189f,-.021f,.015f),.008f,Ink777,50);
        for(int side=-1;side<=1;side+=2){
            float x=-.111f+side*.027f;
            CastPanel(Bakelite,PanelAt(x,0,.021f),V(.047f,.069f,.012f),q,.003f);
            Rod(0x595a5e,PanelAt(x-.021f,-.018f,.031f),PanelAt(x+.021f,-.018f,.031f),.004f,16);
            Rod(0x767576,PanelAt(x,0,.027f),PanelAt(x,0,.030f),.012f,20);
        }
        for(int i=0;i<2;i++){
            float x=.026f+.110f*i;
            var pin=PanelAt(x,0,.021f);
            Rod(0x928576,pin+q*V(0,0,.006f),pin,.026f,28);
            Rod(0x241f1c,pin,pin+q*V(0,0,-.003f),.020f,28);
        }
        for(int i=0;i<2;i++){
            float x=-.138f+i*.054f;
            var pivot=PanelAt(x,-.018f,.031f);
            stabGuards777[i]=Begin(StandFamily+" stabilizer guard "+i,deck,pivot);
            if(dreamliner){
                var face=PanelAt(x,.003f,.0585f);
                CastPanel(0xb23323,face,V(.043f,.041f,.007f),Quaternion.Euler(3,0,0),.0039f);
                for(int j=-1;j<=1;j+=2)
                    Fastener(face+V(.011f*j,0,-.0042f),.0028f,3);
            }
            for(int j=-1;j<=1;j+=2)Rod(0x822b23,PanelAt(x+j*.018f,-.018f,.031f),PanelAt(x+j*.018f,.015f,.066f),.0047f,16);
            Rod(0x972a20,PanelAt(x-.018f,.015f,.066f),PanelAt(x+.018f,.015f,.066f),.007f,20);
            for(int j=-1;j<=1;j+=2)
                Ball(0x972a20,PanelAt(x+j*.018f,.015f,.066f),V(.0068f,.007f,.007f),14);
            var pin=PanelAt(x,0,.028f);
            stabSwitch777[i]=Begin(StandFamily+" stabilizer switch "+i,deck,pin);
            Rod(Alloy777,pin,PanelAt(x,0,.050f),.0068f,18);
            Rod(0xa2a2a2,PanelAt(x,0,.046f),PanelAt(x,0,.055f),.0085f,20);
            Ball(0x979899,PanelAt(x,0,.054f),V(.0085f,.0085f,.003f),16);
            Rod(0x46484b,PanelAt(x,0,.0569f),PanelAt(x,0,.0573f),.0029f,18);
            Hot(Command.Stab777,dreamliner?(i==0?"L2 stabilizer":"R2 stabilizer"):i==0?"Center stabilizer":"Right stabilizer",PanelAt(x,0,.052f),
                V(.044f,.048f,.047f),stabSwitch777[i],i);
        }
        for(int i=0;i<2;i++){
            var pin=PanelAt(.026f+.110f*i,0,.021f);
            fuelHandles777[i]=Begin(StandFamily+" fuel control "+i,deck,pin);
            Rod(Alloy777,pin,pin+q*V(0,0,-.060f),.013f,24);
            Rod(0x33373a,pin+q*V(0,0,-.040f),pin+q*V(0,0,-.059f),.016f,26);
            var tip=pin+q*V(0,0,-.060f);
            Ball(HornEnamel737,tip,V(.022f,.020f,.022f),28);
            Hot(i==0?Command.Fuel757L:Command.Fuel757R,i==0?"Left fuel control":"Right fuel control",tip,
                V(.048f,.047f,.047f),fuelHandles777[i]);
        }
        parkSocket777=Stand777+(dreamliner?V(-.285f,.087f,-.292f):V(-.279f,.121f,-.202f));
        parkHandle777=Begin(StandFamily+" parking brake",deck,parkSocket777);
        Rod(Alloy777,parkSocket777+V(0,-.04f,0),parkSocket777+V(0,.068f,0),.007f,14);
        var top=parkSocket777+V(0,.078f,0);
        CastPanel(0x958c7f,top,V(.022f,.055f,.040f),Quaternion.Euler(15,0,0),.006f);
        CastPanel(Handle777,top+V(0,.023f,.007f),V(.043f,.014f,.040f),Quaternion.identity,.006f);
        Legend("PARK",top+V(0,.031f,.007f),.008f,Ink777,90);
        Hot(Command.Brake,"Parking brake",top,V(.053f,.062f,.052f),parkHandle777);
    }

    void Waisted777(Vector3 start,int side,float width,float waist,float rim)
    {
        Grid(Enamel777,42,36,(u,v)=>{
            float t=Mathf.Abs(2*v-1);
            float r=waist+(rim-waist)*t*t*(1.75f-.75f*t);
            if(t>.9f)r-=.0022f*Mathf.SmoothStep(0,1,(t-.9f)*10);
            return start+V(side*width*v,r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
        },side<0);
        var dx=Vector3.right*side;
        foreach(float end in new[]{0,width}){
            var at=start+dx*end;
            Rod(Enamel777,at-dx*.0004f,at+dx*.0004f,rim-.0022f,40);
        }
    }
    void PowerLevers777(Transform deck)
    {
        throttle77w=Begin(StandFamily+" thrust quadrant",deck,Stand777);
        for(int side=-1;side<=1;side+=2){
            Vector3 T(float x,float y,float z)=>Stand777+V(side*x,y,z);
            CastPanel(Handle777,T(.046f,.286f,0),V(.018f,.123f,.111f),Quaternion.identity,.006f);
            CastPanel(Handle777,T(.044f,.329f,.005f),V(.074f,.096f,.125f),Quaternion.Euler(-11,0,0),.024f);
            CastPanel(0x353439,T(.045f,.365f,-.015f),V(.064f,.093f,.072f),Quaternion.Euler(-7,0,0),.017f);
            for(int j=-1;j<=1;j+=2){
                var point=T(.081f,.331f,j*.028f);
                Rod(0x929090,point,point+Vector3.right*(.002f*side),.0047f,16);
                Box(0x171619,point+V(.0023f*side,0,0),V(.0007f,.001f,.006f));
            }
            if(dreamliner){
                for(int k=0;k<9;k++)
                    Rod(0x586064,T(.012f,.382f,.022f+.0043f*k),T(.079f,.382f,.022f+.0043f*k),.0017f,8);
                // Ribbed thumb pad, vertical support and recessed disconnect.
                CastPanel(Handle777,T(.046f,.376f,.039f),V(.069f,.013f,.046f),Quaternion.identity,.003f);
                CastPanel(Handle777,T(.046f,.366f,-.008f),V(.021f,.068f,.046f),Quaternion.Euler(-7,0,0),.009f);
            }
            var hub=T(.002f,.400f,-.014f);
            Waisted777(hub,side,.129f,.027f,.0375f);
            Rod(Lip777,T(.005f,.400f,-.014f),T(.007f,.400f,-.014f),.036f,40);
            Rod(Alloy777,T(.131f,.400f,-.014f),T(.132f,.400f,-.014f),.026f,40);
            ThrottleGrip(throttle77w,T(.065f,.400f,-.014f),V(.111f,.065f,.069f));
            if(dreamliner){
                Rod(Enamel777,T(.1315f,.400f,-.014f),T(.136f,.400f,-.014f),.031f,42);
                Rod(Lip777,T(.136f,.400f,-.014f),T(.1367f,.400f,-.014f),.024f,42);
                Rod(Enamel777,T(.1367f,.400f,-.014f),T(.137f,.400f,-.014f),.022f,42);
                for(int k=-1;k<=1;k+=2)
                    Rod(Alloy777,T(.137f,.400f+k*.014f,-.026f),T(.138f,.400f+k*.014f,-.026f),.0029f,12);
            }
            RedPlunger(throttle77w,T(dreamliner?.141f:.133f,.400f,-.014f),V(side,0,0),dreamliner?.0108f:.014f,dreamliner?Command.Thrust789:Command.Mode777,"Autothrust disconnect",12);
        }
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var hinge=V(side*.069f,.326f,.037f);
            reverseHinges777[i]=hinge;
            var pin=Stand777+hinge;
            reverseHandles777[i]=Begin(StandFamily+" reverse lever "+i,deck,pin);
            var end=pin+(dreamliner?V(0,.062f,.113f):V(0,.056f,.100f));
            CastPanel(dreamliner?Handle777:Alloy777,(pin+end)*.5f,V(.009f,.020f,dreamliner?.136f:.124f),Quaternion.FromToRotation(Vector3.forward,end-pin),.004f);
            if(dreamliner){
                Rod(0x7c8588,pin+V(.005f*side,.009f,-.003f),end+V(.005f*side,.009f,-.003f),.002f,8);
                Rod(Alloy777,end+V(.006f*side,0,0),end+V(.008f*side,0,0),.009f,24);
            }
            Rod(0x534c48,end-V(.007f,0,0),end+V(.007f,0,0),.016f,24);
            Waisted777(end-V(side*.064f,0,0),side,.058f,.016f,.023f);
            Hot(Command.OriginalReverse,"Reverse thrust levers",end-V(side*.035f,0,0),V(.060f,.044f,.048f),reverseHandles777[i]);
        }
    }
    internal void TrimSwitch777(int sign)
    {
        trimSense777=sign;
        trimReturn777=Time.unscaledTime+.20f;
    }
    void MoveStand777(float brake,float dt)
    {
        if(!throttle77w)return;
        float t=Application.isPlaying?Mathf.Min(.1f,dt):1;
        var turn=Quaternion.Euler(Mathf.Lerp(-14,23,leverThrust)-5*Reverse777,0,0);
        throttle77w.localRotation=turn;
        var lift=Quaternion.Euler(-54*Mathf.SmoothStep(0,1,Reverse777*3.8f),0,0);
        for(int j=0;j<2;j++){
            reverseHandles777[j].localPosition=Stand777+turn*reverseHinges777[j];
            reverseHandles777[j].localRotation=turn*lift;
            bool open=(StabMask777&(1<<j))!=0,cut=(StabMask777&(4<<j))!=0;
            var guard=stabGuards777[j];
            var toggle=stabSwitch777[j];
            bool clear=Quaternion.Angle(guard.localRotation,Quaternion.identity)>67;
            bool normal=Quaternion.Angle(toggle.localRotation,Quaternion.Euler(27,0,0))<2;
            MoveLever737(guard,open||(!normal&&clear&&Application.isPlaying)?-91:0,t,446);
            MoveLever737(toggle,cut&&(clear||!Application.isPlaying)?-27:27,t,420);
            MoveLever737(fuelHandles777[j],(FuelSelected777&(1<<j))==0?23:-23,t,340);
        }
        parkHandle777.localPosition=Vector3.MoveTowards(parkHandle777.localPosition,parkSocket777+Vector3.up*(parked?.036f:0),t*.24f);
        MoveLever737(alternate777,Time.unscaledTime<trimReturn777?-12*trimSense777:0,t,220);
        MoveLever737(flapArm777,HandleAngle777(true,FlapSelector),t,143);
        int index=brakeRequest737<0?(brake>.5f?3:0):brakeRequest737;
        MoveLever737(spoilerArm77w,HandleAngle777(false,index),t,183);
    }
}
