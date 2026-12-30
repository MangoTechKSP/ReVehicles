using System;

// Standalone checks against the 747-400 passenger model. No Unity objects or
// previously initialised flight state are required.
internal static class JumboPhysics
{
    static void Check(bool ok,string label)
    {
        if(!ok)throw new InvalidOperationException("747-400: "+label);
    }
    static void Near(double actual,double expected,double tolerance,string label)
    {
        Check(Math.Abs(actual-expected)<=tolerance,label);
    }

    static void Ground()
    {
        Near(JumboModel.Area,524.902176,.0001,"wing reference area");
        Near(JumboModel.Fuel*5,170224.895,.00001,"tank litres to mass");
        Check(JumboModel.Dry+40.2+JumboModel.Fuel*.005<JumboModel.MTOW,
            "400 passengers and two pilots, 100 kg each, full tanks");
        Check(JumboModel.MZFW+JumboModel.Fuel*.005>JumboModel.MTOW,
            "maximum structural payload requires a fuel reduction");
        float total=0,vertical=0,pitch=0,roll=0;
        float[] z={27.585f,3.515f,3.515f,.445f,.445f};
        float[] x={0,-5.50f,5.50f,-1.92f,1.92f};
        for(int i=0;i<5;i++){
            float share=JumboModel.Share(i);
            Check(share>0&&share*JumboModel.MTW<=(i==0?29f:92.8f),"maximum ramp strut load");
            float force=JumboModel.NormalForce(share,.31f,0);
            total+=share;
            vertical+=force;
            pitch+=force*(z[i]-JumboModel.Center);
            roll+=force*x[i];
        }
        Near(JumboModel.WingZ,z[1],.00001,"wing gear station");
        Near(JumboModel.BodyZ,z[3],.00001,"body gear station");
        Near(JumboModel.Center,3.77235,.00001,"loaded reference station");
        Near(total,1,1e-6,"five contact shares");
        Near(vertical,397.8*9.81,.002,"maximum taxi equilibrium");
        Near(roll,0,.001,"static roll equilibrium");
        Near(pitch,0,.015,"static pitch equilibrium");
        Near(JumboModel.NormalForce(1,.09f,0),179.751*9.81,.002,"light strut reference");
        Near(JumboModel.NormalForce(1,0,-6),0,1e-6,"no compression, no support");
        Near(JumboModel.NormalForce(1,.08f,4),0,1e-6,"damper cannot pull down");
        float prior=0;
        for(int n=1;n<=50;n++){
            float f=JumboModel.NormalForce(1,n*.01f,0);
            Check(f>prior,"positive spring stiffness through bump stop");
            Check(JumboModel.NormalForce(1,n*.01f,-1)>f,"compression damping");
            prior=f;
        }
        Near(JumboModel.Steer(0,1,0),70,1e-5,"full nose steering");
        Near(JumboModel.Steer(4,1,0),-13,1e-5,"opposite body steering");
        Near(JumboModel.Steer(3,-20f/70,0),0,.00001,"body steering dead band");
        Check(Math.Abs(JumboModel.Steer(3,1,0))<13,"turn centre closer to inside truck");
        for(int n=-40;n<=40;n++){
            float command=n/40f;
            Near(JumboModel.Steer(1,command,0),0,0,"wing truck fixed in yaw");
            Near(JumboModel.Steer(2,command,0),0,0,"opposite wing truck fixed in yaw");
            Near(JumboModel.Steer(3,command,0),-JumboModel.Steer(4,-command,0),1e-5,
                "turn direction swaps the inner and outer trucks");
            Near(JumboModel.Steer(4,command,12),0,0,"body gear locked on runway");
            Check(JumboModel.Steer(3,command,0)*command<=0,"countersteer direction");
        }
    }

