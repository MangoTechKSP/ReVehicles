using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // All controls are indexed by the hit that picked them. Duplicate actions,
    // e.g. the two AP disconnects, must never animate the other pilot's key.
    sealed class KeySheet
    {
        internal Mesh surface;
        internal List<Vector3> points;
        // One finger can depress only one key at a time. Save only its
        // original span so many partial returns cannot drift at high Z.
        Vector3[] baseline;
        internal int capacity=4;
        internal void Attach(Mesh mesh,List<Vector3> source)
        {
            surface=mesh;
            points=new List<Vector3>(source);
            baseline=new Vector3[capacity];
            surface.MarkDynamic();
        }
        internal void Translate(int start,int count,Vector3 delta,bool capture)
        {
            for(int k=0;k<count;k++){
                if(capture)baseline[k]=points[start+k];
                points[start+k]=baseline[k]+delta;
            }
            surface.SetVertices(points);
        }
    }
    sealed class Plunger
    {
        internal KeySheet sheet;
        internal Vector3 axis,home;
        internal Transform part;
        internal int first,count,lamp=-1;
        internal float travel;
        internal void Place(float amount,KeySheet annunciators)
        {
            if(part)part.localPosition=home+axis*amount;
            else{
                Vector3 delta=axis*amount;
                sheet.Translate(first,count,delta,travel==0);
                if(lamp>=0)annunciators.Translate(lamp,4,delta,travel==0);
            }
            travel=amount;
        }
    }
    sealed class DialCap
    {
        internal Transform part;
        internal Vector3 axis;
        internal float goal,angle;
        internal bool geared;
    }
    sealed class ConsoleHardware
    {
        internal readonly Dictionary<int,Plunger> keys=new Dictionary<int,Plunger>();
        internal readonly Dictionary<int,DialCap> encoders=new Dictionary<int,DialCap>();
        internal readonly List<Action> faces=new List<Action>();
        internal readonly List<Action<Transform>> rotors=new List<Action<Transform>>();
        internal readonly Dictionary<Vector3,Plunger> lenses=new Dictionary<Vector3,Plunger>();
        internal readonly KeySheet atlas=new KeySheet();
        internal Plunger active;
        internal int key=-1;
        internal float dwell;
    }
    ConsoleHardware motion;
    ConsoleHardware ConsoleMotion=>motion??(motion=new ConsoleHardware());
    KeySheet writingSheet;

    void MovingKey(Vector3 p,float w,float h,string text,int paint,float tilt,int lamp)
    {
        var q=Quaternion.Euler(tilt,0,0);
        var cap=new Plunger{axis=q*Vector3.forward*.0038f};
        ConsoleMotion.keys.Add(switches.Count,cap);
        if(lamp>=0){
            var lens=p+q*V(0,h*.27f,-.0112f);
            cap.lamp=-2;
            motion.lenses.Add(lens,cap);
            Lamp388(lens,w*.75f,h*.16f,tilt,lamp);
        }
        motion.faces.Add(()=>{
            cap.sheet=writingSheet;
            cap.first=vertices.Count;
            CastPanel(paint,p+q*V(0,0,-.005f),V(w,h,.011f),q,.0021f);
            float size=Mathf.Min(.0125f,h*.42f,w*1.02f/Mathf.Max(1,text.Length));
            Legend(text,p+q*V(0,lamp<0?0:-h*.119f,-.0109f),size,Ink388,tilt);
            cap.count=vertices.Count-cap.first;
            writingSheet.capacity=Math.Max(writingSheet.capacity,cap.count);
        });
    }

    void RedPlunger(Transform parent,Vector3 p,Vector3 normal,float radius,Command cmd,string name,int channel)
    {
        normal.Normalize();
        Rod(0x12161a,p-normal*.015f,p-normal*.003f,radius*1.39f,28);
        Rod(0x797974,p-normal*.004f,p-normal*.002f,radius*1.17f,28);
        Rod(0x201f21,p-normal*.003f,p-normal*.0015f,radius*1.08f,28);
        var cap=new Plunger{axis=-normal*.0048f,home=p-parent.localPosition};
        ConsoleMotion.keys.Add(switches.Count,cap);
        motion.rotors.Add(_=>{
            cap.part=Begin(name+" release",parent,p,parent.localPosition);
            bool dark=b777&&cmd==Command.Mode777||dreamliner&&cmd==Command.Thrust789;
            Rod(dark?0x222328:0x992422,p-normal*.008f,p+normal*.004f,radius,28);
            Rod(dark?0x3a4042:0xde3931,p+normal*.0038f,p+normal*.0061f,radius*.94f,28);
            Rod(dark?HornEnamel737:0xc22b24,p+normal*.006f,p+normal*.0069f,radius*.81f,28);
        });
        Hot(cmd,name,p+normal*.002f,Vector3.one*(2*radius+.012f),parent,channel);
    }

    void MovingRotor(Vector3 p,Vector3 axis,Action draw)
    {
        int index=switches.Count;
        var dial=new DialCap{axis=axis};
        ConsoleMotion.encoders.Add(index,dial);
        motion.rotors.Add(deck=>{
            dial.part=Begin(switches[index].name+" encoder",deck,p);
            draw();
        });
    }

    void AssembleConsole(Transform parent)
    {
        Flush();
        if(motion==null)return;
        int batch=0;
        foreach(var make in motion.faces){
            if(writingSheet==null||vertices.Count>22500){
                Begin("Moving key faces "+(++batch),parent,Vector3.zero);
                writingSheet=new KeySheet();
            }
            make();
        }
        Flush();
        writingSheet=null;
        foreach(var make in motion.rotors)make(parent);
        Flush();
        motion.faces.Clear();
        motion.rotors.Clear();
        MoveConsole(-1,1);
    }

    internal bool HasEncoder(int target)=>motion!=null&&motion.encoders.ContainsKey(target);

    internal void PushConsole(int target)
    {
        if(motion==null||!motion.keys.TryGetValue(target,out var cap))return;
        if(motion.active!=null&&motion.active!=cap)motion.active.Place(0,motion.atlas);
        motion.active=cap;
        motion.key=target;
        motion.dwell=.105f;
        if(cap.travel!=1)cap.Place(1,motion.atlas);
    }

    internal void TurnConsole(int target,int sign)
    {
        if(motion==null||!motion.encoders.TryGetValue(target,out var dial)||dial.geared)return;
        // Positive input turns clockwise when looking forward along the ray.
        dial.goal=Mathf.Repeat(dial.goal+(switches[target].action==Command.Dial777?13.85f:-18)*sign,360);
    }
    bool IndexedDial(Switch key,out float angle)
    {
        angle=0;
        int n=key.channel;
        if(key.action!=Command.Dial333&&key.action!=Command.Rotary388)return false;
        if(n==2||n==3||n==16||n==17){
            var s=(a333?avionics333.Pilot:systems388.Pilot)[n%2];
            angle=n<4?(1-s.Mode)*45:(3-s.Range)*30;
            return true;
        }
        if(a388&&n>=4&&n<=6){angle=125-25*systems388.Lighting[n-4];return true;}
        if(a333&&(n==20||n==21)){angle=154-28*avionics333.Brightness[n-18];return true;}
        return false;
    }

    internal bool ReleasingKey=>motion?.active!=null;
    internal void MoveConsole(int held,float dt)
    {
        if(motion==null)return;
        if(motion.active!=null){
            motion.dwell-=dt;
            if(held!=motion.key&&motion.dwell<=0){
                float value=Mathf.Max(0,motion.active.travel-18*dt);
                motion.active.Place(value,motion.atlas);
                if(value==0){motion.active=null;motion.key=-1;}
            }
        }
        foreach(var item in motion.encoders){
            var d=item.Value;
            d.geared=IndexedDial(switches[item.Key],out float angle);
            if(d.geared)d.goal=angle;
            if(d.angle==d.goal)continue;
            d.angle=d.geared?Mathf.MoveTowards(d.angle,d.goal,dt*570):Mathf.MoveTowardsAngle(d.angle,d.goal,dt*570);
            d.part.localRotation=Quaternion.AngleAxis(d.angle,d.axis);
        }
        if(a388)MoveLighting388(dt);
    }
}
