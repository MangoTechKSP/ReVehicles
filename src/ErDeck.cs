using UnityEngine;
using UnityEngine.Rendering;

// 737-900ER. Keep the ISFD on the P2 vertical rail and seal the unused
// lower cutout, as on N904DN and N926DZ. No separate standby RMI is fitted.
internal sealed partial class Jet
{
    static Vector3 ErIsfd=>V(NGStandbyX,.246f,18.071f);
    static Vector3 ErSkidLamp=>V(NGStandbyX,.37f,18.087f);
    int erCheckMask,erShadeMask;
    Transform leftErShade,rightErShade;
    float leftShadeTravel,rightShadeTravel;

    void ErStandby()
    {
        Box(Slate,V(NGStandbyX,.231f,18.127f),V(.104f,.346f,.059f));
        var p=ErIsfd;
        CastPanel(Plate,p+V(0,0,.017f),V(.103f,.115f,.029f),Quaternion.identity,.008f);
        CastPanel(Guard,p+V(0,0,.0028f),V(.082f,.088f,.004f),Quaternion.identity,.0018f);
        for(int s=-1;s<=1;s+=2){
            for(int j=-1;j<=1;j+=2)
                Fastener(p+V(.044f*s,.05f*j,.002f),.0027f);
            for(int n=0;n<3;n++){
                var k=p+V(.045f*s,.0235f*(n-1),.0035f);
                Box(Bakelite,k,V(.008f,.016f,.008f));
                Box(Knob,k-V(0,0,.0043f),V(.0047f,.0012f,.0005f));
            }
        }
        var knob=p+V(.031f,-.048f,.002f);
        Rod(Bakelite,knob,knob-V(0,0,.007f),.01f,20);
        Rod(Knob,knob-V(0,0,.007f),knob-V(0,0,.017f),.008f,16);
        Box(Guard,knob+V(0,.003f,-.0174f),V(.0014f,.006f,.0008f));
        Legend("RST   APP",p+V(-.01f,-.05f,.0017f),.005f);
        Legend("ISFD",p+V(0,.05f,.0017f),.0055f);
        if(six){SixCompass();return;}
        var blank=V(NGStandbyX,.122f,18.096f);
        Box(Plate,blank,V(.098f,.12f,.007f));
        Box(Slate,blank-V(0,0,.004f),V(.095f,.117f,.006f));
        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
            Fastener(blank+V(.039f*s,.05f*t,-.0072f),.0035f);
        // A simulation-specific contact annunciator. It reports the controller's
        // contact latch, not a hydraulic or dispatch indication.
        Box(Bakelite,ErSkidLamp+V(0,0,.007f),V(.091f,.03f,.013f));
        Legend("SKID CONTACT",ErSkidLamp+V(0,-.024f,.009f),.0056f,Knob);
        for(int s=-1;s<=1;s+=2){
            // A dedicated folded quick-reference card holder against the sill.
            var holder=V(1.172f*s,.407f,17.642f);
            var q=Quaternion.Euler(0,-12*s,0);
            Box(Plate,holder,V(.175f,.015f,.178f),q);
            Box(0xcfd3c9,holder+V(0,.0088f,0),V(.151f,.004f,.162f),q);
            for(int j=-4;j<=4;j++){
                var line=holder+q*V(0,.0112f,j*.015f);
                Box(j==-3?0x984342:Trim,line,V(.133f,.0004f,.002f),q);
            }
            for(int j=-1;j<=1;j+=2)
                Box(Guard,holder+q*V(.066f*j,.014f,0),V(.006f,.007f,.171f),q);
        }
    }

