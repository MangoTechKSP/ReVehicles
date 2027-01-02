using System;

// Original, periodic PCM generated at load. Independent inlet, mixed jet
// and reheat bands let the player hear the same airframe from either end.
internal static class ConcordeAcoustics
{
    internal const int Rate=24000;
    internal enum Layer { Compressor,Jet,Reheat,Cabin,Hydraulic,GearLock,Latch,Switch,Impact,Cushion,Vacuum,Call }
    internal static float[] Build(Layer layer)
    {
        bool transient=layer>=Layer.GearLock;
        int count=layer==Layer.Call?Rate:layer==Layer.Vacuum?Rate*49/20:layer==Layer.Cushion?Rate*3/5:layer==Layer.GearLock?Rate/3:layer==Layer.Latch?Rate/6:layer==Layer.Switch?Rate/16:layer==Layer.Impact?Rate:Rate*3;
        var result=new float[count];
        var noise=new float[count];
        uint seed=0x5930621u+3761u*(uint)layer;
        for(int i=0;i<count;i++){
            seed=unchecked(seed*1664525u+1013904223u);
            noise[i]=(float)((seed>>8)/8388608.0-1);
        }
        double bass=0,low=0,mid=0,flutter=0;
        for(int i=0;i<count*2;i++){
            int index=i%count;
            double n=noise[index],t=(double)index/Rate;
            bass+=.018*(n-bass);
            low+=.084*(n-low);
            mid+=.314*(n-mid);
            if(i<count)continue;
            double sin(double f)=>Math.Sin(t*2*Math.PI*f);
            double value;
            switch(layer){
                case Layer.Compressor:
                    double chorus=.36+.64*Math.Pow(sin(2),2);
                    value=.30*sin(106)+.075*sin(212)+.12*sin(1808)+.092*sin(1905)+.071*sin(3582)
                        +chorus*(.13*(mid-low)+.08*(n-mid));
                    break;
                case Layer.Jet:
                    value=.91*bass+.75*(low-bass)+.42*(mid-low)+.17*(n-mid)
                        +.072*sin(39)+.047*sin(73)+.019*sin(283);
                    break;
                case Layer.Reheat:
                    double pulses=.65+.35*Math.Pow(sin(13)+.40*sin(29),2);
                    value=pulses*(1.09*bass+.86*(low-bass)+.25*(mid-low))+.091*sin(47)+.057*sin(93);
                    break;
                case Layer.Cabin:
                    value=.25*sin(52)+.067*sin(156)+.047*sin(312)+.18*bass+.067*(low-bass);
                    break;
                case Layer.Hydraulic:
                    value=.19*sin(99)+.11*sin(297)+.066*sin(594)+.07*(mid-low);
                    break;
                case Layer.GearLock:
                    double second=Math.Max(0,t-.084);
                    value=Math.Exp(-24*t)*(.43*sin(86)+.29*sin(193)+.37*(mid-low));
                    if(t>.084)value+=Math.Exp(-34*second)*(.22*sin(167)+.15*sin(439)+.08*n);
                    break;
                case Layer.Latch:
                    value=Math.Exp(-41*t)*(.33*sin(185)+.19*sin(493)+.31*(mid-low));
                    break;
                case Layer.Call:
                    value=Math.Min(1,t*90)*Math.Exp(-4.8*t)*(.53*sin(725)+.19*sin(1453)+.08*sin(2221));
                    break;
                case Layer.Vacuum:
                    // Latch, water rinse, pressure transient and a closing clack.
                    double vacuum=t-.57,gate=t-1.69;
                    double flow=Math.Max(0,Math.Min(1,Math.Min(vacuum*21,-gate*10)));
                    flutter+=2*Math.PI*(128+43*flow+6*sin(7)+12*low)/Rate;
                    value=.38*Math.Exp(-44*t)*(n+sin(522))+
                        .21*(mid-bass)*Math.Min(1,t*18)*Math.Exp(-1.38*t)+
                        flow*(.62*(mid-low)+.71*low+.12*Math.Sin(flutter)+.087*(n-mid))+
                        (gate<0?0:Math.Exp(-30*gate)*(.43*sin(108)+.71*low)+
                            .38*Math.Exp(-6*gate)*(mid-bass));
                    break;
                case Layer.Cushion:
                    // Irregular valve flutter, a short pause and a final squeak.
                    double end=t>.414?1:0;
                    double rate=113-117*t+18*sin(6)+9*sin(17)+35*low+54*end;
                    flutter+=2*Math.PI*rate/Rate;
                    double flap=Math.Tanh(2.2*Math.Sin(flutter)+.46*Math.Sin(2*flutter));
                    double level=t<.414?Math.Min(1,(.399-t)*24):Math.Sin((t-.414)*Math.PI/.186)*.68;
                    value=Math.Max(0,level)*(.39*flap+.15*Math.Sin(3*flutter)+.64*(low-bass)+.15*(mid-low))
                        *(.81+.14*sin(11)+.05*sin(27));
                    break;
                case Layer.Impact:
                    value=Math.Exp(-11*t)*(.72*bass+.49*(mid-low)+.26*sin(68)+.15*sin(151))+
                        Math.Exp(-34*t)*(.41*(n-mid)+.16*sin(391))+
                        Math.Exp(-6*t)*(.13*sin(184)+.087*sin(349));
                    break;
                default:
                    value=Math.Exp(-89*t)*(.42*(mid-low)+.16*sin(512)+.045*sin(1870));
                    break;
            }
            if(transient)value*=Math.Min(1,Math.Min(t/.003,(count-index-1)/(Rate*.012)));
            result[index]=(float)Math.Max(-.86,Math.Min(.86,value));
        }
        return result;
    }
}
