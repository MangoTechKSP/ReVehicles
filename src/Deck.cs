using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    internal enum Command { Gear, FlapDown, FlapUp, Spoilers, Engine, Door, RadioDown, RadioUp, Send, Panel, Lights, Brake, AP, Speed, Altitude, Heading }
    internal struct Switch
    {
        internal Command action;
        internal string name;
        internal Vector3 center, half;
    }
    internal readonly List<Switch> switches=new List<Switch>();
    readonly Transform[] yokes=new Transform[2];
    Transform quadrant,flapLever,brakeLever,gearLever;
    const int Slate=0x4e5966, Trim=0x7c858c, Bakelite=0x191d23, Knob=0xd6d3bd, Annun=0x70eac2;
    void Hot(Command action,string name,Vector3 p,Vector3 size)
    {
        switches.Add(new Switch{action=action,name=name,center=p,half=size*.5f});
    }
    void Dial(float x,float y,float z,float r,int col=Knob)
    {
        var p=V(x,y,z);
        Rod(Bakelite,p,p-V(0,0,.008f),r*1.29f,16);
        Rod(col,p-V(0,0,.008f),p-V(0,0,.028f),r,12);
        Box(Dark,p+V(.001f,r*.47f,-.029f),V(.002f,r,.002f));
    }
    void FlightDeck()
    {
        var shell=cabin;
        Box(0x393e46,V(0,-.51f,17.4f),V(2.55f,.06f,3.06f));
        Box(0x343a41,V(0,.095f,18.34f),V(2.26f,.76f,.32f));
        Box(Slate,V(0,.154f,18.194f),V(1.97f,.55f,.075f));
        Box(Bakelite,V(0,.478f,18.275f),V(1.99f,.106f,.52f));
        Box(0x14191d,V(0,.542f,18.225f),V(1.79f,.024f,.48f));
        // Mode control strip and twin EFIS panels.
        Box(Trim,V(0,.468f,18.001f),V(.765f,.115f,.052f));
        for(int i=-2;i<=2;i++){
            float x=i*.148f;
            Box(Bakelite,V(x,.494f,17.973f),V(.087f,.031f,.012f));
            Dial(x,.444f,17.971f,.019f);
            for(int j=-1;j<=1;j+=2){
                Box(0x25292c,V(x+j*.051f,.444f,17.962f),V(.028f,.029f,.021f));
                Box(j==1?Annun:Al,V(x+j*.051f,.452f,17.95f),V(.018f,.003f,.002f));
            }
        }
        Hot(Command.Heading,"Selected heading",V(0,.463f,17.948f),V(.13f,.115f,.055f));
        Hot(Command.Speed,"Selected speed",V(-.148f,.463f,17.948f),V(.13f,.115f,.055f));
        Hot(Command.Altitude,"Selected altitude",V(.148f,.463f,17.948f),V(.13f,.115f,.055f));
        Hot(Command.AP,"CMD  |  Autopilot",V(.296f,.463f,17.948f),V(.13f,.115f,.055f));
        Hot(Command.Panel,"Flight deck controls",V(-.296f,.463f,17.948f),V(.13f,.115f,.055f));
        Hot(Command.RadioDown,"COM 1  -25 kHz",V(-.49f,.475f,17.957f),V(.167f,.1f,.056f));
        Hot(Command.RadioUp,"COM 1  +25 kHz",V(.49f,.475f,17.957f),V(.167f,.1f,.056f));
        for(int s=-1;s<=1;s+=2){
            float x=s*.52f;
            CabinSeat(x,17.4f,.506f,true);
            Box(Slate,V(.492f*s,.472f,18.013f),V(.208f,.113f,.07f));
            for(int j=-1;j<=1;j++){
                Dial(.492f*s+j*.063f,.481f,17.976f,.015f);
                for(int k=0;k<2;k++)Box(Dark,V(.492f*s+j*.063f+k*.027f-.014f,.434f,17.967f),V(.022f,.015f,.013f));
            }
            for(int j=0;j<2;j++){
                float xc=s*(.268f+.416f*j);
                Box(0x606974,V(xc,.205f,18.14f),V(.413f,.348f,.061f));
                Box(0x14191d,V(xc,.205f,18.106f),V(.392f,.301f,.012f));
                for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                    Rod(Dark,V(xc+.19f*a,.205f+.161f*b,18.11f),V(xc+.19f*a,.205f+.161f*b,18.104f),.004f,8);
                Dial(xc-.148f,.045f,18.105f,.008f,Dark);
                var warn=V(s*(.684f+.054f*j),.466f,18.001f);
                Box(Dark,warn,V(.053f,.05f,.033f));
                Box(j==0?0xb03c18:0x8a1f23,warn-Vector3.forward*.019f,V(.043f,.036f,.014f));
            }
            Box(Slate,V(1.104f*s,.036f,17.973f),V(.32f,.69f,.68f),Quaternion.Euler(0,27*s,0));
            Box(0x343941,V(1.174f*s,.287f,17.35f),V(.32f,.17f,1.36f));
            for(int j=0;j<6;j++)Dial((.42f+.088f*j)*s,-.034f,18.13f,.013f);
            for(int j=-1;j<=1;j+=2){
                Box(Dark,V(x+j*.106f,-.298f,18.029f),V(.153f,.116f,.071f),Quaternion.Euler(-21,0,0));
                for(int k=0;k<5;k++)Box(Steel,V(x+j*.106f,-.34f+.019f*k,17.982f+.007f*k),V(.131f,.005f,.01f));
            }
        }
        // Standby stack, gear annunciators and braking selector.
        Box(Slate,V(0,.196f,18.104f),V(.115f,.347f,.041f));
        Box(Bakelite,V(0,.322f,18.079f),V(.1f,.098f,.026f));
        for(int j=-1;j<=1;j++)Box(Annun,V(j*.029f,.227f+(j==0?.028f:0),18.075f),V(.022f,.015f,.014f));
        Box(Bakelite,V(.018f,.128f,18.07f),V(.028f,.119f,.024f));
        Dial(-.027f,.148f,18.079f,.014f);
        // Angled control display units flank the thrust pedestal.
        Box(0x343942,V(0,-.195f,17.576f),V(.416f,.57f,1.25f));
        Box(Slate,V(0,.061f,17.548f),V(.433f,.105f,.64f));
        for(int s=-1;s<=1;s+=2){
            float x=.302f*s;
            var tilt=Quaternion.Euler(50,0,0);
            var p=V(x,-.04f,17.967f);
            Box(Slate,p,V(.218f,.31f,.053f),tilt);
            Box(Bakelite,p+tilt*V(0,.071f,-.033f),V(.16f,.119f,.015f),tilt);
            for(int r=0;r<6;r++){
                for(int col=-3;col<=3;col++){
                    Vector3 key=p+tilt*V(.026f*col,-.018f-.023f*r,-.033f);
                    Box(r<2?0x424850:Bakelite,key,V(.022f,.019f,.016f),tilt);
                    Box(Al,key+tilt*V(0,0,-.009f),V(.007f,.003f,.002f),tilt);
                }
                for(int k=-1;k<=1;k+=2)Box(Dark,p+tilt*V(k*.092f,.117f-r*.018f,-.032f),V(.015f,.01f,.017f),tilt);
            }
            var wheel=V(.168f*s,.08f,17.619f);
            Rod(Rubber,wheel,wheel+V(.031f*s,0,0),.15f,40);
            Rod(Slate,wheel,wheel+V(.036f*s,0,0),.084f,28);
            for(int k=0;k<6;k++){
                float a=k*Tau/6;
                Box(White,wheel+V(s*.017f,.15f*Mathf.Cos(a),.15f*Mathf.Sin(a)),V(.025f,.005f,.038f),Quaternion.Euler(a*57.296f,0,0));
            }
        }
        var overhead=V(0,1.215f,17.298f);
        Box(Slate,overhead,V(.76f,.104f,1.24f));
        for(int col=-3;col<=3;col++)for(int row=0;row<9;row++){
            var p=overhead+V(col*.104f,-.056f,.512f-row*.129f);
            Box(0x343b45,p,V(.097f,.014f,.122f));
            for(int k=-1;k<=1;k+=2){
                var q=p+V(k*.021f,-.008f,.018f);
                Rod(Dark,q,q-Vector3.up*.012f,.012f,8);
                Rod(Knob,q-Vector3.up*.009f,q+V(0,-.037f,.008f),.006f,8);
                Box(row%3==0?Annun:Steel,p+V(k*.023f,-.009f,-.029f),V(.031f,.006f,.014f));
            }
        }
        Hot(Command.Lights,"Cabin lighting",V(-.208f,1.126f,17.81f),V(.099f,.08f,.123f));
        Hot(Command.Door,"Boarding doors",V(0,1.126f,17.81f),V(.099f,.08f,.123f));
        Hot(Command.Engine,"Engine start / cutoff",V(.208f,1.126f,17.81f),V(.099f,.08f,.123f));
        Hot(Command.Send,"Request ATC clearance",V(-.302f,-.024f,17.926f),V(.224f,.202f,.164f));
        Hot(Command.Brake,"Parking brake",V(-.121f,.137f,17.432f),V(.065f,.077f,.075f));
        Rod(0xb63427,V(-.12f,.111f,17.43f),V(-.12f,.161f,17.43f),.019f);
        AddScreens(shell);
    }
    void DeckMotion()
    {
        Transform shell=root.Find("Cabin");
        for(int i=0;i<2;i++){
            float x=i==0?-.52f:.52f;
            var hub=V(x,.129f,17.837f);
            Begin("Control column",shell,Vector3.zero);
            Rod(Slate,V(x,-.48f,17.96f),hub,.047f,16);
            yokes[i]=Begin("Control wheel",shell,hub);
            Rod(Bakelite,hub-V(.13f,0,0),hub+V(.13f,0,0),.023f,16);
            Box(Bakelite,hub+V(0,.022f,-.016f),V(.109f,.11f,.066f));
            Box(0x51555c,hub+V(0,.018f,-.053f),V(.08f,.052f,.009f));
            for(int s=-1;s<=1;s+=2){
                Vector3 a=hub+V(.129f*s,0,0),b=hub+V(.184f*s,.052f,0),c=hub+V(.162f*s,.185f,-.015f);
                Rod(Bakelite,a,b,.024f);Rod(Bakelite,b,c,.023f);
                Ball(Bakelite,c,V(.031f,.033f,.033f));
                Box(0xa42526,c+V(.023f*s,.003f,-.019f),V(.023f,.018f,.016f));
            }
        }
        var pivot=V(0,.115f,17.64f);
        quadrant=Begin("Thrust levers",shell,pivot);
        for(int s=-1;s<=1;s+=2){
            Rod(Al,pivot+V(.027f*s,0,0),pivot+V(.027f*s,.154f,0),.014f);
            Rod(Knob,pivot+V(.006f*s,.156f,0),pivot+V(.088f*s,.156f,0),.027f);
            Rod(Dark,pivot+V(.026f*s,.12f,.005f),pivot+V(.026f*s,.194f,.052f),.01f);
        }
        flapLever=Begin("Flap detent",shell,pivot+V(.117f,0,0));
        Rod(Steel,pivot+V(.117f,0,0),pivot+V(.117f,.126f,0),.011f);
        Box(Knob,pivot+V(.117f,.135f,0),V(.058f,.033f,.049f));
        brakeLever=Begin("Speedbrake",shell,pivot-V(.115f,0,0));
        Rod(Al,pivot-V(.115f,0,0),pivot+V(-.115f,.145f,0),.008f);
        Box(Knob,pivot+V(-.115f,.145f,0),V(.044f,.049f,.028f));
        gearLever=Begin("Undercarriage selector",shell,V(.018f,.154f,18.07f));
        Rod(Al,V(.018f,.154f,18.07f),V(.018f,.154f,18.003f),.009f);
        Rod(Dark,V(-.004f,.154f,18.003f),V(.04f,.154f,18.003f),.023f,16);
        Hot(Command.Gear,"Landing gear",V(.017f,.154f,18.02f),V(.075f,.15f,.083f));
        Hot(Command.Spoilers,"Speedbrake",pivot+V(-.117f,.099f,0),V(.065f,.19f,.27f));
        Hot(Command.FlapDown,"Extend flaps",pivot+V(.117f,.098f,-.076f),V(.081f,.19f,.15f));
        Hot(Command.FlapUp,"Retract flaps",pivot+V(.117f,.098f,.076f),V(.081f,.19f,.15f));
    }
}