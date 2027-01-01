using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public int brakeGate737=-1;
    JetModel.LandingSpoilers liftDump737;
    bool Has737=>JetModel.Is737(aircraft);
    int SpeedGate737=>brakeGate737<0?(spoilers?3:0):brakeGate737;
    void SetSpeedGate737(int setting)
    {
        if(WingSlides)setting=0;
        brakeGate737=Mathf.Clamp(setting,0,3);
        spoilers=brakeGate737>=2;
        if(brakeGate737==0)liftDump737.Reset();
    }
    float SpoilerTarget737(float throttle,float dt)
    {
        if(brakeGate737<0)SetSpeedGate737(spoilers?3:0);
        if(spoilers!=(brakeGate737>=2))SetSpeedGate737(spoilers?3:0);
        float target=liftDump737.Step(ref brakeGate737,loadedMains,contact,reverseWheelSpeed,
            throttle,gear>=.999f&&!retract,WingSlides,dt,aircraft==Airliner.B739&&flap<.001f);
        spoilers=brakeGate737>=2;
        return target;
    }
    string GateName737=>SpeedGate737==0?"DOWN":SpeedGate737==1?"ARM":SpeedGate737==2?"FLT":"UP";
    bool MayUse737=>Has737&&walk.CanPoint&&walk.Seat>=0&&walk.Seat<2&&OwnsActiveCommand()&&
        vessel.IsControllable&&!vessel.packed&&!atmosphere.Conflict&&!tutorialVisible;
    void BeginLever737(Jet jet,Jet.Switch key,Vector2 p)
    {
        if(!MayUse737||!jet.SelectorEnds(key,out var a,out var b))return;
        bool flaps=key.action!=Jet.Command.Spoilers;
        if(!flaps&&WingSlides)return;
        var cam=walk.ViewCamera;
        var inverse=Quaternion.Inverse(cam.transform.localRotation);
        var view=walk.ViewRect;
        float focal=.5f*view.height/Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad);
        if(FlightDeckPointer.Project(walk.Eye,inverse,focal,view.center,a,out var from)&&
            FlightDeckPointer.Project(walk.Eye,inverse,focal,view.center,b,out var to)){
            var axis=to-from;
            selector.Begin(flaps,flaps?detent:SpeedGate737,flaps?8:3,walk.Revision,walk.Seat,p.x,p.y,axis.x,axis.y);
            selectorNode=key;
        }
    }
    Jet.Switch selectorNode;
    bool MoveLever737(Vector2 p)
    {
        if(!MayUse737||!selectorNode.moving||Input.GetMouseButton(1)||Input.GetMouseButton(2)||
            !selector.Flaps&&WingSlides){CancelPointer();return true;}
        if(!Input.GetMouseButton(0)||Input.GetMouseButtonUp(0)){
            bool moved=selector.Moved;
            selector.Cancel();
            if(moved)pointerPress.Cancel();
            return moved;
        }
        if(selector.Sample(walk.Revision,walk.Seat,p.x,p.y)){
            if(selector.Flaps)SelectFlapDetent(selector.Selected);
            else SetSpeedGate737(selector.Selected);
            ClickPanel(selectorNode.Center);
        }
        if(selector.Moved)pointerPress.Cancel();
        return true;
    }
    void SwitchTrim737(int seat,int sign)
    {
        if(!MayUse737||!CanDrag(AircraftInput.Grip.Column,seat)||FlightInputHandler.state==null)return;
        if(AutopilotOn||vessel.ActionGroups[KSPActionGroup.SAS]){
            pointerPress.Cancel();
            ScreenMessages.PostScreenMessage(RVText.T("Release SAS and autopilot to trim"),2);
            return;
        }
        var stock=FlightInputHandler.state;
        stock.pitchTrim=Mathf.Clamp(stock.pitchTrim+sign*.0125f,-1,1);
        if(Airframe.Find(model,out var jet))jet.Thumb737(seat,sign);
    }
}
