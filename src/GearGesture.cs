using UnityEngine;

// Screen coordinates increase downwards. Capture the pointer at the
// wheel-shaped grip and retain it as the grip moves away from the cursor.
internal struct GearGesture
{
    int seat,revision;
    float x,y,span;
    bool up;
    internal bool Held {get;private set;}
    internal bool Moved {get;private set;}
    internal float Travel {get;private set;}
    internal bool? Order=>Held&&(!Moved||Travel>=.44f)?(bool?)!up:null;
    internal void Begin(int station,int view,float px,float py,float pixels,bool raised)
    {
        Cancel();
        if(station<0||station>1||!Valid(px+py+pixels))return;
        seat=station;revision=view;up=raised;x=px;y=py;
        span=Mathf.Clamp(pixels,20,88);
        Held=true;
    }
    static bool Valid(float v)=>!float.IsNaN(v)&&!float.IsInfinity(v);
    internal bool Update(int station,int view,float px,float py,bool raised)
    {
        if(!Held||seat!=station||revision!=view||raised!=up||!Valid(px+py)){Cancel();return false;}
        float dx=px-x,dy=py-y;
        if(dx*dx+dy*dy>=25)Moved=true;
        Travel=Moved?Mathf.Clamp((up?dy:-dy)/span,0,1):0;
        return true;
    }
    internal void Cancel(){this=default(GearGesture);}
}
