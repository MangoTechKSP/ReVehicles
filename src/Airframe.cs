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
        AircraftHulls.Install(jet,type,HighLogic.LoadedSceneIsEditor ||
            (HighLogic.LoadedSceneIsFlight && part.vessel && part.vessel.situation==Vessel.Situations.PRELAUNCH));
        jet.ShowCabin(false);
        return jet.root;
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
