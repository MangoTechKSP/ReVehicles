using UnityEngine;

internal sealed partial class Jet
{
    bool ceoBodyBuilt;

    internal void A319FuselageHulls()
    {
        if(shortBus)CeoFuselageHulls();
    }
    void CeoFuselageHulls()
    {
        if(ceoBodyBuilt)return;
        CeoContactHulls();
        string id=a318?"A318":classic?"A321":"A319";
        // Each convex section stays below 255 faces. Split at the changes
        // in keel slope so the tail can rotate without a phantom strike.
        void Shell(string name,params float[] z)
        {
            const int sides=20;
            ContactHull(name,z.Length,sides,(r,i)=>NeoSkin(1,z[r],Tau*i/sides));
        }
        float cut=NeoAft;
        Shell(id+" tail cone",-16.51f+cut,-16.18f+cut,-15.45f+cut,-14.34f+cut,-13.05f+cut);
        Shell(id+" aft barrel",-13.05f+cut,-11.35f+cut,-10.44f+cut,-9.72f+cut,-8.94f+cut);
        Shell(id+" pressure barrel",-8.94f+cut,16.49f);
        Shell(id+" flight deck",16.49f,17.16f,17.80f,18.43f,18.93f,19.24f);
        // Stop just short of the pole to avoid coincident ring vertices.
        Shell(id+" radome",19.24f,19.80f,20.20f,20.57f,20.88f,21.059f);
        ContactHull(id+" belly",7,16,(r,i)=>{
            float a=Tau*i/16,b=(r-3)*.48f;
            float scale=Mathf.Cos(b);
            return V(1.968f*scale*Mathf.Cos(a),-1.65f+.566f*scale*Mathf.Sin(a),
                4.4f+NeoWing+4.64f*Mathf.Sin(b));
        });
        ceoBodyBuilt=true;
    }
}
