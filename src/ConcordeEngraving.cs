using UnityEngine;

internal sealed partial class Jet
{
    // Original condensed instrument alphabet. Each token is a pair of
    // hexadecimal pen coordinates on an 8 by 12 cap grid. A slash lifts
    // the pen. Legends and the luminous drum windows share these outlines.
    static readonly Vector4[][] engraved=Engraving();
    static Vector4[][] Engraving()
    {
        string[] strokes={
            "20 60 71 82 8A 7B 6C 2C 1B 0A 02 11 20",
            "19 4C 40/10 70",
            "09 0A 1B 2C 6C 7B 8A 88 77 02 00 80",
            "0C 8C 46 66 75 84 82 71 60 20 11 02",
            "60 6C 04 03 83",
            "8C 1C 07 57 76 85 82 71 60 20 11 02",
            "8A 7B 6C 3C 1B 09 02 11 20 60 71 82 85 76 67 37 05",
            "0C 8C 87 54 30",
            "26 16 07 0A 1B 2C 6C 7B 8A 87 76 66 26 15 04 02 11 20 60 71 82 84 75 66",
            "02 11 20 50 71 83 8A 7B 6C 2C 1B 0A 07 16 25 55 87",
            "00 4C 80/14 74",
            "00 0C 6C 7B 8A 88 77 66 06/66 75 84 82 71 60 00",
            "89 7B 5C 3C 1B 09 03 11 30 50 71 83",
            "00 0C 5C 7B 89 83 71 50 00",
            "8C 0C 00 80/06 66",
            "8C 0C 00/06 66",
            "89 7B 5C 3C 1B 09 03 11 30 50 71 83 86 56",
            "0C 00/06 86/8C 80",
            "1C 7C/4C 40/10 70",
            "3C 8C 82 71 60 20 11 03",
            "0C 00/8C 04/36 80",
            "0C 00 80",
            "00 0C 44 8C 80",
            "00 0C 80 8C",
            "30 50 71 83 89 7B 5C 3C 1B 09 03 11 30",
            "00 0C 6C 7B 8A 88 77 66 06",
            "30 50 71 83 89 7B 5C 3C 1B 09 03 11 30/53 80",
            "00 0C 6C 7B 8A 88 77 66 06/46 80",
            "8A 7B 6C 2C 1B 0A 08 17 76 85 82 71 60 20 11 02",
            "0C 8C/4C 40",
            "0C 03 11 30 50 71 83 8C",
            "0C 40 8C",
            "0C 20 47 60 8C",
            "0C 80/00 8C",
            "0C 46 8C/46 40",
            "0C 8C 00 80",
            "06 86","00 8C","30 31 41 40 30","06 86/4A 42"
        };
        int Digit(char c)=>c<='9'?c-'0':c-'A'+10;
        var result=new Vector4[strokes.Length][];
        for(int k=0;k<strokes.Length;k++){
            var segments=new System.Collections.Generic.List<Vector4>();
            foreach(string path in strokes[k].Split('/')){
                int x=-1,y=-1;
                foreach(string point in path.Split(' ')){
                    int u=Digit(point[0]),v=Digit(point[1]);
                    if(x>=0)segments.Add(new Vector4(x,y,u,v));
                    x=u;y=v;
                }
            }
            result[k]=segments.ToArray();
        }
        return result;
    }

    // Short square caps meet at the joins. Reuse the face's normal and
    // material batch, including the dimmable ink and angled panel surfaces.
    void EngraveGlyph(int k,Vector3 top,Vector3 dx,Vector3 dy,int ink)
    {
        foreach(var edge in engraved[k]){
            var a=top+dx*(.5f+.5f*edge.x)-dy*(6.5f-.5f*edge.y);
            var b=top+dx*(.5f+.5f*edge.z)-dy*(6.5f-.5f*edge.w);
            float u=edge.z-edge.x,v=edge.w-edge.y;
            float r=.373f/Mathf.Sqrt(u*u+v*v);
            Vector3 normal=(dy*u-dx*v)*r,cap=(dx*u+dy*v)*(r*.82f);
            Panel(ink,a+normal-cap,b+normal+cap,b-normal+cap,a-normal-cap);
        }
    }

    // Analytic distance to the same strokes, sampled once at atlas creation.
    // The transparent gutter retains the stroke colour to prevent dark
    // mipmap fringes on the inclined and zoomed-out instrument glass.
    static Color32[] LuminousCharacters()
    {
        const int width=1024;
        var pixels=new Color32[width*512];
        for(int row=0;row<512;row++){
            var color=row<256?new Color32(255,198,108,0):new Color32(235,240,203,0);
            for(int x=0;x<width;x++)pixels[row*width+x]=color;
        }
        for(int k=0;k<engraved.Length;k++){
            foreach(var edge in engraved[k]){
                int x0=k%16*64+16+(int)edge.x*4,y0=k/16*64+8+(int)edge.y*4;
                int x1=x0+(int)(edge.z-edge.x)*4,y1=y0+(int)(edge.w-edge.y)*4;
                int dx=x1-x0,dy=y1-y0;
                float scale=1f/(dx*dx+dy*dy);
                for(int y=Mathf.Min(y0,y1)-4;y<=Mathf.Max(y0,y1)+4;y++)
                for(int x=Mathf.Min(x0,x1)-4;x<=Mathf.Max(x0,x1)+4;x++){
                    float a=x+.5f-x0,b=y+.5f-y0;
                    float t=Mathf.Clamp01((a*dx+b*dy)*scale);
                    a-=t*dx;b-=t*dy;
                    int index=y*width+x;
                    byte alpha=(byte)(255*Mathf.Clamp01(3.94f-Mathf.Sqrt(a*a+b*b)));
                    if(alpha>pixels[index].a)pixels[index].a=pixels[index+width*256].a=alpha;
                }
            }
        }
        return pixels;
    }
}
