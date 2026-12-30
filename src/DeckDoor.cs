using UnityEngine;

internal sealed partial class Jet
{
    internal readonly DeckPassage passage;
    Transform deckLeaf;

    void BuildDeckDoor()
    {
        Begin("Flight deck frame",cabin,Vector3.zero);
        var d=passage;
        float h=d.Header-d.Floor;
        var axis=V(DeckPassage.Half,d.Mid,d.Station);
        int face=neo?0xbac3ca:0xb6b4aa;
        int frame=neo?BusFrame:Slate;
        // The fixed door stop belongs to the cabin, outside the seat and
        // service LOD groups. Both faces stay visible from the vestibule.
        foreach(int s in new[]{-1,1}){
            Box(frame,V(.349f*s,d.Mid,d.Wall),V(.065f,h,.047f));
            Box(Rubber,V(.3175f*s,d.Mid,d.Wall),V(.004f,h,.0475f));
            Box(Steel,V(.37f*s,d.Mid,d.Wall-.025f),V(.008f,h,.004f));
        }
        Box(Trim,V(0,d.Floor+.005f,d.Wall),V(.756f,.01f,.044f));
        Box(Rubber,V(0,d.Header-.005f,d.Wall),V(.638f,.01f,.033f));
        foreach(float y in new[]{-.719f,0,.719f}){
            var p=axis+V(0,y,0);
            Rod(Steel,p-V(0,.056f,0),p+V(0,.056f,0),.016f,12);
            Rod(Guard,p-V(0,.015f,0),p+V(0,.015f,0),.0165f,12);
        }
        deckLeaf=Begin("Flight deck door",cabin,axis);
        var center=axis-Vector3.right*DeckPassage.Half;
        Box(frame,center,V(.627f,h-.024f,.029f));
        for(int s=-1;s<=1;s+=2){
            Vector3 P(float x,float y,float z)=>center+V(x,y,s*z);
            Box(s<0?face:frame,P(0,0,.015f),V(.609f,h-.043f,.003f));
            Box(Al,P(0,-.801f,.017f),V(.591f,.184f,.002f));
            for(int j=-1;j<=1;j++){
                var p=P(.263f*j,-.864f,.018f);
                Rod(Steel,p,p+V(0,0,s*.0018f),.0035f,8);
            }
            // Recessed grab, escutcheon and keeper. The whole physical leaf
            // is a valid target, even edge-on at a full 89 degree opening.
            Box(Steel,P(-.227f,.041f,.019f),V(.082f,.211f,.005f));
            Box(Bakelite,P(-.227f,.041f,.022f),V(.064f,.191f,.004f));
            Rod(Al,P(-.249f,-.044f,.026f),P(-.249f,.125f,.026f),.006f,10);
            foreach(float y in new[]{-.043f,.124f})
                Rod(Al,P(-.249f,y,.02f),P(-.249f,y,.026f),.006f,10);
            // Lower inset and perimeter gasket.
            Box(Rubber,P(0,-.426f,.0178f),V(.451f,.413f,.002f));
            Box(s<0?face:frame,P(0,-.426f,.0195f),V(.439f,.401f,.002f));
            foreach(int end in new[]{-1,1}){
                Box(Trim,P(.163f*end,-.257f,.021f),V(.038f,.021f,.003f));
                Rod(Steel,P(.163f*end,-.257f,.022f),P(.163f*end,-.257f,.025f),.005f,10);
            }
            Rod(Steel,P(0,.532f,.016f),P(0,.532f,.022f),.019f,16);
            Rod(Glass,P(0,.532f,.022f),P(0,.532f,.023f),.013f,16);
        }
        Flush();
        PoseDeckDoor();
    }
    internal void PoseDeckDoor()
    {
        if(deckLeaf)deckLeaf.localRotation=Quaternion.Euler(0,passage.Angle,0);
    }
    internal bool PickDeckDoor(Ray local,float limit,out float distance)
    {
        var d=passage;
        var inv=Quaternion.Euler(0,-d.Angle,0);
        var pivot=V(DeckPassage.Half,d.Mid,d.Station);
        var ray=new Ray(inv*(local.origin-pivot),inv*local.direction);
        var box=new Bounds(V(-DeckPassage.Half,0,0),V(DeckPassage.Width,d.Header-d.Floor,.057f));
        return box.IntersectRay(ray,out distance)&&distance>=0&&distance<limit;
    }
}
