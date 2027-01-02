using UnityEngine;

internal sealed partial class Jet
{
    Transform serviceStairsC;
    internal void SetMobileStairsC(bool parked,bool slide)
    {
        if(stair==null)return;
        float travel=concorde?exitTravelC[0]:dreamliner?doors789[0].Travel:b777?entryTravel77w[0]:entryTravel[0];
        stair.Deploy(parked,travel,slide);
        ShowStairs();
    }
    void ShowStairs()
    {
        bool show=!distant&&stair!=null&&stair.Deployed;
        if(show&&!serviceStairsC)BuildMobileStairs();
        if(serviceStairsC&&serviceStairsC.gameObject.activeSelf!=show)
            serviceStairsC.gameObject.SetActive(show);
    }
    void BuildMobileStairs()
    {
        const int frame=0xd1d6d4,reflector=0xf5b444;
        const float depth=PassengerStair.Going;
        float top=stair.Top,foot=stair.Foot,z=stair.DoorZ,y=stair.Sill,ground=stair.Ground;
        float edge=stair.Edge,rise=stair.Rise,axle=top-.46f,rear=foot-1.11f;
        serviceStairsC=Begin(JetModel.Title(type)+" mobile passenger stairs",root,Vector3.zero);
        Box(0x666e71,V(-(top+edge)*.5f,y-.065f,z),V(top-edge+.014f,.13f,1.095f));
        // The rubber lip spans the narrow gap to the fixed sill.
        Box(Rubber,V(-edge,y-.042f,z),V(.11f,.103f,.894f));
        Box(reflector,V(-edge-.07f,y+.004f,z),V(.042f,.009f,.926f));
        for(int i=1;i<10;i++)
            Box(0x485055,V(-Mathf.Lerp(edge+.079f,top,i*.1f),y+.001f,z),V(.042f,.003f,.981f));
        for(int i=0;i<stair.Steps;i++){
            var p=V(-top-(i+.5f)*depth,y-.032f-(i+1)*rise,z);
            if(i<stair.Steps-1){
                Box(0x747f82,p,V(depth+.006f,.064f,1.07f));
                Box(reflector,p+V(-depth*.44f,.034f,0),V(.03f,.008f,1.064f));
                for(int k=0;k<3;k++)
                    Box(0x465058,p+V((k-1)*.058f,.033f,0),V(.021f,.003f,1.02f));
            }
            Box(0xcdcfca,p+V(depth*.47f,(rise+.032f)*.5f,0),V(.022f,rise-.032f,.995f));
        }
        for(int side=-1;side<=1;side+=2){
            Vector3 At(float offset,float h)=>V(-offset,h,z+side*.534f);
            // The forward rail begins outboard of the open door leaf.
            float start=side>0?(concorde?2.24f:dreamliner||b777?edge+.81f:2.41f):edge+.192f;
            Rod(frame,At(top,y-.128f),At(foot-.19f,ground+.062f),.072f,12);
            for(int k=0;k<3;k++){
                float h=k==0?.24f:k==1?.574f:1.002f;
                int c=k==2?Al:frame;
                Rod(c,At(start,y+h),At(top,y+h),.022f,12);
                Rod(c,At(top,y+h),At(foot,ground+h),.022f,12);
            }
            int spans=(stair.Steps+3)/4;
            for(int k=-1;k<=spans;k++){
                float x=k<0?start:Mathf.Lerp(top,foot,(float)k/spans),level=y-stair.Drop(-x);
                Rod(frame,At(x,k==spans?ground+.024f:level-.064f),At(x,level+1.006f),.021f,12);
                Rod(0x859191,At(x,level+.986f),At(x,level+1.02f),.026f,16);
            }
            Box(frame,At((top+start)*.5f,y+.052f),V(top-start+.038f,.109f,.042f));
            Box(frame,At(foot-.114f,ground+.063f),V(.281f,.089f,.074f));
            Box(Rubber,At(foot-.116f,ground+.011f),V(.274f,.022f,.083f));
            // Towable chassis, cross bracing, levelling jacks and wheels.
            Box(frame,At((axle+rear)*.5f,ground+.341f),V(rear-axle+1.18f,.118f,.096f));
            Rod(frame,At(axle,ground+.334f),At(axle,y-.085f),.058f,10);
            Rod(frame,At(top,ground+.334f),At(top,y-.085f),.048f,10);
            Rod(frame,At(rear-.33f,ground+.334f),At(axle,y-.239f),.046f,10);
            Rod(frame,At(axle,ground+.334f),At(top,y-.159f),.037f,10);
            Rod(frame,At(rear-.35f,ground+.334f),At(rear-.35f,y-stair.Drop(.35f-rear)-.142f),.046f,10);
            foreach(float centre in new[]{axle,rear}){
                var w=At(centre,ground+.178f);
                Rod(Rubber,w-V(0,0,.082f),w+V(0,0,.082f),.178f,24);
                Rod(Al,w-V(0,0,.087f),w+V(0,0,.087f),.104f,20);
                Rod(Steel,w-V(0,0,.1f),w+V(0,0,.1f),.041f,16);
                float jack=centre+(centre==axle?-.42f:.42f);
                Rod(frame,At(jack,ground+.17f),At(jack,ground+.586f),.063f,12);
                Rod(Al,At(jack,ground+.03f),At(jack,ground+.18f),.033f,12);
                Rod(Rubber,At(jack,ground),At(jack,ground+.041f),.113f,16);
                Box(reflector,At(jack,ground+.36f)+V(0,0,.062f*side),V(.085f,.044f,.007f));
            }
        }
        foreach(float centre in new[]{axle,rear}){
            var p=V(-centre,ground+.316f,z);
            Box(frame,p,V(.13f,.095f,1.07f));
        }
        if(dreamliner||b777)BuildStairCanopy();
        else Flush();
    }

