using UnityEngine;

internal sealed partial class Jet
{
    // z, half width, crown and keel. Heights use the aircraft datum, not
    // the cabin floor. Squared radii give a rounded pole at the radome tip.
    static readonly float[,] AirbusSections = {
        {16.49f,1.975f, 2.070f,-2.070f},
        {17.16f,1.947f, 1.965f,-2.063f},
        {17.80f,1.852f, 1.735f,-2.040f},
        {18.43f,1.682f, 1.395f,-2.005f},
        {18.93f,1.489f, 1.005f,-1.970f},
        {19.24f,1.358f,  .705f,-1.936f},
        {19.80f,1.137f,  .155f,-1.850f},
        {20.20f, .983f,  .012f,-1.759f},
        {20.57f, .781f, -.191f,-1.628f},
        {20.88f, .516f, -.472f,-1.391f},
        {21.06f,    0f, -.935f, -.935f}
    };

    static Vector3 AirbusSection(int i)
    {
        float w=AirbusSections[i,1],h=.5f*(AirbusSections[i,2]-AirbusSections[i,3]);
        return V(w*w,h*h,.5f*(AirbusSections[i,2]+AirbusSections[i,3]));
    }

    static Vector3 AirbusForwardSkin(int s,float z,float angle,float dr=0)
    {
        int end=AirbusSections.GetLength(0)-1;
        int r=1;
        while(r<end && z>AirbusSections[r,0])r++;
        int l=r-1,p=Mathf.Max(0,l-1),n=Mathf.Min(end,r+1);
        float width=AirbusSections[r,0]-AirbusSections[l,0];
        float t=Mathf.Clamp01((z-AirbusSections[l,0])/width);
        var a=AirbusSection(l);var b=AirbusSection(r);
        var slope0=l==0?Vector3.zero:(b-AirbusSection(p))*(width/(AirbusSections[r,0]-AirbusSections[p,0]));
        var slope1=(AirbusSection(n)-a)*(width/(AirbusSections[n,0]-AirbusSections[l,0]));
        var q=Vector3.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*slope0-t*slope1);
        float x=Mathf.Sqrt(Mathf.Max(q.x,0)),h=Mathf.Sqrt(Mathf.Max(q.y,0));
        return V(s*(x+dr)*Mathf.Cos(angle),q.z+(h+dr)*Mathf.Sin(angle),z);
    }

    // Resolve the normal in the loft coordinates, independently of UV
    // patches. Adjacent chin, cheek, windshield and radome grids have
    // different tessellation and would otherwise produce visible creases.
    Vector3 NeoFinish(int s,float z,float angle,Vector3 point)
    {
        if(z>=21.0599f){
            flatNormals[vertices.Count]=Vector3.forward;
            return point;
        }
        float a=Mathf.Clamp(angle,-Mathf.PI*.5f,Mathf.PI*.5f);
        var tangent=AirbusForwardSkin(s,z,a+.003f)-AirbusForwardSkin(s,z,a-.003f);
        var axis=AirbusForwardSkin(s,Mathf.Min(z+.003f,21.06f),a)-
                 AirbusForwardSkin(s,Mathf.Max(z-.003f,16.49f),a);
        flatNormals[vertices.Count]=(s*Vector3.Cross(tangent,axis)).normalized;
        return point;
    }

    // Rear fixed pane, sliding side light, and forward windshield. The
    // diagonal rear corner, near-vertical B pillar and raked A pillar are
    // cut into the pressure shell. No second shell crosses the openings.
    void AirbusNose(int s)
    {
        const float start=16.49f,aft=17.80f,fore=19.80f,top=Mathf.PI/2;
        const float belt=-.25f;
        const int liner=0x4e5966;
        var sill=new[]{AirbusForwardSkin(s,aft,.104f),V(s*1.617f,.064f,18.43f),
            V(s*1.004f,.156f,19.365f),V(0,.155f,fore)};
        var brow=new[]{AirbusForwardSkin(s,aft,.472f),V(s*1.321f,.736f,18.426f),
            V(s*.888f,.733f,18.954f),V(0,.705f,19.24f)};
        float[] low={.104f,.221f,.63f,top},high={.472f,.663f,.913f,top};

        Chin(s,start,fore);

        for(int face=0;face<2;face++){
            bool inside=face!=0,reverse=(s>0)!=inside;
            int color=inside?liner:SkinPaint;
            float depth=inside?-.046f:0;
            for(int strip=0;strip<3;strip++){
                float from=strip==0?belt:strip==1?low[0]:high[0];
                float to=strip==0?low[0]:strip==1?high[0]:top;
                Grid(color,16,strip==0?14:strip==1?16:22,(u,v)=>{
                    float angle=Mathf.Lerp(from,to,v);
                    var pt=AirbusForwardSkin(s,Mathf.Lerp(start,aft,u),angle,depth);
                    if(strip==1){
                        var edge=Vector3.Lerp(sill[0],brow[0],v);
                        pt+=(edge-AirbusForwardSkin(s,aft,angle))*Mathf.Pow(u,5);
                    }
                    return inside?pt:NeoFinish(s,pt.z,angle,pt);
                },reverse);
            }
            for(int i=0;i<3;i++){
                // Parameterize the sill and roof separately. Their frame
                // stations differ longitudinally because the glass is raked.
                for(int upper=0;upper<2;upper++){
                    bool roof=upper!=0;
                    var edge=roof?brow:sill;var curve=roof?high:low;
                    Grid(color,16,roof?22:26,(u,v)=>{
                        float z=Mathf.Lerp(edge[i].z,edge[i+1].z,u);
                        float k=Mathf.Lerp(curve[i],curve[i+1],u);
                        float a=roof?Mathf.Lerp(k,top,v):Mathf.Lerp(belt,k,v);
                        var pt=AirbusForwardSkin(s,z,a,depth);
                        var offset=Vector3.Lerp(edge[i],edge[i+1],u)-AirbusForwardSkin(s,z,k);
                        pt+=offset*Mathf.Pow(roof?1-v:v,2.1f);
                        return inside?pt:NeoFinish(s,z,a,pt);
                    },reverse);
                }
            }
        }
        for(int i=0;i<3;i++)
            AirbusPane(s,i,sill[i],sill[i+1],brow[i+1],brow[i]);
        // Uniform polar spacing resolves the blunt tip with no flat cap.
        for(int strip=0;strip<2;strip++){
            Grid(SkinPaint,44,strip==0?21:32,(u,v)=>{
                float z=Mathf.Lerp(fore,21.06f,2*u-u*u);
                float a=Mathf.Lerp(strip==0?-top:belt,strip==0?belt:top,v);
                return NeoFinish(s,z,a,AirbusForwardSkin(s,z,a));
            },s>0);
        }
        AirbusSensors(s);
    }

    void AirbusPane(int s,int i,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {
        Vector3 Pane(float u,float v)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v);
        var normal=-s*Vector3.Cross(b-a,d-a).normalized;
        // Keep the cap of the rear fixed pane clipped. The proportions of the
        // margins depend on panel width so the physical mullions stay narrow.
        float gap=i==0?.073f:i==1?.065f:.038f;
        Vector3 Border(float t,int level)
        {
            float z=t*4;
            float x=Mathf.Clamp01(Mathf.Min(z,3-z));
            float y=Mathf.Clamp01(Mathf.Min(z-1,4-z));
            if(level==0 || level==5)
                return Pane(x,y)+(level==0?0:-.054f)*normal;
            float h=level==1?0:level==2?.011f:.023f;
            x=Mathf.Lerp(gap+h,1-gap-h,x);
            y=Mathf.Lerp(.056f+h,.944f-h,y);
            // Round the corners before cutting the fixed window's upper bevel.
            float radius=.055f;
            var q=V(x,y,0);
            var center=V(Mathf.Clamp(x,gap+h+radius,1-gap-h-radius),
                Mathf.Clamp(y,.056f+h+radius,.944f-h-radius),0);
            q=center+Vector3.ClampMagnitude(q-center,radius);
            if(i==0 && q.y-q.x>.653f){
                float bevel=(q.y-q.x-.653f)*.5f;
                q+=V(bevel,-bevel,0);
            }
            float depth=level==1?.004f:level==2?.006f:level==3?-.008f:-.071f;
            return Pane(q.x,q.y)+normal*depth;
        }
        for(int k=0;k<5;k++){
            int paint=k==0?SkinPaint:k==1?Steel:k==2?Rubber:k==3?Dark:0x4e5966;
            Grid(paint,64,1,(u,v)=>Vector3.Lerp(Border(u,k),Border(u,k+1),v),s>0);
        }
        // One-sided, exterior-facing glass is culled from both pilot seats.
        int first=vertices.Count;
        Grid(DeckGlazing,64,2,(u,v)=>Vector3.Lerp(Border(u,3),Pane(.5f,.5f)-normal*.008f,v),s>0);
        for(int n=first;n<vertices.Count;n++)flatNormals[n]=normal;
        if(i==2){
            // Park the blades along the lower gasket. The pantograph pair,
            // bearing and pressure link are separate from the glass surface.
            Vector3 At(float u,float v,float distance)=>Pane(u,v)+normal*distance;
            var anchor=At(.85f,.048f,.028f);
            Rod(Steel,At(.85f,.048f,.004f),anchor,.026f,12);
            Rod(Rubber,anchor,At(.49f,.096f,.033f),.009f,8);
            Rod(Dark,At(.84f,.069f,.032f),At(.49f,.116f,.033f),.006f,8);
            Rod(Rubber,At(.158f,.1f,.014f),At(.784f,.103f,.014f),.009f,8);
            Rod(Steel,At(.32f,.105f,.018f),At(.49f,.105f,.033f),.005f,8);
            Rod(Steel,At(.49f,.105f,.033f),At(.681f,.105f,.018f),.005f,8);
            if(s>0)Rod(0x4e5966,b+V(0,-.015f,-.051f),c+V(0,-.017f,-.046f),.051f,10);
        }
        if(i==1){
            // Sliding window rear pull handle and its inset mounting feet.
            var l=Pane(.033f,.225f)-normal*.084f;
            var h=Pane(.033f,.586f)-normal*.084f;
            var standoff=-normal*.064f;
            Rod(Al,l+normal*.045f,l+standoff,.011f,8);
            Rod(Al,h+normal*.045f,h+standoff,.011f,8);
            Rod(Dark,l+standoff,h+standoff,.016f,10);
        }
    }

    void AirbusSensors(int s)
    {
        // Raised lightning diverters terminate short of the centre of the cap.
        Grid(Steel,1,70,(u,v)=>AirbusForwardSkin(s,20.205f-.057f*Mathf.Sin((v-.5f)*Mathf.PI)+u*.008f,
            (v-.5f)*Mathf.PI,.003f),s>0);
        for(int k=0;k<18;k++){
            float angle=((k+.5f)/18-.5f)*Mathf.PI;
            float line=20.185f-.057f*Mathf.Sin(angle);
            Rod(0x89929c,AirbusForwardSkin(s,line,angle,.002f),AirbusForwardSkin(s,line,angle,.006f),.0034f,8);
        }
        for(int i=0;i<4;i++){
            float k=-1.19f+.741f*i;
            Grid(Al,28,1,(u,v)=>AirbusForwardSkin(s,20.222f-.057f*Mathf.Sin(k)+u*.731f,k+.009f*v,.006f),s>0);
        }
        // Flush inspection patch with a broken perimeter marking.
        Vector3 Patch(float x,float y,float outwards)=>AirbusForwardSkin(s,19.4f+x,-.185f+y,outwards);
        Grid(0x99a4a9,4,4,(u,v)=>Patch((u-.5f)*.172f,(v-.5f)*.126f,.007f),s>0);
        for(int k=0;k<4;k++){
            Vector3 Edge(float t)=>Patch(k==0?-.199f:k==1?.199f:(t-.5f)*.398f,
                k==2?-.15f:k==3?.15f:(t-.5f)*.3f,.006f);
            for(int j=0;j<6;j++)Rod(0x96504b,Edge((j+.2f)/6),Edge((j+.7f)/6),.004f,5);
        }
        // Stand-off pitot, incidence vane and the lower pressure ports.
        var basePt=AirbusForwardSkin(s,18.126f,-.495f,.006f);
        var end=basePt+V(.175f*s,-.046f,.056f);
        Ball(Al,basePt,V(.046f,.048f,.103f),12);
        Rod(Steel,basePt,end,.024f,10);
        Rod(Al,end,end+V(0,0,.21f),.011f,12);
        Rod(Rubber,end+V(0,0,.21f),end+V(0,0,.213f),.008f,10);
        var hub=AirbusForwardSkin(s,18.8f,-.728f,.009f);
        var shaft=V(s*.102f,-.106f,.021f);
        Rod(Steel,hub,hub+shaft*.145f,.079f,20);
        Rod(Al,hub,hub+shaft,.014f);
        Panel(Al,hub+shaft*.33f,hub+shaft,hub+shaft-V(0,0,.085f),
            hub+shaft*.28f-V(0,0,.096f),true);
        for(int j=0;j<3;j++){
            var p=AirbusForwardSkin(s,17.38f+.084f*j,-.267f,.005f);
            Ball(Steel,p,V(.009f,.012f,.012f),8);
        }
    }
}
