using UnityEngine;

// The inset has its own projection and clipping planes. Never reparent a game camera.
internal sealed class CabinView
{
    Camera camera;
    RenderTexture target;
    Vector3 eye=new Vector3(0,1,13);
    float heading=180,elevation;
    public bool Active=>camera!=null;
    public void Toggle(Transform model)
    {
        if(Active){Close();return;}
        if(!model)return;
        camera=new GameObject("ReVehicles walkthrough").AddComponent<Camera>();
        camera.enabled=false;
        camera.transform.SetParent(model,false);
        camera.nearClipPlane=.025f;camera.farClipPlane=120;
        camera.fieldOfView=66;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.56f,.71f,.84f);
        target=new RenderTexture(1280,720,24);
        camera.targetTexture=target;
    }
    public void Close()
    {
        if(camera){camera.targetTexture=null;Object.Destroy(camera.gameObject);}
        if(target){target.Release();Object.Destroy(target);}
        camera=null;target=null;
    }
    static float Axis(KeyCode plus,KeyCode minus)=>(Input.GetKey(plus)?1:0)-(Input.GetKey(minus)?1:0);
    public void Step(bool allowed)
    {
        if(!Active)return;
        if(!allowed||Input.GetKeyDown(KeyCode.Backspace)){Close();return;}
        if(Input.GetMouseButton(2)){
            heading+=Input.GetAxis("Mouse X")*2;
            elevation=Mathf.Clamp(elevation-Input.GetAxis("Mouse Y")*2,-82,82);
        }
        float dt=Mathf.Min(.05f,Time.unscaledDeltaTime);
        var delta=new Vector3(Axis(KeyCode.L,KeyCode.J),Axis(KeyCode.O,KeyCode.U),Axis(KeyCode.I,KeyCode.K));
        eye+=Quaternion.Euler(0,heading,0)*Vector3.ClampMagnitude(delta,1)*dt*1.8f;
        eye.z=Mathf.Clamp(eye.z,-13.45f,17.55f);
        float width=eye.z>14.15f&&eye.z<15.52f||eye.z<-12.25f?1.36f:.195f;
        eye.x=Mathf.Clamp(eye.x,-width,width);
        eye.y=Mathf.Clamp(eye.y,eye.z>16?.65f:.33f,eye.z>16?1.04f:1.42f);
        camera.transform.localPosition=eye;
        camera.transform.localRotation=Quaternion.Euler(elevation,heading,0);
        camera.Render();
    }
    public void Draw()
    {
        if(!Active)return;
        float w=Mathf.Min(Screen.width*.95f,Screen.height*1.55f),h=w*.5625f;
        Rect rect=new Rect((Screen.width-w)*.5f,(Screen.height-h)*.5f,w,h);
        GUI.DrawTexture(rect,target);
        GUI.Box(new Rect(rect.x,rect.yMax-30,w,30),"IJKL walk   U/O height   Middle drag look   Backspace exit");
    }
}
