using UnityEngine;

internal sealed partial class Jet
{
    // Dedicated glossy swatches keep the leather separate from the matte
    // enamel palette without requiring one material per seat.
    const int ErBlue=0x115283f,ErRed=0x1a3222c;
    void ErCabin()
    {
        Paint(ErBlue).SetFloat("_Glossiness",.46f);
        Paint(ErRed).SetFloat("_Glossiness",.42f);
        ShortBoeingFloor(0x333947,0x252c3a);
        for(int s=-1;s<=1;s+=2)
            Box(0xc7c3ae,V(.264f*s,-.471f,.92f),V(.012f,.006f,28.70f));
        NGCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<ErSeats.Rows;row++){
                int count=ErSeats.Columns(row,s);
                if(count==0)continue;
                float z=ErSeats.Row(row),span=.49f*count-.124f;
                Box(Steel,V(s*(.353f+span*.5f),-.136f,z),V(span,.05f,.093f));
                for(int n=0;n<count;n++){
                    int id=ErSeats.First(row)+(row==0?n:2*n+(s>0?1:0));
                    ErSeats.Seat(id,out float x,out float station);
                    Armrest(x-s*.245f,z,false,n==0,false);
                    CabinSeat(x,station,.436f,false);
                    if(n==count-1)Armrest(x+s*.245f,z,false,false,count==3);
                    if(CabinHasTray(id))ErTrayMount(x,z);
                }
            }
        }
        Begin("737-900ER service areas",cabin,Vector3.zero);
        EightPartitions();
        Galley(-1,ErSeats.FrontGalley,1);
        Galley(-1,ErSeats.RearGalley);
        NGLavatory(-1,ErSeats.FrontLav,ErSeats.FrontPartition,1);
        CeoJumpseat(-.627f,ErSeats.FrontBulkhead-.03f);
        CeoJumpseat(-1.081f,ErSeats.FrontBulkhead-.03f);
        for(int s=-1;s<=1;s+=2){
            NGLavatory(s,ErSeats.RearPartition,ErSeats.RearLav,s<0?2:3);
            foreach(float z in new[]{ErSeats.ForwardExit,ErSeats.AftExit,ErSeats.MidExit}){
                var q=Quaternion.Euler(0,0,s*25);
                var pos=Skin(s,z,.436f,-.079f);
                Box(0xf3ead9,pos,V(.026f,.091f,.273f),q);
                Legend("EXIT",pos+q*V(-s*.016f,0,0),.043f,0xac292d,-25,s*90);
                var p=Skin(s,z,.082f,-.086f);
                Box(Marker,p,V(.023f,.077f,.213f),Quaternion.Euler(0,0,5*s));
                Rod(Al,p+V(-s*.028f,0,-.076f),p+V(-s*.028f,0,.076f),.012f,8);
                for(int j=-1;j<=1;j+=2)
                    Box(Steel,p+V(-s*.015f,0,j*.073f),V(.031f,.036f,.021f));
            }
        }
        CeoJumpseat(-.642f,ErSeats.RearPartition-.004f);
        CeoJumpseat(-1.093f,ErSeats.RearPartition-.004f);
        // Narrow folded attendant position against the starboard pier
        // between the two shortened banks, clear of the hatch glazing.
        Box(Tray,V(1.526f,.141f,-5.172f),V(.404f,1.236f,.053f));
        Box(Tray,V(1.488f,.837f,-5.172f),V(.326f,.157f,.053f));
        WovenPad(classic?ClassicHide:ErBlue,V(1.524f,.411f,-5.243f),Quaternion.identity,.386f,.652f,.087f,.048f,0,.13f);
        Upholstery(ErRed,V(1.49f,.823f,-5.238f),Quaternion.identity,.307f,.152f,.079f,.028f,0);
        Box(Dark,V(1.527f,-.102f,-5.296f),V(.394f,.387f,.074f));
        for(int j=-1;j<=1;j+=2)
            Box(Rubber,V(1.522f+j*.073f,.449f,-5.292f),V(.032f,.49f,.011f),Quaternion.Euler(0,0,-j*15));
        Box(Al,V(1.522f,.206f,-5.301f),V(.083f,.059f,.016f));
        BuildCabinShades();
        BuildErTrays();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        NGDetailPass();
    }

    void ErSigns()
    {
        for(int s=-1;s<=1;s+=2){
            // Bridge the interrupted bins over the two-seat service unit.
            Box(0xe0dfd9,V(1.019f*s,1.095f,ErSeats.MidExit),V(.598f,.096f,.744f));
            Box(0x9ca6b1,V(.757f*s,1.288f,ErSeats.MidExit),V(.103f,.338f,.739f),Quaternion.Euler(0,0,s*11));
        }
        foreach(float z in new[]{ErSeats.FrontPartition,ErSeats.ForwardExit,
                                  ErSeats.AftExit,ErSeats.MidExit,ErSeats.RearPartition}){
            ExitSign(z==ErSeats.AftExit||z==ErSeats.RearPartition?-1:1,z);
            Box(Tray,V(0,1.652f,z),V(.329f,.134f,.037f));
        }
        Box(0xfff4cd,V(0,1.529f,ErSeats.MidExit+.026f),V(.394f,.109f,.008f));
        Legend("EXIT",V(0,1.529f,ErSeats.MidExit+.031f),.066f,0xa72824,0,180);
    }

    void ErLeather(float x,float z,float w)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float dx,float h,float d)=>V(x,.328f,z-.224f)+q*V(dx,h-.328f,d);
        var flat=Quaternion.Euler(-90,0,0);
        WovenPad(classic?ClassicHide:ErBlue,V(x,-.059f,z),flat,w,.46f,.102f,.069f,.007f);
        // Individual cushion crowns and recessed parallel panel seams.
        float seed=x*17.4f+z*4.33f;
        for(int s=-1;s<=1;s+=2){
            Grid(classic?ClassicHide:ErBlue,5,5,(u,v)=>V(x+s*w*(.268f+.191f*u),
                -.006f+.013f*Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI),z+.388f*(v-.5f)),s>0);
            Box(0x6c7682,V(x+s*w*.264f,-.003f,z),V(.002f,.002f,.341f));
        }
        WovenPad(classic?ClassicHide:ErBlue,P(0,.239f,0),q,w,.627f,.098f,.062f,.006f,.041f);
        // Curved side bolsters, lumbar pad and small diagonal gathers from
        // the stitched channels. Vary crease phase without per-seat materials.
        Vector3 Front(float u,float v){
            float edge=Mathf.Abs(u), seam=edge-.59f;
            float rise=Mathf.Sin(Mathf.PI*v);
            float d=.052f+.028f*rise+.011f*rise*edge;
            d-=.015f*Mathf.Exp(-140*seam*seam);
            d+=.005f*Mathf.Sin(28*v+8*u+seed)*Mathf.Exp(-12*seam*seam)*rise;
            d+=.004f*Mathf.Cos(seed+22*u+6*v)*Mathf.Pow(v,5);
            return P(u*w*(.462f-.023f*v),.016f+.521f*v,d);
        }
        Grid(classic?ClassicHide:ErBlue,14,12,(u,v)=>Front(2*u-1,v));
        for(int s=-1;s<=1;s+=2){
            Grid(classic?ClassicHide:ErBlue,2,12,(u,v)=>Vector3.Lerp(Front(s,v),
                P(s*w*(.478f-.022f*v),.016f+.521f*v,.019f),u),s<0);
            Grid(classic?0xa24a3d:0x667584,1,10,(u,v)=>Front(s*(.593f+.01f*u),v)+q*V(0,0,.003f),s<0);
            // Visible puckering and stitched piping continue under the cap.
            Grid(0x28384a,1,7,(u,v)=>P(s*w*(.431f+.008f*u),.018f+.491f*v,-.039f),s>0);
        }
        Grid(0x2a3948,8,1,(u,v)=>Front((u-.5f)*1.1f,.627f+.005f*v)+q*V(0,0,.003f));
        ErHeadrest(P(0,.616f,.008f),q,w*.965f,seed);
        // Soft fabric pocket, raised lip and printed safety card.
        Upholstery(0x213650,P(0,.061f,-.068f),q,w*.89f,.177f,.051f,.024f,0);
        Box(0xf2f0dd,P(-.047f,.132f,-.094f),V(.194f,.078f,.007f),q);
        Box(0xaa262e,P(-.047f,.159f,-.099f),V(.19f,.015f,.004f),q);
        Box(0x354761,P(0,.129f,-.103f),V(w*.875f,.023f,.012f),q);
        Grid(classic?ClassicHide:ErBlue,8,3,(u,v)=>P((u-.5f)*w*.849f,.126f-.136f*v,
            -.108f-.015f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*v)));
    }

    static readonly float[] erCapX={-1,-.91f,-.74f,-.43f,0,.43f,.74f,.91f,1};
    static readonly float[] erCapY={-1,-.735f,-.51f,0,.51f,.77f,1};
    static readonly float[] erCapZ={-1,-.53f,0,.53f,1};

    void ErHeadrest(Vector3 center,Quaternion q,float width,float seed)
    {
        // Project six matching grids onto the rounded cover. Every patch
        // samples the same analytic normals at its borders, including the
        // corner rolls. Neither large face contains a central triangle fan.
        const float r=.052f,h=.110f,d=.0785f;
        float w=width*.5f;
        Vector3 Point(float x,float y,float z){
            var p=V(x*w,y*h,z*d);
            var core=V(Mathf.Clamp(p.x,r-w,w-r),Mathf.Clamp(p.y,r-h,h-r),Mathf.Clamp(p.z,r-d,d-r));
            var n=(p-core).normalized;
            var skin=core+r*n;
            float u=skin.x/w,v=skin.y/h;
            float crown=(1-u*u)*(1-v*v);
            float roll=Mathf.Max(0,v);
            float gather=roll*roll*Mathf.Sin(seed+11*u+2*v);
            // Small top-edge gathers and a convex padded centre. The left
            // and right returns follow the taper of the underlying foam.
            skin.x*=1-.041f*roll;
            skin.y+=.003f*(1-u*u)+.0016f*gather;
            skin.z+=n.z*(.006f*crown+.0016f*gather);
            var normal=V(n.x+.057f*u*(1-v*v)*n.z*n.z,
                         n.y+.109f*v*(1-u*u)*n.z*n.z+.022f*gather,n.z);
            flatNormals[vertices.Count]=q*normal.normalized;
            return center+q*skin;
        }
        float X(float u)=>erCapX[Mathf.RoundToInt(8*u)];
        float Y(float u)=>erCapY[Mathf.RoundToInt(6*u)];
        float Z(float u)=>erCapZ[Mathf.RoundToInt(4*u)];
        for(int side=-1;side<=1;side+=2){
            int first=vertices.Count;
            Grid(six?SixLeather:cl400?FourLeather:classic?ClassicCover:ErRed,8,6,(u,v)=>Point(X(u),Y(v),side),side<0);
            // Welt and saddle stitches reference the actual lower ring.
            // Interpolate on the adjacent quads so the seam stays attached.
            Vector3 Edge(int i,float t,float lift){
                var p=vertices[first+9+i];
                return offset+Vector3.Lerp(p,vertices[first+18+i],t)+q*V(0,0,side*lift);
            }
            Grid(six?0x202734:cl400?0x172437:classic?0x983f36:0x7d2028,8,1,(u,v)=>Edge(Mathf.RoundToInt(8*u),.10f*v,.00075f),side<0);
            for(int k=1;k<7;k++){
                var a=Edge(k,.168f,.00095f);var b=Edge(k+1,.168f,.00095f);
                var dy=q*V(0,.00105f,0);
                for(int j=0;j<3;j++){
                    var u=Vector3.Lerp(a,b,(j+.13f)/3);
                    var v=Vector3.Lerp(a,b,(j+.85f)/3);
                    if(side>0)Panel(six?0x79838d:cl400?0x788490:classic?0xd3937b:0xc66862,u,v,v+dy,u+dy);
                    else Panel(six?0x79838d:cl400?0x788490:classic?0xd3937b:0xc66862,v,u,u+dy,v+dy);
                }
            }
            Grid(six?SixLeather:cl400?FourLeather:classic?ClassicCover:ErRed,4,6,(u,v)=>Point(side,Y(v),Z(u)),side>0);
            Grid(six?SixLeather:cl400?FourLeather:classic?ClassicCover:ErRed,8,4,(u,v)=>Point(X(u),side,Z(v)),side>0);
        }
    }

    static Vector3 ErPivot(float x,float z)=>V(x,.19f,z-.289f);
    static readonly Quaternion ErLean=Quaternion.Euler(-8,0,0);
    static Vector3 ErSpindle(Vector3 pivot)=>pivot+ErLean*V(0,.288f,-.020f);
    void ErTrayMount(float x,float z)=>TrayMount(ErPivot(x,z));
    void TrayMount(Vector3 p)
    {
        if(!a388)Rod(Al,p-V(.193f,0,0),p+V(.193f,0,0),.011f,8);
        for(int j=-1;j<=1;j+=2){
            var a=p+V(.192f*j,0,0);
            if(a388){
                a+=ArmBase388;
                Rod(Steel,a,a+V(0,0,.048f),.012f,9);
            }else Rod(Steel,a,a+V(0,-.112f,.027f),.011f,8);
            Rod(0xddd9ce,a-V(.009f,0,0),a+V(.009f,0,0),.018f,10);
        }
        // The button, axle, bearing and fixed backing all follow the same
        // eight-degree recline. The shaft passes through the moving lever.
        var spindle=ErSpindle(p);
        var axis=ErLean*Vector3.forward;
        Upholstery(Dark,spindle+.036f*axis,ErLean,.082f,.035f,.052f,.012f,0);
        Rod(Steel,spindle+.017f*axis,spindle-.007f*axis,.0062f,10);
        Rod(Al,spindle-.0058f*axis,spindle-.0082f*axis,.0088f,12);
    }

    // Build one table template. Store rigid transforms by seat index and
    // upload a single batched mesh only when one or more tables are moving.
    struct ErTray
    {
        internal Vector3 pivot;
        internal Quaternion tilt;
        internal int start;
        internal bool open;
        internal float value;
    }
    ErTray[] trayStates;
    Mesh trayMesh;
    Vector3[] trayRest,trayNormals,tablePoints,tableNormals;
    int latchStart;
    bool traysMoving;
    internal int TrayCount{get;private set;}
    bool CabinHasTray(int index)=>a388?HasTray388(index):concorde?index>=ConcordeSystems.FlightCrew&&index<ConcordeSystems.Capacity:xlr?XlrSeats.HasTray(index):a319n?Neo19Seats.HasTray(index):a318?A318Seats.HasTray(index):original?OriginalSeats.HasTray(index):six?SixSeats.HasTray(index):cl500?FiveSeats.HasTray(index):cl400?FourSeats.HasTray(index):cl300?ClHasTray(index):classic?ClassicSeats.HasTray(index):ErSeats.HasTray(index);
    internal float TrayPosition(int index)=>trayStates!=null&&CabinHasTray(index)?trayStates[index].value:0;
    void TrayTemplate()
    {
        // Local +Y runs from the hinge to the lip. +Z is the dining face.
        int tray=a388?Shell388Seat:concorde?0x303b4b:a319n?0xc6cfd5:a318?0xd0d3d4:original?0xc7b394:six?0x4c4e53:cl500?0xb3b6bb:cl400?0xd4d2c9:cl300?0x534841:0xd9d5c6,print=original?0x665443:six?0xe4e2de:cl300?0xdad0bd:0x65717b,red=six?0xf5b843:cl300?0xd89774:0xa93132;
        Upholstery(tray,V(0,.135f,0),Quaternion.identity,.371f,.267f,.018f,.023f,0);
        // Single-sided printed safety strip. The buckle, retracting table
        // and upright back symbols stay on the underside when deployed.
        void Ink(int color,float x,float y,float w,float h,float depth,float angle=0){
            var c=V(x,y,-depth);var q=Quaternion.Euler(0,0,angle);
            var a=q*V(w*.5f,0,0);var b=q*V(0,h*.5f,0);
            Panel(color,c-a+b,c+a+b,c+a-b,c-a-b);
        }
        Ink(print,0,.15f,.313f,.081f,.0096f);
        Ink(tray,0,.15f,.309f,.077f,.010f);
        for(int j=-1;j<=1;j++){
            Ink(red,j*.1f,.173f,.094f,.012f,.0104f);
            Ink(print,j*.1f,.119f,.078f,.002f,.0104f);
        }
        Ink(print,-.10f,.144f,.082f,.009f,.0104f);
        Ink(print,-.104f,.144f,.035f,.023f,.0108f);
        Ink(tray,-.104f,.144f,.025f,.013f,.0112f);
        Ink(red,-.1f,.144f,.013f,.008f,.0116f);
        Ink(print,-.018f,.145f,.006f,.037f,.0104f);
        Ink(print,.006f,.14f,.045f,.005f,.0104f);
        Ink(red,.021f,.152f,.024f,.004f,.0104f,55);
        Ink(red,.024f,.16f,.012f,.004f,.0108f);
        Ink(print,.087f,.144f,.008f,.038f,.0104f,8);
        Ink(print,.103f,.13f,.037f,.007f,.0104f);
        Ink(red,.111f,.154f,.023f,.004f,.0104f,-38);
        Ink(red,.101f,.156f,.004f,.012f,.0108f);
        // Moulded, rolled edge of the cup recess rather than a printed circle.
        Grid(tray,24,2,(u,v)=>V(.104f+(.036f+.006f*v)*Mathf.Cos(Tau*u),
            .072f+(.036f+.006f*v)*Mathf.Sin(Tau*u),.0091f+.0025f*Mathf.Sin(v*Mathf.PI)),true);
        Grid(print,24,1,(u,v)=>V(.104f+(.035f+.0014f*v)*Mathf.Cos(Tau*u),
            .072f+(.035f+.0014f*v)*Mathf.Sin(Tau*u),.00955f),true);
        if(a388){
            Rod(Steel,V(-.195f,0,0),V(.195f,0,0),.008f,9);
            armStart388=vertices.Count;
            for(int j=-1;j<=1;j+=2){
                var a=V(.192f*j,0,0);
                Rod(0x787f87,a,a+ArmBase388,.009f,9);
                Rod(0x777f85,a-V(.009f,0,0),a+V(.009f,0,0),.014f,9);
            }
        }
        latchStart=vertices.Count;
        Upholstery(print,V(0,-.02f,0),Quaternion.identity,.031f,.065f,.011f,.012f,0);
        Box(tray,V(0,-.039f,-.007f),V(.019f,.012f,.006f));
        trayRest=vertices.ToArray();
    }
    void BuildErTrays()
    {
        var node=Begin(concorde?"Concorde folding tables":xlr?"A321 XLR folding tables":a319n?"A319neo folding tables":a318?"A318 folding tables":original?"737-200 folding tables":six?"737-600 folding tables":clSeries?ClName+" folding tables":classic?"A321 classic folding tables":"737-900ER folding tables",cabin,Vector3.zero);
        TrayTemplate();
        trayStates=new ErTray[concorde?ConcordeSystems.Capacity:xlr?XlrSeats.Capacity:a319n?Neo19Seats.Capacity:a318?A318Seats.Capacity:original?OriginalSeats.Capacity:six?SixSeats.Capacity:cl500?FiveSeats.Capacity:cl400?FourSeats.Capacity:cl300?SevenSeats.Capacity:classic?ClassicSeats.Capacity:ErSeats.Capacity];
        for(int id=2;id<trayStates.Length;id++)if(CabinHasTray(id)){
            float x,z;
            if(concorde)ConcordeSystems.Seat(id,out x,out z);
            else if(xlr)XlrSeats.Seat(id,out x,out z);
            else if(a319n)Neo19Seats.Seat(id,out x,out z);
            else if(a318)A318Seats.Seat(id,out x,out z);
            else if(original)OriginalSeats.Seat(id,out x,out z);
            else if(six)SixSeats.Seat(id,out x,out z);
            else if(cl500)FiveSeats.Seat(id,out x,out z);
            else if(cl400)FourSeats.Seat(id,out x,out z);
            else if(cl300)SevenSeats.Seat(id,out x,out z);
            else if(classic)ClassicSeats.Seat(id,out x,out z);
            else ErSeats.Seat(id,out x,out z);
            trayStates[id].pivot=concorde?V(x,ConcordeSystems.Floor(z)+.544f,z-.267f):ErPivot(x,z);
            trayStates[id].start=TrayCount++*trayRest.Length;
        }
        tablePoints=new Vector3[TrayCount*trayRest.Length];
        for(int j=0;j<TrayCount;j++)System.Array.Copy(trayRest,0,tablePoints,j*trayRest.Length,trayRest.Length);
        trayMesh=new Mesh{name=node.name};
        trayMesh.MarkDynamic();
        trayMesh.vertices=tablePoints;
        trayMesh.subMeshCount=faces.Count;
        var coats=new Material[faces.Count];
        int group=0;
        foreach(var source in faces){
            int n=source.Value.Count;
            var triangles=new int[n*TrayCount];
            for(int j=0;j<TrayCount;j++)for(int k=0;k<n;k++)
                triangles[j*n+k]=source.Value[k]+j*trayRest.Length;
            trayMesh.SetTriangles(triangles,group,false);
            coats[group++]=Paint(source.Key);
        }
        vertices.Clear();faces.Clear();
        trayMesh.RecalculateNormals();
        tableNormals=trayMesh.normals;
        trayNormals=new Vector3[trayRest.Length];
        System.Array.Copy(tableNormals,trayNormals,trayRest.Length);
        for(int id=2;id<trayStates.Length;id++)if(CabinHasTray(id))PoseErTray(id);
        trayMesh.vertices=tablePoints;
        trayMesh.normals=tableNormals;
        trayMesh.bounds=concorde?new Bounds(V(0,.08f,4),V(2.72f,.95f,40f)):xlr?new Bounds(V(0,.34f,-3.4f),V(3.66f,.65f,23.6f)):a319n?new Bounds(V(0,.337f,5.48f),V(3.66f,.43f,18.12f)):a318?new Bounds(V(0,.337f,5.55f),V(3.66f,.43f,13.3f)):original?new Bounds(V(0,.337f,5),V(3.54f,.43f,12.4f)):(six||cl500)?new Bounds(V(0,.337f,6),V(3.54f,.43f,13.5f)):cl400?new Bounds(V(0,.337f,3.1f),V(3.54f,.43f,19.3f)):cl300?new Bounds(V(0,.337f,4.7f),V(3.54f,.43f,17f)):classic?new Bounds(V(0,.337f,-1),V(3.7f,.43f,28f)):new Bounds(V(0,.337f,1.55f),V(3.54f,.43f,26.8f));
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=trayMesh;
        node.gameObject.AddComponent<MeshRenderer>().sharedMaterials=coats;
    }
    void PoseErTray(int id)=>PoseTray(id,tablePoints,tableNormals);
    void PoseTray(int id,Vector3[] points,Vector3[] normals)
    {
        var t=trayStates[id];
        var tilt=Quaternion.Euler(-8-82*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.2f,1,t.value)),0,0);
        var latch=ErLean*Quaternion.Euler(0,0,90*Mathf.SmoothStep(0,1,t.value*5));
        var spindle=ErSpindle(t.pivot);
        trayStates[id].tilt=tilt;
        var arm=a388?ArmAngle388(t.value):Quaternion.identity;
        var hinge=a388?t.pivot+ArmBase388-arm*ArmBase388:t.pivot;
        for(int i=0;i<trayRest.Length;i++){
            bool plate=i<latchStart;
            var rotation=plate?(a388&&i>=armStart388?arm:tilt):latch;
            points[t.start+i]=(plate?hinge:spindle)+rotation*trayRest[i];
            normals[t.start+i]=rotation*trayNormals[i];
        }
    }
    internal void ToggleTray(int index)
    {
        if(trayStates==null||!CabinHasTray(index))return;
        trayStates[index].open=!trayStates[index].open;
        traysMoving=true;
    }
    internal void StepTrays(float dt)
    {
        if(a388){if(traysMoving&&dt>0)StepTables388(dt);return;}
        if(!traysMoving||!trayMesh||!(dt>0))return;
        traysMoving=false;
        for(int id=2;id<trayStates.Length;id++){
            float target=trayStates[id].open?1:0;
            if(trayStates[id].value==target)continue;
            float f=Mathf.MoveTowards(trayStates[id].value,target,dt/.61f);
            trayStates[id].value=f;
            traysMoving|=f!=target;
            PoseErTray(id);
        }
        trayMesh.vertices=tablePoints;
        trayMesh.normals=tableNormals;
    }
    internal bool FindTray(Ray localRay,float maxDistance,out int index,out float distance)
    {
        index=-1;distance=maxDistance;
        if(trayStates==null)return false;
        var panel=new Bounds(V(0,.141f,0),V(.374f,.294f,.036f));
        for(int id=2;id<trayStates.Length;id++){
            if(!CabinHasTray(id))continue;
            var t=trayStates[id];
            if(a388&&!SeatLevel388(localRay.origin,id))continue;
            var rel=localRay.origin-(a388?MovingHinge388(id):t.pivot);
            if(rel.sqrMagnitude>(distance+.35f)*(distance+.35f))continue;
            var inverse=Quaternion.Inverse(t.tilt);
            var ray=new Ray(inverse*rel,inverse*localRay.direction);
            if(panel.IntersectRay(ray,out float d)&&d>0&&d<distance){distance=d;index=id;}
        }
        return index>=0;
    }
}
