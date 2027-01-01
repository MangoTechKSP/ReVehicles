using UnityEngine;

internal sealed partial class Jet
{
    // D6-58325-6, 2.4.7 upper plan. Keep the two-class -700 seat stations,
    // but set the hanging divider on the pier just ahead of frame 13.
    const float ClDivider=12.97f;
    const int ClIvory=0xe3ded0, ClWalnut=0x534841, ClBlue=0x263856;
    static bool ClHasTray(int index)
    {
        int row=SevenSeats.RowOf(index);
        return row>=2&&row!=9&&row<SevenSeats.Rows-1;
    }
    string ClName=>cl500?"737-500":cl400?"737-400":"737-300";
    int ClColumns(int row)=>cl500?FiveSeats.Columns(row):cl400?FourSeats.Columns(row):SevenSeats.Columns(row);
    int ClRows=>cl500?FiveSeats.Rows:cl400?FourSeats.Rows:SevenSeats.Rows;
    float ClRow(int row)=>cl500?FiveSeats.Row(row):cl400?FourSeats.Row(row):SevenSeats.Row(row);
    float ClRearLav=>cl500?FiveSeats.RearLav:cl400?FourSeats.RearLav:SevenSeats.RearLav;
    float ClRearGalley=>cl500?FiveSeats.RearGalley:cl400?FourSeats.RearGalley:SevenSeats.RearGalley;
    float ClClassBreak=>cl500?FiveSeats.Divider:cl400?FourSeats.Divider:ClDivider;

