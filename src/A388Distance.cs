using UnityEngine;

internal sealed partial class Jet
{
    void Distant388()
    {
        foreach(int side in new[]{-1,1}){
            for(int i=1;i<loft388.GetLength(0);i++){
                float from=loft388[i-1,0],to=loft388[i,0];
                Grid(SkinPaint,2,25,(u,v)=>{
                    float d=Mathf.Lerp(from,to,u),waist=Shell388(d,2),angle=(v-.5f)*Mathf.PI;
                    return Skin388(side,d,Mathf.Lerp(waist,Shell388(d,angle<0?3:4),Mathf.Abs(Mathf.Sin(angle))));
                },side<0);
            }
            for(int deck=0;deck<2;deck++)
                foreach(float d in windowStations388[deck]){
                    float y=GlassY388(deck!=0);
                    Grid(Glass,1,1,(u,v)=>Skin388(side,d+(u-.5f)*.27f,y+(v-.5f)*.39f,-.027f),side<0);
                }
            FrontGlass388(side,true);
            Grid(0x29434f,11,5,(u,v)=>{
                float d=Mathf.Lerp(2.43f,4.56f,u);
                return Skin388(side,d,Mathf.Lerp(DeckGlassLower388(d),DeckGlassUpper388(d),v),-.018f);
            },side<0);
            foreach(int face in new[]{-1,1})
                Grid(Al,34,14,(u,v)=>Foil388(side,Mathf.Lerp(3.34f,39.73f,u),v,face),side!=face);
            var a=Foil388(side,39.73f,.0f,0);var b=Foil388(side,39.73f,1,0);
            Panel(Tip,a,a+V(side*.145f,1.24f,-.51f),b+V(side*.145f,1.24f,.432f),b,true);
            Panel(Tip,b,b+V(side*.145f,-.681f,.432f),a+V(side*.145f,-.681f,-.51f),a,true);
            Panel(Al,X388(side*2.11f,2.10f,57.5f),X388(side*15.185f,3.18f,68.85f),
                X388(side*15.185f,3.18f,72.57f),X388(side*2.11f,2.1f,66.84f),true);
            float tip=Airbus380.Ground+Airbus380.Height;
            Panel(Fin,X388(.018f*side,FinRoot388(53.94f),53.94f),X388(.015f*side,tip,68.02f),
                X388(.015f*side,tip,72.66f),X388(.018f*side,3.48f,65.93f),true);
        }
        for(int i=0;i<4;i++){
            var p=X388(Airbus380.EngineX(i)*(i<2?-1:1),Airbus380.EngineY(i),Airbus380.EngineStation(i));
            Grid(Cowl,22,10,(u,v)=>{
                float d=5.89f*v,r=Loft388(Trent900Profile,d,1);
                return p+V(r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u),-d);
            });
            Rod(0x242e36,p-Vector3.forward*.190f,p-Vector3.forward*.130f,1.51f,19);
            Rod(Steel,p-Vector3.forward*6.88f,p-Vector3.forward*5.72f,.795f,19);
        }
        lowGear=Begin("A380 distant gear",lowShell,Vector3.zero);
        for(int i=0;i<5;i++){
            var p=V(Airbus380.GearX(i),Airbus380.Ground+Airbus380.Tire(i),Airbus380.GearZ(i));
            Rod(Al,p,p+Vector3.up*2.65f,.147f,10);
            for(int j=0;j<Airbus380.Axles(i);j++)foreach(int side in new[]{-1,1}){
                var hub=p+V(side*Airbus380.HalfPair(i),0,AxleOffset388(i,j));
                Rod(Rubber,hub-Vector3.right*.25f,hub+Vector3.right*.25f,Airbus380.Tire(i),12);
            }
        }
        Flush();
        lowGear.gameObject.layer=lowShell.gameObject.layer=root.gameObject.layer;
    }
}