    void ErChecklist(int i,Vector3 hub)
    {
        // Laminated yoke card, sprung metal clip and yellow reminder tab.
        var p=hub+V(0,.033f,-.062f);
        CastPanel(Bakelite,p,V(.112f,.178f,.012f),Quaternion.identity,.004f);
        Box(0x31363b,p-V(0,0,.0065f),V(.099f,.161f,.002f));
        Rod(Trim,p+V(-.036f,.079f,-.01f),p+V(.036f,.079f,-.01f),.004f,12);
        Box(Guard,p+V(0,.077f,-.011f),V(.057f,.012f,.007f));
        Legend(NgModel,p+V(0,.061f,-.008f),.0083f);
        Legend("BEFORE TAKEOFF",p+V(0,.047f,-.008f),.0054f,Knob);
        string[] item={"DOORS","GEAR","FLAPS","SPLR","ENGINE","BRAKE"};
        string[] check={"CLOSED","DOWN","SET","DOWN","RUN","OFF"};
        for(int k=0;k<item.Length;k++){
            float y=.031f-.016f*k;
            Legend(item[k],p+V(-.023f,y,-.008f),.0059f);
            Legend(check[k],p+V(.021f,y,-.008f),.0059f,Knob);
            Box(Trim,p+V(0,y+.0074f,-.008f),V(.089f,.0008f,.0005f));
        }
        Legend(six?"MANUAL":"CDU CHECK",p+V(0,-.066f,-.008f),.0063f);
        Rod(Plate,p+V(.049f,-.07f,-.009f),p+V(.049f,.057f,-.009f),.0022f,8);
        if(six){
            Hot(i==0?Command.SixCardL:Command.SixCardR,
                i==0?"Captain checklist marker":"F/O checklist marker",
                p-V(0,0,.01f),V(.113f,.172f,.021f),yokes[i]);
            return;
        }
        Rod(0xffc021,p+V(.047f,-.066f,-.008f),p+V(.047f,-.066f,-.018f),.0085f,16);
        Hot(i==0?Command.ErChecklistLeft:Command.ErChecklistRight,
            i==0?"Captain CDU | takeoff check / COM":"F/O CDU | takeoff check / COM",
            p-V(0,0,.01f),V(.113f,.172f,.021f),yokes[i]);
    }

    void ErWindowDetails()
    {
        // Match the number-one pane endpoints in Nose(). Build the inner
        // return and pressure seal separately to retain the stepped section.
        var a=V(0,.947f,18.91f);
        var nose=Skin(1,19.52f,Mathf.PI*.5f);
        var mid=V(0,.923f,18.824f);
        for(int s=-1;s<=1;s+=2){
            var b=V(.91f*s,.992f,18.42f);
            var lower=V(1.125f*s,.55f,18.83f);
            var aft=V(1.238f*s,1.032f,17.92f);
            Vector3 Strip(Vector3 u,Vector3 v,float along,float across,float radius)
            {
                var axis=(v-u).normalized;
                var acrossPane=Vector3.Cross(axis,V(.34f*s,.61f,.75f)).normalized;
                var inner=Vector3.Cross(acrossPane,axis);
                float angle=across*Tau;
                return Vector3.Lerp(u,v,along)-V(.03f*s,.009f,.032f)
                    +radius*(acrossPane*Mathf.Cos(angle)+inner*(.91f*Mathf.Sin(angle)-.43f));
            }
            void Post(Vector3 top,Vector3 bottom,float radius){
                Grid(Slate,18,8,(u,v)=>Strip(top,bottom,v,u,radius),true);
                var d=V(.034f*s,.015f,.046f);
                Rod(Guard,top-d,bottom-d,.0135f,12);
                Rod(Trim,top-d-V(0,.014f,.016f),bottom-d-V(0,.014f,.016f),.004f,8);
            }
            Post(b,lower,.042f);
            Post(a,b,.04f);
            Post(b,aft,.038f);
            Post(aft,V(1.49f*s,.504f,18.11f),.038f);
            var foot=lower-V(.079f*s,.016f,.075f);
            var cap=b-V(.063f*s,.017f,.069f);
            Rod(Plate,foot,cap,.031f,14);
            for(int i=0;i<4;i++){
                var screw=Vector3.Lerp(foot,cap,.084f+i*.275f);
                var dir=V(-.023f*s,-.015f,-.024f);
                Rod(Trim,screw,screw+dir,.006f,10);
                Rod(Guard,screw+dir,screw+dir*1.04f,.0026f,8);
            }
            var line=Vector3.Lerp(a,b,.55f);
            var pivot=ErShadePivot(s);
            Rod(Plate,line-V(.026f*s,.012f,.041f),pivot,.014f,14);
            Rod(Trim,pivot-V(.034f,0,0),pivot+V(.034f,0,0),.016f,16);
        }
        Rod(Plate,a-V(0,.012f,.061f),nose-V(0,.060f,.104f),.041f,16);
        Box(Slate,mid,V(.109f,.092f,.08f),Quaternion.Euler(-38,0,0));
        for(int i=-1;i<=1;i+=2)
            Rod(Chrome,mid+V(.038f*i,0,0),mid+V(.038f*i,0,-.054f),.0045f,10);
        ErVisorMaterial();
        leftErShade=ErShade(-1);
        rightErShade=ErShade(1);
        ErShadeMotion(0);
    }

