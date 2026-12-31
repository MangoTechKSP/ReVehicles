using System;
using System.Reflection;
using UnityEngine;

// ReCivil's public PositionApi opens the player's launch-site selector. Its
// Apron is a runway-relative start, not a mapped jet bridge or a reserved
// stand. Never derive a parking pose from a scenery object or an airport ID.
internal static class GateAdapter
{
    delegate bool Surface(Collider hit,out string airport,out string low,out string high,out bool taxi);
    static readonly Func<string,bool> search;
    static readonly Func<bool> open;
    static readonly Surface surface;
    static readonly bool found;

    static T Bind<T>(Type type,string name,params Type[] args) where T:class
    {
        try{
            MethodInfo method=type.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,args,null);
            if(method==null||method.ContainsGenericParameters||method.ReturnType!=typeof(bool))return null;
            return Delegate.CreateDelegate(typeof(T),method) as T;
        }catch(Exception){return null;}
    }

    static GateAdapter()
    {
        foreach(var loaded in AssemblyLoader.loadedAssemblies){
            if(!string.Equals(loaded.name,"ReCivil",StringComparison.OrdinalIgnoreCase))continue;
            found=true;
            try{
                Type type=loaded.assembly.GetType("ReCivil.PositionApi",false);
                if(type==null)continue;
                open=Bind<Func<bool>>(type,"OpenLaunchSites");
                search=Bind<Func<string,bool>>(type,"FindAirport",typeof(string));
                Type text=typeof(string).MakeByRefType();
                surface=Bind<Surface>(type,"TryGetAirfieldSurface",typeof(Collider),text,text,text,
                    typeof(bool).MakeByRefType());
                break;
            }catch(Exception){continue;}
        }
    }

    internal static string Unavailable=>!found?"ReCivil is not installed or loaded.":
        open==null&&search==null?"This ReCivil build has no compatible airport selector.":null;

    // A blank search may use the pavement under the nose wheel. A taxiway
    // match identifies the airport only. It cannot authorize a gate start.
    static string AirportUnderNose(Transform root,Airliner type)
    {
        if(surface==null)return null;
        float ground=type==Airliner.Concorde?ConcordeSystems.Ground:type==Airliner.A333?Airbus333.Ground:type==Airliner.B788?Boeing788.Ground:JetModel.Is787(type)?Boeing789.Ground:JetModel.Is777(type)?Boeing777.Ground:JetModel.Is767(type)?Boeing767.Ground:JetModel.Is757(type)?Boeing757.Ground:JetModel.IsJumbo(type)?-5.48f:JetModel.IsAirbus(type)?-3.8f:-3.2f;
        var origin=root.TransformPoint(0,ground+1,JetModel.NoseStation(type));
        var hits=Physics.RaycastAll(origin,-root.up,1.6f*Mathf.Abs(root.lossyScale.y),
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        float nearest=float.PositiveInfinity;
        string result=null;
        foreach(var h in hits){
            if(!h.collider||h.distance>=nearest||Vector3.Dot(h.normal,root.up)<.5f)continue;
            if(surface(h.collider,out string id,out _,out _,out _)&&IsAirportCode(id)){
                result=id;
                nearest=h.distance;
            }
        }
        return result;
    }

    static bool IsAirportCode(string s)
    {
        if(s==null||(s.Length!=3&&s.Length!=4))return false;
        for(int i=0;i<s.Length;i++)if(s[i]<'A'||s[i]>'Z')return false;
        return true;
    }

    internal static bool Open(Transform root,Airliner type,string query,out string reason)
    {
        reason=Unavailable;
        if(reason!=null)return false;
        string code=(query??"").Trim().ToUpperInvariant();
        if(code.Length!=0&&!IsAirportCode(code)){
            reason="Enter an IATA or ICAO airport code, or leave it blank. Gate IDs are unavailable.";
            return false;
        }
        if(code.Length!=0&&search==null){
            reason="This ReCivil build cannot search by code. Clear the code to browse airports.";
            return false;
        }
        if(code.Length==0&&search!=null){
            try{code=AirportUnderNose(root,type)??"";}
            catch(Exception){code="";}
        }
        if(code.Length==0&&open==null){
            reason="Enter an IATA or ICAO code. This ReCivil build only supports airport search.";
            return false;
        }
        try{
            if(code.Length>0?search(code):open()){
                reason="ReCivil selector opened. Verify the airport, Apron availability and clearance before confirming.";
                return true;
            }
            reason="ReCivil declined the selector. Check the Earth flight scene and camera availability.";
        }catch(Exception){
            reason="ReCivil airport selector failed. No departure was requested.";
        }
        return false;
    }
}

