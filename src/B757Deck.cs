using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int DeckBrown757=0x63534b,Panel757=0x72655a,Bezel757=0x34383b;
    static readonly Vector3 Arm757=V(0,.616f,-.126f);
    readonly Transform[] columns757=new Transform[2];
    Transform lever757,wheelLever757;

    void FlightDeck757()
    {
        int firstSwitch=switches.Count;
        Transform flight=Begin("757 flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        Box(0x42494d,V(0,-.483f,21.11f),V(2.24f,.06f,2.31f));
        for(int s=-1;s<=1;s+=2){
            TwinGlazing(s,true);
            Grid(Panel757,9,17,(u,v)=>{
                var p=Skin757(s,Mathf.Lerp(3.45f,3.68f,u),Mathf.Lerp(-.456f,WindscreenLip757,v),Mathf.Lerp(.129f,.109f,v));
                if(long757)p.z-=Boeing757Long.NoseShift;
                return p;
            },s>0);
            CastPanel(0x413d3c,V(s*.622f,-.139f,21.892f),V(.998f,.642f,.138f),Quaternion.identity,.053f);
            CastPanel(0x7b726c,V(s*1.143f,-.053f,21.374f),V(.256f,.524f,1.47f),Quaternion.Euler(0,s*3.5f,0),.071f);
            Box(0x3b3f43,V(s*1.166f,.221f,21.42f),V(.177f,.027f,.997f));
            for(int k=0;k<7;k++){
                var p=V(s*1.15f,.245f,21.057f+.059f*k);
                Box(0x5e666d,p,V(.078f,.017f,.036f));
                Box(0xc1bbad,p+V(0,.014f,.009f),V(.019f,.019f,.014f));
            }
        }
        // Three banks and independently framed CRT-style displays. The
        // captain and first officer each have two units in a vertical stack.
        CastPanel(DeckBrown757,V(0,.329f,21.941f),V(2.212f,.817f,.243f),Quaternion.Euler(-4.7f,0,0),.070f);
        void Bezel(Vector3 p,float w,float h){
            CastPanel(0x817469,p+V(0,0,.020f),V(w+.046f,h+.036f,.044f),Quaternion.identity,.022f);
            CastPanel(Bezel757,p,V(w+.016f,h+.017f,.027f),Quaternion.identity,.010f);
            for(int s=-1;s<=1;s+=2)
            for(int t=-1;t<=1;t+=2)
                Fastener(p+V(s*(w*.5f+.013f),t*(h*.5f-.009f),-.0024f),.0052f);
        }
        for(int s=-1;s<=1;s+=2){
            Bezel(V(s*.603f,.569f,21.782f),.259f,.232f);
            Bezel(V(s*.603f,.293f,21.765f),.259f,.232f);
            TwinStandby(s);
            for(int i=0;i<3;i++){
                var p=V(s*(.384f+.081f*i),.102f,21.705f);
                CastPanel(0x554b44,p,V(.067f,.063f,.031f),Quaternion.identity,.007f);
                Rod(0x8f897d,p-Vector3.forward*.021f,p-Vector3.forward*.043f,.015f,12);
                Box(0xabaaa0,p+Quaternion.Euler(13,0,0)*V(0,.008f,-.044f),V(.004f,.012f,.004f),Quaternion.Euler(13,0,0));
            }
        }
        Bezel(V(0,.529f,21.781f),.318f,.211f);
        Bezel(V(0,.265f,21.763f),.318f,.210f);
        Bezel(V(-.307f,.585f,21.784f),.106f,.081f);
        ModePanelTwin();
        CastPanel(DeckBrown757,V(0,-.194f,20.952f),V(.486f,.608f,1.146f),Quaternion.identity,.056f);
        CastPanel(0x504741,V(0,.208f,21.067f),V(.441f,.143f,.585f),Quaternion.Euler(10,0,0),.026f);
        var pedestal=V(0,.116f,20.78f);
        for(int s=-1;s<=1;s+=2){
            float x=s*.135f;
            Quaternion q=Quaternion.Euler(40,0,0);
            CastPanel(0x6e6559,V(x,.122f,20.731f),V(.206f,.055f,.264f),q,.018f);
            Box(0x171d26,V(x,.166f,20.802f),V(.158f,.019f,.117f),q);
            for(int line=0;line<4;line++)Legend(line==0?"IDENT":line==1?"POS":line==2?"ROUTE":"INIT",
                V(x-.056f,.177f,20.826f)+q*V(0,0,-.02f*line),.012f,0x9db9a7,38);
            for(int line=0;line<4;line++)for(int hand=-1;hand<=1;hand+=2)
                Box(0x9b9992,V(x,.177f,20.826f)+q*V(hand*.096f,0,-.02f*line),V(.016f,.01f,.014f),q);
            for(int row=0;row<3;row++)for(int k=0;k<5;k++){
                var p=V(x,.143f,20.689f)+q*V((k-2)*.031f,row*.018f,-.038f);
                Box(0x818581,p,V(.025f,.011f,.026f),q);
            }
            // Seat the four push caps on the inclined top of the pedestal.
            // The previous buttons were recessed inside the solid pedestal.
            var slope=Quaternion.Euler(10,0,0);
            for(int i=0;i<2;i++){
                float station=i==0?-.116f:-.221f;
                var p=V(0,.208f,21.067f)+slope*V(.104f*s,.084f,station);
                string name=i==0?(s<0?"FUEL L":"FUEL R"):(s<0?"COM":"ATC");
                var key=i==0?(s<0?Command.Fuel757L:Command.Fuel757R):(s<0?Command.RadioUp:Command.Send);
                CastPanel(Guard,p,V(.092f,.026f,.057f),slope,.007f);
                CastPanel(i==0?0x986449:0x534d43,p+slope*V(0,.013f,0),V(.081f,.014f,.048f),slope,.004f);
                Legend(name,p+slope*V(0,.0203f,0),.012f,Letter,100);
                Hot(key,name,p+slope*V(0,.015f,0),V(.084f,.025f,.049f));
            }
        }
        Push757(pedestal+V(-.082f,.056f,-.287f),V(.102f,.053f,.074f),0x955240,"ENG",Command.Engine);
        Push757(pedestal+V(.083f,.057f,-.294f),V(.102f,.053f,.074f),0x7e7261,"BRK",Command.Brake);
        Push757(V(-.306f,.411f,21.797f),V(.066f,.036f,.035f),0x65707c,"TAXI",Command.Taxi);
        Push757(V(.317f,.417f,21.797f),V(.066f,.036f,.035f),0x6c7479,"LDG",Command.Landing);
        Push757(V(.313f,.331f,21.797f),V(.067f,.037f,.036f),0x6c7479,"CAB",Command.Lights);
        Push757(V(-.316f,.329f,21.799f),V(.067f,.039f,.036f),0x7b7b72,"NAV",Command.Navigation);
        for(int side=-1;side<=1;side+=2){
            var rail=V(side*.222f,.087f,20.482f);
            CastPanel(0x6d6054,rail,V(.103f,.071f,.248f),Quaternion.Euler(0,0,-22*side),.017f);
            for(int i=0;i<3;i++){
                var p=rail+V(-.012f*side,.038f,.073f-.059f*i);
                Rod(0x373c40,p,p+Vector3.up*.017f,.018f,13);
                Box(0xaba79b,p+V(.005f,.019f,.006f),V(.006f,.003f,.009f));
            }
        }
        TwinOverhead(false);
        Flush();

        for(int s=-1;s<=1;s+=2){
            var seats=Begin("757 crew chair "+s,flight,Vector3.zero);
            CrewChair(s);
            Flush();
            seats.localPosition=V(0,.022f,Boeing757Seats.PilotZ-17.52f);
            var shaft=V(s*.535f,-.352f,21.593f);
            var node=columns757[s<0?0:1]=Begin("757 control column "+s,flight,shaft);
            var center=shaft+Arm757;
            Rod(0x34373a,shaft,center,.041f,20);
            var wheel=TwinWheel(s,flight,center,"757");
            for(int hand=-1;hand<=1;hand+=2)FlightGrip(wheel,center+V(hand*.141f,.051f,.005f),V(.058f,.089f,.055f),s);
            Ball(0x35353b,center,V(.09f,.083f,.060f),20);
            for(int k=-1;k<=1;k+=2){
                Vector3 hook=center+V(k*.128f,.005f,0),tip=hook+V(.028f*k,.104f,.012f);
                Rod(0x242831,center,hook,.021f,14);
                Rod(0x292c30,hook,tip,.027f,14);
                Ball(0x292d32,tip,V(.025f,.037f,.024f),14);
                Box(0x858a90,tip+V(-.009f*k,.014f,-.012f),V(.015f,.015f,.027f));
            }
            ColumnPlate(center,.061f,.134f);
            var disconnect=center+V(s*.155f,.119f,-.021f);
            Ball(0x933b35,disconnect,V(.015f,.012f,.014f),14);
            Hot(Command.Disconnect,"CMD disconnect",disconnect,V(.05f,.04f,.04f),wheel);
            Begin("757 toe brakes "+s,flight,Vector3.zero);
            for(int k=-1;k<=1;k+=2){
                var p=V(s*.533f+k*.144f,-.31f,21.904f);
                CastPanel(0x656b6d,p,V(.106f,.222f,.039f),Quaternion.Euler(13,0,0),.01f);
                for(int j=0;j<5;j++)Box(0x9d9e95,p+Quaternion.Euler(13,0,0)*V(0,.082f-.037f*j,-.025f),V(.091f,.006f,.014f),Quaternion.Euler(13,0,0));
            }
        }
        wheelLever757=Begin("757 landing gear selector",flight,V(.305f,.189f,21.791f));
        Rod(Steel,V(.305f,.189f,21.791f),V(.305f,.189f,21.68f),.012f,14);
        Rod(0xcdc9bc,V(.283f,.189f,21.68f),V(.327f,.189f,21.68f),.036f,20);
        Hot(Command.Gear,"Landing gear",V(.305f,.189f,21.682f),V(.103f,.219f,.08f),wheelLever757);
        lever757=Begin("757 thrust quadrant",flight,V(0,.287f,21.146f));
        for(int s=-1;s<=1;s+=2){
            var p=V(.067f*s,.299f,21.146f);
            var a=p+V(0,.126f,-.065f);
            ThrottleGrip(lever757,a,V(.095f,.055f,.086f));
            Rod(Al,p,a,.015f,13);
            CastPanel(0x30363d,a,V(.091f,.049f,.086f),Quaternion.identity,.017f);
            Rod(Steel,a+V(0,.025f,.037f),a+V(0,.059f,.016f),.008f,10);
        }
        Push757(V(.198f,.33f,21.083f),V(.061f,.049f,.068f),0xc1bdac,"FLAP",Command.FlapDown);
        Push757(V(.198f,.325f,20.994f),V(.059f,.031f,.052f),0x807c74,"UP",Command.FlapUp);
        Flush();
        cockpitFinish=flightDeckFinish=false;
        AddScreens(flight);
        if(long757){
            Vector3 offset=Vector3.forward*Boeing757Long.NoseShift;
            flight.localPosition=offset;
            for(int i=firstSwitch;i<switches.Count;i++){
                var button=switches[i];
                button.shift+=offset;
                switches[i]=button;
            }
        }
        FitDeckTrim757(flight);
    }

    // The outer foredeck panels follow the taper of the windscreen and
    // pressure shell. Use the same station profiles as the exterior.
    void FitDeckTrim757(Transform flight)
    {
        float datum=long757?Boeing757Long.Datum:Boeing757.Datum;
        foreach(var filter in flight.GetComponentsInChildren<MeshFilter>()){
            var mesh=filter.sharedMesh;
            var points=mesh.vertices;
            var toRoot=root.worldToLocalMatrix*filter.transform.localToWorldMatrix;
            var toPanel=toRoot.inverse;
            bool changed=false;
            for(int i=0;i<points.Length;i++){
                var point=toRoot.MultiplyPoint3x4(points[i]);
                float station=datum-point.z;
                if(station>=3.65f)continue;
                float y=Mathf.Clamp(point.y,Body757Value(station,3)+.06f,Body757Value(station,4)-.074f);
                float width=Mathf.Abs(Skin757(1,station,y,.087f).x);
                float x=Mathf.Clamp(point.x,-width,width);
                if(Mathf.Abs(x-point.x)<.0001f&&Mathf.Abs(y-point.y)<.0001f)continue;
                points[i]=toPanel.MultiplyPoint3x4(V(x,y,point.z));
                changed=true;
            }
            if(!changed)continue;
            mesh.vertices=points;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }
    }

    void TwinOverhead(bool wide)
    {
        // Keep the forward lip behind the steep windscreen shoulder. Each
        // switch, legend and hit centre shares a single mounting datum.
        var centre=wide?V(0,1.471f,24.445f):V(0,1.390f,20.855f);
        CastPanel(DeckBrown757,centre+V(0,.049f,0),V(.656f,.102f,.970f),Quaternion.identity,.038f);
        string[] names={"GEN L","GEN R","BAT","APU","PUMP L","PUMP R","BLEED L","BLEED R","PACK L","PACK R","HEAT","ICE","BCN","CAB","STROBE","WING"};
        Command[] actions={Command.Beacon,Command.Lights,Command.Strobe757,Command.Inspect757};
        if(wide){
            names[13]="STROBE";names[14]="PANEL";
            actions[1]=Command.Strobe757;
        }
        for(int bank=-1;bank<=1;bank++){
            var datum=centre+V(.201f*bank,0,0);
            CastPanel(0x554d46,datum-V(0,.009f,0),V(.193f,.024f,.894f),Quaternion.identity,.012f);
            for(int k=0;k<8;k++){
                var p=datum+V(0,-.022f,(k-3.5f)*.108f);
                int idx=k*2+(bank>0?1:0);
                CastPanel(0x383638,p-V(0,.005f,0),V(.167f,.013f,.101f),Quaternion.identity,.006f);
                if(bank==0){
                    Rod(Trim,p,p-V(0,.015f,0),.031f,24);
                    Rod(0x191e20,p-V(0,.015f,0),p-V(0,.023f,0),.026f,24);
                    Box(0xc2bfb1,p-V(0,.024f,.010f),V(.004f,.003f,.018f));
                    continue;
                }
                Legend(names[idx],p+V(0,-.013f,-.033f),.013f,Letter,-90);
                var key=p+V(0,-.024f,.009f);
                Rod(Al,p,key,.014f,12);
                Rod(0x878580,key,key-V(0,.019f,0),.006f,10);
                var cap=key-V(0,.021f,0);
                bool active=k>=6&&(!wide||idx!=14);
                CastPanel(active?0xded7bf:Knob,cap,V(.025f,.016f,.022f),Quaternion.identity,.006f);
                if(active)Hot(actions[idx-12],names[idx],cap,V(.046f,.032f,.041f));
                for(int t=-1;t<=1;t+=2)Rod(Steel,p+V(.071f*t,-.011f,0),p+V(.071f*t,-.014f,0),.0036f,10);
            }
        }
    }

    void Push757(Vector3 point,Vector3 size,int paint,string text,Command command)
    {
        CastPanel(paint,point,size,Quaternion.identity,.009f);
        Legend(text,point+V(0,.001f,-size.z*.52f),Mathf.Min(.015f,size.x*.91f/text.Length),Letter);
        Hot(command,text,point,size+V(.013f,.014f,.013f));
    }

    // The glareshield clears the upper CRTs along the pilot sightline.
    // The two installations share controls but use their own bodies and Z station.
    void TwinStandby(int side)
    {
        for(int i=0;i<2;i++){
            var p=b767?V(side*.999f,.548f-i*.269f,25.217f):V(side*.868f,.520f-i*.267f,21.624f);
            if(!b767)CastPanel(DeckBrown757,p+Vector3.forward*.151f,V(.195f,.199f,.185f),Quaternion.identity,.012f);
            CastPanel(b767?Console763:Panel757,p+Vector3.forward*.053f,V(.204f,.202f,.095f),Quaternion.identity,.014f);
            for(int u=-1;u<=1;u+=2)
            for(int v=-1;v<=1;v+=2)
                Fastener(p+V(u*.086f,v*.085f,.005f),.006f);
            Rod(Bakelite,p+Vector3.forward*.008f,p-Vector3.forward*.001f,.094f,52);
            Rod(Steel,p-Vector3.forward*.001f,p-Vector3.forward*.003f,.088f,52);
            Rod(0x15191e,p-Vector3.forward*.003f,p-Vector3.forward*.008f,.084f,52);
            Grid(0x11151a,56,3,(t,q)=>{
                float r=q==0?.081f:q<.5f?.080f:q<.9f?.076f:.075f;
                return p+V(r*Mathf.Cos(t*Tau),r*Mathf.Sin(t*Tau),q==0?-.007f:q<.8f?-.017f:-.010f);
            },true);
        }
    }
    void TwinRoundFaces(int knots,int vs)
    {
        for(int i=0;i<2;i++){
            int x=i*164+82,y=407;
            float value=i==0?Mathf.Clamp(knots,0,450):Mathf.Clamp(vs,-6000,6000)/1000f;
            float Sweep(float v)=>i==0?(v*.72f-162)*Mathf.Deg2Rad:(v*25-90)*Mathf.Deg2Rad;
            void Radial(float turn,float from,float to,int c){
                float a=Mathf.Sin(turn),b=Mathf.Cos(turn);
                Trace(x+a*from,y+b*from,x+a*to,y+b*to,c);
            }
            for(int k=0;k<=(i==0?45:24);k++){
                float tick=i==0?k*10:(k-12)*.5f;
                float a=Sweep(tick);
                bool main=k%(i==0?5:2)==0;
                Radial(a,main?61:66,70,Cw);
                if(main){
                    string t=Mathf.Abs(tick).ToString("0");
                    Word(x+Mathf.RoundToInt(Mathf.Sin(a)*50)-4*t.Length,y+Mathf.RoundToInt(Mathf.Cos(a)*50)-4,t,Cw,2);
                }
            }
            Word(x-18,y+23,i==0?"AIRSPEED":"V/S 1000",Cw);
            Word(x-10,y-26,i==0?"KNOTS":"FT/MIN",Cw);
            if(i==1){Word(x+9,y+31,"UP",Cw);Word(x+9,y-37,"DN",Cw);}
            float pointer=Sweep(value);
            for(int n=-2;n<=2;n++)Radial(pointer+n*.017f,-14,63,0xfff8df);
            Arc(x,y,7,0,Tau,0xbcb6aa);
            Fill(x-3,y-3,7,7,0x222428);
        }
    }

    void ModePanelTwin()
    {
        float z=b767?25.149f:21.654f,y=b767?.839f:.827f;
        var q=Quaternion.identity;
        int body=b767?Console763:DeckBrown757;
        var origin=V(0,y,z);
        Vector3 Point(float x,float h,float depth=0)=>origin+V(x,h,-depth);
        CastPanel(Bakelite,Point(0,.008f,-.112f),V(1.774f,.141f,.223f),q,.023f);
        CastPanel(0x343332,Point(0,.072f,-.127f),V(1.841f,.044f,.278f),q,.019f);
        Rod(Bakelite,Point(-.884f,.072f,.016f),Point(.884f,.072f,.016f),.011f,17);
        // Recess the support behind the upper edge of the CRTs and slope
        // the outboard pads down towards each windscreen post.
        CastPanel(body,Point(0,-.078f,-.189f),V(1.768f,.082f,.130f),q,.017f);
        for(int hand=-1;hand<=1;hand+=2){
            CastPanel(body,Point(hand*(b767?1.012f:.935f),b767?-.115f:-.155f,-.193f),
                V(b767?.449f:.340f,b767?.120f:.178f,.192f),Quaternion.Euler(0,0,-hand*17),.024f);
            if(!b767)CastPanel(body,Point(hand*.937f,-.127f,-.061f),
                V(.281f,.16f,.193f),Quaternion.Euler(0,0,-hand*10),.022f);
            var end=Point(hand*(b767?1.244f:1.083f),-.112f,-.099f);
            var start=Point(hand*.878f,.073f,.014f);
            Grid(0x343332,14,5,(u,v)=>Vector3.Lerp(start,end,u)+V(0,.026f*Mathf.Sin(u*Mathf.PI),.219f*v),hand<0);
            for(int j=0;j<12;j++){
                Vector3 Edge(float t)=>Vector3.Lerp(start,end,t)+V(0,.026f*Mathf.Sin(t*Mathf.PI),0);
                Rod(Bakelite,Edge(j/12f),Edge((j+1)/12f),.014f,14);
            }
        }
        void Face(float x,float w)
        {
            CastPanel(body,Point(x,0,-.009f),V(w,.131f,.031f),q,.008f);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Fastener(Point(x+i*(w*.5f-.009f),j*.055f,.007f),.0046f);
        }
        void Key(float x,float h,string label,Command command,float w=.055f)
        {
            var p=Point(x,h,.012f);
            CastPanel(Bakelite,p,V(w+.005f,.034f,.011f),q,.005f);
            CastPanel(0x383b3c,p+Vector3.back*.011f,V(w,.027f,.016f),q,.004f);
            if(command!=Command.AP)Legend(label,p+Vector3.back*.0194f,Mathf.Min(.011f,w*.97f/label.Length),Letter);
            Hot(command,label,p+Vector3.back*.019f,V(w+.003f,.029f,.022f));
        }
        Face(0,1.046f);
        for(int i=0;i<3;i++){
            float x=(i-1)*.249f;
            var p=Point(x,-.022f,.011f);
            CastPanel(0x161818,Point(x,.022f,.010f),V(.096f,.031f,.009f),q,.005f);
            string label=i==0?"SPD":i==1?"HDG":"ALT";
            Legend(label,Point(x,.049f,.007f),.011f,Letter);
            for(int tick=-3;tick<=3;tick++){
                var a=tick*.37f;
                var d=V(Mathf.Sin(a),Mathf.Cos(a),0);
                Rod(0xcac9b5,p+d*.025f,p+d*.029f,.0009f,6);
            }
            Dial(p.x,p.y,p.z,.018f,0xaaa59a);
            Hot(i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,label,
                p+Vector3.back*.021f,V(.049f,.052f,.049f));
            Key(x+.078f,-.021f,"HOLD",i==0?Command.HoldGroundSpeed:i==1?Command.HoldHeading:Command.HoldAltitude,.063f);
            Legend(i==0?"GS":i==1?"HDG":"ALT",Point(x+.078f,.008f,.008f),.009f,Letter);
        }
        Legend("AUTO PILOT",Point(.432f,.043f,.009f),.012f,Letter);
        Key(.432f,.012f,"CMD",Command.AP,.094f);
        Key(.432f,-.035f,"DISENGAGE",Command.Disconnect,.124f);
        Legend("FLIGHT",Point(-.421f,.045f,.008f),.010f,Letter);
        Key(-.421f,.013f,"STATUS",Command.Panel,.086f);
        Key(-.421f,-.030f,"GUIDE",Command.Guide,.086f);
        for(int hand=-1;hand<=1;hand+=2){
            Face(hand*.696f,.337f);
            var p=Point(hand*.615f,0,.013f);
            CastPanel(Bakelite,p,V(.122f,.086f,.022f),q,.009f);
            Hot(Command.Panel,"Warning and caution status",p+Vector3.back*.013f,V(.12f,.084f,.016f));
            for(int row=-1;row<=1;row+=2)
                CastPanel(0x2a1c19,p+V(0,row*.020f,-.015f),V(.112f,.038f,.013f),q,.005f);
            for(int k=0;k<3;k++){
                var place=Point(hand*.763f,(1-k)*.031f,.010f);
                CastPanel(0x24272c,place,V(.117f,.029f,.013f),q,.005f);
            }
        }
    }

    void TwinModeReadouts(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        float z=b767?25.149f:21.654f,y=b767?.839f:.827f;
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<2;i++)
            screen(b767?V(side*.999f,.548f-i*.269f,25.208f):V(side*.868f,.520f-i*.267f,21.615f),
                .158f,.158f,i*164,325,164,164,0);
        for(int i=0;i<3;i++)
            screen(V((i-1)*.249f,y+.022f,z-.016f),.086f,.023f,84*(i+1),243,84,30,0);
        screen(V(.432f,y+.012f,z-.032f),.084f,.023f,336,243,70,30,0);
        for(int s=-1;s<=1;s+=2){
            screen(V(s*.615f,y,z-.035f),.103f,.072f,1100,244,88,70,0);
            for(int k=0;k<3;k++)
                screen(V(s*.763f,y+(1-k)*.031f,z-.0175f),.108f,.020f,1190,290-k*22,86,21,0);
        }
    }

    void TwinModeLights(bool warning,bool cautionOn,bool ap)
    {
        Fill(1100,281,88,33,warning?0xff3d20:0x1d1413);
        Fill(1100,244,88,33,cautionOn?0xffad27:0x211b15);
        Word(1104,290,"WARNING",warning?Cb:0x6a4341,3);
        Word(1104,253,"CAUTION",cautionOn?Cb:0x715944,3);
        Word(1196,295,"A/P CMD",ap?Cg:0x505457,2);
        Word(1196,273,"GEAR",caution=="GEAR"?Ca:0x505457,2);
        Word(1196,251,"DOORS",indicatedDoor>.01f?Ca:0x505457,2);
    }

    void Maps757(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            screen(V(s*.603f,.569f,21.765f),.252f,.223f,s<0?0:960,0,320,240,0);
            screen(V(s*.603f,.293f,21.748f),.251f,.223f,640,0,320,240,0);
        }
        screen(V(0,.529f,21.764f),.312f,.204f,492,6,145,204,0);
        screen(V(0,.265f,21.746f),.312f,.204f,326,6,145,194,0);
        screen(V(-.307f,.585f,21.767f),.105f,.078f,95,70,130,139,0);
        TwinModeReadouts(screen);
    }

    void PoseDeck757(float pitch,float roll,float throttle,float gear)
    {
        TwinColumnPose(columns757,Arm757,-12*pitch,-74*roll);
        if(lever757)lever757.localRotation=Quaternion.Euler(32*Mathf.Clamp01(throttle),0,0);
        GearLeverPose(wheelLever757,32,-32,gear);
    }
}
