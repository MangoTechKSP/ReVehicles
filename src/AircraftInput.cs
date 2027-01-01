// Shared by the flight controller and the input regression tests.
internal static class AircraftInput
{
    internal enum StartResult { Start, Running, Slides, Doors, Conflict }
    internal static StartResult Start(bool running,bool slides,bool doors,bool conflict)=>
        running?StartResult.Running:slides?StartResult.Slides:doors?StartResult.Doors:
        conflict?StartResult.Conflict:StartResult.Start;

    internal struct Press
    {
        int button,target,revision;
        float x,y;
        bool captured;
        internal bool Held=>captured;
        internal int Button=>captured?button:-1;
        internal void Begin(int key,int id,int view,float px,float py)
        {
            captured=id>=0&&(key==0||key==1);
            button=key;target=id;revision=view;x=px;y=py;
        }
        internal void Cancel()=>captured=false;
        internal void Move(int view,float px,float py)
        {
            if(revision!=view||(px-x)*(px-x)+(py-y)*(py-y)>=16)Cancel();
        }
        internal bool End(int key,int id,int view,float px,float py)
        {
            Move(view,px,py);
            bool ok=captured&&key==button&&id==target;
            Cancel();
            return ok;
        }
    }
}
