using UnityEngine;

internal sealed partial class Jet
{
    const int HornEnamel737=0x16141517;
    static void MoveLever737(Transform lever,float target,float dt,float rate)
    {
        var pose=Quaternion.Euler(target,0,0);
        lever.localRotation=Quaternion.RotateTowards(lever.localRotation,pose,dt*rate);
    }
    // Values below zero are for static preview rigs without a controller.
    internal float GearSelection=-1;
    float GearLeverPosition(float travel)=>GearSelection<0?travel:GearSelection;
    void GearLeverPose(Transform handle,float up,float down,float travel)
    {
        if(handle)MoveLever737(handle,Mathf.Lerp(up,down,GearLeverPosition(travel)),
            Application.isPlaying?Time.deltaTime:1,320);
    }
    internal int brakeRequest737=-1;
    internal static float BrakeAngle737(int gate)=>gate<=0?29:gate==1?13:gate==2?-16:-39;
    internal bool SelectorEnds(Switch key,out Vector3 forward,out Vector3 aft)
    {
        forward=aft=Vector3.zero;
        bool flap=key.action==Command.FlapUp||key.action==Command.FlapDown;
        if(!key.moving)return false;
        var arm=key.center-key.pivot;
        var pivot=key.shift+key.moving.localPosition;
        float first,last;
        if(key.action==Command.DragThrottle){
            first=concorde?-26:jumbo?-19:b777||dreamliner?-14:a333||a388||b767||sevenFiftySeven?0:neo?-32:-31;
            last=concorde?34:jumbo?28:b777||dreamliner?23:a333?29:a388?31:b767?33:sevenFiftySeven?32:neo?36:32;
        }else if(!flap&&key.action!=Command.Spoilers)return false;
        else if(b777||dreamliner){
            arm.z=0;
            first=HandleAngle777(flap,0);
            last=HandleAngle777(flap,flap?StandNotches.Length-1:3);
        }else if(a388){first=62;last=-23;}
        else if(a333||b767){first=0;last=flap||b767?-38:-41;}
        else{
            arm.z=0;
            first=jumbo?(flap?32:31):neo?36:flap?32:29;
            last=jumbo?(flap?-32:-28):neo?-36:flap?-36:-39;
        }
        forward=pivot+Quaternion.Euler(first,0,0)*arm;
        aft=pivot+Quaternion.Euler(last,0,0)*arm;
        return true;
    }
    Transform[] trim737,disc737;
    float[] trimEnd737,disconnectEnd737,thumb737;
    internal void Thumb737(int station,int step)
    {
        if((uint)station>=2||trim737==null)return;
        if(step==0)disconnectEnd737[station]=Time.unscaledTime+.16f;
        else{thumb737[station]=step;trimEnd737[station]=Time.unscaledTime+.18f;}
    }
    void HornMotion737(int station,float dt)
    {
        if(trim737==null||!trim737[station])return;
        if(!Application.isPlaying)dt=1;
        float now=Time.unscaledTime;
        var trim=trim737[station];
        var q=Quaternion.Euler(now<trimEnd737[station]?-22*thumb737[station]:0,0,0);
        trim.localRotation=Quaternion.RotateTowards(trim.localRotation,q,dt*300);
        var push=disc737[station];
        var p=push.localPosition;
        p.z=Mathf.MoveTowards(p.z,now<disconnectEnd737[station]?-.045f:-.0492f,.075f*dt);
        push.localPosition=p;
    }
    void HornKeys737(int station,Vector3 hub)
    {
        if(trim737==null){
            trim737=new Transform[2];disc737=new Transform[2];
            thumb737=new float[2];trimEnd737=new float[2];disconnectEnd737=new float[2];
        }
        int s=station==0?-1:1;
        var wheel=yokes[station];
        var pin=hub+V(.151f*s,.182f,-.029f);
        CastPanel(0x171b20,pin+V(0,-.001f,.003f),V(.047f,.057f,.045f),Quaternion.Euler(-10,0,0),.006f);
        Box(Guard,pin-V(0,0,.0198f),V(.039f,.045f,.003f));
        var socket=hub+V(.139f*s,.135f,-.034f);
        Rod(HornEnamel737,socket+V(.036f*s,.004f,.022f),socket,.0195f,30);
        Rod(0x1f2225,socket,socket-V(0,0,.011f),.016f,24);
        Rod(0x686868,socket-V(0,0,.011f),socket-V(0,0,.012f),.0118f,24);
        CastPanel(0x1c1f22,pin+V(-.003f*s,-.030f,-.018f),V(.029f,.013f,.009f),Quaternion.identity,.002f);
        Legend("A/P",pin+V(-.003f*s,-.0305f,-.0228f),.0054f,0xd7d5ce);
        var push=hub+V(.139f*s,.135f,-.0492f);
        Hot(Command.YokeRelease,"Autopilot disconnect",push,V(.031f,.031f,.024f),wheel,station);
        Hot(Command.YokeTrim,"Paired pitch trim",pin-V(0,0,.025f),V(.048f,.044f,.029f),wheel,station);
        disc737[station]=Begin("737 disconnect "+station,wheel,push,hub);
        int color=vintage?0x18181a:0xb32821;
        Rod(color,push+V(0,0,.007f),push-V(0,0,.004f),.0105f,28);
        Rod(color,push-V(0,0,.004f),push-V(0,0,.0055f),.0095f,28);
        trim737[station]=Begin("737 coupled thumb switches "+station,wheel,pin,hub);
        for(int k=-1;k<=1;k+=2){
            var t=pin+V(k*.0094f,0,-.024f);
            Rod(0x333434,t+V(0,0,.018f),t,.006f,16);
            CastPanel(0x343436,t,V(.0164f,.034f,.016f),Quaternion.identity,.003f);
            for(int line=-2;line<=2;line++){
                var p=t+V(0,line*.0051f,-.0077f);
                Rod(0x58585a,p-V(.0065f,0,0),p+V(.0065f,0,0),.001f,8);
            }
        }
    }
    void Clip737(Vector3 hub)
    {
        var p=hub+V(0,.075f,-.055f);
        CastPanel(0x16171a,p,V(.106f,.217f,.018f),Quaternion.identity,.007f);
        CastPanel(0x282a2b,p-V(0,.004f,.0102f),V(.097f,.186f,.002f),Quaternion.identity,.003f);
        const int print=0xdddccd;
        float z=p.z-.0116f;
        void Text(string label,float y,float size=.0052f)=>Legend(label,V(p.x,p.y+y,z),size,print);
        Text("BEFORE TAKEOFF",.074f,.0067f);
        Text("DOORS     CLOSED",.060f);
        Text("FLAPS        SET",.050f);
        Text("STAB TRIM    SET",.040f);
        Text("LIGHTS        ON",.030f);
        Text("AFTER TAKEOFF",.014f,.0067f);
        Text("GEAR          UP",0);
        Text("FLAPS         UP",-.010f);
        Text("LANDING",-.026f,.0067f);
        Text("SPEED BRAKE  ARM",-.040f);
        Text("GEAR        DOWN",-.050f);
        Text("FLAPS        SET",-.060f);
        Text(maxPanel?(max8?"737-8":"737-9"):clSeries?ClModel:NgModel,-.080f,.0063f);
        foreach(float y in new[]{.068f,.008f,-.032f,-.069f})
            Box(print,V(p.x,p.y+y,z),V(.083f,.00055f,.0004f));
        var bar=p+V(0,.095f,-.015f);
        CastPanel(0x16171a,bar,V(.070f,.022f,.011f),Quaternion.Euler(-9,0,0),.004f);
        Rod(0x464646,bar-V(.033f,0,.006f),bar+V(.033f,0,-.006f),.0056f,18);
        for(int s=-1;s<=1;s+=2){
            Fastener(bar+V(.041f*s,.002f,.004f),.0036f);
            Fastener(bar+V(.026f*s,-.005f,-.009f),.0019f);
        }
    }
}
