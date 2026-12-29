using UnityEngine;

internal sealed partial class Jet
{
    // 737-200 Advanced, Boeing D6-58325-6 Rev E 2.2.2 and 2.3.1.
    // Absolute station, half beam, crown, keel. The accessory section is
    // deeper than the inlet. Datum is midway between OEW and MTW clearances.
    static readonly Vector4[] OriginalCase={
        new Vector4(3.92f,.432f,-1.548f,-2.412f),
        new Vector4(4.69f,.494f,-1.486f,-2.474f),
        new Vector4(5.22f,.558f,-1.366f,-2.557f),
        new Vector4(5.88f,.606f,-1.268f,-2.627f),
        new Vector4(6.65f,.657f,-1.191f,-2.655f),
        new Vector4(7.37f,.691f,-1.150f,-2.630f),
        new Vector4(8.15f,.701f,-1.135f,-2.558f),
        new Vector4(8.73f,.683f,-1.128f,-2.486f),
        new Vector4(9.17f,.650f,-1.140f,-2.440f),
        new Vector4(9.365f,.618f,-1.172f,-2.408f),
        new Vector4(9.60f,.554f,-1.236f,-2.344f)
    };
    internal const float OriginalFanRadius=.503f;
    internal static Vector3 OriginalCenter(int s)=>V(4.83f*s,-1.79f,8.53f);
    static Vector4 OriginalSection(float z)
    {
        int i=1;
        while(i<OriginalCase.Length-1&&OriginalCase[i].x<z)i++;
        var a=OriginalCase[i-1];var b=OriginalCase[i];
        return Vector4.Lerp(a,b,Mathf.InverseLerp(a.x,b.x,z));
    }
    static Vector3 OriginalShell(int s,Vector4 section,float a,float offset=0)
    {
        float y=(section.z+section.w)*.5f,r=(section.z-section.w)*.5f;
        return V(s*4.83f+(section.y+offset)*Mathf.Cos(a),y+(r+offset)*Mathf.Sin(a),section.x);
    }
    internal static float OriginalCowlMargin(Vector3 p)
    {
        if(p.z<3.92f||p.z>9.60f)return float.PositiveInfinity;
        var q=OriginalSection(p.z);
        float x=(Mathf.Abs(p.x)-4.83f)/q.y,r=(q.z-q.w)*.5f,y=(p.y-(q.z+q.w)*.5f)/r;
        return (Mathf.Sqrt(x*x+y*y)-1)*Mathf.Min(q.y,r);
    }
    void OriginalCowlHull(int s)
    {
        int[] rows={0,1,3,4,6,8,10};
        ContactHull("Original cowl "+s,rows.Length,16,(r,i)=>OriginalShell(s,OriginalCase[rows[r]],Tau*i/16));
    }

