using UnityEngine;

internal sealed partial class Jet
{
    // The ATC bridge owns the selected active channel. Mirror the remaining
    // channels synchronously so a save immediately after a click is complete.
    System.Action<bool,int,int,int> radioChanged;
    internal void BindA319Radio(bool tx2,int other,int firstStandby,int secondStandby,
        System.Action<bool,int,int,int> changed)
    {
        if(!dualVhf)return;
        transmitTwo=tx2;
        otherVhf=other;
        standbyOne=firstStandby;
        standbyTwo=secondStandby;
        radioChanged=changed;
        nextInstrument=0;
    }
    bool transmitTwo,wxPower;
    int otherVhf=123450,standbyOne=118500,standbyTwo=124000,wxTilt,brightness=4;

    internal int A319Action(Command action,int active,int sign)
    {
        if(!dualVhf)return active;
        int step=sign<0?-1:1;
        void Transfer(bool second,ref int standby)
        {
            int old=standby;
            if(transmitTwo==second){standby=active;active=old;}
            else{standby=otherVhf;otherVhf=old;}
        }
        switch(action){
            case Command.Rmp1Mhz:case Command.Rmp1Khz:
                standbyOne=Mathf.Clamp(standbyOne+step*(action==Command.Rmp1Mhz?1000:25),118000,136975);
                break;
            case Command.Rmp2Mhz:case Command.Rmp2Khz:
                standbyTwo=Mathf.Clamp(standbyTwo+step*(action==Command.Rmp2Mhz?1000:25),118000,136975);
                break;
            case Command.Rmp1Swap:Transfer(false,ref standbyOne);break;
            case Command.Rmp2Swap:Transfer(true,ref standbyTwo);break;
            case Command.Rmp1Tx:case Command.Rmp2Tx:
                bool second=action==Command.Rmp2Tx;
                if(second!=transmitTwo){
                    int previous=active;
                    active=otherVhf;
                    otherVhf=previous;
                    transmitTwo=second;
                }
                break;
            case Command.WxPower:wxPower=!wxPower;break;
            case Command.WxTilt:wxTilt=Mathf.Clamp(wxTilt+step,-15,15);break;
            case Command.PanelDim:brightness=Mathf.Clamp(brightness+step,0,4);break;
            default:return active;
        }
        radioChanged?.Invoke(transmitTwo,otherVhf,standbyOne,standbyTwo);
        if(twinRmp)A319DialMotion();
        nextInstrument=0;
        return active;
    }