    Material canopyGlass;
    void BuildStairCanopy()
    {
        const int enamel=0xdddeda,liner=0x9ba7ac;
        const float radius=.657f;
        float head=stair.Top,tail=stair.Foot-.301f,z=stair.DoorZ;
        float Level(float x)=>stair.Sill-stair.Drop(-x);
        Vector3 Arc(float x,float u,float dr=0)
        {
            float t=u*Mathf.PI;
            return V(-x,Level(x)+1.026f+(1.148f+dr)*Mathf.Sin(t),z+(radius+dr)*Mathf.Cos(t));
        }
        // The forward side of the landing must clear the translated door.
        float lead=stair.Edge+.821f;
        float Station(int i)=>i==0?lead:Mathf.Lerp(head,tail,(i-1)/5f);
        for(int i=0;i<=6;i++){
            float x=Station(i);
            for(int k=0;k<22;k++)
                Rod(Al,Arc(x,k/22f),Arc(x,(k+1f)/22f),i==6?.026f:.017f,10);
            for(int s=-1;s<=1;s+=2){
                var a=Arc(x,s<0?1:0);
                Rod(enamel,a,a-V(0,1.047f,.077f*s),.024f,12);
                Rod(Al,a,a-V(0,.025f,.122f*s),.021f,10);
                if(i>0){
                    float last=Station(i-1);
                    Vector3 Side(float u,float v){
                        float d=Mathf.Lerp(last,x,u);
                        return V(-d,Level(d)-.147f+v*1.08f,z+s*(.575f+.069f*v));
                    }
                    Grid(enamel,1,1,Side,s>0);
                    Grid(liner,1,1,Side,s<0);
                    Rod(Al,Side(0,1),Side(1,1),.025f,10);
                    Rod(Al,Side(0,0),Side(1,0),.033f,12);
                    Rod(Diffuser,Side(.124f,.772f)-V(0,0,.015f*s),Side(.83f,.772f)-V(0,0,.015f*s),.013f,10);
                }
            }
        }
        for(int side=-1;side<=1;side+=2){
            var tailLight=V(-tail,Level(tail)+.71f,z+side*.611f);
            Box(0x29333c,tailLight,V(.079f,.324f,.089f));
            Box(0xc63824,tailLight+Vector3.left*.041f,V(.013f,.248f,.058f));
            Box(0xefbb3d,tailLight+V(-.042f,.106f,0),V(.013f,.044f,.057f));
        }
        // One transparent batch for the six curved canopy segments.
        var shader=Shader.Find("Standard")??Shader.Find("Legacy Shaders/Transparent/Specular")??
            Shader.Find("KSP/Alpha/Translucent");
        if(!shader){Flush();return;}
        canopyGlass=new Material(shader){name="Boarding canopy"};
        if(!Glazing(canopyGlass,.47f)){Flush();return;}
        canopyGlass.color=new Color(.116f,.177f,.241f,.48f);
        var cover=Begin("Passenger stair canopy",serviceStairsC,Vector3.zero);
        for(int i=1;i<=6;i++){
            float a=Station(i-1),b=Station(i);
            for(int face=0;face<2;face++)Grid(liner,1,36,(u,v)=>Arc(Mathf.Lerp(a,b,u),v),face!=0);
        }
        Flush();
        var surface=cover.GetComponent<MeshRenderer>();
        surface.sharedMaterial=canopyGlass;
        surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        surface.receiveShadows=false;
    }
}
