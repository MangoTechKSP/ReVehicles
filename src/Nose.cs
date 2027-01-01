using UnityEngine;

internal sealed partial class Jet
{
    // Side, sliding and forward panes have different rakes. Their edges are
    // shared with the lower fairing and crown, leaving a real aperture inside.
    void Nose(int s)
    {
        const float rear=17.36f,front=19.52f;
        float[] lower={.388f,.355f,.585f,Mathf.PI/2};
        float[] upper={.619f,.87f,1.06f,Mathf.PI/2};
        // The crown, pressure barrel and windscreen surround terminate on
        // different station grids. Fit internal splice strips beneath their
        // edges so a sub-pixel T junction cannot reveal cabin parts or sky.
        // Stay behind the finish, clear of the glazing and the door cut-outs.
        if(vintage||er){
            Band(s,14.49f,19.56f,-.263f,-.237f,SkinPaint,-.009f);
            Band(s,14.49f,rear,.837f,.863f,SkinPaint,-.009f);
            Band(s,rear-.017f,rear+.017f,-.259f,lower[0],SkinPaint,-.008f);
            Band(s,rear-.017f,rear+.017f,upper[0],Mathf.PI/2,SkinPaint,-.008f);
        }
        float[] station={rear,18.12f,18.80f,front};
        Vector3[] sill={Skin(s,rear,lower[0]),V(s*1.49f,.504f,18.11f),
            V(s*1.125f,.55f,18.83f),Skin(s,front,Mathf.PI/2)};
        Vector3[] brow={Skin(s,rear,upper[0]),V(s*1.28f,1.065f,17.92f),
            V(s*.91f,.992f,18.42f),V(0,.947f,18.91f)};
        for(int i=0;i<3;i++){
            Vector3 a=sill[i],b=sill[i+1],c=brow[i+1],d=brow[i];
            Vector3 Pane(float u,float v)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v);
            Grid(DeckGlazing,4,3,Pane,s>0);
            for(int inner=0;inner<2;inner++){
                bool inside=inner==1;
                Grid(inside?0x505763:SkinPaint,20,24,(u,v)=>{
                    float z=Mathf.Lerp(station[i],station[i+1],u);
                    float k=Mathf.Lerp(lower[i],lower[i+1],u);
                    var pos=Skin(s,z,Mathf.Lerp(-.25f,k,v));
                    pos+=(Pane(u,0)-Skin(s,z,k))*Mathf.Pow(v,2.3f);
                    return pos+(inside?V(-s*.018f,0,-.018f):Vector3.zero);
                },(s>0)!=inside);
                if((original||six||cl400||cl500)&&i<2)continue; // Glazed crown sections are built around the apertures.
                Grid(inside?0x797e84:SkinPaint,20,18,(u,v)=>{
                    float z=Mathf.Lerp(d.z,c.z,u);
                    float k=Mathf.Lerp(upper[i],upper[i+1],u);
                    var pos=Skin(s,z,Mathf.Lerp(k,Mathf.PI/2,v));
                    pos+=(Pane(u,1)-Skin(s,z,k))*Mathf.Pow(1-v,1.75f);
                    return pos+(inside?V(-s*.016f,-.017f,0):Vector3.zero);
                },(s>0)!=inside);
            }
            // Black inner gasket with painted surround and a recessed lining.
            for(int e=0;e<4;e++){
                Vector3 p=e==0?a:e==1?b:e==2?c:d;
                Vector3 q=e==0?b:e==1?c:e==2?d:a;
                Vector3 center=(a+b+c+d)*.25f;
                Rod(0x1c2228,Vector3.Lerp(p,center,.062f),Vector3.Lerp(q,center,.062f),.0165f,10);
                Rod(SkinPaint,p,q,.026f,12);
                var shift=V(-s*.029f,-.003f,-.024f);
                Rod(0x4a4f56,p+shift,q+shift,.035f,10);
            }
            if(i==2){
                Vector3 arm=Pane(.18f,.065f)+V(0,0,.038f);
                Vector3 joint=Pane(.57f,.126f)+V(0,0,.035f);
                Rod(Dark,arm,joint,.011f);
                Rod(Rubber,Pane(.32f,.12f)+V(0,0,.039f),Pane(.86f,.14f)+V(0,0,.039f),.012f);
                Ball(Steel,arm,V(.025f,.021f,.025f),12);
            }
        }
        Band(s,front,21.06f,-.25f,Mathf.PI/2,SkinPaint);
        // Radome seam, diverter strips, pressure taps, pitot and angle-of-attack vane.
        Grid(0x6c727b,2,60,(u,v)=>Skin(s,19.72f+.011f*u,Mathf.PI*(v-.5f),.004f),s>0);
        for(int i=0;i<4;i++){
            float a=-.89f+i*.57f;
            Grid(0xb2bbc4,24,1,(u,v)=>Skin(s,19.74f+u*1.17f,a+.015f*v,.004f),s>0);
        }
        if(plainNg||er||vintage){SevenProbes(s);return;}
        var pitot=Skin(s,19.23f,.49f,.012f);
        var tip=pitot+V(.144f*s,.018f,.097f);
        Ball(Al,pitot,V(.025f,.038f,.091f),16);
        Rod(Steel,pitot,tip,.024f);
        Rod(Al,tip,tip+V(0,0,.153f),.011f);
        var vane=Skin(s,19.19f,-.076f);
        Rod(Dark,vane,vane+V(s*.045f,0,0),.061f,20);
        Rod(Steel,vane,vane+V(s*.119f,0,.028f),.014f);
        for(int i=0;i<3;i++){
            var p=Skin(s,17.06f+.089f*i,-.064f,.008f);
            Ball(Steel,p,V(.011f,.014f,.013f),8);
        }
    }
}