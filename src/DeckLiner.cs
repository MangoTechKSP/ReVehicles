using UnityEngine;

internal sealed partial class Jet
{
    // The walking camera and the visible ramp follow the same floor profile.
    // Work in cabin coordinates here, before entering the translated deck.
    void AirbusDeckRamp()
    {
        // The walking height function clamps eye levels, so use the actual
        // change in an adult eye line relative to the starting floor.
        Vector3 At(float x,float z)=>V(x,JetModel.WalkHeight(1,16.52f,z)-1.48f,z);
        Grid(0x434c59,1,1,(u,v)=>At((u-.5f)*.784f,Mathf.Lerp(16.52f,17.363f,v)),true);
        for(int k=1;k<=12;k++){
            float z=16.52f+k*.064f;
            Box(0x313a47,At(0,z)+V(0,.001f,0),V(.695f,.002f,.008f),Quaternion.Euler(21.96f,0,0));
        }
        foreach(int s in new[]{-1,1}){
            if(type==Airliner.A320Neo||acf)
                Box(0x40485a,V(1.027f*s,-.505f,16.97f),V(1.27f,.05f,.86f));
            // Close the triangular void below the galley floor at each side.
            Grid(0x343e4a,1,1,(u,v)=>V(s*.392f,Mathf.Lerp(-.846f,-.479f,v),Mathf.Lerp(16.52f,17.437f,u)),s<0);
            Rod(Trim,At(s*.374f,16.52f),At(s*.374f,17.363f),.005f,8);
            Box(0x3b424d,V(.675f*s,-.845f,17.212f),V(.57f,.049f,.258f));
        }
        Box(Trim,V(0,-.818f,17.399f),V(.758f,.005f,.025f));
    }

