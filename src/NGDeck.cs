using UnityEngine;

// Early 737-700 with separate standby instruments and a later ISFD-equipped NG.
// All display positions use the same deck datum for bezels and atlas quads.
internal sealed partial class Jet
{
    const float NGOut=.672f,NGIn=.387f,NGRow=.191f,NGFace=18.091f;
    const float NGStandbyX=-.191f,NGGearX=.192f,NGTilt=50f;
    string NgModel=>er?"737-900ER":six?"737-600":seven?"737-700":"737-800";
    string NgPowerplant=>er?"CFM56-7B27":six?"CFM56-7B22":seven?"CFM56-7B24":"CFM56-7B26";
    static Vector3 NGGearAxis=>V(NGGearX,.187f,18.072f);
    static Vector3 NGLower(float x,float y,float d)=>
        V(0,.006f,17.994f)+Quaternion.Euler(NGTilt,0,0)*V(x,y,-d);
    static Vector3 NGGearLight(int i)=>V(NGGearX+i*.029f,i==0?.37f:.346f,18.087f);

    void NGMainPanel()
    {
        for(int i=-2;i<=2;i++){
            float x=i==0?0:Mathf.Sign(i)*(Mathf.Abs(i)==2?NGOut:NGIn);
            var unit=V(x,NGRow,NGFace);
            Box(Slate,unit+V(0,0,.039f),V(.275f,.272f,.055f));
            Box(Plate,unit+V(0,0,.016f),V(.268f,.263f,.016f));
            Box(Guard,unit+V(0,0,.006f),V(.25f,.242f,.009f));
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                Fastener(unit+V(.128f*a,.124f*b,.0077f),.0037f);
            // Finger catches in the lower bezel of the Collins DU.
            for(int a=-1;a<=1;a+=2)
                Box(Trim,unit+V(.077f*a,-.126f,.006f),V(.029f,.004f,.006f));
        }
        for(int s=-1;s<=1;s+=2){
            Box(Plate,V(.524f*s,.045f,18.129f),V(.563f,.017f,.051f));
            var selector=V(.559f*s,.362f,18.122f);
            Box(Plate,selector,V(.197f,.074f,.038f));
            if(six)SixSelectors(s,selector);
            else for(int j=-1;j<=1;j+=2){
                float x=selector.x+.049f*j*s;
                Dial(x,.355f,18.102f,.015f);
                Legend(j>0?"MAIN PANEL":"LOWER DU",V(x,.389f,18.102f),.0064f);
                Legend("NORM",V(x,.379f,18.102f),.0054f);
                for(int k=-2;k<=2;k++){
                    float a=.64f*k;
                    Box(Letter,V(x+.024f*Mathf.Sin(a),.355f+.024f*Mathf.Cos(a),18.101f),
                        V(.0017f,.004f,.001f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
                }
            }
            var id=V(.732f*s,.358f,18.119f);
            Box(Trim,id,V(.109f,.05f,.028f));
            Box(Knob,id-V(0,0,.014f),V(.094f,.038f,.003f));
            Legend(NgModel,id+V(0,.007f,-.016f),.011f,Guard);
            Legend(NgPowerplant,id+V(0,-.008f,-.016f),.007f,Guard);
            // AP, autothrottle and FMC annunciator lenses above each ND.
            for(int j=0;j<3;j++){
                var p=V(s*(.313f+.042f*j),.371f,18.119f);
                Box(Plate,p,V(.041f,.047f,.031f));
                Box(Guard,p-V(0,0,.018f),V(.034f,.029f,.009f));
                Legend(j==0?"A/P":j==1?"A/T":"FMC",p-V(0,0,.023f),.007f,Trim);
            }
            Box(Guard,V(.356f*s,.337f,18.117f),V(.127f,.016f,.03f));
            Legend(s<0?"SPEED BRAKE ARMED":"SPEED BRAKE EXT",V(.356f*s,.337f,18.101f),.0057f,Trim);
        }

        if(er||six){ErStandby();NgMfdPanel();}
        else if(plainNg)SevenStandby();
        else LateStandby();

        // Three gear lamps and a gated wheel handle, right of the upper DU.
        Box(Plate,V(NGGearX,.231f,18.126f),V(.105f,.334f,.058f));
        for(int i=-1;i<=1;i++){
            var p=NGGearLight(i);
            Box(Bakelite,p+V(0,0,.01f),V(.028f,.022f,.018f));
        }
        Legend("LANDING GEAR",V(NGGearX,.324f,18.095f),.0064f);
        Box(Guard,V(NGGearX,.187f,18.092f),V(.03f,.153f,.019f));
        for(int j=-1;j<=1;j++){
            float y=.187f+.055f*j;
            Legend(j<0?"DN":j==0?"OFF":"UP",V(NGGearX+.032f,y,18.094f),.007f);
            Box(Trim,V(NGGearX-.022f,y,18.093f),V(.01f,.003f,.007f));
        }
        Dial(NGGearX,.089f,18.094f,.009f,Dark);
        Legend("OVRD",V(NGGearX+.029f,.089f,18.094f),.0054f);
    }

    void LateStandby()
    {
        Box(Slate,V(NGStandbyX,.199f,18.126f),V(.104f,.279f,.062f));
        Box(Guard,V(NGStandbyX,.254f,18.091f),V(.099f,.105f,.017f));
        Legend("STANDBY",V(NGStandbyX,.325f,18.093f),.0075f);
        for(int i=-1;i<=1;i+=2)
            Dial(NGStandbyX+.034f*i,.212f,18.081f,.0065f,Trim);
        var compass=V(NGStandbyX,.132f,18.091f);
        Rod(Trim,compass+V(0,0,.011f),compass,.05f,20);
        Rod(Guard,compass,compass-V(0,0,.006f),.046f,24);
        Legend("HDG",compass-V(0,.056f,.006f),.0063f);

        // Central P2 engine / system selection panel.
        Box(Plate,V(0,.366f,18.125f),V(.269f,.076f,.041f));
        for(int j=-1;j<=1;j++){
            float x=-.045f+j*.051f;
            Dial(x,.36f,18.104f,.011f);
            Legend(j<0?"N1 SET":j==0?"SPD REF":"FUEL FLOW",V(x,.392f,18.103f),.0059f);
        }
        for(int i=0;i<2;i++){
            var p=V(.058f+.039f*i,.355f,18.099f);
            Box(Guard,p,V(.034f,.029f,.014f));
            Legend(i==0?"ENG":"SYS",p-V(0,0,.008f),.0064f);
        }
        Legend("MFD",V(.078f,.388f,18.103f),.0066f);

    }

    static Vector3 SevenRound(int i)=>V(NGStandbyX,.303f-.099f*i,18.078f);
    static Vector3 SevenMfd(int i)=>V(-.048f+.033f*i,.345f,18.087f);
    static Vector3 SevenFlap=>V(.091f,.362f,18.081f);
    void RoundMask(Vector3 center,float radius)
    {
        // A narrow fascia hides the rectangular corners of the atlas quad.
        Grid(Guard,40,1,(u,v)=>{
            float x=Mathf.Sin(Tau*u),y=Mathf.Cos(Tau*u);
            float r=Mathf.Lerp(radius*.96f,(radius+.0008f)/Mathf.Max(Mathf.Abs(x),Mathf.Abs(y)),v);
            return center+V(x*r,y*r,-.0004f);
        },true);
    }
    void SevenStandby()
    {
        // Above the three individual cases sits a separate yaw-damper indicator.
        Box(Slate,V(NGStandbyX,.231f,18.128f),V(.104f,.349f,.056f));
        var yaw=V(NGStandbyX-.023f,.378f,18.094f);
        Rod(Chrome,yaw,yaw-V(0,0,.005f),.019f,20);
        Rod(Bakelite,yaw-V(0,0,.005f),yaw-V(0,0,.008f),.016f,20);
        Box(Knob,yaw-V(0,0,.009f),V(.002f,.022f,.001f));
        Legend("YAW DAMPER",yaw+V(.045f,0,-.002f),.0053f);
        for(int i=0;i<3;i++){
            var p=SevenRound(i);
            Box(Plate,p+V(0,0,.019f),V(.098f,.096f,.023f));
            Rod(Trim,p+V(0,0,.008f),p+V(0,0,.004f),.045f,32);
            Rod(Guard,p+V(0,0,.004f),p+V(0,0,.0006f),.043f,32);
            RoundMask(p,i==0?.0385f:.039f);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                Fastener(p+V(.041f*a,.04f*b,.007f),.0034f);
            var peg=p+V(i==0?.035f:-.035f,-.031f,.005f);
            Rod(Guard,peg,peg-V(0,0,.009f),.008f,12);
            Rod(i==2?Trim:Knob,peg-V(0,0,.009f),peg-V(0,0,.018f),.006f,12);
        }
        NgMfdPanel();
    }

    void NgMfdPanel()
    {
        Box(Plate,V(0,.365f,18.124f),V(.27f,.078f,.04f));
        for(int i=0;i<2;i++){
            float x=-.103f+.071f*i;
            Legend(i==0?"N1 SET":"SPD REF",V(x,.394f,18.103f),.0062f);
            Dial(x,.371f,18.103f,.0095f);
            for(int k=-2;k<=2;k++){
                float a=k*.67f;
                Box(Letter,V(x+.016f*Mathf.Sin(a),.371f+.016f*Mathf.Cos(a),18.102f),
                    V(.0014f,.003f,.001f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
            }
            var key=SevenMfd(i);
            Box(Trim,key+V(0,0,.012f),V(.031f,.026f,.011f));
            Box(Guard,key+V(0,0,.003f),V(.028f,.023f,.008f));
            Legend(i==0?"ENG":"SYS",key-V(0,.002f,.0015f),.0067f);
            Hot(i==0?Command.NgEng:Command.NgSys,i==0?"Lower DU | engines":"Lower DU | flight controls",
                key,V(.031f,.024f,.013f));
        }
        Legend("FUEL FLOW",V(-.101f,.346f,18.103f),.0056f);
        var stem=V(-.101f,.334f,18.104f);
        Rod(Chrome,stem,stem-V(0,0,.015f),.004f,10);
        Legend("AUTO BRAKE",V(.027f,.392f,18.103f),.0055f);
        Dial(.027f,.358f,18.103f,.012f,Trim);
        Legend("RTO OFF 1 2 3",V(.025f,.38f,18.102f),.004f);
        Box(Guard,V(.028f,.337f,18.099f),V(.048f,.013f,.009f));
        Legend("DISARM",V(.028f,.337f,18.094f),.0055f,Trim);
        Rod(Trim,SevenFlap+V(0,0,.024f),SevenFlap+V(0,0,.006f),.037f,28);
        Rod(Guard,SevenFlap+V(0,0,.006f),SevenFlap+V(0,0,.0005f),.035f,28);
        RoundMask(SevenFlap,.031f);
    }

    void NGLowerDisplay()
    {
        // The aft pedestal ends before the lower DU. Continuing the MAX
        // console top through this station would conceal the lower image.
        Box(0x343942,V(0,-.195f,17.383f),V(.416f,.57f,.864f));
        Box(Slate,V(0,.061f,17.518f),V(.433f,.105f,.58f));
        Box(Plate,V(0,-.326f,17.997f),V(.407f,.294f,.366f));
        var q=Quaternion.Euler(NGTilt,0,0);
        if(plainNg){
            // The early three-gauge stack extends below the ISFD panel.
            // Step the bracket shoulders down to clear the bottom of the RMI.
            Box(Slate,NGLower(0,0,0),V(.282f,.23f,.057f),q);
            for(int s=-1;s<=1;s+=2)
                Box(Slate,NGLower(.164f*s,-.028f,0),V(.046f,.174f,.057f),q);
        }else Box(Slate,NGLower(0,0,0),V(.374f,.23f,.057f),q);
        Box(Plate,NGLower(0,0,.03f),V(.244f,.221f,.012f),q);
        Box(Guard,NGLower(0,0,.037f),V(.223f,.205f,.009f),q);
        for(int s=-1;s<=1;s+=2){
            for(int k=-1;k<=1;k+=2)
                Fastener(NGLower(s*.114f,k*.103f,.0365f),.004f,NGTilt);
            var p=NGLower(.165f*s,-.075f,.029f);
            Rod(Guard,p,NGLower(.165f*s,-.075f,.038f),.013f,10);
            Rod(Trim,NGLower(.165f*s,-.075f,.038f),NGLower(.165f*s,-.075f,.05f),.009f,10);
            Legend(s<0?"LOWER":"BRT",NGLower(.165f*s,-.05f,.03f),.006f,Letter,NGTilt);
        }
    }
}
