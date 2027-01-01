using UnityEngine;
internal sealed partial class Jet
{
    float indicatedGear=1,indicatedFlaps,indicatedSpoilers,indicatedDoor;
    bool enginesOn,lampsOn=true,parked;
    string caution="CUTOFF";
    bool skidLamp;
    internal void PanelState(float gear,float flap,float spoiler,float door,bool engine,bool cabinOn,bool parking,string warning,bool skid=false)
    {
        indicatedGear=gear;indicatedFlaps=flap;indicatedSpoilers=spoiler;indicatedDoor=door;
        enginesOn=engine;lampsOn=cabinOn;parked=parking;caution=warning;skidLamp=(er||cl400)&&(skid||warning=="TAIL SKID");
    }
    const int Plate=0x363e49,Guard=0x12171c,Chrome=0xabb6c1;
    // A shallow glareshield leaves the P2 MFD keys visible from both seats.
    float McpDepth=>plainNg||er||vintage?.104f:0;
    Vector3 Mcp(float x,float y,float z)=>V(x,y,z+McpDepth);
    void ModePanel()
    {
        if(maxPanel)MaxSelectors();
        else{
            Box(0x626975,Mcp(0,.465f,17.999f),V(.765f,.128f,.052f));
            string[] functions={"COURSE","SPEED","HEADING","ALTITUDE","A/P"};
            string[] keys={"MENU","C/O","SPD","SEL","HDG","HOLD","ALT","HOLD","CMD","DISC"};
            for(int i=-2;i<=2;i++){
                float x=i*.148f;
                Box(Guard,Mcp(x,.491f,17.973f),V(.091f,.032f,.012f));
                Legend(functions[i+2],Mcp(x,.517f,17.971f),.0083f);
                if(i!=2){
                    Dial(x,.441f,17.971f+McpDepth,i==-2?.014f:.018f);
                    for(int t=-4;t<=4;t++){
                        float a=t*.425f;
                        Box(Letter,Mcp(x+.024f*Mathf.Sin(a),.441f+.024f*Mathf.Cos(a),17.968f),
                            V(.0013f,t==0?.005f:.0028f,.0012f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
                    }
                }else{
                    Box(Guard,Mcp(x,.441f,17.963f),V(.036f,.033f,.021f));
                    Legend("CMD",Mcp(x,.44f,17.9515f),.0085f);
                }
                for(int j=-1;j<=1;j+=2){
                    float xx=x+j*.052f;
                    Box(Trim,Mcp(xx,.44f,17.97f),V(.037f,.039f,.012f));
                    Box(0x171b21,Mcp(xx,.44f,17.962f),V(.033f,.034f,.015f));
                    Legend(keys[2*(i+2)+(j>0?1:0)],Mcp(xx,.437f,17.953f),.0073f);
                    Box(0x43505a,Mcp(xx,.451f,17.953f),V(.021f,.0035f,.001f));
                }
                if(i!=-2)Box(Plate,Mcp(x-.074f,.463f,17.972f),V(.0011f,.123f,.001f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            if(!maxPanel){
                for(int i=-1;i<=1;i+=2)Fastener(Mcp(.372f*s,.466f+.052f*i,17.972f),.0044f);
                for(int i=-1;i<=1;i++){
                    float x=.492f*s+i*.063f;
                    Legend(i<0?"MINS":i==0?"MAP":"BARO",Mcp(x,.511f,17.975f),.008f);
                    Legend(i<0?"WXR":i==0?"STA":"ARPT",Mcp(x-.014f,.434f,17.959f),.0054f);
                    Legend(i<0?"TFC":i==0?"WPT":"DATA",Mcp(x+.013f,.434f,17.959f),.0054f);
                }
            }
            var warn=Mcp(.684f*s,.466f,17.974f);
            Legend("MASTER",warn+V(0,.006f,0),.0061f);
            Legend("CAUTION",warn-V(0,.006f,0),.0061f);
            Legend("FIRE",warn+V(s*.054f,.006f,0),.0072f);
            Legend("WARN",warn+V(s*.054f,-.006f,0),.0072f);
            // Six system annunciator windows at each end of the glareshield.
            for(int j=0;j<6;j++){
                var p=Mcp(s*(.796f+.043f*(j%3)),.45f+.024f*(j/3),18.011f);
                Box(Guard,p,V(.04f,.021f,.011f));
                Legend(new[]{"ELEC","FUEL","AIR","FLT","HYD","ENG"}[j],p-V(0,0,.0061f),.0048f,0xbca16b);
            }
        }
        Hot(Command.Guide,"Aircraft tutorial",Mcp(-.827f,.466f,18.006f),V(.141f,.082f,.035f));
    }
    void LowerPanel()
    {
        for(int s=-1;s<=1;s+=2){
            var plate=V(.679f*s,-.044f,18.133f);
            Box(Plate,plate,V(.523f,.129f,.032f));
            if(original)OriginalLights(s);
            else if(clSeries)ClEfisControls(s);
            else for(int j=0;j<6;j++){
                float x=(.46f+.086f*j)*s;
                Dial(x,-.041f,18.11f,.015f,j<3?Knob:Trim);
                Legend(new[]{"MAIN","LOWER","PANEL","FLOOD","PFD","ND"}[j],V(x,-.004f,18.111f),.008f);
                Legend("BRT",V(x,-.079f,18.11f),.007f);
            }
            for(int j=-1;j<=1;j+=2)Fastener(plate+V(.251f*j,.053f,-.017f),.004f);
            // Placards and mode selector on the sloping CDU pedestal.
            var tilt=Quaternion.Euler(50,0,0);
            float xx=.302f*s;
            var cdu=V(xx,-.04f,17.967f);
            string[] labels={"INIT  RTE   CLB   CRZ   DES  MENU EXEC","FIX   LEGS  HOLD  PERF  VNAV  DEP  ARR",
                "1     2     A     B     C     D    E   ","3     4     F     G     H     I    J   ",
                "5     6     K     L     M     N    O   ","7     8     P     Q     R     S    T   "};
            for(int r=0;r<6;r++){
                var line=labels[r].Split(new[]{' '},System.StringSplitOptions.RemoveEmptyEntries);
                for(int i=0;i<7;i++)
                    Legend(line[i],cdu+tilt*V((i-3)*.026f,-.018f-.023f*r,-.0422f),r<2?.0046f:.0081f,Letter,50);
            }
            for(int j=0;j<2;j++)for(int k=0;k<2;k++)
                Fastener(cdu+tilt*V(j==0?-.101f:.101f,k==0?-.149f:.146f,-.027f),.0037f,50);
        }
        if(maxPanel)MaxGates();
        else{
        Box(Guard,V(0,.116f,17.621f),V(.31f,.012f,.395f));
        // Quadrant slots, white travel scales, detents and stops.
        for(int s=-1;s<=1;s+=2){
            Box(0x070b0d,V(s*.03f,.124f,17.644f),V(.037f,.007f,.226f));
            Box(Trim,V(s*.054f,.123f,17.644f),V(.006f,.006f,.232f));
            Box(Chrome,V(.117f*s,.126f,17.642f),V(.014f,.01f,.277f));
            Box(Bakelite,V(.117f*s,.132f,17.642f),V(.007f,.004f,.271f));
            for(int k=0;k<9;k++){
                float z=17.757f-.03f*k;
                Box(Letter,V(.102f*s,.131f,z),V(.012f,.002f,.002f));
                if(s>0)Legend(JetModel.Positions[k],V(.082f*s,.131f,z),.011f,Letter,90);
            }
            var fuel=V(.043f*s,.13f,17.475f);
            Rod(Chrome,fuel,fuel+V(0,.01f,0),.022f,16);
            Rod(Guard,fuel,fuel+V(0,.038f,-.016f),.012f);
            Ball(Guard,fuel+V(0,.041f,-.019f),V(.017f,.019f,.019f),12);
            Legend(s<0?"1":"2",fuel+V(0,0,.037f),.012f,Letter,90);
            Fastener(V(s*.144f,.125f,17.45f),.005f,90);
        }
        Legend("STAB",V(-.079f,.131f,17.727f),.008f,Letter,90);
        Legend("TRIM",V(-.079f,.131f,17.708f),.008f,Letter,90);
        Legend("FLAP",V(.117f,.13f,17.793f),.011f,Letter,90);
        Legend("IDLE",V(0,.13f,17.49f),.009f,Letter,90);
        Legend("CUTOFF",V(0,.129f,17.438f),.008f,Letter,90);
        Hot(Command.Engine,"Engine fuel levers",V(0,.157f,17.467f),V(.135f,.085f,.066f));
        }
        if(!ng&&!vintage){
            Box(Plate,V(0,.002f,17.979f),V(.357f,.076f,.224f),Quaternion.Euler(-14,0,0));
            for(int i=-2;i<=2;i++){
                Vector3 p=V(i*.063f,.055f,17.99f);
                Rod(Guard,p,p+V(0,.022f,0),.02f,16);
                Rod(i%2==0?Knob:Trim,p+V(0,.02f,0),p+V(0,.036f,0),.014f);
            }
        }
        if(plainNg||er||vintage){SevenRadio();return;}
        if(maxPanel){MaxRadio(-1);MaxRadio(1);return;}
        for(int s=-1;s<=1;s+=2){
            var tray=V(.084f*s,.097f,17.309f);
            if(ng)Hot(s<0?Command.RadioDown:Command.RadioUp,s<0?"COM 1  -25 kHz":"COM 1  +25 kHz",
                tray+V(0,.026f,0),V(.154f,.04f,.175f));
            Box(Plate,tray,V(.159f,.043f,.184f));
            Box(Guard,tray+V(0,.024f,.047f),V(.126f,.009f,.036f));
            for(int r=0;r<4;r++)for(int j=0;j<2;j++){
                var p=tray+V(-.048f+.032f*r,.026f,-.005f-.037f*j);
                Box(Guard,p,V(.026f,.009f,.025f));
                Legend(j==0?"VHF":"NAV",p+V(0,.005f,0),.0066f,Letter,90);
            }
            Legend(ng?(s<0?"VHF 1  -":"VHF 1  +"):(s<0?"VHF 1":"VHF 2"),tray+V(0,.025f,.078f),.009f,Letter,90);
        }
    }
}
