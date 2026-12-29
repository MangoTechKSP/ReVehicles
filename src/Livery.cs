using UnityEngine;

internal sealed partial class Jet
{
    // Distinct paint slots even when two colours match on the launch scheme.
    const int SkinPaint=0x1e9eff3,Belly=0x2102743,StripePaint=0x311b9ad,Fin=0x4102743,
        Cowl=0x5102743,Tip=0x6102743,Title=0x7102743;
    static readonly int[] slots={SkinPaint,Belly,StripePaint,Fin,Cowl,Tip,Title};
    internal static readonly string[] Schemes={
        "Pacific","Citrus","Meridian","Northern Lights","Ember","Bluebird",
        "Jade","Mulberry","Silver Arrow","Dune","Nightfall","Polar White"
    };
    static readonly int[,] colors={
        {0xe9eff3,0x102743,0x11b9ad,0x102743,0x102743,0x102743,0x102743},
        {0xfff8e9,0xf77714,0xffd247,0x253546,0xf77714,0xf77714,0x213245},
        {0xf4f2ed,0x802034,0xc7a264,0x802034,0xf4f2ed,0x802034,0x771a31},
        {0xbde5ed,0x153457,0x45e6ba,0x41519d,0x153457,0x41519d,0x132844},
        {0xf8f8fa,0x2b3038,0xf03125,0xc51d1a,0xc51d1a,0x2b3038,0x272c35},
        {0x1a73ca,0x102548,0x60c4ff,0x102548,0xf9fafc,0xf9fafc,0xf9fafc},
        {0xe9f5ef,0x075041,0xd4b97b,0x075041,0x138671,0x138671,0x074d41},
        {0xffeff3,0x522045,0xe25a86,0x702959,0x702959,0xd03b78,0x522045},
        {0xbac3cc,0x273749,0xfdfdfb,0x273749,0x88939e,0xd83c2a,0x273749},
        {0xf9edce,0x753f28,0xf8ac49,0xab5e31,0x753f28,0xf8ac49,0x572c1a},
        {0x162039,0x101424,0xe6b465,0x101424,0x253451,0xe6b465,0xffde9f},
        {0xf5f8fb,0xf5f8fb,0xd6e3ea,0xf5f8fb,0xf5f8fb,0xf5f8fb,0x8695a6}
    };
    internal void Repaint(int index)
    {
        if(index<0||index>=Schemes.Length)index=0;
        for(int i=0;i<slots.Length;i++){
            int rgb=colors[index,i];
            Paint(slots[i]).color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
    }
    // Swept vector lettering follows the barrel curvature on both sides.
    void Titles(int s)
    {
        void Stroke(int key,float x,float y,float a,float b,float width){
            float dx=a-x,dy=b-y,n=width*.5f/Mathf.Sqrt(dx*dx+dy*dy);
            Grid(key,5,1,(u,v)=>{
                float h=Mathf.Lerp(y,b,u)+(2*v-1)*dx*n;
                float z=Mathf.Lerp(x,a,u)-(2*v-1)*dy*n+.17f*h;
                return Skin(s,(original||six||cl500?11.27f:10.13f)+s*(z-2.15f),.49f+h*.49f,.012f);
            },s<0);
        }
        void Path(float ox,params float[] p){
            for(int i=2;i<p.Length;i+=2)
                Stroke(Title,ox+p[i-2],p[i-1],ox+p[i],p[i+1],.102f);
        }
        Path(0,0,0,0,.59f,.28f,.22f,.56f,.59f,.56f,0);
        Path(.75f,0,0,.235f,.59f,.34f,.59f,.56f,0);
        Path(.75f,.12f,.21f,.45f,.21f);
        Path(1.50f,0,0,0,.59f,.06f,.59f,.49f,0,.55f,0,.55f,.59f);
        Path(2.26f,.54f,.48f,.43f,.59f,.12f,.59f,0,.46f,0,.13f,.12f,0,.51f,0,.51f,.26f,.28f,.26f);
        Path(3f,.12f,0,0,.12f,0,.47f,.12f,.59f,.43f,.59f,.55f,.47f,.55f,.12f,.43f,0,.1f,0);
        Stroke(StripePaint,3.75f,.05f,4.13f,.57f,.155f);
        Stroke(Title,4.03f,.05f,4.41f,.57f,.155f);
    }
}
