using UnityEngine;

internal sealed partial class Jet
{
    // Installed nacelle stations fitted to the Boeing general arrangement.
    // Positive station is measured aft from the leading edge of the intake.
    static readonly float[,] genxRings = {
        { 0, 1.389f }, { .052f, 1.478f }, { .189f, 1.532f }, { .468f, 1.574f },
        { .923f, 1.598f }, { 1.494f, 1.605f }, { 2.260f, 1.591f },
        { 3.066f, 1.530f }, { 3.765f, 1.385f }, { 4.260f, 1.260f }
    };

    void GEnxEngine(int index, Transform wing, Vector3 origin)
    {
        Vector3 lip = JumboLip(index);
        Begin("GEnx-2B67 nacelle " + (index + 1), wing, lip, origin);
        Vector3 Ring(float angle, float station, float radius) => lip + RbCircle(angle, station, radius);
        void Segment(int material, float a, float ra, float b, float rb, bool inside = false)
        {
            Grid(material, 96, 3, (u,v) => Ring(Tau*u, Mathf.Lerp(a,b,v), Mathf.Lerp(ra,rb,v)), inside);
        }

        for (int i = 0; i < genxRings.GetLength(0)-1; i++){
            float first = genxRings[i,0], last = genxRings[i+1,0];
            float min = genxRings[i,1], max = genxRings[i+1,1];
            Segment(i < 3 ? InletMetal : Cowl,last,max,first,min);
        }
        Segment(InletMetal,0,1.389f,.065f,1.353f);
        Segment(InletMetal,.065f,1.353f,.408f,1.325f);
        Segment(0x71828c,.408f,1.325f,.823f,1.324f);
        Segment(0x414954,.823f,1.324f,1.234f,1.339f);
        Segment(0x222831,1.234f,1.339f,1.747f,1.352f);
        Rod(0x191d24,lip-Vector3.forward*1.76f,lip-Vector3.forward*1.748f,1.352f,72);

        // Serrated cold nozzle with an inner return and separate core exhaust.
        const int teeth = 12;
        Vector3 Serration(float u, float v, bool inner) {
            float tooth = 1f-Mathf.Abs(2f*Mathf.Repeat(u*teeth,1)-1f);
            float station = Mathf.Lerp(4.26f,4.617f+.325f*tooth,v);
            float radius = Mathf.Lerp(1.260f,1.141f-.048f*tooth,v);
            return Ring(Tau*u,station,radius-(inner?.036f:0));
        }
        Grid(0x989e9e,teeth*8,5,(u,v)=>Serration(u,1-v,false));
        Grid(0x42494e,teeth*8,5,(u,v)=>Serration(u,v,true));
        Grid(0xb3b8ba,teeth*8,1,(u,v)=>Vector3.Lerp(Serration(u,1,false),Serration(u,1,true),v));
        Segment(0x3b4047,4.26f,1.224f,3.716f,1.348f);
        Segment(0x30343a,3.716f,1.348f,3.706f,.76f);
        Segment(0x857f76,5.393f,.683f,4.265f,.785f);
        Segment(0x999087,5.847f,.592f,5.393f,.683f);
        Segment(0x5f5752,5.847f,.555f,5.673f,.576f);
        Segment(0x252526,5.673f,.576f,5.184f,.637f);
        Segment(0x211f20,5.184f,.637f,5.17f,.30f);
        Segment(0x8d7e70,6.008f,.17f,5.19f,.33f);
        Segment(0x787068,6.137f,.021f,6.008f,.17f);
        RbCap(0x515257,lip-Vector3.forward*6.137f,48,a=>Ring(a,6.137f,.021f),true);

        int side = lip.x < 0 ? -1 : 1;
        Vector3 Strut(float u, float v) {
            float width = .115f + .142f*Mathf.Sin(Mathf.PI*v);
            float x = lip.x+Mathf.Cos(Tau*u)*width;
            Vector3 deck = JumboFoil(side,Mathf.Abs(x),.12f+.31f*v,-1);
            float z = Mathf.Lerp(lip.z-1.10f,deck.z,v);
            float upper = Mathf.Lerp(lip.y+1.54f,deck.y+.025f,v);
            float y = upper + .36f*Mathf.Sin(Mathf.PI*v)*(Mathf.Sin(Tau*u)-.65f);
            return V(x,y,z);
        }
        Grid(Al,28,24,Strut,true);
        for (int s = -1; s <= 1; s += 2){
            float a = s > 0 ? 0 : Mathf.PI;
            var point = Ring(a+s*.34f,2.43f,1.587f);
            Box(Steel,point,V(.012f,.075f,.225f),Quaternion.Euler(0,0,s*19));
            Box(0x33393f,point+Vector3.right*s*.008f,V(.008f,.041f,.181f),Quaternion.Euler(0,0,s*19));
        }
        for (int j = 0; j < 72; j++){
            float a = Tau*(j+.5f)/72;
            Rod(Al,Ring(a,.224f,1.537f),Ring(a,.224f,1.542f),.0046f,5);
        }

        rbFan[index] = Begin("GEnx 18-blade fan "+(index+1),wing,lip,origin);
        for (int i = 0; i < Intercontinental.FanBlades; i++){
            float rootAngle = Tau*i/Intercontinental.FanBlades;
            Vector3 Blade(float chord, float span, float surface) {
                float radius = Mathf.Lerp(.365f,Intercontinental.FanRadius,span);
                float sweep = -.118f*span+.277f*span*span;
                float width = Mathf.Lerp(.34f,.252f,span);
                float curve = 4f*chord*(1-chord);
                float angle = rootAngle+sweep+(.42f-chord)*width+curve*.054f;
                float station = 1.16f+.027f*span+chord*(.388f-.258f*span)-curve*.055f
                    +surface*(.002f+.007f*curve);
                return Ring(angle,station,radius);
            }
            Grid(0x383d43,8,20,(u,v)=>Blade(u,v,-1),true);
            Grid(0x52595e,8,20,(u,v)=>Blade(u,v,1));
            Grid(InletMetal,2,20,(u,v)=>Blade(.032f*u,v,-1)-Vector3.forward*.0015f,true);
            Grid(0x81898e,1,20,(u,v)=>Blade(0,v,2*u-1),false);
            Grid(0x373d43,8,1,(u,v)=>Blade(u,1,2*v-1));
        }
        Segment(0x23272d,1.622f,.37f,1.081f,.362f);
        Vector3 Spinner(float a,float v,float offset = 0) =>
            Ring(a,.589f+.505f*v,Mathf.Sin(v*Mathf.PI*.5f)*(.361f+offset));
        Grid(0x20252a,56,13,(u,v)=>Spinner(Tau*u,.004f+.996f*v),true);
        RbCap(0x20252a,Spinner(0,0),56,a=>Spinner(a,.004f),false);
        Grid(White,56,3,(u,v)=>Spinner(Tau*(.1f+1.051f*u),.039f+.869f*u+(v-.5f)*(.024f+.045f*u),.002f),true);
        Flush();
    }
}
