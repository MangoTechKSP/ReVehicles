using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int DeckBrown757=0x63534b,Panel757=0x72655a,Bezel757=0x34383b;
    readonly Transform[] columns757=new Transform[2];
    Transform lever757,wheelLever757;

    void FlightDeck757()
    {
        int firstSwitch=switches.Count;
        Transform flight=Begin("757 flight deck",cabin,Vector3.zero);
        cockpitFinish=true;
        Box(0x42494d,V(0,-.483f,21.11f),V(2.24f,.06f,2.31f));
        for(int s=-1;s<=1;s+=2){
            Grid(Panel757,18,13,(u,v)=>{
                float d=Mathf.Lerp(2.89f,3.62f,u),y=Mathf.Lerp(-.456f,.96f,v);
                var p=Skin757(s,d,y,.135f);
                return p;
            },s>0);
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
        CastPanel(0x413d3c,V(0,.849f,21.791f),V(2.282f,.109f,.435f),Quaternion.Euler(5,0,0),.043f);
        CastPanel(0x343332,V(0,.796f,21.587f),V(2.105f,.109f,.077f),Quaternion.identity,.030f);
        void Bezel(Vector3 p,float w,float h){
            CastPanel(0x817469,p+V(0,0,.020f),V(w+.046f,h+.036f,.044f),Quaternion.identity,.022f);
            CastPanel(Bezel757,p,V(w+.016f,h+.017f,.027f),Quaternion.identity,.010f);
            for(int s=-1;s<=1;s+=2)
                Rod(Steel,p+V(s*(w*.5f+.008f),-.016f,-.018f),p+V(s*(w*.5f+.008f),-.016f,-.024f),.0047f,7);
        }
        for(int s=-1;s<=1;s+=2){
            Bezel(V(s*.603f,.569f,21.782f),.259f,.232f);
            Bezel(V(s*.603f,.293f,21.765f),.259f,.232f);
            for(int i=0;i<2;i++){
                var p=V(s*.907f,.543f-.279f*i,21.777f);
                Rod(0x403e3b,p,p+Vector3.back*.018f,.085f,32);
                Rod(0x1b2530,p+Vector3.back*.019f,p+Vector3.back*.023f,.072f,32);
                for(int j=0;j<11;j++){
                    float a=Tau*j/12;
                    var q=p+V(.061f*Mathf.Cos(a),.061f*Mathf.Sin(a),-.026f);
                    Rod(0xbbbdab,q,q+V(.0078f*Mathf.Cos(a),.0078f*Mathf.Sin(a),0),.0019f,6);
                }
                Rod(0xe3d9bd,p+V(-.032f,.016f,-.029f),p+V(.051f,-.019f,-.029f),.0035f,8);
            }
            for(int i=0;i<3;i++){
                var p=V(s*(.384f+.081f*i),.102f,21.705f);
                CastPanel(0x554b44,p,V(.067f,.063f,.031f),Quaternion.identity,.007f);
                Rod(0x8f897d,p-Vector3.forward*.021f,p-Vector3.forward*.043f,.015f,12);
                Box(0xabaaa0,p+V(0,.008f,-.044f),V(.004f,.012f,.004f));
            }
            var key=V(s*.906f,.742f,21.682f);
            Push757(key,V(.113f,.043f,.055f),0x966835,"CAUTION",Command.Panel);
        }
        Bezel(V(0,.529f,21.781f),.318f,.211f);
        Bezel(V(0,.265f,21.763f),.318f,.210f);
        Bezel(V(-.307f,.585f,21.784f),.106f,.081f);
        CastPanel(Panel757,V(0,.736f,21.631f),V(1.443f,.129f,.151f),Quaternion.identity,.019f);
        for(int i=0;i<3;i++){
            float x=(i-1)*.279f;
            var p=V(x,.722f,21.536f);
            Dial(p.x,p.y,p.z,.029f,0x9a9991);
            string label=i==0?"SPD":i==1?"HDG":"ALT";
            Legend(label,p+V(0,.047f,-.005f),.021f,0xe0d9c7);
            Hot(i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,label,p+Vector3.back*.018f,V(.079f,.073f,.062f));
        }
        Push757(V(.552f,.706f,21.531f),V(.102f,.058f,.047f),0x688675,"CMD",Command.AP);
        Push757(V(-.75f,.747f,21.554f),V(.095f,.034f,.036f),0x737c7a,"DISENG",Command.Disconnect);
        for(int i=-1;i<=1;i++){
            var p=V(i*.218f,.666f,21.558f);
            CastPanel(0x484b4a,p,V(.133f,.027f,.026f),Quaternion.identity,.004f);
            Legend(i==0?"HDG HOLD":i<0?"SPD":"ALT HOLD",p-Vector3.forward*.014f,.012f,0xb1b6aa);
        }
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
            Push757(V(s*.096f,.243f,20.981f),V(.058f,.051f,.073f),0x986449,s<0?"FUEL L":"FUEL R",
                s<0?Command.Fuel757L:Command.Fuel757R);
            Push757(V(x,.185f,20.966f),V(.084f,.053f,.043f),0x534d43,s<0?"COM":"ATC",s<0?Command.RadioUp:Command.Send);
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
        const float roof=1.353f;
        CastPanel(DeckBrown757,V(0,roof,21.32f),V(.595f,.134f,.984f),Quaternion.Euler(-7,0,0),.046f);
        for(int k=0;k<8;k++){
            float z=20.967f+k*.103f;
            for(int j=-1;j<=1;j++){
                var p=V(j*.137f,roof-.082f,z);
                Box(0x515154,p,V(.109f,.026f,.071f));
                Rod(Al,p,p+V(0,-.053f,.018f),.0068f,9);
                Box(0xa5a291,p+V(.005f,-.052f,.017f),V(.022f,.018f,.024f));
            }
        }
        for(int i=0;i<5;i++){
            var p=V(0,roof-.087f,21.02f+i*.153f);
            CastPanel(0x5b5149,p,V(.383f,.018f,.011f),Quaternion.identity,.004f);
            Rod(0x323940,p+V(-.213f,-.006f,0),p+V(-.214f,-.031f,0),.012f,10);
            Rod(0x323940,p+V(.214f,-.006f,0),p+V(.214f,-.031f,0),.012f,10);
        }
        for(int i=0;i<2;i++){
            var p=V(i==0?-.217f:.217f,roof-.108f,21.647f);
            Rod(0x403f3c,p,p-Vector3.up*.024f,.034f,16);
            Box(0xbeb2a1,p-V(0,.029f,.008f),V(.038f,.009f,.015f));
        }
        Push757(V(-.135f,roof-.083f,21.174f),V(.088f,.045f,.056f),0x6f645a,"STROBE",Command.Strobe757);
        Push757(V(.134f,roof-.085f,21.174f),V(.085f,.046f,.056f),0x6f645a,"WING",Command.Inspect757);
        Push757(V(-.138f,roof-.082f,21.07f),V(.088f,.048f,.055f),0x746f67,"BCN",Command.Beacon);
        Push757(V(.135f,roof-.081f,21.076f),V(.084f,.049f,.056f),0x71544b,"CAB",Command.Lights);
        Flush();

        for(int s=-1;s<=1;s+=2){
            var seats=Begin("757 crew chair "+s,flight,Vector3.zero);
            CrewChair(s);
            Flush();
            seats.localPosition=V(0,.022f,Boeing757Seats.PilotZ-17.52f);
            var shaft=V(s*.535f,-.352f,21.593f);
            var node=columns757[s<0?0:1]=Begin("757 control column "+s,flight,shaft);
            var center=shaft+V(0,.616f,-.254f);
            Rod(0x34373a,shaft,center,.041f,20);
            Ball(0x35353b,center,V(.09f,.083f,.060f),20);
            for(int k=-1;k<=1;k+=2){
                Vector3 hook=center+V(k*.128f,.005f,0),tip=hook+V(.028f*k,.104f,.012f);
                Rod(0x242831,center,hook,.021f,14);
                Rod(0x292c30,hook,tip,.027f,14);
                Ball(0x292d32,tip,V(.025f,.037f,.024f),14);
                Box(0x858a90,tip+V(-.009f*k,.014f,-.012f),V(.015f,.015f,.027f));
            }
            for(int k=-1;k<=1;k+=2){
                var p=V(s*.533f+k*.144f,-.31f,21.904f);
                CastPanel(0x656b6d,p,V(.106f,.222f,.039f),Quaternion.Euler(13,0,0),.01f);
                for(int j=0;j<5;j++)Box(0x9d9e95,p+V(0,.082f-.037f*j,-.025f),V(.091f,.006f,.014f));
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
            Rod(Al,p,a,.015f,13);
            CastPanel(0x30363d,a,V(.091f,.049f,.086f),Quaternion.identity,.017f);
            Rod(Steel,a+V(0,.025f,.037f),a+V(0,.059f,.016f),.008f,10);
        }
        Push757(V(.198f,.33f,21.083f),V(.061f,.049f,.068f),0xc1bdac,"FLAP",Command.FlapDown);
        Push757(V(.198f,.325f,20.994f),V(.059f,.031f,.052f),0x807c74,"UP",Command.FlapUp);
        Flush();
        cockpitFinish=false;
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

    void Push757(Vector3 point,Vector3 size,int paint,string text,Command command)
    {
        CastPanel(paint,point,size,Quaternion.identity,.009f);
        Legend(text,point+V(0,.002f,-size.z*.51f),.018f,0xd8d3c1);
        Hot(command,text,point,size+V(.013f,.014f,.013f));
    }

    void Maps757(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            screen(V(s*.603f,.569f,21.765f),.252f,.223f,s<0?0:960,0,320,240,0);
            screen(V(s*.603f,.293f,21.748f),.251f,.223f,640,0,320,240,0);
        }
        screen(V(0,.529f,21.764f),.312f,.204f,492,6,145,194,0);
        screen(V(0,.265f,21.746f),.312f,.204f,326,6,145,194,0);
        screen(V(-.307f,.585f,21.767f),.105f,.078f,95,70,130,139,0);
        for(int i=0;i<3;i++)screen(V((i-1)*.279f,.768f,21.521f),.079f,.019f,84*(i+1),243,84,30,0);
    }

    void PoseDeck757(float pitch,float roll,float throttle,float gear)
    {
        foreach(var node in columns757)if(node)node.localRotation=Quaternion.Euler(-12*pitch,0,-74*roll);
        if(lever757)lever757.localRotation=Quaternion.Euler(32*Mathf.Clamp01(throttle),0,0);
        if(wheelLever757)wheelLever757.localRotation=Quaternion.Euler(Mathf.Lerp(-32,32,gear),0,0);
    }
}
