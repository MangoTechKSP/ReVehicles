using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] writingTable388=new Transform[2];
    readonly float[] extension388=new float[2];
    void DeckHardware388(Transform deck)
    {
        // Footwells are outside the central pedestal. The pedal faces are
        // forward of the heel tracks, with the toe-brake hinge at the top.
        for(int side=-1;side<=1;side+=2){
            float x=.863f*side;
            var floor=X388(x,Airbus380.PilotFloor+.008f,3.982f);
            CastPanel(0x242b33,floor,V(.663f,.016f,1.26f),Quaternion.identity,.007f);
            for(int j=-1;j<=1;j+=2){
                var heel=floor+V(.159f*j,.012f,.132f);
                Box(Edge388,heel,V(.178f,.012f,.704f));
                for(int k=-6;k<=6;k++)Box(Seal388,heel+V(.012f*k,.008f,0),V(.006f,.003f,.664f));
                var foot=heel+V(0,.162f,.171f);
                var q=Quaternion.Euler(24,0,0);
                Rod(Steel,foot+V(0,-.049f,.059f),foot+V(-j*.114f,.215f,.098f),.021f,15);
                CastPanel(Trim,foot,V(.133f,.227f,.041f),q,.012f);
                CastPanel(0x404953,foot+q*V(0,0,-.020f),V(.121f,.213f,.015f),q,.007f);
                for(int k=-6;k<=6;k++)Box(Edge388,foot+q*V(0,k*.015f,-.030f),V(.114f,.007f,.006f),q);
                Rod(Al,foot+q*V(-.074f,.098f,0),foot+q*V(.074f,.098f,0),.008f,13);
            }
            var mount=X388(x,.285f,3.51f);
            Box(Edge388,mount,V(.628f,.136f,.085f));
            for(int j=0;j<17;j++)
                Box(Seal388,mount+V(.032f*(j-8),0,-.045f),V(.016f,.074f,.009f));
            var coaming=X388(side*.782f,.909f,3.602f);
            for(int k=-1;k<=1;k+=2){
                var bulb=coaming+V(k*.208f,-.008f,0);
                Rod(Guard,bulb,bulb-Vector3.up*.014f,.034f,19);
                Rod(0xfff4cd,bulb-Vector3.up*.014f,bulb-Vector3.up*.017f,.022f,19);
            }
            var surround=X388(side*1.185f,.495f,4.051f);
            var frame=Quaternion.Euler(0,side*68,0);
            CastPanel(Edge388,surround,V(.157f,.226f,.040f),frame,.012f);
            for(int j=0;j<10;j++)
                Box(Glare388,surround+frame*V(0,j*.018f-.087f,-.022f),V(.132f,.008f,.010f),frame);
        }
        for(int side=-1;side<=1;side+=2){
            int i=side<0?0:1;
            var tray=X388(side*.866f,.401f,3.633f);
            var moving=writingTable388[i]=Begin("A380 OIT sliding keyboard "+(i+1),deck,tray);
            writingSheet=new KeySheet();
            void Key(Vector3 location,string name,float width,float size,int colour){
                int first=vertices.Count;
                CastPanel(colour,location,V(width,.009f,.032f),Quaternion.identity,.003f);
                Legend(name,location+V(0,.005f,0),size,Ink388,90);
                writingSheet.capacity=Mathf.Max(writingSheet.capacity,vertices.Count-first);
                ConsoleMotion.keys.Add(switches.Count,new Plunger{first=first,count=vertices.Count-first,
                    axis=Vector3.down*.0038f,sheet=writingSheet});
            }
            CastPanel(Edge388,tray+V(0,0,.169f),V(.548f,.044f,.362f),Quaternion.identity,.015f);
            CastPanel(Guard,tray+V(0,0,-.012f),V(.177f,.039f,.021f),Quaternion.identity,.009f);
            Legend("PULL",tray+V(0,0,-.024f),.012f,Ink388);
            Hot(Command.Panel388,"OIT keyboard tray",tray+V(0,0,-.02f),V(.201f,.063f,.032f),moving,i+6);
            for(int j=0;j<4;j++){
                string row=j==0?"1234567890":DeckSystems388.Rows[j-1];
                for(int k=0;k<row.Length;k++){
                    char c=row[k];
                    var cap=tray+V((k-(row.Length-1)*.5f)*.036f-.039f,.024f,.297f-j*.042f);
                    Key(cap,c.ToString(),.031f,.013f,Seal388);
                    Hot(Command.Key388,"Keyboard "+c,cap+V(0,.006f,0),V(.031f,.009f,.032f),moving,i*128+(j==0?26+c-'0':c-'A'));
                }
            }
            for(int k=0;k<4;k++){
                var cap=tray+V(.194f,.024f,.297f-k*.042f);
                string label=new[]{"INIT","NEXT","CLR","ENT"}[k];
                Key(cap,label,.062f,.010f,Key388);
                Hot(Command.Key388,"Keyboard "+label,cap+V(0,.006f,0),V(.062f,.009f,.032f),moving,128*i+new[]{40,39,37,38}[k]);
            }
            Box(Guard,tray+V(0,.022f,.084f),V(.146f,.004f,.083f));
            Box(Edge388,tray+V(0,.025f,.086f),V(.134f,.002f,.069f));
            Hot(Command.Panel388,"OIT page",tray+V(0,.026f,.086f),V(.134f,.008f,.068f),moving,10+i);
            Flush();writingSheet=null;
        }
    }

    internal bool Exposed388(Switch key)
    {
        if(!key.moving)return true;
        for(int i=0;i<2;i++)
            if(key.moving==writingTable388[i])return key.channel==6+i&&key.action==Command.Panel388||extension388[i]>.99f;
        return true;
    }
    void PoseTables388(float dt)
    {
        for(int i=0;i<2;i++){
            if(!writingTable388[i])continue;
            extension388[i]=Mathf.MoveTowards(extension388[i],systems388.Table[i]?1:0,dt*1.36f);
            writingTable388[i].localPosition=X388(i==0?-.866f:.866f,.401f,3.633f+.424f*Mathf.SmoothStep(0,1,extension388[i]));
        }
    }

    void Restraints388(Vector3 seat,int side)
    {
        var q=Quaternion.Euler(-9,0,0);
        var pan=new SeatCut{centre=seat+V(0,.408f,.076f),frame=Quaternion.Euler(-90,0,0),
            w=.241f,h=.251f,depth=.056f,corner=.056f,bus=true};
        var back=new SeatCut{centre=seat+V(0,.768f,-.188f),frame=q,
            w=.238f,h=.322f,depth=.061f,corner=.057f,back=true,bus=true};
        var head=new SeatCut{centre=seat+V(0,1.188f,-.227f),frame=q,
            w=.153f,h=.089f,depth=.062f,corner=.040f,head=true,bus=true};
        var shell=back.centre+q*V(0,0,-.072f);
        Upholstery(Edge388,shell,q,.514f,.733f,.067f,.056f,0,.076f);
        for(int k=-1;k<=1;k+=2){
            var post=seat+V(k*.078f,1.022f,-.277f);
            Rod(Steel,post,head.centre+V(k*.078f,0,-.049f),.011f,15);
            Rod(Bakelite,post+V(0,.055f,0),post+V(0,.089f,0),.015f,13);
            var lever=seat+V(k*.288f,.276f,-.061f);
            Rod(Guard,lever,lever+V(0,.126f,.236f),.017f,17);
            CastPanel(Bakelite,lever+V(0,.126f,.233f),V(.054f,.034f,.085f),Quaternion.identity,.014f);
            var pivot=seat+V(k*.31f,.641f,-.101f);
            Rod(Guard,pivot,pivot+V(k*.060f,0,0),.040f,22);
            Rod(Steel,pivot+V(k*.06f,0,0),pivot+V(k*.064f,0,0),.017f,18);
        }
        TailoredPad(pan);TailoredPad(back);TailoredPad(head);
        CrewHarness(back,pan,-1);CrewHarness(back,pan,1);
        var pocket=shell+q*V(0,-.05f,-.049f);
        CastPanel(0x354456,pocket,V(.37f,.251f,.035f),q,.015f);
        Box(Guard,pocket+q*V(0,.108f,-.018f),V(.352f,.023f,.009f),q);
        var adjust=shell+q*V(.147f*side,.163f,-.041f);
        Rod(Bakelite,adjust,adjust+q*V(0,0,-.031f),.032f,21);
        Rod(Trim,adjust+q*V(0,0,-.031f),adjust+q*V(0,0,-.034f),.024f,21);
    }
}
