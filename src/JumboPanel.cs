using UnityEngine;

internal sealed partial class Jet
{
    // 747-436, six separate CRT cases and three control display units.
    const float JMainY=2.811f,JMainZ=30.036f;
    void JKnob(Vector3 p,float tilt,float r,int color=JIvory,float twist=0)
    {
        var q=Quaternion.Euler(tilt,0,0);
        var f=q*Vector3.back;
        Rod(JDark,p,p+f*(.32f*r),r*1.18f,14);
        Rod(color,p+f*.29f*r,p+f*1.53f*r,r,14);
        var rot=q*Quaternion.Euler(0,0,twist);
        Box(JCoffee,p+f*1.54f*r+rot*V(0,.36f*r,0),V(r*.19f,r*.86f,.0006f),rot);
    }

    void JKey(Vector3 p,float tilt,string text,float w=.03f,float h=.022f,int body=JCoffee)
    {
        var q=Quaternion.Euler(tilt,0,0);
        Box(JDark,p+q*V(0,0,.001f),V(w+.002f,h+.002f,.005f),q);
        Box(body,p+q*V(0,0,-.002f),V(w,h,.005f),q);
        if(text.Length>0)Legend(text,p+q*V(0,0,-.0048f),Mathf.Min(h*.4f,w/(text.Length+.45f)),Letter,tilt);
    }

    void JumboCRT(Vector3 p,float tilt,int tile)
    {
        var q=Quaternion.Euler(tilt,0,0);
        Vector3 A(float x,float y,float z)=>p+q*V(x,y,z);
        CastPanel(JWalnut,A(0,0,.03f),V(.237f,.232f,.055f),q,.011f);
        CastPanel(JDark,A(0,0,.011f),V(.222f,.215f,.019f),q,.009f);
        CastPanel(JCoffee,A(0,0,.004f),V(.208f,.203f,.007f),q,.003f);
        for(int s=-1;s<=1;s+=2){
            Box(JUmber,A(.112f*s,0,.001f),V(.005f,.154f,.005f),q);
            for(int i=-1;i<=1;i+=2)
                Fastener(A(s*.11f,i*.105f,.001f),.0035f,tilt);
            Box(JWalnut,A(s*.08f,-.105f,-.001f),V(.035f,.008f,.006f),q);
        }
        JScreen(p,.197f,.193f,tile*256,0,256,256,tilt);
    }

