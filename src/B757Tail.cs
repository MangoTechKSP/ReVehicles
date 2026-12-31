using UnityEngine;

internal sealed partial class Jet
{
    static Vector3 Stab757(int s,float x,float chord,float face)
    {
        float t=x/7.605f,lead=Mathf.Lerp(39.24f,44.79f,t),length=Mathf.Lerp(4.98f,1.74f,t);
        float across=length*(.10f-.042f*t)*Mathf.Sqrt(chord)*(1-chord)*2.12f;
        return V(s*x,1.11f+.709f*t+across*face,Boeing757.Z(lead+length*chord));
    }

    static Vector3 Fin757(float span,float chord,float face)
    {
        float sweep=38.77f+6.43f*span-2.57f*Mathf.Pow(Mathf.Max(0,1-3*span),3);
        float end=44.21f+3.11f*span;
        float h=2.016f+(Boeing757.Ground+Boeing757.Height-2.016f)*span;
        float width=(end-sweep)*(.137f-.08f*span)*Mathf.Sqrt(chord)*(1-chord);
        return V(width*face,h,Boeing757.Z(Mathf.Lerp(sweep,end,chord)));
    }

    void Empennage757()
    {
        for(int s=-1;s<=1;s+=2){
            Begin("757 stabilizer "+s,root,Vector3.zero);
            for(int f=-1;f<=1;f+=2){
                Grid(Al,22,24,(u,v)=>Stab757(s,7.605f*u,.718f*v,f),s!=f);
                Grid(0x7f8992,22,2,(u,v)=>Stab757(s,7.605f*u,.096f+.003f*v,f)+V(0,.003f*f,0),s!=f);
            }
            Grid(0x8a969d,18,2,(u,v)=>Stab757(s,7.605f*u,.718f,2*v-1),s>0);
            Vector3 a=Stab757(s,.423f,.718f,0),b=Stab757(s,7.605f,.718f,0);
            Leaf757("757 elevator "+s,root,Vector3.zero,a,b,s,Surface757.Elevator,0,0);
            for(int f=-1;f<=1;f+=2)
                Grid(0xd0d5d8,22,10,(u,v)=>Stab757(s,Mathf.Lerp(.423f,7.60f,u),.721f+.279f*v,f),s!=f);
            for(int i=0;i<3;i++){
                var tip=Stab757(s,6.03f+.59f*i,1,0);
                Rod(Dark,tip,tip+V(0,0,-.171f),.007f,6);
            }
        }
        Begin("757 vertical stabilizer",root,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            Grid(Fin,32,24,(u,v)=>Fin757(u,.701f*v,s),s>0);
            Grid(StripePaint,13,5,(u,v)=>Fin757(Mathf.Lerp(.26f,.91f,u),.20f+.14f*u+.067f*v,s*1.025f),s>0);
            Grid(0x83909d,30,1,(u,v)=>Fin757(u,.698f+.007f*v,s*1.014f),s>0);
        }
        Vector3 rootPoint=Fin757(.031f,.707f,0),top=Fin757(1,.707f,0);
        Leaf757("757 rudder",root,Vector3.zero,rootPoint,top,1,Surface757.Rudder,0,0);
        for(int f=-1;f<=1;f+=2)
            Grid(Fin,32,16,(u,v)=>Fin757(.031f+.969f*u,.708f+.292f*v,f),f>0);
        Grid(Dark,27,2,(u,v)=>Fin757(.031f+.969f*u,.708f,2*v-1),true);
        for(int i=0;i<5;i++){
            var p=Fin757(.296f+.15f*i,1,0);
            Rod(0x333e49,p,p+V(0,0,-.116f),.008f,7);
        }
    }
}
