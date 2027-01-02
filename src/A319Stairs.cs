using UnityEngine;

internal sealed partial class Jet
{
    // Airbus A319 AC 2-7-0 figures 053 to 056. The optional self-contained
    // stair has a 3.34 m run and a 3.25 m rise. Intermediate angles and
    // sequence are a kinematic fit to the deployed envelope.
    internal bool AirstairsSelected=true;
    const float StairRun=3.34f,StairHeight=3.25f;
    static readonly Vector3 flightEnd=new Vector3(-StairRun/2,-StairHeight/2,0);
    static readonly Vector3 knuckle=flightEnd+new Vector3(.104f,-.107f,0);
    Transform upperStair,lowerStair,stairLid;
    readonly Transform[] rails=new Transform[4],sleeves=new Transform[4],grips=new Transform[4];
    float lastStair=-1,stairCompression;
    internal Vector3 StairFoot=>root.InverseTransformPoint(lowerStair.TransformPoint(flightEnd-knuckle+flightEnd));
    internal bool StairVisible=>upperStair&&upperStair.gameObject.activeSelf;

    void StairOpening()
    {
        float start=FrontDoor-.47f;
        Band(-1,-16.51f+NeoAft,NeoMain-BayHalf,-Mathf.PI/2,-.47f,Belly);
        Band(-1,NeoMain+BayHalf,start,-Mathf.PI/2,-.47f,Belly);
        Band(-1,-16.51f+NeoAft,start,-.47f,-.425f,StripePaint);
        Band(-1,-16.51f+NeoAft,start,-.425f,-.25f,SkinPaint);
        Band(-1,start,WellStart,-Mathf.PI/2,-.80f,Belly);
        Band(-1,start,16.49f,-.256f,-.25f,SkinPaint);
        // Recessed cassette walls mask the nose-wheel bay behind the slot.
        foreach(float z in new[]{start,16.49f})
            Grid(Guard,16,1,(u,v)=>Skin(-1,z,Mathf.Lerp(-.80f,-.256f,u),-.56f*v),z==start);
        foreach(float a in new[]{-.80f,-.256f})
            Grid(Steel,6,1,(u,v)=>Skin(-1,start+.94f*u,a,-.56f*v),a<-.4f);
        Grid(Guard,6,16,(u,v)=>Skin(-1,start+.94f*u,Mathf.Lerp(-.80f,-.256f,v),-.56f));
    }

    void Airstairs()
    {
        float z=FrontDoor;
        var hinge=Skin(-1,z,-.80f,.024f);
        stairLid=Begin("Airstair service door",root,hinge);
        void LidBand(int paint,float start,float end)=>Grid(paint,8,8,(u,v)=>
            Skin(-1,z+(u-.5f)*.936f,Mathf.Lerp(start,end,v),.009f));
        LidBand(Belly,-.80f,-.47f);
        LidBand(StripePaint,-.47f,-.425f);
        LidBand(SkinPaint,-.425f,-.256f);
        Grid(0x46535d,8,16,(u,v)=>Skin(-1,z+(u-.5f)*.936f,-.80f+.544f*v,-.008f),true);
        foreach(int j in new[]{-1,1}){
            for(int n=0;n<8;n++){
                Vector3 P(float u)=>Skin(-1,z+j*.468f,-.80f+.544f*u,.024f);
                Rod(Guard,P(n/8f),P((n+1)/8f),.006f,6);
            }
            float a=-.528f+j*.272f;
            Rod(Guard,Skin(-1,z-.468f,a,.024f),Skin(-1,z+.468f,a,.024f),.006f,6);
            var pin=Skin(-1,z+j*.32f,-.801f,.029f);
            Rod(Al,pin-Vector3.forward*.086f,pin+Vector3.forward*.086f,.015f,10);
        }
        // Local coordinates in both halves refer to their top step. A
        // displaced hinge leaves space for the two opposing stringers.
        upperStair=Begin("Integral stairs",root,Vector3.zero);
        StairFlight(0);
        lowerStair=Begin("Folding lower stairs",upperStair,knuckle);
        StairFlight(1);
        Flush();
        StairPose(0);
    }

