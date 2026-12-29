using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Spanwise and chordwise breakpoints read from D6-58325-6 Fig 2.2.3.
    // These are already in body coordinates, including the engine station.
    internal static readonly float[] ClSpans={1.35f,3.92f,5.6f,7.52f,9.36f,11.12f,12.68f,14.19f};
    internal Vector3 ClFoil(int s,float x,float t,float face)
    {
        if(original)return OriginalFoil(s,x,t,face);
        float root=Mathf.Min(5.6f,x);
        float lead=10.275f-.718f*root-.508f*(x-root);
        float trail=2.705f-.287f*(x-root);
        float chord=lead-trail;
        float section=.61f-.115f*Mathf.InverseLerp(1.35f,14.44f,x);
        float thick=section*chord*(.2969f*Mathf.Sqrt(t)-.126f*t-.3516f*t*t+.2843f*t*t*t-.1036f*t*t*t*t);
        float y=-1.258f+.0782f*x+chord*(.017f-.048f*t+.067f*t*(1-t));
        return V(s*x,y+thick*face,lead-chord*t-(cl500?-1.37f:cl400?1.81f:0));
    }

    readonly List<Joint> clMainElements=new List<Joint>(),clAftElements=new List<Joint>();
    void ClSlotMotion(float travel)
    {
        // NASA CR-4746 section 2.1.3. The vane carries the main flap,
        // which carries the aft flap. Angles are relative to their parents.
        float fraction=JetModel.FlapPosition(travel,true)/40;
        if(cl500)FiveGatePose(fraction*40);
        float slot=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.92f,travel));
        for(int i=0;i<clMainElements.Count;i++){
            var m=clMainElements[i];var a=clAftElements[i];
            m.Turn(-6*fraction);
            a.Turn(-21*fraction);
            m.pivot.localPosition=m.origin+V(0,-.044f,-.108f)*slot;
            a.pivot.localPosition=a.origin+V(0,-.032f,-.075f)*slot;
        }
    }

    void ClWing(int s)
    {
        Vector3 last=Vector3.zero;
        Transform parent=root;
        for(int i=0;i<7;i++){
            var stations=original?OriginalSpans:ClSpans;
            float a=stations[i],b=stations[i+1];
            float Edge(float x)=>Mathf.Lerp(original?.868f:.822f,.701f,Mathf.InverseLerp(stations[1],stations[2],x));
            Vector3 Flap(float x,float t,float f)=>ClFoil(s,x,Mathf.Lerp(Edge(x),1,t),f);
            var origin=ClFoil(s,a,.40f,0);
            var spar=Begin("Spar "+s+"."+i,parent,origin,last);
            flex.Add(new Joint(spar,Vector3.forward,s));
            if(i==0)LandingLamp(spar,origin,s);
            bool fixedBay=original&&i==1;
            bool krueger=i<2;
            foreach(int f in new[]{1,-1}){
                float start=krueger?0:.069f;
                Grid(0xc6cfd6,10,23,(u,v)=>{
                    float x=Mathf.Lerp(a,b,u);
                    return ClFoil(s,x,Mathf.Lerp(start,fixedBay?1:Edge(x),v*v),f);
                },f*s<0);
                for(int k=0;k<3;k++){
                    float t=.107f+.207f*k;
                    Grid(k==0?Al:0x97a6b3,8,1,(u,v)=>ClFoil(s,Mathf.Lerp(a,b,u),t+.0024f*v,f)
                        +Vector3.up*(.002f*f),f*s<0);
                }
                if(krueger)Grid(InletMetal,8,12,(u,v)=>ClFoil(s,Mathf.Lerp(a,b,u),.047f*v*v,f)
                    +Vector3.up*(.002f*f),f*s<0);
            }
            if(!fixedBay)Grid(Steel,12,1,(u,v)=>Flap(Mathf.Lerp(a,b,u),0,2*v-1),s<0);
            else foreach(float x in new[]{a,b})
                Grid(Steel,12,1,(u,v)=>Flap(x,u,2*v-1),x==a?s>0:s<0);
            if(cl500&&i==1)FiveGateFairing(Flap);
            if(!krueger)Grid(Steel,6,1,(u,v)=>ClFoil(s,Mathf.Lerp(a,b,u),.069f,2*v-1),s>0);
            ClLeading(s,i,spar,origin,a,b);
            // The -200 carries its long JT8D under a fixed centre bay.
            // Leave the full bucket sweep clear between the flap banks.
            if(fixedBay){
                OriginalEngine(s,spar,origin);
                last=origin;parent=spar;
                continue;
            }
            if((original||i>0)&&i<5){
                var p=ClFoil(s,original&&i==0?2.04f:a,.522f,1);
                var axis=ClFoil(s,b,.522f,1)-p;
                spoilers.Add(new Joint(Begin("Lift dump",spar,p,origin),axis,s));
                foreach(int f in new[]{1,-1})
                    Grid(f>0?0xb1bcc9:Steel,6,5,(u,v)=>{
                        float x=Mathf.Lerp(original&&i==0?2.04f:a+.022f,b-.022f,u);
                        return ClFoil(s,x,Mathf.Lerp(.522f,Edge(x)-.009f,v),1)+Vector3.up*(.013f+f*.006f);
                    },s*f<0);
            }
            bool exhaust=cl500&&i==1;
            float carriageX=i==0?(original?3.57f:3.52f):exhaust?5.438f:b-.291f;
            Vector3 Pin(float t)=>Flap(carriageX,t,-1)-Vector3.up*.034f;
            void Element(string name,float from,float to,Transform holder,Vector3 pivot,List<Joint> list,bool lateral,
                         out Transform part,out Vector3 pin)
            {
                var p=Flap(a,from,0);
                pin=p;
                part=Begin(name,holder,p,pivot);
                list.Add(new Joint(part,(Flap(b,from,0)-p)*s,lateral?s:1));
                float l=a+.007f,r=b-.007f;
                if(exhaust)FiveGateCut(s,l,r,from,to,Flap);
                else
                    foreach(int f in new[]{1,-1})
                        Grid(lateral?Al:0xb8c4ce,12,7,(u,v)=>Flap(Mathf.Lerp(l,r,u),Mathf.Lerp(from,to,v),f),s*f<0);
                foreach(float x in new[]{l,r})
                    Grid(Steel,7,1,(u,v)=>Flap(x,Mathf.Lerp(from,to,u),2*v-1),x==l?s>0:s<0);
                if(!exhaust)Grid(Steel,12,1,(u,v)=>Flap(Mathf.Lerp(l,r,u),from,2*v-1),s>0);
                if(!lateral){
                    var boss=Pin(from<.1f?.148f:from<.5f?.47f:.849f);
                    // Twin clevis cheeks meet the underside of the aerofoil.
                    // A full-depth rectangular bracket breaks through the
                    // thin aft element near its trailing edge.
                    for(int cheek=-1;cheek<=1;cheek+=2){
                        var ear=boss+Vector3.right*(.042f*cheek);
                        Box(Steel,ear+Vector3.up*.014f,V(.012f,.047f,.043f));
                        Rod(Steel,ear-Vector3.right*.007f,ear+Vector3.right*.007f,.022f,12);
                    }
                    Rod(0xaab5c0,boss-Vector3.right*.061f,boss+Vector3.right*.061f,.029f,12);
                    Rod(Steel,boss-Vector3.right*.068f,boss+Vector3.right*.068f,.018f,8);
                }
                if(to<1){
                    if(!exhaust)Grid(0x75828c,12,1,(u,v)=>Flap(Mathf.Lerp(l,r,u),to,2*v-1),s<0);
                    foreach(float t in new[]{.22f,.78f}){
                        var q=Flap(exhaust?(t<.5f?4.192f:5.323f):Mathf.Lerp(l,r,t),to,-1);
                        Rod(Steel,q+V(0,.012f,.075f),q-V(0,.025f,.066f),.017f,10);
                    }
                }
            }
            if(i>=5)
                Element("Aileron",.003f,1,spar,origin,ailerons,true,out _,out _);
            else{
                Element("Fowler flap",.003f,.234f,spar,origin,flaps,false,out var vane,out var vp);
                Element("CL main flap",.24f,.727f,vane,vp,clMainElements,false,out var main,out var mp);
                Element("CL aft flap",.734f,1,main,mp,clAftElements,false,out var rear,out var rp);
                if(exhaust)FiveGatePair(s,main,mp,Flap);
                Begin("CL flap canoe",spar,origin,origin);
                var track=Flap(carriageX,.058f,-1);
                clCarriages.Add(new ClCarriage{
                    spar=spar,vane=vane,main=main,aft=rear,
                    fixedPoint=track+V(0,-.112f,.235f)-origin,
                    front=Pin(.148f)-vp,middle=Pin(.47f)-mp,back=Pin(.849f)-rp
                });
                Ball(SkinPaint,track+V(0,-.048f,.187f),V(.094f,.103f,.73f),24);
                Rod(Steel,track+V(0,-.08f,.56f),track+V(0,-.162f,-.336f),.031f,12);
                Rod(Dark,track+V(0,-.176f,.104f),track+V(0,-.163f,-.349f),.016f,10);
            }
            if(i==1)ClEngine(spar,origin,s);
            last=origin;parent=spar;
        }
        Begin("CL tip",parent,last,last);
        Vector3 Cap(float u,float t,float f){
            float x=(original?13.925f:14.19f)+.25f*u;
            var p=ClFoil(s,x,t,0);
            float w=Mathf.Sqrt(Mathf.Max(0,1-u*u));
            p.y+=w*(ClFoil(s,x,t,f).y-p.y);
            p.z+=(1-w)*Mathf.Lerp(-.19f,.064f,t);
            return p;
        }
        foreach(int f in new[]{1,-1})Grid(Al,20,16,(u,v)=>Cap(Mathf.Sin(u*Mathf.PI/2),v*v,f),s*f<0);
        var lens=Cap(.51f,.055f,0);
        Ball(Guard,lens,V(.103f,.056f,.134f),20);
        Ball(s<0?RedLens:GreenLens,lens+V(0,.004f,.045f),V(.098f,.054f,.117f),20);
        Ball(WingStrobe,lens+V(.062f*s,.003f,-.079f),V(.041f,.043f,.042f),14);
        foreach(float u in new[]{.16f,.80f}){
            var p=Cap(u,1,0);
            Rod(Al,p+Vector3.forward*.033f,p-Vector3.forward*.052f,.007f,8);
            Rod(Guard,p-Vector3.forward*.052f,p-Vector3.forward*.184f,.004f,8);
        }
    }

    // One dynamic mesh for all thirty track links. Store every pin in
    // its own hinge frame. Stay in model space even at a distant origin.
    struct ClCarriage
    {
        internal Transform spar,vane,main,aft;
        internal Vector3 fixedPoint,front,middle,back;
    }
    readonly List<ClCarriage> clCarriages=new List<ClCarriage>();
    Mesh clTracks;
    Vector3[] clTrackPoints;
    float clLastTravel=-1,clLastLeft,clLastRight;

    void BuildClTracks()
    {
        clTracks=new Mesh{name="Classic flap linkages"};
        clTracks.MarkDynamic();
        // Two parallel cheeks per link with six hard-edged faces each.
        int links=clCarriages.Count*3+(fiveGateLinks==null?0:fiveGateLinks.Count);
        clTrackPoints=new Vector3[links*2*6*4];
        var indices=new int[clTrackPoints.Length/4*6];
        for(int k=0,m=0;k<clTrackPoints.Length;k+=4){
            indices[m++]=k;indices[m++]=k+1;indices[m++]=k+2;
            indices[m++]=k;indices[m++]=k+2;indices[m++]=k+3;
        }
        clTracks.vertices=clTrackPoints;
        clTracks.triangles=indices;
        var obj=new GameObject("Classic flap linkages");
        obj.transform.SetParent(root,false);
        obj.AddComponent<MeshFilter>().sharedMesh=clTracks;
        obj.AddComponent<MeshRenderer>().sharedMaterial=Paint(Steel);
        ClTrackPose(0,0,0);
    }
    void ClTrackPose(float travel,float left,float right)
    {
        if(travel==clLastTravel&&Mathf.Abs(clLastLeft-left)<.0005f&&Mathf.Abs(clLastRight-right)<.0005f)return;
        clLastTravel=travel;clLastLeft=left;clLastRight=right;
        int k=0;
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
            clTrackPoints[k++]=a;clTrackPoints[k++]=b;clTrackPoints[k++]=c;clTrackPoints[k++]=d;
        }
        void Rail(Vector3 a,Vector3 b,Vector3 axis,float width,float scale=1){
            var x=axis*(.009f*scale);
            var y=Vector3.Cross(b-a,axis).normalized*width;
            for(int j=-1;j<=1;j+=2){
                var offset=axis*(.034f*j*scale);
                var p=a+offset;var q=b+offset;
                Quad(p-x-y,p-x+y,p+x+y,p+x-y);
                Quad(q-x-y,q+x-y,q+x+y,q-x+y);
                Quad(p-x-y,p+x-y,q+x-y,q-x-y);
                Quad(p-x+y,q-x+y,q+x+y,p+x+y);
                Quad(p-x-y,q-x-y,q-x+y,p-x+y);
                Quad(p+x-y,p+x+y,q+x+y,q+x-y);
            }
        }
        Matrix4x4 Local(Transform t)=>Matrix4x4.TRS(t.localPosition,t.localRotation,Vector3.one);
        foreach(var link in clCarriages){
            var frame=Local(link.spar);
            for(var parent=link.spar.parent;parent!=root;parent=parent.parent)frame=Local(parent)*frame;
            var axis=frame.MultiplyVector(Vector3.right);
            var p=frame.MultiplyPoint3x4(link.fixedPoint);
            frame*=Local(link.vane);
            var q=frame.MultiplyPoint3x4(link.front);
            frame*=Local(link.main);
            var r=frame.MultiplyPoint3x4(link.middle);
            frame*=Local(link.aft);
            var t=frame.MultiplyPoint3x4(link.back);
            Rail(p,q,axis,.036f);Rail(q,r,axis,.026f);Rail(r,t,axis,.020f);
        }
        if(fiveGateLinks!=null)foreach(var link in fiveGateLinks){
            var gate=link.gate.pivot;
            var frame=Local(gate.parent);
            for(var parent=gate.parent.parent;parent!=root;parent=parent.parent)frame=Local(parent)*frame;
            var end=Local(gate).MultiplyPoint3x4(link.clevis);
            var p=frame.MultiplyPoint3x4(link.CrankPin(end));
            var q=frame.MultiplyPoint3x4(end);
            Rail(p,q,frame.MultiplyVector(Vector3.up),.006f,.34f);
        }
        clTracks.vertices=clTrackPoints;
        clTracks.RecalculateNormals();
        clTracks.RecalculateBounds();
    }

    void ClLeading(int s,int i,Transform spar,Vector3 origin,float a,float b)
    {
        // Two inner Krueger leaves fold under the wing. The outer cuff is
        // divided at flex stations, with three pairs of actuator tracks.
        bool k=i<2;
        float r=i==1?(original?4.096f:4.437f):b;
        float t=k?.021f:.069f;
        var p=ClFoil(s,a,t,k?-1:0);
        var axis=(ClFoil(s,r,t,k?-1:0)-p)*s;
        var g=Begin(k?"CL Krueger":"Slat",spar,p,origin);
        slats.Add(new Joint(g,axis,1));
        if(k){
            Vector3 Leaf(float u,float v,float f){
                float x=Mathf.Lerp(a+.007f,r-.007f,u);
                float chord=Mathf.Lerp(.063f,.012f,Mathf.InverseLerp(3.40f,4.30f,x));
                return ClFoil(s,x,.021f+chord*v,-1)-Vector3.up*(.014f-.009f*f);
            }
            foreach(int f in new[]{-1,1})Grid(Al,8,8,(u,v)=>Leaf(u,v,f),s*f<0);
            foreach(float end in new[]{0f,1f})
                Grid(Steel,8,1,(u,v)=>Leaf(u,end,v*2-1),end==0?s>0:s<0);
            for(int j=0;j<8;j++)Rod(InletMetal,Leaf(j/8f,1,0),Leaf((j+1)/8f,1,0),.021f,16);
            foreach(float u in new[]{.17f,.78f}){
                var pin=Leaf(u,0,-1);
                Rod(Steel,pin,Leaf(u,.46f,-1),.017f,10);
                Rod(Al,pin-axis.normalized*.043f,pin+axis.normalized*.043f,.029f,12);
            }
            if(i==1&&!original){
                Begin("Fixed nacelle cuff",spar,origin,origin);
                foreach(int f in new[]{1,-1})
                    Grid(Al,12,12,(u,v)=>ClFoil(s,Mathf.Lerp(r,b,u),.069f*v*v,f)+Vector3.up*(.004f*f),s*f<0);
            }
        }else{
            foreach(int f in new[]{-1,1})
                Grid(InletMetal,6,14,(u,v)=>ClFoil(s,Mathf.Lerp(a,b,u),.069f*v*v,f),s*f<0);
            Grid(Steel,6,2,(u,v)=>ClFoil(s,Mathf.Lerp(a,b,u),.069f,2*v-1),s<0);
            foreach(float x in new[]{a,b})Grid(Al,12,1,(u,v)=>ClFoil(s,x,.069f*u*u,2*v-1),x==a?s>0:s<0);
            foreach(float x in new[]{6.14f,7.94f,9.14f,10.98f,12.11f,13.81f})if(x>a&&x<b){
                var end=ClFoil(s,x,.066f,0);
                for(int j=0;j<4;j++){
                    Vector3 Track(float q)=>end+V(0,.126f*q-.049f*q*q,-.305f*q);
                    Rod(Steel,Track(.25f*j),Track(.25f*(j+1)),.016f,10);
                }
            }
        }
    }
}
