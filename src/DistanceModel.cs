using UnityEngine;

internal sealed partial class Jet
{
    // The catalogue proxy has no interior. Once placed in a scene an
    // airframe must retain the fitted cabin even below icon size.
    bool installed;
    internal void InstallCabin()
    {
        installed=true;
        Range(float.PositiveInfinity,true);
        ShowCabin(true);
        ConfigureView(false);
    }
    Renderer[] highRenderers;
    Transform lowShell,lowGear;
    bool distant;
    internal void Range(float pixels,bool exploring)
    {
        bool far=!installed&&!exploring&&!EvacMovingOrDeployed && pixels<(distant?193:152);
        if(far==distant)return;
        if(!lowShell)BuildDistant();
        distant=far;
        ShowStairs();
        foreach(var r in highRenderers)if(r)r.enabled=!far;
        lowShell.gameObject.SetActive(far);
        if(far)ShowCabin(false);
    }
    void BuildDistant()
    {
        lowShell=Begin("Distant shell",root,Vector3.zero);
        if(jumbo){JumboDistant();return;}
        if(dreamliner){Distant789();return;}
        if(concorde){DistantC();return;}
        if(a333){Distant333();return;}
        if(a388){Distant388();return;}
        if(b777){Distant77w();return;}
        if(b767){Distant763();return;}
        if(sevenFiftySeven){Distant757();return;}
        if(neo)LowAirbus();
        else{
            for(int s=-1;s<=1;s+=2){
                for(int i=1;i<loft.GetLength(0);i++){
                    float z0=loft[i-1,0],z1=loft[i,0];
                    Grid(SkinPaint,1,12,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(-.43f,Mathf.PI/2,v)),s>0);
                    Grid(Belly,1,6,(u,v)=>Skin(s,Mathf.Lerp(z0,z1,u),Mathf.Lerp(-Mathf.PI/2,-.43f,v)),s>0);
                }
                void WindowAt(float z){
                    Panel(Glass,Skin(s,z-.135f,.149f,.02f),Skin(s,z+.135f,.149f,.02f),
                        Skin(s,z+.135f,.35f,.02f),Skin(s,z-.135f,.35f,.02f),true);
                }
                if(er)foreach(float z in ErWindows())WindowAt(z);
                else if(shortBoeing)foreach(float z in original?OriginalWindows():six?SixWindows():clSeries?ClWindows():seven?SevenWindows():MaxEightWindows())WindowAt(z);
                else for(int i=0;i<42;i++)WindowAt(13.69f-.612f*i);
                Grid(Glass,6,3,(u,v)=>Skin(s,17.37f+1.96f*u,Mathf.Lerp(.34f+1.04f*u*u,.61f+.96f*u,v),.047f),s>0);
                if(original){OriginalDistant(s);continue;}
                if(clSeries){ClDistant(s);continue;}
                Vector3 WingVertex(int sign,float x,float t,int face)=>Foil(sign,x,t,face)+Vector3.forward*WingShift;
                foreach(int face in new[]{1,-1})
                    Grid(Al,8,6,(u,v)=>WingVertex(s,plainNg?Mathf.Lerp(1.26f,SevenTipRoot,u):1.26f+15.93f*u,v,face),face*s<0);
                if(six){SixDistantTail(s);LowNg(s);continue;}
                Panel(Al,V(s*.5f,.96f,-14.25f+AftShift),V(s*7.175f,1.78f,-19.45f+AftShift),
                    V(s*7.175f,1.78f,-20.88f+AftShift),V(s*.5f,.96f,-19.13f+AftShift),true);
                if(ng){LowNg(s);continue;}
                var tip=WingVertex(s,17.19f,0,0);
                foreach(int up in new[]{1,-1}){
                    Vector3 top=tip+V(s*.75f,up>0?2.48f:-1.05f,up>0?-1.56f:-1.18f);
                    Panel(Tip,tip,top,top-Vector3.forward*.36f,WingVertex(s,17.19f,1,0),true);
                }
                var engine=V(5.03f*s,-1.68f,3.24f+WingShift);
                Grid(Cowl,24,1,(u,v)=>engine+CowlPoint(u*Tau,.952f+v*.18f,-1.36f+v*2.56f,.027f+.09f*v));
                Grid(Al,24,1,(u,v)=>engine+CowlPoint(u*Tau,1.132f-v*.14f,1.2f+v*.31f,.117f-.062f*v));
                Grid(Al,24,1,(u,v)=>engine+CowlPoint(u*Tau,.992f-v*.115f,1.51f-v*.021f,.055f*(1-v)));
                Rod(Dark,engine+V(0,0,1.49f),engine+V(0,0,1.51f),.881f,16);
                Rod(Steel,engine-V(0,0,2.4f),engine-V(0,0,1.28f),.525f,12);
                Box(Al,engine+V(0,.827f,-.85f),V(.38f,1.3f,2.8f));
            }
            if(!vintage&&!six){
            var a=V(0,1.18f,-11.85f+AftShift);var b=V(0,BoeingFinHeight,-18.58f+AftShift);
            var c=V(0,BoeingFinHeight,-20.53f+AftShift);var d=V(0,1.35f,-20.1f+AftShift);
            Panel(Fin,a,b,c,d,true);
            for(int s=-1;s<=1;s+=2)
                Panel(StripePaint,Vector3.Lerp(a,d,.22f)+V(s*.03f,0,0),Vector3.Lerp(b,c,.27f)+V(s*.03f,0,0),
                    Vector3.Lerp(b,c,.48f)+V(s*.03f,0,0),Vector3.Lerp(a,d,.36f)+V(s*.03f,0,0),true);
            }
        }
        lowGear=Begin("Distant gear",lowShell,Vector3.zero);
        foreach(int s in new[]{0,-1,1}){
            var hub=xlr?V(s*3.795f,s==0?-3.419f:-3.165f,s==0?15.99f:NeoMain):neo?V(s*3.795f,s==0?-3.457f:-3.24f,s==0?15.99f:NeoMain):V(s*(vintage?ClHalfTrack:2.86f),-3.2f+TyreRadius(s==0),s==0?MaxNoseZ:MaxMainZ);
            Rod(Steel,hub,hub+Vector3.up*1.82f,.109f,6);
            if(xlr){
                bool nose=s==0;
                float half=nose?.11176f:.2275f;
                foreach(int side in new[]{-1,1}){
                    var p=hub+Vector3.right*side*(nose?.25f:.4635f);
                    Rod(Rubber,p-Vector3.right*half,p+Vector3.right*half,nose?.381f:.635f,14);
                }
            }else if(vintage||NgWell){
                float width=NgWell?NgWidth(s==0):s==0?ClNoseHalfWidth:ClMainHalfWidth;
                foreach(int side in new[]{-1,1}){
                    var p=hub+Vector3.right*side*WheelOffset(s==0);
                    Rod(Rubber,p-Vector3.right*width,p+Vector3.right*width,TyreRadius(s==0),14);
                }
            }else Rod(Rubber,hub-Vector3.right*.34f,hub+Vector3.right*.34f,s==0?.343f:.56f,10);
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
    void LowAirbus()
    {
        if(xlr){
            Ball(SkinPaint,V(0,2.028f,-11.42f),V(.495f,.345f,1.095f),10);
            Ball(Belly,V(0,-1.701f,-1.08f),V(1.996f,.558f,5.805f),14);
        }
        foreach(int s in new[]{-1,1}){
            float[] z={-16.51f,-15.46f,-13.05f,-11.35f,-8.94f,16.49f,17.547f,18.4f,19.24f,19.9f,20.56f,20.92f,21.06f};
            for(int j=0;j<5;j++)z[j]+=NeoAft;
            for(int j=1;j<z.Length;j++){
                Grid(SkinPaint,2,12,(u,v)=>Skin(s,Mathf.Lerp(z[j-1],z[j],u),Mathf.Lerp(-.43f,Mathf.PI/2,v)),s>0);
                Grid(Belly,2,6,(u,v)=>Skin(s,Mathf.Lerp(z[j-1],z[j],u),Mathf.Lerp(-Mathf.PI/2,-.43f,v)),s>0);
            }
            void Pane(float p){
                Panel(Glass,Skin(s,p-.13f,.156f,.028f),Skin(s,p+.13f,.156f,.028f),
                    Skin(s,p+.13f,.35f,.028f),Skin(s,p-.13f,.35f,.028f),true);
            }
            if(classic)foreach(var station in ClassicWindows())Pane(station);
            else if(shortBus)foreach(var station in a318?A318Windows():A319Windows())Pane(station);
            else if(acf)foreach(var station in AcfWindows(xlr))Pane(station);
            else for(int i=0;i<41;i++)Pane(14.61f-i*.544f);
            Grid(Glass,11,4,(u,v)=>Skin(s,18.136f+1.659f*u,.185f+.215f*v+.87f*u*u,.048f),s>0);
            Vector3 Wing(float x,float t,float face)=>NeoFoil(s,x,t,face)+Vector3.forward*NeoWing;
            foreach(int face in new[]{-1,1})
                Grid(Al,9,7,(u,v)=>Wing(1.935f+14.355f*u,v,face),s*face<0);
            if(ceo)LowCeo(s);
            else{
                Panel(Tip,Wing(16.29f,0,0),V(s*17.9f,2.87f,-1.742f+NeoWing),V(s*17.9f,2.87f,-2.39f+NeoWing),Wing(16.29f,1,0),true);
                if(a319n||xlr)Neo19LowEngine(s);
                else{
                var engine=V(5.75f*s,-2,8.20f+NeoWing);
                Rod(Cowl,engine-V(0,0,1.78f),engine+V(0,0,1.38f),1.298f,20);
                Rod(Al,engine+V(0,0,1.38f),engine+V(0,0,1.72f),1.242f,20);
                Rod(Dark,engine+V(0,0,1.72f),engine+V(0,0,1.735f),1.025f,20);
                Rod(Steel,engine-V(0,0,3.24f),engine-V(0,0,1.78f),.552f,12);
                Box(Al,engine+V(0,.94f,-1.23f),V(.39f,1.44f,3.14f));
                }
            }
            if(a318||a319n){A318FarTail(s);continue;}
            Panel(Al,V(s*.38f,.886f,-10.353f+NeoAft),V(s*6.225f,1.527f,-14.01f+NeoAft),
                V(s*6.225f,1.527f,-15.799f+NeoAft),V(s*.38f,.886f,-14.652f+NeoAft),true);
        }
        if(!a318&&!a319n)Panel(Fin,V(0,1.566f,-7.69f+NeoAft),V(0,a319?7.931f:8.076f,-13.457f+NeoAft),V(0,a319?7.931f:8.076f,-16.139f+NeoAft),V(0,1.566f,-16.31f+NeoAft),true);
    }
}