    void A319Screens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int i=0;i<2;i++){
            int s=2*i-1;
            var radio=RmpBase(s);
            for(int j=0;j<2;j++)
                screen(radio+V(j==0?-.032f:.032f,.0135f,.044f),.043f,.016f,
                    4+106*(2*i+j),276,88,23,90);
            for(int j=0;j<2;j++)
                screen(AcpTx(s,j)+V(0,.0071f,.0046f),.012f,.0025f,4+20*j,307,12,4,90);
        }
        if(neoSystems){
            screen(Neo19Isis,.068f,.07f,320,160,80,80,0);
            return;
        }
        if(a318){
            A318Screens(screen);
            return;
        }
        if(classic){
            screen(ClassicIsis,.068f,.07f,320,160,80,80,0);
            return;
        }
        screen(A319DialFace(0),.042f,.042f,320,160,80,80,0);
        screen(A319DialFace(1),.042f,.042f,400,160,80,80,0);
        screen(A319DialFace(2),.076f,.076f,560,160,80,80,0);
        screen(A319DialFace(3),.076f,.076f,480,160,80,80,0);
    }

    void A319Readouts(int active,int feet,float heading,float pitch,float sin,float cos)
    {
        for(int i=0;i<2;i++){
            bool selected=transmitTwo==(i==1);
            for(int j=0;j<2;j++){
                int khz=j==0?(selected?active:otherVhf):(i==0?standbyOne:standbyTwo);
                Word(7+106*(2*i+j),280,(khz/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,3);
            }
            Fill(4+20*i,307,12,4,selected?Cg:0x24343c);
        }
        // No precipitation model is connected. Keep the display honest even
        // when the switch is on and the requested antenna tilt is nonzero.
        if(wxPower){
            Word(804,199,"WX NO DATA",Ca,2);
            Word(811,183,"TILT "+(wxTilt>0?"+":"")+wxTilt,Cc,2);
        }
        if(neoSystems)Neo19Readouts(feet,heading,pitch,sin,cos);
        else if(a318)A318Standby(feet,heading,pitch,sin,cos);
        else if(classic)ClassicStandby(feet,pitch,sin,cos);
        else A319StandbyReadouts(feet,heading,pitch,sin,cos);
        // Keep ACP, RMP, lamp strips and standby instruments independent.
        if(brightness<4)DimRegion(0,0,320,240,brightness);
        if(brightness<4)DimRegion(640,0,W-640,240,brightness);
        if(classic){
            DimRegion(320,0,160,160,upperLight);
            DimRegion(480,0,160,160,lowerLight);
        }
        DimRegion(320,0,320,160,brightness);
    }
    void DimRegion(int left,int bottom,int width,int height,int setting)
    {
        if(setting>=4)return;
        int level=76+setting*45;
        for(int y=bottom;y<bottom+height;y++)for(int x=left;x<left+width;x++){
            int k=y*W+x;
            Color32 p=ink[k];
            ink[k]=new Color32((byte)(p.r*level>>8),(byte)(p.g*level>>8),(byte)(p.b*level>>8),255);
        }
    }
    void A319StandbyReadouts(int feet,float heading,float pitch,float sin,float cos)
    {
        // The mechanical attitude indicator has its own masked face. Its
        // horizon shares flight attitude but carries no PFD annunciations.
        for(int x=-37;x<=37;x++)for(int y=-37;y<=37;y++){
            if(x*x+y*y>1369)continue;
            float elevation=y*cos-x*sin+pitch*1.36f;
            ink[(200+y)*W+600+x]=Mathf.Abs(elevation)<1?new Color32(238,224,180,255):
                elevation>0?new Color32(62,135,167,255):new Color32(115,62,36,255);
        }
        for(int j=-6;j<=6;j++){
            float d=(j*5-pitch)*1.36f;
            if(Mathf.Abs(d)>28)continue;
            float r=j%2==0?13:7;
            Trace(600-d*sin-r*cos,200+d*cos-r*sin,600-d*sin+r*cos,200+d*cos+r*sin,Cw);
        }
        Fill(573,199,19,3,Ca);Fill(609,199,19,3,Ca);Fill(598,198,5,5,Ca);
        // The remaining three circular tiles hold speed, altitude and heading.
        for(int i=0;i<3;i++){
            int cx=360+80*i;
            Arc(cx,200,36,0,Tau,Cw);
            int count=i==2?36:40;
            for(int j=0;j<count;j++){
                float a=Tau*j/count-(i==2?heading*Mathf.Deg2Rad:0);
                float dx=Mathf.Sin(a),dy=Mathf.Cos(a);
                bool major=j%(i==2?3:4)==0;
                float r=major?28:32;
                Trace(cx+r*dx,200+r*dy,cx+35*dx,200+35*dy,major?Cw:BusTrim);
                if(i==2&&major){
                    string mark=j==0?"N":j==9?"E":j==18?"S":j==27?"W":j.ToString();
                    Word(cx+Mathf.RoundToInt(23*dx)-2*mark.Length,198+Mathf.RoundToInt(23*dy),mark,Cw);
                }else if(i<2&&major){
                    string mark=(i==0?j/4*50:j/4).ToString();
                    Word(cx+Mathf.RoundToInt(23*dx)-2*mark.Length,198+Mathf.RoundToInt(23*dy),mark,Knob);
                }
            }
            if(i==2){
                Fill(cx-1,229,3,8,Ca);
                Word(cx-11,195,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
                continue;
            }
            float turn=i==0?Mathf.Clamp01(equivalentKnots/500f):Mathf.Repeat(feet/1000f,1);
            float angle=turn*Tau;
            Trace(cx,200,cx+30*Mathf.Sin(angle),200+30*Mathf.Cos(angle),Cw);
            Fill(cx-2,198,5,5,Knob);
            string value=i==0?Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999).ToString("000"):
                Mathf.Clamp(feet,-9999,99999).ToString("0000");
            Fill(cx-14,187,29,8,Cb);
            Word(cx-2*value.Length,189,value,Cw);
            Word(cx-6,210,i==0?(xlr?"CAS":"EAS"):"FT",Cc);
        }
    }
}