    // The smoke-tinted plate uses its own alpha blend, never the aircraft
    // windshield or livery material. Jet.Release owns material disposal.
    const int ErShadeGlass=0x124423e;
    void ErVisorMaterial()
    {
        if(mats.ContainsKey(ErShadeGlass))return;
        var shader=Shader.Find("Standard");
        if(!shader)shader=Shader.Find("Sprites/Default");
        if(!shader)return;
        var tint=new Material(shader){name="Smoked sun visor",color=new Color(.097f,.185f,.148f,.54f)};
        if(tint.HasProperty("_Mode")){
            tint.SetFloat("_Mode",3);
            tint.SetInt("_SrcBlend",(int)BlendMode.One);
            tint.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            tint.SetInt("_ZWrite",0);
            tint.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            tint.SetFloat("_Glossiness",.21f);
        }
        tint.renderQueue=3000;
        mats.Add(ErShadeGlass,tint);
    }
    static Vector3 ErShadePivot(int s)=>V(.49f*s,.942f,18.433f);
    Transform ErShade(int s)
    {
        var p=ErShadePivot(s);
        var frame=Begin(s<0?"Captain visor":"First officer visor",cabin,p);
        var q=Quaternion.Euler(0,27*s,0);
        Vector3 P(float x,float y,float z=0)=>p+q*V(x,y,z);
        Rod(Guard,P(-.213f,0),P(.213f,0),.008f,12);
        for(int k=-1;k<=1;k+=2){
            Rod(Trim,P(.165f*k,0),P(.192f*k,0),.011f,12);
            Rod(Plate,P(.208f*k,0),P(.208f*k,-.163f),.003f,8);
            Box(Bakelite,P(k*.112f,-.009f),V(.036f,.023f,.013f),q);
        }
        if(mats.ContainsKey(ErShadeGlass))
            Panel(ErShadeGlass,P(-.208f,0),P(.208f,0),P(.208f,-.163f),P(-.208f,-.163f),true);
        Rod(Plate,P(-.208f,-.163f),P(.208f,-.163f),.0038f,10);
        var handle=P(0,-.162f,-.003f);
        Box(Bakelite,handle,V(.089f,.022f,.019f),q);
        for(int k=-2;k<=2;k++)
            Box(Trim,P(k*.012f,-.162f,-.013f),V(.002f,.013f,.001f),q);
        Hot(s<0?Command.ErVisorLeft:Command.ErVisorRight,s<0?"Captain visor | fold":"F/O visor | fold",
            handle,V(.14f,.051f,.081f),frame);
        return frame;
    }
    internal void ErShadeMotion(float dt)
    {
        if(!leftErShade||!rightErShade)return;
        void Turn(Transform t,int s,ref float amount){
            bool deployed=(erShadeMask&(s<0?1:2))!=0;
            float target=deployed?1:0;
            if(amount==target&&dt>0)return;
            amount=Mathf.MoveTowards(amount,target,Mathf.Max(0,dt)*1.65f);
            float angle=90-90*Mathf.SmoothStep(0,1,amount);
            t.localRotation=Quaternion.AngleAxis(angle,Quaternion.Euler(0,27*s,0)*Vector3.right);
        }
        Turn(leftErShade,-1,ref leftShadeTravel);
        Turn(rightErShade,1,ref rightShadeTravel);
    }
}
