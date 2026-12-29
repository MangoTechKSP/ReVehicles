using UnityEngine;
internal sealed partial class Jet
{
    Transform cabin,people;
    int seated=-1;
    readonly Transform[] pilots=new Transform[2];
    internal void PilotView(int seat)
    {
        for(int i=0;i<2;i++)if(pilots[i])pilots[i].gameObject.SetActive(seat!=i);
    }
    Transform[] rows;
    internal void ConfigureView(bool flightDeck)
    {
        if(!cabin)return;
        if(rows==null)rows=new[]{cabin.Find("Seating -1"),cabin.Find("Seating 1")};
        foreach(var row in rows)if(row && row.gameObject.activeSelf==flightDeck)row.gameObject.SetActive(!flightDeck);
        if(people)for(int i=2;i<people.childCount;i++){
            var row=people.GetChild(i).gameObject;
            if(row.activeSelf==flightDeck)row.SetActive(!flightDeck);
        }
    }
    internal void ShowCabin(bool on)
    {
        if(on)EnsureCabin();
        if(cabin&&cabin.gameObject.activeSelf!=on)cabin.gameObject.SetActive(on);
    }
    // The first two manifest positions belong to the flight crew.
    internal void Occupants(int count)
    {
        count=Mathf.Clamp(count,0,180);
        if(count==seated)return;
        if(people){
            foreach(var mf in people.GetComponentsInChildren<MeshFilter>(true))Object.Destroy(mf.sharedMesh);
            people.gameObject.SetActive(false);
            Object.Destroy(people.gameObject);
        }
        seated=count;
        if(count==0)return;
        people=new GameObject("Manifest").transform;
        people.SetParent(root.Find("Cabin"),false);
        people.gameObject.layer=root.gameObject.layer;
        int[] shirts={0x7a4259,0x4f8294,0xbda58b,0x405955,0x955544};
        for(int i=0;i<count;i++){
            if(i<2)pilots[i]=Begin("Pilot "+i,people,Vector3.zero);
            else if(i==2||(i-18)%24==0)Begin("Rows "+i,people,Vector3.zero);
            current.gameObject.layer=root.gameObject.layer;
            bool crew=i<2,first=i<18;
            int n=crew?i:first?i-2:i-18;
            int row=n/(first?4:6),col=n/2%(first?2:3),s=i%2==0?-1:1;
            Vector3 p=V(s*(crew?.52f:first?.69f+.69f*col:.535f+.49f*col),0,crew?17.4f:first?13.55f-1.05f*row:9.2f-.79f*row);
            int skin=0x93ad54,coat=crew?Navy:shirts[i%shirts.Length];
            Ball(coat,p+V(0,.215f,0),V(.168f,.25f,.114f),12);
            Ball(skin,p+V(0,.595f,.021f),V(.183f,.208f,.16f),18);
            Ball(0x30342d,p+V(0,.727f,-.02f),V(.19f,.108f,.16f),14);
            for(int a=-1;a<=1;a+=2){
                var eye=p+V(.076f*a,.623f,.16f);
                Ball(White,eye,V(.061f,.083f,.045f),10);
                Ball(Dark,eye+V(.004f,.003f,.042f),V(.024f,.035f,.012f),8);
                Rod(coat,p+V(.14f*a,.32f,0),p+V(.17f*a,.115f,.13f),.054f,8);
                Rod(skin,p+V(.17f*a,.115f,.13f),p+V(.102f*a,.14f,.267f),.041f,8);
                Rod(Navy,p+V(.077f*a,.063f,0),p+V(.085f*a,.073f,.337f),.075f,8);
                Rod(Navy,p+V(.085f*a,.073f,.337f),p+V(.085f*a,-.38f,.367f),.06f,8);
                Ball(Rubber,p+V(.085f*a,-.414f,.41f),V(.071f,.052f,.123f),10);
            }
            Rod(0x445132,p+V(-.055f,.506f,.148f),p+V(.055f,.506f,.148f),.007f,6);
        }
        Flush();
    }
}
