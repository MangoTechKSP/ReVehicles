using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool jumbo=>type==Airliner.B744||intercontinental;
    internal bool intercontinental=>type==Airliner.B748;
    float JumboZ(float station)=>JumboDatum-(intercontinental?Intercontinental.Station(station):station);
    internal readonly float[] jumboN1=new float[4],jumboFlow=new float[4];
    internal int jumboLever,jumboCutoff;
    internal float jumboMach,jumboFuelKg;
    static readonly float[] jumboExits={9.50f,18.80f,30.61f,40.74f,55.14f};
    Vector3 JumboSide(int s,float d,float y,float inset=0)
    {
        var a=new JumboSection(d);
        y=Mathf.Clamp(y,a.low,a.top);
        float w=a.Half(y);
        return V(s*w*(1-inset/Mathf.Max(.01f,a.r)),y-inset*(y-a.c)/(y<a.c?a.c-a.low:a.top-a.c),JumboZ(d));
    }
    static float JumboSill(float d,JumboSection section)=>
        Mathf.Lerp(section.c,-.48f,Mathf.InverseLerp(.60f,1.64f,d)*Mathf.InverseLerp(61.5f,59.4f,d));

    // Build identical glass openings in the pressure skin and in its trim.
    // The reveal bridges them without an opaque surface across the pane.
    void JumboAperture(int s,float d,float y,float w,float h)
    {
        Vector3 At(int i,float dx,float dy,float depth){
            float a=Tau*i/24f;
            float u=Mathf.Cos(a),v=Mathf.Sin(a);
            float k=1/Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));
            if(dx==0)return JumboSide(s,d+u*w*k,y+v*h*k,depth);
            return JumboSide(s,d+dx*Mathf.Sign(u)*Mathf.Pow(Mathf.Abs(u),.62f),
                y+dy*Mathf.Sign(v)*Mathf.Pow(Mathf.Abs(v),.62f),depth);
        }
        for(int i=0;i<24;i++){
            void Ring(int key,float l,float m,float z,float r,float t,float q,bool inside){
                var a=At(i,l,m,z);var b=At(i+1,l,m,z);var c=At(i+1,r,t,q);var e=At(i,r,t,q);
                if((s>0)!=inside)Panel(key,a,b,c,e);else Panel(key,e,c,b,a);
            }
            Ring(SkinPaint,0,0,0,.158f,.229f,-.002f,false);
            Ring(Al,.158f,.229f,-.002f,.148f,.217f,-.006f,false);
            Ring(Rubber,.148f,.217f,-.006f,.141f,.202f,.013f,false);
            Ring(0xe2e0d7,0,0,.097f,.152f,.218f,.135f,true);
            Ring(0xb9bdc3,.152f,.218f,.135f,.141f,.202f,.013f,true);
            // Dark exterior glazing only. Preserve a clear view from inside.
            Ring(PassengerGlazing,.141f,.202f,.013f,.0001f,.0001f,.019f,false);
        }
    }

    void JumboBody()
    {
        var stations=new SortedSet<float>{0,69.85f};
        for(int i=0;i<jumboProfile.GetLength(0);i++)stations.Add(jumboProfile[i,0]);
        foreach(float z in new[]{26.88f,31.84f,2.25f,4.78f,-4.63f,1.68f})stations.Add(JumboDatum-z);
        for(int i=1;i<175;i++)stations.Add(i*.399f);
        var lower=new List<float>();var upper=new List<float>();
        void Range(List<float> list,float start,int count,float pitch=.508f){
            for(int i=0;i<count;i++)list.Add(start+i*pitch);
        }
        Range(lower,3.51f,10);Range(lower,11.87f,12);
        Range(lower,22.48f,15);Range(lower,31.82f,16);
        Range(lower,42.79f,22);Range(lower,56.34f,3);
        Range(upper,9.94f,9);Range(upper,16.70f,9);

        if(intercontinental){
            lower.Clear();
            upper.Clear();
            for(int d=0;d<5;d++){
                float a=Intercontinental.Door(d)+.89f;
                float b=d==4?64.9f:Intercontinental.Door(d+1)-.90f;
                for(float p=a;p<=b;p+=.528f)lower.Add(Intercontinental.ReferenceStation(p));
            }
            Range(lower,3.51f,10);
            for(float p=10.15f;p<=25.91f;p+=.531f){
                if(Mathf.Abs(p-Intercontinental.Station(15.45f))>.80f)
                    upper.Add(Intercontinental.ReferenceStation(p));
            }
        }
        foreach(var set in new[]{upper,lower})foreach(float p in set){stations.Add(p-.198f);stations.Add(p+.198f);}
        foreach(float p in jumboExits){stations.Add(p-.535f);stations.Add(p+.535f);}
        stations.Add(14.96f);stations.Add(15.94f);
        foreach(float p in new[]{4.48f,5.65f,5.84f,6.67f,7.56f})stations.Add(p);
        DomeCuts(stations,.232f,.768f,1.45f,2.26f);
        float last=0;
        foreach(float end in stations){
            if(end-last<.0001f)continue;
            float start=last;last=end;
            float mid=(start+end)*.5f;
            int door=-1;
            for(int j=0;j<5;j++)if(Mathf.Abs(mid-jumboExits[j])<.535f)door=j;
            bool emergency=mid>14.96f&&mid<15.94f;
            bool window=lower.Exists(x=>Mathf.Abs(x-mid)<.198f);
            bool upstairs=upper.Exists(x=>Mathf.Abs(x-mid)<.198f);
            bool cockpit=mid>=4.48f&&mid<7.56f;
            int rings=start==0?9:mid<2?5:mid<8?3:mid>53?2:1;
            for(int s=-1;s<=1;s+=2){
                void Strip(float lowerY,float upperY,int n,int paint=SkinPaint){
                    var probe=new JumboSection(mid);
                    float from=Mathf.Max(JumboSill(mid,probe),lowerY);
                    if(upperY<=from||from>=probe.top+.05f)return;
                    Vector3 Point(float u,float v,float inset){
                        float d=NoseSample(start,end,u);var a=new JumboSection(d);
                        float m=Mathf.Max(JumboSill(d,a),lowerY);
                        float t=Mathf.Min(upperY,a.top);
                        float h=Mathf.Lerp(Mathf.Min(m,t),t,t>=a.top-.001f?Mathf.Sin(v*Mathf.PI*.5f):v);
                        return JumboSide(s,d,h,inset);
                    }
                    Grid(paint,rings,n,(u,v)=>ForebodyNormal(s,NoseSample(start,end,u),Point(u,v,0)),s<0);
                    if(mid>1.71f&&mid<59.7f)
                        Grid(0xd8d9d6,rings,n,(u,v)=>Point(u,v,.097f),s>0);
                }
                if(door<0){
                    Strip(-1,.232f,4);
                    if(!window)Strip(.232f,.768f,3);
                    Strip(.768f,1.45f,4);
                }
                Strip(1.45f,2.26f,5);
                if(cockpit){
                    Strip(2.26f,2.966f,4);
                    // The glazing includes the brow and sill fairings.
                }else if(!emergency){
                    Strip(2.26f,2.972f,5);
                    if(!upstairs)Strip(2.972f,3.508f,5);
                    Strip(3.508f,6,9);
                }else Strip(4.03f,6,6);
                JumboBelly(s,start,end,rings);
            }
        }
        for(int s=-1;s<=1;s+=2){
            foreach(float d in lower)JumboAperture(s,d,.50f,.198f,.268f);
            foreach(float d in upper)JumboAperture(s,d,3.24f,.198f,.268f);
            JumboWindscreen(s);
            for(int j=0;j<5;j++)JumboEntry(s,j);
            JumboEntry(s,5);
            JumboMarks(s);
        }
        Begin(intercontinental?"747-8 tail cone and APU":"Tail cone and APU",root,Vector3.zero);
        foreach(int s in new[]{-1,1}){
            float d=s<0?34.04f:25.23f;
            float y=s<0?JumboKeel(0,JumboDatum-d):new JumboSection(d).top;
            var p=V(0,y,JumboZ(d));
            Ball(Al,p,V(.111f,.047f,.169f),16);
            BeaconFixture(p,s);
        }
        Rod(Steel,V(0,2.81f,JumboZ(69.797f)),V(0,2.81f,JumboZ(69.895f)),.186f,28);
        Rod(Rubber,V(0,2.81f,JumboZ(69.894f)),V(0,2.81f,JumboZ(69.898f)),.154f,28);
    }

    void JumboBelly(int s,float start,float end,int rings)
    {
        float mid=(start+end)*.5f,z=JumboDatum-mid;
        bool nose=z>=26.88f&&z<=31.84f,wing=z>=2.25f&&z<=4.78f,body=z>=-4.63f&&z<=1.68f;
        float Edge(float d){
            var a=new JumboSection(d);
            return Mathf.Lerp(a.Half(JumboSill(d,a)),6.18f,BodyFairing(d));
        }
        void Under(float low,float high,int n){
            Vector3 P(float u,float v){
                float d=NoseSample(start,end,u);
                float x=Mathf.Lerp(low,high<0?Edge(d):high,Mathf.Sin(Mathf.PI*.5f*v));
                return V(s*x,JumboKeel(x,JumboDatum-d),JumboZ(d));
            }
            Grid(mid<2.4f||mid>61?SkinPaint:Belly,rings,n,(u,v)=>ForebodyNormal(s,NoseSample(start,end,u),P(u,v)),s<0);
        }
        if(nose)Under(.78f,-1,20);
        else if(wing){Under(0,.53f,3);Under(6.03f,-1,2);}
        else if(body){Under(0,1.015f,5);Under(2.825f,-1,17);}
        else Under(0,-1,23);
        if(BodyFairing(mid)>0){
            Vector3 Top(float u,float v){
                float d=NoseSample(start,end,u);var a=new JumboSection(d);
                float x=Edge(d);
                var lower=V(s*x,JumboKeel(x,JumboDatum-d),JumboZ(d));
                var upper=JumboSide(s,d,JumboSill(d,a));
                return Vector3.Lerp(lower,upper,v)+V(.22f*s,.11f,0)*Mathf.Sin(v*Mathf.PI)*BodyFairing(d);
            }
            Grid(Belly,rings,6,(u,v)=>Top(u,.69f*v),s<0);
            Grid(StripePaint,rings,1,(u,v)=>Top(u,.69f+.052f*v),s<0);
            Grid(SkinPaint,rings,4,(u,v)=>Top(u,.742f+.258f*v),s<0);
        }
    }
}
