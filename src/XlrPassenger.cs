using UnityEngine;

// Only the occupied passenger viewpoint gets a live panel. The other
// monitors retain their shared artwork on the cabin mesh.
internal sealed partial class Jet
{
    struct SeatDisplay
    {
        internal Vector3 center;
        internal Quaternion rotation;
        internal float width,height;
    }
    void JumboDisplays()
    {
        displays=new SeatDisplay[JetModel.Capacity(type)];
        for(int viewer=2;viewer<displays.Length;viewer++){
            Vector3 center;
            Quaternion frame;
            Vector2 size;
            bool found=intercontinental?IntercontinentalDisplay(viewer,out center,out frame,out size):
                JumboIFE(JumboScreenFor(viewer),out center,out frame,out size);
            if(!found)continue;
            displays[viewer]=new SeatDisplay{
                center=center+frame*Vector3.back*.0015f,rotation=frame,width=size.x,height=size.y};
        }
    }
    SeatDisplay[] displays;
    Transform passengerOverlay;
    Material passengerGlass;
    Texture2D passengerPage;
    Color32[] passengerPixels;
    internal bool DisplayAxis(int viewer,out Vector3 origin,out Vector3 normal)
    {
        origin=normal=Vector3.zero;
        if(displays==null||viewer<2||viewer>=displays.Length||displays[viewer].width<=0)return false;
        origin=displays[viewer].center;
        normal=displays[viewer].rotation*Vector3.back;
        return true;
    }
    int seatedViewer=-1;
    internal int PassengerMode { get; private set; }
    float passengerRefresh;
    const int PageWidth=384,PageHeight=216;

    void RecordDisplay(int viewer,Vector3 origin,Quaternion q,float width)
    {
        if(displays==null)displays=new SeatDisplay[XlrSeats.Capacity];
        displays[viewer]=new SeatDisplay{
            center=origin+q*Vector3.back*.0145f,rotation=q,width=width,height=width*.5625f
        };
    }

    internal bool PassengerTouch(int viewer,Ray ray,float range,out float distance)
    {
        distance=0;
        if(displays==null||viewer<2||viewer>=displays.Length)return false;
        var screen=displays[viewer];
        if(screen.width<=0)return false;
        var inverse=Quaternion.Inverse(screen.rotation);
        var origin=inverse*(ray.origin-screen.center);
        var direction=inverse*ray.direction;
        if(direction.z<.02f||origin.z>=0)return false;
        float t=-origin.z/direction.z;
        if(t>=range||t>1.45f)return false;
        var hit=origin+direction*t;
        if(Mathf.Abs(hit.x)>.5f*screen.width||Mathf.Abs(hit.y)>.5f*screen.height)return false;
        distance=t;
        return true;
    }

    internal void ClearPassengerDisplay()
    {
        if(passengerOverlay)passengerOverlay.gameObject.SetActive(false);
        PassengerMode=0;
        seatedViewer=-1;
    }

    internal void CyclePassengerDisplay(int viewer)
    {
        if(displays==null||viewer<2||viewer>=displays.Length||displays[viewer].width<=0)return;
        if(seatedViewer!=viewer)ClearPassengerDisplay();
        PassengerMode=(PassengerMode+1)%3;
        if(PassengerMode==0){ClearPassengerDisplay();return;}
        seatedViewer=viewer;
        passengerRefresh=-1;
        if(!passengerOverlay){
            var go=new GameObject("Selected seat display");
            go.layer=cabin.gameObject.layer;
            passengerOverlay=go.transform;
            passengerOverlay.SetParent(cabin,false);
            var mesh=new Mesh{name="Passenger display quad"};
            mesh.vertices=new[]{V(-.5f,-.5f,0),V(-.5f,.5f,0),V(.5f,.5f,0),V(.5f,-.5f,0)};
            mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            mesh.triangles=new[]{0,1,2,0,2,3};
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            passengerPage=new Texture2D(PageWidth,PageHeight,TextureFormat.RGBA32,false){
                name="Active passenger display",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
            };
            passengerPixels=new Color32[PageWidth*PageHeight];
            passengerGlass=new Material(Paint(XlrDisplay)){name="Active passenger glass",mainTexture=passengerPage};
            if(jumbo||a388)passengerGlass.color=Color.white;
            if(passengerGlass.HasProperty("_EmissionMap")){
                passengerGlass.SetTexture("_EmissionMap",passengerPage);
                passengerGlass.EnableKeyword("_EMISSION");
                passengerGlass.SetColor("_EmissionColor",Color.white*.48f);
            }
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=passengerGlass;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        var d=displays[viewer];
        passengerOverlay.localPosition=d.center;
        passengerOverlay.localRotation=d.rotation;
        passengerOverlay.localScale=V(d.width,d.height,1);
        passengerOverlay.gameObject.SetActive(true);
    }

    internal void RefreshPassengerDisplay(int viewer,float groundMs,float metres,float heading,float now)
    {
        if(PassengerMode==0)return;
        if(seatedViewer!=viewer){ClearPassengerDisplay();return;}
        if(passengerRefresh>now)return;
        passengerRefresh=PassengerMode==2?float.PositiveInfinity:now+1;
        var page=passengerPixels;
        Color32 dark=new Color32(8,16,25,255),light=new Color32(246,241,229,255);
        Color32 gold=new Color32(255,187,98,255),grey=new Color32(167,192,206,255);
        void Bar(int x,int y,int w,int h,Color32 color){
            for(int v=y;v<y+h;v++)for(int u=x;u<x+w;u++)page[v*PageWidth+u]=color;
        }
        void Label(int x,int y,string label,int size,Color32 color){
            foreach(char c in label){
                int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='/'?38:39;
                if(x+3*size>PageWidth)return;
                for(int j=0;j<5;j++)for(int i=0;i<3;i++)
                    if(((alphabet[k][j]-'0')&(4>>i))!=0)Bar(x+i*size,y+(4-j)*size,size,size,color);
                x+=4*size;
            }
        }
        Bar(0,0,PageWidth,PageHeight,PassengerMode==2?new Color32(2,3,4,255):dark);
        if(PassengerMode==1){
            Bar(0,176,PageWidth,40,jumbo||a388?new Color32(23,60,103,255):new Color32(91,33,54,255));
            Bar(0,173,PageWidth,3,gold);
            Label(14,189,"FLIGHT INFORMATION",3,light);
            Label(302,189,JetModel.SeatLabel(type,viewer),3,gold);
            Label(14,144,"ALTITUDE",3,grey);
            Label(14,97,Mathf.Clamp(Mathf.RoundToInt(metres),-9999,999999).ToString(),7,light);
            Label(185,97,"M",4,grey);
            Label(222,144,"SPEED",3,grey);
            Label(222,97,Mathf.Clamp(Mathf.RoundToInt(groundMs*3.6f),0,9999).ToString(),6,light);
            Label(320,97,"KM/H",3,grey);
            Bar(14,80,356,1,grey);
            Label(14,49,"HEADING",3,grey);
            Label(118,46,(Mathf.RoundToInt(Mathf.Repeat(heading,360))%360).ToString("000"),4,gold);
            Label(220,49,a388||a333||dreamliner||b777||b767?JetModel.Title(type):sevenFiftySeven?(long757?"757-300":"757-200"):intercontinental?"747-8I":jumbo?"747-400":"A321XLR",3,light);
            Label(14,13,"TOUCH TO SWITCH OFF",2,grey);
        }
        passengerPage.SetPixels32(page);
        passengerPage.Apply(false,false);
    }
}