    static void HighLift()
    {
        int[] vfe={0,280,260,240,230,205,180};
        float[] degrees={0,0,5,10,20,25,30};
        for(int i=0;i<7;i++){
            float flap=JumboModel.FlapTarget(i);
            Near(flap,i/6.0,1e-6,"lever travel");
            Near(JumboModel.FlapPosition(flap),degrees[i],1e-5,"trailing element detent");
            Near(JumboModel.Leading(flap,true),i>0?1:0,1e-6,"inboard and midspan groups");
            Near(JumboModel.Leading(flap,false),i>1?1:0,1e-6,"outboard leading edge");
            Near(JumboModel.Vfe(flap),vfe[i],0,"operational placard, not design speed");
            if(i==0)continue;
            Check(JumboModel.SpeedAlert(vfe[i],.54f,0,true,flap,0,0)==null,"limit inclusive");
            Check(JumboModel.SpeedAlert(vfe[i]+1,.54f,0,true,flap,0,0)=="FLAP VFE","flap overspeed");
            Near(JumboModel.Vfe(flap-.001f),vfe[i],0,"no premature clearance on retraction");
        }
        float lastLift=0,lastDrag=0;
        for(int k=0;k<=180;k++){
            float travel=k/180f;
            float alpha=JumboModel.StallAngle(travel);
            float peak=JumboModel.Lift(alpha,travel,0);
            float cl=JumboModel.Lift(.06f,travel,0);
            float drag=JumboModel.Drag(cl,travel,0,0,.06f);
            Near(peak,JumboModel.MaxLift(travel),.00001,"stall boundary");
            Near(JumboModel.TrimAlpha(cl,travel),.06,.00001,"inverse lift curve");
            Check(JumboModel.Lift(alpha+.06f,travel,0)<peak,"post-stall unloading");
            Check(JumboModel.Lift(.06f,travel,1)<.35f*cl,"lift dump");
            Check(cl>lastLift&&drag>lastDrag,"continuous flap lift and drag progression");
            Check(JumboModel.Drag(cl,travel,0,1,.06f)>drag,"extended gear drag");
            lastLift=cl;lastDrag=drag;
        }
        Check(JumboModel.SpeedAlert(205,.35f,1,false,0,0,205)==null,"airborne tyre inhibition");
        Check(JumboModel.SpeedAlert(165,.3f,1,false,0,1,-205)=="TYRE SPD","loaded wheel ground speed");
        Check(JumboModel.SpeedAlert(271,.59f,.5f,false,0,0,0)=="GEAR VLO","extension limit");
        Check(JumboModel.SpeedAlert(260,.83f,.5f,true,0,0,0)=="GEAR VLO","retraction Mach");
        Check(JumboModel.SpeedAlert(321,.68f,1,false,0,0,0)=="GEAR VLE","extended gear limit");
        Check(JumboModel.SpeedAlert(260,.83f,1,false,0,0,0)=="GEAR VLE","extended gear Mach");
        Check(JumboModel.SpeedAlert(365,.92f,0,true,0,0,0)==null,"clean envelope edge");
        Check(JumboModel.SpeedAlert(366,.74f,0,true,0,0,0)=="OVERSPEED","VMO");
        Check(JumboModel.SpeedAlert(290,.93f,0,true,0,0,0)=="OVERSPEED","MMO");
    }

    static void Engines()
    {
        float[] spool=new float[4];
        for(int step=0;step<1200;step++){
            for(int i=0;i<4;i++){
                float n=JumboModel.Spool(i,spool[i],true,1,.02f);
                Check(n>=spool[i]-.000001f&&n<=1,"bounded spool-up");
                spool[i]=n;
            }
            Near(spool[0],spool[3],1e-6,"symmetric outboard acceleration");
            Near(spool[1],spool[2],1e-6,"symmetric inboard acceleration");
            if(step==300)Check(spool[0]<spool[1]&&spool[1]<.18f,"independent starter transients");
        }
        float yaw=0,thrust=0;
        double demand=0;
        for(int i=0;i<4;i++){
            Near(spool[i],1,.002,"takeoff spool");
            float f=JumboModel.EngineThrust(1,1.225f);
            thrust+=f;
            yaw-=JumboModel.EngineX(i)*f;
            demand+=JumboModel.FuelDemand(f,.02f);
        }
        Near(thrust,1011.88145,.001,"installed four-engine takeoff thrust");
        Near(JumboModel.Mct,840.35803,.001,"maximum continuous rating");
        Near(yaw,0,.002,"balanced yaw moment");
        Near(JumboModel.FuelFlow(demand/4,.02f),thrust*.25*.01225*3600,.01,"kg/h per engine");
        Check(JumboModel.EngineThrust(1,0)==0&&JumboModel.FuelDemand(0,1)==0,"no thrust in vacuum");
        Check(JumboModel.EngineThrust(1,.38f,.85f)<.4f*thrust/4,"cruise thrust lapse");
        float survivor=spool[1];
        for(int tick=0;tick<1000;tick++)spool[0]=JumboModel.Spool(0,spool[0],false,1,.02f);
        Check(spool[0]<.02f&&spool[1]==survivor,"isolated shutdown and spool coast");
        float missingPort=yaw+JumboModel.EngineX(0)*thrust/4;
        Check(missingPort<0&&JumboModel.YawMoment(1,0,0,1)*JumboModel.DynamicLoad(1.225f,125)>-missingPort,
            "port outboard failure yaws left, opposite rudder has cruise authority");
        float once=JumboModel.Spool(2,0,true,.75f,14);
        float split=JumboModel.Spool(2,JumboModel.Spool(2,0,true,.75f,7),true,.75f,7);
        Near(once,split,1e-5,"step crossing starter threshold");
    }

