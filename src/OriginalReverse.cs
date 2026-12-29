using UnityEngine;

internal sealed partial class Jet
{
    // 737-200 Advanced target reverser. The fixed assembly is clocked 35
    // degrees so the upper flow goes inboard. The deployed targets stand
    // about 30 degrees off vertical (FAA C-FPWC, Thrust Reverser Design).
    // Pin stations are a four-bar fit to the stowed/deployed photographs.
    const float OriginalPipeY=-1.98f,OriginalPivotZ=4.17f;
    const float OriginalDoorR=.432f,OriginalForwardR=.494f,OriginalDoorLength=.516f;
    struct OriginalDoor
    {
        internal Transform bucket,driver,follower;
        internal int sign;
    }
    OriginalDoor[] originalDoors;
    float originalLastStroke=-1;
    // The linkage plane uses (aft-to-forward, away from the jet axis).
    static readonly Vector2 OriginalA=new Vector2(.046f,.164f),OriginalB=new Vector2(.444f,.180f);
    static readonly Vector2 OriginalDrive=new Vector2(-.36751996f,.016f),OriginalFollow=new Vector2(-.16446309f,.037f);
    static Vector2 OriginalTurn(Vector2 p,float angle)
    {
        float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
        return new Vector2(c*p.x-s*p.y,s*p.x+c*p.y);
    }
    static float OriginalAngle(Vector2 p)=>Mathf.Atan2(p.y,p.x);
    static Vector3 OriginalPin(Vector2 p,int f)=>V(0,f*p.y,p.x);

    void OriginalBuckets(float extension)
    {
        if(originalDoors==null)return;
        float u=Mathf.Clamp01(extension);
        if(u==originalLastStroke)return;
        originalLastStroke=u;
        // Rotate the drive link, then intersect the coupler and follower
        // circles. No independent lerps of bucket angle and translation.
        Vector2 a=OriginalDrive+OriginalTurn(OriginalA-OriginalDrive,u*2.5474821f);
        Vector2 arm=OriginalB-OriginalA,reach=OriginalB-OriginalFollow;
        Vector2 delta=OriginalFollow-a;
        float span=delta.magnitude;
        float along=(arm.sqrMagnitude-reach.sqrMagnitude+span*span)/(2*span);
        float cross=Mathf.Sqrt(Mathf.Max(0,arm.sqrMagnitude-along*along));
        Vector2 link=(delta*along+new Vector2(-delta.y,delta.x)*cross)/span;
        float rotation=OriginalAngle(link)-OriginalAngle(arm);
        Vector2 translate=a-OriginalTurn(OriginalA,rotation);
        float drive=OriginalAngle(a-OriginalDrive),follow=OriginalAngle(a+link-OriginalFollow);
        foreach(var door in originalDoors){
            if(!door.bucket)continue;
            float k=-door.sign*Mathf.Rad2Deg;
            door.bucket.localRotation=Quaternion.AngleAxis(k*rotation,Vector3.right);
            door.bucket.localPosition=OriginalPin(translate,door.sign);
            door.driver.localRotation=Quaternion.AngleAxis(k*drive,Vector3.right);
            door.follower.localRotation=Quaternion.AngleAxis(k*follow,Vector3.right);
        }
    }

    static Vector3 OriginalTarget(int f,float u,float v,float inset)
    {
        float a=u*Mathf.PI,sn=Mathf.Sin(a);
        float r=Mathf.Lerp(OriginalDoorR,OriginalForwardR,v)-inset;
        // The scarf is cut at tan(30 degrees). Both lips come together
        // across the full nozzle diameter without crossing at full travel.
        float z=Mathf.Lerp(-.57735027f*(OriginalDoorR-inset)*sn,OriginalDoorLength,v);
        return V(r*Mathf.Cos(a),f*(.005f+r*sn),z);
    }

