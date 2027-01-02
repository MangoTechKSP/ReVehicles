using System;

internal static class ModelTests
{
    static void Check(bool ok, string name)
    {
        if(!ok){
            Console.Error.WriteLine(name);
            throw new InvalidOperationException(name);
        }
    }
    static void Near(double actual, double expected, double tolerance, string name)
    {
        Check(Math.Abs(actual - expected) <= tolerance, name);
    }
    static void CheckInputs()
    {
        for(int bits=0;bits<16;bits++){
            var expected=(bits&1)!=0?AircraftInput.StartResult.Running:
                (bits&2)!=0?AircraftInput.StartResult.Slides:
                (bits&4)!=0?AircraftInput.StartResult.Doors:
                (bits&8)!=0?AircraftInput.StartResult.Conflict:AircraftInput.StartResult.Start;
            Check(AircraftInput.Start((bits&1)!=0,(bits&2)!=0,(bits&4)!=0,(bits&8)!=0)==expected,"stage interlock "+bits);
        }
        var click=new AircraftInput.Press();
        for(int b=0;b<=1;b++){
            click.Begin(b,0,1,174,502);
            Check(click.Held&&click.Button==b&&click.End(b,0,1,176,504),"press and release on target");
            Check(!click.Held&&!click.End(b,0,1,174,502),"single use event");
            click.Begin(b,2,1,100,300);
            Check(!click.End(1-b,2,1,100,300),"wrong button");
            click.Begin(b,2,1,100,300);
            Check(!click.End(b,3,1,100,300),"wrong target");
            click.Begin(b,2,1,100,300);
            Check(!click.End(b,2,2,100,300),"view changed");
            click.Begin(b,2,1,100,300);
            click.Move(1,100,304);
            Check(!click.End(b,2,1,100,300),"drag away and return cancelled");
            click.Begin(b,2,1,100,300);
            click.Cancel();
            Check(!click.End(b,2,1,100,300),"overlay interrupted");
        }
        click.Begin(2,2,1,100,300);
        Check(!click.Held,"middle drag cannot press");
        click.Begin(0,-1,1,100,300);
        Check(!click.Held,"empty space cannot press");
        var drag=new AircraftInput.Drag();
        foreach(float height in new[]{720f,1080f,2160f}){
            float x=height*.5f,y=height*.52f;
            foreach(float direction in new[]{-1f,1f}){
                drag.Begin(AircraftInput.Grip.Throttle,0,42,x,y,height,.1f,direction);
                drag.Sample(0,42,x+height*.12f*direction,y+3);
                Near(drag.Lever,.6,.0001,"advance along gate from either seat");
                drag.Sample(0,42,x+height*.12f*direction,y+160);
                Near(drag.Lever,.6,.0001,"axis stays latched");
                drag.Begin(AircraftInput.Grip.Throttle,0,42,x,y,height,.1f,direction);
                drag.Sample(0,42,x-5,y-height*.12f);
                Near(drag.Lever,.6,.0001,"vertical fallback");
            }
            drag.Begin(AircraftInput.Grip.Column,-1,4,x,y,height,0);
            Check(!drag.Held,"walking cannot steer");
            drag.Begin(AircraftInput.Grip.Throttle,2,4,x,y,height,0);
            Check(!drag.Held,"engineer cannot drag power");
            drag.Begin(AircraftInput.Grip.Throttle,0,7,x,y,height,.31f);
            Check(!drag.Sample(0,7,x+100,y-3)&&!drag.Moved,"throttle needs vertical intent");
            Check(drag.Sample(0,7,x,y-height*.12f),"throttle capture");
            Near(drag.Lever,.81,.00001,"incremental power");
            Check(drag.Sample(0,7,x,y-height*.42f)&&drag.Lever==1,"forward stop");
            drag.Sample(0,7,x,y-height*.36f);
            Near(drag.Lever,.75,.00001,"back from stop");
            Check(drag.Sample(0,7,x,y+height*.18f)&&drag.Lever==0,"idle stop");
            Check(!drag.Sample(1,7,x,y)&&!drag.Held,"changed seats during drag");
            drag.Begin(AircraftInput.Grip.Column,1,5,x,y,height,0);
            Check(!drag.Sample(1,5,x+2,y-2),"column deadband");
            Check(drag.Sample(1,5,x+height*.08f,y+height*.16f),"pull pitch");
            Near(drag.Pitch,1,.00001,"up pitch");
            Near(drag.Roll,.5,.00001,"right bank");
            drag.Sample(1,5,x-height*.4f,y-height*.4f);
            Check(drag.Roll==-1&&drag.Pitch==-1,"forward left travel limit");
            Check(!drag.Sample(1,6,x,y)&&!drag.Held&&drag.Roll==0&&drag.Pitch==0,"view change release");
            drag.Begin(AircraftInput.Grip.Throttle,0,4,x,y,height,.35f);
            Check(!drag.Sample(0,4,x,float.NaN)&&!drag.Held,"invalid cursor");
            drag.Begin(AircraftInput.Grip.Throttle,0,4,x,y,height,float.NaN);
            Check(!drag.Held,"invalid power");
        }
        foreach(Airliner type in new[]{Airliner.Max8,Airliner.Max9}){
            Check(JetModel.IsMax(type)&&!JetModel.IsMax(Airliner.B738),"LEAP family only");
            int mask=JetModel.MaxCutoff(0,false,1);
            Check(mask==1,"right-only start");
            mask=JetModel.MaxCutoff(mask,true,0);
            Check(mask==0,"add engine one");
            Check(JetModel.MaxCutoff(JetModel.MaxCutoff(0,true,1),true,0)==3,"both cut off");
            for(mask=0;mask<4;mask++){
                float left=0,right=0,l=0,r=0;
                for(int tick=0;tick<320;tick++){
                    l=JetModel.MaxEngineStep(ref left,(mask&1)==0,1,1.225f,.02f,type);
                    r=JetModel.MaxEngineStep(ref right,(mask&2)==0,1,1.225f,.02f,type);
                }
                float rated=JetModel.TakeoffThrust(type);
                Near(l+r,mask==0?rated:mask==3?0:.5f*rated,.0001,"at rated thrust");
                Near((l-r)*JetModel.MaxEngineArm,(mask==1?-.5:mask==2?.5:0)*rated*5.03,.0001,"engine-out yaw");
                var fuel=JetModel.FuelDemand(type,l+r,.02f);
                Near(fuel,JetModel.FuelDemand(type,l,.02f)+JetModel.FuelDemand(type,r,.02f),1e-7,"engine-out fuel");
                float before=right;
                r=JetModel.MaxEngineStep(ref right,false,1,1.225f,.02f,type);
                Check(r==0&&right>=0&&right<=before&&before-right<.004f,"cutoff decays fan and stops power");
                r=JetModel.MaxEngineStep(ref right,true,1,0,.02f,type);
                Check(r==0,"vacuum thrust");
            }
        }
        {
            var access=new ConcordeSystems.CabinAccess();
            const float room=ConcordeSystems.CabinAccess.LavZ;
            float eye=ConcordeSystems.Floor(room)+1.33f;
            for(int i=0;i<2;i++){
                int sign=2*i-1;
                Check(!access.Fits(.372f*sign,eye,room),"lavatory shut");
                Check(access.Toggle(i),"open cabin door");
                access.Tick(.45f,true,0,room);
                Check(!access.Fits(.372f*sign,eye,room),"cannot pass moving leaf");
                access.Tick(.4f,true,0,room);
                for(int k=0;k<=33;k++)Check(access.Fits(sign*k*.02f,eye,room),"walk into washroom");
                access.Toggle(i);access.Tick(1,true,.39f*sign,room);
                Check(access.Open[i]&&access.Leaves[i]==1,"threshold pinch");
                access.Toggle(i);access.Tick(1,true,.69f*sign,room);
                Check(access.Occupant==i&&!access.Open[i]&&!access.Fits(.4f*sign,eye,room),"inside latch");
                access.Toggle(i);access.Tick(1,true,.69f*sign,room);
                for(int k=33;k>=0;k--)Check(access.Fits(sign*k*.02f,eye,room),"walk out of washroom");
                Check(!access.Fits(.4f*sign,eye,room+.34f),"washroom partition");
                access.Toggle(i);access.Tick(1,true,0,room);
            }
            foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
                var stair=PassengerStair.Create(type);
                Check((stair!=null)==PassengerStair.Supported(type),"supported boarding models");
                if(stair==null)continue;
                for(int mask=0;mask<8;mask++){
                    stair.Deploy((mask&1)!=0,(mask&2)!=0?1:.96f,(mask&4)!=0);
                    Check(stair.Deployed==(mask==3),"mobile stairs interlock");
                }
                stair.Deploy(true,1,false);
                float exit=stair.DoorZ;
                Near(stair.Sill-stair.Drop(-stair.Foot),stair.Ground,.0001,"last step reaches ground");
                for(int k=0;k<=(stair.Foot+1.5f)/.02f;k++){
                    float x=-k*.02f,y=stair.Floor+1.34f-stair.Drop(x);
                    Check(JetModel.WalkClear(type,x,y,exit)||stair.Fits(x,y,exit),"stairs continuity");
                    if(x< -1.4f)Check(!stair.Fits(x,y,exit+.58f),"no sideways fall");
                }
                foreach(float dz in new[]{-.52f,0,.52f}){
                    float x=-stair.Foot-.15f,z=exit+dz;
                    Check(stair.AtFoot(x,z)&&stair.InDoor(x,z)&&stair.Outside(x,z),"whole landing protected");
                    Check(!stair.AtFoot(x-1.65f,z),"bounded apron");
                }
                stair.Deploy(false,1,false);
                Check(!stair.AtFoot(-stair.Foot,exit)&&!stair.Fits(-stair.Foot,stair.Ground+1.34f,exit),
                    "stair withdrawn");
            }
            Check(!access.Toggle(-1)&&!access.Toggle(8),"invalid cabin control");
            Console.WriteLine("PASS washrooms, occupied interlocks, 1L stairs and landing bounds");
        }
        foreach(float dtWheel in new[]{.02f,.04f,.08f}){
            foreach(int direction in new[]{-1,1}){
                var wheel=new ConcordeSystems.GroundSteering();
                for(int n=0;n<Math.Round(.4f/dtWheel);n++)
                    wheel.Advance(direction,direction,0,.15f,true,dtWheel);
                Near(wheel.Angle,10*direction,.01,"pedals");
                Check(!wheel.Tiller,"short pedal tap");
                for(int n=0;n<Math.Round(3/dtWheel);n++)
                    wheel.Advance(direction,direction,2,.15f,true,dtWheel);
                Near(wheel.Angle,60*direction,.01,"tiller lock");
                Check(wheel.Tiller,"continuous manual yaw");
                wheel.Advance(-direction,-direction,1,.15f,true,dtWheel);
                Check(!wheel.Tiller&&wheel.Angle*direction>50,"tiller reversal must slew");
                for(int n=0;n<Math.Round(1.2f/dtWheel);n++)
                    wheel.Advance(0,0,1,0,true,dtWheel);
                Near(wheel.Angle,0,.01,"self centring");
                for(int n=0;n<Math.Round(3/dtWheel);n++)
                    wheel.Advance(direction,0,1,.15f,true,dtWheel);
                Check(!wheel.Tiller&&Math.Abs(wheel.Angle)<=10,"no tiller from automated inputs");
                for(int n=0;n<Math.Round(3/dtWheel);n++)
                    wheel.Advance(direction,direction,1,1,true,dtWheel);
                Check(!wheel.Tiller&&Math.Abs(wheel.Angle)<=10,"takeoff power");
                for(int n=0;n<Math.Round(3/dtWheel);n++)
                    wheel.Advance(direction,direction,2,.15f,true,dtWheel);
                for(int n=0;n<Math.Round(1/dtWheel);n++)
                    wheel.Advance(direction,direction,90,1,true,dtWheel);
                Check(!wheel.Tiller&&Math.Abs(wheel.Angle)<3.1f,"high speed pedal authority");
                wheel.Advance(direction,direction,0,.15f,false,dtWheel);
                Check(!wheel.Tiller&&wheel.Angle==0,"lost nose contact or hydraulics");
            }
        }
        Console.WriteLine("PASS Concorde pedal taps, progressive tiller, reversal, automation, rollout and pressure loss");
        Near(ConcordeSystems.BucketDegrees(0,0),21,.001,"593 static");
        Near(ConcordeSystems.BucketDegrees(.55f,0),21,.001,"593 subsonic");
        Near(ConcordeSystems.BucketDegrees(.825f,0),10.5,.001,"593 intermediate");
        Near(ConcordeSystems.BucketDegrees(1.1f,0),0,.001,"593 open");
        Near(ConcordeSystems.BucketDegrees(2,0),0,.001,"593 cruise");
        Near(ConcordeSystems.BucketDegrees(0,1),37.5,.001,"593 reverse");
    }
    static void CheckFlex()
    {
        foreach(float dt in new[]{.01f,.02f,.04f,.125f}){
            var response=new JetModel.WingResponse();
            float max=0;
            for(int i=0;i<5/dt;i++){
                response.Step(706,0,dt);
                max=Math.Max(max,response.left);
                Near(response.left,response.right,1e-6,"symmetric wing load");
            }
            Near(response.left,.679,.002,"one-g reference displacement");
            Check(max>.75 && max<1.02,"bounded transient overshoot");
            for(int i=0;i<5/dt;i++)response.Step(706,-890,dt);
            Check(response.left>response.right+.26f,"right roll unloads right wing");
            for(int i=0;i<5/dt;i++)response.Step(0,0,dt);
            Near(response.left,-.14,.001,"left wing returns to ground droop");
            Near(response.right,-.14,.001,"right wing returns to ground droop");
            for(int i=0;i<200;i++){
                response.Step(9000*(i%2==0?1:-1),-10000,dt);
                Check(Math.Abs(response.left)<3.1&&Math.Abs(response.right)<3.1,"bounded flex response");
            }
        }
        for(int i=-100;i<=100;i++)for(int k=0;k<=20;k++){
            float roll=i*.01f,lever=k*.05f;
            float l=JetModel.Spoiler(lever,roll,-1),r=JetModel.Spoiler(lever,roll,1);
            Check(l>=0&&r>=0&&l<=1&&r<=1,"spoiler limits");
            Near(l,JetModel.Spoiler(lever,-roll,1),1e-5,"mirrored roll");
            if(Math.Abs(roll)>.08f)Check((r-l)*roll>0,"roll authority through full speed brake");
        }
        Near(JetModel.Aileron(1,1),20,.001,"up aileron");
        Near(JetModel.Aileron(1,-1),-15,.001,"down aileron");
        Console.WriteLine("PASS: 4221 spoiler combinations, differential ailerons, elastic response at four time steps");
    }
    static void CheckGear()
    {
        float nose = JetModel.NormalForce(1f / 9, .2f, 0);
        float main = JetModel.NormalForce(4f / 9, .2f, 0);
        Near(nose + 2 * main, 72 * 9.81, .1, "loaded weight, kN");
        Near(nose * (JetModel.BoeingNose-JetModel.Max9Center) +
             2*main*(JetModel.Max9Main-JetModel.Max9Center), 0, .01, "ground pitch balance");
        Check(JetModel.NormalForce(1, .01f, 5) == 0, "no wheel suction");
        Check(JetModel.NormalForce(1, .2f, -30) == 3200, "strut load limit");
        Check(JetModel.Steering(1, 4) > JetModel.Steering(1, 60), "high-speed steering");
        Near(JetModel.Steering(1, 8), -JetModel.Steering(-1, 8), .001, "steering symmetry");
        // Vertical drop in SI units. Integrate the combined three-wheel reaction.
        foreach (float dt in new[] { .01f, .02f, .04f })
        {
            float compression = 0, descent = 1.8f;
            for (int i = 0; i < 5 / dt; i++)
            {
                float reaction = compression < 0 ? 0 : JetModel.NormalForce(1, compression, -descent);
                descent += (9.81f - reaction / 72) * dt;
                compression += descent * dt;
                Check(compression < .45f, "touchdown ground clearance");
            }
            Near(compression, .2, .001, "settled strut");
            Near(descent, 0, .001, "damped touchdown");
        }
    }
    static void CheckFlight()
    {
        Near(JetModel.PitchDegrees(.5f), 30, .001, "nose-up positive");
        Near(JetModel.PitchDegrees(1.00001f), 90, .001, "rounding at vertical");
        Near(JetModel.BankDegrees(-.5f, .8660254f), 30, .001, "right bank");
        Near(JetModel.BankDegrees(.5f, -.8660254f), -150, .001, "inverted bank");
        Check(JetModel.RollMoment(1, 0, 1) < 0, "right wing drops");
        Check(JetModel.PitchMoment(1, 0, 0, 1) < 0, "nose rises");
        Check(JetModel.YawMoment(1, 0, 0, 1) > 0, "nose turns right");
        foreach (float w in new[] { -1f, -.05f, .05f, 1f })
        {
            Check(w * JetModel.RollMoment(0, w, .2f) < 0, "roll damping");
            Check(w * JetModel.PitchMoment(0, 0, w, .2f) < 0, "pitch damping");
            Check(w * JetModel.YawMoment(0, 0, w, .2f) < 0, "yaw damping");
        }
        Near(JetModel.DynamicLoad(1.225f, 100), 777.875, .001, "dynamic pressure times area in kN");
        Near(JetModel.DynamicLoad(0, 200), 0, 0, "vacuum");
        Near(JetModel.DynamicLoad(1, 20), 4 * JetModel.DynamicLoad(1, 10), .001, "quadratic scaling");
        Near(JetModel.HeatKw(.02, .02f), JetModel.HeatKw(.04, .04f), .0001, "thermal power invariance");
        Near(JetModel.HeatKw(0, .02f), 0, 0, "no heat without fuel");
        Near(JetModel.HeatKw(1, 0), 0, 0, "paused heat");
        Check(JetModel.StallAngle(1) < JetModel.StallAngle(0), "flap-dependent stall");
    }
    static void CheckCrewChairs()
    {
        foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
            if(JetModel.IsJumbo(type)){
                for(int i=2624;i<=2818;i++){
                    float z=i*.01f;
                    Check(JetModel.WalkClear(type,0,3.65f,z),"747 upper approach");
                    Check(!JetModel.WalkClear(type,.585f,3.42f,z),"747 observer/pilot seat exclusion");
                }
                Check(!JetModel.WalkClear(type,0,3.65f,28.2f),"747 pedestal stop");
                continue;
            }
            if(type==Airliner.Concorde){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,ConcordeSystems.Floor(door.StandZ)+1.36f,door.StandZ),"Concorde central crew path");
                Check(!JetModel.WalkClear(type,.671f,ConcordeSystems.Floor(ConcordeSystems.Pilot)+1.15f,ConcordeSystems.Pilot),"Concorde pilot chair");
                continue;
            }
            if(type==Airliner.A388){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,Airbus380.PilotFloor+1.28f,door.StandZ),"A380 crew path");
                Check(!JetModel.WalkClear(type,.824f,Airbus380.PilotFloor+1.15f,Airbus380.Pilot),"A380 pilot chair");
                continue;
            }
            if(type==Airliner.A333){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,Airbus333.Floor(door.StandZ)+1.36f,door.StandZ),"A330 pilot stand point");
                Check(!JetModel.WalkClear(type,.726f,Airbus333.Floor(Airbus333Seats.PilotZ)+1.15f,Airbus333Seats.PilotZ),"A330 pilot seat exclusion");
                continue;
            }
            if(JetModel.Is787(type)){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,1.11f,door.StandZ),"787 pilot stand point");
                Check(!JetModel.WalkClear(type,.706f,1.01f,Boeing789Seats.PilotZ),"787 pilot seat exclusion");
                continue;
            }
            if(JetModel.Is777(type)){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,.88f,door.StandZ),"777 pilot stand point");
                Check(!JetModel.WalkClear(type,.704f,.78f,type==Airliner.B772?Boeing772.PilotZ:Boeing777Seats.PilotZ),"777 pilot seat exclusion");
                continue;
            }
            if(JetModel.Is767(type)){
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,.94f,door.StandZ),"767 pilot stand point");
                Check(!JetModel.WalkClear(type,.618f,.85f,type==Airliner.B762?Boeing767Short.PilotZ:Boeing767Seats.PilotZ),"767 pilot seat exclusion");
                continue;
            }
            if(JetModel.Is757(type)){
                float deckShift=type==Airliner.B753?Boeing757Long.NoseShift:0;
                var door=new DeckPassage(type);
                Check(JetModel.WalkClear(type,0,.93f,door.StandZ),"757 pilot stand point");
                Check(!JetModel.WalkClear(type,.535f,.815f,Boeing757Seats.PilotZ+deckShift),"757 pilot seat exclusion");
                Check(JetModel.WalkClear(type,0,1.02f,20.75f+deckShift),"757 deck centre route");
                continue;
            }
            bool bus=JetModel.IsAirbus(type);
            float drop=bus?.34f:0,shift=bus?1.13f:0,x=bus?.53f:.52f;
            bool upright=!bus||type==Airliner.A318||type==Airliner.A319||
                         type==Airliner.A319Neo||type==Airliner.A321Ceo||type==Airliner.A320Neo||type==Airliner.A321Acf||type==Airliner.A321Xlr;
            Check(JetModel.RaisedArm(type)==upright,type+" cockpit arm position");
            bool Walk(float lateral,float height,float station)=>
                JetModel.WalkClear(type,lateral,height-drop,station+shift);
            // The full approach to the two seats includes the Airbus ramp.
            for(int i=1652;i<=(bus?1896:1782);i++){
                float z=i*.01f,h=bus?JetModel.WalkHeight(1,16.52f,z):1;
                Check(JetModel.WalkClear(type,0,h,z),type+" flight deck centre route");
            }
            foreach(int s in new[]{-1,1}){
                for(int i=0;i<=90;i++)
                    Check(Walk(s*.01f*i,1,17.52f),type+" overhead traverse");
                Check(Walk(s*.16f,.55f,17.24f),type+" low centre route");
                Check(Walk(s*.20f,.55f,17.24f)!=upright,type+" stowed arm clearance");
                Check(!Walk(s*.2999f,.64f,17.0999f),type+" rear shroud near plane");
                Check(!Walk(s*x,.74f,17.16f),type+" headrest stop");
                // Check the physical pick volumes independently from the eye
                // margin. Use exact segment/slab clipping to the knob centres.
                bool Occluded(float px,float py,float pz){
                    for(int k=0;k<(upright?4:3);k++){
                        var box=JetModel.ChairPart(bus,k);
                        float enter=0,exit=1;
                        bool Slab(float a,float b,float mid,float size){
                            if(Math.Abs(a-b)<1e-6f)return Math.Abs(a-mid)<=size*.5f;
                            float lo=(mid-size*.5f-a)/(b-a),hi=(mid+size*.5f-a)/(b-a);
                            enter=Math.Max(enter,Math.Min(lo,hi));
                            exit=Math.Min(exit,Math.Max(lo,hi));
                            return enter<=exit;
                        }
                        foreach(int side in new[]{-1,1}){
                            enter=0;exit=1;
                            if(Slab(s*x,px,box.x*side,box.width)&&
                               Slab(.79f-drop,py-drop,box.y,box.height)&&
                               Slab(17.52f+shift,pz+shift,box.z,box.depth))return true;
                        }
                    }
                    return false;
                }
                Check(Occluded(s*x,.74f,16.95f),type+" headrest occludes aft clicks");
                Check(!Occluded(0,1.13f,16.69f),type+" overhead switches");
                if(bus){
                    Check(!Occluded(-.251f,.36f,18.048f),type+" FCU speed");
                    if(upright)Check(!Occluded(-.228f,.068f,17.408f)&&!Occluded(-.208f,.069f,17.469f),
                        type+" weather radar and pedestal dimmer");
                }else{
                    Check(!Occluded(.068f,.15f,17.277f)&&!Occluded(.136f,.15f,17.277f)&&
                        !Occluded(0,.135f,17.35f),type+" radio tuning and swap");
                }
            }
        }
    }
    static void CheckCabin()
    {
        float x, z;
        Check(!JetModel.PassengerSeat(1, out x, out z), "pilot is not a passenger");
        Check(!JetModel.PassengerSeat(180, out x, out z), "manifest end");
        var coordinates = new System.Collections.Generic.HashSet<Tuple<float,float>>();
        for (int index = 2; index < 180; index++)
        {
            Check(JetModel.PassengerSeat(index, out x, out z), "known manifest seat");
            Check(coordinates.Add(Tuple.Create(x, z)), "unique seat");
            Check((index % 2 == 0 ? x < 0 : x > 0), "alternating sides");
            Check(JetModel.ClearEye(0, 1, z + .13f), "stand in aisle");
            Check(!JetModel.ClearEye(x, .65f, z), "walking cannot intersect seat");
        }
        Near(x, 1.515, .001, "last window seat");
        Near(z, -11.34, .001, "last row");
        for (int i = -1360; i <= 1780; i++)
            Check(JetModel.ClearEye(0, 1, i * .01f), "continuous centre route");
        Check(JetModel.ClearEye(1.2f, .84f, 15), "forward galley");
        Check(JetModel.ClearEye(-1.2f, .84f, -13), "rear galley");
        Check(!JetModel.ClearEye(-1.2f, 1.26f, -13), "rear roof");
        Check(!JetModel.ClearEye(.72f, .82f, 17.4f), "pilot head");
        Check(JetModel.ClearEye(.72f, 1, 17.4f), "cockpit traverse");
        Check(!JetModel.ClearEye(0, .9f, 17.99f), "glareshield");
    }
    static void CheckAcf()
    {
        int count=JetModel.Capacity(true,false,true);
        Check(count==208&&JetModel.PremiumRows(true,false,true)==4,"A321 manifest");
        var places=new System.Collections.Generic.HashSet<Tuple<float,float>>();
        var labels=new System.Collections.Generic.HashSet<string>();
        for(int i=-1;i<=count;i++){
            bool valid=JetModel.Seat(true,false,i,out float x,out float z,true);
            Check(valid==(i>=2&&i<count),"A321 seat range");
            if(!valid)continue;
            int row=AcfSeats.RowOf(i);
            Check(row>=0&&row<36&&i>=AcfSeats.First(row)&&i<AcfSeats.First(row)+2*AcfSeats.Columns(row),"A321 row");
            Check(places.Add(Tuple.Create(x,z))&&labels.Add(JetModel.SeatLabel(true,false,i,true)),"A321 distinct seat");
            Check(Math.Abs(x)<1.6f&&Math.Abs(x)>.52f&&(i%2==0?x<0:x>0),"A321 seating width");
            Check(AcfSeats.Eye(0,1,z+.13f)&&!AcfSeats.Eye(x,.65f,z),"A321 stand in aisle");
        }
        Check(places.Count==206&&labels.Contains("1A")&&labels.Contains("4F")&&labels.Contains("36F"),"A321 cabin count");
        Check(!labels.Contains("26A")&&!labels.Contains("26F")&&labels.Contains("26B")&&labels.Contains("26E"),"A321 short row");
        Check(JetModel.SeatLabel(true,false,148,true)=="27C"&&JetModel.SeatLabel(true,false,207,true)=="36F","A321 aft labels");
        Check(JetModel.SeatLabel(true,false,175)=="29F"&&JetModel.SeatLabel(false,true,163)=="28F"&&
            JetModel.SeatLabel(false,false,179)=="31F","legacy seat labels");
        for(int row=1;row<36;row++)Check(AcfSeats.Row(row-1)-AcfSeats.Row(row)>.736f,"A321 pitch");
        for(int i=-1593;i<=1896;i++)Check(AcfSeats.Eye(0,.61f,i*.01f),"A321 continuous aisle");
        foreach(float z in new[]{16.02f,-5.76f,-15.41f})foreach(float x in new[]{1.38f,-1.38f}){
            Check(AcfSeats.Eye(x,.90f,z)&&!AcfSeats.Eye(x,1.30f,z),"A321 door vestibule");
        }
        Check(!AcfSeats.Eye(1,.90f,-6.35f)&&!AcfSeats.Eye(0,1,-16f),"A321 galley bounds");
        var map=new SeatMap<string>();
        string[] crew=new string[count];
        for(int i=0;i<count;i++)crew[i]=i.ToString();
        map.Assign(crew,int.Parse,count);
        Check(map[207]=="207"&&map[208]==null,"A321 high seat index");
        map.Assign(new[]{"207","160","160"},int.Parse,164);
        Check(map[207]==null&&map[0]=="207"&&map[160]=="160"&&map[1]=="160","manifest shrink");
        float main=JetModel.MainStation(true,false,true),nose=JetModel.NoseStation(true);
        Near(main,-.91,.001,"A321 main station");
        Near(nose-main,16.90,.001,"A321 wheelbase");
        Near(JetModel.Center(true,false,true),main+(nose-main)/9,1e-5,"A321 static centre");
        Near(JetModel.TakeoffThrust(true,false,true),286.10,.001,"A321 installed thrust");
        Near(JetModel.Drag(0,0,0,0,0,true),.0231,.00001,"A321 parasite drag");
        Near(JetModel.DragCredit(true,500,150,true),.0231,.00001,"A321 body replacement");
        float[] leading={0,18,22,22,27},trailing={0,10,14,21,34};
        for(int i=0;i<5;i++){
            Near(JetModel.AcfSlat(i*.25f)*27,leading[i],.0001,"A321 slats");
            Near(JetModel.AcfTrailing(i*.25f),trailing[i],.0001,"A321 flaps");
            Near(JetModel.AcfTrailing(i*.25f,1),i==1?0:trailing[i],.0001,"A321 CONF 1");
        }
        Check(Math.Abs(JetModel.EquivalentKnots(100,1.225f)-194.38445f)<.001f&&
            Math.Abs(JetModel.EquivalentKnots(200,.30625f)-194.38445f)<.001f&&
            JetModel.EquivalentKnots(100,-.1f)==0,"Displayed EAS and slat schedule units");
        Check(!JetModel.AcfSlatsOnly(1,0,false,97)&&JetModel.AcfSlatsOnly(1,0,false,150),"A321 taxi and approach");
        Check(!JetModel.AcfSlatsOnly(1,2,false,209)&&JetModel.AcfSlatsOnly(1,1,false,210)&&
            JetModel.AcfSlatsOnly(1,1,true,180)&&!JetModel.AcfSlatsOnly(1,1,true,100),"A321 flap latch");
        for(int i=0;i<=100;i++){
            float t=i*.01f;
            Check(JetModel.AcfHighLift(t,1)>=0&&JetModel.AcfHighLift(t,1)<=JetModel.AcfHighLift(t,0)&&
                JetModel.AcfHighLift(t,0)<=1,"A321 flap force bounds");
        }
        foreach(float mass in new[]{52,70.51f,87})foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<6/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink);
                sink+=(9.81f-support/mass)*dt;
                compression+=sink*dt;
                Check(compression<.45f,"A321 shock stroke");
            }
            Near(compression,mass*9.81/3532,.001,"A321 settled compression");
            Near(sink,0,.001,"A321 settled vertical speed");
        }
        Console.WriteLine("PASS A321neo ACF: 206 passenger seats, short row, aisle, doors, gear balance, 9 drops, LEAP-1A32 and 1/1+F selection");
    }
    static void CheckNg()
    {
        const Airliner ng=Airliner.B738;
        Check(JetModel.Resolve("",false,false,false)==Airliner.Max9&&
              JetModel.Resolve(null,false,true,false)==Airliner.Max8&&
              JetModel.Resolve("",true,false,false)==Airliner.A320Neo&&
              JetModel.Resolve("",true,false,true)==Airliner.A321Acf,"legacy config resolution");
        Check(JetModel.Resolve("B738",true,true,true)==ng&&
              JetModel.Resolve("unknown",false,true,false)==Airliner.Max8,"explicit variant and fallback");
        int total=0;
        foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
            Check(JetModel.Resolve(type.ToString(),false,false,false)==type,"type round trip");
            float nose=JetModel.NoseStation(type),main=JetModel.MainStation(type);
            Near((JetModel.Center(type)-main)/(nose-main),JetModel.IsJumbo(type)?.07f:type==Airliner.A388?.086f:type==Airliner.Concorde?ConcordeSystems.Share:type==Airliner.A333?Airbus333.NoseShare:type==Airliner.B78X?Boeing78X.NoseShare:type==Airliner.B788?Boeing788.NoseShare:type==Airliner.B789?Boeing789.NoseShare:JetModel.Is777(type)?Boeing777.NoseShare:JetModel.Is767(type)?Boeing767.NoseShare:JetModel.Is757(type)?Boeing757.NoseShare:1f/9,1e-5,"wheel balance by type");
            var labels=new System.Collections.Generic.HashSet<string>();
            var positions=new System.Collections.Generic.HashSet<Tuple<float,float>>();
            int capacity=JetModel.Capacity(type);
            int upstairs=type==Airliner.B744?JumboSeats.UpperStart:type==Airliner.B748?IntercontinentalSeats.UpperStart:
                type==Airliner.A388?A388Seats.UpperStart:capacity;
            for(int i=-1;i<=JetModel.MaxCapacity;i++){
                bool valid=JetModel.Seat(type,i,out float x,out float z);
                string name=JetModel.SeatLabel(type,i);
                Check(valid==(i>=(type==Airliner.Concorde?3:2)&&i<capacity)&&valid==(name.Length>0),"type seat bounds");
                if(!valid)continue;
                total++;
                Check(labels.Add(name)&&positions.Add(Tuple.Create(x,z)),"distinct label and position");
                // Reject stacked seat pans and rows with less room than a
                // straight seat and its backrest. Unity checks angled suites.
                if(JetModel.SeatYaw(type,i)==0){
                    for(int j=i>=upstairs?upstairs:2;j<i;j++){
                        if(!JetModel.Seat(type,j,out float otherX,out float otherZ)||
                           Math.Abs(otherX-x)>=.395f||Math.Abs(otherZ-z)>=.66f||JetModel.SeatYaw(type,j)!=0)continue;
                        Check(false,type+" seat clearance "+name+" and "+JetModel.SeatLabel(type,j)+" at "+Math.Abs(otherZ-z)+" m");
                    }
                }
                if(type!=ng)continue;
                int row=NGSeats.RowOf(i);
                Check(row>=0&&row<28&&i>=NGSeats.First(row)&&i<NGSeats.First(row)+2*NGSeats.Columns(row),"737-800W row");
                Check(NGSeats.Eye(0,1,z+.13f)&&!NGSeats.Eye(x,.65f,z),"737-800W stand in aisle");
                Check((i%2==0?x<0:x>0)&&Math.Abs(x)<1.6f&&z<NGSeats.FrontLav&&z>NGSeats.RearLav,"737-800W seat bounds");
            }
            if(type!=ng)continue;
            Check(labels.Count==160&&JetModel.PremiumRows(type)==3,"737-800W two classes");
            Check(!labels.Contains("13A")&&!labels.Contains("13F")&&labels.Contains("13B")&&labels.Contains("13E"),"737-800W short row");
            Check(JetModel.SeatLabel(ng,72)=="14C"&&JetModel.SeatLabel(ng,161)=="28F","737-800W labels after short row");
        }
        Check(total==6345,"all 32 cabin manifests");
        Check757();
        Check767();
        Check777();
        Check772();
        Check789();
        Check788();
        Check78X();
        Check333();
        Check380();
        CheckConcorde();
        CheckConcordeServices();
        CheckConcordeAfcs();
        {
            foreach(int first in new[]{0,1}){
                int state=Boeing777.SetStab(0,first,true);
                Check(state==1<<first,"opening a guard cannot isolate trim");
                state=Boeing777.SetStab(state,first,true);
                Check(Boeing777.TrimAvailable(state),"one stabilizer channel retained");
                state=Boeing777.SetStab(Boeing777.SetStab(state,1-first,true),1-first,true);
                Check(state==15&&!Boeing777.TrimAvailable(state)&&Boeing777.NormalizeStab(12)==15,"dual trim cutout");
                state=Boeing777.SetStab(state,first,false);
                Check(Boeing777.TrimAvailable(state)&&(state&3)==3,"restoring before closing");
                state=Boeing777.SetStab(state,first,false);
                Check(state==(5<<(1-first)),"guard closed with other channel isolated");
            }
            var brake=new JetModel.LandingSpoilers();
            int gate=1;
            for(int n=0;n<60;n++)
                Check(brake.Step(ref gate,3,true,5,0,true,false,.02f,false)==0,"no taxi deployment");
            for(int n=0;n<45;n++)brake.Step(ref gate,0,false,float.PositiveInfinity,0,true,false,.02f,false);
            Check(brake.Step(ref gate,0,true,46,0,true,false,.02f,false)==0,"nose alone");
            Check(brake.Step(ref gate,3,true,46,0,true,false,.02f,false)==1&&brake.Deployed&&gate==3,"armed lift dump");
            var restored=new JetModel.LandingSpoilers();
            restored.Restore(gate,brake.Deployed);
            int saved=gate;
            Check(restored.Step(ref saved,3,true,45,0,true,false,.02f,false)==1,"resume automatic UP on rollout");
            Check(restored.Step(ref saved,3,true,45,1,true,false,.02f,false)==0&&saved==0,"resume automatic stow on power");
            restored.Restore(gate,false);
            saved=gate;
            Check(restored.Step(ref saved,3,true,45,1,true,false,.02f,false)==1&&saved==3,"manual UP stays manual");
            restored.Restore(1,true);
            Check(!restored.Deployed,"ignore stale automatic flag");
            Check(brake.Step(ref gate,3,true,25,.23f,true,false,.02f,false)==0&&!brake.Deployed&&gate==0,"automatic stow on power");
            gate=2;
            Check(brake.Step(ref gate,0,false,0,0,true,false,.02f,false)==.66f,"flight detent");
            gate=3;
            Check(brake.Step(ref gate,0,false,0,0,true,false,.02f,false)==.66f,"ground panels locked in flight");
            Check(brake.Step(ref gate,3,true,54,0,true,false,.02f,true)==.66f,"no-flap 9ER limit");
            Check(brake.Step(ref gate,3,true,54,0,true,true,.02f,false)==0&&gate==0,"slide interlock");
            gate=1;
            for(int n=0;n<50;n++)brake.Step(ref gate,0,false,0,.25f,true,false,.02f,false);
            Check(brake.Step(ref gate,3,true,48,.1f,true,false,.02f,false)==0,"thrust above idle");
            Check(brake.Step(ref gate,3,true,47,0,true,false,.02f,false)==1,"idle just after wheel contact");
            Check(brake.Step(ref gate,3,true,43,0,true,false,.02f,false)==1,"hold during reverse");
            Check(brake.Step(ref gate,0,false,0,.6f,false,false,.02f,false)==0&&gate==0,"go around");
            foreach(float v in new[]{float.NaN,float.PositiveInfinity,-8f}){
                var warm=new JetModel.LandingSpoilers();
                gate=1;
                for(int n=0;n<60;n++)warm.Step(ref gate,0,false,0,0,true,false,.02f,false);
                Check(warm.Step(ref gate,3,true,v,0,true,false,.02f,false)==0,"invalid or reverse wheel speed");
            }
        }
        foreach(float wheel in new[]{-25f,0f,11f,17.9f,20f,float.NaN,float.PositiveInfinity}){
            var buckets=new JetModel.OriginalReverse();
            float roll=JetModel.SlowestMain(JetModel.SlowestMain(float.PositiveInfinity,wheel),28);
            Check(buckets.Toggle(true,roll,0)==(wheel==20),"both mains moving forward");
        }
        {
            var buckets=new JetModel.OriginalReverse();
            float[] rated={80,64,41,19};
            float yaw=ConcordeSystems.YawMoment(rated,buckets);
            Check(yaw>0&&buckets.Toggle(true,48,0),"Olympus asymmetric thrust");
            for(int n=0;n<100;n++)buckets.Step(true,48,0,.18f,.02f);
            Near(ConcordeSystems.YawMoment(rated,buckets),-.42*yaw,.001,"Olympus reverse torque sign");
            buckets.Cancel();
            Near(ConcordeSystems.YawMoment(rated,buckets),0,.001,"Olympus no residual torque on stow");
        }
        foreach(bool airbus in new[]{false,true}){
            var reverseCycle=new JetModel.OriginalReverse();
            float idle=airbus?Airbus380.Idle:ConcordeSystems.Idle;
            float[] n={idle,idle,idle,idle};
            Check(reverseCycle.Toggle(true,52,0),"four-engine reverse selected");
            float thrust=0;
            bool waited=false;
            for(int tick=0;tick<1200;tick++){
                float demand=reverseCycle.Step(true,52,tick<350?0:1,Math.Max(Math.Max(n[0],n[1]),Math.Max(n[2],n[3])),.02f,idle);
                thrust=0;
                for(int k=0;k<4;k++){
                    n[k]=airbus?JetModel.Approach(n[k],Airbus380.Target(k,demand,reverseCycle.Active),.02f,7.4f):
                        ConcordeSystems.Rotor(k,n[k],true,demand,.02f);
                    float gross=airbus?Airbus380.Thrust(n[k],1.225f,0):ConcordeSystems.Thrust(n[k],1.225f,0,false);
                    thrust+=airbus&&!Airbus380.Reverses(k)?gross:reverseCycle.Axial(gross);
                }
                if(tick==349){
                    Check(thrust< -60,"net braking from four-engine installation");
                    if(airbus)Check(n[0]==idle&&n[3]==idle&&n[1]>.7f&&n[2]>.7f,"outer engines at idle");
                }
                if(reverseCycle.Recovering){
                    waited=true;
                    Check(demand==0&&thrust<40,"no power surge during reverse stow");
                }
            }
            Check(waited&&!reverseCycle.Active&&thrust>400,"four-engine return to forward thrust");
        }
        CheckConcordeSound();
        CheckAirframeImpact();
        for(int row=1;row<28;row++)Near(NGSeats.Row(row-1)-NGSeats.Row(row),row<=3?.9144:.8128,.00001,"737-800W seat pitch");
        for(int i=-1129;i<=1782;i++)Check(NGSeats.Eye(0,1,i*.01f),"737-800W continuous aisle");
        Check(NGSeats.Eye(-1.28f,.87f,16.03f)&&NGSeats.Eye(1.28f,.87f,16.39f)&&NGSeats.Eye(1.28f,.87f,-10.82f),"737-800W vestibules");
        Check(!NGSeats.Eye(-.7f,.87f,14.8f)&&!NGSeats.Eye(.7f,.87f,-9.1f)&&!NGSeats.Eye(.7f,.87f,16.98f),"737-800W lavatories and flight deck");
        Near(JetModel.NoseStation(ng)-JetModel.MainStation(ng),15.6,.0001,"737-800W wheelbase");
        Near(JetModel.TakeoffThrust(ng),233.98,.001,"CFM56-7B26 installed thrust");
        Near(JetModel.DynamicLoad(1.225f,100,ng),763.175,.001,"737-800W reference area");
        Near(JetModel.NormalForce(1,.12f,0,ng),41.412*9.81,.001,"OEW strut reaction");
        Near(JetModel.NormalForce(1,.28f,0,ng),79.242*9.81,.001,"maximum taxi strut reaction");
        foreach(float mass in new[]{41.412f,62.309f,79.242f})foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<8/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink,ng);
                sink+=(9.81f-support/mass)*dt;
                compression+=sink*dt;
                Check(compression<.45f&&support>=0,"737-800W tyre contact");
            }
            float clearance=.56f+.2f-compression;
            Near(clearance,.64f-.16f*(mass-41.412f)/(79.242f-41.412f),.001,"737-800W engine ground clearance");
            Near(sink,0,.001,"737-800W settled sink rate");
        }
        Console.WriteLine("PASS 32 typed variants, legacy configuration, 6345 seat labels, 737-800W cabin, takeoff thrust and nine drops");
    }
    static void Check380()
    {
        const Airliner type=Airliner.A388;
        Near(JetModel.TakeoffThrust(type),1337.16,.02,"A380 installed thrust");
        Near(JetModel.DynamicLoad(1.225f,100,type),5175.625,.02,"A380 reference wing load");
        float dry=0,ramp=0;
        int tires=0;
        for(int leg=0;leg<5;leg++){
            dry+=Airbus380.Contact(Airbus380.Share(leg),.13f,0);
            ramp+=Airbus380.Contact(Airbus380.Share(leg),.373f,0);
            tires+=2*Airbus380.Axles(leg);
        }
        Near(dry,Airbus380.Dry*9.81,.02,"A380 dry oleo force");
        Near(ramp,Airbus380.Ramp*9.81,.04,"A380 ramp oleo force");
        Check(tires==22&&Airbus380.Steer(3,2,1,2)<0&&Airbus380.Steer(3,2,1,28)==0,"A380 low-speed rear-axle steering");
        Check(!Airbus380.Reverses(0)&&Airbus380.Reverses(1)&&Airbus380.Reverses(2)&&!Airbus380.Reverses(3),"A380 inboard reverse installation");
        Check(Airbus380.SpeedAlert(342,.6f,0,0)=="OVERSPEED"&&Airbus380.SpeedAlert(198,.36f,0,1)=="FLAP VFE","A380 placard monitoring");
        var bending=JetModel.WingResponse.Parked(type);
        float parked=bending.left;
        for(int i=0;i<200;i++)bending.Step(4920,8800,.02f,type);
        Check(parked<-.35f&&bending.left>parked+2.8f&&bending.right>bending.left,"A380 static and loaded wing flex");
        Console.WriteLine("PASS A380 takeoff thrust, low-speed steering, dry and ramp oleo loads, speed limits and elastic wings");
    }

    static void CheckAirframeImpact()
    {
        var nose=ImpactDamage.Locate(0,28,31,-31,12.78f);
        var outer=ImpactDamage.Locate(-11,3,31,-31,12.78f);
        var fin=ImpactDamage.Locate(.2f,-25,31,-31,12.78f);
        Check(nose==ImpactDamage.Region.Nose&&outer==ImpactDamage.Region.PortOuter&&fin==ImpactDamage.Region.Tail,
            "Airframe impact hit zones");
        Near(ImpactDamage.Impact(1,89,0,12,true),0,.0001,"fast normal runway load does not damage wheels");
        Near(ImpactDamage.Impact(0,99,0,12,false),0,.0001,"parallel glide does not cause hull damage");
        float damage=ImpactDamage.Impact(8,44,0,12,true);
        Check(damage>0&&damage<1&&ImpactDamage.Remaining(damage)<1,"heavy touchdown damages landing gear");
        float fatal=ImpactDamage.Impact(34,22,8,12,false);
        Check(ImpactDamage.Fails(nose,fatal,0)&&ImpactDamage.Fails(outer,fatal,0),"high energy breakup thresholds");
        Check(!ImpactDamage.Fails(nose,.53f,.88f)&&ImpactDamage.Fails(outer,.25f,1),"cumulative impact thresholds");
        Check(ImpactDamage.Impact(float.NaN,100,1,8,false)==0&&ImpactDamage.Impact(20,110,float.PositiveInfinity,9,false)==0,
            "invalid impact rejection");
        Console.WriteLine("PASS airframe collision zones, damage and destructive impact thresholds");
    }

    static void CheckConcordeSound()
    {
        var layers=(ConcordeAcoustics.Layer[])Enum.GetValues(typeof(ConcordeAcoustics.Layer));
        foreach(var layer in layers){
            float[] sound=ConcordeAcoustics.Build(layer);
            float peak=0;
            for(int i=0;i<sound.Length;i++){
                Check(!float.IsNaN(sound[i]),"Concorde audio sample");
                peak=Math.Max(peak,Math.Abs(sound[i]));
            }
            Check(peak>.01f&&peak<=.867f,"Concorde audio signal bounds");
            if(layer>=ConcordeAcoustics.Layer.GearLock)
                Check(sound[0]==0&&sound[sound.Length-1]==0,"Concorde transient fades");
            else Check(Math.Abs(sound[0]-sound[sound.Length-1])<.32f,"Concorde loop seam");
        }
        Check(WarningSignal.Select("OVERSPEED",false,true,false,false,true)==WarningSignal.Cue.ConcordeBuzzer&&
            WarningSignal.Select("CABIN ALT",false,true,false,false,true)==WarningSignal.Cue.Chime,
            "Concorde aural warning mapping");
        Console.WriteLine("PASS Concorde audio layers, transients, loop seams and warning selection");
    }

    static void CheckConcordeAfcs()
    {
        var afcs=new ConcordeAfcs();
        var simulated=new ConcordeAfcs.Input{Pitch=2.8f,Bank=9,Heading=359,Height=3048,Vertical=3,
            Clearance=2850,Mach=.82f,Alpha=.09f,Powered=true,PitchRate=.05f,RollRate=-.09f,Gear=0};
        void Select(ConcordeMode mode,float cas=261,int sign=1)=>afcs.Configure(mode,simulated,cas,.65f,sign);
        Select(ConcordeMode.Autopilot1);
        Check(afcs.Autopilot==1&&afcs.Lateral==ConcordeLateralControl.Roll&&afcs.Vertical==ConcordeVerticalControl.Pitch,
            "Concorde AFCS captures roll and pitch on engagement");
        Select(ConcordeMode.Autopilot2);
        Select(ConcordeMode.HeadingSelector);
        Select(ConcordeMode.HeadingSelect);
        Check(afcs.Autopilot==2&&afcs.Heading==0&&afcs.Lateral==ConcordeLateralControl.HeadingSelect,
            "Concorde AFCS channel transfer and heading wrap");
        Select(ConcordeMode.AltitudeSelector);
        Select(ConcordeMode.AltitudeSelect);
        simulated.Height=afcs.Altitude-8;
        simulated.Vertical=1;
        afcs.PitchDemand(simulated,.2f);
        Check(afcs.Vertical==ConcordeVerticalControl.AltitudeHold,"Concorde altitude capture");
        Select(ConcordeMode.Autothrottle1);
        Select(ConcordeMode.Autothrottle2);
        Select(ConcordeMode.IasHold,300);
        float below=afcs.Throttle(simulated,281,.65f,.02f);
        float above=afcs.Throttle(simulated,312,.65f,.02f);
        Check(afcs.Throttles==3&&afcs.ActiveThrottle==1&&below>.65f&&above<below,"Concorde dual throttle CAS feedback");
        Near(afcs.ReleaseThrottles(.14f),above,.0001,"A/T release holds the last demand");
        Check(afcs.Autopilot==2&&afcs.Throttles==0,"A/T release preserves autopilot");
        Near(afcs.ReleaseThrottles(.14f),.14,.0001,"idle A/T release leaves manual demand alone");
        for(int i=0;i<4;i++){
            int single=ConcordeSystems.ValveMask(0,false,i);
            Check(single==(15^(1<<i))&&ConcordeSystems.ValveMask(single,true,i)==15,"HP valve single start and stop");
            for(int mask=0;mask<16;mask++)
                Check((ConcordeSystems.ValveMask(mask,true,i)^mask)==(1<<i),"HP isolation");
        }
        Select(ConcordeMode.Autothrottle1);
        Select(ConcordeMode.Autothrottle2);
        Select(ConcordeMode.IasHold,300);
        Select(ConcordeMode.Autothrottle1);
        Select(ConcordeMode.MachHold);
        simulated.Mach=.84f;
        float mach=afcs.Throttle(simulated,270,.65f,.02f);
        Check(afcs.ActiveThrottle==2&&mach<above,"Concorde Mach hold and autothrottle switchover");
        simulated.Ground=true;
        Near(afcs.Throttle(simulated,0,.21f,.02f),mach,.0001,"Concorde ground release retains managed thrust");
        Check(afcs.Throttles==0,"Concorde A/T disconnect on ground");
        simulated.Ground=false;
        for(int fault=0;fault<7;fault++){
            var input=simulated;
            afcs.Configure(ConcordeMode.Autothrottle1,simulated,250,.2f,1);
            if(fault==0)input.Clearance=44;
            if(fault==1)input.Mach=float.NaN;
            if(fault==2)input.Powered=false;
            if(fault==3)input.Alpha=float.PositiveInfinity;
            float hold=afcs.Throttle(input,fault==4?float.NaN:210,fault==5?float.NaN:1,fault==6?.09f:.02f);
            Check(afcs.Throttles==0&&Math.Abs(hold-.2f)<.0001f,"Concorde no power jump on dropout "+fault);
        }
        Select(ConcordeMode.Autothrottle1);
        afcs.LoseAuthority();
        Check(afcs.Throttles==0&&afcs.Autopilot==0,"Concorde clears A/T and A/P together");
        Select(ConcordeMode.Autopilot2);
        Check(afcs.Autopilot==2,"same channel engages after vessel change");
        Select(ConcordeMode.Disconnect);
        Check(afcs.Autopilot==0&&afcs.Throttles==0,"Concorde all channels disconnect");
        Console.WriteLine("PASS Concorde independent AP and AT channels, altitude capture, IAS and Mach feedback");
    }

    static void CheckConcordeServices()
    {
        var services=new ConcordeServices();
        void Run(float seconds,bool parked,float speed,float ambient,int stopped=0,float throttle=.56f,bool door=false)
        {
            for(int i=0;i<seconds*10;i++)services.Step(.1f,parked,door,speed,ambient,throttle,stopped,.62f,.62f,.62f,.62f);
        }
        Run(5,true,0,101.325f,15);
        Check(services.External==1&&services.OnlineBuses==3&&services.Nose(true),"Concorde ground power and green pump");
        services.Change(ConcordeControl.GroundPower,1,true,0);
        Run(5,true,0,101.325f,15);
        Check(!services.MainAc&&services.Essential&&!services.Gear(true),"Concorde battery-only ground state");
        Check(!services.Change(ConcordeControl.GroundPower,1,false,180),"Concorde ground connection flight lock");
        Run(5,false,300,52f,12);
        Check(services.Generators==3&&services.OnlineBuses==3&&services.Green==4000&&services.Blue==0,
            "Concorde left generation and hydraulic drive routing");
        services.Change(ConcordeControl.BusTieRight,1,false,300);
        Run(3,false,300,52f,12);
        Check(services.OnlineBuses==1,"Concorde isolated electrical buses");
        services.Change(ConcordeControl.Green1,1,false,300);
        services.Change(ConcordeControl.Green2,1,false,300);
        services.Change(ConcordeControl.StandbyNose,1,false,300);
        Run(5,false,300,52f,12);
        Check(services.Green==0&&services.Yellow==4000&&services.Nose(true)&&!services.Nose(false)&&
            !services.Gear(true)&&services.Gear(false),"Concorde yellow standby lowering");
        Check(!services.Change(ConcordeControl.Rat,1,false,60),"Concorde RAT low speed inhibit");
        Check(services.Change(ConcordeControl.Rat,1,false,190),"Concorde RAT deployment");
        Run(7,false,190,49f,15);
        Check(services.RatOut&&services.Controls>.80f&&!services.MainAc&&services.Essential,"Concorde RAT blackout recovery");
        Check(!services.Change(ConcordeControl.Rat,1,false,190),"Concorde RAT remains out in flight");
        services.Load(ConcordeServices.Defaults,1,101.325f,6500,false);
        Run(180,false,520,7.3f);
        Check(services.AirGroups==15&&services.CabinFeet>6000&&services.CabinFeet<7800&&
            services.DifferentialPsi<=10.71f,"Concorde steady pressurisation");
        services.Change(ConcordeControl.ForwardDischarge,1,false,520);
        Run(60,false,520,7.3f);
        Check(services.DifferentialPsi<=10.71f,"Concorde manual discharge remains differential-limited");
        Run(25,false,520,7.3f,door:true);
        Check(services.DifferentialPsi<1,"Concorde open door equalisation");
        services.Change(ConcordeControl.CabinAltitude,-1,false,200);
        var copy=new ConcordeServices();
        copy.Load(services.Config,services.Battery,services.Pressure,services.CabinTarget,services.RatOut);
        Check(copy.CabinTarget==6250&&copy.On(ConcordeControl.ForwardDischarge),"Concorde services save and load");
        Console.WriteLine("PASS Concorde electrical routing, ground interlocks, standby hydraulics, RAT, pressure limits and persistence");
    }

    static void CheckConcorde()
    {
        const Airliner c=Airliner.Concorde;
        Near(JetModel.NoseStation(c)-JetModel.MainStation(c),18.19,.0001,"Concorde wheelbase");
        Near(JetModel.TakeoffThrust(c),677.2,.001,"Concorde wet thrust");
        Near(ConcordeSystems.Vmo(0),300,.0001,"Concorde low-altitude speed limit");
        Near(ConcordeSystems.Vmo(9753.6f),400,.0001,"Concorde transonic acceleration speed limit");
        Near(ConcordeSystems.Vmo(13200),530,.0001,"Concorde high-altitude speed limit");
        Near(ConcordeSystems.Support(1,.403f,0),ConcordeSystems.Takeoff*9.81,.002,"Concorde gear static reaction");
        foreach(float dt in new[]{.01f,.02f,.04f,.08f}){
            var nose=new ConcordeSystems.NoseDrive();
            for(int mode=1;mode<=3;mode++){
                for(float t=0;t<17;t+=dt){
                    nose.Advance(mode,dt);
                    Check(nose.Degrees==0||nose.Visor==1,"visor down before nose can move");
                }
                Near(nose.Visor,1,.0001,"visor down lock");
                Near(nose.Degrees,mode==3?12.5f:mode==2?5:0,.001,"nose detent");
            }
            Check(nose.Warning(271,.38f)=="NOSE"&&nose.Warning(219,1)=="VISOR","nose limit warnings");
            for(float t=0;t<17;t+=dt){
                nose.Advance(0,dt);
                Check(nose.Degrees==0||nose.Visor==1,"nose up before visor can rise");
            }
            Near(nose.Visor,0,.0001,"visor up lock");
        }
        foreach(float m in new[]{0,.17f,.54f,.56f,.725f,.949f,.95f,1.31f,1.6999f,1.70f,2.02f}){
            bool expected=m<.56f||(m>=.95f&&m<1.70f);
            Check(ConcordeSystems.Reheat(true,1,.96f,m)==expected&&!ConcordeSystems.Reheat(false,1,.96f,m),
                "Olympus reheat lockout");
        }
        float trim=0;
        for(int i=0;i<410;i++)trim=ConcordeSystems.TrimFuel(trim,37300,2.02f,0,1);
        Near(trim,19800,.001,"aft transfer");
        Near(ConcordeSystems.TrimOffset(trim,140),-1.92343,.001,"aft CG change");
        for(int i=0;i<410;i++)trim=ConcordeSystems.TrimFuel(trim,18000,.45f,0,1);
        Near(trim,0,.001,"forward transfer");
        Check(ConcordeSystems.TrimMode(2,true)==0&&ConcordeSystems.TrimMode(1,true)==1&&
            ConcordeSystems.TrimMode(2,false)==2,"ground transfer interlock");
        Near(ConcordeSystems.RestoreTrim(19800,24000,false),19800,.01,"airborne trim unchanged");
        Near(ConcordeSystems.RestoreTrim(1000,24000,true),1000,.01,"normal parked trim unchanged");
        for(int kg=0;kg<96500;kg+=250){
            float aft=ConcordeSystems.RestoreTrim(19800,kg,true);
            float moment=ConcordeSystems.TrimOffset(aft,ConcordeSystems.Dry+.001f*kg);
            Check(aft>=0&&aft<=kg&&moment>=-.746f&&moment<=0,"recover parked distribution");
            Near(ConcordeSystems.RestoreTrim(aft,kg,true),aft,.001,"repeat load stable");
        }
        float parkedTrim=ConcordeSystems.RestoreTrim(19800,24000,true);
        Near(ConcordeSystems.TrimFuel(parkedTrim,24000,0,0,1),parkedTrim-73,.001,"ground pump rate");
        Check(ConcordeSystems.TrimSeconds(parkedTrim)==78&&ConcordeSystems.AwaitTrim(parkedTrim)&&!ConcordeSystems.AwaitTrim(0),"trim readiness");
        Check(ConcordeSystems.Label(3)=="1A"&&ConcordeSystems.Label(42)=="10D"&&ConcordeSystems.Label(102)=="26D"&&ConcordeSystems.Label(51)=="14A","Concorde seat stations");
        Console.WriteLine("PASS Concorde four-step nose and visor, Olympus reheat gates, fuel trim and 100 passenger positions");
    }

    static void Check333()
    {
        const Airliner type=Airliner.A333;
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),25.375,.0001,"A330 wheelbase");
        Near(JetModel.TakeoffThrust(type),2*68600*.00444822161526,.0001,"A330 power");
        Near(Airbus333.Suspension(1,.315f,0),Airbus333.Ramp*9.81,.001,"A330 ramp support");
        Near(Airbus333Fuel.Capacity,Airbus333.FuelUnits*5,.06,"A330 TC fuel capacity");
        Check(Airbus333.Trailing(.2f)==0&&Airbus333.Leading(.2f)==16&&Airbus333.Trailing(.4f)==8&&
            Airbus333.Leading(.8f)==23&&Airbus333.Trailing(1)==32,"A330 slat and flap schedule");
        Check(Airbus333.SlatsOnly(1,false,false,false,203)&&!Airbus333.SlatsOnly(1,false,false,true,130),"A330 CONF 1 travel");
        Check(Airbus333.Overwing(5)&&!Airbus333.Overwing(4)&&Airbus333Seats.Label(2)=="1C"&&Airbus333Seats.Label(283)=="59G",
            "A330 doors and 3M3 cabin labels");
        int comfort=0;
        for(int i=2;i<Airbus333Seats.Capacity;i++)if(Airbus333Seats.Comfort(i))comfort++;
        Check(comfort==24,"A330 Comfort seat count");
        var fuel=new Airbus333Fuel();
        fuel.Restore(43000,-1,-1);
        for(int i=0;i<1200;i++)fuel.Step(.2f,11100,0,true,false);
        Check(fuel.Trim>530&&fuel.Offset(Airbus333.Dry)<-.09f,"A330 aft trim transfer");
        Near(fuel.Total,43000,.0001,"A330 aft transfer conservation");
        var copy=new Airbus333Fuel();
        copy.Restore(fuel.Total,fuel.Outer,fuel.Trim);
        Near(copy.Trim,fuel.Trim,.001,"A330 restore");
        for(int i=0;i<1200;i++)copy.Step(.2f,2890,-6,true,false);
        Near(copy.Trim,0,.0001,"A330 descent transfer");
        Near(copy.Total,43000,.0001,"A330 descent transfer conservation");
        Console.WriteLine("PASS A330-323 geometry, high lift, WV052 masses, 3M3 seats and trim tank transfers");
    }

    static void Check78X()
    {
        const Airliner type=Airliner.B78X;
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),28.88,.0001,"787-10 wheelbase");
        Near(JetModel.TakeoffThrust(type),2*76100*.00444822161526,.001,"787-10 takeoff rating");
        Near(Boeing78X.Suspension(1,.303f,0),Boeing78X.Ramp*9.81,.001,"787-10 ramp load");
        Check(Boeing78X.Entry(0)==6.30f&&Boeing78X.Entry(4)==21.41f&&
            Boeing78X.Entry(5)==38.48f&&Boeing78X.Entry(1)==55.14f,"787-10 door stations");
        for(float s=0;s<=Boeing789.Length;s+=.113f)
            Near(Boeing78X.ShellTemplate(Boeing78X.ShellStation(s)),s,.000019,"787-10 pressure shell stations");
        int plus=0;
        for(int i=2;i<Boeing78XSeats.Capacity;i++)if(Boeing78XSeats.Plus(i))plus++;
        Check(plus==54&&Boeing78XSeats.Label(46)=="20A"&&Boeing78XSeats.Label(67)=="30A"&&
            Boeing78XSeats.Label(319)=="60F","787-10 318-passenger manifest");
        for(int mask=0;mask<64;mask++){
            bool Want(int flag)=>(mask&(1<<flag))!=0;
            Check(Boeing78X.RotationLock(Want(0),Want(1),Want(2),!Want(3),Want(4)?76:50,Want(5)?.85f:.55f)==(mask==63),
                "787-10 SLG interlocks");
        }
        foreach(float dt in new[]{.01f,.02f,.05f,.08f}){
            float a=0;
            for(float elapsed=0;elapsed<1;elapsed+=dt)
                a=Boeing78X.AdvanceTilt(a,true,true,true,10.2f,dt);
            Near(a,Boeing78X.TakeoffTilt,.0001,"787-10 rotation tilt");
            Boeing78X.AxleOffsets(a,out float longitudinal,out float rise);
            Check(longitudinal>.689f&&longitudinal<.701f&&rise>.281f&&rise<.299f,"787-10 rear axle pivot");
            a=Boeing78X.AdvanceTilt(a,true,true,false,4,dt);
            Check(a<Boeing78X.TakeoffTilt,"787-10 landing strut unlocks");
            for(float elapsed=0;elapsed<1;elapsed+=dt)
                a=Boeing78X.AdvanceTilt(a,false,false,false,4,dt);
            Near(a,0,.0001,"787-10 clears the tilt before stowing");
        }
        Console.WriteLine("PASS 787-10 semi-levered gear, 64 lock gates, rotation at four time steps and 318 passenger labels");
    }

    static void Check788()
    {
        const Airliner type=Airliner.B788;
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),22.78,.0001,"787-8 wheelbase");
        Near(2*Boeing788.Axle,1.4605,.0001,"787-8 bogie axle separation");
        Near(2*Boeing788.MainHalfWheels,1.2954,.0001,"787-8 bogie tire centers");
        Near(2*Boeing788.MainRadius,1.27,.0001,"787-8 tire diameter");
        Near(Boeing788.FuelUnits*5,101343,.001,"787-8 fuel mass");
        Near(JetModel.TakeoffThrust(type),2*69800*.00444822161526,.001,"787-8 rated takeoff thrust");
        Near(Boeing788.Suspension(1,.303f,0),Boeing788.Ramp*9.81,.001,"787-8 ramp gear load");
        Check(Boeing788.Entry(0)==6.30f&&Boeing788.Entry(4)==15.32f&&
            Boeing788.Entry(5)==32.39f&&Boeing788.Entry(1)==43.56f,"787-8 independent doors");
        for(float station=0;station<=Boeing788.Length;station+=.097f)
            Near(Boeing788.ShellStation(Boeing788.ShellTemplate(station)),station,.000016,"787-8 shell profile bijection");
        int plus=0;
        for(int i=2;i<Boeing788Seats.Capacity;i++)if(Boeing788Seats.Plus(i))plus++;
        Check(plus==36&&Boeing788Seats.Label(30)=="20A"&&Boeing788Seats.Label(51)=="30A"&&
            Boeing788Seats.Label(244)=="53F","787-8 asymmetric 243-seat manifest");
        foreach(float mass in new[]{Boeing788.Dry,Boeing788.Landing,Boeing788.Ramp}){
            float depth=.034f,rate=2.69f,peak=0;
            for(int step=0;step<300;step++){
                rate+=(9.81f-Boeing788.Suspension(1,depth,-rate)/mass)*.005f;
                depth=Math.Max(0,depth+rate*.005f);peak=Math.Max(peak,depth);
            }
            Check(peak>.12f&&peak<.68f&&Math.Abs(rate)<.19f,"787-8 touchdown at supported masses");
        }
    }

    static void Check789()
    {
        const Airliner type=Airliner.B789;
        Near(Boeing789.NoseZ-Boeing789.MainZ,25.83,.0001,"787-9 wheelbase");
        Near(Boeing789.FuelUnits*5,101522,.001,"787-9 fuel mass");
        Near(JetModel.TakeoffThrust(type),659.2264,.002,"GEnx-1B74/75 takeoff thrust");
        Near(Boeing789.Suspension(1,.112f,0),Boeing789.Dry*9.81,.001,"787-9 dry gear load");
        Near(Boeing789.Suspension(1,.303f,0),Boeing789.Ramp*9.81,.001,"787-9 ramp gear load");
        Check(Boeing789.Flaps.Length==10&&Boeing789.Flaps[5]=="17"&&Boeing789.Flaps[6]=="18"&&Boeing789.Flaps[9]=="30",
            "787-9 flap detents");
        Check(Boeing789.Leading(Boeing789.Target(1))>0&&Boeing789.Trailing(Boeing789.Target(1))==0&&
            Boeing789.FlapTarget(9,1,218,1000)==Boeing789.Target(4),"787-9 slat-only and flap load relief");
        Check(Boeing789.Limit(191,.35f,1,Boeing789.Target(8))=="FLAP VFE"&&Boeing789.Limit(344,.907f,0,0)=="OVERSPEED",
            "787-9 calibrated speed and mach limits");
        Check(Boeing789.Entry(0)==6.30f&&Boeing789.Entry(5)==35.43f&&Boeing789.Entry(3)==49.66f,"787-9 door stations");
        int plus=0;
        for(int i=2;i<Boeing789Seats.Capacity;i++)if(Boeing789Seats.Plus(i))plus++;
        Check(plus==39&&Boeing789Seats.Label(2)=="1A"&&Boeing789Seats.Label(50)=="20A"&&
            Boeing789Seats.Label(258)=="57K","787-9 manifest and economy plus");
        foreach(float dt in new[]{.01f,.02f,.04f})
        foreach(float mass in new[]{Boeing789.Dry,Boeing789.Landing,Boeing789.Ramp}){
            float depth=0,peak=0,rate=1.9f;
            for(int step=0;step<3.0f/dt;step++){
                float reaction=Boeing789.Suspension(1,depth,-rate);
                rate+=(9.81f-reaction/mass)*dt;
                depth=Math.Max(0,depth+rate*dt);
                peak=Math.Max(peak,depth);
            }
            Check(peak>.12f&&peak<.68f&&Math.Abs(rate)<.19f,"787-9 touchdown at supported masses");
        }
        var flex=new JetModel.WingResponse();
        for(int i=0;i<250;i++)flex.Step(1950,3100,.02f,type);
        Check(flex.left>1.39f&&flex.right>flex.left&&flex.right<6.08f,"787-9 asymmetric wing loads");
    }

    static void Check772()
    {
        const Airliner type=Airliner.B772;
        Near(Boeing772.NoseZ-Boeing772.MainZ,25.88,.0001,"777-200ER wheelbase");
        Near(Boeing772.FuelUnits*5,137454,.001,"777-200ER fuel mass");
        Near(JetModel.TakeoffThrust(type),805.1279,.002,"PW4090 takeoff thrust");
        Near(Boeing777.Suspension(1,.135f,0,true),Boeing772.Dry*9.81,.001,"777-200ER dry gear load");
        Near(Boeing777.Suspension(1,.34f,0,true),Boeing772.Ramp*9.81,.001,"777-200ER ramp gear load");
        Check(Boeing772.Epr(0)==1&&Boeing772.Epr(.4f)<Boeing772.Epr(.8f),"PW4090 EPR response");
        Check(JetModel.EntryNames(type).Length==8&&Boeing772.WingExit(5)&&Boeing772.WingExit(7)&&
            Boeing772.Entry(5)==36.33f&&Boeing772.Entry(1)==49.54f,"777-200ER doors and aft slides");
        int extra=0;
        for(int i=2;i<Boeing772Seats.Capacity;i++)if(Boeing772Seats.Plus(i))extra++;
        Check(extra==46&&Boeing772Seats.Label(2)=="1A"&&Boeing772Seats.Label(34)=="9A"&&
            Boeing772Seats.Label(35)=="9L"&&Boeing772Seats.Label(277)=="53G","777-200ER Polaris and Economy Plus manifest");
        foreach(float dt in new[]{.01f,.02f,.04f})
        foreach(float mass in new[]{Boeing772.Dry,Boeing772.Landing,Boeing772.Ramp}){
            float depth=0,peak=0,descent=1.9f;
            for(int step=0;step<3f/dt;step++){
                float reaction=Boeing777.Suspension(1,depth,-descent,true);
                descent+=(9.81f-reaction/mass)*dt;
                depth=Math.Max(0,depth+descent*dt);
                peak=Math.Max(peak,depth);
            }
            Check(peak>.15f&&peak<.75f&&Math.Abs(descent)<.16f,"777-200ER touchdown damping");
        }
    }

    static void Check777()
    {
        Near(Boeing777.NoseZ-Boeing777.MainZ,31.22,.0001,"777 wheelbase");
        Near(Boeing777.FuelUnits*5,145570,.001,"777 fuel mass");
        Near(JetModel.TakeoffThrust(Airliner.B77W),1027.8951,.002,"777 GE90-115B takeoff thrust");
        Near(Boeing777.Suspension(1,.135f,0),Boeing777.Dry*9.81,.001,"777 dry suspension load");
        Near(Boeing777.Suspension(1,.34f,0),Boeing777.Ramp*9.81,.001,"777 ramp suspension load");
        Near(Boeing777.RearSteer(Boeing777.NoseSteer(1,0)),-6.5,.001,"777 aft axle opposite steering");
        Check(Boeing777.RearSteer(13)==0&&Boeing777.RearSteer(-31)>0&&Boeing777.NoseSteer(1,70)<3,
            "777 rear steer deadband and taxi schedule");
        for(int channel=0;channel<2;channel++){
            int delta=channel==0?1000:25;
            for(int khz=118000;khz<=136975;khz+=25){
                Check(Boeing789.Tune(khz,channel,-1)==Math.Max(118000,khz-delta),"787 radio step down");
                Check(Boeing789.Tune(khz,channel,1)==Math.Min(136975,khz+delta),"787 radio step up");
            }
            Check(Boeing789.Tune(int.MaxValue,channel,1)==136975&&Boeing789.Tune(int.MinValue,channel,-1)==118000,"787 VHF bounds");
        }
        Check(Boeing777.FlapTarget(1,0,266,1200)==0&&Boeing777.FlapTarget(1,0,250,6100)==0&&
            Boeing777.FlapTarget(6,1,191,1200)==5f/6,"777 flare load relief and deployment inhibit");
        Check(Boeing777.Leading(1f/6)>0&&Boeing777.Trailing(1f/6)==0&&Boeing777.Trailing(1)==30,
            "777 slats-first and landing travel");
        Check(Boeing777.Limit(181,.25f,1,1)=="FLAP VFE"&&Boeing777.Limit(351,.77f,0,0)=="OVERSPEED",
            "777 indicated flap and clean limits");
        Check(Boeing777Seats.Label(2)=="1A"&&Boeing777Seats.Label(9)=="2K"&&Boeing777Seats.Label(10)=="5A"&&
            Boeing777Seats.Yaw(10)==180&&Boeing777Seats.Yaw(14)==0&&Boeing777Seats.Label(213)=="42G",
            "777 four-class passenger map and alternate direction");
        foreach(float dt in new[]{.01f,.02f,.04f})foreach(float mass in new[]{Boeing777.Dry,Boeing777.Landing,Boeing777.Ramp}){
            float compression=0,descent=1.9f,peak=0;
            for(int i=0;i<6/dt;i++){
                float reaction=Boeing777.Suspension(1,compression,-descent);
                descent+=(9.81f-reaction/mass)*dt;
                compression+=descent*dt;
                peak=Math.Max(compression,peak);
            }
            Check(peak<.61f&&Math.Abs(descent)<.003f,"777 bounded sprung landing gear");
        }
        var bend=new JetModel.WingResponse();
        for(int i=0;i<250;i++)bend.Step(2400,4200,.02f,Airliner.B77W);
        Check(bend.right>bend.left+.15f&&bend.right<4,"777 asymmetric aeroelastic deflection");
    }
    static void Check767()
    {
        Near(Boeing767Short.NoseZ-Boeing767Short.MainZ,19.69,.0001,"767-200ER wheelbase");
        Near(JetModel.TakeoffThrust(Airliner.B762),509.5883,.002,"767-200ER CF6-80C2B4F installed thrust");
        Near(Boeing767.Suspension(1,.325f,0,true),Boeing767Short.Ramp*9.81,.001,"767-200ER ramp suspension");
        Check(Boeing767Short.Label(2)=="1A"&&Boeing767Short.Label(26)=="5L"&&
            Boeing767Short.Label(27)=="16A"&&Boeing767Short.Label(175)=="37L","767-200ER 25 business and 149 economy");
        Near(Boeing767.NoseZ-Boeing767.MainZ,22.76,.0001,"767 wheelbase");
        Near(Boeing767.FuelUnits*5,73377,.001,"767 fuel mass");
        Near(JetModel.TakeoffThrust(Airliner.B763),534.0535,.002,"767 CF6-80C2B6F installed thrust");
        Near(Boeing767.Suspension(1,.12f,0),Boeing767.Dry*9.81,.001,"767 dry suspension");
        Near(Boeing767.Suspension(1,.325f,0),Boeing767.Ramp*9.81,.001,"767 ramp suspension");
        Check(Boeing767.Leading(1f/6)>0&&Boeing767.Trailing(1f/6)==0,"767 slats before trailing flaps");
        Check(Boeing767.Leading(4f/6)<Boeing767.Leading(5f/6),"767 intermediate and landing slats");
        Check(Boeing767.Limit(361,.73f,0,0)=="OVERSPEED"&&Boeing767.Limit(295,.861f,0,0)=="OVERSPEED",
            "767 clean airspeed and Mach limits");
        Check(!Boeing767.AileronLocked(275,false)&&Boeing767.AileronLocked(281,false)&&
            Boeing767.AileronLocked(275,true)&&!Boeing767.AileronLocked(269,true),"767 aileron lockout hysteresis");
        Check(Boeing767.SpeedBrakeLimit(326,162,0,false)==.5f&&Boeing767.SpeedBrakeLimit(320,162,0,false)==1&&
            Boeing767.SpeedBrakeLimit(326,150,0,false)==1&&Boeing767.SpeedBrakeLimit(326,162,.1f,false)==1&&
            Boeing767.SpeedBrakeLimit(326,162,0,true)==1,"767 winglet speed brake load alleviation");
        Check(Boeing767.Limit(171,.23f,1,1)=="FLAP VFE"&&Boeing767.Limit(271,.42f,.75f,0)=="GEAR VLO",
            "767 flap and moving gear limits");
    }
    static void Check757()
    {
        const Airliner type=Airliner.B752;
        Check(JetModel.Capacity(type)==195&&JetModel.FirstEconomy(type)==22&&
            JetModel.SeatLabel(type,21)=="5D"&&JetModel.SeatLabel(type,22)=="15A"&&
            JetModel.SeatLabel(type,75)=="25A"&&JetModel.SeatLabel(type,194)=="44F","757 cabin");
        string[] entries=JetModel.EntryNames(type);
        Check(entries.Length==8&&entries[4]=="2L"&&entries[7]=="3R","757 exterior exits");
        for(int i=0;i<8;i++){
            Check(JetModel.SelectEntry(0,i,false,8)==0&&JetModel.SelectEntry(0,i,true,8)==1<<i,"757 door interlock");
            Check(Boeing757.DoorWidth(i)>.6f&&Boeing757.DoorHeight(i)>1.1f,"757 exit aperture");
        }
        Check(Boeing757.Flap(1f/6)==0&&Boeing757.Fowler(1f/6)==0&&Boeing757.Slat(1f/6)>.5f&&
            Boeing757.Slat(1f/6)==Boeing757.Slat(4f/6)&&Boeing757.Slat(5f/6)==1&&
            Boeing757.Flap(1)==36,"757 sealed slats and full landing angle");
        Check(Boeing757.Spoiler(1,1,1,false,true)==0&&Boeing757.Spoiler(1,0,1,true,true)==1&&
            Boeing757.Spoiler(1,0,1,false)<1,"757 ground-only spoiler");
        Near(JetModel.TakeoffThrust(type),329.1684,.001,"PW2037 static pair thrust");
        Near(JetModel.DynamicLoad(1.225f,100,type),1134.65625,.002,"757 reference wing area");
        Near(JetModel.NormalForce(1,.11f,0,type),Boeing757.Dry*9.81,.002,"757 empty suspension");
        Near(JetModel.NormalForce(1,.29f,0,type),Boeing757.Ramp*9.81,.002,"757 ramp limit suspension");
        Check(Boeing757.Thrust(.65f,1.225f,0)>Boeing757.Thrust(.65f,.37f,.8f)&&
            Boeing757.Fuel(0,.83f,.02f)==0,"757 PW2037 lapse and shutoff");
        foreach(float mass in new[]{Boeing757.Dry,88f,Boeing757.Ramp})
        foreach(float step in new[]{.01f,.02f,.04f}){
            float sink=1.8f, compression=0;
            for(float time=0;time<8;time+=step){
                float support=Boeing757.Suspension(1,compression,-sink);
                sink+=(9.81f-support/mass)*step;
                compression+=sink*step;
                Check(compression<.49f&&support>=0,"757 stable landing strut");
            }
            Near(sink,0,.002,"757 settled sink rate");
            Near(compression,.11f+(mass-Boeing757.Dry)*.18f/(Boeing757.Ramp-Boeing757.Dry),.002,"757 static compression");
        }
        const Airliner longType=Airliner.B753;
        Check(JetModel.Capacity(longType)==236&&JetModel.FirstEconomy(longType)==26&&
            JetModel.SeatLabel(longType,25)=="6D"&&JetModel.SeatLabel(longType,26)=="14D"&&
            JetModel.SeatLabel(longType,64)=="21A"&&JetModel.SeatLabel(longType,235)=="49F","757-300 cabin");
        Check(JetModel.EntryNames(longType).Length==12&&Boeing757Long.Entry(1)>45.3&&
            Boeing757Long.Entry(8)<Boeing757Long.Entry(9),"757-300 twelve exits");
        Near(Boeing757Long.NoseZ-Boeing757Long.MainZ,22.35,.0001,"757-300 wheelbase");
        Near(JetModel.NormalForce(1,.29f,0,longType),Boeing757Long.Ramp*9.81,.002,"757-300 ramp limit suspension");
        Near(JetModel.TakeoffThrust(longType),378.9885,.002,"PW2043 static pair thrust");
        for(int i=0;i<=5443;i++){
            float station=i*.01f;
            Near(Boeing757Long.StationFromBase(Boeing757Long.BaseStation(station)),station,.00002,"757-300 plug profile inverse");
        }
        Check(Boeing757.MainWheelRadius==.508f&&Boeing757.NoseWheelRadius==.3937f&&Boeing757.MainAxle==.5715f,
            "757 ACAP footprint");
        Console.WriteLine("PASS 757 family: 427 passenger positions, 20 exits, suspension, conditional ground spoilers and retained plug stations");
    }
    static void CheckCl500()
    {
        const Airliner type=Airliner.B735;
        Check(JetModel.Resolve("B735",true,true,true)==type&&JetModel.ClSeries(type)&&
            JetModel.ShortBoeing(type)&&!JetModel.IsNg(type)&&!JetModel.IsAirbus(type)&&
            JetModel.Title(type)=="737-500","737-500 family");
        Check(JetModel.ClEis(type)&&JetModel.ClEis(Airliner.B734)&&!JetModel.ClEis(Airliner.B733),"Classic EIS variants");
        Check(JetModel.Capacity(type)==110&&JetModel.PremiumRows(type)==2,"737-500 mixed layout");
        int trays=0,seat=2;
        for(int row=1;row<=19;row++){
            string letters=row<3?"CDAF":row==9?"CDBE":"CDBEAF";
            foreach(char letter in letters){
                Check(JetModel.SeatLabel(type,seat)==row.ToString()+letter&&
                    JetModel.Seat(type,seat,out float x,out float z)&&FiveSeats.Eye(0,1,z+.13f)&&
                    !FiveSeats.Eye(x,.65f,z),"737-500 seat label, position and aisle");
                bool tray=row>=3&&row!=9&&row!=19&&!(row==8&&(letter=='A'||letter=='F'));
                Check(FiveSeats.HasTray(seat)==tray,"737-500 tray aligned to passenger behind");
                if(tray)trays++;
                seat++;
            }
        }
        Check(seat==110&&trays==88,"737-500 seat and tray counts");
        for(int step=-307;step<=1783;step++)Check(FiveSeats.Eye(0,1,step/100f),"737-500 continuous aisle");
        foreach(int side in new[]{-1,1}){
            for(int i=0;i<=145;i++)Check(FiveSeats.Eye(side*i/100f,.85f,FiveSeats.ExitAisle),"737-500 transverse aisle");
            for(float z=FiveSeats.ExitAisle;z<FiveSeats.Exit;z+=.01f)
                Check(FiveSeats.Eye(1.45f*side,.85f,z),"737-500 clear route to exit");
            Check(FiveSeats.Eye(1.45f*side,.85f,FiveSeats.Exit)&&!FiveSeats.Eye(side,.85f,FiveSeats.Exit)&&
                !FiveSeats.Eye(1.45f*side,1,FiveSeats.Exit),"737-500 hatch reached around seats only");
            Check(FiveSeats.Eye(side,.85f,FiveSeats.RearDoor)&&!FiveSeats.Eye(side,.85f,FiveSeats.RearPartition),
                "737-500 rear vestibule and lavatory separation");
        }
        Check(!FiveSeats.Eye(-1,.8f,16.53f)&&FiveSeats.Eye(1,.8f,16.53f),"737-500 left attendant seat");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),11.07,.0001,"737-500 wheelbase");
        Near(JetModel.Center(type),7.21,.0001,"737-500 nose share");
        Near(JetModel.TakeoffThrust(type),164.5842,.001,"737-500 pair of CFM56-3B1 engines");
        Near(JetModel.DynamicLoad(1.225f,100,type),557.62,.01,"737-500 wing area");
        Near(JetModel.Drag(.6f,0,0,0,0,type),.020+.044*.36,.00001,"737-500 clean polar");
        foreach(float mass in new[]{31.311f,46.493f,47.452f,49.895f,52.390f,52.617f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"737-500 strut travel and load");
            }
            Near(JetModel.ClClearance+.2f-stroke,.53f-.07f*(mass-31.311f)/(52.617f-31.311f),.001,"737-500 cowl clearance");
            Near(sink,0,.001,"737-500 settled touchdown");
        }
        Console.WriteLine("PASS 737-500: 108 seats, 88 trays, 9BCDE exit route, 18 landing drops, CFM56-3B1, Classic EIS");
    }
    static void CheckCl400()
    {
        const Airliner type=Airliner.B734;
        Check(JetModel.Resolve("B734",false,false,false)==type&&JetModel.ClSeries(type)&&
            JetModel.ShortBoeing(type)&&!JetModel.IsNg(type)&&!JetModel.IsAirbus(type)&&
            JetModel.Title(type)=="737-400","737-400 family");
        Check(JetModel.PremiumRows(type)==2&&JetModel.Capacity(type)==148&&
            JetModel.SeatLabel(type,2)=="1C"&&JetModel.SeatLabel(type,9)=="2F"&&
            JetModel.SeatLabel(type,10)=="3C"&&JetModel.SeatLabel(type,147)=="25F","737-400 mixed layout");
        int trays=0;
        for(int i=2;i<148;i++){
            Check(JetModel.Seat(type,i,out float x,out float z)&&FourSeats.Eye(0,1,z+.13f)&&
                !FourSeats.Eye(x,.65f,z),"737-400 seat and aisle");
            if(FourSeats.HasTray(i))trays++;
        }
        Check(trays==120,"737-400 tray count");
        foreach(float z in new[]{FourSeats.ForwardExit,FourSeats.AftExit})
        foreach(float x in new[]{-1f,1f})
            Check(FourSeats.Eye(x,.85f,z)&&!FourSeats.Eye(x,1,z),"737-400 exit and overhead limit");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),14.27,.0001,"737-400 wheelbase");
        Near(JetModel.Center(type),2.78+14.27/9,.0001,"737-400 nose share");
        Near(JetModel.TakeoffThrust(type),195.72175,.001,"pair of CFM56-3B2");
        Near(JetModel.FuelUsedPerEngine(.01),.025,.000001,"used fuel per engine");
        Near(JetModel.FuelUsedPerEngine(3228.2),8070.5,.001,"737-400 fuel capacity per side");
        Near(JetModel.DynamicLoad(1.225f,100,type),557.62,.01,"737-400 wing area");
        Near(JetModel.Drag(.6f,0,0,0,0,type),.020+.044*.36,.00001,"737-400 Classic clean polar");
        foreach(float mass in new[]{33.189f,49.330f,54.885f,62.823f,63.049f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"737-400 strut travel and load");
            }
            Near(JetModel.ClClearance+.2f-stroke,.53f-.07f*(mass-33.189f)/(63.049f-33.189f),.001,"737-400 cowl clearance");
            Near(sink,0,.001,"737-400 settled touchdown");
        }
        Near(Math.Atan2(FourStrike.Y+3.40,JetModel.FourMain-FourStrike.Z)*180/Math.PI,11.4,.01,"737-400 extended gear contact angle");
        float crush=0;
        Check(FourStrike.Force(.01f,-1,ref crush,out float compression)>0&&crush==0&&compression>0,"elastic skid strike");
        bool inspect=JetModel.FourInspection(false,crush,true);
        Check(FourStrike.Force(0,0,ref crush,out compression)==0&&compression==0&&
            JetModel.FourInspection(inspect,crush,false),"light contact leaves inspection latch set");
        for(int i=0;i<100;i++)
            Check(FourStrike.Force(.072f,0,ref crush,out compression)>0,"sustained skid load");
        Near(crush,.50,.000001,"no repeated crushing at rest");
        var invariant=System.Globalization.CultureInfo.InvariantCulture;
        float saved=float.Parse(crush.ToString("R",invariant),invariant);
        Check(JetModel.FourInspection(false,saved,false)&&
            FourStrike.Force(FourStrike.Offset(saved),-1,ref saved,out compression)==0,"restored shoe clears surface");
        Near(compression,.053/.125,.000001,"permanent deformation after unload");
        Check(FourStrike.Force(.25f,-10,ref saved,out compression)==360&&saved==1&&compression==1,"bounded skid hard stop");
        Check(FourStrike.Force(.11f,10,ref saved,out compression)==0&&saved==1,"unloading never pulls aircraft downward");
        Check(JetModel.FourService(true,0,0,0,false,true,false)&&
            !JetModel.FourService(false,0,0,0,false,true,false)&&!JetModel.FourService(true,.2,0,0,false,true,false)&&
            !JetModel.FourService(true,0,1,0,false,true,false)&&!JetModel.FourService(true,0,0,1,false,true,false)&&
            !JetModel.FourService(true,0,0,0,true,true,false)&&!JetModel.FourService(true,0,0,0,false,false,false)&&
            !JetModel.FourService(true,0,0,0,false,true,true),"737-400 servicing interlocks");
        Console.WriteLine("PASS 737-400: 146 seats, 120 trays, 15 drops, CFM56-3B2, skid contact, crush, inspection and service");
    }
    static void CheckCl300()
    {
        const Airliner type=Airliner.B733;
        Check(JetModel.Resolve("B733",false,false,false)==type&&JetModel.ShortBoeing(type)&&!JetModel.IsNg(type)&&
            !JetModel.IsAirbus(type)&&JetModel.Title(type)=="737-300","737-300 family");
        Check(JetModel.PremiumRows(type)==2&&JetModel.Capacity(type)==130,"737-300 mixed layout");
        for(int i=2;i<130;i++){
            Check(JetModel.Seat(type,i,out float x,out float z)&&SevenSeats.Eye(0,1,z+.13f)&&
                !SevenSeats.Eye(x,.65f,z)&&JetModel.SeatLabel(type,i)==JetModel.SeatLabel(Airliner.B737,i),"737-300 seat and aisle");
        }
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),12.45,.0001,"737-300 wheelbase");
        Near(2*JetModel.ClHalfTrack,5.23,.0001,"737-300 main gear track");
        Near(JetModel.Center(type),4.60+12.45/9,.0001,"737-300 nose share");
        Near(JetModel.TakeoffThrust(type),177.92886,.001,"pair of CFM56-3B1");
        Near(JetModel.FuelPerEngine(.01,.02f),4500,.001,"fuel rate per engine from paired consumption");
        Check(JetModel.FuelPerEngine(0,0)<0&&JetModel.FuelPerEngine(0,.02f)==0,"absent versus stopped fuel flow");
        Near(JetModel.DynamicLoad(1.225f,100,type),557.62,.01,"737-300 wing area");
        Near(JetModel.Drag(.6f,0,0,0,0,type),.020+.044*.36,.00001,"Classic clean polar");
        Near(JetModel.Drag(0,0,0,1,0,type),.041,.00001,"Classic extended gear drag");
        Near(JetModel.DragCredit(true,100,500,type),.020,.00001,"Classic atmospheric drag credit cap");
        foreach(float mass in new[]{31.479f,47.620f,51.710f,56.472f,56.699f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"737-300 strut travel and load");
            }
            Near(JetModel.ClClearance+.2f-stroke,.53f-.07f*(mass-31.479f)/(56.699f-31.479f),.001,"737-300 cowl clearance");
            Near(sink,0,.001,"737-300 settled touchdown");
        }
        foreach(float dt in new[]{.01f,.02f,.04f,.125f}){
            var wing=new JetModel.WingResponse();
            for(int i=0;i<5/dt;i++)wing.Step(467,0,dt,type);
            Near(wing.left,wing.right,.0001,"737-300 symmetric wing loading");
            Near(wing.left,(467*.00116-.14)*28.88/35.79,.001,"737-300 scaled span deflection");
            for(int i=0;i<5/dt;i++)wing.Step(467,-510,dt,type);
            Check(wing.left>wing.right+.15f,"737-300 rolling load");
            for(int i=0;i<5/dt;i++)wing.Step(0,0,dt,type);
            Near(wing.left,-.14*28.88/35.79,.001,"737-300 ground droop");
        }
        Console.WriteLine("PASS 737-300: 128 seats, CFM56-3B1 fuel and thrust, Classic drag, 15 drops, four flex time steps");
    }
    static void CheckOriginal()
    {
        const Airliner type=Airliner.B732;
        Check(JetModel.Resolve("B732",true,true,true)==type&&JetModel.Vintage(type)&&
            JetModel.ShortBoeing(type)&&!JetModel.IsNg(type)&&!JetModel.ClSeries(type)&&
            JetModel.Title(type)=="737-200 Advanced","737-200 Advanced family");
        Check(JetModel.Capacity(type)==104&&JetModel.FirstEconomy(type)==16,"737-200 cabin split");
        int seat=2,trays=0;
        for(int row=1;row<=19;row++){
            string letters=row==1?"DF":row<=4?"CDAF":row>=18?"CDAEF":"CDBEAF";
            foreach(char letter in letters){
                Check(JetModel.SeatLabel(type,seat)==row.ToString()+letter&&
                    JetModel.Seat(type,seat,out float x,out float z)&&(x<0)==(letter<='C')&&
                    OriginalSeats.Eye(0,1,z+.13f)&&!OriginalSeats.Eye(x,.65f,z),"737-200 asymmetric cabin");
                if(OriginalSeats.HasTray(seat))trays++;
                seat++;
            }
        }
        Check(seat==104&&trays==74,"737-200 seats and trays");
        foreach(int side in new[]{-1,1}){
            for(int i=0;i<=136;i++)Check(OriginalSeats.Eye(side*i/100f,.85f,7.44f),"737-200 transverse aisle");
            Check(OriginalSeats.Eye(side,.85f,-2.21f)&&!OriginalSeats.Eye(side,.85f,OriginalSeats.RearPartition),
                "737-200 rear vestibule and partition");
        }
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),11.38,.0001,"737-200 wheelbase");
        Near(JetModel.Center(type),5.72+11.38/9,.0001,"737-200 balance");
        Near(JetModel.TakeoffThrust(type),142.34309,.001,"two JT8D-17 engines");
        Near(JetModel.DynamicLoad(1.225f,100,type),557.62,.01,"737-200 reference area");
        Near(JetModel.SpanRatio(type),28.35/35.79,.0001,"737-200 wing span");
        Near(JetModel.OriginalTailShift-21.06,-8.48,.0001,"737-200 fuselage tail");
        foreach(float mass in new[]{29.620f,43.091f,47.763f,48.534f,58.105f,58.332f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"737-200 compression and contact");
            }
            Near(JetModel.OriginalClearance+.2f-stroke,.58f-.07f*(mass-29.620f)/(58.332f-29.620f),.001,"737-200 nacelle clearance");
            Near(sink,0,.001,"737-200 damped touchdown");
        }
        for(int mask=0;mask<64;mask++)
            Check(JetModel.ReverseAllowed(mask&3,(mask&4)>0,(mask&8)>0,(mask&16)>0,(mask&32)>0)==(mask==63),
                "737-200 gear, both mains, engine, doors and manual mode");
        foreach(float dt in new[]{.01f,.02f,.04f,.08f}){
            var rev=new JetModel.OriginalReverse();
            Check(!rev.Toggle(false,60,0)&&!rev.Toggle(true,60,.04f)&&!rev.Toggle(true,17.9f,0)&&
                !rev.Toggle(true,float.NaN,0)&&!rev.Toggle(true,-32,0)&&rev.Toggle(true,60,0),"reverse gates");
            float rpm=.6f,speed=60,fuel=0;
            for(int i=0;i<10/dt;i++){
                float demand=rev.Step(true,speed,0,rpm,dt);
                if(i==0)Check(rev.Extension==0&&rev.Axial(100)==100,"retain forward thrust while waiting for idle");
                rpm=JetModel.Approach(rpm,.18f+.82f*demand,dt,6);
                float gross=JetModel.OriginalThrust*rpm*rpm;
                double units=JetModel.FuelDemand(type,gross,dt);
                fuel+=(float)units;
                Check(units>0&&JetModel.HeatKw(units,dt)>0&&JetModel.FuelPerEngine(units,dt)>0,"positive reverse fuel and heat");
                Near(JetModel.HeatKw(units/2,dt),JetModel.HeatKw(units,dt)/2,.0001,"partial fuel heat");
                if(rev.Extension<1){
                    Check(rev.Axial(gross)>=0&&rev.Power==0,"no reverse before full travel");
                    Near(rev.Axial(gross),gross*(1-rev.Extension),.0001,"partial jet interception");
                }
                else Near(rev.Axial(gross),-.42*gross,.0001,"redirected thrust");
                speed+=rev.Axial(gross)/47.763f*dt;
            }
            // A 0.60 starting spool leaves about 1.8 seconds of forward
            // coast-down before the buckets can move. Compare the signed
            // ten-second impulse including that residual forward thrust.
            Near(speed,57.25,.08,"JT8D ten-second rollout speed");
            Check(rev.Power>.79f&&fuel>0&&rev.Status=="REVERSE","reverse power and consumption");
            for(int i=0;i<2/dt;i++)speed+=rev.Axial(JetModel.OriginalThrust*rpm*rpm)/47.763f*dt;
            Check(speed<56,"sustained reverse braking impulse");
            var bounce=rev;
            bounce.Step(false,55,0,rpm,dt);
            Check(!bounce.Requested&&bounce.Axial(100)==0&&bounce.Status=="STOWING","wheel lift removes reverse immediately");
            var slow=rev;
            slow.Step(true,20,0,rpm,dt);
            Check(slow.Power>0&&slow.Power<.4f,"low speed taper");
            slow.Step(true,12,0,rpm,dt);
            Check(!slow.Requested&&slow.Axial(100)==0,"auto stow before rest");
            var manual=rev;
            Check(manual.Toggle(true,60,0)&&!manual.Requested&&!manual.Toggle(true,60,0),"manual stow lockout");
            var dump=new JetModel.LandingSpoilers();
            int dumpGate=3;
            dump.Restore(dumpGate,true);
            Check(rev.Lever(1)==0&&rev.Extension==1,"raised reversers lock front handles");
            bool waitingForIdle=false;
            for(int i=0;i<6/dt;i++){
                float demand=rev.Step(true,50,1,rpm,dt);
                if(rev.Active)Check(demand==0&&rev.Lever(1)==0&&rev.Axial(100)==0,"no forward surge or lever lift during stow");
                else Check(demand==1&&rev.Lever(1)==1,"restore stock lever after idle");
                Check(dump.Step(ref dumpGate,3,true,50,1,true,false,dt,false)==0&&dumpGate==0,"pilot demand stows automatic dump before spool recovery");
                if(rev.Extension==0&&rpm>.20f&&!waitingForIdle){
                    Check(rev.Recovering&&!rev.Requested&&demand==0&&rev.Status=="WAIT IDLE","stowed buckets still waiting for spool decay");
                    waitingForIdle=true;
                }
                rpm=JetModel.Approach(rpm,.18f+.82f*demand,dt,6);
            }
            Check(waitingForIdle,"reverse recovery phase sampled");
            Check(!rev.Active&&rev.Extension==0&&rev.Axial(100)==100&&rev.Status=="STOWED","forward thrust restored after spool down");
        }
        Console.WriteLine("PASS 737-200 Advanced: 102 seats, 74 trays, 18 drops, JT8D-17, 64 reverse interlocks and four rollout steps");
    }
    static void CheckSix()
    {
        const Airliner type=Airliner.B736;
        Check(JetModel.Resolve("B736",true,true,true)==type&&JetModel.PlainNg(type)&&
            JetModel.ShortBoeing(type)&&JetModel.IsNg(type)&&!JetModel.ClSeries(type)&&
            JetModel.Title(type)=="737-600","737-600 variant");
        Check(JetModel.Capacity(type)==110&&JetModel.PremiumRows(type)==2,"737-600 mixed layout");
        int trays=0;
        for(int i=2;i<110;i++){
            Check(JetModel.SeatLabel(type,i)==JetModel.SeatLabel(Airliner.B735,i)&&
                JetModel.Seat(type,i,out float x,out float z)&&SixSeats.Eye(0,1,z+.13f)&&
                !SixSeats.Eye(x,.65f,z),"737-600 seat and accessible aisle");
            if(SixSeats.HasTray(i))trays++;
        }
        Check(trays==88&&JetModel.SeatLabel(type,46)=="9C"&&JetModel.SeatLabel(type,49)=="9E"&&
            JetModel.SeatLabel(type,50)=="10C"&&JetModel.SeatLabel(type,109)=="19F","737-600 exit seating");
        for(int step=-300;step<=1783;step++)Check(SixSeats.Eye(0,1,step/100f),"737-600 continuous aisle");
        foreach(int side in new[]{-1,1}){
            for(int i=0;i<=145;i++)Check(SixSeats.Eye(side*i/100f,.85f,SixSeats.ExitAisle),"737-600 exit aisle");
            for(float z=SixSeats.ExitAisle;z<7.70f;z+=.01f)
                Check(SixSeats.Eye(1.45f*side,.85f,z),"737-600 turn beside row 9");
            Check(SixSeats.Eye(1.45f*side,.85f,7.70f)&&!SixSeats.Eye(side,.85f,7.70f)&&
                !SixSeats.Eye(1.45f*side,1,7.70f),"737-600 hatch and overhead limit");
            Check(SixSeats.Eye(side,.85f,-2.59f)&&!SixSeats.Eye(side,.85f,SixSeats.RearPartition),
                "737-600 rear vestibule and partition");
        }
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),11.23,.0001,"737-600 wheelbase");
        Near(JetModel.Center(type),5.74+11.23/9,.0001,"737-600 balance");
        Near(JetModel.TakeoffThrust(type),195.72175,.001,"737-600 pair of CFM56-7B22 engines");
        Near(JetModel.DynamicLoad(1.225f,100,type),763.175,.001,"737-600 reference wing area");
        Near(JetModel.SixWingShift+2.96+1.47,12.22,.0001,"737-600 nacelle lip station");
        Near(JetModel.SixTailShift-21.06,-8.73,.0001,"737-600 fuselage tail");
        float clean=JetModel.Drag(0,0,0,0,0,type);
        Check(clean<JetModel.Drag(0,0,0,0,0,Airliner.B737)&&JetModel.Drag(1,0,0,0,0,type)-clean>.045,
            "737-600 shorter barrel and plain tips");
        foreach(var plain in new[]{type,Airliner.B737}){
            var wing=new JetModel.WingResponse();
            for(int i=0;i<250;i++)wing.Step(550,0,.02f,plain);
            Near(wing.left,(550*.00116-.14)*34.32/35.79,.001,"plain NG flex calibration");
            Near(wing.left,wing.right,.0001,"plain NG symmetric loading");
        }
        foreach(float mass in new[]{36.378f,51.936f,55.111f,57.275f,65.544f,65.770f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"737-600 compression and contact");
            }
            Near(JetModel.SixClearance+.2f-stroke,.61f-.15f*(mass-36.378f)/(65.770f-36.378f),.001,"737-600 nacelle clearance");
            Near(sink,0,.001,"737-600 damped touchdown");
        }
        Console.WriteLine("PASS 737-600: 108 seats, 88 trays, 9BCDE aisle, 18 drops, CFM56-7B22 and plain NG flex");
    }
    static void CheckSeven()
    {
        const Airliner type=Airliner.B737;
        Check(JetModel.Resolve("B737",false,false,false)==type&&JetModel.ShortBoeing(type)&&
              JetModel.IsNg(type)&&!JetModel.IsAirbus(type)&&JetModel.Title(type)=="737-700","737-700 variant");
        Check(JetModel.Capacity(type)==130&&JetModel.PremiumRows(type)==2,"737-700 manifest");
        Check(JetModel.SeatLabel(type,2)=="1C"&&JetModel.SeatLabel(type,9)=="2F"&&
              JetModel.SeatLabel(type,10)=="3C"&&JetModel.SeatLabel(type,129)=="22F","737-700 cabin labels");
        for(int i=2;i<130;i++){
            int row=SevenSeats.RowOf(i);
            Check(row>=0&&row<22&&i>=SevenSeats.First(row)&&i<SevenSeats.First(row)+2*SevenSeats.Columns(row),"737-700 row and column");
            Check(JetModel.Seat(type,i,out float x,out float z),"737-700 valid seat");
            Check((i%2==0?x<0:x>0)&&Math.Abs(x)<1.6f&&z<SevenSeats.FrontLav&&z>SevenSeats.RearLav,"737-700 seat envelope");
            Check(SevenSeats.Eye(0,1,z+.13f)&&!SevenSeats.Eye(x,.65f,z),"737-700 stand in aisle");
        }
        for(int row=1;row<22;row++){
            float pitch=SevenSeats.Row(row-1)-SevenSeats.Row(row);
            Near(pitch,row<=2?.9144:row==10?.9344:.8128,.0001,"737-700 mixed-class pitch");
        }
        for(int i=-545;i<=1782;i++)Check(SevenSeats.Eye(0,1,i*.01f),"737-700 continuous centreline");
        Check(SevenSeats.Eye(-1.28f,.87f,16.03f)&&SevenSeats.Eye(1.28f,.87f,16.30f)&&
              SevenSeats.Eye(-1.28f,.87f,-4.98f)&&SevenSeats.Eye(1.28f,.87f,-4.98f),"737-700 vestibules");
        Check(!SevenSeats.Eye(-.7f,.87f,15)&&!SevenSeats.Eye(.7f,.87f,-3.9f)&&
              !SevenSeats.Eye(.7f,.87f,16.98f)&&!SevenSeats.Eye(0,1,-5.47f),"737-700 walk stops");
        var map=new SeatMap<string>();
        map.Assign(new[]{"129","160","129b","0"},p=>int.Parse(p.TrimEnd('b')),JetModel.Capacity(type));
        Check(map[129]=="129"&&map[160]==null&&map[0]=="0"&&map[1]=="160"&&map[2]=="129b","737-700 native roster remap");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),12.60,.0001,"737-700 wheelbase");
        Near(JetModel.Center(type),5.77,.0001,"737-700 centre");
        Near(JetModel.TakeoffThrust(type),215.3,.001,"CFM56-7B24 takeoff rating");
        Near(JetModel.DynamicLoad(1.225f,100,type),763.175,.001,"737-700 reference area");
        Near(JetModel.SevenWingShift+2.96+1.47,10.70,.0001,"737-700 inlet");
        Near(JetModel.SevenTailShift-21.06,-12.57,.0001,"737-700 tail");
        float clean=JetModel.Drag(0,0,0,0,0,type);
        Near(JetModel.DragCredit(true,500,140,type),clean,.000001,"737-700 weather replacement cap");
        Check(clean<JetModel.BodyDrag&&JetModel.Drag(1,0,0,0,0,type)-clean>.045,"737-700 plain-tip polar");
        foreach(float mass in new[]{37.648f,58.545f,70.306f})foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<8/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                compression+=sink*dt;
                Check(compression<.45f&&support>=0,"737-700 compression and contact");
            }
            float clearance=JetModel.SevenClearance+.2f-compression;
            Near(clearance,.61f-.15f*(mass-37.648f)/(70.306f-37.648f),.001,"737-700 engine clearance");
            Near(sink,0,.001,"737-700 damped touchdown");
        }
        Console.WriteLine("PASS 737-700: 128 passenger seats, aisle, roster, 12.60 m wheelbase, CFM56-7B24, plain tips and nine drops");
    }
    static void CheckCeo()
    {
        const Airliner type=Airliner.A320Ceo;
        Check(!JetModel.CeoEye(-.6f,.5f,17.38f)&&JetModel.CeoEye(-.6f,.5f,17.46f),"A320-214 lavatory stop");
        for(int k=17350;k<=17460;k++)Check(JetModel.CeoEye(0,.52f,k*.001f),"A320-214 cockpit entry path");
        Check(string.Join(",",JetModel.EntryNames(type))=="1L,4L,1R,4R","ECAM door identifiers");
        Check(JetModel.Resolve("A320Ceo",false,false,false)==type&&JetModel.IsAirbus(type)&&
              JetModel.Title(type)=="A320-214"&&JetModel.HasSlatsOnly(type),"A320-214 configuration");
        Check(JetModel.Capacity(type)==152&&JetModel.PremiumRows(type)==3,"A320-214 cabin classes");
        Check(JetModel.SeatLabel(type,2)=="1C"&&JetModel.SeatLabel(type,13)=="3F"&&
              JetModel.SeatLabel(type,14)=="4C"&&JetModel.SeatLabel(type,151)=="26F","A320-214 seat labels");
        for(int i=2;i<152;i++){
            int row=CeoSeats.RowOf(i);
            Check(row>=0&&row<26&&i>=CeoSeats.First(row)&&i<CeoSeats.First(row)+2*CeoSeats.Columns(row),"A320-214 seat order");
            Check(JetModel.Seat(type,i,out float x,out float z),"A320-214 seat available");
            Check(z<CeoSeats.FrontPartition&&z>CeoSeats.RearLav&&Math.Abs(x)<1.6f&&Math.Abs(x)>.53f,"A320-214 seating envelope");
            Check(JetModel.NeoEye(0,1,z+.13f)&&!JetModel.NeoEye(x,.65f,z),"A320-214 standing and seat barriers");
        }
        for(int row=1;row<CeoSeats.Rows;row++)
            Check(CeoSeats.Row(row-1)-CeoSeats.Row(row)>.812f,"A320-214 row pitch");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),12.64,.001,"A320-214 gear wheelbase");
        Near(JetModel.Center(type),JetModel.NeoCenter,.0001,"A320-214 support centre");
        Near(JetModel.TakeoffThrust(type),240.20,.001,"CFM56-5B4 takeoff rating");
        Near(JetModel.DynamicLoad(1.225f,100,type),750.925,.01,"A320-214 wing area");
        float[] slats={0,18,22,22,27},flaps={0,10,15,20,35};
        for(int i=0;i<5;i++){
            Near(JetModel.NeoSlat(i*.25f)*27,slats[i],.0001,"A320-214 slats");
            Near(JetModel.CeoTrailing(i*.25f),flaps[i],.0001,"A320-214 trailing edge");
            Near(JetModel.CeoTrailing(i*.25f,1),i==1?0:flaps[i],.0001,"A320-214 CONF 1");
        }
        Check(JetModel.HighLift(type,.25f,1)<JetModel.HighLift(type,.25f,0),"A320-214 slats-only lift");
        Near(JetModel.HighLift(type,1,0),1,.0001,"A320-214 full lift fraction");
        for(int i=0;i<=250;i++)foreach(float clean in new[]{0,.5f,1}){
            float f=JetModel.HighLift(type,i/250f,clean);
            Check(f>=0&&f<=1,"A320-214 intermediate high lift");
        }
        foreach(float mass in new[]{41.244f,60.248065f,78.4f})foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<8/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                compression+=sink*dt;
                Check(compression<.45f&&support>=0,"A320-214 compression and contact");
            }
            float clearance=.620f+.2f-compression;
            Near(clearance,.672f-(.672f-.5725f)*(mass-41.244f)/(78.4f-41.244f),.001,"A320-214 engine clearance");
            Near(sink,0,.001,"A320-214 damped touchdown");
        }
        Console.WriteLine("PASS A320-214: 150 cabin seats, CFM56-5B4, five detents, slats-only lift, 9 touchdown drops and WV015 ground clearance");
    }
    static void CheckEr()
    {
        const Airliner type=Airliner.B739;
        Check(JetModel.IsNg(type)&&!JetModel.ShortBoeing(type)&&!JetModel.IsAirbus(type)&&
            JetModel.Title(type)=="737-900ERW"&&JetModel.PremiumRows(type)==0&&JetModel.Capacity(type)==206,"ER variant");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),17.17,.0001,"ER wheelbase");
        Near(JetModel.TakeoffThrust(type),242.86,.001,"CFM56-7B27 SAC static thrust");
        Near(JetModel.DynamicLoad(1.225f,100,type),763.175,.01,"ER NG wing area");
        int trays=0;
        for(int row=0;row<35;row++){
            string labels=row==0?"CBA":row==26?"CDBE":row==27?"CDBEA":"CDBEAF";
            int first=ErSeats.First(row);
            Check(ErSeats.First(row+1)-first==labels.Length,"ER reduced rows");
            for(int n=0;n<labels.Length;n++){
                int i=first+n;
                Check(JetModel.Seat(type,i,out float x,out float z)&&ErSeats.RowOf(i)==row,"ER seat row");
                Check(JetModel.SeatLabel(type,i)==(row+1).ToString()+labels[n],"ER seat letter");
                Check((labels[n]<='C')==(x<0)&&z>ErSeats.RearLav&&z<ErSeats.FrontLav,"ER asymmetric seat bank");
                Check(ErSeats.Eye(0,1,z+.13f)&&!ErSeats.Eye(x,.65f,z),"ER stand in aisle");
                if(!ErSeats.HasTray(i))continue;
                trays++;
                Check(row!=15&&row!=16&&row!=26&&row!=34,"ER tray outside exit path");
                bool matched=false;
                for(int next=ErSeats.First(row+1);next<ErSeats.First(row+2);next++)
                    if(ErSeats.Letter(next)==ErSeats.Letter(i))matched=true;
                Check(matched,"ER tray has a passenger seat behind");
            }
        }
        Check(trays>160,"ER tray coverage");
        foreach(float z in new[]{ErSeats.ForwardLeft,ErSeats.ForwardRight,ErSeats.RearDoor})
            Check(ErSeats.Eye(1.31f,.9f,z)&&!ErSeats.Eye(1.41f,.9f,z),"ER door limits");
        Check(ErSeats.Eye(0,1,17.17f)&&!ErSeats.Eye(.60f,1,16.98f),"ER cockpit partition");
        foreach(float mass in new[]{44.676f,65.573f,85.366f})foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<8/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                compression+=sink*dt;
                Check(compression<.45f&&support>=0,"ER touchdown stroke");
            }
            Near(JetModel.ErClearance+.2f-compression,.64f-.16f*(mass-44.676f)/(85.366f-44.676f),.001,"ER cowl clearance");
            Near(sink,0,.001,"ER touchdown damping");
        }
        float skid=JetModel.ErSkidStep(0,1,JetModel.FlapTarget(6),false,2.5f);
        Near(skid,1,.0001,"ER landing skid deployment");
        Near(JetModel.ErSkidStep(0,1,JetModel.FlapTarget(5),false,3),0,.0001,"ER takeoff skid position");
        Near(JetModel.ErSkidStep(skid,0,1,true,3),1,.0001,"ER loaded shoe holds");
        Near(JetModel.ErSkidStep(skid,0,1,false,3),0,.0001,"ER skid retract");
        foreach(float extension in new[]{0f,1f}){
            float arm=JetModel.ErMain-JetModel.ErSkidZ(extension);
            float height=3.20f+JetModel.ErSkidY(extension);
            double pitch=Math.Atan2(height,arm);
            Near(pitch*180/Math.PI,extension==0?8.159:7.457,.015,"ER geometric tail limit");
            double Gap(double angle)=>height*Math.Cos(angle)-arm*Math.Sin(angle);
            Check(Gap(pitch-.005)>0&&Gap(pitch+.005)<0,"ER strike geometry");
        }
        Near(JetModel.ErSkidForce(0,-3),0,.0001,"ER no force before contact");
        Near(JetModel.ErSkidForce(.01f,1),0,.0001,"ER shoe cannot pull on runway");
        Near(JetModel.ErSkidForce(.5f,-4),360,.0001,"ER skid impulse bound");
        Check(JetModel.Annunciation(true,true,true,true,true)=="STALL","Skid cannot mask stall");
        Check(JetModel.Annunciation(false,true,true,true,true)=="GEAR","Skid cannot mask gear");
        Check(JetModel.Annunciation(false,false,true,true,true)=="TAIL SKID","Skid annunciation");
        Near(JetModel.ErSkidAlert(0,true,.02f),2.5,.0001,"ER strike alert");
        Near(JetModel.ErSkidAlert(2.5f,false,3),0,.0001,"ER strike alert timeout");
        // Equivalent mass at the tail for a simplified pitching body.
        foreach(float dt in new[]{.01f,.02f,.04f,.08f}){
            float sink=1.2f,depth=0,peak=0;
            for(int i=0;i<2/dt;i++){
                sink-=JetModel.ErSkidForce(depth,-sink)/20*dt;
                depth+=sink*dt;
                peak=Math.Max(peak,depth);
            }
            Check(peak>0&&peak<JetModel.ErSkidTravel&&depth<0&&sink<0&&sink>=-1.2f,"ER skid absorbs and releases");
        }
        Console.WriteLine("PASS 737-900ERW: 204 seats, "+trays+" trays, CFM56-7B27, nine drops, skid deployment, contact and recovery");
    }
    static void CheckClassic()
    {
        const Airliner type=Airliner.A321Ceo;
        Check(JetModel.IsAirbus(type)&&JetModel.LongBus(type)&&JetModel.IsCeo(type)&&JetModel.HasSlatsOnly(type)&&
              !JetModel.LongBus(Airliner.A320Ceo)&&!JetModel.IsCeo(Airliner.A321Acf),"A321-231 family");
        Check(JetModel.Title(type)=="A321-231"&&JetModel.Capacity(type)==187&&JetModel.PremiumRows(type)==4,"A321-231 cabin");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),16.90,.001,"A321-231 gear wheelbase");
        Near(JetModel.Center(type),-.91+16.90/9,.0001,"A321-231 gear balance");
        Near(JetModel.TakeoffThrust(type),281.12,.001,"V2533-A5 takeoff thrust");
        Check(string.Join(",",JetModel.EntryNames(type))=="1L,4L,1R,4R","A321 four boarding leaves");
        int trays=0;
        for(int row=0;row<33;row++){
            string labels=row<4?"CDAF":row==8?"CBEAF":row==21||row==22?"CDBE":"CDBEAF";
            int first=ClassicSeats.First(row);
            Check(ClassicSeats.First(row+1)-first==labels.Length,"A321-231 reduced rows");
            for(int n=0;n<labels.Length;n++){
                int i=first+n;
                Check(JetModel.Seat(type,i,out float x,out float z)&&ClassicSeats.RowOf(i)==row,"A321-231 seat row");
                Check(JetModel.SeatLabel(type,i)==(row+1).ToString()+labels[n],"A321-231 seat letter");
                Check((labels[n]<='C')==(x<0)&&z>ClassicSeats.RearLav&&z<ClassicSeats.FrontPartition,"A321-231 seat bank");
                Check(ClassicSeats.Eye(0,1,z+.13f)&&!ClassicSeats.Eye(x,.65f,z),"A321-231 seat barrier");
                if(!ClassicSeats.HasTray(i))continue;
                trays++;
                Check(row>=4&&row!=7&&row!=21&&row!=32,"A321-231 tray outside exit path");
                bool matched=false;
                for(int next=ClassicSeats.First(row+1);next<ClassicSeats.First(row+2);next++)
                    if(ClassicSeats.Letter(next)==ClassicSeats.Letter(i))matched=true;
                Check(matched,"A321-231 tray aligns with a passenger behind");
            }
        }
        Check(trays==151,"A321-231 tray coverage");
        foreach(float side in new[]{-1f,1f}){
            foreach(float door in new[]{ClassicSeats.FrontDoor,ClassicSeats.ForwardExit,ClassicSeats.RearDoor})
                Check(ClassicSeats.Eye(side*1.3f,.85f,door)&&!ClassicSeats.Eye(side*1.5f,.85f,door),"A321-231 door stop");
            Check(ClassicSeats.Eye(side*1.42f,.85f,ClassicSeats.AftExit)&&
                  !ClassicSeats.Eye(side*.84f,.85f,ClassicSeats.AftExit),"A321-231 D3 offset passage");
        }
        Check(!ClassicSeats.Eye(-.60f,.50f,17.38f)&&ClassicSeats.Eye(0,.50f,17.38f),"A321-231 forward lavatory");
        float[] degrees={0,10,14,21,25};
        for(int i=0;i<=4;i++){
            Near(JetModel.ClassicTrailing(i*.25f),degrees[i],.0001,"A321-231 flap schedule");
            Near(JetModel.ClassicTrailing(i*.25f,1),i==1?0:degrees[i],.0001,"A321-231 clean 1");
        }
        Near(JetModel.HighLift(type,1,0),1,.0001,"A321-231 full high lift");
        Near(JetModel.HighLift(type,.75f,0),.25*22/27+.75*21/25,.0001,"A321-231 CONF 3");
        Near(JetModel.AcfTrailing(1),34,.0001,"A321neo FULL stays distinct");
        float[] masses={48.5f,51,67.1045f,89.4f,93.9f};
        float[] clearance={1.035f-.145f*48.5f/51,.89f,.89f-.105f*(67.1045f-51)/38.4f,.785f,.775f};
        for(int j=0;j<masses.Length;j++)foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/masses[j])*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"A321-231 strut stroke");
            }
            Near(JetModel.ClassicClearance+.20f-stroke,clearance[j],.001,"V2500 cowl clearance versus mass");
            Near(sink,0,.001,"A321-231 touchdown damping");
        }
        Console.WriteLine("PASS A321-231: 185 passengers, "+trays+" trays, V2533-A5, five flap settings and 15 drops");
    }
    static void CheckA318()
    {
        const Airliner type=Airliner.A318;
        Check(JetModel.Resolve("A318",false,false,false)==type&&JetModel.IsShortBus(type)&&
            JetModel.IsShortBus(Airliner.A319)&&!JetModel.IsShortBus(Airliner.A320Ceo)&&
            JetModel.IsCeo(type)&&JetModel.IsAirbus(type)&&JetModel.HasSlatsOnly(type)&&
            JetModel.Title(type)=="A318-112"&&JetModel.Capacity(type)==109,"A318 family");
        Check(!JetModel.CanSelectStairs(type,0,0)&&JetModel.FirstEconomy(type)==10,"A318 no integral stairs");
        int trays=0;
        for(int i=2;i<109;i++){
            Check(JetModel.Seat(type,i,out float x,out float z)&&A318Seats.Eye(0,1,z+.13f)&&
                !A318Seats.Eye(x,.65f,z),"A318 seat and walk envelope");
            if(i>=106)Check(x<0&&JetModel.SeatLabel(type,i)=="19"+"CBA"[i-106],"A318 left short row");
            if(A318Seats.HasTray(i))trays++;
        }
        Check(trays==87&&!A318Seats.Eye(-.60f,.5f,17.38f),"A318 trays and forward lavatory");
        foreach(float z in new[]{16.02f,8.17f,-2.35f})foreach(int side in new[]{-1,1})
            Check(A318Seats.Eye(side*1.35f,.9f,z)&&!A318Seats.Eye(side*1.5f,.9f,z),"A318 cross aisles");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),10.25,.0001,"A318 wheelbase");
        Near(JetModel.Center(type),5.74+10.25/9,.0001,"A318 ground balance");
        Near(JetModel.TakeoffThrust(type),207.28,.001,"paired CFM56-5B9/P");
        Near(JetModel.DynamicLoad(1.225f,100,type),750.925,.01,"A318 reference area");
        float[] stops={0,10,15,20,40};
        for(int i=0;i<5;i++)Near(JetModel.A318Trailing(i*.25f),stops[i],.0001,"A318 flap schedule");
        Near(JetModel.A318Trailing(.25f,1),0,.0001,"A318 slats only");
        Near(JetModel.HighLift(type,1,0),1,.0001,"A318 FULL effectiveness");
        foreach(float mass in new[]{38.818f,40,54.5f,57.5f,57.822065f,59.4f,64.4f,68,68.4f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float normal=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-normal/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&normal>=0,"A318 strut displacement");
            }
            float clearance=mass<40?.82f-.16f*mass/40:mass<59.4f?.66f-.055f*(mass-40)/19.4f:.605f-.002f*(mass-59.4f);
            Near(JetModel.A318Clearance+.2f-stroke,clearance,.001,"A318 CFM clearance");
            Near(sink,0,.001,"A318 settled touchdown");
        }
        foreach(float dt in new[]{.01f,.02f,.04f,.08f}){
            var sal=new JetModel.SteepApproach();
            bool lever=true;
            Check(sal.Step(dt,100,true,true,.3f,0,ref lever),"ordinary A318 brakes remain available");
            sal.Select(true,ref lever);
            Check(!lever&&sal.Selected&&!sal.Active,"A318 steep preselection");
            lever=true;
            Check(!sal.Step(dt,100,true,false,.3f,0,ref lever)&&!sal.Active,"no full dump with incomplete configuration");
            for(int i=0;i<2/dt;i++)
                Check(!sal.Step(dt,100,true,true,.3f,0,ref lever),"dedicated SAL panels only");
            Near(sal.Extension,1,.0001,"30 degree spoiler pair");
            foreach(int side in new[]{-1,1}){
                Near(JetModel.A318Differential(0,side,sal.Extension,.49f*side),.64f*side,.00001,"SAL limited differential");
                Near(JetModel.A318Differential(0,side,0,.49f*side),.49f*side,.00001,"clean differential");
            }
            float clean=JetModel.Lift(.05f,1,0),approach=JetModel.Lift(.05f,1,sal.AerodynamicFraction(0));
            Check(approach<clean&&JetModel.Drag(approach,1,0,1,.05f,type)+sal.ExtraDrag(0)>
                JetModel.Drag(clean,1,0,1,.05f,type),"A318 SAL lift reduction and net drag");
            Near(sal.AerodynamicFraction(1),1,.00001,"no double ground dump");
            foreach(int reason in new[]{0,1,2,3}){
                var abort=sal;
                bool handle=reason!=3;
                Check(!abort.Step(dt,70,reason!=0,reason!=1,reason==2?1:0,0,ref handle)&&
                    !abort.Selected&&!handle&&!abort.Active,"SAL engine, configuration, go-around and lever cancellation");
                Check(abort.InhibitsGuidance,"no guidance engagement while SAL surfaces are retracting");
                for(int i=0;i<2/dt;i++)abort.Step(dt,70,true,true,.3f,0,ref handle);
                Check(!abort.InhibitsGuidance,"release guidance interlock after SAL retraction");
            }
            int standby=0,flare=0;
            string previous="";
            for(float height=42;height>1;height-=6*dt){
                sal.Step(dt,height,true,true,.2f,0,ref lever);
                if(sal.Cue!=previous){
                    if(sal.Cue=="STANDBY")standby++;
                    if(sal.Cue=="FLARE")flare++;
                }
                previous=sal.Cue;
                if(height>26)Check(!sal.Flare,"stay at 30 above 85 ft");
                if(height<20)Near(sal.Extension,8d/30,.001,"automatic 8 degree flare position");
            }
            Check(standby==2&&flare==1,"117/90/63 ft SAL cues");
            Check(!sal.Step(dt,0,true,true,0,1,ref lever)&&sal.Active,"single wheel does not dump lift");
            Check(sal.Step(dt,0,true,true,0,3,ref lever)&&sal.Ground&&!sal.Active,"touchdown transfers to ground spoilers");
            Check(!sal.Step(dt,0,true,true,.4f,3,ref lever)&&!lever&&!sal.Ground,"release ground spoilers on power");
            sal.Select(true,ref lever);
            lever=true;
            Check(!sal.Step(dt,18,true,true,.2f,0,ref lever)&&!sal.Active,"inhibit late first deployment");
        }
        Console.WriteLine("PASS A318-112: 107 seats, 87 trays, 27 drops, CFM56-5B9/P, 27/40 FULL, steep approach and go-around");
    }
    static void CheckXlr()
    {
        const Airliner type=Airliner.A321Xlr;
        Near(JetModel.CalibratedKnots(257.97673f,.78f),272.22852,.001,"quarter ISA pressure CAS");
        Near(JetModel.CalibratedKnots(0,.8f),0,.00001,"vacuum");
        Near(JetModel.CalibratedKnots(13,0),13,.00001,"unavailable Mach fallback");
        for(int k=1;k<=99;k++){
            float m=k*.01f;
            Near(JetModel.CalibratedKnots(m*661.4788f,m),m*661.4788f,.001,"sea level CAS");
        }
        int[] landing={0,218,206,191,180},departure={0,218,201,196,180};
        for(int k=0;k<=4;k++){
            Check(JetModel.XlrVfe(k*.25f,0,0)==landing[k],"XLR approach VFE");
            Check(JetModel.XlrVfe(k*.25f,0,1)==departure[k],"XLR departure VFE");
        }
        Check(JetModel.XlrVfe(.25f,1,0)==260,"XLR slats limit");
        Check(JetModel.XlrSpeedAlert(180,.4f,1,false,1,0,0,3,204.2f)==null,"XLR exact limits");
        Check(JetModel.XlrSpeedAlert(180.01f,.4f,1,false,1,0,0,0,float.PositiveInfinity)=="FLAP VFE","XLR flap speed");
        Check(JetModel.XlrSpeedAlert(180,.4f,1,false,1,0,0,3,204.3f)=="TYRE SPD","XLR tyre speed");
        Check(JetModel.XlrSpeedAlert(221,.4f,.9f,true,0,0,0,0,0)=="GEAR VLO","XLR gear up");
        Check(JetModel.XlrSpeedAlert(221,.4f,.9f,false,0,0,0,0,0)==null,"XLR gear down");
        Check(JetModel.XlrSpeedAlert(251,.4f,.9f,false,0,0,0,0,0)=="GEAR VLO","XLR gear extension limit");
        Check(JetModel.XlrSpeedAlert(250,.68f,1,false,0,0,0,0,0)=="GEAR VLE","XLR gear Mach");
        Check(JetModel.XlrSpeedAlert(281,.65f,1,false,0,0,0,0,0)=="GEAR VLE","XLR extended limit");
        Check(WarningSignal.Select("FLAP VFE",true,true,false,false)==WarningSignal.Cue.Chime,"XLR warning tone");
        Check(WarningSignal.Select("GEAR VLE",true,true,true,false)==WarningSignal.Cue.Silence,"XLR muted cue");
        // Ground contact is sampled every physics tick. Slowing after a
        // landing must not select a departure cam without a lever command.
        for(int wheels=0;wheels<=3;wheels++){
            Check(JetModel.XlrDepartureMode(false,1,2,wheels,3)==(wheels==3),"XLR takeoff gate");
            Check(!JetModel.XlrDepartureMode(false,3,3,wheels,2),"XLR landing rollout");
            Check(!JetModel.XlrDepartureMode(false,4,3,wheels,2),"XLR rollout retract");
        }
        Check(!JetModel.XlrDepartureMode(false,1,2,3,12),"XLR fast selection");
        Check(JetModel.XlrDepartureMode(true,3,2,0,118),"XLR departure retained");
        Check(!JetModel.XlrDepartureMode(true,2,1,0,118),"XLR departure exit");
        var editor=new XlrFuel();
        editor.EditorLoad(27200);
        editor.EditorLoad(XlrFuel.Capacity*.5);
        Near(editor.LeftKg+editor.RightKg,XlrFuel.WingPair,.003,"XLR editor wing refill");
        Near(editor.ForwardKg+editor.RearKg,0,.001,"XLR editor auxiliary reset");
        editor.Offset(54.5f);
        Near(editor.CgPercent,24.38,.03,"XLR half-load CG");
        editor.EditorLoad(0);
        Near(editor.Quantity,0,.0001,"XLR empty editor load");
        editor.EditorLoad(XlrFuel.Capacity);
        Near(editor.Quantity,XlrFuel.Capacity,.0001,"XLR full editor load");

        Check(JetModel.Resolve("A321Xlr",false,false,false)==type&&JetModel.LongBus(type)&&
            JetModel.IsAirbus(type)&&!JetModel.IsCeo(type)&&JetModel.HasSlatsOnly(type)&&
            JetModel.Title(type)=="A321-253NY"&&JetModel.Capacity(type)==184&&
            JetModel.PremiumRows(type)==7&&JetModel.FirstEconomy(type)==16,"A321XLR family");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),16.906,.0001,"XLR wheelbase");
        Near(JetModel.TakeoffThrust(type),286.10,.001,"XLR two LEAP-1A33X");
        Near(JetModel.XlrMct,221.08,.001,"XLR maximum continuous reference");
        int trays=0;
        for(int i=2;i<184;i++){
            int row=i<16?(i-2)/2+1:(i-16)/6+21;
            string letter=i<16?((i&1)==0?"A":"F"):"CDBEAF".Substring((i-16)%6,1);
            Check(JetModel.SeatLabel(type,i)==row.ToString()+letter,"XLR split row numbering");
            Check(JetModel.Seat(type,i,out float x,out float z)&&XlrSeats.Eye(0,.8f,z)&&
                !XlrSeats.Eye(x,.65f,z),"XLR aisle and seat bounds");
            Near(JetModel.SeatYaw(type,i),i<16?(x<0?43:-43):0,.001,"XLR inward suites");
            if(XlrSeats.HasTray(i))trays++;
        }
        Check(trays==150&&JetModel.SeatYaw(Airliner.A321Acf,2)==0,"XLR cabin isolation");
        foreach(float z in new[]{16.02f,2.36f,1.52f,-15.41f})foreach(float side in new[]{-1f,1f})
            Check(XlrSeats.Eye(side*1.35f,.8f,z)&&!XlrSeats.Eye(side*1.49f,.8f,z),"XLR transverse passages");
        int[] dep={0,10,16,23,34},arr={0,10,14,26,34};
        for(int i=0;i<5;i++){
            Near(JetModel.XlrTrailing(i*.25f,0,1),dep[i],.0001,"departure flaps");
            Near(JetModel.XlrTrailing(i*.25f,0),arr[i],.0001,"approach flaps");
            Near(JetModel.HighLift(type,i*.25f,0,1),.25*JetModel.AcfSlat(i*.25f)+.75*dep[i]/34,.0001,"XLR lift schedule");
        }
        Near(JetModel.XlrTrailing(.25f,1),0,.0001,"XLR slats only");
        foreach(float mass in new[]{54.5f,75.6f,79.2f,81.7f,100.1f,101f,101.4f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"XLR gear stroke and support");
            }
            Near(JetModel.XlrClearance+.2f-stroke,.57-.11*(mass-54.5)/(101.4-54.5),.001,"XLR estimated clearance");
            Near(sink,0,.001,"XLR damping");
        }
        Near(XlrFuel.Capacity,6219.084*5,.00001,"XLR five usable tanks");
        var fuel=new XlrFuel();
        fuel.Restore(27200,double.NaN,-1,-1,false,false);
        Near(fuel.Quantity,27200,.001,"invalid save uses part resource");
        fuel.Sync(XlrFuel.Capacity);
        Near(fuel.LeftKg,7690*.785,.001,"XLR left wing");
        Near(fuel.RightKg,fuel.LeftKg,.001,"XLR right wing");
        Near(fuel.CenterKg,8150*.785,.001,"XLR centre");
        Near(fuel.RearKg,12961*.785,.001,"XLR RCT");
        Near(fuel.ForwardKg,3121*.785,.001,"XLR ACT");
        Check(fuel.Offset(54.5f)<0&&fuel.CgPercent>25&&fuel.CgPercent<38,"XLR rearward full fuel shift");
        fuel.Burn(300);
        fuel.Transfer(100,false,true);
        Check(!fuel.CenterTransfer&&!fuel.RearTransfer&&!fuel.ForwardTransfer,"unpowered pumps");
        fuel.Transfer(100,true,false);
        Check(fuel.CenterTransfer&&!fuel.RearTransfer&&!fuel.ForwardTransfer,"ground auxiliary inhibit");
        fuel.Transfer(1,true,true);
        Check(fuel.RearTransfer&&fuel.ForwardTransfer,"auxiliaries to centre");
        Near(fuel.Quantity,XlrFuel.Capacity-1500,.001,"XLR no pump gain");
        var restored=new XlrFuel();
        restored.Restore(fuel.Quantity,fuel.CenterKg,fuel.RearKg,fuel.ForwardKg,fuel.WingPump,fuel.AuxPump);
        restored.Transfer(1,true,true);fuel.Transfer(1,true,true);
        Near(restored.Offset(54.5f),fuel.Offset(54.5f),.00001,"CG continuity after save");
        Near(restored.RearKg,fuel.RearKg,.002,"pump continuity after save");
        restored.Sync(15000);
        Near(restored.Quantity,15000,.00001,"external defuel");
        foreach(float dt in new[]{.02f,.2f,1f}){
            fuel=new XlrFuel();
            fuel.Sync(XlrFuel.Capacity);
            double used=0;
            for(int i=0;i<8000/dt&&fuel.Quantity>.00001;i++){
                fuel.Transfer(dt,true,true);
                double supplied=fuel.AvailableUnits(.84*dt);
                fuel.Burn(supplied);
                used+=supplied*5;
                Check(fuel.LeftKg>=0&&fuel.LeftKg<=6036.66&&fuel.CenterKg>=0&&fuel.CenterKg<=6397.76&&
                    fuel.RearKg>=0&&fuel.ForwardKg>=0&&supplied>0,"XLR no overfill or premature flameout");
            }
            Near(used,XlrFuel.Capacity,.001,"XLR complete drawdown");
            Near(fuel.Offset(54.5f),0,.00001,"XLR dry CG restored");
            Near(fuel.CgPercent,25,.001,"XLR dry reference");
        }
        Console.WriteLine("PASS A321-253NY: 182 passengers, 150 trays, 21 drops, 5 tanks, transfer, CG, save/restore, 3 drawdowns");
    }
    static void CheckNeo19()
    {
        const Airliner type=Airliner.A319Neo;
        Check(JetModel.IsShortBus(type)&&JetModel.IsAirbus(type)&&!JetModel.IsCeo(type)&&
            JetModel.HasSlatsOnly(type)&&!JetModel.CanSelectStairs(type,0,0)&&
            JetModel.Title(type)=="A319-151N"&&JetModel.Capacity(type)==158&&
            JetModel.PremiumRows(type)==0&&JetModel.FirstEconomy(type)==2,"A319neo family");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),11.04,.0001,"A319neo wheelbase");
        Near(JetModel.Center(type),6.176667,.0001,"A319neo reference centre");
        Near(JetModel.TakeoffThrust(type),213.6,.001,"two LEAP-1A24 engines");
        Near(JetModel.DynamicLoad(1.225f,100,type),750.925,.01,"A319neo wing area");
        Near(JetModel.SpanRatio(type)*35.79,35.80,.001,"A319neo sharklet span");
        Check(JetModel.Drag(.85f,0,0,0,.09f,type)<JetModel.Drag(.85f,0,0,0,.09f,Airliner.A319),
            "A319neo induced drag with longer span");
        foreach(var family in new[]{Airliner.A319,type}){
            Near(JetModel.HighLift(family,1,0),1,.0001,"A319 FULL 27/40");
            Near(JetModel.HighLift(family,.75f,0),.25*22/27+.75*20/40,.0001,"A319 CONF 3");
            Near(JetModel.HighLift(family,.25f,0)-JetModel.HighLift(family,.25f,1),.75*10/40,.0001,
                "A319 CONF 1+F to CONF 1");
        }
        Check(!JetModel.AcfSlatsOnly(1,1,false,209)&&JetModel.AcfSlatsOnly(1,1,false,210),"A319neo automatic retraction");
        int trays=0;
        for(int i=2;i<158;i++){
            int row=(i-2)/6;
            Check(JetModel.Seat(type,i,out float x,out float z)&&Neo19Seats.RowOf(i)==row&&
                JetModel.SeatLabel(type,i)==(row+1).ToString()+"CDBEAF"[(i-2)%6],"A319neo economy seat");
            Check(Neo19Seats.Eye(0,1,z+.13f)&&!Neo19Seats.Eye(x,.65f,z),"A319neo aisle bounds");
            Check(Neo19Seats.HasTray(i)==(row!=8&&row!=9&&row!=25),"A319neo exit row and last row tables");
            if(Neo19Seats.HasTray(i))trays++;
        }
        Check(trays==138,"A319neo tables");
        for(int row=1;row<26;row++)Near(Neo19Seats.Row(row-1)-Neo19Seats.Row(row),
            row<=3?.762:row==9?.85:row==10?.82:.7112,.00001,"A319neo pitch");
        foreach(float z in new[]{16.02f,8.23f,7.38f,-4.75f})foreach(float side in new[]{-1f,1f})
            Check(Neo19Seats.Eye(1.35f*side,.8f,z)&&!Neo19Seats.Eye(1.47f*side,.8f,z),"A319neo door and hatch paths");
        // WV055, including the lighter maintenance reference (not the OEW).
        foreach(float mass in new[]{40f,41.625f,60.2609f,60.3f,63.9f,75.5f,75.9f})
        foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,stroke=0;
            for(int i=0;i<8/dt;i++){
                float support=stroke<0?0:JetModel.NormalForce(1,stroke,-sink,type);
                sink+=(9.81f-support/mass)*dt;
                stroke+=sink*dt;
                Check(stroke<.45f&&support>=0,"A319neo gear stroke and support");
            }
            Near(JetModel.Neo19Clearance+.2f-stroke,.56-.095*(mass-40)/35.9,.001,"A319neo nacelle clearance");
            Near(sink,0,.001,"A319neo damping");
        }
        // Solve normal force balance at 6 degrees, then check available
        // along-path force at reference density, no wind, both engines.
        const float rho=1.12f,speed=120;
        float load=JetModel.DynamicLoad(rho,speed,type),thrust=JetModel.TakeoffThrust(type)*rho/1.225f;
        double gamma=Math.PI/30,prior=double.PositiveInfinity;
        foreach(float mass in new[]{60.2609f,75.5f}){
            float lo=0,hi=JetModel.StallAngle(0);
            for(int step=0;step<24;step++){
                float alpha=(lo+hi)*.5f;
                double lift=load*Math.Pow(Math.Cos(alpha),2)*JetModel.Lift(alpha,0,0);
                if(lift+thrust*Math.Sin(alpha)<mass*9.81*Math.Cos(gamma))lo=alpha;
                else hi=alpha;
            }
            float cl=JetModel.Lift(hi,0,0);
            Near(load*Math.Pow(Math.Cos(hi),2)*cl+thrust*Math.Sin(hi),mass*9.81*Math.Cos(gamma),.001,"A319neo climb balance");
            double reserve=thrust*Math.Cos(hi)-load*JetModel.Drag(cl,0,0,0,hi,type)-mass*9.81*Math.Sin(gamma);
            Check(reserve>0&&reserve<prior&&hi<JetModel.StallAngle(0),"A319neo climb reserve decreases with mass");
            prior=reserve;
        }
        Console.WriteLine("PASS A319-151N: 156 seats, 138 trays, 21 drops, 27/40 FULL, LEAP-1A24, 6 deg MTOW reserve {0:F1} kN",prior);
    }
    static void CheckA319()
    {
        const Airliner type=Airliner.A319;
        Check(JetModel.IsCeo(type)&&JetModel.IsAirbus(type)&&JetModel.HasSlatsOnly(type)&&
              JetModel.Title(type)=="A319-112"&&JetModel.Capacity(type)==126&&JetModel.PremiumRows(type)==2,"A319 configuration");
        Near(JetModel.NoseStation(type)-JetModel.MainStation(type),11.04,.0001,"A319 wheelbase");
        Near(JetModel.Center(type),6.176667,.0001,"A319 reference centre");
        Near(JetModel.TakeoffThrust(type),209.06,.001,"CFM56-5B6 takeoff rating");
        Near(JetModel.DynamicLoad(1.225f,100,type),750.925,.01,"A319 wing area");
        Near(JetModel.HighLift(type,1,0),1,.0001,"A319 FULL");
        Check(JetModel.HighLift(type,.25f,1)<JetModel.HighLift(type,.25f,0),"A319 CONF 1 and 1+F");
        Check(JetModel.SeatLabel(type,9)=="2F"&&JetModel.SeatLabel(type,10)=="3C"&&
              JetModel.SeatLabel(type,123)=="21F"&&JetModel.SeatLabel(type,124)=="22E"&&
              JetModel.SeatLabel(type,125)=="22F","A319 seat labels");
        for(int i=2;i<A319Seats.Capacity;i++){
            Check(JetModel.Seat(type,i,out float x,out float z),"A319 assigned seat");
            int row=A319Seats.RowOf(i);
            Check(row>=0&&row<22&&A319Seats.First(row)<=i&&i<A319Seats.First(row+1),"A319 row ownership");
            Check(A319Seats.Eye(0,1,z+.13f)&&!A319Seats.Eye(x,.65f,z),"A319 seat barrier");
            Check(z<(row<2?A319Seats.FrontPartition:A319Seats.Divider)&&
                  z>(x<0?A319Seats.RearLav:A319Seats.RearPartition),"A319 lavatory and aisle clearance");
            if(i>=124)Near(x,i==124?1.054:1.554,.0001,"A319 last two seats on right");
        }
        foreach(float z in new[]{A319Seats.FrontDoor,A319Seats.RearDoor})foreach(float side in new[]{-1f,1f})
            Check(A319Seats.Eye(1.36f*side,1,z)&&!A319Seats.Eye(1.55f*side,1,z),"A319 door crossings");
        Check(!A319Seats.Eye(-.60f,.50f,17.38f)&&A319Seats.Eye(-.60f,.50f,17.46f),"A319 forward lavatory stop");
        for(int k=16520;k<=17460;k++){
            float z=k*.001f;
            Check(A319Seats.Eye(0,JetModel.WalkHeight(1,16.52f,z),z),"A319 cockpit ramp traversal");
        }
        Check(!A319Seats.Eye(0,.8f,-5.4f)&&A319Seats.Eye(0,.8f,-5.12f),"A319 rear stop");
        Check(JetModel.CanSelectStairs(type,14,0)&&!JetModel.CanSelectStairs(type,1,0)&&
              !JetModel.CanSelectStairs(type,0,.001f)&&!JetModel.CanSelectStairs(Airliner.A320Ceo,0,0),"1L stairs selector guard");
        Near(JetModel.LeafStep(0,1,0,5.4f,true),.45,.0001,"1L clearance before stairs");
        Near(JetModel.LeafStep(0,1,0,12,true),1,.0001,"1L full deploy");
        Near(JetModel.LeafStep(1,0,0,6.6f,true),.45,.0001,"1L stairs stow before door");
        Near(JetModel.LeafStep(1,1,0,3,true,true),0,.0001,"unsafe speed forces stow");
        for(int k=0;k<4;k++)Near(JetModel.LeafStep(0,15,k,5,k!=0),1,.0001,"standard leaf duration");
        float[] masses={39.725f,58.729065f,64.4f,73.9f,75.9f};
        float[] clearances={.668f,.668f-.0685f*19.004065f/24.675f,.5995f,.5765f,.5765f-.023f*2/9.5f};
        for(int j=0;j<masses.Length;j++)foreach(float dt in new[]{.01f,.02f,.04f}){
            float sink=1.8f,compression=0;
            for(int i=0;i<8/dt;i++){
                float support=compression<0?0:JetModel.NormalForce(1,compression,-sink,type);
                sink+=(9.81f-support/masses[j])*dt;
                compression+=sink*dt;
                Check(compression<.45f&&support>=0,"A319 gear stroke and support");
            }
            Near(JetModel.A319Clearance+.2f-compression,clearances[j],.001,"A319 clearance versus mass");
            Near(sink,0,.001,"A319 touchdown damping");
        }
        Console.WriteLine("PASS A319-112: 124 passengers, asymmetric 22E/F, CFM56-5B6, 1L stairs and 15 landing drops");
    }
    static void CheckAudio()
    {
        foreach(bool bus in new[]{false,true}){
            foreach(string alert in new[]{"GEAR","STALL"}){
                var cue=WarningSignal.Select(alert,bus,true,false,false);
                var pcm=WarningSignal.Samples(cue);
                Check(pcm.Length>=WarningSignal.Rate/2,"short warning loop");
                Check(cue==(bus?(alert=="GEAR"?WarningSignal.Cue.Chime:WarningSignal.Cue.Cricket):
                                (alert=="GEAR"?WarningSignal.Cue.Horn:WarningSignal.Cue.Shaker)),"warning routing");
                double energy=0,dc=0;
                foreach(var v in pcm){
                    Check(Math.Abs(v)<.9,"invalid audio peak");
                    energy+=v*v;dc+=v;
                }
                Check(energy/pcm.Length>.005&&Math.Abs(dc/pcm.Length)<.005,"silent or offset warning");
                Check(Math.Abs(pcm[0]-pcm[pcm.Length-1])<.15,"warning boundary");
                for(int mask=1;mask<8;mask++)
                    Check(WarningSignal.Select(alert,bus,(mask&1)==0,(mask&2)!=0,(mask&4)!=0)==WarningSignal.Cue.Silence,"mute/ownership/pause");
            }
            foreach(string label in new[]{"CUTOFF","RUN","DOOR","Standby",null})
                Check(WarningSignal.Select(label,bus,true,false,false)==WarningSignal.Cue.Silence,"unintended alert");
        }
        Console.WriteLine("PASS 4 warning waveforms, loop endpoints, gain, 28 inhibition cases and normal annunciations");
    }

    static void Services388()
    {
        var s=new DeckSystems388();
        void Check(bool ok,string name){if(!ok)throw new Exception("A380 services "+name);}
        s.Step(1,0,true,0,true);
        Check(s.GroundSupply&&s.Essential&&!s.FlightReady,"cold ramp");
        for(int i=0;i<12;i++)s.Switch(i);
        s.Step(1,0,true,0,true);
        Check(!s.Essential&&!s.Ac,"dark deck");
        s.Switch(12);s.Switch(13);
        Check(!s.On[13],"APU start interlock");
        s.Switch(3);s.Switch(13);s.Switch(15);
        for(int i=0;i<400;i++)s.Step(.1f,0,true,0,true);
        Check(s.Auxiliary&&s.Ac&&s.Packs,"APU bleed");
        s.Switch(14);
        Check(!s.Ac&&s.Packs,"pneumatic supply independent of generator");
        s.Switch(14);
        foreach(string name in new[]{"ELEC","ENG SHUTDOWN","HYD PRESS","CABIN ALT","OVERSPEED","DOOR","STRUCTURAL"}){
            for(int mask=0;mask<8;mask++){
                var cue=WarningSignal.Select(name,true,(mask&1)==0,(mask&2)!=0,(mask&4)!=0,false,true);
                Check(cue==(mask==0?WarningSignal.Cue.Chime:WarningSignal.Cue.Silence),"A380 alert "+name);
            }
        }
        int doors=0;
        for(int i=0;i<Airbus380.ExitCount;i++){
            int bit=1<<i;
            Check(JetModel.SelectEntry(doors,i,false,16)==doors,"door interlock "+i);
            doors=JetModel.SelectEntry(doors,i,true,16);
            Check((doors&bit)!=0&&JetModel.LeafStep(0,doors,i,6)==1,"door opening "+i);
        }
        Check(doors==65535&&JetModel.SelectEntry(doors,16,true,32)==doors,"all exits");
        for(int i=15;i>=0;i--){
            doors=JetModel.SelectEntry(doors,i,false,16);
            Check(doors==(1<<i)-1&&JetModel.LeafStep(1,doors,i,6)==0,"door closing "+i);
        }
        s.Switch(18);s.Step(3,0,true,0,true);
        Check(s.Green>.99f&&s.Yellow==0,"green electric pump");
        s.Switch(12);s.Step(18,0,false,100,true);
        Check(!s.Ac&&!s.Air,"APU shutdown");
        for(int i=4;i<8;i++)s.Switch(i);
        s.Step(5,15,false,200,true);
        Check(s.FlightReady&&s.Generators==15&&s.Bleeds==15&&!s.GroundSupply,"independent generators");
        for(int i=0;i<4;i++){
            s.Switch(20+i);Check(s.Inhibited==0,"standby fuel pump");
            s.Switch(24+i);Check(s.Inhibited==1<<i,"local feed loss");
            int next=(i+1)%4;
            s.Switch(36+i);s.Switch(36+next);Check(s.Inhibited==0,"crossfeed");
            s.Switch(36+i);s.Switch(36+next);s.Switch(20+i);s.Switch(24+i);
            s.Switch(40+i);Check(s.Inhibited==0,"guard");
            s.Switch(40+i);Check(s.Inhibited==1<<i,"fire isolation");
            s.Switch(40+i);Check(s.Inhibited==0,"fire reset");
        }
        int v;
        int K(int key,bool ap=true)=>s.Key(key,ap,out v);
        void Type(string word,int side){
            foreach(char c in word)K(side*128+(c>='A'?c-'A':26+c-'0'));
        }
        Type("BA380",0);K(38);Type("EGLL",0);K(38);Type("KLAX",0);K(38);
        Check(s.Route[0]=="BA380"&&s.Route[1]=="EGLL"&&s.Route[2]=="KLAX","INIT fields");
        Type("AAA",1);K(128+37);Check(s.Pilot[1].Input=="AA"&&s.Pilot[0].Input=="","independent scratchpad");
        K(44);Type("250",0);Check(K(38,false)==0&&K(38)==2&&v==250,"FCU backup speed");
        K(39);Type("360",0);Check(K(38)==0,"invalid bearing");
        K(37);Check(K(38)==3&&v==36,"FCU backup heading");
        K(39);Type("30000",0);Check(K(38)==4&&v==30000,"FCU backup altitude");
        foreach(int digit in new[]{1,2,1,6,0,0})K(64+(digit==0?10:digit-1));
        Check(K(75)==1&&v==121600,"VHF transfer");
        foreach(int digit in new[]{1,1,8,0,0,1})K(64+(digit==0?10:digit-1));
        Check(K(75)==0,"channel spacing");
        s.Select(4);s.Step(2,15,false,201,true);s.Select(4);s.Step(2,15,false,201,true);
        Check(s.Pilot[0].Time==2&&s.Pilot[1].Time==0,"chronometers");
        s.Rotate(0,-1);s.Rotate(17,1);s.Rotate(14,-1);
        Check(s.Pilot[0].Baro==1012&&s.Pilot[1].Range==3&&s.Pilot[1].Bright[2]==9,"EFIS independence");
        Console.WriteLine("PASS A380 electrical, APU, packs, pumps, crossfeed, 4 guarded isolations, KCCU, FCU, VHF and EFIS");
    }

    static void ServiceChecks777()
    {
        var s=new TwinServices777();
        void Check(bool ok,string label){if(!ok)throw new Exception("777 services "+label);}
        s.Step(1,0,true,true,0);
        Check(s.Bus==3&&s.Hydraulic==2&&s.Air==0,"external power");
        s.Toggle(TwinServices777.Ext);
        s.Step(1,0,true,true,0);
        Check(s.Bus==0&&s.Essential&&!s.Guide,"battery");
        s.Toggle(TwinServices777.Bat);
        s.Toggle(TwinServices777.Apu);
        Check(!s.Essential&&!s.On(TwinServices777.Apu),"unpowered start");
        s.Toggle(TwinServices777.Bat);
        s.Toggle(TwinServices777.Apu);
        s.Step(10,0,true,true,0);
        Check(s.Aux>0&&!s.Ready&&s.Bus==0,"APU transient");
        s.Step(40,0,true,true,0);
        Check(s.Ready&&s.Bus==3&&!s.PackAir,"APU bus");
        s.Toggle(TwinServices777.ApuAir);s.Step(3,0,true,true,0);
        Check(s.PackAir,"auxiliary air");
        s.Step(1,0,true,false,0);
        Check(!s.Ready&&s.Bus==0,"dry");
        s.Step(1000,3,false,true,35000);
        Check(s.Bus==3&&s.Hydraulic==7&&s.Guide&&s.Air==3&&Math.Abs(s.Cabin-7350)<1,"cruise");
        s.Toggle(TwinServices777.LeftGen);s.Step(1,3,false,true,35000);
        Check(s.Bus==3&&s.Generators==2,"bus tie");
        s.Toggle(TwinServices777.TieL);s.Step(1,3,false,true,35000);
        Check(s.Bus==2&&!s.Guide&&!s.StationPower(0)&&s.StationPower(1),"isolate bus");
        s.Toggle(TwinServices777.TieL);s.Toggle(TwinServices777.LeftGen);
        s.Toggle(TwinServices777.RightFwd);s.Step(1,3,false,true,35000);
        Check(s.Cutoff==0,"pump backup");
        s.Toggle(TwinServices777.RightAft);s.Step(1,3,false,true,35000);
        Check(s.Cutoff==2&&s.Generators==1&&!s.Guide,"isolate right");
        s.Toggle(TwinServices777.CrossAft);s.Step(1,3,false,true,35000);
        Check(s.Guide&&s.Cutoff==0&&s.BleedCost(0)==0,"crossfeed");
        s.Toggle(TwinServices777.LeftHeat);
        Check(s.BleedCost(0)>0&&s.BleedCost(1)==0,"engine bleed load");
        s.Toggle(TwinServices777.BleedL);s.Step(1,3,false,true,35000);
        Check(s.BleedCost(0)==0,"left bleed off");
        s.Toggle(TwinServices777.Test);
        var restored=new TwinServices777();
        restored.Restore(s.Save,s.Aux,s.Cabin);
        Check(!restored.On(TwinServices777.Test)&&restored.Cabin==s.Cabin,"restoration");
        s.Step(3,3,false,true,35000);
        Check(!s.On(TwinServices777.Test),"test timeout");
        Console.WriteLine("777 services passed");
    }

    static void ServiceChecks333()
    {
        var a=new Airbus333Services();
        void Check(bool ok,string name){if(!ok)throw new Exception("A330 services "+name);}
        a.Step(3,3,false,true,33000);
        Check(a.CanGuide&&a.Generating==3&&a.Inhibited==0&&a.Bleed&&a.Pressurized,"cruise");
        a.Press(Airbus333Services.Left1);
        Check(a.Inhibited==0,"redundant pump");
        a.Press(Airbus333Services.Left2);
        a.Step(3,3,false,true,33000);
        Check(a.Inhibited==1&&a.Generating==2&&!a.CanGuide&&a.Blue==0,"left side fuel loss");
        a.Press(Airbus333Services.Cross);
        a.Step(3,3,false,true,33000);
        Check(a.Inhibited==0&&a.CanGuide,"crossfeed");
        a.Press(Airbus333Services.Fire1);
        Check(a.Armed!=0&&a.Inhibited==0,"fire guard");
        a.Step(6,3,false,true,33000);
        Check(a.Armed==0&&a.Inhibited==0,"fire timeout");
        a.Press(Airbus333Services.Fire2);
        a.Press(Airbus333Services.Fire2);
        Check(a.Inhibited==2,"fire isolation overrides crossfeed");
        a.Press(Airbus333Services.Fire2);
        a.Press(Airbus333Services.GreenPump);
        a.Press(Airbus333Services.BluePump);
        a.Press(Airbus333Services.YellowPump);
        a.Step(4,3,false,true,33000);
        Check(!a.CanGuide&&a.AC&&a.Yellow==0,"hydraulic loss");
        a.Restore(-1,0);
        a.Press(Airbus333Services.Start);
        Check(!a.On(Airbus333Services.Start),"master interlock");
        a.Press(Airbus333Services.Bat1);
        a.Press(Airbus333Services.Bat2);
        a.Step(4,0,false,true,33000);
        Check(!a.Essential&&!a.Bleed,"unpowered");
        a.Step(4,0,true,true,0);
        Check(a.Essential&&a.AC,"external");
        a.Press(Airbus333Services.Master);
        a.Press(Airbus333Services.Start);
        a.Step(20,0,true,true,0);
        Check(a.Apu>0&&!a.ApuReady,"starting");
        a.Step(24,0,false,true,0);
        Check(a.ApuReady&&a.AC&&!a.Bleed,"APU generation");
        a.Press(Airbus333Services.ApuAir);
        a.Step(1000,0,false,true,33000);
        Check(a.Pressurized&&Math.Abs(a.CabinFeet-7260)<1,"APU pack supply");
        a.Press(Airbus333Services.Test);
        var b=new Airbus333Services();
        b.Restore(a.Saved,a.Apu);
        Check(!b.On(Airbus333Services.Test)&&b.ApuReady&&!b.Battery,"persistence");
        a.Step(3,0,false,false,33000);
        Check(!a.On(Airbus333Services.Test)&&!a.ApuReady&&!a.Pressurized&&a.CabinFeet>7260,"fuel exhausted");
        Console.WriteLine("A330 services passed");
    }

    static void Main()
    {
        CheckInputs();
        ServiceChecks333();
        ServiceChecks777();
        Services388();
        JumboPhysics.Run();
        PassageTests.Run();
        CheckAudio();
        CheckNg();
        CheckSeven();
        CheckSix();
        CheckOriginal();
        CheckCl300();
        CheckCl400();
        CheckCl500();
        CheckCeo();
        CheckA319();
        CheckNeo19();
        CheckXlr();
        CheckA318();
        CheckClassic();
        CheckEr();
        CheckAcf();
        var places=new System.Collections.Generic.HashSet<Tuple<float,float>>();
        int economy=0;
        for(int i=-1;i<=180;i++){
            bool found=MaxEightSeats.Seat(i,out float px,out float pz);
            Check(found==(i>=2&&i<164),"MAX 8 seat range");
            if(!found)continue;
            Check(places.Add(Tuple.Create(px,pz)),"MAX 8 duplicated seat");
            Check(Math.Abs(px)<1.62f&&Math.Abs(px)>.5f&&pz>=-9.06f&&pz<=14.04f,"MAX 8 cabin limits");
            if(i>=14)economy++;
        }
        Check(places.Count==162&&economy==150,"MAX 8 two-class count");
        for(int row=1;row<28;row++)
            Check(MaxEightSeats.Row(row-1)-MaxEightSeats.Row(row)>.775f,"MAX 8 row pitch");
        Near((16.97f-JetModel.Max8Center)/9+8*(1.37f-JetModel.Max8Center)/9,0,1e-5,"MAX 8 static moment");
        Near((16.97f-JetModel.Max9Center)/9+8*(-.2f-JetModel.Max9Center)/9,0,1e-5,"MAX 9 revised static moment");
        Near(JetModel.TakeoffThrust(false,true),249.42,.001,"MAX 8 installed thrust");
        Near(JetModel.MainStation(false,true),1.37,.001,"MAX 8 main axle");
        Near(JetModel.MainStation(false,false),-.20,.001,"MAX 9 main axle");
        for(int z=-1129;z<=1780;z++)Check(JetModel.Max8Eye(0,1,z*.01f),"MAX 8 continuous aisle");
        Check(JetModel.Max8Eye(1.07f,.9f,16.39f)&&JetModel.Max8Eye(-1.07f,.9f,16.03f),"offset forward doors");
        Check(!JetModel.Max8Eye(.48f,.9f,14.96f)&&!JetModel.Max8Eye(.8f,.9f,-9.92f),"MAX 8 partitions");
        Check(JetModel.Capacity(false,true)==164&&JetModel.Capacity(true,false)==176&&JetModel.Capacity(false,false)==180,"airframe manifests");
        Console.WriteLine("PASS: MAX 8 passenger coordinates, pitch, aisle, door and support balance");
        // Each airframe has independent seat and wheel stations.
        var cells=new System.Collections.Generic.HashSet<string>();
        for(int i=0;i<181;i++){
            bool hasSeat=JetModel.Seat(true,i,out float sx,out float sz);
            Check(hasSeat==(i>=2&&i<176),"Airbus seating range");
            if(!hasSeat)continue;
            Check(Math.Abs(sx)<1.6f&&Math.Abs(sx)>.53f&&sz> -7.45f&&sz<15.01f,"Airbus seat inside cabin");
            Check(cells.Add(sx.ToString("F3")+"/"+sz.ToString("F3")),"Airbus unique seat");
        }
        Check(cells.Count==174,"Airbus capacity");
        for(int n=-900;n<=1890;n++)
            Check(JetModel.NeoEye(0,.61f,n/100f),"continuous Airbus walk path");
        Check(!JetModel.NeoEye(0,1,-10)&&!JetModel.NeoEye(.6f,1,12),"Airbus galley and seat stops");
        Near((15.99f-JetModel.NeoCenter)/9+8*(3.35f-JetModel.NeoCenter)/9,0,1e-5,"Airbus static moment");
        Near(JetModel.DynamicLoad(1.225f,100,true),750.925,.01,"Airbus reference area");
        float[] slatAngle={0,18,22,22,27},aftAngle={0,10,15,20,40};
        Check(JetModel.HasSlatsOnly(Airliner.A320Neo),"A320-251N slats-only selection");
        Near(JetModel.NeoTrailing(.25f,1),0,1e-6,"A320-251N trailing retracted in CONF 1");
        Near(JetModel.NeoTrailing(.25f,.5f),5,1e-6,"A320-251N CONF 1 transit");
        Near(JetModel.HighLift(Airliner.A320Neo,.25f,1),.25*18/27,1e-6,"A320-251N slats-only lift");
        Near(JetModel.HighLift(Airliner.A320Neo,.25f,0),.25*18/27+.75*10/40,1e-6,"A320-251N 1+F lift");
        Near(JetModel.HighLift(Airliner.A320Neo,1,1),1,1e-6,"A320-251N FULL lift");
        for(int i=0;i<=100;i++){
            float pos=i*.01f;
            Near(JetModel.NeoTrailing(pos,1),JetModel.A318Trailing(pos,1),1e-5,"LEAP-1A full flap schedule");
            Check(JetModel.NeoTrailing(pos,1)<=JetModel.NeoTrailing(pos,0),"A320-251N slat-only envelope");
        }
        for(int k=0;k<5;k++){
            Near(JetModel.NeoSlat(k*.25f)*27,slatAngle[k],1e-5,"Airbus slats");
            Near(JetModel.NeoTrailing(k*.25f),aftAngle[k],1e-5,"Airbus trailing edge");
        }
        Console.WriteLine("PASS A320neo: 174 seats, walk path, load datum, reference area, slats and flaps");
        CheckCabin();
        CheckCrewChairs();
        CheckFlight();
        Near(JetModel.DragCredit(false,500,140),0,1e-6,"wind delta is additive");
        Near(JetModel.DragCredit(true,500,0),0,1e-6,"zero measured load");
        Near(JetModel.DragCredit(true,500,-20),0,1e-6,"tailwind");
        Near(JetModel.DragCredit(true,500,5),.01,1e-6,"partial body replacement");
        Near(JetModel.DragCredit(true,500,150),.021,1e-6,"protect wing drag");
        Near(JetModel.DragCredit(true,0,10),0,1e-6,"parked replacement");
        Near(JetModel.DragCredit(true,300,float.NaN),0,1e-6,"missing load");
        var map=new SeatMap<string>();
        map.Assign(new[]{"-1","7","7b","1","191","179"},p=>int.Parse(p.TrimEnd('b')));
        Check(map[0]=="-1"&&map[1]=="1"&&map[2]=="7b"&&map[3]=="191"&&map[4]==null&&map[7]=="7"&&map[179]=="179","preserve valid seat numbers");
        map.Assign(new[]{"179"},int.Parse);
        Check(map[7]==null&&map[0]==null&&map[179]=="179"&&map[-1]==null&&map[180]==null,"transfer clears old seats");
        map.Assign(new[]{"179","0","175","176"},int.Parse,176);
        Check(map[0]=="0"&&map[1]=="179"&&map[2]=="176"&&map[175]=="175"&&map[176]==null&&map[179]==null,"transfer to smaller Airbus");
        map.Clear();
        float eyeY=1,eyeZ=16;
        for(int k=0;k<600;k++){
            float nextZ=eyeZ+(k<300?.009f:-.009f);
            eyeY=JetModel.WalkHeight(eyeY,eyeZ,nextZ);
            eyeZ=nextZ;
            Check(JetModel.NeoEye(0,eyeY,eyeZ),"bidirectional walking ramp");
        }
        Near(eyeY,1,.0001,"return to cabin eye height");
        Check(map[179]==null,"no stale seats");
        int[] oldSlots={0,3,5,7,8};
        for(int k=0;k<oldSlots.Length;k++)Check(JetModel.RestoreFlaps(k,false)==oldSlots[k],"legacy flap migration");
        foreach(Airliner id in Enum.GetValues(typeof(Airliner))){
            int slot=JetModel.InitialFlaps(id,-1,false,true);
            float target=JetModel.FlapCommand(id,slot,false);
            Check(id==Airliner.Concorde?slot==0&&target==0:slot>0&&target>=.24f&&target<=.65f,"takeoff setting "+id);
            Check(JetModel.InitialFlaps(id,0,true,true)==0&&JetModel.InitialFlaps(id,0,false,true)==0,"saved clean "+id);
            Check(JetModel.InitialFlaps(id,slot,true,false)==slot&&JetModel.InitialFlaps(id,-1,true,false)==0,"restore detent "+id);
        }
        float[] labels={0,1,2,5,10,15,25,30,40};
        for(int k=0;k<9;k++){
            float t=JetModel.FlapTarget(k);
            Near(JetModel.FlapPosition(t,false),k/8f,1e-6,"lever position");
            Near(JetModel.FlapPosition(t,true),labels[k],1e-5,"flap indication");
            Near(JetModel.Leading(t,true),k==0?0:1,1e-6,"inboard leading edge");
            Near(JetModel.Leading(t,false),k==0?0:k<7?.62:1,1e-5,"slat schedule");
        }
        CheckFlex();
        CheckGear();
        Check(JetModel.EntryMask(-1,true)==15&&JetModel.EntryMask(-1,false)==0,"migrate door commands");
        Check(JetModel.EntryMask(42,false)==10,"ignore high bits");
        for(int mask=0;mask<16;mask++)for(int i=0;i<4;i++){
            int bit=1<<i;
            Check(JetModel.SelectEntry(mask,i,true)==(mask^bit),"one door per command");
            Check(JetModel.SelectEntry(mask,i,false)==(mask&~bit),"must permit closing");
            float t=0;
            for(int tick=0;tick<251;tick++)t=JetModel.LeafStep(t,mask,i,.02f);
            Near(t,(mask&bit)==0?0:1,1e-5,"leaf travel");
            for(int tick=0;tick<251;tick++)t=JetModel.LeafStep(t,0,i,.02f);
            Near(t,0,1e-5,"automatic closure");
        }
        Check(JetModel.SafeDoor(true, 0, 0, 0), "parked");
        Check(!JetModel.SafeDoor(false, 0, 0, 0), "airborne");
        Check(!JetModel.SafeDoor(true, .5, 0, 0), "taxi");
        Check(!JetModel.SafeDoor(true, 0, .5f, 0), "running");
        Check(!JetModel.SafeDoor(true, 0, 0, .5f), "throttle applied");
        Check(JetModel.Lift(.45f, 0, 0) < JetModel.Lift(.25f, 0, 0), "stall");
        Check(JetModel.Lift(0, 1, 0) > JetModel.Lift(0, 0, 0), "flap lift");
        Check(JetModel.Lift(0, 0, 1) < JetModel.Lift(0, 0, 0), "spoiler dump");
        for (int i = -315; i <= 315; i++)
        for (int f = 0; f <= 10; f++)
        {
            float cl = JetModel.Lift(i * .01f, f * .1f, 0);
            Check(Math.Abs(cl) <= 2.48f, "lift envelope");
            Check(JetModel.Drag(cl, f * .1f, 0, 0, i * .01f) > 0, "positive drag");
        }
        float position = 0;
        for (int i = 0; i < 100; i++) position = JetModel.Approach(position, 1, .02f, 4);
        Check(Math.Abs(position - .5f) < .001, "actuator rate");
        Check(JetModel.Approach(position, 0, 12, 4) == 0, "actuator stop");
        Console.WriteLine("PASS: 178 seat coordinates, aisle and deck bounds, axes, air loads, rate damping, thermal power, landing balance and drops, steering, door interlocks, 6941 polar samples, stall, devices, actuator travel");
    }
}
