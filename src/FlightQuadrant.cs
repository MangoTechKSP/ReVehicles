using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public int brakeGate737=-1;
    [KSPField(isPersistant=true)] public bool automaticDump;
    [KSPField(isPersistant=true)] public int stab777;
    [KSPField(isPersistant=true)] public int vhfA789=120900;
    [KSPField(isPersistant=true)] public int vhfB789=121700;
    [KSPField(isPersistant=true)] public int vhfC789=118000;
    int Recall789(int slot)=>Boeing789.Tune(slot==0?vhfA789:slot==1?vhfB789:vhfC789,1,0);
    string Stored789(int slot)=>"  "+(Recall789(slot)*.001).ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+
        (RVText.Chinese?" | 左键调用  右键存储":" | L recall   R store");
    void Memory789(int slot,int sign)
    {
        if(sign>0){frequency=Recall789(slot);return;}
        if(slot==0)vhfA789=frequency;
        else if(slot==1)vhfB789=frequency;
        else vhfC789=frequency;
        ScreenMessages.PostScreenMessage("M"+(slot+1)+"  "+(frequency*.001).ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+" MHz",2);
    }
    JetModel.LandingSpoilers landingDump;
    bool Has737=>JetModel.Is737(aircraft);
    bool TwinStand=>Is777||Is787;
    bool GatedStand=>Has737||TwinStand;
    string GateFlapName=>!GatedStand?detent.ToString():Is787?Boeing789.Flaps[detent]:Is777?Boeing777.Flaps[detent]:JetModel.Positions[detent];
    int SpeedBrakeGate=>brakeGate737<0?(spoilers?3:0):brakeGate737;
    void SetSpeedBrakeGate(int setting)
    {
        if(WingSlides)setting=0;
        brakeGate737=Mathf.Clamp(setting,0,3);
        spoilers=brakeGate737>=2;
        // A manual selection cancels the automatic UP state. Preserve the
        // approach timer when arming immediately before touchdown.
        if(brakeGate737==0||landingDump.Deployed)landingDump.Reset();
        automaticDump=false;
    }
    float LandingBrakeTarget(float throttle,float dt)
    {
        if(brakeGate737<0)SetSpeedBrakeGate(spoilers?3:0);
        if(spoilers!=(brakeGate737>=2))SetSpeedBrakeGate(spoilers?3:0);
        float target=landingDump.Step(ref brakeGate737,loadedMains,contact,reverseWheelSpeed,
            throttle,gear>=.999f&&!retract,WingSlides,dt,aircraft==Airliner.B739&&flap<.001f);
        spoilers=brakeGate737>=2;
        automaticDump=landingDump.Deployed;
        return target;
    }
    string SpeedBrakeSetting=>!GatedStand?(spoilers?"UP":"DOWN"):SpeedBrakeGate==0?"DOWN":SpeedBrakeGate==1?"ARM":SpeedBrakeGate==2?"FLT":"UP";
    bool CanUseStand=>walk.CanPoint&&walk.Seat>=0&&walk.Seat<2&&OwnsActiveCommand()&&
        vessel.IsControllable&&!vessel.packed&&!atmosphere.Conflict&&!GuideCapturesInput;
    bool RailOnScreen(Jet jet,Jet.Switch key,out Vector2 axis)
    {
        axis=Vector2.zero;
        if(!jet.SelectorEnds(key,out var a,out var b))return false;
        var cam=walk.ViewCamera;
        var from=cam.WorldToViewportPoint(model.TransformPoint(a));
        var to=cam.WorldToViewportPoint(model.TransformPoint(b));
        if(from.z<=0||to.z<=0)return false;
        axis=new Vector2((to.x-from.x)*walk.ViewRect.width,(from.y-to.y)*walk.ViewRect.height);
        return axis.sqrMagnitude>4;
    }
    static bool ReheatGrip(Jet.Command action)=>action>=Jet.Command.ReheatC1&&action<=Jet.Command.ReheatC4;
    void BeginStandHandle(Jet jet,Jet.Switch key,Vector2 p)
    {
        if(!CanUseStand||!key.moving)return;
        selectorNode=key;
        if(IsConcorde){
            bool nose=key.action==Jet.Command.NoseCNext;
            bool heat=ReheatGrip(key.action);
            if(!nose&&!heat&&key.action!=Jet.Command.OriginalReverse)return;
            int start=nose?noseSelectorC:heat?(reheatArmedC>>key.channel)&1:reverse.Active?1:0;
            selector.Begin(false,start,nose?3:1,walk.Revision,walk.Seat,p.x,p.y,0,Screen.height*(nose?.15f:-.06f));
            return;
        }
        bool flaps=key.action==Jet.Command.FlapDown||key.action==Jet.Command.FlapUp;
        if(!flaps&&(key.action!=Jet.Command.Spoilers||WingSlides))return;
        if(!RailOnScreen(jet,key,out var axis))axis=new Vector2(0,Screen.height*.15f);
        selector.Begin(flaps,flaps?detent:GatedStand?SpeedBrakeGate:spoilers?1:0,
            flaps?LastFlapDetent:GatedStand?3:1,walk.Revision,walk.Seat,p.x,p.y,axis.x,axis.y);
    }
    Jet.Switch selectorNode;
    bool DragStandHandle(Vector2 p)
    {
        if(!CanUseStand||!selectorNode.moving||Input.GetMouseButton(1)||Input.GetMouseButton(2)||
            !selector.Flaps&&WingSlides){CancelPointer();return true;}
        bool release=Input.GetMouseButtonUp(0);
        if(!Input.GetMouseButton(0)&&!release){CancelPointer();return true;}
        if(selector.Sample(walk.Revision,walk.Seat,p.x,p.y)){
            if(IsConcorde){
                if(selectorNode.action==Jet.Command.NoseCNext)SelectNoseC(selector.Selected);
                else if(ReheatGrip(selectorNode.action)){
                    int mask=1<<selectorNode.channel;
                    reheatArmedC=selector.Selected==0?reheatArmedC&~mask:reheatArmedC|mask;
                }else if(reverse.Active!=(selector.Selected==1))ToggleReverse();
            }
            else if(selector.Flaps)SelectFlapDetent(selector.Selected);
            else if(!GatedStand)spoilers=selector.Selected!=0;
            else SetSpeedBrakeGate(selector.Selected);
            ClickPanel(selectorNode.Center);
        }
        if(!selector.Held){pointerPress.Cancel();return true;}
        bool moved=selector.Moved;
        if(moved)pointerPress.Cancel();
        if(release)selector.Cancel();
        return moved||!release;
    }
    void SwitchPitchTrim(int seat,int sign)
    {
        if(!CanUseStand||!CanDrag(AircraftInput.Grip.Column,seat)||FlightInputHandler.state==null)return;
        if(TwinStand&&!Boeing777.TrimAvailable(stab777)){
            pointerPress.Cancel();
            ScreenMessages.PostScreenMessage(RVText.T("Stabilizer cutout"),2);
            return;
        }
        if(AutopilotOn||vessel.ActionGroups[KSPActionGroup.SAS]){
            pointerPress.Cancel();
            ScreenMessages.PostScreenMessage(RVText.T("Release SAS and autopilot to trim"),2);
            return;
        }
        var stock=FlightInputHandler.state;
        stock.pitchTrim=Mathf.Clamp(stock.pitchTrim+sign*.0125f,-1,1);
        if(Airframe.Find(model,out var jet)){
            if(TwinStand)jet.TrimSwitch777(sign);
            else jet.Thumb737(seat,sign);
        }
    }
}
