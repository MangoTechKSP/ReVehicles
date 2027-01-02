using System;
using UnityEngine;

public sealed partial class RVJet
{
    XlrFuel xlrFuel;
    [KSPField(isPersistant=true)] public double xlrCenterKg=-1,xlrRearKg=-1,xlrForwardKg=-1;
    [KSPField(isPersistant=true)] public bool xlrWingPump,xlrAuxPump,xlrDeparting;
    [KSPField(isPersistant=true)] public float xlrTakeoffMix;
    [KSPField(guiName="Estimated CG",guiFormat="F1",guiUnits="% MAC")] public float xlrCg;
    [KSPField(guiName="Rear centre tank",guiFormat="F0",guiUnits=" kg")] public float xlrRear;
    [KSPField(guiName="Forward ACT",guiFormat="F0",guiUnits=" kg")] public float xlrForward;

    double XlrKilograms()=>5*(part.Resources["LiquidFuel"]?.amount??0d);

    void LoadXlr()
    {
        if(aircraft!=Airliner.A321Xlr)return;
        Fields[nameof(xlrCg)].guiActive=true;
        Fields[nameof(xlrRear)].guiActive=true;
        Fields[nameof(xlrForward)].guiActive=true;
        xlrTakeoffMix=float.IsNaN(xlrTakeoffMix)?0:Mathf.Clamp01(xlrTakeoffMix);
        xlrFuel=new XlrFuel();
        if(HighLogic.LoadedSceneIsEditor){PreviewXlrLoad();return;}
        xlrFuel.Restore(XlrKilograms(),xlrCenterKg,xlrRearKg,xlrForwardKg,xlrWingPump,xlrAuxPump);
        UpdateXlrBalance();
    }

    double editorXlrKg=-1;
    void PreviewXlrLoad()
    {
        // A craft file has no flight history. Recompute the distribution
        // from the editor slider, leaving the flight-only save data unset.
        double kg=XlrKilograms();
        if(kg==editorXlrKg)return;
        editorXlrKg=kg;
        xlrFuel.EditorLoad(kg);
        xlrCenterKg=xlrRearKg=xlrForwardKg=-1;
        xlrWingPump=xlrAuxPump=false;
        var offset=part.CoMOffset;
        offset.y=xlrFuel.Offset(part.mass);
        part.CoMOffset=offset;
        xlrCg=xlrFuel.CgPercent;
        xlrRear=xlrFuel.RearKg;
        xlrForward=xlrFuel.ForwardKg;
    }

    void LateUpdate()
    {
        if(xlrFuel!=null&&HighLogic.LoadedSceneIsEditor&&part)PreviewXlrLoad();
        if(a333Fuel!=null&&HighLogic.LoadedSceneIsEditor&&part){a333Fuel.Sync(FuelMass333());Balance333();}
        walk.Follow();
        if(model&&part&&!cargoView&&(HighLogic.LoadedSceneIsEditor||HighLogic.LoadedSceneIsFlight&&vessel))
            walk.UpdateCrew(part,model,aircraft);
        SubmitExteriorLights();
    }

    void UpdateXlrBalance()
    {
        // KSP stores the total. Infer balanced wings from that total on reload.
        xlrCenterKg=xlrFuel.CenterKg; xlrRearKg=xlrRear=xlrFuel.RearKg;
        xlrForwardKg=xlrForward=xlrFuel.ForwardKg;
        xlrAuxPump=xlrFuel.AuxPump; xlrWingPump=xlrFuel.WingPump;
        // Model +Z is part +Y. Use an absolute offset, never add it to the
        // previous frame. The model root stays fixed relative to the part.
        float dry=part.mass;
        if(HighLogic.LoadedSceneIsFlight&&part.Rigidbody)
            dry=Mathf.Max(dry,part.Rigidbody.mass-.001f*xlrFuel.TotalKg);
        Vector3 offset=part.CoMOffset;
        offset.y=xlrFuel.Offset(dry);
        xlrCg=xlrFuel.CgPercent;
        part.CoMOffset=offset;
    }

    void StepXlr(float dt)
    {
        xlrFuel.Sync(XlrKilograms());
        bool airborne=!contact&&!vessel.LandedOrSplashed;
        xlrFuel.Transfer(dt,engine,airborne);
        // Takeoff detents are retained through lift-off. Return to approach
        // when selecting clean/one or FULL. Don't switch on landing rollout.
        if(detent<2||detent==4)xlrDeparting=false;
        xlrTakeoffMix=JetModel.Approach(xlrTakeoffMix,xlrDeparting?1:0,dt,3);
    }
}
