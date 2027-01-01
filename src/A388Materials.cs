using UnityEngine;

internal sealed partial class Jet
{
    const int Veneer388=0x755644;

    // Project all adjoining surfaces in cabin space. The doors, the console
    // and the raised top share one continuous veneer without a per-seat map.
    void CabinMaterials388()
    {
        const int n=256;
        var wood=new Color32[n*n];
        var carpet=new Color32[wood.Length];
        var rng=new System.Random(380841);
        for(int k=0;k<wood.Length;k++){
            int x=k%n,y=k/n;
            float u=Tau*x/n,v=Tau*y/n;
            float bend=1.27f*Mathf.Sin(2*v+Mathf.Sin(4*u))+.7f*Mathf.Sin(v+u);
            float grain=17*Mathf.Sin(8*u+bend)+11*Mathf.Sin(39*u+3*bend)+7*Mathf.Sin(63*u+6*bend);
            float pore=grain+rng.Next(-15,16);
            wood[k]=new Color32((byte)(189+pore),(byte)(161+pore),(byte)(143+pore*.89f),255);
            int loop=rng.Next(133,221)+((x+y)%4==0?15:0)+((x-y+256)%16<3?17:0);
            carpet[k]=new Color32((byte)loop,(byte)loop,(byte)loop,255);
        }
        var top=Paint(Veneer388);
        top.mainTexture=SeatMap("Suite figured walnut",n,wood,false);
        top.color=new Color(.72f,.58f,.47f);
        if(top.HasProperty("_Glossiness"))top.SetFloat("_Glossiness",.46f);
        var floor=Paint(Carpet388);
        floor.mainTexture=SeatMap("Cabin cross-loop carpet",n,carpet,false);
        floor.color=new Color(.313f,.352f,.416f);
        if(floor.HasProperty("_Glossiness"))floor.SetFloat("_Glossiness",.084f);
    }
    void CabinUV388(Vector2[] uv)
    {
        void Map(int key,float w,float h){
            if(!faces.TryGetValue(key,out var ids))return;
            foreach(int i in ids){
                var p=vertices[i]+offset;
                uv[i]=new Vector2((p.x+p.y*.17f)/w,(p.z+p.y)/h);
            }
        }
        Map(Veneer388,.304f,.948f);
        Map(Carpet388,.783f,.783f);
    }
}