    void JumboMainPanel()
    {
        Box(JDark,V(0,2.467f,30.181f),V(2.07f,.414f,.096f));
        Box(JWalnut,V(0,2.802f,30.125f),V(1.531f,.39f,.06f));
        Box(JUmber,V(0,3.001f,30.043f),V(1.567f,.058f,.136f));
        CastPanel(JCoffee,V(0,3.087f,30.065f),V(1.089f,.055f,.21f),Quaternion.identity,.02f);
        for(int s=-1;s<=1;s+=2){
            // The brow drops and sweeps forward outside the mode panel.
            var p0=V(.53f*s,3.065f,29.977f);
            var p1=V(.776f*s,3.07f,30.008f);
            var p2=V(.929f*s,2.942f,29.92f);
            void Hood(Vector3 a,Vector3 b){
                // A swept brow follows the curved lower windscreen rail.
                Grid(JCoffee,1,1,(u,v)=>Vector3.Lerp(a,b,u)+V(0,.019f,v*.068f),s>0);
                Grid(JCoffee,1,1,(u,v)=>Vector3.Lerp(a,b,u)+V(0,-.019f,v*.068f),s<0);
                Rod(JDark,a,b,.023f,16);
            }
            Hood(p0,p1);Hood(p1,p2);
            Box(JUmber,V(.832f*s,2.771f,30.074f),V(.18f,.301f,.052f));
            Box(JWalnut,V(.849f*s,2.793f,30.039f),V(.193f,.269f,.021f));
            JumboCRT(V(.611f*s,JMainY,JMainZ),8,0);
            JumboCRT(V(.365f*s,JMainY,JMainZ),8,1);
            var clock=V(.811f*s,2.855f,30.003f);
            Rod(JDark,clock+V(0,0,.026f),clock+V(0,0,.003f),.057f,24);
            Rod(Bakelite,clock+V(0,0,.003f),clock+V(0,0,.001f),.052f,24);
            RoundMask(clock,.048f);
            JScreen(clock,.096f,.096f,1300,s<0?0:96,96,96,0);
            Hot(s<0?Command.NgClockLeft:Command.NgClockRight,"Chronometer | start / stop / reset",clock,V(.083f,.084f,.027f));
            for(int k=-1;k<=1;k+=2){
                JKnob(V(s*.906f,2.824f+.046f*k,30.026f),0,.013f,JIvory,34*k);
                Legend(k<0?"FLOOD":"PANEL",V(.906f*s,2.846f+.046f*k,30.026f),.007f);
            }
            for(int k=0;k<4;k++){
                var dial=V(s*(.351f+.103f*k),2.646f,30.012f);
                Box(JUmber,dial+V(0,0,.021f),V(.101f,.067f,.035f));
                JKnob(dial,0,.013f,JIvory,23-11*k);
                Legend(k==0?"EICAS":k==1?"ND":k==2?"PFD":"INSTR",dial+V(0,.023f,.002f),.0066f);
            }
            Box(JUmber,V(.949f*s,2.516f,30.108f),V(.25f,.314f,.084f));
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
                var p=V(.933f*s+.052f*j,2.572f+k*.048f,30.059f);
                Box(JDark,p,V(.096f,.09f,.014f));
                for(int n=0;n<6;n++)Box(JCoffee,p+V(0,.011f*n-.0275f,-.008f),V(.072f,.004f,.004f));
            }
            var vent=V(.879f*s,2.693f,30.027f);
            Rod(JDark,vent,vent-V(0,0,.014f),.043f,18);
            Rod(JCoffee,vent-V(0,0,.014f),vent-V(0,0,.017f),.034f,18);
            for(int n=-2;n<=2;n++)
                Box(Trim,vent+V(0,.011f*n,-.019f),V(.062f-.006f*Mathf.Abs(n),.002f,.004f));
        }
        JumboCRT(V(0,JMainY,JMainZ),8,2);
        JumboCRT(V(0,2.589f,29.921f),37,3);
        Box(JWalnut,V(-.183f,2.804f,30.067f),V(.119f,.307f,.084f));
        for(int i=0;i<3;i++){
            var p=V(-.182f,2.897f-.095f*i,30.009f);
            Rod(JDark,p+V(0,0,.02f),p+V(0,0,.003f),.045f,28);
            Rod(Trim,p+V(0,0,.003f),p+V(0,0,.001f),.041f,28);
            RoundMask(p,.038f);
            JScreen(p,.076f,.076f,1216,80*(2-i),80,80,0);
            JKnob(p+V(-.037f,-.035f,.011f),0,.006f,JCoffee);
        }
        Box(JWalnut,V(.181f,2.805f,30.062f),V(.117f,.313f,.078f));
        Box(JDark,JGear+V(0,0,.006f),V(.037f,.157f,.015f));
        Box(JCoffee,JGear+V(0,0,-.002f),V(.017f,.139f,.004f));
        for(int k=-1;k<=1;k++)
            Legend(k==1?"UP":k==0?"OFF":"DN",JGear+V(.035f,.059f*k,.008f),.009f);
        Legend("GEAR",V(.18f,2.924f,30.021f),.009f);
        JScreen(V(.18f,2.703f,30.017f),.099f,.043f,1398,112,120,54,0);
        Box(JDark,V(.18f,2.703f,30.021f),V(.106f,.05f,.007f));
        Box(JUmber,V(0,2.96f,30.065f),V(.236f,.053f,.065f));
        for(int i=-1;i<=1;i++){
            JKnob(V(i*.068f,2.954f,30.031f),0,.011f);
            Legend(i<0?"SOURCE":i==0?"EICAS":"BRIGHT",V(.068f*i,2.974f,30.031f),.0059f);
        }
        JumboModePanel();
    }

    void JumboModePanel()
    {
        const float z=29.971f;
        Box(JUmber,V(0,3.046f,z+.036f),V(1.046f,.127f,.076f));
        Box(JWalnut,V(0,3.046f,z-.002f),V(.631f,.115f,.012f));
        float[] x={-.197f,-.074f,.047f,.172f};
        string[] names={"IAS MACH","HEADING","V/S","ALTITUDE"};
        for(int i=0;i<4;i++){
            var p=V(x[i],3.064f,z-.013f);
            Box(JCoffee,p+V(0,0,.002f),V(.091f,.032f,.006f));
            JScreen(p-V(0,0,.0015f),.084f,.026f,i*108,258,108,38,0);
            Legend(names[i],p+V(0,.023f,.003f),.008f);
            var dial=p+V(0,-.047f,0);
            if(i==2){
                Box(JCoffee,dial,V(.026f,.04f,.013f));
                for(int k=-3;k<=3;k++)
                    Box(Knob,dial+V(0,.004f*k,-.008f),V(.02f,.002f,.004f));
            }else JKnob(dial,0,.016f,JIvory);
            Command action=i==0?Command.Speed:i==1?Command.Heading:i==2?Command.Panel:Command.Altitude;
            Hot(action,i==2?"Flight controls":names[i],dial-V(0,0,i==2?.009f:.019f),V(.036f,.045f,.024f));
            JKey(dial+V(.04f,0,.004f),0,i==0?"SPD":i==1?"SEL":i==2?"VS":"HOLD",.031f,.024f);
            Hot(action,i==2?"Flight controls":names[i]+" select",dial+V(.04f,0,0),V(.025f,.027f,.021f));
        }
        for(int s=-1;s<=1;s+=2){
            var efis=V(.42f*s,3.045f,z-.01f);
            Box(JWalnut,efis+V(0,0,.009f),V(.196f,.115f,.018f));
            for(int i=-1;i<=1;i++){
                var dial=efis+V(.061f*i,.013f,0);
                JKnob(dial,0,.0145f,JIvory,i*21);
                Legend(i<0?"MINS":i>0?"BARO":"RANGE",dial+V(0,.026f,-.001f),.0071f);
            }
            string[] buttons={"WXR","STA","WPT","ARPT","DATA","POS"};
            for(int i=0;i<6;i++)JKey(efis+V((i-2.5f)*.029f,-.033f,0),0,buttons[i],.025f,.017f);
            var alerts=V(.589f*s,3.036f,29.944f);
            Box(JUmber,alerts+V(0,0,.012f),V(.126f,.058f,.028f));
            JScreen(alerts-V(0,0,.003f),.112f,.045f,1398,170,128,54,0);
            for(int i=0;i<2;i++){
                var key=V(s*(.702f+.063f*i),3.027f,29.975f);
                Box(JDark,key+V(0,0,.021f),V(.064f,.051f,.046f));
                JKey(key-V(0,0,.004f),0,i==0?"ENG":"STAT",.045f,.032f);
                Hot(i==0?Command.NgEng:Command.NgSys,i==0?"Secondary engine display":"Flight control status",key,V(.051f,.043f,.035f));
            }
        }
        for(int i=0;i<3;i++){
            var key=V(.238f+.027f*i,3.063f,z-.011f);
            JKey(key,0,"CMD",.022f,.03f);
            Hot(Command.AP,"Autopilot | hold or release",key,V(.021f,.03f,.012f));
            JScreen(key+V(0,.01f,-.005f),.014f,.003f,432,262,14,4,0);
        }
        var bar=V(.265f,3.02f,z-.025f);
        Box(JCoffee,bar,V(.082f,.016f,.022f));
        Legend("DISENGAGE",bar-V(0,0,.0113f),.0067f);
        Hot(Command.Disconnect,"Autopilot disconnect",bar,V(.07f,.022f,.015f));
        JKey(V(-.283f,3.065f,z-.01f),0,"A/T",.039f,.022f);
        JKey(V(-.283f,3.02f,z-.01f),0,"GUIDE",.045f,.024f);
        Hot(Command.Guide,"Aircraft tutorial",V(-.283f,3.02f,z-.016f),V(.048f,.034f,.027f));
    }

    void JumboPedestal()
    {
        // Leave the rear aisle and both seat slides open. The centre and two
        // outboard radio bays narrow into the nose ahead of the throttle gate.
        Box(JUmber,V(0,2.481f,28.987f),V(.538f,.443f,1.366f));
        Box(JWalnut,V(0,2.742f,28.747f),V(.55f,.092f,.881f));
        // The lower CRT face tips down below the sloping CDU cases. Keep the
        // central support below its rear edge, clear of the rudder bar.
        Box(JDark,V(0,2.365f,29.922f),V(.588f,.208f,.528f));
        for(int s=-1;s<=1;s+=2)
            Box(JDark,V(s*.206f,2.504f,29.924f),V(.165f,.087f,.321f));
        Box(JDark,V(0,2.519f,28.299f),V(.512f,.395f,.016f));
        for(int k=0;k<12;k++)
            Box(JCoffee,V(0,2.386f+.017f*k,28.289f),V(.318f,.008f,.007f));
        Legend("BOEING 747-400",V(0,2.655f,28.289f),.015f);
        Legend("RB211-524",V(0,2.611f,28.289f),.011f,JBeige);
        Box(JWalnut,V(0,2.753f,29.237f),V(.504f,.119f,.136f));
        for(int i=0;i<4;i++){
            var p=JFuel(i);
            Rod(Trim,p,p+V(0,.002f,0),.018f,16);
            Rod(JCoffee,p+V(0,.002f,0),p+V(0,.003f,0),.015f,16);
            Legend((i+1).ToString(),p+V(0,-.0037f,.042f),.009f,Letter,90);
            Box(JBeige,p+V(0,-.0037f,.027f),V(.011f,.001f,.003f));
        }
        Legend("RUN",V(-.13f,2.8134f,29.267f),.009f,Letter,90);
        Legend("FUEL CONTROL",V(0,2.8134f,29.193f),.009f,Letter,90);
        Legend("CUTOFF",V(-.136f,2.8134f,29.207f),.0076f,Letter,90);
        Legend("PARK",V(-.206f,2.8134f,29.28f),.0076f,Letter,90);
        for(int i=0;i<2;i++){
            var p=V(.154f+.043f*i,2.815f,29.23f);
            Box(JDark,p,V(.039f,.01f,.076f));
            Box(0xa13226,p+V(0,.006f,0),V(.032f,.02f,.052f));
            Box(JIvory,p+V(0,.017f,-.012f),V(.021f,.001f,.004f));
        }
        Legend("STAB TRIM",V(.174f,2.8134f,29.281f),.008f,Letter,90);
        Box(JUmber,V(0,2.723f,29.474f),V(.501f,.153f,.34f));
        for(int s=-1;s<=1;s+=2){
            Box(JDark,V(.27f*s,2.781f,28.883f),V(.018f,.035f,1.14f));
            for(int i=0;i<3;i++){
                float x=(i+.5f)*.044f;
                if(i<2)Box(JCoffee,V(x*s,2.802f,29.494f),V(.031f,.009f,.325f));
                Box(JWalnut,V(.044f*i*s,2.798f,29.494f),V(.011f,.013f,.327f));
            }
            // Curved flap and speedbrake quadrants share their pivots with
            // the moving selectors. Each engraved stop sits on the same arc.
            Vector3 Gate(float u,float a,float radius){
                float t=a*Mathf.Deg2Rad;
                return JThrust+V(s*u,radius*Mathf.Cos(t),radius*Mathf.Sin(t));
            }
            Grid(JWalnut,1,24,(u,v)=>Gate(.099f+.137f*u,-45+92*v,.147f),s>0);
            Grid(JCoffee,1,24,(u,v)=>Gate(.15f+.022f*u,-36+72*v,.149f),s>0);
            for(int i=0;i<7;i++){
                float a=32-64*i/6f;
                Box(JIvory,Gate(.178f,a,.15f),V(.012f,.001f,.002f),Quaternion.Euler(a,0,0));
                string name=s>0?(i==0?"UP":JumboStops[i].ToString()):i==0?"DOWN":i==3?"FLIGHT":i==6?"UP":"";
                if(name.Length>0)Legend(name,Gate(.207f,a,.15f),.009f,Letter,90+a);
            }
            JumboCdu(s);
            JumboRadio(s);
        }
        JumboCdu(0);
        // Guard rails on the engine fire pull panel.
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.058f;
            Box(JUmber,V(x,2.795f,29.109f),V(.054f,.016f,.105f));
            Box(JDark,V(x,2.806f,29.105f),V(.043f,.014f,.061f));
            Box(0x702c23,V(x,2.816f,29.107f),V(.036f,.014f,.044f));
            Legend((i+1).ToString(),V(x,2.8235f,29.107f),.012f,JBeige,90);
        }
        Rod(Trim,V(-.125f,2.83f,29.076f),V(.125f,2.83f,29.076f),.004f);
        for(int s=-1;s<=1;s+=2)Rod(Trim,V(.125f*s,2.788f,29.076f),V(.125f*s,2.83f,29.076f),.004f);
        for(int i=0;i<5;i++){
            var p=V((i-2)*.092f,2.796f,28.373f);
            JKnob(p,90,.012f,JIvory,i*19);
            Legend(i==0?"AFT":i==1?"FLOOD":i==2?"PANEL":i==3?"INTEG":"MAP",p+V(0,.001f,.028f),.007f,Letter,90);
        }
    }

    void JumboCdu(int s)
    {
        float tilt=s==0?90:70;
        var q=Quaternion.Euler(tilt,0,0);
        var centre=s==0?V(0,2.793f,28.929f):V(.208f*s,2.633f,29.893f);
        Vector3 A(float x,float y,float z)=>centre+q*V(x,y,-z);
        CastPanel(JDark,A(0,0,-.023f),V(.167f,.273f,.047f),q,.008f);
        Box(JWalnut,A(0,0,.002f),V(.16f,.265f,.004f),q);
        Box(JCoffee,A(0,.071f,.005f),V(.127f,.104f,.006f),q);
        JScreen(A(0,.071f,.0085f),.117f,.092f,1024,s==0?128:0,192,128,tilt);
        for(int side=-1;side<=1;side+=2){
            for(int k=0;k<6;k++)
                Box(JCoffee,A(.072f*side,.11f-.0158f*k,.007f),V(.013f,.009f,.007f),q);
            Fastener(A(.072f*side,-.125f,.004f),.0025f,tilt);
        }
        string[] modes={"INIT","RTE","DEP","ATC","VNAV","LEGS","FIX","HOLD","PROG","EXEC"};
        for(int i=0;i<10;i++){
            var key=A((i%5-2)*.03f,.004f-i/5*.017f,.006f);
            JKey(key,tilt,modes[i],.026f,.013f);
            if(i==3)Hot(Command.Send,"CDU ATC | request clearance",key,V(.024f,.016f,.017f));
        }
        const string keys="ABCDEFGHIJKLMNOPQRSTUVWXYZ .-/";
        for(int i=0;i<30;i++)
            JKey(A(.002f+i%5*.016f,-.033f-i/5*.016f,.006f),tilt,keys[i].ToString(),.012f,.012f);
        for(int i=0;i<12;i++){
            var p=A(-.064f+i%3*.021f,-.043f-i/3*.022f,.005f);
            Rod(JCoffee,p,p+q*V(0,0,-.006f),.008f,9);
            Legend("123456789.0+"[i].ToString(),p+q*V(0,0,-.0065f),.007f,Letter,tilt);
        }
        // Only the forward CDU pages also offer a line-select clearance key.
        if(s==0)return;
        Hot(Command.Send,"CDU | ATC clearance",A(-.072f,.031f,.01f),V(.018f,.017f,.015f));
    }

    void JumboRadio(int s)
    {
        float x=.177f*s;
        var p=V(x,2.795f,28.928f);
        Box(JUmber,p,V(.174f,.012f,.21f));
        Box(JWalnut,p+V(0,.006f,0),V(.167f,.004f,.199f));
        for(int i=-1;i<=1;i+=2){
            var field=p+V(.041f*i,.01f,.063f);
            Box(JCoffee,field,V(.075f,.005f,.032f));
            JScreen(field+V(0,.003f,0),.068f,.022f,i<0?450:578,258,128,40,90);
            Legend(i<0?"ACTIVE":"STANDBY",field+V(0,-.001f,.024f),.0068f,Letter,90);
            Fastener(p+V(.077f*i,.009f,-.09f),.0028f,90);
        }
        var swap=p+V(0,.01f,.03f);
        JKey(swap,90,"XFR",.036f,.02f);
        Hot(Command.NgSwap,"VHF 1 | exchange active and standby",swap,V(.041f,.022f,.023f));
        for(int i=0;i<3;i++)
            JKey(p+V(-.06f,.009f,.015f-i*.03f),90,"VHF "+(i+1),.029f,.021f,i==0?0x315342:JDark);
        var tune=p+V(.028f,.01f,-.034f);
        JKnob(tune,90,.027f,JDark);
        JKnob(tune+V(0,.037f,0),90,.017f);
        for(int i=-1;i<=1;i+=2){
            var mark=tune+V(.038f*i,0,0);
            Legend(i<0?"-":"+",mark,.014f,Letter,90);
            Hot(i<0?Command.NgTuneLeft:Command.NgTuneRight,i<0?"Standby -25 kHz":"Standby +25 kHz",
                tune+V(.009f*i,.056f,0),V(.019f,.022f,.036f));
        }
        // Three rows of audio selectors, volume knobs and push-to-talk keys.
        var a=V(x,2.795f,28.637f);
        Box(JWalnut,a,V(.171f,.014f,.347f));
        string[] names={"MIC","VHF","HF","INT","PA"};
        for(int i=0;i<5;i++){
            float u=(i-2)*.031f;
            Legend(names[i],a+V(u,.008f,.158f),.0071f,Letter,90);
            JKey(a+V(u,.009f,.134f),90,"",.024f,.017f);
            for(int k=0;k<3;k++)
                JKnob(a+V(u,.009f,.097f-k*.042f),90,.0097f,k==0?JIvory:JDark,34);
        }
        Box(JUmber,a+V(0,.009f,-.027f),V(.145f,.004f,.003f));
        for(int i=0;i<3;i++){
            JKnob(a+V((i-1)*.048f,.01f,-.076f),90,.015f);
            JKey(a+V((i-1)*.048f,.01f,-.129f),90,i==0?"TEST":i==1?"MODE":"IDENT",.042f,.024f);
        }
    }

    void JumboCeiling()
    {
        // The forward overhead projects toward the centre windscreen post.
        // Brown switch panels sit below a pale roof, with two lateral lights.
        const float y=3.956f;
        // Set the angled frame after registering its switches so their local
        // pivots follow the panel without a second set of click coordinates.
        var console=Begin("747 overhead",cabin,V(0,y,28.956f));
        Box(JUmber,V(0,y+.031f,28.956f),V(.899f,.057f,1.375f));
        for(int s=-1;s<=1;s+=2){
            var frame=Quaternion.Euler(0,0,-s*22);
            Box(JBeige,V(.555f*s,3.919f,28.971f),V(.235f,.032f,1.292f),frame);
            var lamp=V(.555f*s,3.919f,29.094f);
            Rod(Trim,lamp,lamp-frame*V(0,.027f,0),.081f,24);
            Rod(0xfff4cd,lamp-frame*V(0,.027f,0),lamp-frame*V(0,.031f,0),.069f,24);
            for(int j=-5;j<=5;j++)
                Box(JDark,V(.55f*s,3.9f,28.668f+.012f*j),V(.144f,.005f,.004f),frame);
            Rod(JCoffee,V(s*.442f,y-.004f,28.283f),V(s*.442f,y-.004f,29.629f),.013f);
            Rod(Trim,V(.47f*s,y-.022f,29.341f),V(.47f*s,y-.022f,29.572f),.009f);
            for(int k=-1;k<=1;k+=2)
                Rod(Trim,V(.47f*s,y-.022f,29.4565f+k*.1155f),V(.451f*s,y+.001f,29.4565f+k*.1155f),.008f);
        }
        // The five main equipment columns have deliberately different
        // geometries for circuit-breaker racks, engine banks and selectors.
        string[] legend={"FLIGHT CONTROL","IRS","ELECTRICAL","EQUIP COOLING","CABIN ALT",
            "EEC","BATTERY","EXT POWER","CARGO HEAT","PACKS",
            "STANDBY PWR","BUS TIE","GENERATORS","FUEL XFEED","BLEED AIR",
            "HYDRAULIC","FUEL PUMPS","ENG START","ANTI ICE","WINDOW HEAT",
            "WIPER","APU","LIGHTS","SIGNS","WIPER"};
        var roof=Quaternion.Euler(-90,0,0);
        for(int i=0;i<25;i++){
            int row=i/5,col=i%5;
            var p=V((col-2)*.169f,y,28.409f+.239f*row);
            Box(JWalnut,p,V(.164f,.022f,.232f));
            Box(JDark,p-V(0,.012f,.084f),V(.156f,.003f,.002f));
            Legend(legend[i],p-V(0,.0122f,.101f),.008f,Letter,-90);
            for(int j=-1;j<=1;j+=2)
                Fastener(p+V(.073f*j,-.012f,.103f*j),.003f,-90);
            int cols=i==0||i==5||i==11||i==12||i==15||i==16||i==17?4:3;
            for(int j=0;j<cols;j++){
                float x=(j-(cols-1)*.5f)*.146f/cols;
                if(cols==4)Legend((j+1).ToString(),p+V(x,-.012f,-.07f),.007f,Letter,-90);
                for(int k=0;k<3;k++){
                    var c=p+V(x,-.012f,-.042f+.057f*k);
                    if(k==2&&(i==8||i==9||i==13||i==20||i==24)){
                        JKnob(c,-90,.014f,JIvory,(j-1)*23);continue;
                    }
                    if((row+j+k)%3==0){
                        Rod(JDark,c,c-V(0,.005f,0),.011f,8);
                        Rod(JIvory,c-V(0,.004f,0),c+V(0,-.027f,.009f),.004f,8);
                        Box(Knob,c+V(0,-.026f,.009f),V(.013f,.012f,.008f),roof);
                    }else{
                        JKey(c,-90,"",.025f,.028f);
                        Box((j+k)%4==0?0x635646:0x373230,c+V(0,-.005f,.005f),V(.019f,.001f,.007f));
                        Box(JBeige,c+V(0,-.005f,-.006f),V(.014f,.0008f,.0015f));
                    }
                    if(i==12||i==17||i==19)
                        Legend(i==12?"GEN":i==17?"START":"HEAT",c+V(0,-.001f,.02f),.0051f,Letter,-90);
                }
            }
        }
        string[] labels={"LAND","TAXI","NAV","BEACON","CABIN","DOORS"};
        Command[] actions={Command.Landing,Command.Taxi,Command.Navigation,Command.Beacon,Command.Lights,Command.Door};
        Box(JWalnut,V(0,y,29.56f),V(.842f,.023f,.127f));
        for(int k=0;k<6;k++){
            var p=V((k-2.5f)*.136f,y-.012f,29.561f);
            Legend(labels[k],p-V(0,.001f,.044f),.009f,Letter,-90);
            int n=k==0?4:k==1?2:1;
            for(int i=0;i<n;i++){
                var pt=p+V((i-(n-1)*.5f)*.027f,0,0);
                Rod(Trim,pt,pt-V(0,.007f,0),.011f,10);
                Rod(JIvory,pt-V(0,.007f,0),pt+V(0,-.039f,.014f),.005f,8);
                Rod(JIvory,pt+V(-.009f,-.038f,.014f),pt+V(.009f,-.038f,.014f),.007f,9);
            }
            Hot(actions[k],"Overhead | "+labels[k],p+V(0,-.023f,.01f),V(.088f,.032f,.053f),console);
            if(k>0)Box(JDark,p-V(.068f,.001f,0),V(.002f,.003f,.111f));
        }
        console.localPosition=V(0,3.837f,28.58f);
        console.localRotation=Quaternion.Euler(13,0,0);
    }
}
