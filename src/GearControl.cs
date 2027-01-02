using UnityEngine;

public sealed partial class RVJet
{
    // One selector, independent of hydraulic travel. Dragging takes up
    // slack in the lever. Only a released tap or a detent commits a command.
    GearGesture gearHand;
    float gearKickUntil,gearNoticeUntil;
    string gearNotice;
    bool gearGroupReady,gearGroupUp;

    bool grounded,wheelContactReported,wheelSampleReady;

    bool HasExternalGroundContact(Part candidate)
    {
        if(candidate.PermanentGroundContact)return true;
        var hits=candidate.currentCollisions;
        if(hits==null)return false;
        for(int i=0;i<hits.Count;i++){
            var hit=hits.KeyAt(i);
            if(!hit||hit.isTrigger)continue;
            var other=hit.attachedRigidbody?hit.attachedRigidbody.GetComponentInParent<Part>():null;
            if(!other||other.vessel!=vessel)return true;
        }
        return false;
    }

    bool GearSupported()
    {
        if(contact||vessel.Splashed)return true;
        // The stock landed flag can outlive the wheel contact we reported.
        // Use the stock state until the custom suspension has sampled once.
        if(!wheelSampleReady&&vessel.Landed)return true;
        if(HasExternalGroundContact(part))return true;
        var contacts=vessel.GroundContacts;
        if(contacts!=null)foreach(var candidate in contacts)
            if(candidate&&candidate!=part&&HasExternalGroundContact(candidate))return true;
        return false;
    }

    // KSP exempts ModuleWheelBase from the idle vessel anchor. These
    // wheels run inside RVJet, so reset the timer only on this vessel.
    void ReportGroundContact()
    {
        wheelSampleReady=true;
        if(grounded)vessel.ResetRBAnchor();
        var contacts=vessel.GroundContacts;
        if(contacts==null)return;
        if(grounded){
            if(wheelContactReported&&part.GroundContact&&contacts.Contains(part))return;
            wheelContactReported=true;
            part.GroundContact=true;
            if(!contacts.Contains(part))contacts.Add(part);
            vessel.checkLanded();
        }else if(wheelContactReported){
            // Keep ownership pending until the last independent contact
            // clears. A collision between two parts of this craft is not
            // runway support, even if both colliders remain overlapped.
            if(HasExternalGroundContact(part))return;
            wheelContactReported=false;
            part.GroundContact=false;
            contacts.Remove(part);
            vessel.ResetRBAnchor();
            vessel.UpdateLandedSplashed();
        }
    }

    string GearBlocked()
    {
        if(SlidesOut)return "Gear locked down | Slides deployed";
        if(GearSupported())return "Gear locked down | Weight on wheels";
        if(open||door>.001f)return "Gear locked down | Close exterior doors";
        return null;
    }

    string GearReadout=>RVText.T(IsConcorde&&gearNeutralC?"Gear neutral":
        retract?gear<=.001f?"Gear up":"Gear retracting":
        gear>=.999f?"Gear down":"Gear extending");

    void GearMessage(string key)
    {
        gearNotice=RVText.T(key);
        gearNoticeUntil=Time.unscaledTime+2.4f;
        if(!walk.Active&&vessel==FlightGlobals.ActiveVessel)
            ScreenMessages.PostScreenMessage(gearNotice,2.4f);
    }

    // The KSP indexer updates the indicator without calling ToggleGroup.
    // SetGroup would dispatch a second action, including on a rejected pull.
    void SyncGearGroup(bool force=false)
    {
        if(!force&&gearGroupReady&&gearGroupUp==retract)return;
        if(!vessel||vessel.packed||vessel.ActionGroups==null||!OwnsFlightCommand())return;
        var binding=Actions[nameof(GearAction)];
        if(binding!=null&&(binding.actionGroup&KSPActionGroup.Gear)!=0)
            vessel.ActionGroups[KSPActionGroup.Gear]=!retract;
        gearGroupReady=true;
        gearGroupUp=retract;
    }

    void SelectGear(bool up)
    {
        gearHand.Cancel();
        if(!HighLogic.LoadedSceneIsFlight||!vessel||vessel.packed)return;
        string block=up?GearBlocked():null;
        if(block!=null){
            gearKickUntil=Time.unscaledTime+.16f;
            GearMessage(block);
        }else{
            gearKickUntil=0;
            retract=up;
            if(IsConcorde)gearNeutralC=false;
            GearMessage(up?"Gear selected UP":"Gear selected DOWN");
        }
        SyncGearGroup(true);
    }

    [KSPEvent(guiActive=true,guiName="Toggle landing gear")]
    public void Gear()=>SelectGear(IsConcorde&&gearNeutralC?retract:!retract);

    [KSPAction("Toggle landing gear",KSPActionGroup.Gear)]
    public void GearAction(KSPActionParam p)
    {
        if(p.group==KSPActionGroup.Gear&&p.type!=KSPActionType.Toggle)
            SelectGear(p.type==KSPActionType.Deactivate);
        else Gear();
    }

    string GearInputBlock()
    {
        if(!walk.CanPoint||walk.Seat<0||walk.Seat>1)return "Select a pilot seat for landing gear";
        if(!OwnsActiveCommand()||vessel.packed||!vessel.IsControllable||GuideCapturesInput||
            InputLockManager.IsLocked(ControlTypes.GROUP_GEARS))return "Landing gear input unavailable";
        return null;
    }

    void GrabGear(Vector2 p,float length)
    {
        CancelPointer();
        string reason=GearInputBlock();
        if(reason!=null){GearMessage(reason);return;}
        gearHand.Begin(walk.Seat,walk.Revision,p.x,p.y,length,retract);
    }

    bool DragGear(Vector2 p)
    {
        if(GearInputBlock()!=null||Input.GetMouseButton(1)||Input.GetMouseButton(2)||
            !gearHand.Update(walk.Seat,walk.Revision,p.x,p.y,retract)){
            gearHand.Cancel();return false;
        }
        if(!Input.GetMouseButtonUp(0)){
            if(!Input.GetMouseButton(0))gearHand.Cancel();
            return false;
        }
        bool? order=gearHand.Order;
        bool tap=!gearHand.Moved;
        gearHand.Cancel();
        if(!order.HasValue)return false;
        if(tap)Gear();else SelectGear(order.Value);
        return true;
    }

    float HandlePosition
    {
        get{
            if(gearHand.Held&&gearHand.Moved){
                float travel=gearHand.Travel;
                if(!retract&&GearBlocked()!=null)travel*=.12f;
                return retract?travel:1-travel;
            }
            return retract?0:Time.unscaledTime<gearKickUntil?.88f:1;
        }
    }
}