    static void Flight()
    {
        // Approximate engineering checks, not dispatch speeds. Use a 1-g
        // reference condition and solve the same polar the controller flies.
        Near(JumboModel.DynamicLoad(1.225f,100),3215.0258,.01,"qS in kN");
        float q=JumboModel.DynamicLoad(1.225f,85);
        float flap=JumboModel.FlapTarget(4);
        float alpha=JumboModel.TrimAlpha(JumboModel.MTOW*9.81f/q,flap);
        Check(alpha>.11f&&alpha<.18f&&alpha<JumboModel.StallAngle(flap),"heavy rotation envelope");
        // With the nose unloaded and the body still level, the four equally
        // sprung mains carry the residual reaction about their mean station.
        float main=(JumboModel.WingZ+JumboModel.BodyZ)*.5f;
        float residual=JumboModel.MTOW*9.81f-q*JumboModel.Lift(0,flap,0);
        float noseUp=-q*JumboModel.PitchMoment(1,0,0,10f/85);
        Check(noseUp>residual*(JumboModel.Center-main+5.48f*.012f),"heavy rotation moment margin");
        float landingStall=(float)Math.Sqrt(JumboModel.MLW*9.81f/
            (JumboModel.DynamicLoad(1.225f,1)*JumboModel.MaxLift(1)))*1.9438445f;
        Check(landingStall>109&&landingStall<123,"landing mass stall reference");
        float cruise=JumboModel.DynamicLoad(.38f,252);
        float cl=320*9.81f/cruise;
        float trim=JumboModel.TrimAlpha(cl,0);
        float drag=cruise*JumboModel.Drag(cl,0,0,0,trim,.85f);
        Check(drag>155&&drag<225&&drag<4*JumboModel.EngineThrust(1,.38f,.85f),
            "level cruise power reserve");
        Check(cruise*JumboModel.Drag(cl,0,0,0,trim,.94f)>drag+50,"transonic drag rise");
        Check(JumboModel.RollMoment(1,0,0)<0&&JumboModel.PitchMoment(1,0,0,0)<0&&
            JumboModel.YawMoment(1,0,0,1)>0,"control moment directions");
        Check(JumboModel.RollMoment(0,.2f,.1f)<0&&JumboModel.PitchMoment(0,0,-.1f,.2f)>0&&
            JumboModel.YawMoment(0,0,.1f,.2f)<0,"body rate damping");
        foreach(float dt in new[]{.01f,.02f,.1f,.2f}){
            float l=0,r=0,vl=0,vr=0,weight=JumboModel.MTOW*9.81f,peak=0;
            for(int i=0;i<8/dt;i++){
                JumboModel.WingStep(ref l,ref r,ref vl,ref vr,weight,0,dt);
                Near(l,r,1e-6,"symmetric bending");
                peak=Math.Max(peak,r);
            }
            Near(l,2.25824,.001,"heavy one-g reference");
            Check(peak>2.8f&&peak<3.1f,"damped bending transient");
            for(int i=0;i<6/dt;i++)JumboModel.WingStep(ref l,ref r,ref vl,ref vr,weight,-6500,dt);
            Check(l>r+.50f,"right roll loads port wing");
            for(int i=0;i<8/dt;i++)JumboModel.WingStep(ref l,ref r,ref vl,ref vr,0,0,dt);
            Near(l,0,.001,"ground reference restored");
            Near(r,0,.001,"starboard ground reference restored");
        }
    }

    internal static void Run()
    {
        Ground();
        HighLift();
        Engines();
        Flight();
    }
}
