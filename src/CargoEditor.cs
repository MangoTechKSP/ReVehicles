using System.Collections.Generic;
using UnityEngine;

public sealed partial class RVJet
{
    // Temporary editor geometry only. Never traverse the Part hierarchy to hide
    // anything, as attached payloads and their colliders belong to other parts.
    GameObject cargoView;
    Material cargoPaint;
    readonly List<Renderer> coveredRenderers=new List<Renderer>();
    readonly List<Collider> coveredHulls=new List<Collider>();

    [KSPEvent(guiActiveEditor=true,guiActive=false,guiName="Toggle cargo loading view")]
    public void ToggleCargoLoading()
    {
        if(!HighLogic.LoadedSceneIsEditor||!model)return;
        if(cargoView){CloseCargoView();return;}
        var forward=part.FindAttachNode("cargoFwd");
        var aft=part.FindAttachNode("cargoAft");
        if(forward==null||aft==null)return;
        cargoView=new GameObject("RV cargo work surfaces");
        cargoView.transform.SetParent(part.transform,false);
        cargoPaint=new Material(Shader.Find("KSP/Diffuse")??Shader.Find("Standard"));
        if(cargoPaint.HasProperty("_Color"))cargoPaint.color=new Color(.12f,.49f,.59f);
        foreach(var node in new[]{forward,aft}){
            // Keep a selectable surface just below each stack node so the
            // aircraft's action menu remains available even with both bays full.
            var pad=GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name=node==forward?"Forward cargo deck":"Aft cargo deck";
            pad.layer=part.gameObject.layer;
            pad.transform.SetParent(cargoView.transform,false);
            pad.transform.localPosition=node.position+Vector3.forward*.043f;
            pad.transform.localScale=new Vector3(node.size==0?1.55f:2.65f,2.5f,.08f);
            pad.GetComponent<MeshRenderer>().sharedMaterial=cargoPaint;
        }
        foreach(var r in model.GetComponentsInChildren<Renderer>())
            if(r.enabled){coveredRenderers.Add(r);r.enabled=false;}
        foreach(var c in model.GetComponentsInChildren<Collider>())
            if(c.enabled){coveredHulls.Add(c);c.enabled=false;}
        // Keep a handle at the CG for zoomed-in centre views.
        var handle=GameObject.CreatePrimitive(PrimitiveType.Cube);
        handle.name="Aircraft datum";
        handle.layer=part.gameObject.layer;
        handle.transform.SetParent(cargoView.transform,false);
        handle.transform.localScale=new Vector3(.48f,.95f,.18f);
        handle.GetComponent<MeshRenderer>().sharedMaterial=cargoPaint;
    }
    void CloseCargoView()
    {
        foreach(var r in coveredRenderers)if(r)r.enabled=true;
        foreach(var c in coveredHulls)if(c)c.enabled=true;
        coveredRenderers.Clear();coveredHulls.Clear();
        if(cargoView){cargoView.SetActive(false);Destroy(cargoView);}
        if(cargoPaint)Destroy(cargoPaint);
        cargoView=null;cargoPaint=null;
    }
}
