using UnityEngine;

internal sealed partial class Jet
{
    Transform serviceStairsC;
    internal void SetMobileStairsC(bool parked,bool slide)
    {
        if(stair==null)return;
        float travel=concorde?exitTravelC[0]:entryTravel[0];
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
            float start=side>0?(concorde?2.24f:2.41f):edge+.192f;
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
        Flush();
    }
}
