using UnityEngine;

internal sealed partial class Jet
{
    const int Black333=0x16191d,Seal333=0x202428,Metal333=0x8f9393;

    void NoseInterior333(float floor)
    {
        // The nose tapers ahead of the toe brakes. Keep the floor and
        // instrument pedestal inside the cross section at every station.
        Grid(0x414958,28,36,(u,v)=>{
            float z=Mathf.Lerp(Airbus333Seats.DeckWall-.032f,30.488f,v);
            float x=Skin333(1,Airbus333.Station(z),floor,.109f).x;
            return V((2*u-1)*x,floor,z);
        },true);
        for(int side=-1;side<=1;side+=2){
            int hand=side;
            CastPanel(Panel333,V(side*1.228f,floor+.423f,29.583f),V(1.737f,.849f,.146f),Quaternion.identity,.049f);
            CastPanel(Seal333,V(side*.774f,floor+.019f,28.882f),V(.693f,.038f,1.171f),Quaternion.identity,.016f);
            for(int k=-16;k<=16;k++)
                Box(0x434c59,V(side*.774f+k*.019f,floor+.041f,28.921f),V(.005f,.007f,.969f));
            for(int k=-1;k<=1;k+=2){
                float x=side*.761f+k*.144f;
                var low=V(x,floor+.079f,29.240f);
                var high=V(x,floor+.296f,29.412f);
                Rod(0x434c59,low,high,.024f,16);
                Rod(Steel,high,V(x,floor+.389f,29.549f),.016f,16);
                Rod(Metal333,low+V(-.073f,0,0),low+V(.073f,0,0),.017f,17);
            }
            // Air outlets and individual ankle-level grilles.
            CastPanel(Panel333,V(side*1.121f,.166f,29.078f),V(.431f,.194f,.123f),Quaternion.identity,.025f);
            var centre=V(side*1.12f,.163f,29.006f);
            CastPanel(Black333,centre,V(.305f,.106f,.021f),Quaternion.identity,.009f);
            for(int k=-8;k<=8;k++)
                Box(0x505663,centre+V(k*.016f,0,-.012f),V(.008f,.092f,.008f),Quaternion.Euler(0,hand*22,0));
            // Outboard side console and the aft wall close the gaps below
            // the triangular front quarter lights.
            Grid(BlueGray333,28,8,(u,v)=>{
                float z=Mathf.Lerp(Airbus333Seats.DeckWall,29.521f,u);
                float y=floor+v*1.186f;
                var p=Skin333(hand,Airbus333.Station(z),y,.137f);
                p.x=hand*Mathf.Min(Mathf.Abs(p.x),1.787f+v*.231f);
                return p;
            },hand<0);
            Grid(BlueGray333,19,8,(u,v)=>{
                float z=Mathf.Lerp(Airbus333Seats.DeckWall,29.511f,u);
                var p=Skin333(hand,Airbus333.Station(z),floor+.667f,.139f);
                return V(Mathf.Lerp(hand*1.536f,p.x,v),floor+.667f,z);
            },hand<0);
            CastPanel(Panel333,V(hand*1.246f,floor+1.105f,Airbus333Seats.DeckWall+.025f),
                V(1.776f,2.215f,.062f),Quaternion.identity,.026f);
            for(int k=0;k<3;k++){
                int pane=k;
                Vector3 Edge(float u,bool top){
                    int col=top?2:1;
                    float h=Mathf.Lerp(cockpitGlass333[pane,col],cockpitGlass333[pane+1,col],u);
                    return GlassPoint333(hand,pane,u,h,.144f);
                }
                for(int upper=0;upper<2;upper++){
                    bool top=upper==1;
                    for(int j=0;j<14;j++){
                        var a=Edge(j/14f,top);var b=Edge((j+1)/14f,top);
                        if((a-b).sqrMagnitude<.000001f)continue;
                        Rod(Black333,a,b,.021f,10);
                        var margin=V(-hand*.009f,top?.036f:-.036f,-.007f);
                        Rod(top?BlueGray333:Panel333,a+margin,b+margin,.031f,13);
                    }
                }
                var start=Edge(1,false);
                var finish=Edge(1,true);
                Rod(Black333,start,finish,.059f,16);
                var step=V(-hand*.032f,0,-.012f);
                Rod(BlueGray333,start+step,finish+step,.046f,16);
                if(k>0){
                    var foot=start+V(-hand*.041f,.063f,0);
                    Rod(Metal333,foot,foot+V(-hand*.055f,0,0),.014f,12);
                    Rod(Seal333,foot+V(-hand*.055f,0,0),foot+V(-hand*.055f,0,.163f),.018f,16);
                }
            }
        }
        // A continuous black coaming masks the bright top edge of the
        // centre display and the gap under the glass.
        CastPanel(Black333,V(0,.931f,29.224f),V(2.492f,.075f,.521f),Quaternion.identity,.033f);
        Rod(Seal333,V(-1.218f,.937f,28.962f),V(1.218f,.937f,28.962f),.024f,19);
        var mount=GlassPoint333(1,0,0,1.101f,.084f);
        var centreLine=mount+V(0,0,-.107f);
        Rod(Black333,mount,centreLine,.015f,16);
        Rod(Metal333,centreLine+V(-.026f,0,0),centreLine+V(.026f,0,0),.006f,12);
        for(int j=-1;j<=1;j++){
            var dot=centreLine+V(j*.026f,0,0);
            Ball(j==0?0xa84943:0xddddcf,dot,V(.012f,.012f,.012f),14);
        }
    }
}
