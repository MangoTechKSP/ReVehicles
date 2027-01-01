using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static partial class Studio
{
    // Bake in Unity coordinates. Local +Z is the jet nose, part +Y is the nose.
    // One draw per catalogue entry. The live module owns all flight colliders.
    static readonly int[] cataloguePaint={
        0xf4f5f5,0xd9dfe6,0xb9c3ca,0x929ea9,0x6c7783,0x434b53,0x252c35,0x12161d,
        0x0d2647,0x225286,0x2587bc,0x33acae,0xefa52e,0xed6226,0xac212d,0x544776
    };
    static float PaintU(Color c)
    {
        float best=float.MaxValue;int index=0;
        for(int i=0;i<cataloguePaint.Length;i++){
            int v=cataloguePaint[i];
            float d=new Vector3(c.r*255-(v>>16),c.g*255-((v>>8)&255),c.b*255-(v&255)).sqrMagnitude;
            if(d<best){best=d;index=i;}
        }
        return (index+.5f)/cataloguePaint.Length;
    }
    static void ExportEditorModels()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        Directory.CreateDirectory(dest);
        var tex=new Texture2D(512,32,TextureFormat.RGB24,false){hideFlags=HideFlags.DontUnloadUnusedAsset};
        for(int x=0;x<512;x++){
            int rgb=cataloguePaint[x/32];
            for(int y=0;y<32;y++)tex.SetPixel(x,y,new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
        }
        tex.Apply();
        File.WriteAllBytes(Path.Combine(dest,"RVPalette.png"),tex.EncodeToPNG());
        SetupScene().transform.position=Vector3.down*8;
        prefix="Catalogue-";
        int count=0;
        using(var log=new StreamWriter(Path.Combine(dest,"measurements.csv"))){
            log.WriteLine("model,span,length,height,tail,nose,gearFwd,gearMain,proxySpan,proxyLength,proxyHeight,vertices");
            string only=Environment.GetEnvironmentVariable("RV_CATALOGUE_MODEL");
            foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
                if(!string.IsNullOrEmpty(only)&&only!=type.ToString())continue;
                var go=new GameObject(type.ToString());
                var jet=new Jet(go.transform,type);
                try{
                    var parked=JetModel.WingResponse.Parked(type);
                    jet.Pose(0,0,0,0,0,0,1,0,parked,.02f);
                    var full=new Bounds(Vector3.zero,Vector3.zero);
                    foreach(var f in jet.root.GetComponentsInChildren<MeshFilter>()){
                        var r=f.GetComponent<MeshRenderer>();
                        if(!r||!r.enabled||!f.sharedMesh||!f.sharedMesh.isReadable)continue;
                        var matrix=f.transform.localToWorldMatrix;
                        foreach(var p in f.sharedMesh.vertices)full.Encapsulate(matrix.MultiplyPoint3x4(p));
                    }
                    jet.Range(80,false);
                    jet.Pose(0,0,0,0,0,0,1,0,parked,.02f);
                    var shell=jet.root.Find("Distant shell");
                    var vs=new List<Vector3>();var ns=new List<Vector3>();
                    var uv=new List<Vector2>();var tri=new List<int>();
                    float center=JetModel.Center(type);
                    foreach(var f in shell.GetComponentsInChildren<MeshFilter>(true)){
                        var mesh=f.sharedMesh;
                        var mt=f.GetComponent<MeshRenderer>().sharedMaterials;
                        int start=vs.Count;
                        var matrix=f.transform.localToWorldMatrix;
                        foreach(var v in mesh.vertices)vs.Add(matrix.MultiplyPoint3x4(v));
                        foreach(var n in mesh.normals)ns.Add(matrix.MultiplyVector(n).normalized);
                        var old=mesh.uv;
                        var colors=new Vector2[mesh.vertexCount];
                        for(int s=0;s<mesh.subMeshCount;s++){
                            var material=mt[s];
                            var swatch=material.mainTexture as Texture2D;
                            foreach(int i in mesh.GetTriangles(s)){
                                var color=material.color;
                                if(swatch&&swatch.height==1&&old.Length==colors.Length)
                                    color*=swatch.GetPixel((int)(old[i].x*swatch.width),0);
                                colors[i]=new Vector2(PaintU(color),.5f);
                                tri.Add(start+i);
                            }
                        }
                        uv.AddRange(colors);
                    }
                    var ext=new Bounds(Vector3.zero,Vector3.zero);
                    foreach(var p in vs)ext.Encapsulate(p);
                    if(vs.Count>65000||vs.Count<100||vs.Count!=ns.Count||ext.size.z<24)
                        throw new Exception("Invalid catalogue mesh "+type+" "+vs.Count+" "+ns.Count+" "+ext);
                    log.WriteLine(FormattableString.Invariant($"{type},{full.size.x:F3},{full.size.z:F3},{full.size.y:F3},{full.min.z-center:F3},{full.max.z-center:F3},{JetModel.NoseStation(type)-center:F3},{JetModel.MainStation(type)-center:F3},{ext.size.x:F3},{ext.size.z:F3},{ext.size.y:F3},{vs.Count}"));
                    log.Flush();
                    // Match the parked model's actual limits, including stretched variants.
                    var scale=new Vector3(full.size.x/ext.size.x,full.size.y/ext.size.y,full.size.z/ext.size.z);
                    for(int i=0;i<vs.Count;i++)vs[i]=Vector3.Scale(vs[i]-ext.center,scale)+full.center;
                    WriteCatalogue(type.ToString(),center,vs,ns,uv,tri);
                    Debug.Log($"RVTEST catalogue {type} {ext.size} -> {full.size} ({vs.Count})");
                    if(type==Airliner.Max9||type==Airliner.Concorde||type==Airliner.A388){
                        jet.root.gameObject.SetActive(false);
                        var preview=new Mesh{vertices=vs.ToArray(),normals=ns.ToArray(),uv=uv.ToArray(),triangles=tri.ToArray()};
                        go.AddComponent<MeshFilter>().sharedMesh=preview;
                        var coat=new Material(Shader.Find("Standard")){mainTexture=tex};
                        go.AddComponent<MeshRenderer>().sharedMaterial=coat;
                        Shot(type.ToString(),full.center+new Vector3(-1.16f,.60f,1.04f)*Mathf.Max(full.size.x,full.size.z),full.center,33);
                        UnityEngine.Object.DestroyImmediate(preview);
                        UnityEngine.Object.DestroyImmediate(coat);
                    }
                }finally{
                    jet.Release();UnityEngine.Object.DestroyImmediate(go);
                }
                if(++count%4==0){UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate();GC.Collect();}
            }
        }
        UnityEngine.Object.DestroyImmediate(tex);
        if(count==0)throw new ArgumentException("Unknown catalogue model");
        Debug.Log($"RVTEST exported {count} catalogue models");
    }

    static void WriteCatalogue(string name,float center,List<Vector3> vs,List<Vector3> ns,List<Vector2> uv,List<int> tri)
    {
        using(var b=new BinaryWriter(File.Create(Path.Combine(dest,name+".mu")))){
            void V3(float x,float y,float z){b.Write(x);b.Write(y);b.Write(z);}
            b.Write(76543);b.Write(5);b.Write(name);b.Write("RV"+name);
            V3(0,0,0);V3(0,0,0);b.Write(1f);V3(1,1,1);
            b.Write(24);b.Write("Untagged");b.Write(0);
            b.Write(7);b.Write(13);b.Write(vs.Count);b.Write(1);
            b.Write(14);foreach(var v in vs)V3(v.x,v.z-center,-v.y);
            b.Write(15);foreach(var v in uv){b.Write(v.x);b.Write(v.y);}
            b.Write(17);foreach(var n in ns)V3(n.x,n.z,-n.y);
            b.Write(19);b.Write(tri.Count);foreach(int t in tri)b.Write(t);
            b.Write(22);b.Write(8);b.Write(true);b.Write(true);b.Write(1);b.Write(0);
            b.Write(28);b.Write(false);V3(1.5f,4,1.5f);V3(0,0,0);
            b.Write(10);b.Write(1);b.Write("RVPaint");b.Write("KSP/Diffuse");b.Write(1);
            b.Write("_MainTex");b.Write(4);b.Write(0);b.Write(1f);b.Write(1f);b.Write(0f);b.Write(0f);
            b.Write(12);b.Write(1);b.Write("RVPalette.png");b.Write(0);
        }
    }
}
