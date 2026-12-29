using UnityEngine;

internal sealed partial class Jet
{
    int erCduIndex=-1;
    void ErSelectCheck(Command action)
    {
        int index=action==Command.ErChecklistLeft?0:1;
        int bit=1<<index;
        erCheckMask^=bit;
        if(erCduIndex<0)return;
        // A display showing the checklist must not transmit a clearance request.
        var key=switches[erCduIndex+index];
        bool open=(erCheckMask&bit)!=0;
        key.action=open?action:Command.Send;
        key.name=open?"Close takeoff check":"Request ATC clearance";
        switches[erCduIndex+index]=key;
    }

    void ErScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        screen(ErIsfd,.077f,.082f,1284,162,152,154,0);
        screen(ErSkidLamp,.08f,.021f,1063,257,62,24,0);
    }

    void ErReadouts(int feet,float pitch,float sin,float cos,int frequency)
    {
        // The late NG integrated standby unit has its own horizon scale and
        // airspeed/altitude tapes. It does not inherit flight director flags.
        const int cx=1360,cy=239;
        for(int y=-49;y<=49;y++)for(int x=-45;x<=45;x++){
            float elevation=y*cos-x*sin+pitch*2.2f;
            ink[(cy+y)*W+cx+x]=Mathf.Abs(elevation)<1?new Color32(246,239,215,255):
                elevation>0?new Color32(21,101,191,255):new Color32(131,79,31,255);
        }
        for(int i=-18;i<=18;i++){
            float d=(i*5-pitch)*2.2f;
            if(Mathf.Abs(d)>40)continue;
            float l=i%2==0?14:7;
            Trace(cx-d*sin-l*cos,cy+d*cos-l*sin,cx-d*sin+l*cos,cy+d*cos+l*sin,Cw);
        }
        for(int k=-3;k<=3;k++){
            float a=k*.174533f;
            Trace(cx+40*Mathf.Sin(a),cy+40*Mathf.Cos(a),cx+46*Mathf.Sin(a),cy+46*Mathf.Cos(a),Cw);
        }
        Fill(cx-26,cy-1,18,3,Ca);Fill(cx+9,cy-1,18,3,Ca);Fill(cx-2,cy-2,5,5,Ca);
        int eas=Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999);
        feet=Mathf.Clamp(feet,-9999,99999);
        for(int i=0;i<2;i++){
            int x=i==0?1286:1407;
            Fill(x,186,27,107,0x3c5064);
            for(int j=-3;j<=3;j++){
                int value=i==0?eas+10*j:feet+100*j;
                if(i==0&&value<0)continue;
                Fill(x+(i==0?21:0),cy+15*j,6,2,Cw);
                Word(x+(i==0?2:7),cy+15*j-2,value.ToString(),Cw);
            }
        }
        Fill(1285,231,31,17,Cb);Fill(1391,231,44,17,Cb);
        Word(1288,234,eas.ToString("000"),Cg,2);
        Word(1394,234,feet.ToString("0000"),Cg,2);
        Word(1288,300,"EAS",Cc,2);Word(1415,300,"FT",Cc,2);
        Word(1332,168,"ALT MSL",Cw,2);
        if(six)return;
        bool contact=skidLamp;
        Fill(1063,257,62,24,contact?0xffaa29:0x282419);
        Word(1076,266,"TAIL SKID",contact?Cb:0x8a7848);
        if(caution=="TAIL SKID")Word(336,19,"TAIL SKID",Ca,2);

        for(int i=0;i<2;i++){
            int y=80*i;
            if((erCheckMask&(1<<i))!=0)ErCheckPage(y);
            else{
                Word(1287,y+63,"737-900ER   COM 1",Cw,2);
                Word(1287,y+44,"CFM56-7B27",Cg,2);
                Word(1287,y+25,(frequency/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Cc,2);
                Word(1287,y+6,"REQUEST CLEARANCE",Cw,2);
            }
        }
    }

    void ErCheckPage(int y)
    {
        // This is an in-game status aid, not a real-world dispatch decision.
        // Show the actual flap angle rather than infer a runway-specific setting.
        Word(1287,y+65,"TAKEOFF CHECK",Cw,2);
        Trace(1287,y+61,1431,y+61,0x455365);
        // The narrower five-column panel font leaves a visible line gap
        // while keeping all six actual readings legible on one CDU page.
        void Label(int x,int baseline,string text,int color)
        {
            foreach(char c in text){
                int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?10+c-'A':-1;
                if(k>=0)for(int row=0;row<7;row++)
                    for(int col=0;col<5;col++)
                        if((stencil[k][row]&(16>>col))!=0)Fill(x+col,baseline+6-row,1,1,color);
                x+=6;
            }
        }
        void Row(int n,string name,string value,int color)
        {
            Label(1289,y+52-10*n,name,Cw);
            Label(1432-6*value.Length,y+52-10*n,value,color);
        }
        bool open=indicatedDoor>.01f;
        if(individualEntries)for(int i=0;i<4;i++)open|=entryTravel[i]>.01f;
        bool gearDown=indicatedGear>=.999f;
        Row(0,"DOORS",open?"OPEN":"CLOSED",open?Ca:Cg);
        Row(1,"GEAR",gearDown?"DOWN":indicatedGear<=.001f?"UP":"TRANSIT",gearDown?Cg:Ca);
        int slot=FlapSelector<0?Mathf.RoundToInt(JetModel.FlapPosition(indicatedFlaps,false)*8):Mathf.Min(8,FlapSelector);
        bool transit=Mathf.Abs(JetModel.FlapTarget(slot)-indicatedFlaps)>.001f;
        Row(2,"FLAPS",transit?"TRANSIT":JetModel.Positions[slot],transit||slot==0?Ca:Cc);
        Row(3,"SPEED BRAKE",indicatedSpoilers>.01f?"EXTENDED":"DOWN",indicatedSpoilers>.01f?Ca:Cg);
        Row(4,"FUEL LEVERS",enginesOn?"IDLE":"CUTOFF",enginesOn?Cg:Ca);
        Row(5,"PARK BRAKE",parked?"SET":"RELEASED",parked?Ca:Cg);
    }
}