    void ClCabin()
    {
        if(cl500){
            ShortBoeingFloor(0x384153,0x273954);
            Paint(FiveBolster).SetFloat("_Glossiness",.39f);
        }else if(cl400){
            ShortBoeingFloor(0x434956,0x252a38);
            Paint(FourLeather).SetFloat("_Glossiness",.47f);
            Paint(FourInset).SetFloat("_Glossiness",.37f);
        }else ShortBoeingFloor(0x454656,0x303140);
        for(int s=-1;s<=1;s+=2){
            float start=SevenSeats.RunnerStart,end=cl500?FiveSeats.RunnerEnd:cl400?FourSeats.RunnerEnd:SevenSeats.RunnerEnd;
            Box(0xd1c3a1,V(.261f*s,-.471f,(start+end)/2),V(.014f,.005f,start-end));
            Box(0x907466,V(.236f*s,-.472f,(start+end)/2),V(.007f,.004f,start-end));
        }
        ClCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<ClRows;row++){
                bool first=row<2;
                int count=ClColumns(row);
                float pitch=first?.69f:.49f,z=ClRow(row);
                Box(Steel,V((!first&&count==2?.78f:1.02f)*s,-.136f,z),V(pitch*count-.125f,.05f,.093f));
                for(int col=0;col<count;col++){
                    int id=(cl500?FiveSeats.First(row):cl400?FourSeats.First(row):SevenSeats.First(row))+2*col+(s>0?1:0);
                    float x,station;
                    if(cl500)FiveSeats.Seat(id,out x,out station);
                    else if(cl400)FourSeats.Seat(id,out x,out station);
                    else SevenSeats.Seat(id,out x,out station);
                    Armrest(x-s*pitch*.5f,z,first,col==0,false);
                    CabinSeat(x,station,first?.57f:.436f,first);
                    if(col==count-1)Armrest(x+s*pitch*.5f,z,first,false,first||count==3);
                    if(CabinHasTray(id))ErTrayMount(x,z);
                }
            }
        }
        Begin(ClName+" service modules",cabin,Vector3.zero);
        EightPartitions(ClClassBreak);
        ClForwardService();
        if(cl400)FourEntry();
        float rear=cl500?FiveSeats.RearPartition:cl400?FourSeats.RearPartition:SevenSeats.RearPartition;
        if(cl500)FiveService();else CrewStation(-1,rear);
        Galley(-1,ClRearGalley);
        for(int s=-1;s<=1;s+=2){
            NGLavatory(s,rear+.028f,ClRearLav,s<0?2:3);
            if(cl400){
                SevenHatch(s,FourSeats.ForwardExit);
                SevenHatch(s,FourSeats.AftExit);
            }else SevenHatch(s,cl500?FiveSeats.Exit:SevenSeats.Exit);
        }
        BuildCabinShades();
        BuildErTrays();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        ClDetailPass();
    }

    void ClSeat(float x,float z,float w,bool first)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float u,float h,float d)=>V(x,.328f,z-.224f)+q*V(u,h-.328f,d);
        int fabric=first?0x673847:0x21375b,face=first?0x794451:0x304972;
        WovenPad(fabric,V(x,-.058f,z),Quaternion.Euler(-90,0,0),w,.46f,.103f,.058f,.008f);
        WovenPad(fabric,P(0,.269f,0),q,w,.683f,.093f,.058f,.01f,.031f);
        // Individually fluted cloth inset, with a stitched border on each side.
        Vector3 Insert(float u,float v){
            float t=2*u-1;
            float d=.06f+.02f*(1-t*t)*Mathf.Sin(Mathf.PI*v)-.004f*Mathf.Cos(10*Mathf.PI*u);
            return P(t*w*.354f,.008f+.527f*v,d);
        }
        Grid(face,20,6,Insert);
        for(int s=-1;s<=1;s+=2){
            WovenPad(fabric,P(s*w*.403f,.281f,.054f),q,w*.168f,.554f,.095f,.036f,.007f,.066f);
            Grid(0x988d8a,1,7,(u,v)=>Insert(s<0?.055f+.005f*u:.94f+.005f*u,v)+q*V(0,0,.0018f));
            if(first)Upholstery(face,P(s*.227f,.567f,.093f),q*Quaternion.Euler(0,-s*21,0),.091f,.203f,.104f,.035f,.007f);
        }
        // The cap and fabric cover follow one cross section, including the
        // crown. The cover is the centre panel itself, avoiding coplanar film.
        Vector3 Cap(float t,float a){
            float h=Mathf.Sin(a),d=Mathf.Cos(a);
            float edge=Mathf.Max(0,(Mathf.Abs(t)-.82f)/.18f);
            float bulge=1-.32f*edge*edge;
            return P(w*.481f*t,.602f+.116f*h*bulge,.007f+.084f*d*bulge);
        }
        const float limit=.61f;
        float Angle(float v)=>Mathf.PI*(2*v-.5f);
        for(int j=-1;j<=1;j+=2){
            Grid(fabric,4,16,(u,v)=>Cap(j*(limit+(1-limit)*u),Angle(v)),j<0);
            int centre=vertices.Count;
            vertices.Add(P(j*w*.481f,.602f,.007f)-offset);
            var f=Indices(fabric);
            for(int k=0;k<16;k++){
                int a=centre+1+k,b=centre+1+(k+1)%16;
                vertices.Add(Cap(j,Angle(k/16f))-offset);
                f.Add(centre);f.Add(j>0?b:a);f.Add(j>0?a:b);
            }
        }
        Grid(fabric,6,6,(u,v)=>Cap((2*u-1)*limit,Mathf.PI*(1.125f+.75f*v)));
        Grid(0xe3e1d7,8,10,(u,v)=>Cap((2*u-1)*limit,Mathf.PI*(-.125f+1.25f*v)));
        Grid(first?ClBlue:0x924f52,4,4,(u,v)=>Cap((2*u-1)*.166f,Mathf.PI*(.787f+.152f*v))+q*V(0,.001f,-.0026f));
        // Leatherette backing, reading pouch, elastic lip and briefing card.
        Upholstery(ClWalnut,P(0,.254f,-.043f),q,w*.938f,.533f,.026f,.03f,0);
        Upholstery(0x353340,P(0,.052f,-.073f),q,w*.879f,.166f,.046f,.026f,.001f);
        Box(0xeae0ca,P(-.038f,.125f,-.093f),V(.212f,.078f,.008f),q);
        Box(0x9e433c,P(-.038f,.148f,-.098f),V(.196f,.016f,.004f),q);
        Box(fabric,P(0,.111f,-.1f),V(w*.89f,.023f,.016f),q);
        for(int k=-3;k<=3;k++)Box(0x686470,P(w*.105f*k,.037f,-.098f),V(.004f,.119f,.004f),q);
    }

    void ClCeiling()
    {
        upperCabin=Begin(cl500?"737-500 overhead services":cl400?"737-400 overhead services":"737-300 fixed shelves and fluorescent lights",cabin,Vector3.zero);
        float front=SevenSeats.FrontBulkhead,back=ClRearGalley-.463f;
        int bays=cl500?14:cl400?17:15;
        float len=(front-back)/bays;
        for(int n=0;n<bays;n++){
            float z=front-len*(n+.5f);
            Grid(ClIvory,14,4,(u,v)=>{
                float x=(u-.5f)*1.058f;
                return V(x,1.692f-.31f*x*x+.014f*Mathf.Sin(Mathf.PI*v),z+(v-.5f)*(len-.005f));
            });
            Box(0xada99d,V(0,1.679f,z),V(.101f,.023f,len-.005f));
            Box(ClIvory,V(0,1.665f,z),V(.086f,.012f,len-.018f));
            for(int s=-1;s<=1;s+=2){
                var q=Quaternion.Euler(0,0,-s*22);
                var p=V(.569f*s,1.592f,z);
                Box(0xa09789,p,V(.13f,.036f,len-.004f),q);
                Box(CoveEdge,p+q*V(0,-.018f,0),V(.112f,.008f,len-.026f),q);
                Box(EightLens,p+q*V(0,-.02f,0),V(.098f,.015f,len-.037f),q);
            }
        }
        for(int s=-1;s<=1;s+=2){
            void Run(float start,float end,int count){
                float l=(start-end)/count;
                for(int k=0;k<count;k++)ClBin(s,start-(k+.5f)*l,l-.009f);
            }
            Run(cl500?15.144f:cl400?14.622f:14.986f,ClClassBreak+.022f,2);
            Run(ClClassBreak-.022f,ClRearLav+.036f,cl500?9:cl400?13:11);
            for(int r=0;r<ClRows;r++){if(cl500)FivePsu(s,r);else ClPsu(s,r,ClRow(r),ClColumns(r));}
            for(int i=cl500?-17:cl400?-24:-18;i<=(cl500?13:16);i++){
                if(i==-1||i==0||cl400&&(i==-3||i==-2))continue;
                float z=(cl500?FiveSeats.Exit:cl400?FourSeats.ForwardExit:SevenSeats.Exit)+(i+.5f)*.508f;
                Grid(0xc9c4ba,12,2,(u,v)=>Skin(s,z+.018f*(v-.5f),-.174f+.71f*u,
                    -.058f-.008f*Mathf.Sin(v*Mathf.PI)),s>0);
            }
        }
        if(cl500)SevenSigns(FiveSeats.Exit,FiveSeats.RearPartition);else if(cl400)FourSigns();else SevenSigns();
    }

    void ClBin(int side,float z,float length)
    {
        // Low fixed shelf with a shallow, nearly flat upward-opening door,
        // inset release, continuous brightwork and a separate hinge strip.
        Vector3 End(float t,float u)=>V(side*(.63f+.16f*t-.043f*Mathf.Sin(t*Mathf.PI)),
            1.568f-.494f*t,z+(u-.5f)*length);
        ShelfLeaf(side,z,length*.5f,104f,8,End,End(.828f,.5f),()=>{
            Grid(ClIvory,8,1,End,side<0);
            if(cl400)FourBinTrim(side,z,length,End);
            if(cl500)FiveBinTrim(side,z,length,End);
            var p=End(.828f,.5f);
            var q=Quaternion.Euler(0,0,side*29);
            Box(0x655f59,p,V(.046f,.086f,.174f),q);
            Box(0xd0c9bb,p+q*V(-side*.024f,.011f,0),V(.025f,.046f,.142f),q);
            Rod(Al,p+q*V(-side*.037f,.009f,-.056f),p+q*V(-side*.037f,.009f,.056f),.008f,8);
        });
        for(int j=0;j<=1;j++){
            float a=z+(j-.5f)*length;
            Panel(0xb3ad9f,End(0,j),End(.58f,j),End(1,j),V(1.237f*side,1.12f,a),true);
            Panel(0xb3ad9f,End(0,j),V(1.237f*side,1.12f,a),V(1.10f*side,1.37f,a),V(.925f*side,1.553f,a),true);
        }
        Box(0x827d72,V(.634f*side,1.561f,z),V(.045f,.028f,length));
        Box(0xb2ad9f,V(.762f*side,1.102f,z),V(.048f,.083f,length));
        Box(Al,V(.733f*side,1.1f,z),V(.019f,.039f,length));
        Box(ClIvory,V(1.097f*side,1.062f,z),V(.684f,.073f,length));
        Box(Reading,V(1.435f*side,1.026f,z),V(.069f,.017f,length-.026f));
    }

    void ClPsu(int s,int row,float z,int count)
    {
        Vector3 P(float x,float y,float d)=>V(s*x,y,z+d);
        Box(0x817b72,P(1.093f,1.016f,0),V(.35f,.025f,.522f));
        Box(ClIvory,P(1.093f,1.001f,0),V(.33f,.014f,.508f));
        for(int k=0;k<count;k++){
            float station=.107f*(k-(count-1)*.5f);
            for(int j=-1;j<=1;j+=2){
                var p=P(1.09f+j*.079f,.991f,station);
                Rod(0x8a8173,p+V(0,.004f,0),p-V(0,.007f,0),.041f,12);
                Rod(j==1?Reading:Dark,p-V(0,.006f,0),p-V(0,.011f,0),.031f,12);
                if(j<0)Rod(ClIvory,p-V(0,.01f,0),p+V(.006f*s,-.024f,0),.02f,8);
            }
        }
        for(int k=0;k<6;k++)Box(0x696762,P(1.1f,.993f,-.18f-.011f*k),V(.158f,.004f,.004f));
        Box(Dark,P(1.1f,.993f,.187f),V(.186f,.012f,.043f));
        for(int k=-1;k<=1;k++)Box(k==0?0xd89442:ClIvory,P(1.1f+.053f*k,.984f,.187f),V(.036f,.008f,.026f));
        var label=P(.723f,1.1f,.156f);
        Box(ClWalnut,label,V(.013f,.044f,.096f));
        Legend((row+1).ToString(),label-V(.008f*s,0,0),.024f,Letter,0,s*90);
    }

    void ClForwardService()
    {
        // Only the closed lavatory and galley faces are modelled ahead
        // of the vestibule. Leave the flight deck jambs and door arcs clear.
        const float face=16.739f;
        for(int s=-1;s<=1;s+=2){
            Box(ClIvory,V(s*.883f,.183f,16.85f),V(.96f,1.326f,.222f));
            Box(ClIvory,V(s*.701f,1.111f,16.85f),V(.596f,.53f,.222f));
            Box(0x85786a,V(s*.42f,.454f,face-.008f),V(.027f,1.851f,.022f));
        }
        Box(0x786e62,V(-.739f,.423f,face-.008f),V(.602f,1.784f,.017f));
        for(int k=-1;k<=1;k+=2){
            float x=-.739f+.145f*k;
            Box(0xeee9db,V(x,.423f,face-.021f),V(.284f,1.751f,.015f));
            for(int i=0;i<7;i++)
                Box(0x99948b,V(x,-.372f+i*.028f,face-.03f),V(.221f,.011f,.005f));
        }
        Box(ClWalnut,V(-.739f,(original||cl500||six)?1.11f:.929f,face-.034f),V(.416f,.122f,.014f));
        Legend("LAVATORY",V(-.739f,(original||cl500||six)?1.134f:.953f,face-.043f),.038f,ClIvory);
        Box(0x388662,V(-.739f,(original||cl500||six)?1.083f:.902f,face-.044f),V(.12f,.018f,.006f));
        Box(Al,V(-.679f,.447f,face-.037f),V(.084f,.212f,.019f));
        Box(Dark,V(-.679f,.447f,face-.048f),V(.049f,.167f,.005f));
        Box(Al,V(.889f,.513f,face-.018f),V(.956f,.04f,.078f));
        for(int i=0;i<3;i++){
            float x=.581f+i*.308f;
            Box(0x887f73,V(x,.012f,face-.009f),V(.302f,.939f,.021f));
            Box(ClBlue,V(x,.013f,face-.023f),V(.269f,.802f,.016f));
            Box(Marker,V(x,.346f,face-.035f),V(.19f,.072f,.012f));
            Rod(Al,V(x-.096f,.345f,face-.049f),V(x+.096f,.345f,face-.049f),.01f,8);
            Box(0xad4135,V(x+.083f,.456f,face-.029f),V(.037f,.07f,.019f),Quaternion.Euler(0,0,13));
            for(int j=-1;j<=1;j+=2)Box(Rubber,V(x+.106f*j,-.412f,face-.017f),V(.04f,.082f,.014f));
        }
        for(int k=0;k<2;k++){
            float x=.575f+k*.276f;
            Box(0xa49d92,V(x,.947f,face-.011f),V(.271f,.764f,.024f));
            Box(ClIvory,V(x,1.195f,face-.025f),V(.251f,.236f,.014f));
            Box(ClWalnut,V(x,1.135f,face-.038f),V(.141f,.038f,.012f));
            Box(0x464446,V(x,.808f,face-.028f),V(.238f,.426f,.016f));
            Box(0x69645f,V(x,.763f,face-.041f),V(.217f,.3f,.014f));
            for(int j=0;j<3;j++)
                Box(j==0?Annun:Al,V(x-.068f+j*.068f,.966f,face-.04f),V(.029f,.026f,.014f));
        }
        if(original||cl500||six)return;
        // Port wardrobe and pair of forward-facing folding crew seats.
        Box(ClIvory,V(-.97f,.231f,15.195f),V(1.155f,1.422f,.37f));
        Box(ClIvory,V(-.76f,1.173f,15.195f),V(.735f,.462f,.37f));
        Box(ClWalnut,V(-.381f,.706f,15.195f),V(.025f,1.211f,.346f));
        Box(ClIvory,V(-.363f,.706f,15.195f),V(.016f,1.192f,.326f));
        Legend("STOWAGE",V(-.353f,.99f,15.195f),.035f,ClWalnut,0,-90);
        Rod(Al,V(-.334f,.412f,15.282f),V(-.334f,.579f,15.282f),.011f,8);
        for(int j=0;j<2;j++){
            float x=-.637f-.465f*j;
            Box(Steel,V(x,.227f,15.401f),V(.444f,1.401f,.042f));
            Upholstery(ClBlue,V(x,.447f,15.459f),Quaternion.identity,.419f,.687f,.082f,.035f,.003f);
            Upholstery(ClBlue,V(x,.858f,15.456f),Quaternion.identity,.386f,.127f,.074f,.027f,.003f);
            Upholstery(ClBlue,V(x,-.089f,15.48f),Quaternion.identity,.406f,.385f,.116f,.034f,0);
            for(int s=-1;s<=1;s+=2){
                Box(Rubber,V(x+s*.073f,.471f,15.507f),V(.037f,.512f,.012f),Quaternion.Euler(0,0,-s*15));
                Box(Al,V(x+s*.098f,.574f,15.514f),V(.047f,.031f,.009f));
                if(j==0)Rod(Al,V(-.334f,.496f+s*.083f,15.282f),V(-.364f,.496f+s*.083f,15.282f),.01f,8);
            }
            Box(Al,V(x,.218f,15.509f),V(.08f,.064f,.023f));
            Rod(Al,V(x-.211f,-.278f,15.504f),V(x+.211f,-.278f,15.504f),.018f,8);
        }
    }
}
