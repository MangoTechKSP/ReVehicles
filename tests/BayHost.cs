using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    // Sweep the actual generated tyre vertices and the two hinged panels.
    // The programme samples the loaded stance separately from the airborne
    // retraction and drives the production controller's gear time function.
    public static void BayChecks()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        Sun(new Vector3(.54f,.9f,.29f),.36f,new Color(1,.94f,.89f));
        ground.SetActive(false);
        string focus=Environment.GetEnvironmentVariable("RV_DECK_FOCUS");
        int passed=0,failed=0;
        foreach(var type in new[]{Airliner.Max9,Airliner.Max8,Airliner.B738,Airliner.B739,Airliner.B737,Airliner.B736}){
            if(!string.IsNullOrEmpty(focus)&&Array.IndexOf(focus.Split(','),type.ToString())<0)continue;
            var jet=new Jet(null,type);
            try{
                prefix=type+"-";
                CheckCycle(jet,ground);
                passed++;
            }catch(Exception e){
                Debug.LogError("RVFAIL wheel "+type+" "+e.Message+" "+e.StackTrace);failed++;
            }finally{jet.Release();}
        }
        Debug.Log($"RVTEST wheel cycles {passed} passed, {failed} failed");
        if(failed!=0||passed==0)throw new Exception("Wheel regressions");
    }
    static void CheckCycle(Jet jet,GameObject ground)
    {
        void Assert(bool ok,string why){if(!ok)throw new Exception(why);}
        var type=jet.type;
        bool hero=type==Airliner.Max9;
        var wings=JetModel.WingResponse.Parked(type);
        float z=JetModel.MainStation(type);
        void Pose(float position)=>jet.Pose(0,0,0,0,0,0,position,0,wings,.1f);
        Vector3 aim=new Vector3(-2,-1.65f,z);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>(true);
        MeshFilter Pair(int s)=>meshes.Single(m=>m.name=="Wheel pair "+s);
        var pairs=new[]{Pair(-1),Pair(1)};
        var nose=Pair(0);
        jet.ResetContacts(0);
        for(int i=0;i<3;i++)jet.Contact(i,0,0,0);
        Pose(1);
        bool shortNG=jet.six||jet.seven;
        float r=shortNG?.55245f:.56515f;
        foreach(int side in new[]{-1,0,1}){
            var t=Pair(side);
            var hub=t.transform.position;
            Assert(Mathf.Abs(hub.x-2.86f*side)<.0001f,"main track");
            Assert(Mathf.Abs(hub.z-(side==0?JetModel.NoseStation(type):z))<.0001f,"wheelbase");
            var points=t.sharedMesh.vertices;
            float radius=side==0?.3429f:r;
            Assert(Mathf.Abs(hub.y-radius+3.2f)<.0002f,"stance");
            // Use unloaded crown vertices for the pair spacing, independent of caps.
            var crown=points.Where(p=>p.y>radius-.00005f&&p.x>0).ToArray();
            float spacing=crown.Min(p=>p.x)+crown.Max(p=>p.x);
            Assert(Mathf.Abs(spacing-(side==0?.41f:.86f))<.001f,"dual spacing "+spacing);
        }
        VerifyBoeingCovers(jet);
        var flaps=new MeshFilter[2];
        var panelPoints=new Vector3[2][];
        float panelGap=1;
        for(int j=0;j<2;j++){
            int side=j==0?-1:1;
            flaps[j]=meshes.Single(m=>m.name=="NG door inner "+side);
            panelPoints[j]=flaps[j].sharedMesh.vertices;
        }
        void PanelClearance(int k){
            var frame=pairs[k].transform.parent.worldToLocalMatrix*flaps[k].transform.localToWorldMatrix;
            foreach(var v in panelPoints[k]){
                var p=frame.MultiplyPoint3x4(v);
                float d=Mathf.Sqrt(p.y*p.y+p.z*p.z)-r;
                float lateral=Mathf.Abs(Mathf.Abs(p.x)-.43f)-(shortNG?.2032f:.20955f);
                // Conservative cylindrical bound includes both shoulders.
                panelGap=Mathf.Min(panelGap,Mathf.Max(d,lateral));
            }
        }
        for(int step=0;step<=18;step++)for(int k=0;k<2;k++){
            jet.Contact(2*k,-.20f+.025f*step,0,0);
            PanelClearance(k);
        }
        for(int i=0;i<3;i++)jet.Contact(i,0,0,0);
        if(hero){
            ground.SetActive(true);
            Shot("brakes",new Vector3(-3.12f,-2.2f,z-2.19f),new Vector3(-2.86f,-2.04f,z),44);
            Shot("stance",new Vector3(-4.96f,-2.61f,z+3.83f),new Vector3(-2.65f,-1.94f,z),42);
            ground.SetActive(false);
            Shot("mains",new Vector3(-1.24f,-3.03f,z-6.74f),new Vector3(0,-1.99f,z),47);
        }
        for(int i=0;i<3;i++)jet.Contact(i,.02f,0,89);
        jet.ResetContacts(.02f);
        var points0=pairs[0].sharedMesh.vertices;
        var points1=pairs[1].sharedMesh.vertices;
        float link=0,minSeal=1,roof=-10,belly=0,travel=1;
        var gesture=new GearGesture();
        gesture.Begin(0,1,350,400,75,false);
        Assert(gesture.Update(0,1,350,338,false)&&gesture.Order==true,"retract gesture");
        float[] previous={10,10};
        for(int i=0;i<=80;i++){
            if(i>0)travel=JetModel.GearTravel(type,travel,gesture.Order.Value,.1f);
            var lastMain=pairs[0].transform.localRotation;
            var lastNose=nose.transform.localRotation;
            jet.ResetContacts(.1f,false,travel,true);
            if(i==0||i==15||i==39||i==68){
                // 89 m/s at lift-off. The main pair stops first. Nose
                // snubbers are only reached in the last part of the cycle.
                bool mainTurns=Quaternion.Angle(lastMain,pairs[0].transform.localRotation)>.1f;
                bool noseTurns=Quaternion.Angle(lastNose,nose.transform.localRotation)>.1f;
                Assert(mainTurns==(i==0)&&noseTurns==(i<68),"wheel arrest at sample "+i);
            }
            Pose(travel);
            CheckStays(jet);
            if(hero&&i%20==0)Shot("gear-"+(100-i*5/4),new Vector3(-4.32f,-4.21f,z-3.54f),aim,49);
            for(int k=0;k<4;k++)link=Mathf.Max(link,jet.SixLinkError(k));
            for(int k=0;k<2;k++){
                PanelClearance(k);
                var pair=pairs[k];
                Assert(pair.gameObject.activeInHierarchy,"hidden main "+k);
                float x=Mathf.Abs(pair.transform.position.x);
                Assert(x<previous[k]+.0001f,"reversed travel");
                previous[k]=x;
                var frame=pair.transform.localToWorldMatrix;
                foreach(var v in k==0?points0:points1){
                    Vector3 p=frame.MultiplyPoint3x4(v);
                    if(i==80)belly=Mathf.Min(belly,p.y);
                    if(p.y< -2.03f||Mathf.Abs(p.x)>1.755f)continue;
                    roof=Mathf.Max(roof,p.y);
                    float dx=Mathf.Max(0,jet.NgWheelX-Mathf.Abs(p.x)),dz=p.z-z;
                    minSeal=Mathf.Min(minSeal,Jet.NgThroat-.04f-Mathf.Sqrt(dx*dx+dz*dz));
                }
            }
        }
        Debug.Log($"RVTEST geometry wheel {type} travel {travel} link {link:F7} door {panelGap:F4} seal {minSeal:F4} top {roof:F4} face {belly:F4}");
        if(hero){
            Shot("bays",new Vector3(-.83f,-6.08f,z-1.58f),new Vector3(0,-1.67f,z),48);
            Shot("belly",new Vector3(-6.27f,-6.57f,z-9.42f),new Vector3(0,-1.28f,z),48);
        }
        Assert(travel<.001f&&!nose.gameObject.activeInHierarchy,"nose closure");
        Assert(link<.0001f&&panelGap>.002f&&minSeal>.002f&&roof<-.58f&&belly> -2.025f,"clearance");
        var stop=pairs[1].transform.localRotation;
        jet.ResetContacts(.2f,false,0,true);
        Assert(Quaternion.Angle(stop,pairs[1].transform.localRotation)<.001f,"wheel spinning in bay");
        gesture.Begin(1,3,420,380,75,true);
        Assert(gesture.Update(1,3,422,448,true)&&gesture.Order==false,"extend gesture");
        for(int i=0;i<81;i++){
            travel=JetModel.GearTravel(type,travel,gesture.Order.Value,.1f);
            Pose(travel);
            for(int k=0;k<2;k++){
                float x=Mathf.Abs(pairs[k].transform.position.x);
                Assert(x+.0001f>=previous[k],"extension reversal");
                previous[k]=x;
            }
        }
        Assert(travel==1&&nose.gameObject.activeInHierarchy&&Mathf.Abs(previous[0]-2.86f)<.0002f,"extension lock");
    }
}
