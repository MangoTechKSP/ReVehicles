using System;

// Aural cues for flight and configuration warnings. Original waveforms,
// independent of game assets and recordings. Times and timbres are estimates.
internal static class WarningSignal
{
    internal enum Cue { Silence, Shaker, Horn, Cricket, Chime, ConcordeBuzzer }
    internal const int Rate=24000;
    internal static Cue Select(string alert,bool airbus,bool active,bool muted,bool paused,bool concorde=false,bool a380=false)
    {
        if(!active||muted||paused)return Cue.Silence;
        if(a380&&(alert=="OVERSPEED"||alert=="CABIN ALT"||alert=="HYD PRESS"||alert=="ELEC"||
            alert=="ENG SHUTDOWN"||alert=="DOOR"||alert=="STRUCTURAL"))return Cue.Chime;
        if(concorde&&alert=="OVERSPEED")return Cue.ConcordeBuzzer;
        if(concorde&&(alert=="CABIN ALT"||alert=="HYD PRESS"||alert=="ELEC"||alert=="ENG SHUTDOWN"||
            alert=="AIR"||alert=="STRUCTURAL"))return Cue.Chime;
        if(alert=="STALL")return airbus?Cue.Cricket:Cue.Shaker;
        if(airbus&&(alert=="TYRE SPD"||alert=="GEAR VLO"||alert=="GEAR VLE"||alert=="FLAP VFE"))return Cue.Chime;
        if(alert=="GEAR")return airbus?Cue.Chime:Cue.Horn;
        if(alert=="VISOR"||alert=="NOSE")return Cue.Horn;
        return Cue.Silence;
    }
    static double Envelope(double time,double end,double fade)
    {
        double t=Math.Max(0,Math.Min(1,Math.Min(time,end-time)/fade));
        return t*t*(3-2*t);
    }
    internal static float[] Samples(Cue cue)
    {
        if(cue==Cue.Silence)return Array.Empty<float>();
        int size=cue==Cue.Shaker?Rate:cue==Cue.Horn?Rate/2:cue==Cue.Cricket?Rate*3/4:Rate;
        var samples=new float[size];
        uint seed=983154;
        double filtered=0;
        for(int i=0;i<size;i++){
            double t=(double)i/Rate,phase=t*2*Math.PI;
            double value;
            switch(cue){
                case Cue.Shaker:
                    // Rattle packets excite a noisy set of mechanical resonances.
                    seed=unchecked(1664525u*seed+1013904223u);
                    double noise=seed/2147483648.0-1;
                    filtered=.62*filtered+.38*noise;
                    double strike=Math.Exp(-4.1*(t*23%1));
                    value=(.26+.74*strike)*(.53*(noise-filtered)+.24*Math.Sin(phase*138)
                        +.16*Math.Sin(phase*391)+.11*Math.Sin(phase*736));
                    value*=Envelope(t,1,.002);
                    break;
                case Cue.Horn:
                    // A sustained horn with integral cycles across the loop boundary.
                    value=.52*Math.Sin(phase*420)+.16*Math.Sin(phase*840)+.09*Math.Sin(phase*1260);
                    break;
                case Cue.Cricket:
                    double local=t%.125;
                    value=t<.375?Envelope(local,.094,.009)*(.52*Math.Sin(phase*1256)+.11*Math.Sin(phase*2512)):0;
                    break;
                case Cue.ConcordeBuzzer:
                    double pulse=t%.25;
                    value=Envelope(pulse,.198,.007)*(.51*Math.Sin(phase*613)+.19*Math.Sin(phase*1226)+.09*Math.Sin(phase*1839));
                    break;
                default:
                    double age=t%.5;
                    value=Envelope(age,.395,.012)*Math.Exp(-4.4*age)*(.61*Math.Sin(phase*832)+.11*Math.Sin(phase*1678));
                    break;
            }
            samples[i]=(float)Math.Max(-.89,Math.Min(.89,value));
        }
        if(cue==Cue.Shaker){
            // The impacts modulate the resonances and can bias the sample
            // mean. Remove that DC component without losing the end fades.
            double sum=0,weight=0;
            for(int i=0;i<size;i++){
                sum+=samples[i];
                weight+=Envelope((double)i/Rate,1,.002);
            }
            double dc=sum/weight;
            for(int i=0;i<size;i++)samples[i]-=(float)(dc*Envelope((double)i/Rate,1,.002));
        }
        return samples;
    }
}