public sealed partial class RVJet
{
    string DepartureBlock()
    {
        if(HighLogic.LoadedSceneIsEditor)return "Use ReCivil Launch Sites in the editor to enable an apron start.";
        if(!OwnsActiveCommand()||!model||vessel.packed||!part.Rigidbody||FlightDriver.Pause||!Application.isFocused)
            return "Use the active aircraft in an unpacked, unpaused flight.";
        bool bothMains=IsConcorde||IsJumbo||UsesTwinJet||aircraft==Airliner.B732||aircraft==Airliner.A318||aircraft==Airliner.A321Xlr;
        if(!contact||!grounded||!vessel.LandedOrSplashed||vessel.situation==Vessel.Situations.SPLASHED||
           !(gear>=.999f)||retract||(bothMains&&loadedMains!=3))
            return "Park with the landing gear down and loaded.";
        if(!(vessel.srfSpeed<.10))return "Stop the aircraft before selecting a departure.";
        if(!vessel.ActionGroups[KSPActionGroup.Brakes])return "Set the parking brake.";
        if(engine||!(spool<.02f)||!(vessel.ctrlState.mainThrottle<.01f)||
           ((IsConcorde||IsJumbo)&&!(quadN1A<.02f&&quadN1B<.02f&&quadN1C<.02f&&quadN1D<.02f))||
           (UsesTwinJet&&(spool757L>=.02f||spool757R>=.02f)))
            return "Close the throttle, shut down all engines and wait for the fans to stop.";
        if(!Airframe.Find(model,out var jet)||jet==null)return "Wait for the aircraft model to load.";
        if(jet.EvacMovingOrDeployed)return "Clear all evacuation slides before selecting a departure.";
        if(open||entryMask!=0||!(door<=.001f))return "Close all aircraft doors.";
        if(walk.Active)return "Leave cabin view before opening ReCivil.";
        if(ReVehiclesBridge.PositionOpen)return "ReCivil is already open.";
        return null;
    }

    internal string GateStatus=>GateAdapter.Unavailable??DepartureBlock()??
        "ReCivil runway / apron selector only. Gate ID, occupancy and clearances are not available.";

    internal bool OpenDepartureDesk(string airport,out string reason)
    {
        reason=GateAdapter.Unavailable??DepartureBlock();
        return reason==null&&GateAdapter.Open(model,aircraft,airport,out reason);
    }
}

// Optional, read-only, main-thread queries for an airport provider. These
// return geometry only. A positive result does not certify parking clearance
// or permit a move. Requery world points after each floating-origin shift.
public static class ReVehiclesGateApi
{
    static bool Resolve(Vessel vessel,out Jet jet)
    {
        jet=null;
        if(!HighLogic.LoadedSceneIsFlight||!vessel||vessel.packed||!vessel.rootPart||
            vessel.parts==null||vessel.parts.Count!=1)return false;
        var module=vessel.rootPart.FindModuleImplementing<RVJet>();
        return module&&module.ModelRoot&&Airframe.Find(module.ModelRoot,out jet)&&jet!=null;
    }

