using UnityEngine;
internal sealed partial class Jet
{
    readonly Transform[] doors=new Transform[4],doorHandles=new Transform[4];
    internal Vector3 DoorPosition(int i)=>doors[i].localPosition;
    // Longitudinal stations, half breadth, half height and centreline rise.
    readonly float[,] loft;
    static readonly float[,] referenceLoft={
        {-21.06f,.14f,.14f,1.19f},{-20,.40f,.45f,1.09f},{-18,.94f,1.01f,.74f},
        {-16,1.48f,1.52f,.35f},{-14,1.81f,1.85f,.07f},{-12,1.88f,1.94f,0},
        {15,1.88f,1.94f,0},{16.6f,1.83f,1.90f,0},{17.5f,1.73f,1.81f,-.03f},
        {18.2f,1.605f,1.618f,-.14f},{18.95f,1.416f,1.283f,-.347f},
        {19.52f,1.189f,1.036f,-.447f},{19.78f,1.086f,.94f,-.461f},{20.3f,.847f,.753f,-.494f},
        {20.55f,.704f,.628f,-.512f},{20.79f,.531f,.472f,-.529f},{20.92f,.392f,.35f,-.54f},
        {21,.267f,.238f,-.546f},{21.045f,.135f,.12f,-.549f},{21.06f,0,0,-.55f}};
    float LoftAt(int j,int col,float t)
    {
        int l=j-1,p=Mathf.Max(0,l-1),n=Mathf.Min(j+1,loft.GetLength(0)-1);
        float span=loft[j,0]-loft[l,0],a=loft[l,col],b=loft[j,col];
        float m0=span*(b-loft[p,col])/(loft[j,0]-loft[p,0]);
        float m1=span*(loft[n,col]-a)/(loft[n,0]-loft[l,0]);
        if(a==b)return a;
        return Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m0-t*m1);
    }
    Vector3 Skin(int side,float z,float a,float dr=0)
    {
        if(neo)return NeoSkin(side,z,a,dr);
        int j=1;while(j<loft.GetLength(0)-1&&z>loft[j,0])j++;
        float t=Mathf.InverseLerp(loft[j-1,0],loft[j,0],z);
        float x=LoftAt(j,1,t), h=LoftAt(j,2,t);
        if(z>20.55f){
            // Fit the square-root cap to the last full section and its
            // longitudinal gradient, avoiding a cone point at the radar tip.
            float u=Mathf.Clamp01((21.06f-z)/.51f);
            float k=Mathf.Sqrt(u*(1.16f-.16f*u));
            x=.704f*k;h=.628f*k;
        }
        float y=(z>=17.5f?LoftAt(j,3,t):Mathf.Lerp(loft[j-1,3],loft[j,3],t))+(h+dr)*Mathf.Sin(a);
        if(er&&z< -6.8f)y+=ErRise(z,a);
        if(cl400)y+=FourRise(z,a);
        return V(side*(x+dr)*Mathf.Cos(a),y,z);
    }
    void Band(int s,float z0,float z1,float a,float b,int c,float dr=0)
    {
        int n=Mathf.Max(1,Mathf.CeilToInt((z1-z0)*3))+(z1>19?85:0),m=Mathf.Max(1,Mathf.CeilToInt((b-a)*34));
        Grid(c,n,m,(u,v)=>{
            float z=Mathf.Lerp(z0,z1,u),angle=Mathf.Lerp(a,b,v);
            if(c==SkinPaint&&z>=(neo?-8.94f+NeoAft:-12+AftShift)&&z<=(neo?16.49f:15))
                flatNormals[vertices.Count]=V(s*Mathf.Cos(angle)/(neo?1.975f:1.88f),Mathf.Sin(angle)/(neo?2.07f:1.94f),0).normalized;
            return Skin(s,z,angle,dr);
        },s>0);
        if(dr==0&&b>-.4f)Grid(0xd8dce1,n,m,(u,v)=>{
            float z=Mathf.Lerp(z0,z1,u);
            // The tail cone wall tapers to the thickness of the APU ring.
            // Keeping the full cabin liner here blocks the exhaust opening.
            float liner=original||six||cl400||cl500?Mathf.Lerp(.008f,.055f,Mathf.InverseLerp(-21.06f,-20.61f,z-AftShift)):.055f;
            if(!neo&&z>20.55f)liner*=Mathf.Clamp01((21.06f-z)*18);
            return Skin(s,z,Mathf.Lerp(a,b,v),-liner);
        },s<0);
    }
    void Window(int s,float z,float a,float w,float h,bool frameBay=false,bool insideOnly=false)
    {
        // Concentric rolled lips, flattened sides and radiused corners.
        Vector3 Rim(float u,float scale,float depth)
        {
            float x=Mathf.Cos(u*Tau),y=Mathf.Sin(u*Tau);
            return Skin(s,z+w*scale*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.72f),
                a+h*scale*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.72f),depth);
        }
        // A small exit pane can occupy the same frame bay as a normal window.
        // Door leaves already supply their own panel and need only the glazing.
        bool passenger=frameBay||w>.12f;
        // Increase radial sampling at each window without increasing the
        // size of the distant model. A multiple of eight preserves all four
        // corner rays shared with the rectangular skin patch.
        bool separate=(six||original)&&passenger;
        int segments=insideOnly?48:passenger&&neo?40:24;
        if(passenger){
            Vector3 Surround(float u,float depth){
                float x=Mathf.Cos(u*Tau),y=Mathf.Sin(u*Tau);
                float r=1/Mathf.Max(Mathf.Abs(x),Mathf.Abs(y));
                return Skin(s,z+(neo?.267f:(shortBoeing||er)?.254f:.306f)*x*r,a+.167f*y*r,depth);
            }
            // Tangent-match the curved skin across panel boundaries. Without
            // a shared normal each pane was visible as a rectangular tile.
            if(!insideOnly)Grid(SkinPaint,segments,3,(u,v)=>{
                Vector3 pt=Vector3.Lerp(Surround(u,0),Rim(u,1.08f,.006f),v);
                if(pt.z>=(neo?-8.94f+NeoAft:-12+AftShift)&&pt.z<=(neo?16.49f:15)){
                    float rx=neo?1.975f:1.88f,ry=neo?2.07f:1.94f;
                    flatNormals[vertices.Count]=V(pt.x/(rx*rx),pt.y/(ry*ry),0).normalized;
                }
                return pt;
            },s>0);
            if(!separate||insideOnly)Grid(0xd8dce1,segments,3,(u,v)=>Vector3.Lerp(Surround(u,-.055f),Rim(u,1.45f,-.055f),v),s<0);
        }
        if(insideOnly){
            // The return rolls into a recessed shade track. Keep its fine
            // edge and the inboard rubber bead in the cabin batch only.
            Grid(0xe4e7ee,segments,7,(u,v)=>{
                float angle=v*Mathf.PI*.5f;
                float scale=1.45f-.42f*Mathf.Sin(angle);
                return Rim(u,scale,-.055f-.075f*(1-Mathf.Cos(angle)));
            },s<0);
            Grid(0xc2cad1,segments,3,(u,v)=>Rim(u,1.03f-.067f*v,-.130f-.004f*Mathf.Sin(Mathf.PI*v)),s<0);
            Grid(0x87949d,segments,2,(u,v)=>Rim(u,.963f-.041f*v,-.130f+.026f*v),s<0);
            Grid(0x46535f,segments,2,(u,v)=>Rim(u,.922f-.019f*v,-.104f+.098f*v),s<0);
            return;
        }
        Grid(Al,segments,1,(u,v)=>Rim(u,1.08f-.11f*v,.006f+.012f*v),s>0);
        Grid(Dark,segments,1,(u,v)=>Rim(u,.97f-.07f*v,.018f-.005f*v),s>0);
        Grid(passenger?PassengerGlazing:Glass,segments,1,(u,v)=>Rim(u,.9f*(1-v),.013f+.009f*v),s>0);
        if(separate){
            // The lip from the cabin bead to the outside pane belongs
            // to the window, beyond the pressure shell.
            Grid(0x46535f,48,1,(u,v)=>Rim(u,.903f-.003f*v,-.006f+.019f*v),s<0);
            return;
        }
        Grid(0xe4e7ee,segments,4,(u,v)=>Rim(u,1.45f-.43f*v,-.055f-.088f*Mathf.Sin(v*2.2f)),s<0);
        Grid(0xabbcce,segments,1,(u,v)=>Rim(u,1.02f-.10f*v,-.126f+.021f*v),s<0);
        if(passenger)Grid(0x576776,segments,1,(u,v)=>Rim(u,.92f-.02f*v,-.105f+.118f*v),s<0);
        else Grid(0x8deaff,segments,1,(u,v)=>Rim(u,.92f*(1-v),-.104f),s<0);
    }
    void Shell()
    {
        foreach(int s in new[]{-1,1}){
            if(vintage||NgWell)OpenMainBays(s);
            else Band(s,-21.06f+AftShift,WellStart,-Mathf.PI/2,-.47f,Belly);
            Band(s,-21.06f+AftShift,WellStart+.06f,-.47f,-.425f,StripePaint);
            Band(s,-21.06f+AftShift,WellStart+.06f,-.425f,-.25f,SkinPaint);
            Chin(s,WellStart+.06f,19.6f);
            Band(s,19.6f,21.06f,-Mathf.PI/2,-.25f,SkinPaint);
            Band(s,-21.06f+AftShift,17.36f,.85f,Mathf.PI/2,SkinPaint);
            if(er)ErBarrel(s);
            else if(plainNg||vintage)SevenBarrel(s);
            else if(shortBoeing)EightBarrel(s);
            else{
                float start=-21.06f;
                foreach(float end in new[]{-13.47f,14.53f,17.36f}){
                    if(end==14.53f){
                        const float z0=13.69f-41*.612f-.306f,z1=13.69f+.306f;
                        Band(s,start,z0,-.25f,.85f,SkinPaint);
                        Band(s,z1,end,-.25f,.85f,SkinPaint);
                        Band(s,z0,z1,-.25f,.088f,SkinPaint);
                        Band(s,z0,z1,.422f,.85f,SkinPaint);
                    }else Band(s,start,end,-.25f,.85f,SkinPaint);
                    start=end+.94f;
                }
                for(int i=0;i<42;i++)Window(s,13.69f-i*.612f,.255f,.135f,.098f);
            }
            Nose(s);
            if(vintage||six)ClEyebrows(s);
            Titles(s);
            foreach(float entry in new[]{RearDoor,DoorStation(s<0?0:2)})Jamb(s,entry);
            // The rising tail stripe follows a continuous curve.
            for(int layer=0;layer<2;layer++){
                Grid(layer==0?Belly:StripePaint,66,18,(u,v)=>{
                    float f=1-u;
                    float top=Mathf.Min(1.562f,-.422f+2.4f*f);
                    return Skin(s,-20.7f+AftShift+7.82f*u,layer==0?Mathf.Lerp(-.43f,top,v):-.43f+1.72f*f+.035f*v,.01f+.007f*layer);
                },s>0);
            }
        }
        if(original||six||cl400||cl500)ClApu();
        else Rod(Steel,V(0,1.19f,-21.06f+AftShift),V(0,1.19f,-20.99f+AftShift),.14f,32);
        if(!original&&!cl500&&!six)Ball(SkinPaint,V(0,1.938f,-3.8f+AftShift),V(.34f,.15f,.8f));
        EntryLeaves();
    }
    void Jamb(int s,float entry)
    {
        float half=DoorHalf(s,entry),upper=DoorUpper(s,entry);
        foreach(int edge in new[]{-1,1}){
            float k=entry+half*edge;
            Grid(Al,22,1,(u,v)=>Skin(s,k,Mathf.Lerp(-.25f,upper,u),-.145f*v),s*edge>0);
            Grid(Al,22,1,(u,v)=>Skin(s,k,Mathf.Lerp(-.25f,upper,u),-.145f*v),s*edge<0);
            float angle=edge==1?upper:-.25f;
            Grid(Al,6,1,(u,v)=>Skin(s,entry+(2*u-1)*half,angle,-.15f*v),s*edge<0);
            Grid(Al,6,1,(u,v)=>Skin(s,entry+(2*u-1)*half,angle,-.15f*v),s*edge>0);
        }
        Box(Steel,V(s*(neo?1.80f:1.697f),-.491f,entry),V(.237f,.029f,2*half+.008f));
    }
    void EntryLeaves()
    {
        int d=0;
        foreach(int s in new[]{-1,1})foreach(float z in new[]{DoorStation(s<0?0:2),RearDoor}){
            doors[d++]=Begin("Entry "+s+" "+z,root,Skin(s,z,.24f));
            float half=DoorHalf(s,z),upper=DoorUpper(s,z);
            float middle=(upper-.25f)*.5f,rise=(upper+.25f)*.5f-.08f;
            for(int j=0;j<4;j++){
                float a=j*Tau/4;
                float zc=z+Mathf.Sign(Mathf.Cos(a+.7f))*(half-.14f);
                float ac=middle+Mathf.Sign(Mathf.Sin(a+.7f))*rise;
                Vector3 Corner(float t)=>Skin(s,zc+.14f*Mathf.Cos(t),ac+.068f*Mathf.Sin(t),.015f);
                for(int v=0;v<5;v++)
                    Rod(Steel,Corner(a+v*Tau/20),Corner(a+(v+1)*Tau/20),.009f,6);
            }
            Band(s,z-half,z+half,-.25f,upper,SkinPaint);
            foreach(int edge in new[]{-1,1}){
                Vector3 Edge(float u)=>Skin(s,z+half*edge,middle+rise*(2*u-1),.015f);
                for(int n=0;n<15;n++)Rod(Steel,Edge(n/15f),Edge((n+1)/15f),.009f,6);
                float angle=middle+edge*(rise+.068f);
                Rod(Steel,Skin(s,z-half+.14f,angle,.016f),Skin(s,z+half-.14f,angle,.016f),.009f,6);
                Grid(Al,18,1,(u,v)=>Skin(s,z+edge*half,Mathf.Lerp(-.25f,upper,u),-.12f*v),s*edge>0);
            }
            Band(s,z-half+.02f,z+half-.02f,-.24f,upper-.012f,SkinPaint,.009f);
            Window(s,z,.29f,.115f,.068f);
            Rod(Al,Skin(s,z-.23f,.11f,.03f),Skin(s,z+.05f,.11f,.03f),.022f);
            // Inner moulding, handle escutcheon, operating arc and a rotating
            // grip. The jamb placard stays inside when the plug swings clear.
            var hinge=Skin(s,z-.158f,.135f,-.149f);
            Box(0xb6bec6,hinge+V(s*.042f,0,.128f),V(.048f,.182f,.432f));
            Box(0x525f69,hinge+V(s*.01f,0,.129f),V(.023f,.077f,.316f));
            Rod(Al,hinge,hinge-V(s*.041f,0,0),.054f,20);
            for(int n=0;n<15;n++){
                float a=n*.105f;
                Vector3 Mark(float theta)=>hinge+V(-s*.034f,.281f*Mathf.Sin(theta),.281f*Mathf.Cos(theta));
                Rod(0xc6382d,Mark(a),Mark(a+.105f),.006f,6);
            }
            var decal=Skin(s,z-.264f,.329f,-.149f);
            Box(White,decal,V(.034f,.072f,.154f));
            Legend("OPEN",decal-V(s*.02f,0,0),.033f,0xb62f22,0,s*90);
            var id=Skin(s,z-.304f,.402f,-.129f);
            Box(0x263446,id,V(.026f,.081f,.103f));
            Legend(neo?(z>0?"1":"4")+(s<0?"L":"R"):(s<0?"L":"R")+(z>0?"1":"2"),id-V(s*.014f,0,0),.041f,Letter,0,s*90);
            for(int n=0;n<2;n++){
                float a=.017f+n*.026f;
                var t=Skin(s,z,a,-.091f);
                Box(0x596470,t,V(.029f,.018f,.434f));
                for(int i=0;i<13;i++)
                    Box(0xbfc8ce,t+V(-s*.017f,0,(i-6)*.032f),V(.006f,.021f,.009f));
            }
            var grab=Skin(s,z+.337f,.317f,-.133f);
            Rod(0xebedef,grab+V(0,-.137f,0),grab+V(-s*.088f,.137f,0),.018f);
            foreach(int n in new[]{-1,1}){
                var p=grab+V(-s*(n+1)*.044f,n*.137f,0);
                Rod(Al,p,p+V(s*.064f,0,0),.019f);
            }
            doorHandles[d-1]=Begin("Door latch",doors[d-1],hinge,Skin(s,z,.24f));
            Rod(0xc43829,hinge-V(s*.051f,0,0),hinge+V(-s*.051f,0,.247f),.021f);
            Rod(0xe7e8e9,hinge+V(-s*.052f,0,.091f),hinge+V(-s*.052f,0,.247f),.025f);
            Begin("Door frame",root,Vector3.zero);
            var jamb=Skin(s,z+half-.035f,.204f,-.146f);
            Box(0x56616b,jamb,V(.061f,.494f,.054f),Quaternion.Euler(0,0,s*11.5f));
            Box(0xc93629,jamb-V(s*.04f,0,0),V(.024f,.133f,.043f));
            var exit=Skin(s,z,upper+.016f,-.156f);
            Box(0xf1f1ed,exit,V(.071f,.104f,.329f));
            Legend("EXIT",exit-V(s*.039f,0,0),.062f,0xc83128,0,s*90);
        }
    }
}
