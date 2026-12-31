using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public double a333OuterKg=-1,a333TrimKg=-1;
    [KSPField(guiName="Trim tank",guiUnits=" kg",guiFormat="F0")] public float a333TrimDisplay;
    Airbus333Fuel a333Fuel;

    double FuelMass333()=>5*(part.Resources["LiquidFuel"]?.amount??0d);
    void StartFuel333()
    {
        if(!Is333)return;
        a333Fuel=new Airbus333Fuel();
        a333Fuel.Restore(FuelMass333(),a333OuterKg,a333TrimKg);
        Fields[nameof(a333TrimDisplay)].guiActive=true;
        Balance333();
    }
    double Supply333(double demand,float dt)
    {
        a333Fuel.Sync(FuelMass333());
        a333Fuel.Step(dt,(float)vessel.altitude,(float)vessel.verticalSpeed,engine,grounded&&contact);
        double request=a333Fuel.Feed(demand);
        double drawn=request>0?part.RequestResource("LiquidFuel",request):0;
        a333Fuel.Burn(drawn);
        Balance333();
        return drawn;
    }
    void Balance333()
    {
        a333OuterKg=a333Fuel.Outer;
        a333TrimKg=a333Fuel.Trim;
        a333TrimDisplay=(float)a333TrimKg;
        float dry=part.mass;
        if(HighLogic.LoadedSceneIsFlight&&part.Rigidbody)
            dry=Mathf.Max(dry,part.Rigidbody.mass-(float)(a333Fuel.Total*.001));
        var offset=part.CoMOffset;
        offset.y=a333Fuel.Offset(dry);
        part.CoMOffset=offset;
    }
}
