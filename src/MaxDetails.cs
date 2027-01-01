using UnityEngine;

internal sealed partial class Jet
{
    // Fixed fittings in the 737 flight deck. All dimensions in metres. The
    // detents, handwheel and toe brakes depict the stowed / neutral position.
    void MaxDetailPass()
    {
        Begin(original?"Original deck fittings":clSeries?"Classic deck fittings":ng?"NG deck fittings":"MAX deck fittings",cabin,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            MaxGlarePad(s);
            MaxSlidingLight(s);
            MaxSideConsole(s);
            MaxFootwell(s);
        }
        MaxSteeringWheel();
    }

    void MaxGrip(int s,Vector3 hub,bool outer)
    {
        // Continuous moulded horn from the crossbar into a palm swell. The
        // two cross sections are transported along the tangent of the elbow.
        Vector3 Axis(float t){
            float k=1-t;
            // A generous lower elbow and an inward curve at thumb height.
            float x=.111f*k*k*k+.209f*3*k*k*t+.181f*3*k*t*t+.152f*t*t*t;
            float y=-.008f*3*k*k*t+.066f*3*k*t*t+.171f*t*t*t;
            return hub+V(s*x,y,-.018f*t*t);
        }
        Grid(HornEnamel737,32,40,(u,t)=>{
            float a=u*Tau;
            Vector3 axis=(Axis(t+.0003f)-Axis(t-.0003f)).normalized;
            Vector3 n=Vector3.Cross(Vector3.forward,axis).normalized;
            Vector3 b=Vector3.Cross(axis,n);
            float grip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,.88f,t));
            float radius=.022f-.0037f*grip+.0062f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.85f,.99f,t));
            float pad=Mathf.Max(0,Mathf.Sin(a))*.0012f*grip*Mathf.Cos(t*Tau*9);
            return Axis(t)+(radius+pad)*(n*Mathf.Cos(a)+b*Mathf.Sin(a)*(1+.18f*grip));
        });
        var c=Axis(1);
        Ball(HornEnamel737,c,V(.0255f,.027f,.029f),32);
        if(!outer){
            var p=c+V(0,.001f,-.017f);
            Rod(Guard,p,p-V(0,0,.014f),.022f,30);
            Rod(Steel,p-V(0,0,.014f),p-V(0,0,.015f),.0201f,32);
            Rod(0x343739,p-V(0,0,.015f),p-V(0,0,.017f),.0193f,32);
        }
        var trigger=c+V(0,-.028f,.026f);
        Box(Guard,trigger,V(.027f,.036f,.018f),Quaternion.Euler(15,0,0));
        for(int j=0;j<2;j++){
            var dot=hub+V(.085f*s,.01f*j,-.0215f);
            Rod(Steel,dot,dot-V(0,0,.002f),.0021f,8);
        }
    }

    void MaxGlarePad(int s)
    {
        // Bridge the flat MCP shroud to the swept, slightly crowned inner sill.
        // Keep the far edge inside the lower windscreen gasket on both sides.
        Vector3 Pad(float u,float v){
            float x=1.071f*u;
            float shoulder=u*u*u*u;
            return V(s*x,.556f+.027f*Mathf.Sin(v*Mathf.PI)+.024f*v
                -shoulder*Mathf.Lerp(.054f,.018f,v),Mathf.Lerp(18.36f,19.465f-.621f*x,v));
        }
        Grid(Bakelite,16,10,Pad,s>0);
        Grid(Guard,20,4,(u,v)=>Vector3.Lerp(Pad(u,.63f),Pad(u,1)+V(0,.004f,-.003f),v)
            +V(0,.027f*Mathf.Sin(v*Mathf.PI)*(1-u*u),0),s>0);
        Grid(Plate,16,1,(u,v)=>Pad(u,1)-Vector3.up*(v*.047f),s<0);
        // Demister mouths follow the windshield sweep. Both lips share the
        // curvature of the anti-glare pad, including the outboard return.
        Grid(Guard,12,2,(u,v)=>Pad(.145f+.671f*u,.774f+.065f*v)+V(0,.0025f,0),s>0);
        Grid(Trim,12,1,(u,v)=>Pad(.145f+.671f*u,.77f+.006f*v)+V(0,.0027f,0),s>0);
        for(int i=1;i<8;i++){
            float t=.145f+.084f*i;
            Rod(Plate,Pad(t,.773f)+V(0,.003f,0),Pad(t,.841f)+V(0,.003f,0),.0021f,5);
        }
        // A padded rollover at each outer end of the glare shield. The narrow
        // outboard cheek plate sits clear of the existing six annunciators.
        Vector3 Lip(float u,float v){
            float a=u*1.407f;
            return V(s*(.887f+.227f*Mathf.Sin(a)),.556f-.159f*(1-Mathf.Cos(a)),
                     17.992f+.057f*u+.403f*v);
        }
        Grid(Bakelite,10,2,Lip,s>0);
        Grid(Guard,10,1,(u,v)=>Vector3.Lerp(Lip(u,0),V(Lip(u,0).x,.409f,Lip(u,0).z),v),s<0);
        Grid(Guard,10,1,(u,v)=>Lip(u,0)+V(0,-.008f*v,-.003f),s<0);
        Grid(Plate,1,1,(u,v)=>Lip(1,u)-V(0,v*.048f,0),s>0);
        var q=Quaternion.Euler(0,-15*s,0);
        var p=V(1.001f*s,.464f,18.000f);
        Box(Slate,p,V(.142f,.067f,.013f),q);
        for(int k=-1;k<=1;k+=2){
            var button=p+q*V(k*.033f,-.008f,-.006f);
            Rod(Trim,button,button-q*V(0,0,.007f),.015f,10);
            Rod(Guard,button-q*V(0,0,.007f),button-q*V(0,0,.016f),.011f,10);
            Legend(k*s<0?"CLOCK":"MIC",p+q*V(k*.033f,.017f,-.0075f),.0066f,Letter,0,-15*s);
        }
        // Grab loop above the main windshield, hung from the header.
        Vector3 Brow(float u)=>Vector3.Lerp(V(0,.947f,18.91f),V(s*.91f,.992f,18.42f),u)
                             +V(-.024f*s,-.019f,-.041f);
        Rod(Plate,Brow(.05f),Brow(.96f),.019f,8);
        var a0=Brow(.55f);var a1=Brow(.81f);
        var b0=a0+V(-s*.008f,-.055f,-.014f);var b1=a1+V(-s*.008f,-.055f,-.014f);
        Rod(Guard,a0,b0,.008f,8);Rod(Guard,a1,b1,.008f,8);
        Rod(Bakelite,b0,b1,.01f,10);
    }

    void MaxSlidingLight(int s)
    {
        // No. 2 sliding pane. Pick up the exact lower corners used by Nose().
        var rear=Skin(s,17.36f,.388f);
        var hinge=V(s*1.49f,.504f,18.11f);
        var forward=V(s*1.125f,.55f,18.83f);
        var inward=V(-s*.055f,-.021f,-.037f);
        var foot=hinge+inward;
        Rod(Plate,rear+inward,foot,.023f,8);
        Rod(Plate,foot,forward+inward,.023f,8);
        var rail=V(-.018f*s,.007f,-.004f);
        Rod(Steel,rear+inward+rail,foot+rail,.0065f,8);
        Rod(Steel,foot+rail,forward+inward+rail,.0065f,8);
        // Recessed sill liner, with a folded lower edge over the side shelf.
        var edge=V(1.319f*s,.372f,18.01f);
        var ends=V(1.318f*s,.374f,17.36f);
        Panel(Slate,rear+inward,foot,edge,ends,true);
        Panel(Slate,foot,forward+inward,V(1.108f*s,.39f,18.422f),edge,true);
        Panel(Plate,edge,V(1.108f*s,.39f,18.422f),V(1.10f*s,.38f,18.295f),V(.959f*s,.367f,18.01f),true);
        // Pivot, black release lever and short thumb trigger, inboard of the
        // track. None of the fittings occupies the external wiper sweep.
        var pin=foot+V(-s*.025f,.031f,-.019f);
        var rootPin=pin+V(-s*.055f,0,-.026f);
        Rod(Plate,foot,pin,.029f,10);
        Rod(Steel,pin,rootPin,.017f,10);
        var grip=rootPin+V(-s*.062f,.14f,-.049f);
        Rod(Guard,rootPin,grip,.017f,10);
        Rod(Bakelite,rootPin+V(-s*.011f,.025f,-.009f),grip,.019f,10);
        Rod(Trim,rootPin+V(-s*.027f,.046f,.005f),grip+V(0,-.018f,.028f),.008f,8);
        Ball(Guard,rootPin,V(.024f,.023f,.024f),8);
        Rod(Trim,rootPin-V(.021f*s,0,0),rootPin-V(.025f*s,0,0),.009f,8);
    }

    void MaxSideConsole(int s)
    {
        // The outer fascia below the existing shelf carries the tiller on the
        // left. The inboard ledge is free of the full travel of the yoke.
        Box(Slate,V(1.081f*s,-.114f,cl500?17.399f:17.33f),V(.142f,.646f,cl500?.784f:.923f));
        Box(Trim,V(1.015f*s,.195f,cl500?17.367f:17.304f),V(.021f,.021f,cl500?.72f:.846f));
        Box(Bakelite,V(1.005f*s,-.203f,17.295f),V(.019f,.207f,.511f));
        Box(Plate,V(.985f*s,-.23f,17.295f),V(.034f,.187f,.524f));
        Rod(Trim,V(.963f*s,-.143f,17.045f),V(.963f*s,-.143f,17.545f),.008f,8);

        // Side utility panel, circular cup recess and sliding document tray.
        var console=V(s*1.157f,.373f,17.482f);
        Box(Plate,console,V(.231f,.012f,.303f));
        var cup=console+V(.027f*s,.006f,-.071f);
        Rod(Trim,cup,cup+V(0,.011f,0),.056f,20);
        Rod(Guard,cup+V(0,.009f,0),cup+V(0,.0118f,0),.048f,20);
        var tray=V(1.161f*s,.375f,cl500?17.169f:17.096f);
        Box(Plate,tray,V(.239f,.007f,cl500?.323f:.387f));
        Box(Guard,tray+V(0,.004f,0),V(.208f,.004f,cl500?.3f:.321f));
        Box(Slate,tray+V(0,.007f,0),V(.189f,.004f,cl500?.283f:.305f));
        if(!cl500)Box(Trim,tray+V(0,.011f,.118f),V(.096f,.006f,.015f));
        for(int i=-1;i<=1;i+=2){
            var k=console+V(i*.051f,.006f,.061f);
            Rod(Guard,k,k+V(0,.01f,0),.025f,12);
            Rod(Trim,k+V(0,.01f,0),k+V(0,.036f,0),.017f,10);
            if(!cl500)Box(Guard,k+V(0,.037f,.007f),V(.003f,.002f,.014f));
            Legend(s*i<0?"MAP":"CHART",k+V(0,.0011f,.042f),.008f,Letter,90);
        }
        // The angled cap meets the side shelf at local x = .072 m. Keep the
        // entire louver and eyeball housing inboard of that intersection.
        var q=Quaternion.Euler(0,27*s,0);
        Vector3 End(float x,float y,float d)=>V(1.104f*s,.036f,17.973f)+q*V(s*x,y,-.34f-d);
        Box(Plate,End(-.038f,.215f,.002f),V(.218f,.132f,.007f),q);
        Box(Guard,End(-.079f,.213f,.007f),V(.103f,.079f,.007f),q);
        for(int i=-2;i<=2;i++)
            Box(Trim,End(-.079f,.213f+i*.014f,.013f),V(.094f,.004f,.012f),q*Quaternion.Euler(-21,0,0));
        Rod(Bakelite,End(.023f,.214f,.006f),End(.023f,.214f,.019f),.044f,16);
        Ball(Slate,End(.023f,.214f,.019f),V(.034f,.034f,.034f),12);
        Rod(Guard,End(.023f,.214f,.047f),End(.023f,.214f,.052f),.018f,12);
        Box(Trim,End(.023f,.214f,.054f),V(.035f,.004f,.003f),q);

        // Headset jack sockets below the vent.
        Box(Plate,End(-.037f,.055f,.002f),V(.171f,.099f,.007f),q);
        for(int i=-1;i<=1;i++){
            var p=End(-.037f+.047f*i,.051f,.006f);
            Rod(Trim,p,p-q*V(0,0,.008f),.013f,10);
            Rod(Guard,p-q*V(0,0,.008f),p-q*V(0,0,.009f),.008f,8);
        }
        Legend("HEADSET",End(-.037f,.085f,.0063f),.008f,Letter,0,27*s);
    }

    void MaxSteeringWheel()
    {
        // The captain's nose-wheel tiller has an open quadrant, two offset
        // spokes, and a scalloped inner grip. No mirrored wheel on the right.
        var hub=V(-.94f,.071f,17.559f);
        Rod(Plate,hub-V(.072f,0,0),hub-V(.038f,0,0),.054f,16);
        Rod(Steel,hub-V(.038f,0,0),hub,.018f,12);
        Rod(Guard,hub-V(.016f,0,0),hub+V(.022f,0,0),.032f,16);
        Rod(Bakelite,hub+V(.022f,0,0),hub+V(.026f,0,0),.024f,16);
        Vector3 Rim(float u,float r){
            float t=-.238f+2.167f*u;
            return hub+V(.02f,Mathf.Sin(t)*r,-Mathf.Cos(t)*r);
        }
        Grid(Guard,34,10,(u,v)=>{
            float a=Tau*v;
            float r=.015f-.0015f*Mathf.Cos(Tau*9*u)*Mathf.Max(0,-Mathf.Cos(a));
            return Rim(u,.143f+r*Mathf.Cos(a))+V(r*Mathf.Sin(a),0,0);
        });
        for(int i=0;i<2;i++){
            var elbow=Rim(i,.066f)+V(-.011f,.006f,-.008f);
            Rod(Bakelite,hub,elbow,.014f,8);
            Rod(Bakelite,elbow,Rim(i,.143f),.012f,8);
            Ball(Guard,Rim(i,.143f),V(.015f,.015f,.015f),8);
        }
        Box(Trim,hub+V(.027f,.013f,0),V(.002f,.014f,.003f));
    }

    void MaxFootwell(int s)
    {
        float x=.52f*s;
        // Reinforced sole plates straddle the column, with a stepped rubber
        // gaiter around its fixed foot. The heel rests sit above the floor.
        var boot=V(x,-.478f,17.96f);
        Box(Plate,boot,V(.155f,.009f,.171f));
        for(int i=0;i<4;i++){
            var p=boot+V(0,.004f+.014f*i,-.0028f*i);
            Rod(i%2==0?Guard:Bakelite,p,p+V(0,.015f,-.003f),.071f-.006f*i,12);
        }
        for(int j=-1;j<=1;j+=2){
            float px=x+.106f*j;
            var plate=V(px,-.477f,17.811f);
            Box(Steel,plate,V(.133f,.005f,.229f));
            for(int f=-2;f<=2;f++)
                Box(Plate,plate+V(.024f*f,.003f,0),V(.013f,.003f,.199f));
            // Existing tread backings are retained. A cast shoe, raised ribs,
            // toe-brake hinge and two dog-legged links complete each pedal.
            var shoe=V(px,-.295f,17.943f);
            var q=Quaternion.Euler(16,0,0);
            Vector3 Point(float u,float h,float d)=>shoe+q*V(u,h,d);
            Box(Plate,Point(0,0,.023f),V(.119f,.136f,.049f),q);
            Box(Trim,Point(0,0,-.004f),V(.113f,.129f,.007f),q);
            for(int r=-3;r<=3;r++)
                Box(Guard,Point(0,r*.016f,-.009f),V(.102f,.007f,.004f),q);
            Rod(Steel,Point(-.066f,-.066f,0),Point(.066f,-.066f,0),.01f,8);
            for(int k=-1;k<=1;k+=2){
                var stud=Point(.044f*k,-.066f,0);
                var link=V(px+.044f*k,-.426f,18.015f);
                Rod(Slate,stud,link,.011f,8);
                Rod(Steel,link,link+V(0,-.048f,.036f),.009f,8);
                Rod(Trim,link-V(.014f,0,0),link+V(.014f,0,0),.012f,8);
            }
            Box(Plate,V(px,-.474f,18.051f),V(.125f,.01f,.066f));
        }
    }
}
