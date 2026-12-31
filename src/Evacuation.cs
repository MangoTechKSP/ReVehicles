using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Reference the fixed door opening rather than the moving leaf.
    internal Vector3 EntrySill(int index)
    {
        if(concorde)return SkinC(ConcordeSystems.Side(index),ConcordeSystems.Exit(index),SillC(index));
        if(a333)return EntrySill333(index);
        if(a388)return EntrySill388(index);
        if(dreamliner)return EntrySill789(index);
        if(b777)return EntrySill77w(index);
        if(b767)return Skin763(ExitSide763(index),ExitStation763(index),Boeing767.Sill(index));
        if(sevenFiftySeven)return Skin757(DoorSide757(index),DoorStation757(index),DoorSill757(index));
        if(!jumbo)return Skin(index<2?-1:1,DoorStation(index),-.25f);
        float z=JumboExitZ(index);
        return V(JumboExitSide(index)*JumboWidth(intercontinental?Intercontinental.ReferenceStation(JumboDatum-z):JumboDatum-z,-.48f),-.48f,z);
    }
    void DirectEvacLayout()
    {
        var ports=new EvacExit[a388?Airbus380.ExitCount:concorde?ConcordeSystems.Doors.Length:a333||dreamliner?8:b777?ExitCount777:b767?ExitCount763:sevenFiftySeven?Doors757.Length:4];
        for(int i=0;i<ports.Length;i++){
            var p=EntrySill(i);
            float ground=a388?Airbus380.Ground:concorde?ConcordeSystems.Ground:a333?Airbus333.Ground:dreamliner?DreamlinerGround:b777?Boeing777.Ground:b767?Boeing767.Ground:sevenFiftySeven?Boeing757.Ground:neo?-3.80f:-3.20f;
            int side=a388?Airbus380.Side(i):concorde?ConcordeSystems.Side(i):a333?Airbus333.Side(i):dreamliner?Boeing789.Side(i):b777?ExitSide777(i):b767?ExitSide763(i):sevenFiftySeven?DoorSide757(i):i<2?-1:1;
            if(concorde){
                ports[i]=new EvacExit(p,side,ground,1.44f*(p.y-ground),i==4||i==5?.45f:0,singleLane:true);
                continue;
            }
            if(a388){
                bool wing=i==5||i==8||i==11||i==14;
                float drop=p.y-ground;
                ports[i]=new EvacExit(p,side,ground,1.52f*drop+(wing?2.41f:0),wing?0:.55f,
                    wing,wingEdge:Airbus380.Upper(i)?-6.72f:-8.10f,wingStart:4.8f,outboardGain:wing?4.24f:0);
                continue;
            }
            if(a333){
                bool narrow=Airbus333.Overwing(i);
                float length=narrow?7.37f:i==4||i==6?7.49f:9.55f;
                float drop=p.y-ground;
                float reach=Mathf.Sqrt(Mathf.Max(1,length*length-drop*drop));
                float slideSweep=narrow?-1.82f:i==4||i==6?.96f:(i&1)==0?.51f:-.47f;
                ports[i]=new EvacExit(p,side,ground,reach,slideSweep,singleLane:narrow);
                continue;
            }
            if(dreamliner){
                float sweep=i==4||i==6?2.14f:i==5||i==7?-1.63f:(i&1)==0?.66f:-.56f;
                ports[i]=new EvacExit(p,side,ground,(DualSlide789(i)?1.64f:1.49f)*(p.y-ground),sweep,
                    singleLane:!DualSlide789(i));
                continue;
            }
            if(b777&&WingExit777(i)){
                float station=short777?37.77f:33.84f;
                ports[i]=new EvacExit(V(side*3.47f,.051f,Z777(station)),
                    side,ground,17.75f,0,true,-7.34f,1.50f,7.10f);
                continue;
            }
            if(b767&&i>=4){
                ports[i]=new EvacExit(V(side*2.84f,.20f,short767?Z763(20.16f):Boeing767.Z(23.22f)),
                    side,ground,11.10f,0,true,-2.48f,2.84f,5.45f);
                continue;
            }
            if(long757&&i>=8){
                // The two hatches above each wing lead to a common escape
                // slide. Its girt and run-out align with the trailing edge.
                ports[i]=new EvacExit(V(side*2.34f,.16f,Boeing757Long.Z(25.59f)),
                    side,ground,8.07f,0,true,-3.32f,2.28f,4.30f);
                continue;
            }
            ports[i]=new EvacExit(p,side,ground,1.64f*(p.y-ground),i%2==0?.39f:-.41f);
        }
        EvacConfigure(ports);
    }

    // Sill and ground are in airframe metres. A direct slide can be fitted to
    // another airframe by registering its door slots before the first pose.
    internal struct EvacExit
    {
        internal readonly Vector3 Sill;
        internal readonly float Ground, Reach, Sweep, WingEdge, WingStart, OutboardGain;
        internal readonly int Side;
        internal readonly bool OverWing,SingleLane;
        internal EvacExit(Vector3 sill, int side, float ground, float reach, float sweep=0, bool overWing=false,float wingEdge=-.87f,float wingStart=4.10f,float outboardGain=0,bool singleLane=false)
        {
            Sill=sill; Side=side<0?-1:1; Ground=ground; Reach=reach; Sweep=sweep; OverWing=overWing;
            WingEdge=wingEdge;WingStart=wingStart;OutboardGain=outboardGain;SingleLane=singleLane;
        }
    }

    sealed class EvacUnit
    {
        internal GameObject Object;
        internal Mesh Mesh;
        internal float Time, Painted=-1;
    }

    EvacExit[] evacPorts;
    EvacUnit[] evacUnits;
    EvacBuilder evacBuilder;
    int evacActive;

    internal bool EvacMovingOrDeployed=>evacActive!=0;
    internal float EvacTravel(int index)
    {
        if(long757&&index>=8||b767&&!short767&&index>=4)index&=~1;
        if(evacUnits==null || (uint)index>=(uint)evacUnits.Length || (evacActive&(1<<index))==0)return 0;
        return evacUnits[index].Time;
    }

    internal void EvacConfigure(EvacExit[] ports)
    {
        if(evacUnits!=null || ports==null || ports.Length==0 || ports.Length>31)return;
        evacPorts=ports;
    }

    void JumboEvacLayout()
    {
        var ports=new EvacExit[10];
        for(int i=0;i<ports.Length;i++){
            float z=JumboExitZ(i);
            int side=JumboExitSide(i);
            bool wing=i==4||i==7, fourth=i==5||i==8;
            var sill=V(side*(JumboWidth(intercontinental?Intercontinental.ReferenceStation(JumboDatum-z):JumboDatum-z,-.48f)-.032f),-.48f,z);
            // Door 3 is the door-mounted ramp/slide, parallel to the body
            // behind the wing. See AAIB G-BNLC, p.2. Lead 4 aft to clear it.
            ports[i]=new EvacExit(sill,side,-5.48f,wing?12.39f:fourth?8.53f:8.03f,fourth?-.82f:0,wing);
        }
        EvacConfigure(ports);
    }

    internal void EvacRestore(int mask)=>EvacPose(mask,10f);

    internal void EvacPose(int activeMask,float dt)
    {
        if((activeMask|evacActive)==0)return;
        if(evacPorts==null){
            if(jumbo)JumboEvacLayout();else DirectEvacLayout();
        }
        activeMask&=(int)((1u<<evacPorts.Length)-1u);
        if(b767&&!short767){
            activeMask=(activeMask|(activeMask&0xa0)>>1)&~0xa0;
        }
        if(long757){
            if((activeMask&(3<<8))!=0)activeMask|=1<<8;
            if((activeMask&(3<<10))!=0)activeMask|=1<<10;
            activeMask&=~((1<<9)|(1<<11));
        }
        if(evacUnits==null){
            if(activeMask==0)return;
            evacUnits=new EvacUnit[evacPorts.Length];
            evacBuilder=new EvacBuilder(this);
        }
        for(int i=0;i<evacUnits.Length;i++){
            int bit=1<<i;
            var unit=evacUnits[i];
            if((activeMask&bit)==0){
                if((evacActive&bit)!=0){
                    // Removal represents service/repacking, never a powered rewind.
                    unit.Object.SetActive(false); unit.Time=0; unit.Painted=-1;
                }
                continue;
            }
            if(unit==null){
                var go=new GameObject("Evacuation slide "+i);
                go.transform.SetParent(root,false);
                go.layer=root.gameObject.layer;
                var exit=evacPorts[i];
                var light=new GameObject("Emergency sill lamp").AddComponent<Light>();
                light.transform.SetParent(go.transform,false);
                light.transform.localPosition=exit.Sill+V(.142f*exit.Side,.339f,0);
                light.transform.localRotation=Quaternion.LookRotation(V(.72f*exit.Side,-.66f,exit.OverWing?-.9f:0));
                light.type=LightType.Spot;light.spotAngle=80;light.range=8;
                light.intensity=1.46f;light.color=new Color(1,.928f,.762f);
                light.renderMode=LightRenderMode.ForceVertex;light.shadows=LightShadows.None;
                var mesh=new Mesh{name="Inflatable escape system "+i};
                mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterials=evacBuilder.Palette;
                unit=evacUnits[i]=new EvacUnit{Object=go,Mesh=mesh};
            }
            if((evacActive&bit)==0)unit.Object.SetActive(true);
            if(unit.Painted>=1)continue;
            var port=evacPorts[i];
            float duration=port.OverWing?7.35f:5.85f;
            unit.Time=Mathf.Min(1,unit.Time+Mathf.Max(dt,0)/duration);
            if(unit.Time<1 && (unit.Time-unit.Painted)*duration<1f/25)continue;
            evacBuilder.Inflate(unit.Mesh,port,unit.Time);
            unit.Painted=unit.Time;
        }
        evacActive=activeMask;
    }

    // One reusable scratch buffer for all exits. No per-frame mesh/material
    // allocation and no mesh at all on a flight without an evacuation.
    sealed class EvacBuilder
    {
        const int Fabric=0, Base=1, Rail=2, Canvas=3, Ink=4, Pull=5, Light=6;
        const int Steps=56, Sides=12;
        internal readonly Material[] Palette;
        readonly List<Vector3> vertices=new List<Vector3>(7200);
        readonly List<int>[] triangles=new List<int>[7];
        readonly Frame[] strip=new Frame[Steps+1];
        readonly float[] sine=new float[Sides],cosine=new float[Sides];
        EvacExit port;
        float time, length, full;

        internal EvacBuilder(Jet jet)
        {
            int[] colors={0xaaaaa3,0x62696b,0xf4ba25,0xe7e4d8,0x22272b,0xbb392b,0xdfff4cd};
            jet.Luminous(colors[Light],true,1.37f);
            Palette=new Material[colors.Length];
            for(int i=0;i<colors.Length;i++){
                Palette[i]=jet.Paint(colors[i]);
                triangles[i]=new List<int>(i<3?9500:2000);
            }
            for(int i=0;i<Sides;i++){
                sine[i]=Mathf.Sin(Tau*i/Sides); cosine[i]=Mathf.Cos(Tau*i/Sides);
            }
        }

        struct Frame
        {
            internal Vector3 C, Side, Up, Along;
            internal float Half, Air, Radius;
            internal Vector3 At(float w,float h)=>C+Side*w+Up*h;
        }

        static float Ease(float a,float b,float t)
        {
            float x=Mathf.Clamp01((t-a)/(b-a));
            return x*x*(3-2*x);
        }

        // Horizontal run with a short flat girt and a progressively flatter
        // run-out. Keep the foot on the same plane as the wheels.
        static float Fall(float u)
        {
            u=Mathf.Clamp01(u);
            const float top=.116f, toe=.174f, scale=1/(1-(top+toe)*.5f);
            if(u<top)return .5f*u*u/top*scale;
            if(u>1-toe)return 1-.5f*(1-u)*(1-u)/toe*scale;
            return (u-.5f*top)*scale;
        }

        Vector3 Line(float d)
        {
            var door=port.Sill;
            float y=door.y+.024f, end=port.Ground+.198f;
            if(!port.OverWing){
                float t=d/full;
                float h=Mathf.Lerp(y,end,Fall(t));
                // The slack unrolling raft hangs below the final tension line.
                h-=.39f*(1-Ease(.27f,.92f,time))*Mathf.Sin(Mathf.PI*t);
                return V(door.x+port.Side*d,h,door.z+port.Sweep*Ease(.065f,.86f,t));
            }

            // Stand the girt clear of the local wing skin. Turn through a
            // quarter-circle before joining the straight off-wing section.
            const float start=.49f,r=1.395f,arc=r*Mathf.PI*.5f;
            float a=Mathf.Clamp((d-start)/r,0,Mathf.PI*.5f);
            float x=Mathf.Min(d,start)+r*Mathf.Sin(a);
            float aft=r*(1-Mathf.Cos(a))+Mathf.Max(0,d-start-arc);
            float z=door.z-aft;
            float crest=y+.716f;
            float crown=crest-.384f*(1-Ease(-.28f,1.69f,d));
            float edge=port.WingEdge;
            float wingRun=Mathf.Clamp01((port.WingStart-z)/(port.WingStart-edge));
            crown-=(.73f*wingRun+.15f*wingRun*wingRun);
            if(z<edge){
                float u=(edge-z)/(port.Reach-door.z+edge);
                crown=Mathf.Lerp(crown,end,Fall(u));
                x+=port.OutboardGain*Ease(0,1,u);
            }
            return V(door.x+port.Side*x,crown,z);
        }

        Frame Station(float d)
        {
            Vector3 c=Line(d),t=Line(Mathf.Min(full,d+.025f))-Line(Mathf.Max(0,d-.025f));
            t.Normalize();
            var w=Vector3.Cross(Vector3.up,t).normalized;
            var n=Vector3.Cross(t,w);
            float f=d/full;
            float pressure=Ease(.095f+.417f*f,.49f+.51f*f,time);
            float spread=Ease(.49f,port.OverWing?3.55f:2.22f,d);
            float width=.371f+spread*(port.SingleLane?.255f:port.OverWing?.546f:.609f)*(.24f+.76f*pressure);
            float air=(.17f+.83f*pressure)*(.49f+.51f*Ease(.03f,1.21f,d));
            // Fabric concertinas in the unpacked section, then smooths out
            // from sill to toe as the inflation front passes.
            c+=n*((1-pressure)*.029f*Mathf.Sin(26*d)*Ease(.05f,.6f,d));
            return new Frame { C=c,Side=w,Up=n,Along=t,Half=width,Air=air,Radius=.188f*air };
        }

        void Tri(int color,int a,int b,int c)
        {
            var t=triangles[color];
            t.Add(a); t.Add(b); t.Add(c);
        }

        void Quad(int color,Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool two=false)
        {
            int k=vertices.Count;
            vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
            Tri(color,k,k+1,k+2);Tri(color,k,k+2,k+3);
            if(two)Quad(color,d,c,b,a);
        }

        // Ring winding uses radial x binormal = direction of travel.
        void Join(int color,int a,int b)
        {
            for(int j=0;j<Sides;j++){
                int n=(j+1)%Sides;
                Tri(color,a+j,a+n,b+n); Tri(color,a+j,b+n,b+j);
            }
        }

        void Seal(int color,int ring,bool end)
        {
            for(int k=1;k<Sides-1;k++){
                if(end)Tri(color,ring,ring+k,ring+k+1);
                else Tri(color,ring,ring+k+1,ring+k);
            }
        }

        void Rod(int color,Vector3 a,Vector3 b,float radius)
        {
            var dir=b-a;
            if(dir.sqrMagnitude<.000001f)return;
            dir.Normalize();
            var u=Vector3.Cross(dir,Mathf.Abs(dir.y)>.89f?Vector3.forward:Vector3.up).normalized;
            var v=Vector3.Cross(dir,u);
            int ring=vertices.Count;
            for(int i=0;i<2;i++)for(int j=0;j<Sides;j++)
                vertices.Add((i==0?a:b)+(u*cosine[j]+v*sine[j])*radius);
            Join(color,ring,ring+Sides); Seal(color,ring,false); Seal(color,ring+Sides,true);
        }

        // Two stacked pairs of load tubes, pneumatic centre divider, and the
        // lower longitudinal keel which holds the fabric taut across both lanes.
        void Tube(int side,bool upper)
        {
            int first=vertices.Count;
            int mat=upper?Rail:Base;
            for(int i=0;i<=Steps;i++){
                var f=strip[i];
                float d=length*i/Steps, toe=Ease(full-.92f,full,d);
                float r=f.Radius;
                float taper=1-.41f*Ease(.92f,1,(float)i/Steps);
                float h=upper?.87f*r:-.042f*f.Air;
                float rx=r*(upper?.784f:1f),ry=r*(upper?.86f:.83f);
                if(upper){
                    h*=1-.49f*toe;
                    ry*=1-.39f*toe;
                    rx*=taper;
                }
                if(side==0){
                    h=upper?.011f*f.Air:-.087f*f.Air;
                    rx=r*(upper?.187f:.698f);
                    ry=r*(upper?.16f:.575f);
                }
                Vector3 center=f.At(side*f.Half,h);
                if(!upper)center.y=Mathf.Max(center.y,port.Ground+ry);
                int ring=vertices.Count;
                for(int j=0;j<Sides;j++)
                    vertices.Add(center+f.Side*(rx*cosine[j])+f.Up*(ry*sine[j]));
                if(i!=0)Join(mat,ring-Sides,ring);
            }
            Seal(mat,first,false); Seal(mat,vertices.Count-Sides,true);
        }

        Vector3 Deck(Frame f,float lateral,float lift)
        {
            // Each lane dips slightly between its pressurised supports.
            float dip=.026f*f.Air*(port.SingleLane?Mathf.Cos(Mathf.PI*.5f*lateral):Mathf.Sin(Mathf.PI*Mathf.Abs(lateral)));
            return f.At(lateral*f.Half,lift-dip);
        }

        void Floor()
        {
            const int lanes=8;
            int top=vertices.Count;
            for(int i=0;i<=Steps;i++){
                var f=strip[i];
                for(int j=0;j<=lanes;j++){
                    vertices.Add(Deck(f,2f*j/lanes-1,0));
                    vertices.Add(Deck(f,2f*j/lanes-1,-.054f*f.Air));
                    if(i==0||j==0)continue;
                    int d=vertices.Count-2, c=d-2, b=d-(lanes+1)*2, a=b-2;
                    Tri(Fabric,a,c,d);Tri(Fabric,a,d,b);
                    Tri(Base,a+1,d+1,c+1);Tri(Base,a+1,b+1,d+1);
                }
            }
            for(int j=0;j<lanes;j++){
                int t=top+j*2,b=t+Steps*(lanes+1)*2;
                Tri(Base,t,t+2,t+3);Tri(Base,t,t+3,t+1);
                Tri(Base,b,b+3,b+2);Tri(Base,b,b+1,b+3);
            }
        }

        // Bold landing arrows, tread seams and a light line along the outside
        // of each lane. Keep insignia attached to the inflating surface.
        void Markings()
        {
            for(int k=0;k<4;k++){
                float d=port.OverWing?(k==0?2.93f:5.12f+(k-1)*3.33f):1.82f+1.76f*k;
                if(length<d+.52f)continue;
                var a=Station(d);var b=Station(d+.20f);var c=Station(d+.29f);var e=Station(d+.49f);
                for(int s=port.SingleLane?0:-1;s<=1;s+=2){
                    float x=.49f*s;
                    for(int side=-1;side<=1;side+=2){
                        float y=x+.213f*side;
                        Quad(Ink,Deck(a,y,.009f),Deck(c,x,.01f),Deck(e,x,.01f),Deck(b,y,.009f),true);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(float d=1.32f;d<Mathf.Min(length-.25f,full-.96f);d+=1.13f){
                    var a=Station(d);var b=Station(d+.053f);
                    // Contrasting reinforcement around the top rail with a
                    // small self-luminous edge locator at each attachment.
                    Vector3 p=a.At(s*a.Half,.1636f*a.Air),q=b.At(s*b.Half,.1636f*b.Air);
                    Rod(Ink,p,q,.169f*a.Air);
                    Rod(Light,p+a.Up*.165f*a.Air,q+b.Up*.165f*b.Air,.020f*a.Air);
                    if(d+.95f>=length||a.Air<.45f)continue;
                    var e=Station(d+.85f);
                    var u=a.At(s*(a.Half+.154f*a.Air),.136f*a.Air);
                    var v=e.At(s*(e.Half+.154f*e.Air),.136f*e.Air);
                    var mid=(v+u)*.5f+a.Side*(s*.061f*a.Air)-Vector3.up*(.115f*a.Air);
                    Rod(Ink,u,mid,.012f); Rod(Ink,mid,v,.012f);
                }
            }
        }

        void Girt()
        {
            var f=strip[0];
            // Door 3 rises onto the wing. Start its boarding ramp farther
            // inside the jamb to avoid a near-vertical step at the threshold.
            var a=port.Sill-port.Side*(port.OverWing?.69f:.15f)*Vector3.right+Vector3.up*.019f;
            Vector3 l=a-f.Side*.38f,r=a+f.Side*.38f;
            Quad(Canvas,l,f.At(-.37f,.009f),f.At(.37f,.009f),r,true);
            Rod(Base,l,r,.027f);
            // Black/yellow striped girt cover. Handle is independent of
            // the slide body, anchored even while the pack tumbles out.
            var b=Station(.162f);
            for(int j=0;j<12;j++){
                float x=-.333f+j*.052f;
                Quad(j%2==0?Rail:Ink,f.At(x,.016f),b.At(x+.041f,.016f),
                    b.At(x+.093f,.016f),f.At(x+.052f,.016f),true);
            }
            Vector3 p=a+f.Side*.246f,q=a+f.Side*.32f;
            var t=Vector3.up*.077f+f.Along*.022f;
            Rod(Pull,p,p+t,.013f); Rod(Pull,p+t,q+t,.016f); Rod(Pull,q+t,q,.013f);
        }

        void Bundle()
        {
            var f=strip[Steps];
            float release=Ease(0,.22f,time), roll=1-Ease(.23f,.83f,time);
            float radius=.067f+.104f*roll;
            var c=f.C+f.Up*(radius-.038f+.31f*(1-release));
            var l=c-f.Side*f.Half; var r=c+f.Side*f.Half;
            Rod(time<.68f?Canvas:Rail,l,r,radius);
            if(roll>.04f){
                for(int s=-1;s<=1;s+=2){
                    var strap=c+f.Side*(s*f.Half*.63f);
                    Rod(Ink,strap-f.Side*.018f,strap+f.Side*.018f,radius+.004f);
                }
                var dir=f.Up*Mathf.Cos(32*time)+f.Along*Mathf.Sin(32*time);
                Rod(Pull,l+dir*radius,r+dir*radius,.013f*roll);
                // The fabric pack cover peels away as the folded roll drops.
                var flap=f.C-f.Along*.159f-f.Up*.047f;
                Quad(Canvas,flap-f.Side*f.Half,l-f.Up*radius,r-f.Up*radius,flap+f.Side*f.Half,true);
            }
        }

        void Apron()
        {
            if(time<=.72f)return;
            float extent=Ease(.70f,.98f,time);
            var f=strip[Steps];
            var along=Vector3.Cross(f.Side,Vector3.up).normalized;
            var toe=f.C+along*(.22f+.53f*extent);
            toe.y=Mathf.Lerp(f.C.y-.035f,port.Ground+.015f,extent);
            var edge=f.Side*(f.Half+.092f*extent);
            var start=f.C-f.Up*.031f;
            Quad(Base,start-edge,toe-edge,toe+edge,start+edge,true);
            for(int k=-1;k<=1;k+=2){
                var a=start+edge*k; var b=toe+edge*k;
                var inboard=edge*(k*.126f);
                var lift=Vector3.up*.006f;
                Quad(Rail,a+lift,b+lift,b-inboard+lift,a-inboard+lift,true);
                var u=f.At(k*f.Half,.066f);
                var v=toe+edge*k+Vector3.up*.06f;
                Rod(Rail,u,v,.073f*extent);
                // Ground crew assist loops on either end of the run-out.
                var h=u+f.Side*(k*.212f);
                Rod(Ink,u,h,.018f); Rod(Ink,h,h+along*.23f,.018f);
                Rod(Ink,h+along*.23f,Vector3.Lerp(u,v,.34f),.018f);
            }
            Rod(Canvas,toe-edge,toe+edge,.014f);
        }

        void Indicator()
        {
            // Door 3 deployment indicator on the outboard edge of the ramp.
            if(!port.OverWing||time<.79f)return;
            float rise=Ease(.777f,.994f,time);
            float at=full-port.Reach+port.Sill.z+1.89f;
            var f=Station(at);
            Vector3 foot=f.At(-port.Side*f.Half,.245f*f.Air);
            Vector3 axis=Vector3.Lerp(Vector3.back,Vector3.up,rise).normalized*(.16f+.98f*rise);
            for(int k=0;k<7;k++)
                Rod(k%2==0?Pull:Canvas,foot+axis*(k/7f),foot+axis*((k+1)/7f),.071f);
            Rod(Light,foot+axis,foot+axis+axis.normalized*.058f,.064f);
        }

        internal void Inflate(Mesh mesh,EvacExit exit,float progress)
        {
            port=exit; time=progress;
            full=port.Reach+(port.OverWing?.49f+1.395f*(Mathf.PI*.5f-1):0);
            float unpack=Ease(0,.16f,time);
            length=.213f+.27f*unpack+(full-.483f)*Ease(.102f,.778f,time);
            vertices.Clear();
            for(int i=0;i<triangles.Length;i++)triangles[i].Clear();
            for(int i=0;i<=Steps;i++)strip[i]=Station(length*i/Steps);
            Floor();
            for(int s=-1;s<=1;s++){Tube(s,false);if(s!=0||!port.SingleLane)Tube(s,true);}
            Girt();Bundle();Markings();Apron();Indicator();
            mesh.Clear(false);
            mesh.SetVertices(vertices);
            mesh.subMeshCount=triangles.Length;
            for(int i=0;i<triangles.Length;i++)mesh.SetTriangles(triangles[i],i,false);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }
    }
}
