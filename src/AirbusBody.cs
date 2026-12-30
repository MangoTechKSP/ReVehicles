using UnityEngine;

internal sealed partial class Jet
{
    internal readonly bool neo,acf;
    internal float acfCleanOne;
    // Extend only the constant pressure barrel. Keep the nose, fin, APU,
    // wing mounting and landing gear positions at their own stations.
    float NeoAft=>a318?JetModel.A318Cut:(a319||a319n)?JetModel.A319Cut:longBus?-JetModel.AcfStretch:0;
    float NeoWing=>a318?JetModel.A318WingShift:(a319||a319n)?JetModel.A319WingShift:longBus?JetModel.AcfWingShift:0;
    float NeoMain=>JetModel.MainStation(type);
    internal float FrontDoor=>jumbo?25.835f:six||vintage?SevenSeats.ForwardLeft:classic?ClassicSeats.FrontDoor:er?ErSeats.ForwardLeft:neo?16.02f:shortBoeing?MaxEightSeats.ForwardLeft:15;
    internal float RearDoor=>jumbo?16.535f:original?OriginalSeats.RearDoor:six?SixSeats.RearDoor:cl500?FiveSeats.RearDoor:cl400?FourSeats.RearDoor:classic?ClassicSeats.RearDoor:er?ErSeats.RearDoor:a318?A318Seats.RearDoor:a319n?Neo19Seats.RearDoor:a319?A319Seats.RearDoor:(seven||clSeries)?SevenSeats.RearDoor:acf?AcfSeats.RearDoor:neo?-8.47f:shortBoeing?MaxEightSeats.RearDoor:-13;
    internal Vector3 DeckOffset=>neo?V(0,-.34f,1.13f):Vector3.zero;
    internal float DoorStation(int index)=>jumbo?jumboDoorStations[index]:er&&index==2?ErSeats.ForwardRight:(plainNg||vintage)&&index==2?SevenSeats.ForwardRight:shortBoeing&&index==2?MaxEightSeats.ForwardRight:index%2==0?FrontDoor:RearDoor;
    static readonly float[,] neoTaper={
        {-16.51f,.116f,.128f,1.06f},{-16.18f,.258f,.224f,1.02f},
        {-15.45f,.564f,.5f,.951f},{-14.34f,.93f,.854f,.817f},
        {-13.05f,1.344f,1.255f,.586f},{-11.35f,1.757f,1.761f,.239f},
        {-9.72f,1.952f,2.031f,.034f},{-8.94f,1.975f,2.07f,0}
    };
    Vector3 NeoSkin(int side,float z,float a,float dr=0)
    {
        if(z>16.49f)return AirbusForwardSkin(side,z,a,dr);
        float worldZ=z;
        if(z< -8.94f+Mathf.Max(0,NeoAft))z-=NeoAft;
        float x=1.975f,h=2.07f,y=0;
        if(z< -8.94f){
            int j=1;
            while(j<7&&z>neoTaper[j,0])j++;
            float t=Mathf.InverseLerp(neoTaper[j-1,0],neoTaper[j,0],z);
            float At(int col){
                int lo=Mathf.Max(0,j-2),hi=Mathf.Min(7,j+1);
                float span=neoTaper[j,0]-neoTaper[j-1,0];
                float a0=neoTaper[j-1,col],b0=neoTaper[j,col];
                float u=span*(b0-neoTaper[lo,col])/(neoTaper[j,0]-neoTaper[lo,0]);
                float v=j==7?0:span*(neoTaper[hi,col]-a0)/(neoTaper[hi,0]-neoTaper[j-1,0]);
                return Mathf.Lerp(a0,b0,t*t*(3-2*t))+t*(1-t)*((1-t)*u-t*v);
            }
            x=At(1);h=At(2);y=At(3);
        }
        return V(side*(x+dr)*Mathf.Cos(a),y+(h+dr)*Mathf.Sin(a),worldZ);
    }
    void AirbusBody()
    {
        for(int s=-1;s<=1;s+=2){
            if(a319&&s<0)StairOpening();
            else{
                if(keelDoors){
                    Band(s,-16.51f+NeoAft,NeoMain-BayHalf,-Mathf.PI/2,-.47f,Belly);
                    Band(s,NeoMain+BayHalf,WellStart,-Mathf.PI/2,-.47f,Belly);
                }else Band(s,-16.51f+NeoAft,WellStart,-Mathf.PI/2,-.47f,Belly);
                Band(s,-16.51f+NeoAft,16.49f,-.47f,-.425f,StripePaint);
                Band(s,-16.51f+NeoAft,16.49f,-.425f,-.25f,SkinPaint);
            }
            Band(s,-16.51f+NeoAft,16.49f,.85f,Mathf.PI/2,SkinPaint);
            Band(s,-16.51f+NeoAft,RearDoor-DoorHalf(s,RearDoor),-.25f,.85f,SkinPaint);
            if(classic)ClassicBarrel(s);else if(shortBus)ShortBarrel(s);else if(acf)AcfBarrel(s);else A320Barrel(s);
            foreach(float station in new[]{FrontDoor,RearDoor})Jamb(s,station);
            AirbusNose(s);
            Titles(s);
            // Tail sweep and registration panel.
            for(int j=0;j<2;j++){
                Grid(j==0?Belly:StripePaint,38,8,(u,v)=>{
                    float top=Mathf.Lerp(-.444f,1.565f,u);
                    return Skin(s,-8.97f+NeoAft-7.48f*u,j==0?Mathf.Lerp(-.464f,top,v):top+.039f*v,.012f+.004f*j);
                },s<0);
            }
            var badge=Skin(s,-7.28f+NeoAft,.534f,.027f);
            Legend(classic?"A321-231":a318?"A318-112":a319n?"A319-151N":a319?"A319-112":ceo?"A320-214":xlr?"A321XLR":acf?"A321 NEO":"A320 NEO",badge,.088f,Title,0,-s*90);
        }
        Rod(Steel,V(0,1.06f,-16.51f+NeoAft),V(0,1.06f,-16.42f+NeoAft),.117f,32);
        Rod(Dark,V(0,1.06f,-16.513f+NeoAft),V(0,1.06f,-16.51f+NeoAft),.09f,32);
        if(xlr)XlrRadome();
        else Ball(SkinPaint,V(0,2.054f,.55f+NeoWing),V(.4f,.14f,.85f),24);
        Ball(0xee3434,V(0,2.071f,4.17f+NeoWing),V(.081f,.038f,.071f));
        if(keelDoors)A318Belly();else Ball(Belly,V(0,-1.65f,4.4f+NeoWing),V(1.968f,.566f,4.64f),46);
        for(int n=0;n<3;n++){
            float z=12.73f-n*(a318?4.69f:(a319||a319n)?5.27f:longBus?9.51f:6.34f);
            Panel(White,V(-.026f,2.044f,z),V(-.019f,2.376f,z-.185f),
                V(-.019f,2.376f,z-.24f),V(-.026f,2.044f,z-.32f),true);
        }
        EntryLeaves();
        if(a319)Airstairs();
    }
    // EC-OIL side profile. Taper the aft end more gradually than the
    // leading cap. At the flange sample the crown instead of a flat plane.
    void XlrRadome()
    {
        Vector3 Point(float u,float t,float inset){
            float a=u*Tau, r=Mathf.Cos(t*Mathf.PI*.5f);
            float x=(.492f+inset)*r*Mathf.Cos(a);
            float z=-11.42f+(1.105f+inset)*r*Mathf.Sin(a)+.112f*t;
            float y=2.07f*Mathf.Sqrt(1-x*x/(1.975f*1.975f));
            return V(x,y+.008f+.292f*Mathf.Sin(t*Mathf.PI*.5f),z);
        }
        Grid(SkinPaint,64,14,(u,v)=>Point(u,v,0),true);
        Grid(Guard,64,1,(u,v)=>Point(u,0,.019f*v));
        Grid(SkinPaint,64,1,(u,v)=>Point(u,-.018f*v,.019f+.051f*v));
        for(int i=0;i<28;i++){
            var p=Point(i/28f,-.005f,.033f);
            Rod(Steel,p,p+Vector3.up*.002f,.005f,8);
        }
    }
    void A320Barrel(int s)
    {
        Band(s,-8f,15.55f,-.25f,.088f,SkinPaint);
        Band(s,-8f,15.55f,.422f,.85f,SkinPaint);
        float cursor=-8f;
        void Aperture(float z){
            if(z-.267f>cursor+.0001f)Band(s,cursor,z-.267f,.088f,.422f,SkinPaint);
            Window(s,z,.255f,.132f,.098f);
            cursor=z+.267f;
        }
        for(int i=0;i<24;i++)Aperture(-7.18f+i*.534f);
        Aperture(5.78f);Aperture(6.63f);
        for(int i=0;i<15;i++)Aperture(7.31f+i*.534f);
        Band(s,cursor,15.55f,.088f,.422f,SkinPaint);
        // Plug contours on the two overwing emergency exits.
        foreach(float z in new[]{5.78f,6.63f}){
            RoundedSeam(s,z,.233f,.348f,.28f,.075f,Steel);
            var handle=Skin(s,z,.466f,.019f);
            Box(0x6c737b,handle,V(.016f,.028f,.119f),Quaternion.Euler(0,0,s*26));
        }
        if(s>0){
            RoundedSeam(s,12.9f,-.622f,.837f,.309f,.101f,Steel);
            RoundedSeam(s,-1.63f,-.622f,.885f,.309f,.101f,Steel);
            RoundedSeam(s,-5.23f,-.618f,.532f,.27f,.074f,Steel);
        }
    }
    // Follow the curved shell along every straight panel edge. A single
    // chord joining the corner radii would disappear under the fuselage.
    void RoundedSeam(int side,float z,float a,float half,float angle,float r,int color)
    {
        float halfHeight=angle*1.94f;
        Vector3 Corner(int k,float fraction,float width){
            float t=(k+fraction)*Mathf.PI*.5f;
            float h=(k==0||k==3?1:-1)*(half-r)+(r+width)*Mathf.Cos(t);
            float y=(k<2?1:-1)*(halfHeight-r)+(r+width)*Mathf.Sin(t);
            return Skin(side,z+h,a+y/1.94f,.013f);
        }
        for(int k=0;k<4;k++){
            Grid(color,8,1,(u,v)=>Corner(k,u,(v-.5f)*.012f),side<0);
            Grid(color,18,1,(u,v)=>{
                float width=(v-.5f)*.012f;
                float dz=k==0?1-2*u:k==2?2*u-1:k==1?-1:1;
                float dy=k==1?1-2*u:k==3?2*u-1:k==0?1:-1;
                float x=dz*(half+(k%2==1?width:-r));
                float y=dy*(halfHeight+(k%2==0?width:-r));
                return Skin(side,z+x,a+y/1.94f,.013f);
            },side<0);
        }
    }
    void AirbusTail(int s)
    {
        var mount=StationGroup("Airbus tail "+s,NeoAft);
        Begin("A320 stabilizers",mount,Vector3.zero);
        float finRise=a319?6.365f:6.51f;
        Vector3 FinPoint(float u,float v){
            float z=Mathf.Lerp(Mathf.Lerp(-7.69f,-13.457f,u),Mathf.Lerp(-14.16f,-15.36f,u),v);
            return V(s*(Mathf.Lerp(.112f,.035f,u)+Mathf.Sin(v*Mathf.PI)*Mathf.Lerp(.205f,.043f,u)),1.566f+finRise*u,z);
        }
        Grid(Fin,26,16,(u,v)=>FinPoint(u,v),s>0);
        Grid(StripePaint,18,3,(u,v)=>FinPoint(.325f+.477f*u+.029f*v,.035f+.965f*u)+V(s*.012f,0,0),s<0);
        for(int i=0;i<26;i++){
            var a=FinPoint(i/26f,0);var b=FinPoint((i+1)/26f,0);
            Panel(Al,a,b,V(0,b.y,b.z+.03f),V(0,a.y,a.z+.03f),true);
        }
        Panel(Fin,FinPoint(1,0),FinPoint(1,1),V(0,1.566f+finRise,-15.36f),V(0,1.566f+finRise,-13.457f),true);
        if(s<0){
            rudder=Begin("A320 rudder",mount,V(0,1.566f,-14.16f));
            Panel(Fin,V(0,1.566f,-14.16f),V(0,1.566f+finRise,-15.36f),V(0,1.566f+finRise,-16.139f),V(0,1.566f,-16.31f),true);
            Ball(White,V(0,1.548f+finRise,-15.89f),V(.057f,.047f,.078f));
        }
        var h=V(s*.38f,.886f,-13.52f);var k=V(s*6.225f,1.527f,-15.263f);
        var lead=V(s*.38f,.886f,-10.353f);var tip=V(s*6.225f,1.527f,-14.01f);
        Begin("A320 horizontal stabilizer",mount,Vector3.zero);
        foreach(int face in new[]{-1,1})Grid(0xb8c5cc,8,14,(u,v)=>
            Vector3.Lerp(Vector3.Lerp(lead,tip,u),Vector3.Lerp(h,k,u),v)+
            V(0,face*Mathf.Sin(v*Mathf.PI)*Mathf.Lerp(.178f,.049f,u),0),face*s<0);
        Rod(Al,lead,tip,.035f,14);
        elevators.Add(new Joint(Begin("A320 elevator",mount,h),(k-h)*s,1));
        Panel(0xbac5cf,h,k,k-V(0,0,.536f),h-V(0,0,1.132f),true);
    }
}