    void StairFlight(int half)
    {
        // Build each flight around its own top tread, in absolute builder
        // coordinates for the lower flight. The hinge stays fixed in space.
        var origin=half==0?Vector3.zero:flightEnd;
        var parent=half==0?upperStair:lowerStair;
        var pivot=half==0?Vector3.zero:knuckle;
        var slope=Quaternion.Euler(0,0,Mathf.Atan2(StairHeight,StairRun)*Mathf.Rad2Deg);
        float length=flightEnd.magnitude;
        for(int n=0;n<8;n++){
            var p=origin+flightEnd*(n/8f);
            var top=p+V(-.104f,-.018f,0);
            Box(Al,top,V(.217f,.036f,.709f));
            Box(0x323e46,top+V(.004f,.02f,0),V(.174f,.006f,.677f));
            for(int i=0;i<4;i++)
                Box(0x56636a,top+V(.058f-.036f*i,.024f,0),V(.006f,.003f,.658f));
            Box(0xe9cd68,top+V(-.095f,.019f,0),V(.018f,.006f,.696f));
            foreach(int s in new[]{-1,1}){
                var mount=top+V(.025f,-.04f,s*.362f);
                Rod(Steel,mount,mount+V(0,0,s*.046f),.019f,10);
                Box(0xfff4cd,mount+V(-.064f,.043f,-s*.017f),V(.037f,.018f,.016f));
            }
        }
        foreach(int s in new[]{-1,1}){
            var side=origin+V(0,0,s*.379f);
            Box(White,side+flightEnd*.5f+slope*V(.068f,-.029f,0),V(length-.136f,.178f,.046f),slope);
            Box(Steel,side+flightEnd*.5f+slope*V(.073f,-.115f,0),V(length-.146f,.025f,.054f),slope);
            var axle=knuckle+V(0,0,s*.36f);
            if(half==0){
                Rod(Steel,axle,axle+V(0,0,s*.075f),.071f,20);
                Rod(Al,axle+V(0,0,s*.075f),axle+V(0,0,s*.097f),.038f,14);
            }else{
                var pad=origin+flightEnd+V(.064f,.029f,s*.369f);
                Box(Rubber,pad,V(.139f,.058f,.08f));
                Rod(Steel,pad,pad+V(.061f,.116f,0),.026f,10);
            }
        }
        foreach(int s in new[]{-1,1}){
            int id=2*half+(s>0?1:0);
            var foot=origin+V(0,.093f,s*.372f);
            var hand=foot+V(0,.87f,0);
            var rail=rails[id]=Begin("Airstair handrail",parent,foot,pivot);
            foreach(float q in new[]{.049f,.50f,.951f}){
                var basePoint=foot+flightEnd*q;
                Rod(Al,basePoint-V(0,.095f,0),basePoint+V(0,.304f,0),.019f,12);
                Rod(Guard,basePoint+V(0,.29f,0),basePoint+V(0,.319f,0),.022f,12);
            }
            sleeves[id]=Begin("Stair telescopic sleeve",rail,foot,foot);
            foreach(float q in new[]{.049f,.50f,.951f}){
                var post=foot+flightEnd*q;
                Rod(Steel,post+V(0,.273f,0),post+V(0,.596f,0),.015f,12);
                Rod(Guard,post+V(0,.579f,0),post+V(0,.605f,0),.017f,12);
            }
            Rod(Al,foot+V(0,.567f,0),foot+flightEnd+V(0,.567f,0),.011f,10);
            grips[id]=Begin("Stair grip",rail,foot,foot);
            foreach(float q in new[]{.049f,.50f,.951f}){
                var post=foot+flightEnd*q;
                Rod(Al,post+V(0,.555f,0),post+V(0,.87f,0),.012f,12);
            }
            Rod(0x293440,hand,hand+flightEnd,.024f,14);
            Ball(Guard,hand,V(.025f,.025f,.025f),12);
            Ball(Guard,hand+flightEnd,V(.025f,.025f,.025f),12);
        }
    }

    void StairPose(float travel)
    {
        if(!upperStair)return;
        float compression=axles[1]?Mathf.Clamp(axles[1].localPosition.y-neutral[1].y,-.20f,.25f):0;
        if(Mathf.Abs(lastStair-travel)<.00001f&&(travel<.8f||Mathf.Abs(stairCompression-compression)<.0001f))return;
        lastStair=travel;stairCompression=compression;
        float Ramp(float lo,float hi)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(lo,hi,travel));
        stairLid.localRotation=Quaternion.Euler(0,0,112*Ramp(0,.13f));
        bool visible=travel>.135f;
        if(upperStair.gameObject.activeSelf!=visible)upperStair.gameObject.SetActive(visible);
        if(!visible)return;
        float outboard=Ramp(.135f,.42f),down=Ramp(.63f,.91f);
        var p=V(Mathf.Lerp(.637f,-1.948f,outboard),Mathf.Lerp(-.84f,-.55f,Ramp(.41f,.63f)),FrontDoor);
        upperStair.localPosition=p;
        float pitch=Mathf.Atan2(StairHeight,StairRun);
        float ground=Mathf.Asin((StairHeight-compression)/(2*flightEnd.magnitude));
        upperStair.localRotation=Quaternion.Euler(0,0,(ground*down-pitch)*Mathf.Rad2Deg);
        lowerStair.localRotation=Quaternion.Euler(0,0,180*(1-Ramp(.415f,.665f)));
        for(int i=0;i<4;i++){
            // Collapse the two telescopic sections before rolling the
            // short rail into its own half of the tread cassette.
            float retract=1-Ramp(.845f,1);
            sleeves[i].localPosition=Vector3.down*(.257f*retract);
            grips[i].localPosition=Vector3.down*(.51f*retract);
            float fold=(i%2==0?-1:1)*(1-Ramp(.69f,.84f))*55;
            rails[i].localRotation=Quaternion.AngleAxis(fold,flightEnd.normalized);
        }
    }
}
