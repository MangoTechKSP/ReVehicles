using UnityEngine;
using System.Linq;

public static partial class Studio
{
    static bool passageImages;
    public static void DoorFleet()
    {
        checksOnly=passageImages=true;
        try{Run();}finally{checksOnly=passageImages=false;}
    }

    public static void XlrOnly()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),acf:true,xlr:true);
    }
    public static void XlrChecksOnly()
    {
        checksOnly=true;
        try{XlrOnly();}finally{checksOnly=false;}
    }

    static void CheckLockers(Jet jet)
    {
        int n=jet.JumboBinCount;
        if(n<18)throw new System.Exception(prefix+" missing lockers "+n);
        int sample=-1;
        float nearest=999;
        void Probe(int i){
            bool aimed=jet.JumboBinProbe(i,out var ray);
            bool hit=jet.JumboFindBin(ray,1.85f,out int picked,out _);
            if(!aimed||!hit||picked!=i)
                throw new System.Exception(prefix+" bin pick "+i+" hit "+picked+" travel "+jet.JumboBinTravel(i));
        }
        for(int i=0;i<n;i++){
            Probe(i);
            jet.JumboBinProbe(i,out var ray);
            float d=Mathf.Abs(ray.origin.z-4.3f);
            if(ray.direction.x<0&&d<nearest){nearest=d;sample=i;}
        }
        if(sample<0)throw new System.Exception(prefix+" no port locker");
        jet.JumboBinProbe(sample,out var axis);
        var eye=new Vector3(.19f,.944f,axis.origin.z-1.21f);
        var target=new Vector3(-.702f,1.278f,axis.origin.z);
        Shot("locker-closed",eye,target,68);
        jet.JumboToggleBin(sample);
        jet.JumboStepBins(.106f);
        Probe(sample);
        float mid=jet.JumboBinTravel(sample);
        jet.JumboToggleBin(sample);jet.JumboStepBins(.001f);
        if(mid<=0||mid>=1||Mathf.Abs(mid-jet.JumboBinTravel(sample))>.015f)
            throw new System.Exception(prefix+" abrupt reversal");
        jet.JumboStepBins(2);
        for(int i=0;i<n;i++)jet.JumboToggleBin(i);
        jet.JumboStepBins(2);
        for(int i=0;i<n;i++){
            if(jet.JumboBinTravel(i)!=1)throw new System.Exception(prefix+" failed to open "+i);
            Probe(i);
            if(i!=sample)jet.JumboToggleBin(i);
        }
        jet.JumboStepBins(2);
        Shot("locker-open",eye,target,68);
        Shot("locker-aisle",new Vector3(0,.875f,axis.origin.z-1.48f),new Vector3(-.434f,.77f,axis.origin.z+.75f),81);
        Shot("locker-inner",new Vector3(.161f,1.226f,axis.origin.z-.29f),new Vector3(-.921f,1.318f,axis.origin.z),67);
        jet.JumboToggleBin(sample);jet.JumboStepBins(2);
        for(int i=0;i<n;i++){
            if(jet.JumboBinTravel(i)!=0)throw new System.Exception(prefix+" failed to close "+i);
            Probe(i);
        }
        Debug.Log("RVTEST "+prefix+" lockers "+n+" open, pick, reverse and close");
    }

    static void CheckPassage(Jet jet)
    {
        var d=jet.passage;
        var root=jet.root;
        var leaf=root.Find("Cabin/Flight deck door");
        var frame=root.Find("Cabin/Flight deck frame");
        if(!leaf||!frame||d.Requested||d.Travel!=0)
            throw new System.Exception(prefix+" missing frame or door not closed at spawn");
        jet.ConfigureView(false);
        var still=frame.localToWorldMatrix;
        var center=new Vector3(0,d.Mid,d.Station);
        void Aim(int side){
            var dir=Vector3.forward*side;
            if(!jet.PickDeckDoor(new Ray(center-dir*.56f,dir),1,out float hit)||Mathf.Abs(hit-.5315f)>.001f)
                throw new System.Exception("Door pick side "+side);
        }
        Aim(-1);Aim(1);
        var eye=new Vector3(0,d.Mid+.27f,d.Wall-1.294f);
        var aim=new Vector3(0,d.Mid+.065f,d.Wall);
        Shot("door-closed",eye,aim,81);
        Shot("door-inside",new Vector3(0,d.Mid+.447f,d.Wall+.953f),aim,91);
        d.Toggle();
        for(int i=0;i<80;i++){
            d.Step(.01f,false,0,0);jet.PoseDeckDoor();
            if(frame.localToWorldMatrix!=still||Quaternion.Angle(leaf.localRotation,Quaternion.Euler(0,d.Angle,0))>.08f)
                throw new System.Exception("Door follows wrong parent");
            if(i==37)Shot("door-moving",eye,aim,81);
        }
        if(d.Travel!=1||jet.PickDeckDoor(new Ray(center-Vector3.forward,Vector3.forward),2,out float stale))
            throw new System.Exception("Stale closed-door hitbox");
        var normal=leaf.localRotation*Vector3.forward;
        var grip=leaf.localPosition-leaf.localRotation*Vector3.right*.534f;
        if(!jet.PickDeckDoor(new Ray(grip+normal*.3f,-normal),.45f,out float reach))
            throw new System.Exception("Open door does not respond at the pull");
        if(d.Direction<0){
            float zMin=d.Station-.058f,zMax=d.StandZ;
            int tests=0;
            foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true)){
                if(!mf.transform.IsChildOf(frame.parent)||mf.transform==leaf)continue;
                var mat=root.worldToLocalMatrix*mf.transform.localToWorldMatrix;
                foreach(var v in mf.sharedMesh.vertices){
                    var p=mat.MultiplyPoint3x4(v);
                    if(p.z<zMin||p.z>zMax||Mathf.Abs(p.x)>.224f||p.y<d.Floor+.027f||p.y>d.Floor+.87f)continue;
                    if(tests++<3)Debug.Log("RVTEST BLOCK "+mf.name+" "+p.ToString("F4"));
                }
            }
            if(tests!=0)throw new System.Exception(prefix+" blocked pedestal clearance "+tests);
            Debug.Log("RVTEST "+prefix+" threshold clear to stand station");
        }
        Shot("door-open",eye,aim,81);
        Shot("enter",new Vector3(0,jet.neo?.653f:.942f,d.Wall-.15f),
            new Vector3(0,jet.a333?.581f:jet.dreamliner?.764f:jet.b777?.498f:jet.b767?.514f:jet.neo?.079f:.381f,jet.a333?29.19f:jet.dreamliner?28.62f:jet.b777?33.90f+jet.DeckOffset.z:jet.short767?25.35f-Boeing767Short.ForePlug:jet.b767?25.35f:jet.neo?19.15f:18.094f),86);
        d.Toggle();
        d.Step(2,true,0,d.Station);jet.PoseDeckDoor();
        if(!d.Waiting||!d.Admits(0,d.Mid,d.Station))throw new System.Exception("Closing door did not stop safely");
        d.Step(2,false,0,0);jet.PoseDeckDoor();
        if(d.Travel!=0||d.Waiting)throw new System.Exception("Door did not relatch");
        Aim(-1);Aim(1);
        if(!jet.jumbo){
            CheckLockers(jet);
            jet.EvacRestore(15);
            for(int i=0;i<4;i++)if(jet.EvacTravel(i)!=1)throw new System.Exception("Slide "+i);
            jet.EvacPose(0,0);
            Debug.Log("RVTEST "+prefix+" four exit slides restored and serviced");
        }
        Debug.Log("RVTEST "+prefix+" inner door starts closed, both faces picked, 80 hinge steps, passage, pinch and relatch");
        jet.ConfigureView(true);
    }

    static void VerifyXlr(Jet jet,Transform[] all,float[] windows)
    {
        if(windows.Length!=49||windows.Contains(-5.76f)||!windows.Contains(1.52f)||!windows.Contains(2.36f)
            ||windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f)
            throw new System.Exception("XLR plugged door 3 and window pitches");
        if(jet.ShadeCount!=94||jet.TrayCount!=150)
            throw new System.Exception("XLR cabin "+jet.ShadeCount+" shades "+jet.TrayCount+" trays");
        if(all.Count(t=>t.name=="LEAP-1A33X fan")!=2||all.Count(t=>t.name.StartsWith("XLR main door "))!=2||
           jet.switches.Count(k=>k.action==Jet.Command.XlrFuelPage)!=1)throw new System.Exception("XLR components");
        var inner=all.Where(t=>t.name=="XLR inboard flap").ToArray();
        var barrels=all.Where(t=>t.name=="XLR fixed barrel").ToArray();
        if(inner.Length!=4||barrels.Length!=2||inner.Any(t=>t.Find("ACF aft flap")))
            throw new System.Exception("XLR inboard single slot");
        var wings=new JetModel.WingResponse();
        float low=10,high=0;
        foreach(int takeoff in new[]{1,0}){
            jet.xlrTakeoffMix=takeoff;
            for(int k=0;k<=80;k++){
                float f=k/80f;
                jet.Pose(0,0,0,f,0,0,1,0,wings,0);
                if(k%20==0){
                    float target=new float[]{0,10,takeoff==1?16:14,takeoff==1?23:26,34}[k/20];
                    if(inner.Any(t=>Mathf.Abs(Quaternion.Angle(t.localRotation,Quaternion.identity)-target)>.025f))
                        throw new System.Exception("XLR inner detent "+target);
                }
                foreach(var t in barrels){
                    var rod=t.parent.Find("XLR carriage rod");
                    var delta=rod.position-t.position;
                    low=Mathf.Min(low,delta.magnitude);high=Mathf.Max(high,delta.magnitude);
                    if(Vector3.Dot(delta.normalized,t.forward)<.99999f||delta.magnitude<1.2f||delta.magnitude>1.8f)
                        throw new System.Exception("XLR carriage at "+f+" distance "+delta.magnitude);
                }
            }
        }
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        Debug.Log("RVTEST XLR 162 takeoff and approach flap positions, linkage range "+low+" to "+high);
        jet.xlrFuel=new XlrFuel();
        jet.xlrFuel.Sync(27200);
    }
    static void XlrExterior(Jet jet)
    {
        Shot("satcom",new Vector3(-2.961f,3.464f,-13.603f),new Vector3(0,2.163f,-11.421f),36);
        Shot("cowl",new Vector3(-11.92f,-1.72f,5.83f),new Vector3(-5.75f,-1.93f,3.66f),35);
        Shot("fan",new Vector3(-5.27f,-2.026f,8.50f),new Vector3(-5.75f,-2.04f,4.25f),48);
        Shot("rct",new Vector3(-5.96f,-3.4f,-9.6f),new Vector3(0,-1.9f,-3.18f),32);
    }
    static void XlrCabinStudy(Jet jet)
    {
        jet.ConfigureView(false);
        int count=0;
        for(int i=2;i<XlrSeats.Capacity;i++){
            if(!XlrSeats.HasTray(i))continue;
            XlrSeats.Seat(i,out float x,out float z);
            var eye=new Vector3(x,.65f,XlrSeats.Row(XlrSeats.RowOf(i)+1)+.13f);
            var aim=new Vector3(x,.32f,z-.308f);
            if(!jet.FindTray(new Ray(eye,aim-eye),1,out int seat,out float d)||i!=seat||d>.95f)
                throw new System.Exception("XLR tray "+i+" selected "+seat);
            count++;
        }
        var wings=new JetModel.WingResponse();
        void Animate(){
            jet.ToggleTray(22);jet.ToggleShade(7);
            for(int n=0;n<60;n++)jet.Pose(0,0,0,0,0,0,1,0,wings,.02f);
        }
        Animate();
        if(jet.TrayPosition(22)!=1||jet.TrayPosition(23)!=0||jet.ShadePosition(7)!=1||jet.ShadePosition(54)!=0)
            throw new System.Exception("XLR independent furnishings");
        Animate();
        if(count!=150||jet.TrayPosition(22)!=0||jet.ShadePosition(7)!=0)
            throw new System.Exception("XLR table/shade return");
        Debug.Log("RVTEST XLR 150 passenger table rays and independent tray/shade animation");
        int screens=0;
        for(int i=0;i<XlrSeats.Capacity;i++){
            bool expected=i>=2;
            if(jet.DisplayAxis(i,out Vector3 center,out Vector3 normal)!=expected)
                throw new System.Exception("Wrong XLR display assignment "+i);
            if(!expected)continue;
            XlrSeats.Seat(i,out float sx,out float sz);
            var axis=Quaternion.Euler(0,XlrSeats.Yaw(i),0);
            var viewer=new Vector3(sx,.65f,sz)+axis*Vector3.forward*.13f;
            var direct=new Ray(viewer,center-viewer);
            if(!jet.PassengerTouch(i,direct,1.45f,out float dist)||
                Mathf.Abs(dist-Vector3.Distance(viewer,center))>.0001f||
                jet.PassengerTouch(i,direct,dist-.01f,out _)||
                jet.PassengerTouch(i,new Ray(center-normal*.1f,normal),1,out _)||
                jet.PassengerTouch(i,new Ray(viewer,center-viewer+Vector3.up*.23f),2,out _))
                throw new System.Exception("Wrong XLR passenger ray "+i+" "+dist);
            screens++;
            if(i!=2&&i!=16&&i!=22)continue;
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(i,216,10668,359.93f,5);
            var overlay=jet.root.Find("Cabin/Selected seat display");
            if(!overlay||!overlay.gameObject.activeSelf||jet.PassengerMode!=1||
                Vector3.Distance(overlay.localPosition,center)>.00005f)
                throw new System.Exception("Seat display lost its monitor");
            Shot(i==2?"suite-info":i==16?"bulkhead-info":"coach-info",viewer,center,i==2?34:49);
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(i,216,10668,200,5.2f);
            if(jet.PassengerMode!=2)throw new System.Exception("Screen power");
            jet.CyclePassengerDisplay(i);
            if(overlay.gameObject.activeSelf||jet.PassengerMode!=0)throw new System.Exception("Welcome screen");
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(-1,0,0,0,5.3f);
            if(overlay.gameObject.activeSelf||jet.PassengerMode!=0)throw new System.Exception("Display remained on after leaving seat");
        }
        if(screens!=182||jet.root.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="Selected seat display")!=1)
            throw new System.Exception("Passenger display allocation");
        Debug.Log("RVTEST XLR 182 seat display rays, one shared quad, power, wake and view release");
        Shot("business",new Vector3(0,.89f,14.401f),new Vector3(-.04f,.443f,10.073f),72);
        Shot("suite",new Vector3(-.025f,.893f,13.028f),new Vector3(-1.192f,.289f,14.14f),72);
        Shot("economy",new Vector3(0,.889f,7.82f),new Vector3(0,.467f,3.183f),71);
        Shot("cabin",new Vector3(0,.903f,-13.554f),new Vector3(0,.472f,3.20f),68);
        Shot("aft-galley",new Vector3(0,.861f,-13.72f),new Vector3(.492f,.435f,-16.355f),74);
        foreach(int i in new[]{2,5}){
            XlrSeats.Seat(i,out float x,out float z);
            var q=Quaternion.Euler(0,XlrSeats.Yaw(i),0);
            var eye=new Vector3(x,.65f,z)+q*Vector3.forward*.13f;
            Shot(i==2?"seat-1A":"seat-2F",eye,eye+q*new Vector3(0,-.14f,1),70);
        }
    }
    static void XlrFuelStudy(Jet jet)
    {
        jet.xlrFuel.Burn(152);
        for(int n=0;n<660;n++)jet.xlrFuel.Transfer(.1f,true,true);
        if(!jet.xlrFuel.RearTransfer||!jet.xlrFuel.ForwardTransfer||!jet.xlrFuel.CenterTransfer)
            throw new System.Exception("XLR transfer annunciators");
        jet.clFuelKgPerHour=1120;
        jet.SelectCeoPage(Jet.Command.XlrFuelPage);
        jet.DrawInstruments(216,10668,0,2,0,261,216,10668,261,true,.78f,118250);
        Shot("fuel",new Vector3(0,.042f,18.703f),new Vector3(0,-.206f,19.185f),35);
        jet.SelectCeoPage(Jet.Command.EcamEng);
    }
}
