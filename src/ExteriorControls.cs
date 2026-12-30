using System;
using System.Reflection;
using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public bool strobes,turnoffs,inspection,tailLogo;
    void ExteriorPanel()
    {
        void Switch(string label,ref bool on){
            if(GUILayout.Button(label+(on?"   ON":"   OFF")))on=!on;
        }
        GUILayout.Label("EXTERIOR");
        Switch("Position",ref positionLight);
        Switch("Anti-collision",ref redBeacon);
        Switch("White strobe",ref strobes);
        Switch("Landing",ref landingLight);
        Switch("Taxi",ref taxiLight);
        Switch("Runway turnoff",ref turnoffs);
        Switch("Wing inspection",ref inspection);
        Switch("Tail logo",ref tailLogo);
        GUILayout.Label(IsJumbo?"Taxi and turnoff require ground contact and gear down.":"Taxi and turnoff beams require gear down.");
        GUILayout.Label("INTERIOR");
        if(GUILayout.Button("Cabin lights"+(cabinLight?"   ON":"   OFF")))Act(Jet.Command.Lights,1);
        GUILayout.Label(CloudSubmit.Status);
    }
    void SubmitExteriorLights()
    {
        if(!HighLogic.LoadedSceneIsFlight||!vessel||vessel!=FlightGlobals.ActiveVessel||
           vessel.packed||!model||!Airframe.Find(model,out var jet))return;
        CloudSubmit.Render(jet);
    }
}

// Optional ReAtmo V1 consumer. Resolve once. No hard reference, per-frame
// scene traversal or reflection. Local anchors follow the floating origin.
internal static class CloudSubmit
{
    static readonly Jet.CloudEmitter submit=Resolve();
    static bool fault;
    static int frame=-1,accepted;
    internal static string Status=>submit==null?"ReAtmo cloud lights unavailable":fault?"Cloud receiver error":
        "ReAtmo queued "+accepted+" light samples";
    static Jet.CloudEmitter Resolve()
    {
        try{
            foreach(var a in AssemblyLoader.loadedAssemblies){
                if(!string.Equals(a.name,"ReAtmo",StringComparison.OrdinalIgnoreCase))continue;
                var t=a.assembly.GetType("ReAtmo.CloudLightApi",false);
                if(t==null)return null;
                var m=t.GetMethod("SubmitV1",BindingFlags.Public|BindingFlags.Static,null,new[]{
                    typeof(Transform),typeof(int),typeof(Vector3),typeof(Vector3),typeof(Color),
                    typeof(float),typeof(float),typeof(float)},null);
                if(m!=null&&m.ReturnType==typeof(bool))return (Jet.CloudEmitter)Delegate.CreateDelegate(typeof(Jet.CloudEmitter),m);
            }
        }catch(Exception){return null;}
        return null;
    }
    internal static void Render(Jet jet)
    {
        if(submit==null||fault||frame==Time.frameCount)return;
        frame=Time.frameCount;
        try{accepted=jet.SubmitCloudLights(submit);}
        catch(Exception){fault=true;accepted=0;}
    }
}
