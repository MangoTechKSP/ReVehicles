using System.Collections.Generic;
using UnityEngine;

internal static class Airframe
{
    static readonly Dictionary<Transform, Jet> live=new Dictionary<Transform,Jet>();
    internal static Transform Install(Part part,Airliner type)
    {
        var parent=part.transform.Find("model");
        if(!parent)parent=part.transform;
        var stock=parent.GetComponentsInChildren<Renderer>();
        var stockColliders=parent.GetComponentsInChildren<Collider>();
        var jet=new Jet(parent,type);
        jet.root.localPosition=Vector3.down*JetModel.Center(type);
        jet.root.localRotation=Quaternion.Euler(-90,0,0);
        live.Add(jet.root,jet);
        foreach(var r in stock){r.enabled=false;r.forceRenderingOff=true;}
        foreach(var c in stockColliders)c.enabled=false;
        foreach(var t in jet.root.GetComponentsInChildren<Transform>())t.gameObject.layer=part.gameObject.layer;
        bool airbus=JetModel.IsAirbus(type),acf=jet.acf;
        if(jet.a388){
            for(int d=4;d<=65;d+=4){
                var half=jet.HullSection388(d);
                Hull(jet.root,new Vector3(0,half.y,Airbus380.Z(d)),new Vector3(half.x,half.z,3.98f));
            }
            for(int i=0;i<4;i++){
                float x=Airbus380.EngineX(i)*(i<2?-1:1);
                Hull(jet.root,new Vector3(x,Airbus380.EngineY(i),Airbus380.Z(Airbus380.EngineStation(i)+2.5f)),new Vector3(2.84f,2.62f,4.81f));
            }
            foreach(int side in new[]{-1,1}){
                Hull(jet.root,new Vector3(side*12.4f,-.55f,Airbus380.Z(31.5f)),new Vector3(17.7f,.71f,8.24f),Quaternion.Euler(0,side*23,side*6));
                Hull(jet.root,new Vector3(side*28.3f,1.03f,Airbus380.Z(40.9f)),new Vector3(17.5f,.39f,4.82f),Quaternion.Euler(0,side*31,side*5));
            }
        }else if(jet.jumbo){
            jet.JumboHulls();
        }else if(jet.concorde){
            jet.CollidersC();
        }else if(jet.a333){
            jet.Colliders333();
        }else if(jet.dreamliner){
            jet.Colliders789();
        }else if(jet.b777){
            jet.Colliders77w();
        }else if(jet.b767){
            jet.Colliders763();
        }else if(jet.sevenFiftySeven){
            jet.Colliders757();
        }else if(jet.original){
            jet.OriginalHulls();
        }else if(jet.six){
            jet.SixHulls();
        }else if(jet.clSeries){
            jet.ClHulls();
        }else if(type==Airliner.B739){
            jet.ErHulls();
        }else if(type==Airliner.A321Ceo){
            jet.ClassicHulls();
        }else if(JetModel.IsShortBus(type)){
            jet.A319FuselageHulls();
        }else if(airbus){
            float stretch=acf?JetModel.AcfStretch:0,shift=acf?JetModel.AcfWingShift:0;
            Hull(jet.root,new Vector3(0,0,3.77f-stretch*.5f),new Vector3(3.69f,3.9f,26.43f+stretch));
            Hull(jet.root,new Vector3(0,-.34f,18.684f),new Vector3(2.34f,2.46f,3.95f));
            Hull(jet.root,new Vector3(0,.74f,-11.89f-stretch),new Vector3(1.983f,1.91f,5.91f));
            for(int s=-1;s<=1;s+=2){
                if(jet.xlr)jet.Neo19CowlHull(s);
                else if(type==Airliner.A320Ceo){
                    // Main fan housing and smaller aft core. Preserve the
                    // 0.620 m clearance at nominal strut compression.
                    Hull(jet.root,new Vector3(s*5.75f,Jet.CeoAxis-.06f,8.15f),new Vector3(2.06f,2.24f,3.44f));
                    Hull(jet.root,new Vector3(s*5.75f,Jet.CeoAxis,5.71f),new Vector3(.90f,.90f,1.54f));
                }else Hull(jet.root,new Vector3(s*5.75f,-2,8.20f+shift),new Vector3(2.12f,2.52f,3.28f));
                Hull(jet.root,new Vector3(s*9,-.58f,2.442f+shift),new Vector3(14,.29f,2.54f),Quaternion.Euler(0,s*22,s*5));
            }
        }else{
            bool shortBody=JetModel.ShortBoeing(type);
            float cut=jet.seven?JetModel.SevenTailShift:shortBody?2.65f:0;
            float wingShift=jet.seven?JetModel.SevenWingShift:shortBody?3.27f:1.73f;
            Hull(jet.root,new Vector3(0,0,1+cut*.5f),new Vector3(3.45f,3.52f,30-cut));
            Hull(jet.root,new Vector3(0,-.28f,17.8f),new Vector3(2.54f,2.36f,4.6f));
            Hull(jet.root,new Vector3(0,.76f,-16.7f+cut),new Vector3(1.92f,1.7f,5.4f));
            if(jet.seven)jet.SevenHulls();
            else for(int s=-1;s<=1;s+=2){
                if(type==Airliner.B738)
                    Hull(jet.root,new Vector3(Jet.NgEngineX*s,Jet.NgEngineY,Jet.NgEngineZ+wingShift),new Vector3(1.82f,1.82f,2.94f));
                else Hull(jet.root,new Vector3(5.03f*s,-1.68f,3.24f+wingShift),new Vector3(1.76f,2.06f,3.16f));
                Hull(jet.root,new Vector3(s*9,.06f,-2.16f+wingShift),new Vector3(14,.29f,2.4f),Quaternion.Euler(0,s*21,s*5));
            }
        }
        // Include extended gear in placement bounds until the first unpacked
        // physics tick. Remove before spring forces are applied.
        if(HighLogic.LoadedSceneIsEditor || (HighLogic.LoadedSceneIsFlight &&
            part.vessel && part.vessel.situation==Vessel.Situations.PRELAUNCH)){
            var placement=new GameObject("Gear placement bounds").transform;
            placement.SetParent(jet.root,false);
            placement.gameObject.layer=jet.root.gameObject.layer;
            if(jet.a388){
                for(int i=0;i<5;i++){
                    float length=(Airbus380.Axles(i)-1)*Airbus380.AxlePitch(i)+.36f;
                    Hull(placement,new Vector3(Airbus380.GearX(i),Airbus380.Ground+.049f,Airbus380.GearZ(i)),
                        new Vector3(.49f,.098f,length));
                }
            }else if(jet.jumbo){
                for(int i=0;i<5;i++){
                    Hull(placement,new Vector3(jet.intercontinental?Intercontinental.GearX(i):JumboModel.Track(i),-5.43f,
                        jet.intercontinental?Intercontinental.GearZ(i):JumboModel.Station(i)),new Vector3(.32f,.10f,i==0?.19f:1.48f));
                }
            }else if(jet.concorde){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*ConcordeSystems.Track*.5f,ConcordeSystems.Ground+.049f,
                        side==0?ConcordeSystems.NoseZ:ConcordeSystems.MainZ),new Vector3(.46f,.098f,side==0?.27f:2.12f));
            }else if(jet.a333){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*Airbus333.Track*.5f,Airbus333.Ground+.052f,
                        side==0?Airbus333.NoseZ:Airbus333.MainZ),new Vector3(.54f,.104f,side==0?.36f:2.56f));
            }else if(jet.dreamliner){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*Boeing789.MainTrack*.5f,jet.DreamlinerGround+.05f,
                        side==0?Boeing789.NoseZ:JetModel.MainStation(type)),new Vector3(.52f,.10f,side==0?.33f:2.16f));
            }else if(jet.b777){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*Boeing777.MainTrack*.5f,Boeing777.Ground+.051f,
                        side==0?JetModel.NoseStation(type):Boeing777.MainZ),new Vector3(.59f,.1f,side==0?.31f:3.59f));
            }else if(jet.b767){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*Boeing767.MainTrack*.5f,Boeing767.Ground+.051f,
                        side==0?JetModel.NoseStation(type):Boeing767.MainZ),new Vector3(.42f,.1f,side==0?.28f:1.99f));
            }else if(jet.sevenFiftySeven){
                for(int side=-1;side<=1;side++)
                    Hull(placement,new Vector3(side*Boeing757.MainTrack*.5f,Boeing757.Ground+.051f,
                        side==0?JetModel.NoseStation(type):JetModel.MainStation(type)),new Vector3(.33f,.1f,side==0?.24f:1.38f));
            }else foreach(int side in new[]{-1,0,1})
                Hull(placement,new Vector3((airbus?3.795f:jet.vintage?JetModel.ClHalfTrack:2.86f)*side,airbus?-3.75f:-3.15f,
                    side==0?JetModel.NoseStation(type):JetModel.MainStation(type)),new Vector3(.17f,.1f,.18f));
        }
        jet.ShowCabin(false);
        return jet.root;
    }
    static void Hull(Transform root,Vector3 center,Vector3 size,Quaternion rotation=default(Quaternion))
    {
        var t=new GameObject("Hull").transform;
        t.SetParent(root,false);
        t.gameObject.layer=root.gameObject.layer;
        t.localPosition=center;
        t.localRotation=rotation.Equals(default(Quaternion))?Quaternion.identity:rotation;
        t.gameObject.AddComponent<BoxCollider>().size=size;
    }
    internal static void Pose(Transform root,float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,JetModel.WingResponse wings,float dt)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        j.Pose(roll,pitch,yaw,flap,spoiler,door,gear,spool,wings,dt);
    }
    internal static void Refresh(Transform root,bool exploring)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        var cam=FlightCamera.fetch?FlightCamera.fetch.mainCamera:Camera.main;
        Vector3 midpoint=j.original?root.TransformPoint(0,0,21.06f-JetModel.OriginalLength*.5f):j.six?root.TransformPoint(0,0,21.06f-JetModel.SixLength*.5f):j.clSeries?root.TransformPoint(0,0,21.06f-(j.cl500?JetModel.FiveLength:j.cl400?JetModel.FourLength:JetModel.ClLength)*.5f):j.a318?root.TransformPoint(0,0,21.06f-JetModel.A318Length*.5f):(j.a319||j.a319n)?root.TransformPoint(0,0,21.06f-JetModel.A319Length*.5f):j.seven?root.TransformPoint(0,0,JetModel.SevenTailShift*.5f):j.longBus?root.TransformPoint(0,0,-1.195f):j.shortBoeing?root.TransformPoint(0,0,1.325f):root.position;
        float range=cam?Vector3.Distance(cam.transform.position,midpoint):float.PositiveInfinity;
        float height=cam?(cam.orthographic?cam.orthographicSize:range*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)):0;
        float halfExtent=j.a388?Airbus380.Datum:j.concorde?ConcordeSystems.Datum:j.a333?Airbus333.Datum:j.dreamliner?(j.stretch787?Boeing78X.Length-Boeing789.Datum:Boeing789.Datum):j.b777?Mathf.Max(j.Datum777,(j.short777?Boeing772.Length:Boeing777.Length)-j.Datum777):j.short767?Boeing767Short.Length*.5f:j.b767?Boeing767.Datum:j.sevenFiftySeven?(j.long757?Boeing757Long.Length:Boeing757.Length)*.5f:j.jumbo?(j.intercontinental?Intercontinental.Length:JumboModel.Length)*.5f:j.original?JetModel.OriginalLength*.5f:j.clSeries?(j.cl500?JetModel.FiveLength:j.cl400?JetModel.FourLength:JetModel.ClLength)*.5f:j.er?JetModel.ErLength*.5f:j.a319n?JetModel.Neo19Span*.5f:j.shortBus?JetModel.A319Span*.5f:j.plainNg?JetModel.SevenSpan*.5f:j.longBus?22.255f:j.shortBoeing?19.735f:21.06f;
        float pixels=cam&&height>.001f?halfExtent*cam.pixelHeight/height:float.PositiveInfinity;
        j.Range(pixels,exploring);
        // Measure from the deck rather than the centre of a 70 m airliner.
        float deckDistance=cam?Vector3.Distance(cam.transform.position,
            root.TransformPoint(0,j.passage.Floor+1.2f,j.passage.Wall+1.6f)):float.PositiveInfinity;
        bool throughGlass=deckDistance<23;
        j.DeckVisibility(exploring?0:deckDistance);
        bool visible=exploring||(j.a388?range<42&&j.EntryOpen388:j.jumbo?range<39&&j.JumboOpen:j.concorde?range<28&&j.ConcordeOpen:j.a333?range<34&&j.EntryOpen333:j.dreamliner?range<36&&j.EntryOpen789:j.b777?range<39&&j.EntryOpen77w:j.b767?range<32&&j.EntryOpen763:j.sevenFiftySeven?range<28&&j.EntryOpen757:range<25);
        j.ShowCabin(visible||throughGlass);
        if(!exploring&&(visible||throughGlass))j.ConfigureView(throughGlass&&!visible);
    }
    internal static bool Find(Transform root,out Jet jet)=>live.TryGetValue(root,out jet);
    internal static void Instruments(Transform root,float speed,float alt,float vs,float pitch,float bank)
    {
        if(!root||!live.TryGetValue(root,out var jet))return;
        var mod=RVJet.ActiveAircraft;
        if(mod&&mod.ModelRoot==root)mod.UpdateDisplays(jet,speed,alt,vs,pitch,bank);
    }
    internal static void Remove(Transform root)
    {
        Jet j;
        if(ReferenceEquals(root,null)||!live.TryGetValue(root,out j))return;
        live.Remove(root);j.Release();
    }
}
