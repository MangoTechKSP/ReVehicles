using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Local U runs down the curved front; depth increases away from the
    // viewing aisle. Each lid turns about a longitudinal pin, without a
    // collider, Rigidbody or persistent PartModule of its own.
    enum JBinKind { Side, Centre, Upper, Nose, Shelf, Pivot }
    sealed class JBin
    {
        internal JBinKind kind;
        internal System.Action build;
        internal Vector3[] section;
        internal Vector3 handle,gasMount,gasHead;
        internal bool Single=>section!=null;
        internal int id,first,last;
        internal float half,depth,drop,lip,direction,angle,travel,velocity;
        internal Vector3 pin;
        internal float? StockX;
        internal Quaternion rotation=Quaternion.identity;
        internal bool open;
        internal Transform lining,arms;
        internal JBinBank bank;
        internal Vector3 At(float x,float y,float z)=>pin+V(direction*x,y,z);
        internal Vector3 Shell(float u,float z,float skin=0)=>At(lip*u*u+skin,-drop*u,z);
        internal Quaternion Handle=>Quaternion.Euler(0,0,direction*Mathf.Atan(1.52f*lip/drop)*Mathf.Rad2Deg);
        internal Vector3 Grip=>Single?handle:Shell(.76f,0)+Handle*V(-direction*.017f,0,0);
        internal Vector3 GasBase=>Single?gasMount:At(depth*.644f,kind==JBinKind.Upper?-.193f:-drop*.238f,0);
        internal Vector3 MovingPin=>Single?gasHead:Shell(.56f,0,.024f);
        internal Vector3 Rotated(Vector3 point)=>pin+rotation*(point-pin);
    }

    sealed class JBinBank
    {
        internal Mesh mesh;
        internal Transform node;
        internal Vector3[] rest,normal,points,directions;
        internal bool dirty;
    }
    const int JBinEdges=8;
    List<JBin> jumboBins;
    List<JBinBank> jumboBinBanks;
    bool jumboMovingBins;
    internal int JumboBinCount=>jumboBins==null?0:jumboBins.Count;
    internal bool JumboBinOpen(int index)=>index>=0&&index<JumboBinCount&&jumboBins[index].open;
    internal float JumboBinTravel(int index)=>index>=0&&index<JumboBinCount?jumboBins[index].travel:0;

    void JumboBay(JBinKind kind,int side,float d,float half)
    {
        if(jumboBins==null){
            jumboBins=new List<JBin>(114);
            jumboBinBanks=new List<JBinBank>(8);
        }
        bool centre=kind==JBinKind.Centre,upper=kind==JBinKind.Upper,nose=kind==JBinKind.Nose;
        float hinge=centre?.954f:upper?.498f:nose?JumboWidth(d-half,1.653f)-.575f:1.861f;
        var bin=new JBin{
            id=jumboBins.Count,kind=kind,half=half-.009f,direction=centre?-side:side,
            pin=JPt(side*hinge,centre?1.738f:upper?4.109f:nose?1.618f:1.683f,d),
            drop=centre?.314f:upper?.343f:nose?.263f:.372f,
            depth=centre?.912f:upper?.745f:nose?.438f:.857f,
            lip=centre?.092f:upper?.10f:nose?.069f:.126f,
            angle=centre?99f:upper?98f:nose?99f:101f
        };
        jumboBins.Add(bin);
        float front=bin.lip+.016f,back=bin.depth,baseY=-bin.drop-.013f;
        float farTop=upper?.595f:back,farY=upper?-.177f:-.024f;
        Vector3 P(float u,float y,float z)=>bin.At(u,y,z);
        // A continuous load shelf, raised retainer and end cheeks remain
        // stationary when the hatch swings up. The upper tub follows the hump.
        Box(0xd9dcdb,P((front+back)*.5f,baseY,0),V(back-front,.027f,2*half));
        Box(0x979c9f,P(front+.012f,baseY+.031f,0),V(.026f,.059f,2*half));
        Box(0xbfc5c8,P(front+.01f,baseY-.008f,0),V(.042f,.043f,2*half));
        Panel(0x969c9f,P(back,baseY,-half),P(back,baseY,half),P(farTop,farY,half),P(farTop,farY,-half),true);
        Panel(0xbfc1bc,P(.008f,.002f,-half),P(.008f,.002f,half),P(farTop,farY,half),P(farTop,farY,-half),true);
        for(int k=-1;k<=1;k+=2){
            float end=k*half;
            Vector3 Cheek(float u,float v)=>Vector3.Lerp(bin.Shell(u,end,.007f),P(Mathf.Lerp(farTop,back,u),Mathf.Lerp(farY,baseY,u),end),v);
            Grid(0xbbbfc2,JBinEdges,1,Cheek,k*bin.direction>0);
            Grid(0xd7dadb,JBinEdges,1,Cheek,k*bin.direction<0);
            Grid(0x858c96,JBinEdges,1,(u,v)=>bin.Shell(u,end-k*v*.012f,.003f),k*bin.direction<0);
            Box(0x66717d,P(.006f,-.014f,k*(half-.068f)),V(.049f,.044f,.098f));
        }
        // Insulated plinth directly above the fixed reading-light module.
        if(!nose){
            float x=centre?.704f:upper?1.114f:2.477f,y=centre?1.365f:upper?3.644f:1.202f;
            float gap=bin.pin.y+baseY-.011f-(y+.029f);
            Box(JCase,JPt(side*x,y+.029f+gap*.5f,d),V(.228f,gap,.644f));
        }
        if(!centre){
            Box(CoveEdge,P(.001f,.061f,0),V(.064f,.094f,2*half+.012f));
            Box(Cove,P(-.033f,.093f,0),V(.066f,.074f,2*half+.009f));
            Box(nose?Reading:Diffuser,P(-.025f,.023f,0),V(.039f,.015f,2*half-.014f));
        }
    }

    // Only the rigid hatch fronts are dynamic. Draw a few contiguous groups
    // rather than 114 separate renderers, and update just the moving groups.
    void JumboFinishBins(int first,Transform parent)
    {
        Flush();
        for(int start=first;start<JumboBinCount;start+=18){
            int end=Mathf.Min(start+18,JumboBinCount);
            var bank=new JBinBank{node=Begin((jumbo?"747 bin doors ":"Overhead doors ")+start,parent,Vector3.zero)};
            jumboBinBanks.Add(bank);
            for(int i=start;i<end;i++){
                var b=jumboBins[i];
                b.bank=bank;b.first=vertices.Count;
                if(b.Single){
                    b.build();
                    b.build=null;
                    b.last=vertices.Count;
                    continue;
                }
                float h=b.half;
                const int face=0xe2e2df,inside=0xbbbfc2,edge=0x66717d;
                Grid(face,JBinEdges,2,(u,v)=>b.Shell(u,(2*v-1)*h),b.direction<0);
                Grid(inside,JBinEdges,1,(u,v)=>b.Shell(u,(2*v-1)*h,.018f),b.direction>0);
                for(int k=-1;k<=1;k+=2){
                    Grid(inside,JBinEdges,1,(u,v)=>b.Shell(u,h*k,.018f*v),b.direction*k<0);
                    Grid(edge,1,1,(u,v)=>b.Shell(k<0?0:1,h*(2*u-1),.018f*v),b.direction*k>0);
                }
                var r=b.Handle;
                var grip=b.Grip;
                Box(edge,grip+r*V(b.direction*.008f,0,0),V(.022f,.077f,.222f),r);
                Box(inside,grip+r*V(-b.direction*.005f,0,0),V(.012f,.057f,.197f),r);
                Box(face,grip+r*V(-b.direction*.014f,.008f,0),V(.014f,.032f,.161f),r);
                Box(edge,b.Shell(.76f,0,.023f),V(.019f,.036f,.147f),r);
                b.last=vertices.Count;
            }
            var mesh=bank.mesh=new Mesh{name=bank.node.name};
            mesh.MarkDynamic();
            bank.rest=vertices.ToArray();
            bank.points=(Vector3[])bank.rest.Clone();
            mesh.vertices=bank.points;
            mesh.subMeshCount=faces.Count;
            var coats=new Material[faces.Count];
            int slot=0;
            foreach(var entry in faces){
                mesh.SetTriangles(entry.Value,slot,false);
                coats[slot++]=Paint(entry.Key);
            }
            mesh.RecalculateNormals();
            ApplyFlatNormals(mesh);
            bank.normal=mesh.normals;
            bank.directions=(Vector3[])bank.normal.Clone();
            mesh.RecalculateBounds();
            var bounds=mesh.bounds;
            bounds.Expand(jumbo?V(1.04f,.38f,.01f):V(1.32f,1.14f,.01f));mesh.bounds=bounds;
            bank.node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            bank.node.gameObject.AddComponent<MeshRenderer>().sharedMaterials=coats;
            vertices.Clear();faces.Clear();
        }
    }

    // The shell is already closed on all sides. Allocate baggage, latches
    // and gas struts on the first opening only. Closing disables that bin's
    // entire detail subtree. No Update callbacks or independent physics.
    void JumboStockBin(JBin b)
    {
        if(b.lining)return;
        if(b.Single){StockShelf(b);return;}
        var saved=current;
        var origin=offset;
        bool finish=cockpitFinish;
        cockpitFinish=false;
        try{
            b.lining=Begin("Bin "+b.id+" lining",b.bank.node,Vector3.zero);
            b.lining.gameObject.layer=b.bank.node.gameObject.layer;
            float h=b.half-.049f;
            for(int k=-1;k<=1;k+=2){
                float end=k*h;
                var mount=b.GasBase+V(0,0,end);
                Box(0x636c74,mount,V(.067f,.053f,.098f));
                Rod(0x999ca1,mount-V(0,0,.019f),mount+V(0,0,.019f),.018f,8);
            }
            Box(0x7d8792,b.At(b.lip+.033f,-b.drop+.032f,0),V(.061f,.049f,.107f));
            Box(0x53565d,b.At(b.lip+.033f,-b.drop+.059f,0),V(.029f,.011f,.059f));
            // Vary occupancy, handles, webbing and tags, including some
            // completely empty bins. Leave both damping arms unobstructed.
            bool small=b.kind==JBinKind.Nose;
            int bags=(b.id%9==7)?0:(b.id%3==0&&b.half>.56f?2:1);
            for(int j=0;j<bags;j++){
                int variant=(b.id*17+5*j)%7;
                float length=Mathf.Min((h-.065f)*2/bags-.046f,.465f+variant*.014f);
                float height=small?.162f:b.kind==JBinKind.Upper?.169f:.216f+.009f*(variant%3);
                float width=small?.24f:b.kind==JBinKind.Upper?.296f:.369f;
                float z=bags==1?(b.id%3-1)*.091f:(j-.5f)*(length+.055f);
                float depth=b.lip+.076f+width*.5f;
                float y=-b.drop+.004f+height*.5f;
                int color=variant==0?0x2e405f:variant==1?0x78373c:variant==2?0x68737d:
                    variant==3?0x2d4549:variant==4?0x8a693e:variant==5?0x3b434e:0x262b32;
                var frame=Quaternion.Euler(0,-90*b.direction,0);
                WovenPad(color,b.At(depth,y,z),frame,length,height,width,.043f,.004f);
                float front=depth-width*.5f;
                for(int n=-1;n<=1;n+=2){
                    float strap=z+n*length*.308f;
                    Box(0x242b31,b.At(front-.004f,y,strap),V(.013f,height-.025f,.028f));
                    Box(0x242b31,b.At(depth,y+height*.5f+.002f,strap),V(width-.028f,.009f,.028f));
                    Box(0xb8b1a6,b.At(front-.014f,y+.018f,strap),V(.012f,.024f,.034f));
                    Box(0x252b34,b.At(front-.012f,y,z+.068f*n),V(.032f,.024f,.017f));
                }
                Rod(0x2a2d33,b.At(front-.03f,y,z-.069f),b.At(front-.03f,y,z+.069f),.011f,8);
                Box(0xe8e1cf,b.At(front-.035f,y-.024f,z+.055f),V(.007f,.064f,.036f),Quaternion.Euler(15,0,0));
                Box(0xaa5151,b.At(front-.04f,y-.04f,z+.051f),V(.004f,.01f,.034f),Quaternion.Euler(15,0,0));
            }
            b.arms=Begin("Bin "+b.id+" dampers",b.lining,Vector3.zero);
            b.arms.gameObject.layer=b.lining.gameObject.layer;
            for(int k=-1;k<=1;k+=2){
                Rod(0x56616b,V(0,0,k*h),V(.565f,0,k*h),.012f,8);
                Rod(0xb6bec6,V(.555f,0,k*h),V(1,0,k*h),.007f,8);
                Rod(0x78828a,V(1,0,k*h-.016f),V(1,0,k*h+.016f),.013f,8);
            }
            Flush();
        }finally{current=saved;offset=origin;cockpitFinish=finish;}
    }

    void JumboPoseBin(JBin b)
    {
        var q=b.rotation=Quaternion.Euler(0,0,-b.direction*b.angle*b.travel);
        var bank=b.bank;
        for(int i=b.first;i<b.last;i++){
            bank.points[i]=b.pin+q*(bank.rest[i]-b.pin);
            bank.directions[i]=q*bank.normal[i];
        }
        bank.dirty=true;
        if(b.travel>0&&!b.lining)JumboStockBin(b);
        if(!b.lining)return;
        if(b.lining.gameObject.activeSelf!=(b.travel>0))b.lining.gameObject.SetActive(b.travel>0);
        if(b.travel<=0)return;
        if(b.kind==JBinKind.Pivot){
            b.lining.localPosition=b.pin-q*b.pin;
            b.lining.localRotation=q;
            return;
        }
        var span=b.Rotated(b.MovingPin)-b.GasBase;
        b.arms.localPosition=b.GasBase;
        b.arms.localRotation=Quaternion.FromToRotation(Vector3.right,span);
        b.arms.localScale=V(span.magnitude,1,1);
    }

    internal void JumboToggleBin(int index)
    {
        if(index<0||index>=JumboBinCount)return;
        var b=jumboBins[index];
        b.open=!b.open;
        jumboMovingBins=true;
    }
    internal void JumboStepBins(float dt)
    {
        if(!jumboMovingBins||!(dt>0)||float.IsInfinity(dt))return;
        jumboMovingBins=false;
        foreach(var b in jumboBins){
            float target=b.open?1:0;
            if(b.travel==target&&b.velocity==0)continue;
            // Analytic critically damped closer. Keep velocity on a reversal.
            float rate=b.open?12.4f:10.8f,t=Mathf.Min(dt,2),decay=Mathf.Exp(-rate*t);
            float e=b.travel-target,v=b.velocity+rate*e;
            b.travel=Mathf.Clamp01(target+(e+t*v)*decay);
            b.velocity=(b.velocity-rate*t*v)*decay;
            if(Mathf.Abs(b.travel-target)<.0008f&&Mathf.Abs(b.velocity)<.012f){
                b.travel=target;b.velocity=0;
            }else jumboMovingBins=true;
            JumboPoseBin(b);
        }
        foreach(var batch in jumboBinBanks){
            if(!batch.dirty||!batch.mesh)continue;
            batch.mesh.vertices=batch.points;
            batch.mesh.normals=batch.directions;
            batch.dirty=false;
        }
    }

    internal bool JumboBinProbe(int index,out Ray ray)
    {
        ray=default(Ray);
        if(index<0||index>=JumboBinCount)return false;
        var b=jumboBins[index];
        float d=JumboSeats.Nose-b.pin.z;
        if(intercontinental)d=Intercontinental.ReferenceStation(d);
        bool upper=b.kind==JBinKind.Upper;
        float aisle=upper?0:b.kind==JBinKind.Nose?JumboSeats.FirstPath(d):d<31?1.45f:d<35.21f?1.35f:1.28f;
        var eye=a388?V(Mathf.Sign(b.pin.x)*(b.pin.y>Airbus380.UpperFloor?A388Seats.UpperAisle:A388Seats.LowerAisle),
            Airbus380.Floor(b.pin.y>Airbus380.UpperFloor)+1.39f,b.pin.z):concorde?V(Mathf.Sign(b.pin.x)*.16f,.804f,b.pin.z):a333?V(Mathf.Sign(b.pin.x)*(Airbus333Seats.Aisle+(b.direction*b.pin.x<0?-.203f:.204f)),
            Airbus333.Floor(b.pin.z)+1.36f,b.pin.z):b.Single?V(-.11f*b.direction,.832f,b.pin.z):V(aisle*Mathf.Sign(b.pin.x),upper?3.65f:.91f,b.pin.z);
        ray=new Ray(eye,(b.Rotated(b.Grip)-eye).normalized);
        return true;
    }

    // Use the current pose and the same segments as the rendered surfaces.
    // A back-face hit lets a walker close a raised lid from below.
    internal bool JumboFindBin(Ray ray,float range,out int index,out float distance)
    {
        index=-1;distance=range;
        if(jumboBins==null||!(range>0)||ray.direction.sqrMagnitude<.00001f)return false;
        var gripBounds=new Bounds(Vector3.zero,V(.057f,.091f,.231f));
        foreach(var b in jumboBins){
            if(a388&&Mathf.Abs(ray.origin.y-b.pin.y)>1.73f)continue;
            if(jumbo&&(ray.origin.y>JumboSeats.Upper)!=(b.kind==JBinKind.Upper))continue;
            var delta=ray.origin-b.pin;
            if(Mathf.Abs(delta.z)>distance+b.half||delta.sqrMagnitude>(distance+1)*(distance+1))continue;
            // Reject faces that can only be reached through the far wall
            // of a locker, while permitting an open lid to be pulled down.
            if(delta.x*b.direction>.27f&&delta.y>-.30f)continue;
            var inv=Quaternion.Inverse(b.rotation);
            var start=inv*delta;
            var dir=inv*ray.direction;
            float near=distance;
            if(b.Single){
                if(PickShelf(b,start,dir,ref near)){index=b.id;distance=near;}
                continue;
            }
            var handle=Quaternion.Inverse(b.Handle);
            if(gripBounds.IntersectRay(new Ray(handle*(start-(b.Grip-b.pin)),handle*dir),out float hit)&&hit>0&&hit<near)
                near=hit;
            float dx=dir.x*b.direction,ox=start.x*b.direction;
            for(int j=0;j<JBinEdges;j++){
                float u=j/(float)JBinEdges,v=(j+1f)/JBinEdges;
                float slope=b.lip*(u+v)/b.drop;
                float denom=dx+slope*dir.y;
                if(Mathf.Abs(denom)<.000001f)continue;
                for(int side=0;side<=1;side++){
                    float along=(side*.018f-b.lip*u*v-ox-slope*start.y)/denom;
                    if(along<=0||along>=near)continue;
                    float level=-(start.y+dir.y*along)/b.drop;
                    if(level>=u-.0001f&&level<=v+.0001f&&Mathf.Abs(start.z+dir.z*along)<=b.half)near=along;
                }
            }
            if(near<distance){index=b.id;distance=near;}
        }
        return index>=0;
    }
}
