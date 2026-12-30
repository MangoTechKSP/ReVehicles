using UnityEngine;

internal sealed partial class Jet
{
    // A parked restraint rests on the seat. It is not a rigid bar across
    // the native crew model. The two shoulder latches hang independently.
    void CrewHarness(SeatCut back,SeatCut pan,int side)
    {
        var q=back.frame;
        Vector3 Shoulder(float u,float v)
        {
            float x=side*(.60f+.15f*(1-v)+.047f*Mathf.Sin(4*v));
            float across=(u-.5f)*.044f/back.w;
            var point=back.Point(x+across,.02f+.969f*v,.0085f+.003f*Mathf.Sin(11*v));
            // The lead passes into the guide above the upholstered shoulder.
            return point+q*V(0,0,.009f*Mathf.Pow(v,12));
        }
        void Ribbon(System.Func<float,float,Vector3> face,Quaternion frame)
        {
            int start=vertices.Count;
            Grid(PilotStrap,6,32,face);
            CutCloth(start,face(.5f,0)-frame*V(.022f,0,0),frame,.044f,6);
            var sunk=frame*V(0,0,-.0023f);
            for(int k=0;k<2;k++){
                Grid(PilotStrap,1,32,(u,v)=>face(k,v)+sunk*u,k==0);
                var edge=neo?0x35465a:0x423e3b;
                Grid(edge,1,32,(u,v)=>face(.012f+k*.951f+.024f*u,v)-sunk*.18f);
                Grid(neo?0x8d99a6:0xa19789,1,32,(u,v)=>face(.074f+k*.831f+.021f*u,v)-sunk*.22f);
            }
        }
        Ribbon(Shoulder,q);
        var guide=Shoulder(.5f,1);
        Box(Bakelite,guide-q*V(0,0,.019f),V(.067f,.032f,.04f),q);
        Box(Guard,guide+q*V(0,.004f,.001f),V(.052f,.014f,.006f),q);
        Rod(Steel,guide+q*V(-.026f,.008f,.005f),guide+q*V(.026f,.008f,.005f),.003f,10);
        void Slider(Vector3 centre,Quaternion r,bool latch)
        {
            for(int j=-1;j<=1;j+=2){
                Rod(Al,centre+r*V(j*.024f,-.016f,0),centre+r*V(j*.024f,.016f,0),.0027f,10);
                Rod(Al,centre+r*V(-.024f,j*.016f,0),centre+r*V(.024f,j*.016f,0),.0027f,10);
                for(int k=-1;k<=1;k+=2)
                    Ball(Steel,centre+r*V(j*.024f,k*.016f,0),V(.0028f,.0028f,.0028f),8);
            }
            Rod(Steel,centre-r*V(.024f,0,0),centre+r*V(.024f,0,0),.004f,12);
            int strip=vertices.Count;
            Grid(PilotStrap,1,8,(u,v)=>centre+r*V((u-.5f)*.039f,(v-.5f)*.023f,.0048f-.010f*(2*v-1)*(2*v-1)));
            CutCloth(strip,centre,r,.044f,1);
            if(latch){
                for(int j=-1;j<=1;j+=2)
                    Box(Chrome,centre+r*V(j*.011f,-.026f,0),V(.007f,.021f,.004f),r);
                Box(Chrome,centre+r*V(0,-.036f,0),V(.029f,.005f,.004f),r);
            }
        }
        Vector3 StandOff(System.Func<float,float,Vector3> strap,Quaternion basis,float height,float half)
        {
            Vector3 pos=strap(.5f,height),normal=basis*Vector3.forward;
            float extra=0;
            for(int a=0;a<=8;a++)for(int b=-4;b<=4;b++){
                var surface=strap(a/8f,Mathf.Clamp01(height+half*b/4));
                extra=Mathf.Max(extra,Vector3.Dot(normal,surface-pos));
            }
            return pos+normal*(extra+.0041f);
        }
        Slider(StandOff(Shoulder,q,.57f,.062f),q,false);
        Slider(StandOff(Shoulder,q,.02f,.062f),q,true);
        var rot=pan.frame;
        Vector3 Lap(float u,float v)
        {
            float x=side*(.49f+.44f*v)+.044f*(u-.5f)/pan.w;
            return pan.Point(x,-.235f+.85f*v,.007f+.008f*Mathf.Sin(v*3.14f));
        }
        Ribbon(Lap,rot);
        var buckle=StandOff(Lap,rot,.035f,.10f);
        if(side>0)Slider(buckle,rot,true);
        else{
            var n=rot*Vector3.forward;
            Rod(Guard,buckle-n*.005f,buckle+n*.013f,.036f,24);
            Rod(Steel,buckle+n*.013f,buckle+n*.015f,.032f,24);
            Rod(Bakelite,buckle+n*.015f,buckle+n*.02f,.028f,20);
            Box(0xbd4937,buckle+n*.023f,V(.045f,.013f,.009f),rot*Quaternion.Euler(0,0,-22));
            for(int j=0;j<5;j++){
                var r=rot*Quaternion.Euler(0,0,j*72);
                Box(Bakelite,buckle+r*V(0,.035f,.003f),V(.019f,.009f,.009f),r);
            }
        }
    }
}
