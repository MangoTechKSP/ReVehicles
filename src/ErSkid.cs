using UnityEngine;

internal sealed partial class Jet
{
    Transform erShoe,erBarrel,erPiston;
    static readonly Vector3 erHinge=V(0,-.21f,-15.384f);

    void ErSkid()
    {
        Begin("Tail skid fairing",root,Vector3.zero);
        Vector3 Plate(float u,float v,float depth){
            float z=-15.57f+.578f*v*Mathf.Cos(Tau*u);
            float a=-Mathf.PI/2+.157f*v*Mathf.Sin(Tau*u);
            return Skin(1,z,a,depth);
        }
        Grid(Steel,64,3,(u,v)=>Plate(u,.91f+.09f*v,.007f));
        Grid(Al,64,7,(u,v)=>Plate(u,.84f+.13f*v,.025f-.015f*v));
        Grid(Dark,64,4,(u,v)=>Plate(u,v*.84f,.013f));
        for(int i=0;i<18;i++)Ball(Pin,Plate(i/18f,.918f,.019f),V(.011f,.006f,.011f),10);

        // Both telescoping pieces use the same hinge-to-pin axis. Only
        // their overlap changes. The contact strip has its own datum at y=0.
        erBarrel=Begin("Tail skid sleeve",root,Vector3.zero);
        Rod(StrutPaint,Vector3.zero,V(0,0,.386f),.103f,32);
        Rod(Steel,V(0,0,.341f),V(0,0,.383f),.112f,32);
        Rod(Hydraulic,V(0,0,.383f),V(0,0,.401f),.093f,32);
        erPiston=Begin("Tail skid ram",root,Vector3.zero);
        Rod(InletMetal,V(0,0,-.54f),Vector3.zero,.073f,32);
        Rod(0xc4462c,V(0,0,-.103f),V(0,0,-.077f),.075f,32);
        Rod(0x36875d,V(0,0,-.076f),V(0,0,-.041f),.075f,32);
        Rod(Al,V(0,0,-.041f),Vector3.zero,.079f,32);

        erShoe=Begin("Tail skid shoe",root,Vector3.zero);
        // Rounded toe and radiused wear block. Spanwise bevels are
        // independent of the telescoping strut's inclination.
        Vector3 Shoe(float u,float v){
            float t=2*u-1, c=Mathf.Cos(Tau*v),s=Mathf.Sin(Tau*v);
            float bend=Mathf.Max(0,Mathf.Abs(t)-.31f);
            return V(.136f*c*(1-.18f*t*t),.045f*(1+s)+.133f*bend*bend,.218f*t);
        }
        Grid(Steel,32,24,Shoe,true);
        foreach(float end in new[]{0f,1f}){
            Vector3 centre=(Shoe(end,0)+Shoe(end,.5f))*.5f;
            Grid(0xc4462c,24,1,(u,v)=>Vector3.Lerp(centre,Shoe(end,u),v),end>0);
        }
        for(int s=-1;s<=1;s+=2){
            Grid(0xc4462c,24,5,(u,v)=>Shoe(u,(s==1?.991f:.411f)+.08f*v)+V(.002f*s,0,0),true);
            var a=V(s*.084f,.118f,.016f);
            Rod(Al,a+V(-.018f,0,0),a+V(.018f,0,0),.071f,24);
            Rod(Steel,a,a+V(s*.034f,0,0),.033f,16);
            Rod(Pin,a+V(s*.034f,0,0),a+V(s*.045f,0,0),.022f,6);
            Rod(Al,a+V(0,-.044f,-.134f),a,.034f,14);
            Rod(Al,a+V(0,-.044f,.118f),a,.034f,14);
        }
        Rod(Dark,V(-.091f,.118f,.016f),V(.091f,.118f,.016f),.042f,16);
        ErSkidPose(0,0);
    }

    internal void ErSkidPose(float extension,float compression)
    {
        if(!erShoe)return;
        float f=Mathf.Clamp01(extension);
        erShoe.localPosition=V(0,JetModel.ErSkidY(f)+JetModel.ErSkidTravel*Mathf.Clamp01(compression),JetModel.ErSkidZ(f));
        Vector3 pin=erShoe.localPosition+V(0,.118f,.016f);
        var q=Quaternion.LookRotation(pin-erHinge,Vector3.forward);
        erBarrel.localPosition=erHinge;
        erBarrel.localRotation=q;
        erPiston.localPosition=pin;
        erPiston.localRotation=q;
    }
}