    void OriginalEngine(int s,Transform parent,Vector3 origin)
    {
        var c=OriginalCenter(s);
        Begin("JT8D-17",parent,c,origin);
        Grid(Steel,88,3,(u,v)=>OriginalShell(s,Vector4.Lerp(OriginalCase[1],OriginalCase[2],v),Tau*u));
        Grid(Cowl,88,21,(u,v)=>{
            float station=2+7*v;
            int i=Mathf.Min(8,(int)station);
            return OriginalShell(s,Vector4.Lerp(OriginalCase[i],OriginalCase[i+1],station-i),Tau*u);
        });
        // Lower cowling door split lines, fastening pairs and red intake limit.
        foreach(float z in new[]{4.72f,5.205f,5.883f,7.379f,8.152f,8.748f,9.283f})
            Grid(z==8.748f?0xab3929:Steel,88,1,(u,v)=>
                OriginalShell(s,OriginalSection(z+v*(z==8.748f?.018f:.007f)),u*Tau,.002f));
        for(int j=-1;j<=1;j+=2){
            float lower=-Mathf.PI*.5f+j*.56f;
            foreach(float angle in new[]{lower,Mathf.PI*(j<0?1.025f:-.025f)})
                Grid(Steel,1,28,(u,v)=>OriginalShell(s,OriginalSection(5.23f+3.48f*v),angle+u*.008f,.002f));
            for(int i=0;i<7;i++){
                float z=5.34f+.516f*i;
                var p=OriginalShell(s,OriginalSection(z),lower);
                var q=Quaternion.AngleAxis(j*.56f*Mathf.Rad2Deg,Vector3.forward);
                Box(Al,p,V(.085f,.012f,.061f),q);
                Box(Guard,p+q*V(0,-.007f,0),V(.067f,.006f,.043f),q);
                Box(Pin,p+q*V(0,-.011f,0),V(.043f,.006f,.024f),q);
            }
            float side=j<0?Mathf.PI:0;
            // Recessed service panel with corner radii and a captive latch.
            Vector3 PanelAt(float a,float k,float depth){
                float m=Mathf.Cos(a),n=Mathf.Sin(a);
                return OriginalShell(s,OriginalSection(7.876f+k*.148f*Mathf.Sign(m)*Mathf.Pow(Mathf.Abs(m),.46f)),
                    side+j*(.26f+k*.138f*Mathf.Sign(n)*Mathf.Pow(Mathf.Abs(n),.46f)),depth);
            }
            Grid(Steel,40,1,(u,v)=>PanelAt(Tau*u,1-.053f*v,.003f),j>0);
            var latch=PanelAt(0,.61f,.006f);
            Box(Guard,latch,V(.009f,.039f,.095f));
            Box(Al,latch+V(j*.005f,.003f,0),V(.009f,.019f,.074f));
        }
        OriginalApron(s,false);
        OriginalIntake(s,c);
        OriginalNozzle(s);
        OriginalRotor(parent,origin,c);
        OriginalReverser(s,parent,origin);
    }

    void OriginalApron(int s,bool low)
    {
        // Close-coupled upper apron. Intersect the wing underside at each
        // span station rather than using the centreline for both cheeks.
        float[] stations={4.70f,5.23f,5.88f,6.65f,7.37f,8.15f,8.40f,8.72f,9.02f};
        float[] widths={.161f,.224f,.229f,.235f,.262f,.271f,.217f,.124f,.012f};
        Vector3 Apron(float u,float v){
            int j=Mathf.Min(7,(int)(8*v));
            float a=Tau*u,t=8*v-j,z=Mathf.Lerp(stations[j],stations[j+1],t);
            float dx=Mathf.Lerp(widths[j],widths[j+1],t)*Mathf.Cos(a);
            float x=4.83f+dx,lead=ClFoil(s,x,0,0).z,trail=ClFoil(s,x,1,0).z;
            float w=Mathf.InverseLerp(lead,trail,z);
            float roof=ClFoil(s,x,w,-1).y+.035f-.36f*Mathf.Max(0,z-lead);
            float keel=OriginalSection(z).z-.108f;
            return V(s*x,Mathf.Lerp(keel,Mathf.Max(keel+.025f,roof),.5f+.5f*Mathf.Sin(a)),z);
        }
        int sides=low?12:40;
        Grid(Al,sides,low?8:40,Apron,s<0);
        // Close the exposed aft bulkhead and the small intake end. Keep
        // the end normals independent of the rounded longitudinal skin.
        for(int end=0;end<=1;end++){
            int n=vertices.Count;
            var tris=Indices(Steel);
            vertices.Add((Apron(0,end)+Apron(.5f,end))*.5f-offset);
            bool reverse=(s>0)==(end==0);
            for(int i=0;i<=sides;i++){
                vertices.Add(Apron(i/(float)sides,end)-offset);
                if(i==0)continue;
                tris.Add(n);tris.Add(n+i+(reverse?1:0));tris.Add(n+i+(reverse?0:1));
            }
        }
        // Dorsal fairing ends in a long point behind the trailing edge.
        // Keep a shallow underside over the upper bucket's entire sweep.
        Grid(SkinPaint,low?12:30,low?9:32,(u,v)=>{
            float a=Tau*u,z=3.30f+2.45f*v;
            float r=Mathf.Sqrt(Mathf.Max(.0003f,4*v*(1-v)))*(.75f+.5f*v);
            return V(s*4.83f+.220f*r*Mathf.Cos(a),-.954f+.079f*r*Mathf.Sin(a)+.09f*v,z);
        });
    }