    void OriginalReverser(int s,Transform parent,Vector3 origin)
    {
        if(originalDoors==null)originalDoors=new OriginalDoor[4];
        // All rail and hinge coordinates below are already frame-local.
        var frame=Begin("JT8D reverser frame",parent,Vector3.zero);
        frame.localPosition=V(4.83f*s,OriginalPipeY,OriginalPivotZ)-origin;
        frame.localRotation=Quaternion.AngleAxis(35*s,Vector3.forward);
        for(int j=-1;j<=1;j+=2){
            // Fixed side beams, primer-coated webs and removable end covers.
            var start=V(.513f*j,0,.548f);
            var end=V(.513f*j,0,-.422f);
            Grid(Al,18,12,(u,v)=>{
                float w=1-.86f*v*v*v;
                return Vector3.Lerp(start,end,v)+V(.014f*Mathf.Cos(Tau*u)*w,.072f*Mathf.Sin(Tau*u)*w,0);
            },true);
            Box(0x847c4c,V(.509f*j,0,.107f),V(.025f,.107f,.792f));
            foreach(int f in new[]{-1,1}){
                var a=OriginalPin(OriginalDrive,f);var b=OriginalPin(OriginalFollow,f);
                Rod(Steel,a+V(.500f*j,0,0),a+V(.540f*j,0,0),.013f,10);
                Rod(Steel,b+V(.500f*j,0,0),b+V(.570f*j,0,0),.019f,10);
            }
            for(int i=0;i<7;i++){
                var p=V(.527f*j,0,-.245f+.112f*i);
                Rod(Guard,p,p+V(j*.004f,0,0),.021f,12);
            }
        }
        for(int f=-1;f<=1;f+=2){
            var bucket=Begin(f>0?"JT8D upper bucket":"JT8D lower bucket",frame,Vector3.zero);
            Vector3 Door(float u,float v,float d)=>OriginalTarget(f,u,v,d);
            Grid(Al,48,12,(u,v)=>Door(u,v,0),f<0);
            Grid(0x695c50,48,10,(u,v)=>Door(u,v,.021f),f>0);
            Grid(Steel,48,1,(u,v)=>Door(u,0,v*.021f),f>0);
            Grid(InletMetal,48,1,(u,v)=>Door(u,1,v*.021f),f<0);
            foreach(float end in new[]{0f,1f})
                Grid(Steel,12,1,(u,v)=>Door(end,u,v*.021f),end==0?f<0:f>0);
            // Circumferential seams and paired rows of flush fasteners.
            foreach(float v in new[]{.095f,.50f,.918f}){
                Grid(Steel,48,1,(u,w)=>Door(u,v+.006f*w,-.0015f),f<0);
                for(int j=0;j<14;j++){
                    float t=(j+.5f)/14;
                    Rod(Pin,Door(t,v+.022f,0),Door(t,v+.022f,-.0024f),.004f,6);
                }
            }
            void Clevis(Vector2 pin,float rail)
            {
                var p=OriginalPin(pin,f);
                for(int j=-1;j<=1;j+=2){
                    Rod(Steel,p+V(.374f*j,0,0),p+V(rail*j,0,0),.018f,12);
                    Rod(Al,p+V((rail-.013f)*j,0,0),p+V((rail+.013f)*j,0,0),.028f,12);
                }
            }
            Transform Arm(bool first,Vector2 pin,Vector2 anchor,float rail)
            {
                float len=(pin-anchor).magnitude;
                var fixedPin=OriginalPin(anchor,f);
                var link=Begin(first?"JT8D drive arm":"JT8D follower arm",frame,fixedPin);
                for(int j=-1;j<=1;j+=2){
                    var a=fixedPin+V(rail*j,0,0);
                    var b=a+Vector3.forward*len;
                    Box(Steel,(a+b)*.5f,V(.018f,.028f,len));
                    Box(0x807c52,(a+b)*.5f,V(.021f,.014f,len-.044f));
                    Rod(Al,a-V(.013f,0,0),a+V(.013f,0,0),.015f,12);
                    Rod(Pin,b-V(.016f,0,0),b+V(.016f,0,0),.012f,8);
                }
                return link;
            }
            int index=(s<0?0:2)+(f<0?0:1);
            Clevis(OriginalA,.542f);
            Clevis(OriginalB,.573f);
            var drive=Arm(true,OriginalA,OriginalDrive,.542f);
            var follower=Arm(false,OriginalB,OriginalFollow,.573f);
            originalDoors[index]=new OriginalDoor{bucket=bucket,driver=drive,follower=follower,sign=f};
        }
        originalLastStroke=-1;
        OriginalBuckets(0);
    }
}
