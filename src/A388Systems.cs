using System;
using System.Globalization;

// Independent entry and display settings for the two pilots. This has no
// hydraulic, electrical, airframe or engine assumptions.
internal abstract class AirbusFlightEntry
{
    internal static readonly string[] Shortcuts={"INIT","F-PLN","PERF","POS","FCU"};
    internal static readonly string[] Rows={"QWERTYUIOP","ASDFGHJKL","ZXCVBNM"};
    internal static readonly int[] Ranges={10,20,40,80,160,320,640};
    internal sealed class Station
    {
        internal int Baro=1013,Range=2,Mode=1,Page,Field,Oit,Clock;
        internal bool Standard,Director=true,Profile=true;
        internal float Time;
        internal readonly int[] Bright={10,10,10,9};
        internal string Input="",Radio="",Error="";
        internal void ChangePage(int page){Page=page;Field=0;Input="";Error="";}
        internal void Next(int sign){Field=(Field+sign+3)%3;Input="";Error="";}
        internal void Rotate(int channel,int sign){
            if(channel<2){Standard=false;Baro=Math.Max(745,Math.Min(1100,Baro+sign));}
            else if(channel<4)Mode=(Mode+3+sign)%3;
            else if(channel>=18)Next(sign);
            else if(channel>=16)Range=Math.Max(0,Math.Min(Ranges.Length-1,Range+sign));
            else Bright[channel%4]=Math.Max(0,Math.Min(10,Bright[channel%4]+sign));
        }
    }

    internal readonly Station[] Pilot={new Station(),new Station()};
    internal readonly string[] Route={"","",""};
    // Returns 1 for a VHF transfer and 2..4 for explicit FCU backup entries.
    internal int Key(int channel,bool active,out int value)
    {
        int key=channel%128;
        var s=Pilot[channel/128];
        value=0;s.Error="";
        if(key>=64){
            int n=key-64;
            if(n==9)s.Radio="";
            else if(n==11){
                if(s.Radio.Length!=6||!int.TryParse(s.Radio,out value)||value<118000||value>136975||value%25!=0)
                    s.Error="VHF FORMAT";
                else{s.Radio="";return 1;}
            }else if(s.Radio.Length<6)s.Radio+=(n==10?0:n+1).ToString(CultureInfo.InvariantCulture);
            return 0;
        }
        if(key>=40){s.ChangePage(key-40);return 0;}
        if(key==39){s.Next(1);return 0;}
        if(key==37){if(s.Input.Length>0)s.Input=s.Input.Substring(0,s.Input.Length-1);return 0;}
        if(key<37){
            if(s.Input.Length<8)s.Input+=key<26?(char)('A'+key):key<36?(char)('0'+key-26):'.';
            return 0;
        }
        if(s.Page==0){
            if(s.Input.Length==0||s.Input.Contains(".")||s.Field>0&&(s.Input.Length!=4||!Letters(s.Input)))
                s.Error="FORMAT ERROR";
            else{Route[s.Field]=s.Input;s.Next(1);}
        }else if(s.Page==4){
            if(!active)s.Error="AP OFF";
            else if(!int.TryParse(s.Input,out value)||(s.Field==0?(value<50||value>600):s.Field==1?value>359:value<150||value>41000))
                s.Error="OUT OF RANGE";
            else{s.Input="";return 2+s.Field;}
        }else s.Error="READ ONLY";
        return 0;
    }
    static bool Letters(string value){
        foreach(char c in value)if(c<'A'||c>'Z')return false;
        return true;
    }
}


