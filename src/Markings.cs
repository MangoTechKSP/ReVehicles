using UnityEngine;

internal sealed partial class Jet
{
    // Original five-column panel stencil. Merge adjacent strokes into
    // coplanar strips in the owning mesh, including the moving yoke hubs.
    static readonly int[][] stencil={
        new[]{14,17,19,21,25,17,14},new[]{4,12,4,4,4,4,14},new[]{14,17,1,2,4,8,31},new[]{30,1,1,14,1,1,30},
        new[]{2,6,10,18,31,2,2},new[]{31,16,16,30,1,1,30},new[]{6,8,16,30,17,17,14},new[]{31,1,2,4,8,8,8},
        new[]{14,17,17,14,17,17,14},new[]{14,17,17,15,1,2,12},
        new[]{14,17,17,31,17,17,17},new[]{30,17,17,30,17,17,30},new[]{15,16,16,16,16,16,15},
        new[]{30,17,17,17,17,17,30},new[]{31,16,16,30,16,16,31},new[]{31,16,16,30,16,16,16},
        new[]{15,16,16,23,17,17,15},new[]{17,17,17,31,17,17,17},new[]{14,4,4,4,4,4,14},
        new[]{7,2,2,2,2,18,12},new[]{17,18,20,24,20,18,17},new[]{16,16,16,16,16,16,31},
        new[]{17,27,21,21,17,17,17},new[]{17,25,21,21,19,17,17},new[]{14,17,17,17,17,17,14},
        new[]{30,17,17,30,16,16,16},new[]{14,17,17,17,21,18,13},new[]{30,17,17,30,20,18,17},
        new[]{15,16,16,14,1,1,30},new[]{31,4,4,4,4,4,4},new[]{17,17,17,17,17,17,14},
        new[]{17,17,17,17,17,10,4},new[]{17,17,17,21,21,21,10},new[]{17,17,10,4,10,17,17},
        new[]{17,17,10,4,4,4,4},new[]{31,1,2,4,8,16,31},
        new[]{0,0,0,31,0,0,0},new[]{1,1,2,4,8,16,16},new[]{0,0,0,0,0,6,6},new[]{0,4,4,31,4,4,0}
    };
    const int Letter=0xf1ead8;
    void Legend(string text,Vector3 center,float height,int color=Letter,float tilt=0,float yaw=0)
    {
        Quaternion q=Quaternion.Euler(tilt,yaw,0);
        Vector3 dx=q*Vector3.right*(height/7),dy=q*Vector3.up*(height/7);
        var first=center+dy*3.5f-dx*(text.Length*3-.5f);
        for(int i=0;i<text.Length;i++){
            char c=text[i];
            int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='/'?37:c=='.'?38:c=='+'?39:-1;
            if(k<0)continue;
            if(cockpitFinish||flightDeckFinish){
                EngraveGlyph(k,first+dx*(i*6),dx,dy,color);
                continue;
            }
            for(int row=0;row<7;row++){
                int mask=stencil[k][row];
                for(int col=0;col<5;col++){
                    if((mask&(16>>col))==0)continue;
                    int start=col;
                    while(col<4 && (mask&(8>>col))!=0)col++;
                    var top=first+dx*(i*6+start)-dy*row;
                    var end=top+dx*(col-start+1);
                    Panel(color,top,end,end-dy,top-dy);
                }
            }
        }
    }
    void Fastener(Vector3 center,float radius,float tilt=0)
    {
        var q=Quaternion.Euler(tilt,0,0);
        var d=q*Vector3.back;
        if(flightDeckFinish){
            Rod(Bakelite,center,center+d*.00105f,radius*1.16f,18);
            Rod(Steel,center+d*.00096f,center+d*.00182f,radius,20);
            Rod(Trim,center+d*.0018f,center+d*.00245f,radius*.86f,20);
            var angle=q*Quaternion.Euler(0,0,Mathf.Repeat((center.x*107+center.y*163),130)+14);
            Box(0x0f1114,center+d*.00249f,V(radius*1.49f,radius*.205f,.00016f),angle);
            Box(0x0f1114,center+d*.00250f,V(radius*.203f,radius*.96f,.00018f),angle);
            return;
        }
        Rod(Trim,center,center+d*.0018f,radius,8);
        Box(Bakelite,center+d*.0021f,V(radius*1.47f,radius*.28f,.00045f),q*Quaternion.Euler(0,0,39));
    }
}