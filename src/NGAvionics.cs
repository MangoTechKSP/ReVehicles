using UnityEngine;

internal sealed partial class Jet
{
    // Both pilot stations use the same flight and navigation inputs. Reuse
    // the two atlas tiles and allocate the freed right PFD to the lower DU.
    void NGScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            screen(V(s*NGOut,NGRow,NGFace),.238f,.226f,0,0,320,240,0);
            screen(V(s*NGIn,NGRow,NGFace),.238f,.226f,640,0,320,240,0);
            screen(V(.87f*s,.286f,18.087f),.071f,.026f,1183,248,94,36,0);
        }
        screen(V(0,NGRow,NGFace),.238f,.206f,320,0,320,240,0);
        screen(NGLower(0,0,.043f),.21f,.191f,960,0,320,240,NGTilt);
        screen(V(NGStandbyX,.261f,18.081f),.082f,.071f,96,72,128,123,0);
        screen(V(NGStandbyX,.132f,18.084f),.066f,.066f,1110,248,64,64,0);
        for(int i=-1;i<=1;i++)screen(NGGearLight(i),.024f,.014f,607,245,60,27,0);
    }

    void NGInstruments(float n1,int knots,int feet,string hdg)
    {
        // Primary engine indications: the single simulated spool supplies
        // both engines. No assumed exhaust temperature or fuel quantity.
        Word(331,218,"CFM56-7B",Cw,2);
        Word(542,218,enginesOn?"ENG RUN":"CUTOFF",enginesOn?Cg:Ca,2);
        Word(472,177,"N1",Cw,2);
        for(int i=0;i<2;i++){
            int x=399+162*i;
            float start=.78f*Mathf.PI,scale=1.54f*Mathf.PI;
            Arc(x,157,49,start-scale,start,Cw);
            for(int j=0;j<=10;j++){
                float a=start-scale*j*.1f;
                Trace(x+43*Mathf.Cos(a),157+43*Mathf.Sin(a),x+49*Mathf.Cos(a),157+49*Mathf.Sin(a),j==10?Ca:Cw);
            }
            float needle=start-scale*Mathf.Clamp01(n1);
            Trace(x,157,x+42*Mathf.Cos(needle),157+42*Mathf.Sin(needle),Cg);
            Fill(x-29,111,58,20,0x344457);
            Word(x-22,116,(n1*100).ToString("F1",System.Globalization.CultureInfo.InvariantCulture),Cw,2);
        }
        Trace(335,96,625,96,0x536273);
        Word(336,73,"FLAPS",Cw,2);
        Word(406,73,Mathf.RoundToInt(JetModel.FlapPosition(indicatedFlaps,true)).ToString(),Cg,2);
        Word(495,73,"SPEED BRK",Cw,2);
        Word(584,73,indicatedSpoilers>.03f?"EXT":"DN",indicatedSpoilers>.03f?Ca:Cg,2);
        bool travel=indicatedGear>.001f&&indicatedGear<.999f;
        Word(336,48,"GEAR",Cw,2);
        Word(406,48,travel?"TRANS":indicatedGear>.5f?"DOWN":"UP",travel?Ca:Cg,2);
        if(parked)Word(495,48,"PARK BRAKE",Ca,2);
        if(caution=="STALL"||caution=="GEAR")Word(336,19,caution,caution=="STALL"?0xff3923:Ca,2);
        if(indicatedDoor>.01f)Word(495,19,"DOOR OPEN",Ca,2);

        // The SYS page tracks the existing animated 737 mechanisms. During
        // first assembly the display mesh precedes the control transforms.
        var attitude=yokes[0]?yokes[0].localEulerAngles:Vector3.zero;
        float roll=-Mathf.DeltaAngle(0,attitude.z)/76;
        float pitch=Mathf.DeltaAngle(0,attitude.x)/10;
        float yaw=rudder?-Mathf.Asin(Mathf.Clamp(rudder.localRotation.y/.9763f,-1,1))*Mathf.Rad2Deg/13:0;
        Word(1062,215,"FLT CONTROLS",Cw,2);
        Trace(1045,207,1193,207,Cw);
        for(int s=-1;s<=1;s+=2){
            int x=1120+s*112;
            Word(x-14,181,"AIL",Cw,2);
            NGTravelScale(x,134,s*roll);
            Word(x-19,69,"SPLR",Cw,2);
            Fill(x-7,24,15,34,0x344457);
            Fill(x-6,24,13,Mathf.RoundToInt(34*Mathf.Clamp01(indicatedSpoilers)),Cg);
            NGTravelScale(1120+s*25,134,pitch);
        }
        Word(1104,181,"ELEV",Cw,2);
        Word(1096,68,"RUDDER",Cw,2);
        Trace(1052,41,1188,41,Cw);
        for(int j=-2;j<=2;j++)Trace(1120+j*34,36,1120+j*34,46,Cw);
        int r=1120+Mathf.RoundToInt(66*Mathf.Clamp(yaw,-1,1));
        Trace(r,42,r-6,53,Cg);Trace(r,42,r+6,53,Cg);
        Word(1050,12,"GS "+knots,Cc,2);
        Word(1134,12,"FT "+feet,Cc,2);

        // Standby heading card and paired elapsed-time windows. Keep these
        // inside the unused upper-right strip of the common 1280x320 atlas.
        const int cx=1142,cy=280;
        Arc(cx,cy,29,0,Tau,Cw);
        for(int j=0;j<12;j++){
            float a=Tau*j/12;
            Trace(cx+23*Mathf.Sin(a),cy+23*Mathf.Cos(a),cx+28*Mathf.Sin(a),cy+28*Mathf.Cos(a),Cw);
        }
        Word(cx-11,cy-5,hdg,Cw,2);
        int seconds=(int)Time.timeSinceLevelLoad;
        Word(1195,259,(seconds/60%100).ToString("00")+" "+(seconds%60).ToString("00"),Cw,3);
        Fill(1221,262,3,3,Cw);Fill(1221,270,3,3,Cw);
    }

    void NGTravelScale(int x,int y,float input)
    {
        Trace(x,y-33,x,y+33,Cw);
        for(int j=-1;j<=1;j++)Trace(x-7,y+33*j,x+7,y+33*j,Cw);
        int h=y+Mathf.RoundToInt(32*Mathf.Clamp(input,-1,1));
        Trace(x+1,h,x+11,h+5,Cg);Trace(x+1,h,x+11,h-5,Cg);
    }
}