    // Conservative planning envelope in metres with doors and stairs stowed.
    // Height includes strut variation. 747-400 uses the wider loaded span.
    public static bool TryGetEnvelope(Vessel vessel,out string variant,out float length,out float span,out float height)
    {
        variant=null;
        length=span=height=0;
        if(!Resolve(vessel,out var jet))return false;
        var scale=jet.root.lossyScale;
        if(!(scale.x>0&&scale.y>0&&scale.z>0)||float.IsInfinity(scale.x+scale.y+scale.z))return false;
        switch(jet.type){
            case Airliner.B752:length=Boeing757.Length;span=Boeing757.Span;height=Boeing757.Height;break;
            case Airliner.B753:length=Boeing757Long.Length;span=Boeing757Long.Span;height=Boeing757Long.Height;break;
            case Airliner.B772:length=Boeing772.Length;span=Boeing772.Span;height=Boeing772.Height;break;
            case Airliner.Concorde:length=ConcordeSystems.Length;span=ConcordeSystems.Span;height=ConcordeSystems.Height;break;
            case Airliner.A333:length=Airbus333.Length;span=Airbus333.Span;height=Airbus333.Height;break;
            case Airliner.B789:length=Boeing789.Length;span=Boeing789.Span;height=Boeing789.Height;break;
            case Airliner.B788:length=Boeing788.Length;span=Boeing789.Span;height=Boeing788.Height;break;
            case Airliner.B78X:length=Boeing78X.Length;span=Boeing789.Span;height=Boeing78X.Height;break;
            case Airliner.B77W:length=Boeing777.Length;span=Boeing777.Span;height=Boeing777.Height;break;
            case Airliner.B762:length=Boeing767Short.Length;span=Boeing767Short.Span;height=Boeing767.Height;break;
            case Airliner.B763:length=Boeing767.Length;span=Boeing767.Span;height=Boeing767.Height;break;
            case Airliner.B744:length=JumboModel.Length;span=64.92f;height=19.51f;break;
            case Airliner.B748:length=Intercontinental.Length;span=Intercontinental.Span;height=19.40f;break;
            case Airliner.B732:length=JetModel.OriginalLength;span=JetModel.OriginalSpan;break;
            case Airliner.B733:length=JetModel.ClLength;span=JetModel.ClSpan;break;
            case Airliner.B734:length=JetModel.FourLength;span=JetModel.ClSpan;break;
            case Airliner.B735:length=JetModel.FiveLength;span=JetModel.ClSpan;break;
            case Airliner.B736:length=JetModel.SixLength;span=JetModel.SixSpan;break;
            case Airliner.B737:length=JetModel.SevenLength;span=JetModel.SevenSpan;break;
            case Airliner.B738:case Airliner.Max8:length=39.52f;span=35.8f;break;
            case Airliner.Max9:case Airliner.B739:length=42.16f;span=35.8f;break;
            case Airliner.A318:length=JetModel.A318Length;span=JetModel.A318Span;break;
            case Airliner.A319:length=JetModel.A319Length;span=JetModel.A319Span;break;
            case Airliner.A319Neo:length=JetModel.A319Length;span=JetModel.Neo19Span;break;
            case Airliner.A320Ceo:length=37.57f;span=34.10f;break;
            case Airliner.A320Neo:length=37.57f;span=35.8f;break;
            case Airliner.A321Acf:case Airliner.A321Ceo:case Airliner.A321Xlr:length=44.51f;span=35.8f;break;
            default:return false;
        }
        if(height==0)height=13.1f;
        length*=scale.z;span*=scale.x;height*=scale.y;
        variant=JetModel.Title(jet.type);
        return true;
    }

    public static bool TryGetDoor(Vessel vessel,string doorId,out Vector3 sill,out Vector3 outboard)
    {
        sill=outboard=Vector3.zero;
        if(string.IsNullOrEmpty(doorId)||doorId.Length!=2||!Resolve(vessel,out var jet))return false;
        var names=JetModel.EntryNames(jet.type);
        for(int i=0;i<names.Length;i++){
            if(!string.Equals(names[i],doorId,StringComparison.OrdinalIgnoreCase))continue;
            var point=jet.EntrySill(i);
            sill=jet.root.TransformPoint(point);
            outboard=jet.root.right*Mathf.Sign(point.x);
            return true;
        }
        return false;
    }
}
