using UnityEngine;

internal sealed partial class Jet
{
    const int FiveBolster=0x1353542, FiveTrimIvory=0xdbd8d0;
    void FiveSeat(float x,float z,float w,bool first)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float dx,float y,float d)=>V(x,.328f,z-.224f)+q*V(dx,y-.328f,d);
        int cloth=first?0x414c60:0x39384a;
        Upholstery(cloth,V(x,-.058f,z),Quaternion.Euler(-90,0,0),w,.46f,.103f,.056f,.009f);
        Upholstery(cloth,P(0,.26f,0),q,w,.669f,.098f,.062f,.006f,.046f);
        // Tailored cloth inset with two raised side rolls and a lumbar crown.
        Vector3 Pad(float u,float v){
            float a=u*2-1;
            float d=.053f+(.021f+.014f*Mathf.Exp(-40*(v-.33f)*(v-.33f)))*(1-a*a)*Mathf.Sin(v*Mathf.PI);
            return P(a*w*.337f,.013f+.503f*v,d);
        }
        Grid(first?0x465769:0x404255,8,9,Pad);
        for(int j=-1;j<=1;j+=2){
            Upholstery(FiveBolster,P(j*w*.395f,.271f,.048f),q,w*.185f,.548f,.096f,.033f,.004f,.081f);
            Grid(0x848394,1,9,(u,v)=>Pad((j>0?.964f:.032f)+u*.004f,v)+q*V(0,0,.001f));
            if(first)Upholstery(cloth,P(j*.216f,.563f,.091f),q*Quaternion.Euler(0,-j*23,0),.101f,.201f,.094f,.037f,.004f);
        }
        Upholstery(cloth,P(0,.606f,.006f),q,w*.974f,.212f,.158f,.059f,.007f,.043f);
        // A stitched, dark fabric crown protector folds over the head pad.
        Vector3 Cover(float u,float v){
            float a=Mathf.Clamp01((v-.25f)*2)*Mathf.PI;
            float t=2*u-1;
            float h=.65f+.068f*Mathf.Sin(a)-.43f*Mathf.Max(0,Mathf.Abs(v-.5f)-.25f);
            float d=.006f+.087f*Mathf.Cos(a)+.0015f*Mathf.Sin(8*t+x*3+z)*Mathf.Abs(Mathf.Cos(a));
            return P(t*w*.287f,h,d);
        }
        Grid(first?0x787981:0x2b2b34,8,14,Cover);
        Grid(0x74717c,8,1,(u,v)=>Cover(u,.964f+.009f*v)-q*V(0,0,.0015f));
        Upholstery(FiveTrimIvory,P(0,.266f,-.045f),q,w*.94f,.525f,.029f,.035f,0);
        // Ribbed webbing pouch with a green-edged emergency card. The
        // pocket lip remains below the table spindle at every deployment.
        Upholstery(0x242837,P(0,.043f,-.074f),q,w*.87f,.173f,.051f,.027f,0);
        Box(0x218d80,P(0,.132f,-.093f),V(.252f,.063f,.01f),q);
        Box(0xf2f1e6,P(0,.147f,-.1f),V(.232f,.013f,.005f),q);
        for(int k=-1;k<=1;k++)Box(0x9f3b43,P(.093f*k,.147f,-.103f),V(.014f,.009f,.002f),q);
        Grid(0x363a48,8,2,(u,v)=>P((u-.5f)*w*.86f,.119f-.026f*v,-.101f-.009f*Mathf.Sin(Mathf.PI*u)));
        for(int k=-4;k<=4;k++)Box(0x464961,P(w*.086f*k,.034f,-.101f),V(.003f,.122f,.003f),q);
    }

    void FiveBinTrim(int s,float z,float length,System.Func<float,float,Vector3> surface)
    {
        // A narrow brushed rail with a recessed finger channel and end stops.
        var p=surface(.75f,.5f);
        Box(0x948e83,p-V(s*.012f,0,0),V(.023f,.028f,length-.022f));
        Box(0xeee8d9,p-V(s*.023f,.009f,0),V(.01f,.009f,length-.031f));
        for(int j=-1;j<=1;j+=2)
            Box(0x655f57,p+V(-s*.021f,0,j*(length*.5f-.04f)),V(.012f,.028f,.032f));
    }

    void FivePsu(int side,int row)
    {
        // Classic rectangular PSU: a transverse row of alternating
        // swivelling lamps and gaspers beside the perforated speaker grille.
        int count=FiveSeats.Columns(row);
        float z=FiveSeats.Row(row);
        Vector3 P(float x,float y,float d)=>V(x*side,y,z+d);
        Box(0x908e86,P(1.087f,1.016f,0),V(.589f,.026f,.448f));
        Box(FiveTrimIvory,P(1.087f,1.001f,0),V(.579f,.013f,.439f));
        Box(0x302f34,P(1.087f,.99f,.092f),V(count*.155f+.062f,.019f,.147f));
        for(int n=0;n<2*count;n++){
            float x=1.087f+(n-count+.5f)*.077f;
            var p=P(x,.981f,.091f);
            Rod(Dark,p,p-V(0,.008f,0),.034f,12);
            bool lamp=n%2==0;
            Rod(lamp?Reading:0x635f5c,p-V(0,.007f,0),p-V(0,.014f,0),.024f,10);
            if(!lamp)Rod(Rubber,p-V(0,.013f,0),p-V(.005f*side,.02f,0),.012f,8);
            Box(lamp?ClIvory:Al,P(x,.978f,.147f),V(.019f,.005f,.009f));
        }
        for(int j=-1;j<=1;j+=2)Box(0xffab40,P(1.087f+.143f*j,.979f,.034f),V(.043f,.004f,.009f));
        for(int k=-6;k<=6;k++){
            float width=.153f-.053f*Mathf.Pow(k/6f,4);
            Box(0x65635f,P(1.087f,.993f,-.095f+k*.011f),V(width,.004f,.006f));
        }
        var label=P(.723f,1.10f,.136f);
        Box(ClWalnut,label,V(.013f,.046f,.105f));
        Legend((row+1).ToString(),label-V(.008f*side,0,0),.024f,Letter,0,side*90);
    }

    void FiveService(float exit=FiveSeats.Exit,float aisle=FiveSeats.ExitAisle,float rear=FiveSeats.RearPartition)
    {
        // Both pairs of attendants are on the port side. Their stowed pans
        // end before the passenger door openings and face the entry aisles.
        foreach(float z in new[]{16.674f,rear}){
            Box(FiveTrimIvory,V(-.866f,.222f,z+.021f),V(.982f,1.401f,.046f));
            for(int n=0;n<2;n++){
                float x=-.635f-.457f*n;
                CeoJumpseat(x,z);
            }
        }
        ExitSign(-1,rear);
        for(int s=-1;s<=1;s+=2){
            // Compact port emergency stowage opposite a two-door coat closet.
            float x=.951f*s;
            Box(FiveTrimIvory,V(x,.207f,15.355f),V(1.111f,1.374f,.37f));
            Box(FiveTrimIvory,V(.761f*s,1.143f,15.355f),V(.731f,.499f,.37f));
            Box(Marker,V(.391f*s,.465f,15.355f),V(.012f,1.837f,.341f));
            for(int j=-1;j<=1;j+=2){
                float c=15.355f+j*.082f;
                Box(0xece7df,V(.378f*s,.465f,c),V(.017f,1.816f,.157f));
                Box(Al,V(.362f*s,.479f,c-j*.047f),V(.017f,.175f,.036f));
            }
            Box(0x4a5060,V(s*.771f,.925f,15.157f),V(.617f,.107f,.029f));
            Legend(s>0?"COATS":"STOWAGE",V(s*.771f,.925f,15.139f),.04f,ClIvory);
            Box(0xba974b,V(x,.497f,15.165f),V(1.102f,.029f,.009f));
            // Mark the dogleg behind the short bank without adding false
            // window-seat pedestals or a tray at either end of the passage.
            Box(0xc6c6a5,V(.861f*s,-.474f,aisle),V(1.179f,.005f,.013f));
            Box(0xc6c6a5,V(1.452f*s,-.474f,(exit+aisle)*.5f),V(.013f,.005f,exit-aisle));
            Box(0xc6c6a5,V(1.537f*s,-.474f,exit),V(.183f,.005f,.013f));
        }
    }
}
