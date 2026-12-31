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
        if(concorde){
            RepaintConcorde(index>=0&&index<ConcordePaintNames.Length?index:0);
            return;
        }
        if(index<0||index>=Schemes.Length)index=0;
        for(int i=0;i<slots.Length;i++){
            int rgb=colors[index,i];
            Paint(slots[i]).color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
    }
    // Joined outlines in local title coordinates. Curvature is sampled on
    // the actual pressure skin. Keep identical reading order on both sides.
    void Titles(int s)
    {
        Vector3 Surface(float x,float y){
            float advance=x+.133f*y-2.081f;
            if(a388)return Skin388(s,13.66f-s*1.78f*advance,.811f+y*1.54f,-.014f);
            if(a333)return Skin333(s,10.73f-s*1.69f*advance,1.285f+y*1.13f,-.014f);
            if(dreamliner)return Skin789(s,11.81f-s*1.69f*advance,1.274f+y*1.141f,-.013f);
            if(b777)return BodySkin777(s,12.05f-s*1.89f*advance,1.265f+y*1.244f,-.014f);
            if(b767)return Skin763(s,10.69f-s*1.62f*advance,1.18f+y*1.06f,-.012f);
            if(sevenFiftySeven)return Skin757(s,9.33f-s*1.361f*advance,1.109f+y*.94f,-.012f);
            if(jumbo)return JumboSide(s,14.14f-s*advance*1.672f,1.017f+y*1.272f,-.009f);
            return Skin(s,(original||six||cl500?11.27f:10.13f)+s*advance,.49f+y*.49f,.009f);
        }
        void Band(int ink,float x1,float x2,float y1,float x3,float x4,float y2){
            Grid(ink,4,Mathf.Max(2,Mathf.CeilToInt(Mathf.Abs(y2-y1)*34)),(u,v)=>
                Surface(Mathf.Lerp(Mathf.Lerp(x1,x2,u),Mathf.Lerp(x3,x4,u),v),Mathf.Lerp(y1,y2,v)),true);
        }
        void Rect(float a,float b,float lo,float hi)=>Band(Title,a,b,lo,a,b,hi);
        const float cap=.60f,stem=.102f;
        // M. The diagonal shoulders meet at a shared valley and terminate
        // flush against the stems. No overlapping caps at the acute joins.
        Rect(0,stem,0,cap);
        Rect(.522f,.624f,0,cap);
        // Clip the two inner faces by building the shoulders as ruled strips.
        void Shoulder(float side){
            Grid(Title,4,15,(u,v)=>{
                float y=Mathf.Lerp(.123f,.300f,u)+.30f*v;
                return Surface(.312f+side*.210f*v,y);
            },side<0);
        }
        Shoulder(-1);Shoulder(1);
        // A. Split the crossbar at its true sloped intersections.
        float outer(float h)=>.681f+.237f*h/cap;
        float inner(float h)=>.794f+.195f*h/cap;
        const float axis=.9885f;
        Band(Title,outer(0),inner(0),0,outer(cap),axis,cap);
        Band(Title,2*axis-inner(0),2*axis-outer(0),0,axis,2*axis-outer(cap),cap);
        Band(Title,inner(.144f)-.001f,2*axis-inner(.144f)+.001f,.144f,inner(.233f)-.001f,2*axis-inner(.233f)+.001f,.233f);
        Band(Title,inner(.483f)-.002f,2*axis-inner(.483f)+.002f,.483f,axis-.001f,axis+.001f,cap);
        // N
        Rect(1.367f,1.469f,0,cap);
        Rect(1.809f,1.911f,0,cap);
        Grid(Title,4,22,(u,v)=>Surface(1.469f+.34f*u,.455f*(1-u)+.145f*v),true);
        // Rounded G and O. Use constant optical stroke weights and overshoot.
        void Curve(float cx,float start,float end){
            Grid(Title,64,4,(u,v)=>{
                float angle=Mathf.Lerp(start,end,u);
                return Surface(cx+(.311f-.106f*v)*Mathf.Cos(angle),.30f+(.312f-.096f*v)*Mathf.Sin(angle));
            },true);
        }
        Curve(2.313f,.632f,Tau-.529f);
        Rect(2.333f,2.586f,.226f,.313f);
        Rect(2.486f,2.586f,.128f,.226f);
        Curve(2.997f,0,Tau);
        Band(StripePaint,3.416f,3.596f,0,3.756f,3.936f,cap);
        Band(Title,3.681f,3.861f,0,4.021f,4.201f,cap);
    }
}
