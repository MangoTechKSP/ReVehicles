using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using UnityEngine.Rendering;
public static class Studio
{
    static readonly string dest=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Pics"));
    static Camera cam;
    static void Shot(string name,Vector3 eye,Vector3 aim,float fov)
    {
        cam.transform.position=eye;cam.transform.LookAt(aim);cam.fieldOfView=fov;
        var rt=new RenderTexture(1440,900,24){antiAliasing=4};
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var px=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        px.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);px.Apply();
        File.WriteAllBytes(Path.Combine(dest,"737-9-"+name+".png"),px.EncodeToPNG());
        Debug.Log("RVTEST "+name+" "+px.GetPixel(720,450));
        RenderTexture.active=null;cam.targetTexture=null;Object.DestroyImmediate(px);rt.Release();
    }
    static void Sun(Vector3 dir,float intensity,Color color)
    {
        var l=new GameObject().AddComponent<Light>();l.type=LightType.Directional;
        l.color=color;l.intensity=intensity;l.transform.forward=dir;l.shadows=intensity>.4f?LightShadows.Soft:LightShadows.None;
    }
    public static void Run()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var jet=new Jet(null);
        var fs=jet.root.GetComponentsInChildren<MeshFilter>();
        Bounds bounds=new Bounds(Vector3.zero,Vector3.zero);
        foreach(var m in fs)bounds.Encapsulate(m.GetComponent<Renderer>().bounds);
        Debug.Log("RVTEST bounds "+bounds.size.ToString("F3")+" renderers "+fs.Length+" triangles "+fs.Sum(m=>m.sharedMesh.triangles.Length/3)+" passes "+fs.Sum(m=>m.sharedMesh.subMeshCount));
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=100;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.68f,.76f,.88f);
        RenderSettings.ambientEquatorColor=new Color(.52f,.56f,.61f);
        RenderSettings.ambientGroundColor=new Color(.34f,.36f,.41f);
        Sun(new Vector3(.55f,-1,-.6f),.62f,new Color(1,.93f,.81f));
        Sun(new Vector3(-.7f,-.32f,.52f),.23f,new Color(.75f,.89f,1));
        cam=new GameObject().AddComponent<Camera>();cam.nearClipPlane=.035f;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.69f,.77f,.86f);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.position=Vector3.down*3.21f;ground.transform.localScale=Vector3.one*60;
        ground.GetComponent<Renderer>().sharedMaterial=new Material(Shader.Find("Standard")){color=new Color(.36f,.38f,.41f)};
        Shot("apron",new Vector3(-34,11,37),new Vector3(0,1,0),34);
        Shot("engine",new Vector3(-9,-.2f,10),new Vector3(-5,-1.6f,3),35);
        jet.Occupants(10);
        Shot("cabin",new Vector3(0,1.015f,-10.9f),new Vector3(0,.66f,8),68);
        Shot("premium",new Vector3(.12f,.9f,14.58f),new Vector3(-.55f,.45f,11.25f),68);
        jet.Occupants(0);
        Shot("deck",new Vector3(0,.775f,17.44f),new Vector3(0,.406f,18.32f),80);
        jet.Pose(.45f,.3f,.4f,.85f,.8f,0,0,.6f,1.7f,.02f);
        for(int i=0;i<100;i++)jet.Pose(.45f,.3f,.4f,.85f,.8f,0,0,.6f,1.7f,.02f);
        ground.SetActive(false);
        Shot("controls",new Vector3(-24,12,-28),new Vector3(0,.6f,0),44);
    }
}