    // Local z/radius stations through the rolled anti-ice lip and liner.
    static readonly Vector2[] OriginalLip={
        new Vector2(9.365f,.618f),new Vector2(9.468f,.608f),new Vector2(9.542f,.592f),
        new Vector2(9.586f,.574f),new Vector2(9.6f,.554f),new Vector2(9.59f,.534f),
        new Vector2(9.552f,.518f),new Vector2(9.475f,.507f),new Vector2(9.34f,.502f)
    };
    void OriginalIntake(int s,Vector3 c)
    {
        Vector3 Inlet(float a,float z,float r)=>V(c.x+r*Mathf.Cos(a),c.y+r*Mathf.Sin(a),z);
        // Share rings across the roll. Independent strips split the normals
        // at every station and leave false concentric bands in the highlight.
        Grid(InletMetal,104,24,(u,v)=>{
            float step=v*(OriginalLip.Length-1);
            int i=Mathf.Min(OriginalLip.Length-2,(int)step);
            float t=step-i;
            Vector2 a=OriginalLip[i],b=OriginalLip[i+1];
            Vector2 da=i==0?b-a:(b-OriginalLip[i-1])*.5f;
            Vector2 db=i+2==OriginalLip.Length?b-a:(OriginalLip[i+2]-a)*.5f;
            if(i==4)da.x=0;
            if(i==3)db.x=0;
            Vector2 p=a+(b-a)*(t*t*(3-2*t))+(da*(1-t)-db*t)*(t*(1-t));
            return Inlet(u*Tau,p.x,p.y);
        });
        for(int i=0;i<54;i++){
            float a=Tau*(i+.5f)/54;
            Rod(Steel,Inlet(a,9.39f,.613f),Inlet(a,9.39f,.618f),.0036f,6);
        }
        Grid(0x79746e,96,5,(u,v)=>Inlet(u*Tau,9.34f-.595f*v,.502f+.006f*v));
        Grid(Guard,96,2,(u,v)=>Inlet(u*Tau,8.745f-.621f*v,.508f));
        Rod(0x141618,Inlet(0,8.119f,0),Inlet(0,8.126f,0),.509f,56);
        // ATA 72-23: the nose bullet, Pt2 probe and 19 inlet guide vanes
        // stay still. The wider master vane runs down to the six o'clock boss.
        for(int i=0;i<19;i++){
            float a=i*Tau/19-Mathf.PI/2;
            Vector3 Guide(float u,float v,float face){
                float angle=a-.057f*u*u+.018f*v;
                float r=Mathf.Lerp(.139f,.508f,v);
                float half=(i==0?.0085f:.004f)*Mathf.Sin(Mathf.PI*u)+.0013f;
                return Inlet(angle+face*half/r,8.803f-.19f*u-.035f*v,r);
            }
            foreach(int f in new[]{-1,1})Grid(0x646764,5,5,(u,v)=>Guide(u,v,f),f>0);
            Grid(InletMetal,1,6,(u,v)=>Guide(0,v,2*u-1),true);
        }
        Rod(0x62605d,Inlet(0,8.57f,0),Inlet(0,8.80f,0),.148f,44);
        Grid(Al,56,20,(u,v)=>Inlet(Tau*u,8.80f+.395f*Mathf.Sin(v*1.493f),.148f*Mathf.Cos(v*1.493f)));
        Rod(Al,Inlet(0,9.18f,0),Inlet(0,9.227f,0),.013f,16);
        Rod(Dark,Inlet(0,9.226f,0),Inlet(0,9.228f,0),.008f,14);
        float probe=-Mathf.PI/3;
        Rod(Steel,Inlet(probe,8.911f,.503f),Inlet(probe,8.911f,.43f),.009f,10);
        Rod(Al,Inlet(probe,8.89f,.43f),Inlet(probe,8.957f,.43f),.012f,10);
    }

