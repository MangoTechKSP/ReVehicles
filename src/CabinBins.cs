using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Retain the original skin, trim and latch geometry. The sampled section
    // is shared by the moulded inner face, edge returns and picking tests.
    void ShelfLeaf(int side,float z,float half,float angle,int steps,
        System.Func<float,float,Vector3> face,Vector3 grip,System.Action draw,bool pivot=false,Vector2? structure=null)
    {
        if(jumboBins==null){
            jumboBins=new List<JBin>(40);
            jumboBinBanks=new List<JBinBank>(3);
        }
        var pin=pivot?V(side*.963f,1.095f,z):face(0,.5f);
        var b=new JBin{id=jumboBins.Count,kind=pivot?JBinKind.Pivot:JBinKind.Shelf,
            direction=side,half=half,pin=pin,handle=grip,angle=pivot?-54f:angle,
            gasMount=V(side*1.059f,1.304f,z),gasHead=face(.51f,.5f)+V(side*.021f,0,0),
            section=new Vector3[steps+1]};
        if(structure.HasValue){
            var lining=structure.Value;
            b.StockX=concorde?side*.83f:(lining.x+face(1,.5f).x)*.5f;
            b.gasMount=V(Mathf.Lerp(grip.x,lining.x,.64f),Mathf.Lerp(grip.y,lining.y,.69f),z);
        }
        jumboBins.Add(b);
        for(int i=0;i<=steps;i++)b.section[i]=face((float)i/steps,.5f)-pin;
        b.build=()=>{
            draw();
            var thickness=V(side*.017f,.004f,0);
            Grid(0xa9b1ba,steps,2,(u,v)=>face(u,v)+thickness,concorde?side<0:side>0);
            for(int end=0;end<=1;end++){
                int edge=end;
                Grid(0x838c98,steps,1,(u,v)=>face(u,edge)+v*thickness,(edge==0)==(side>0));
                Grid(0x747e87,2,1,(u,v)=>face(edge,u)+thickness*v,(edge!=0)==(side>0));
            }
            if(pivot){
                // The floor and cheek plates are part of the moving bucket.
                // The light and passenger service module remain on the crown.
                for(int k=-1;k<=1;k+=2){
                    int e=k<0?0:1;
                    float rim=z+k*half;
                    Grid(0xbac4ca,steps,1,(u,v)=>Vector3.Lerp(face(u,e)+thickness,
                        V(side*Mathf.Lerp(.996f,.951f,u),Mathf.Lerp(1.432f,1.111f,u),rim),v),side*k>0);
                    Grid(0xcad2d6,steps,1,(u,v)=>Vector3.Lerp(face(u,e)+thickness,
                        V(side*Mathf.Lerp(.996f,.951f,u),Mathf.Lerp(1.432f,1.111f,u),rim),v),side*k<0);
                }
                var bottom=face(1,.5f);
                Box(0xb4bec4,V(side*.927f,bottom.y+.007f,z),V(.082f,.019f,2*half));
                Rod(0x83909c,pin-V(0,0,half),pin+V(0,0,half),.014f,10);
            }
        };
        // Dark backing and top liner prevent a view through to the outer skin.
        float wall=structure.HasValue?structure.Value.x:side*(pivot?1.135f:1.213f);
        float roof=structure.HasValue?structure.Value.y:1.39f;
        float floor=face(1,.5f).y;
        Box(0x848d97,V(wall,(floor+roof-.019f)*.5f,z),V(.021f,roof-floor+.008f,2*half));
        Panel(0x9aa4ad,V(wall,roof,z-half),V(wall,roof,z+half),
            V(face(0,.5f).x+side*.025f,pin.y+(pivot?.469f:0),z+half),
            V(face(0,.5f).x+side*.025f,pin.y+(pivot?.469f:0),z-half),true);
    }

    static bool PickShelf(JBin b,Vector3 o,Vector3 d,ref float near)
    {
        float before=near;
        var grip=new Bounds(b.handle-b.pin,V(.085f,.092f,.226f));
        if(grip.IntersectRay(new Ray(o,d),out float t)&&t>0&&t<near)near=t;
        for(int j=1;j<b.section.Length;j++){
            Vector3 a=b.section[j-1],e=b.section[j]-a;
            float cross=d.x*e.y-d.y*e.x;
            if(Mathf.Abs(cross)<1e-7f)continue;
            for(int k=0;k<2;k++){
                Vector3 v=a-o+V(.017f*k*b.direction,.004f*k,0);
                float dist=(v.x*e.y-v.y*e.x)/cross;
                if(dist<=0||dist>=near||Mathf.Abs(o.z+dist*d.z)>b.half)continue;
                float f=(v.x*d.y-v.y*d.x)/cross;
                if(f>=0&&f<=1)near=dist;
            }
        }
        return near<before;
    }

    // Bags and their fittings are created on first use. A closed compartment
    // retains the small mesh for reuse but incurs no baggage draw calls.
    void StockShelf(JBin b)
    {
        var saved=current;
        var origin=offset;
        bool finish=cockpitFinish;
        cockpitFinish=false;
        try{
            b.lining=Begin("Locker interior "+b.id,b.bank.node,Vector3.zero);
            b.lining.gameObject.layer=b.bank.node.gameObject.layer;
            bool scoop=b.kind==JBinKind.Pivot;
            float floor=(b.section[b.section.Length-1]+b.pin).y;
            float s=b.direction,h=b.half-.051f;
            if(!scoop){
                for(int k=-1;k<=1;k+=2)
                    Box(0x4a5866,b.gasMount+V(0,0,k*h),V(.068f,.04f,.059f));
            }
            int n=b.id%8==5?0:h>.611f&&b.id%3!=2?2:1;
            for(int j=0;j<n;j++){
                int v=(b.id*5+j*3)%6;
                float len=Mathf.Min(.457f+.012f*v,(2*h-.14f)/n-.043f);
                if(len<.22f)continue;
                float z=b.pin.z+(j-(n-1)*.5f)*(len+.057f);
                float w=concorde?.107f:scoop?.213f:neo&&!ceo?.229f:.258f;
                float x=scoop?.885f:neo&&!ceo?1.038f:1.013f;
                float rise=concorde?.133f:scoop?.163f:neo&&!ceo?.162f:.202f;
                float y=(scoop?1.203f:floor+.017f)+rise*.5f;
                int color=v==0?0x943c40:v==1?0x3d5352:v==2?0x233e64:v==3?0x967054:v==4?0x595469:0x26303b;
                Vector3 P(float u,float a,float t)=>V((b.StockX??s*x)+s*u,y+a,z+t);
                WovenPad(color,P(0,0,0),Quaternion.Euler(0,-90*s,0),len,rise,w,.029f,.003f);
                for(int k=-1;k<=1;k+=2){
                    float left=k*len*.34f;
                    Box(0x19232c,P(-w*.5f-.002f,0,left),V(.008f,rise-.013f,.022f));
                    Box(0x19232c,P(0,rise*.5f+.002f,left),V(w-.022f,.006f,.022f));
                    Box(0xa29e94,P(-w*.5f-.009f,.012f,left),V(.009f,.016f,.025f));
                    Box(0x293643,P(-w*.5f-.01f,.005f,k*.068f),V(.024f,.017f,.013f));
                }
                Rod(0x1a212a,P(-w*.5f-.023f,.005f,-.071f),P(-w*.5f-.023f,.005f,.071f),.009f,8);
                Box(0xede2c7,P(-w*.5f-.027f,-.024f,.043f),V(.006f,.055f,.032f),Quaternion.Euler(12,0,0));
                Box(0x784943,P(-w*.5f-.031f,-.038f,.046f),V(.004f,.009f,.029f));
            }
            if(!scoop){
                b.arms=Begin("Locker supports "+b.id,b.lining,Vector3.zero);
                b.arms.gameObject.layer=b.lining.gameObject.layer;
                for(int k=-1;k<=1;k+=2){
                    Rod(0x4f5b63,V(0,0,k*h),V(.54f,0,k*h),.009f,9);
                    Rod(0xb8c1c6,V(.53f,0,k*h),V(1,0,k*h),.005f,8);
                }
            }
            Flush();
        }finally{current=saved;offset=origin;cockpitFinish=finish;}
    }
}