    // The close-view camera can render the crew compartment without the
    // external pressure shell. Build the returns into the deck itself.
    // All loft stations are in aircraft space, including the Airbus deck
    // whose parent carries an additional translation.
    void FlightDeckLiner()
    {
        Vector3 shift=DeckOffset;
        float wall=neo?17.437f:shortBoeing||er?17.014f:16.244f;
        float post=neo?17.80f:17.36f;
        float low=neo?.104f:.388f,high=neo?.472f:.619f;
        float header=neo?1.416f:1.396f;
        const float floor=-.484f,depth=-.095f;
        int lining=neo?BusTrim:0x797e84,basePaint=neo?BusFrame:Slate;
        for(int s=-1;s<=1;s+=2){
            // Match each fuselage's actual section, even if the forward
            // barrel has been shortened. Never extrapolate a constant radius.
            Vector3 ShellPoint(float z,float a,float dr=depth)=>Skin(s,z,a,dr)-shift;
            float Angle(float z,float y){
                var center=ShellPoint(z,0);
                float h=ShellPoint(z,Mathf.PI*.5f).y-center.y;
                return Mathf.Asin(Mathf.Clamp((y-center.y)/h,-1,1));
            }
            Vector3 Rear(float z,float a){
                var p=ShellPoint(z,a);
                // The last section meets a straight rear pillar rather
                // than the arced cross-section between the pane corners.
                if(a<=low||a>=high)return p;
                float t=Mathf.InverseLerp(low,high,a);
                var chord=Vector3.Lerp(ShellPoint(z,low),ShellPoint(z,high),t);
                return Vector3.Lerp(p,chord,Mathf.Pow(Mathf.InverseLerp(wall,post,z),5));
            }
            float head=Angle(wall,header);
            Vector3 Side(float z,float t)=>Rear(z,Mathf.Lerp(Angle(z,floor),low,t));
            Vector3 Skirt(Vector3 edge,float t){
                var root=V(s*(neo?.96f:1.245f),floor,edge.z);
                return Vector3.Lerp(root,edge,t);
            }
            Grid(basePaint,8,9,(u,v)=>Side(Mathf.Lerp(wall,post,u),v),s<0);
            Grid(lining,8,8,(u,v)=>Rear(Mathf.Lerp(wall,post,u),Mathf.Lerp(low,high,v)),s<0);
            Grid(lining,8,20,(u,v)=>Rear(Mathf.Lerp(wall,post,u),Mathf.Lerp(high,Mathf.PI*.5f,v)),s<0);
            Grid(Dark,8,1,(u,v)=>Skirt(Side(Mathf.Lerp(wall,post,u),0),v),s<0);

            // Aft pressure-liner return. Keep the 760 mm passage open from
            // the entrance floor to the lintel. Cap the arch above it.
            for(int face=0;face<2;face++){
                Grid(face==0?basePaint:lining,1,24,(u,v)=>{
                    var p=Rear(wall,Mathf.Lerp(Angle(wall,floor),head,v));
                    return Vector3.Lerp(V(s*.38f,p.y,p.z),p,u);
                },(s<0)!=(face==1));
            }
            Vector3 Crown(int k)=>Rear(wall,Mathf.Lerp(head,Mathf.PI*.5f,k/16f));
            var apex=V(0,header,wall-shift.z);
            for(int k=0;k<16;k+=2)Panel(lining,apex,Crown(k),Crown(k+1),Crown(k+2),true);
            Box(basePaint,V(.394f*s,(header+floor)*.5f,wall-shift.z+.011f),V(.027f,header-floor,.03f));
            Box(Steel,apex+V(.19f*s,.016f,.01f),V(.38f,.032f,.027f));
            // Insulation joints and sill kick strip follow the loft.
            for(int k=0;k<2;k++){
                float z=Mathf.Lerp(wall,post,k==0?.15f:.86f);
                Grid(Guard,1,16,(u,v)=>Rear(z+.004f*u,Mathf.Lerp(Angle(z,floor),high,v))-V(.003f*s,0,0),s<0);
                for(int j=0;j<4;j++){
                    var stud=Side(z,.16f+j*.237f);
                    Rod(Al,stud,stud-V(.007f*s,0,0),.006f,8);
                }
            }
            Grid(Steel,8,1,(u,v)=>Side(Mathf.Lerp(wall,post,u),.088f+.022f*v)-V(.004f*s,0,0),s<0);
            var frame=Rear(post,low);
            var upper=Rear(post,high);
            Rod(basePaint,frame,upper,.022f,12);
            // Tie the offset reveal back into the original sloping post.
            Grid(basePaint,1,8,(u,v)=>Vector3.Lerp(Vector3.Lerp(frame,upper,v),
                Vector3.Lerp(ShellPoint(post,low,-.035f),ShellPoint(post,high,-.035f),v),u),s>0);

            // Two side panes, with separate cheek fairings in each family.
            // Interpolate the uncut skin below the belt and warp only the
            // upper portion according to the nose's actual sill line.
            var right=neo?V(s*1.617f,.064f,18.43f):V(s*1.49f,.504f,18.11f);
            var nose=neo?V(s*1.004f,.156f,19.365f):V(s*1.125f,.55f,18.83f);
            var cut=new[]{Skin(s,post,low),right,nose};
            float[] blend=neo?new[]{low,.221f,.63f}:new[]{low,.355f,.585f};
            for(int i=0;i<2;i++){
                Vector3 Cheek(float u,float v){
                    var e=Vector3.Lerp(cut[i],cut[i+1],u);
                    float a=Mathf.Lerp(blend[i],blend[i+1],u);
                    float theta=Mathf.Lerp(Angle(e.z,floor),a,v);
                    var delta=e-Skin(s,e.z,a);
                    float k=Mathf.Pow(Mathf.InverseLerp(-.25f,a,theta),neo?2.1f:2.3f);
                    return ShellPoint(e.z,theta)+delta*(k*v);
                }
                Grid(basePaint,14,12,Cheek,s<0);
                Grid(Dark,14,1,(u,v)=>Skirt(Cheek(u,0),v),s<0);
                Grid(lining,14,1,(u,v)=>{
                    var e=Vector3.Lerp(cut[i],cut[i+1],u)-shift;
                    return Vector3.Lerp(Cheek(u,1),e-V(.031f*s,.009f,0),v);
                },s<0);
                Grid(Guard,14,1,(u,v)=>Cheek(u,.925f+.012f*v)-V(.004f*s,0,0),s<0);
                Rod(basePaint,Cheek(0,1),Cheek(1,1),.014f,10);
            }
        }
    }
}