    void OriginalRotor(Transform parent,Vector3 origin,Vector3 c)
    {
        fans.Add(new Joint(Begin("JT8D-17 fan",parent,c,origin),Vector3.forward,1));
        // JT8D-17 two-stage front fan. Roll each leading edge into the
        // pressure surface and taper the chord twist toward the casing.
        for(int stage=0;stage<2;stage++){
            int count=stage==0?27:40;
            for(int i=0;i<count;i++){
                Vector3 Blade(float u,float v,float f){
                    float r=Mathf.Lerp(.137f,OriginalFanRadius,v);
                    float a=Tau*i/count+u*Mathf.Lerp(.352f,.126f,v)+.035f*v*v;
                    float z=-.185f*stage-.132f*u-.028f*v+.014f*Mathf.Sin(Mathf.PI*u);
                    return c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),z+f*(.0009f+.004f*Mathf.Sin(Mathf.PI*u)));
                }
                foreach(int f in new[]{-1,1})Grid(0x42474b,4,stage==0?9:4,(u,v)=>Blade(u,v,f),f>0);
                Grid(stage==0?Al:Steel,1,7,(u,v)=>Blade(0,v,2*u-1));
            }
        }
        Rod(Steel,c-V(0,0,.357f),c+V(0,0,.024f),.143f,48);
    }

    const int OriginalHotMetal=0x82a211f;
    Material originalHot;
    float originalMetalTemp;
    internal void OriginalHeat(float spool,float dt)
    {
        if(!originalHot)return;
        float target=Mathf.Clamp01(spool);
        float before=originalMetalTemp;
        originalMetalTemp=Mathf.MoveTowards(originalMetalTemp,target,
            Mathf.Max(0,dt)*(target>originalMetalTemp?.13f:.042f));
        if(before==originalMetalTemp||(before<=.46f&&originalMetalTemp<=.46f))return;
        float k=Mathf.InverseLerp(.46f,1,originalMetalTemp);
        originalHot.SetColor("_EmissionColor",new Color(.19f,.044f,.007f)*k*k);
    }
    void OriginalNozzle(int s)
    {
        // Common mixed exhaust. The hot metal is well inside the duct.
        // There is no exposed high-bypass core or afterburner flame.
        originalHot=Paint(OriginalHotMetal);
        originalHot.EnableKeyword("_EMISSION");
        originalHot.SetColor("_EmissionColor",Color.black);
        Vector3 P(float a,float z,float r)=>V(4.83f*s+r*Mathf.Cos(a),OriginalPipeY+r*Mathf.Sin(a),z);
        void Ring(int paint,float z0,float r0,float z1,float r1){
            Grid(paint,72,1,(u,v)=>P(Tau*u,Mathf.Lerp(z0,z1,v),Mathf.Lerp(r0,r1,v)));
        }
        Ring(Steel,3.92f,.364f,3.92f,.385f);
        Ring(0x947d65,3.92f,.385f,4.246f,.388f);
        Ring(0x63594b,4.246f,.388f,4.695f,.396f);
        Ring(Steel,4.695f,.396f,4.695f,.494f);
        foreach(float z in new[]{4.08f,4.26f,4.47f})Ring(Al,z,.397f,z+.016f,.397f);
        Ring(0x342f2c,5.383f,.386f,3.92f,.364f);
        Ring(OriginalHotMetal,5.417f,.178f,5.383f,.386f);
        Ring(0x473d34,4.927f,.042f,5.417f,.178f);
        Rod(Steel,P(0,4.925f,0),P(0,4.998f,0),.046f,20);
        for(int i=0;i<20;i++){
            float a=i*Tau/20;
            // The exhaust observer looks forward along +Z at the pressure
            // face. Roll the vane into the throat with an aft-facing normal.
            Grid(0x5b5047,4,3,(u,v)=>P(a+.18f*u+.054f*v,
                5.227f+.14f*u-.023f*Mathf.Sin(u*Mathf.PI),.133f+.25f*v));
        }
    }

    void OriginalLowEngine(int s)
    {
        for(int i=1;i<OriginalCase.Length;i++)
            Grid(i==1?Al:Cowl,22,1,(u,v)=>OriginalShell(s,Vector4.Lerp(OriginalCase[i-1],OriginalCase[i],v),Tau*u));
        var c=OriginalCenter(s);
        Rod(Dark,V(c.x,c.y,9.56f),V(c.x,c.y,9.602f),.519f,24);
        Rod(Steel,V(c.x,OriginalPipeY,3.918f),V(c.x,OriginalPipeY,3.925f),.386f,20);
        OriginalApron(s,true);
    }
}
