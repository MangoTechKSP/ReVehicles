using UnityEngine;

internal sealed partial class Jet
{
    // Reuse the HUD stroke paths for the Dreamliner display atlas.
    // Alpha masks are rasterized once and cached across both seats and all
    // aircraft. Drawing text needs no font lookup or texture allocation.
    static class DisplayFace789
    {
        static readonly byte[][][] masks=new byte[5][][];
        internal static byte[] Coverage(int size,int glyph)
        {
            var set=masks[size]??(masks[size]=new byte[43][]);
            if(set[glyph]!=null)return set[glyph];
            int w=size*4,h=size*5;
            var mask=set[glyph]=new byte[w*h];
            string line=glyph==37?"3031":glyph==38?"0069":glyph==40?"0565|3238":
                glyph==41?"0069|0709191707|4051526040":glyph==42?"0060":Projector789.outlines[glyph];
            float weight=.324f*size;
            var a=Vector2.zero;
            bool drawn=false;
            for(int i=0;i<line.Length;){
                if(line[i]=='|'){drawn=false;i++;continue;}
                var b=new Vector2((line[i++]-'0')*(w-size-1)/6f+weight,
                    (line[i++]-'0')*(h-1-weight*2)/9f+weight);
                if(drawn){
                    Vector2 ab=b-a;
                    float inv=1f/Mathf.Max(.0001f,ab.sqrMagnitude);
                    for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                        var d=new Vector2(x,y)-a;
                        var near=d-ab*Mathf.Clamp01(Vector2.Dot(d,ab)*inv);
                        int n=y*w+x;
                        float alpha=Mathf.Clamp01(weight+.56f-near.magnitude);
                        if(alpha*255>mask[n])mask[n]=(byte)Mathf.RoundToInt(alpha*255);
                    }
                }
                a=b;drawn=true;
            }
            return mask;
        }
    }
    void Text789(int x,int y,string title,int rgb,int size)
    {
        int w=4*size,h=5*size;
        int red=(rgb>>16)&255,green=(rgb>>8)&255,blue=rgb&255;
        foreach(char c in title){
            int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='.'?37:c=='/'?38:c=='+'?40:c=='%'?41:c=='_'?42:39;
            if(k!=39){
                byte[] mask=DisplayFace789.Coverage(size,k);
                for(int j=0;j<h;j++){
                    if(y+j<0||y+j>=H)continue;
                    int start=(y+j)*W+x;
                    for(int i=0;i<w;i++){
                        int m=mask[j*w+i];
                        if(m==0||x+i<0||x+i>=W)continue;
                        var bg=ink[start+i];
                        ink[start+i]=new Color32((byte)((red*m+bg.r*(255-m))/255),
                            (byte)((green*m+bg.g*(255-m))/255),(byte)((blue*m+bg.b*(255-m))/255),255);
                    }
                }
            }
            x+=w;
        }
    }
    const float CduAngle789=63;
    static readonly Vector3 CduOrigin789=new Vector3(0,.501f,28.279f);
    static readonly Quaternion CduTilt789=Quaternion.Euler(CduAngle789,0,0);
    internal static Vector3 CduEye789(int seat)=>CduOrigin789+V(seat==0?-.135f:.135f,.693f,-.304f);
    internal static Vector3 CduAim789(int seat)=>CduOrigin789+V(seat==0?-.133f:.133f,0,0);
    void CduKeys789()
    {
        station777=new PilotStation777();
        for(int side=-1;side<=1;side+=2){
            int seat=side<0?0:1;
            var origin=CduOrigin789+Vector3.right*(.296f*side);
            Vector3 P(float x,float y,float z)=>origin+CduTilt789*V(x,y,-z);
            CastPanel(0x394043,origin,V(.154f,.389f,.049f),CduTilt789,.009f);
            CastPanel(0x282d30,P(0,0,.024f),V(.140f,.375f,.006f),CduTilt789,.005f);
            foreach(int h in new[]{-1,1}){
                Fastener(P(h*.065f,.180f,.028f),.0032f,CduAngle789);
                Fastener(P(h*.065f,-.180f,.028f),.0032f,CduAngle789);
            }
            void Key(float x,float y,float w,float h,string label,int id,int paint=0x191d21)=>
                Keycap388(P(x,y,.029f),w,h,label,Command.Key777,128*seat+id,CduAngle789,-1,paint);
            Legend("LOWER MFD",P(0,.178f,.0275f),.008f,Letter,CduAngle789);
            for(int k=0;k<5;k++)Key((k%3-1)*.043f,.155f-k/3*.025f,.038f,.018f,Cdu777[k],40+k,0x30383e);
            Key(.043f,.130f,.038f,.018f,"NEXT",39,0x394044);
            for(int k=0;k<12;k++){
                string name=k==9?".":k==10?"0":k==11?"CLR":(k+1).ToString();
                Key((k%3-1)*.032f,.099f-k/3*.023f,.024f,.018f,name,k==9?36:k==10?26:k==11?37:k+27);
            }
            for(int i=0;i<26;i++)
                Key((i%5-2)*.026f,-.002f-i/5*.023f,.021f,.0175f,((char)('A'+i)).ToString(),i);
            Key(.013f,-.117f,.075f,.018f,"EXEC",38,0x4e5459);
            Legend("FIELD",P(0,-.141f,.0276f),.0076f,Letter,CduAngle789);
            for(int k=0;k<3;k++){
                Keycap388(P((k-1)*.041f,-.160f,.029f),.034f,.018f,(k+1).ToString(),
                    Command.Line777,seat*12+k,CduAngle789,-1,0x333b40);
            }
        }
        var originCentre=CduOrigin789+CduTilt789*Vector3.back*.023f;
        CastPanel(0x1a2023,originCentre,V(.428f,.371f,.013f),CduTilt789,.004f);
    }

    void CduDisplay789(int seat,int kt,int ft,int frequency)
    {
        var box=station777;
        var p=box.Pilot[seat];
        int x=1600+seat*224;
        Fill(x,0,220,306,0x090f19);
        Fill(x,275,220,28,0x2a374d);
        Word(x+8,284,seat==0?"CDU L":"CDU R",Cw,2);
        Word(x+147,284,Cdu777[p.Page],Cc,2);
        for(int k=0;k<3;k++){
            int y=250-48*k;
            bool route=p.Page<=1,mcp=p.Page==4,sel=(p.Page==0||mcp)&&p.Field==k;
            string name=route?Init333[k]:mcp?Targets333[k]:p.Page==2?k==0?"GS KT":k==1?"ALT FT":"V/S FPM":
                k==0?"TRUE HDG":k==1?"QNH":"NM";
            string value=route?box.Route[k]:mcp?Mathf.RoundToInt(k==0?telemetry789.SelSpeed:k==1?telemetry789.SelHdg:telemetry789.SelAlt).ToString():
                p.Page==2?(k==0?Mathf.RoundToInt(telemetry789.GroundSpeed):k==1?ft:Mathf.RoundToInt(telemetry789.Climb)).ToString():
                (k==0?Mathf.RoundToInt(telemetry789.Heading):k==1?controls789[seat].Pressure:ranges789[controls789[seat].Range]).ToString();
            if(sel)Fill(x+2,y-23,216,41,0x18263a);
            Word(x+8,y,(k+1)+" "+name,Cw,2);
            Word(x+72,y-20,value==""?"----":value,sel?Cc:Cg,2);
        }
        Fill(x+5,125,210,1,0x545c66);
        Word(x+10,102,"VHF",Cw,2);
        Word(x+89,102,(frequency/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Cc,2);
        Word(x+10,77,"GS "+Mathf.RoundToInt(telemetry789.GroundSpeed)+" KT",Cw,2);
        Word(x+10,54,"CAS "+kt+" KT",Cw,2);
        Fill(x+6,7,208,32,0x1c2739);
        Word(x+13,17,p.Error.Length>0?p.Error:p.Input.Length==0?"_":p.Input,p.Error.Length>0?Ca:Cc,2);
    }
}