// Reduced-order flight-deck services. No Unity objects, keyboard polling or
// system clock. The flight controller owns one instance for the entire part.
internal sealed class DeckSystems388 : AirbusFlightEntry
{
    internal static readonly string[] PageNames={"ENG","BLEED","PRESS","ELEC AC","ELEC DC","HYD","FUEL","AIR","DOOR","WHEEL","F/CTL","STS","CRUISE","APU","COND"};
    internal int Page=10,Ap=1;
    internal readonly bool[] Table=new bool[2];
    internal bool AutoThrust=true,Check,Config,Ground,Test,Accepted=false;
    internal float Clock,AuxSpeed,CabinAltitude,Green,Yellow;
    internal readonly int[] Lighting={4,5,7};
    internal readonly bool[] Light=new bool[9];
    internal readonly bool[] On=new bool[64];
    internal int Running,Generators,Bleeds,FireMask;
    internal bool GroundSupply=>Ground&&(On[8]&&On[9]||On[10]&&On[11]);
    internal bool Available=>AuxSpeed>=.95f&&On[12]&&On[13];
    internal bool Auxiliary=>Available&&On[14];
    internal bool Ac=>Generators!=0||GroundSupply||Auxiliary;
    internal bool Essential=>Ac||On[0]||On[1]||On[2];
    internal bool Air=>Bleeds!=0||Available&&On[15];
    internal bool Packs=>Air&&(On[16]||On[17]);
    internal bool FlightReady=>Ac&&(Green>.36f||Yellow>.36f);
    internal int Inhibited{
        get{
            int mask=FireMask;
            bool shared=false;
            for(int i=0;i<4;i++)shared|=On[36+i]&&(On[20+i]||On[24+i]);
            for(int i=0;i<4;i++)if(!(On[20+i]||On[24+i]||On[36+i]&&shared))mask|=1<<i;
            return mask;
        }
    }
    internal DeckSystems388(){
        for(int i=0;i<12;i++)On[i]=true;
        for(int i=14;i<36;i++)On[i]=true;
        On[15]=On[18]=On[19]=false;
    }
    internal void Switch(int id)
    {
        if(id==13){
            if(On[12]&&(On[3]||Ac))On[13]=true;
        }else if(id>=40&&id<=43){
            // Guard opens first. A second selection operates the shutoff.
            int mask=1<<(id-40);
            if((FireMask&mask)!=0){FireMask&=~mask;On[id]=false;}
            else if(On[id])FireMask|=mask;
            else On[id]=true;
        }else if(id==44)Test=!Test;
        else{
            On[id]=!On[id];
            if(id==12&&!On[id])On[13]=false;
        }
    }
    static float Move(float value,float target,float delta)=>Math.Max(value-delta,Math.Min(value+delta,target));
    internal void Step(float dt,int turning,bool ground,float height,bool fuel)
    {
        Ground=ground;
        if(!fuel||!On[12])On[13]=false;
        AuxSpeed=Move(AuxSpeed,On[13]?1:0,dt/(On[13]?38:17));
        Running=turning&~Inhibited;
        Generators=Bleeds=0;
        int pumps=0;
        for(int i=0;i<4;i++)if((Running&(1<<i))!=0){
            if(On[4+i])Generators|=1<<i;
            if(On[32+i])Bleeds|=1<<i;
            if(On[28+i])pumps|=1<<i;
        }
        Green=Move(Green,(pumps&3)!=0||On[18]&&Ac?1:0,dt*.45f);
        Yellow=Move(Yellow,(pumps&12)!=0||On[19]&&Ac?1:0,dt*.45f);
        float outside=Math.Max(0,height);
        CabinAltitude=Move(CabinAltitude,Packs?Math.Min(2400,outside*.21f):outside,dt*(Packs?2.55f:23f));
        Clock+=dt;
        foreach(var s in Pilot)if(s.Clock==1)s.Time+=dt;
    }
    internal void Select(int channel){
        if(channel<2)Pilot[channel].Director=!Pilot[channel].Director;
        else if(channel<4)Pilot[channel-2].Standard=!Pilot[channel-2].Standard;
        else if(channel<6){
            var s=Pilot[channel-4];s.Clock=(s.Clock+1)%3;if(s.Clock==0)s.Time=0;
        }
        else if(channel==6||channel==7)Table[channel-6]=!Table[channel-6];
        else if(channel==8){Config=!Config;Check=false;}
        else if(channel==9){Check=!Check;Config=false;}
        else if(channel==12)Check=Config=false;
        else if(channel==10||channel==11){var s=Pilot[channel-10];s.Oit=(s.Oit+1)%3;}
        else if(channel>=20){
            var s=Pilot[(channel-20)/4];
            if(channel%4==3)s.Profile=!s.Profile;
            else s.Mode=channel%4;
        }
    }
    internal void Rotate(int channel,int sign)
    {
        if(channel>=4&&channel<=6){
            int k=channel-4;Lighting[k]=Math.Max(0,Math.Min(10,Lighting[k]+sign));
        }else Pilot[channel>=8&&channel<16?(channel-8)/4:channel%2].Rotate(channel,sign);
    }
}
