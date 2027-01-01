using UnityEngine;

internal sealed partial class Jet
{
    // Palm section from the lower socket to the thumb shelf. Inboard is
    // mirrored for the right seat. Each row is height, offset, rake and radii.
    static readonly float[,] GripProfile={
        { .026f,0,0,.030f,.033f },
        { .062f,.001f,.001f,.031f,.035f },
        { .079f,.001f,.002f,.035f,.038f },
        { .101f,.001f,.003f,.033f,.037f },
        { .126f,.002f,.004f,.030f,.034f },
        { .159f,.004f,.006f,.028f,.033f },
        { .181f,.006f,.008f,.029f,.035f },
        { .197f,.009f,.012f,.034f,.038f },
        { .215f,.019f,.017f,.046f,.044f },
        { .233f,.023f,.019f,.053f,.046f },
        { .249f,.021f,.019f,.050f,.043f },
        { .265f,.014f,.017f,.041f,.037f },
        { .277f,.008f,.016f,.032f,.031f },
        { .285f,.006f,.015f,.024f,.023f },
        { .290f,.006f,.015f,.014f,.014f },
        { .292f,.006f,.015f,.001f,.001f }
    };
    static float Palm(float t,int column)
    {
        int last=GripProfile.GetLength(0)-1;
        t*=last;
        int k=Mathf.Min(last-1,(int)t);
        t-=k;
        float a=GripProfile[Mathf.Max(0,k-1),column],b=GripProfile[k,column],
              c=GripProfile[k+1,column],d=GripProfile[Mathf.Min(last,k+2),column];
        return b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
    }

    void StickSocket(Vector3 p,int side,bool wide)
    {
        int tint=wide?0x445366:0x566578;
        for(int k=0;k<5;k++){
            var a=p+V(0,.013f*k,0);
            var size=V(.251f-.032f*k,.019f,.219f-.029f*k);
            CastPanel(0x232930,a+Vector3.down*.004f,size,Quaternion.identity,.009f);
            CastPanel(tint,a,size,Quaternion.identity,.009f);
        }
        var pad=p+Vector3.up*.064f;
        CastPanel(0x131619,pad,V(.118f,.009f,.101f),Quaternion.identity,.004f);
        Rod(0x32363b,pad,pad+Vector3.up*.010f,.044f,36);
        Rod(Seal388,pad+Vector3.up*.010f,pad+Vector3.up*.012f,.039f,36);
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            var bolt=pad+V(.050f*i,.005f,.041f*j);
            Rod(Steel,bolt,bolt+Vector3.up*.0018f,.0044f,12);
            Box(Seal388,bolt+Vector3.up*.002f,V(.005f,.0005f,.001f),Quaternion.Euler(0,i*j*36,0));
        }
        Legend(side<0?"L":"R",pad+V(-side*.051f,.005f,0),.007f,0xa2a299,90);
    }

    void AirbusHandgrip(Transform stick,Vector3 p,int side)
    {
        int inboard=-side;
        Ball(0x24272b,p+V(0,.052f,0),V(.036f,.032f,.037f),24);
        Grid(HornEnamel737,48,60,(u,v)=>{
            float alpha=u*Tau,h=Palm(v,0),c=Mathf.Cos(alpha);
            float flutes=h>.104f&&h<.202f?.0016f*Mathf.Sin((h-.104f)*Tau/.0327f)*Mathf.Max(0,c):0;
            return p+V(inboard*Palm(v,1)+Mathf.Sin(alpha)*Palm(v,3),h,
                Palm(v,2)+(Palm(v,4)+flutes)*c);
        });
        var plate=p+V(inboard*.006f,.292f,.015f);
        Rod(HornEnamel737,plate-Vector3.up*.001f,plate,.0021f,16);
        // Raised switch surround with a ribbed rocker. The forward trigger
        // remains a mechanical detail until a microphone source is available.
        var top=p+V(inboard*.008f,.265f,.000f);
        var normal=V(-inboard*.16f,.78f,-.59f).normalized;
        var q=Quaternion.FromToRotation(Vector3.up,normal);
        Rod(0x0c0d0e,top,top+normal*.020f,.026f,36);
        Rod(0x343639,top+normal*.020f,top+normal*.022f,.024f,36);
        CastPanel(0x8e918b,top+normal*.026f,V(.028f,.012f,.031f),q,.005f);
        for(int i=-3;i<=3;i++)
            Box(0x505452,top+q*V(0,.032f,i*.0036f),V(.022f,.0012f,.0014f),q);
        var trigger=p+V(.006f*inboard,.198f,.05f);
        CastPanel(Seal388,trigger,V(.031f,.050f,.015f),Quaternion.Euler(22,0,0),.006f);
        CastPanel(0x535553,trigger+V(0,-.004f,.006f),V(.019f,.039f,.013f),Quaternion.Euler(23,0,0),.005f);
        var fastener=p+V(inboard*.039f,.226f,-.022f);
        Rod(Steel,fastener,fastener+Vector3.back*.004f,.0035f,14);
        Box(Seal388,fastener+Vector3.back*.0042f,V(.005f,.00085f,.0004f));
        FlightGrip(stick,p+V(inboard*.007f,.166f,.010f),V(.070f,.106f,.071f),side);
        var thumb=p+V(.064f*inboard,.244f,.001f);
        var face=V(inboard*.78f,.52f,-.45f).normalized;
        Ball(HornEnamel737,thumb,V(.025f,.020f,.025f),26);
        RedPlunger(stick,thumb+face*.019f,face,.0124f,Command.Disconnect,"Sidestick autopilot disconnect",0);
    }
}
