using UnityEngine;

internal sealed partial class Jet
{
    Transform skidArm753,skidShoe753;
    Vector3 skidPivot753,skidTip753;
    internal float SkidCompression753;
    internal const float SkidStroke753=.16f;

    void BuildSkid753()
    {
        float z=Boeing757Long.Z(Boeing757Long.SkidStation);
        skidPivot753=V(0,-1.19f,z+.447f);
        skidTip753=V(0,Boeing757.Ground+Boeing757Long.SkidGroundClearance+.065f,z);
        Begin("757-300 tail skid recess",root,Vector3.zero);
        CastPanel(0x95a0a7,V(0,-1.356f,z+.051f),V(.352f,.063f,1.021f),Quaternion.Euler(-9,0,0),.041f);
        CastPanel(0x3a4148,V(0,-1.39f,z+.084f),V(.227f,.029f,.792f),Quaternion.Euler(-9,0,0),.023f);
        foreach(int side in new[]{-1,1})
            Rod(Al,V(side*.131f,-1.361f,z+.521f),V(side*.125f,-1.298f,z-.377f),.011f,10);
        skidArm753=Begin("757-300 retractable skid arm",root,skidPivot753);
        Rod(Steel,skidPivot753-V(.109f,0,0),skidPivot753+V(.109f,0,0),.053f,18);
        CastPanel(0x829098,(skidPivot753+skidTip753)*.5f,V(.159f,.124f,.538f),Quaternion.Euler(-29,0,0),.024f);
        var ram=skidPivot753+V(.003f,-.083f,.042f);
        Rod(0x62737d,ram,Vector3.Lerp(ram,skidTip753,.51f),.034f,16);
        Rod(Al,Vector3.Lerp(ram,skidTip753,.47f),skidTip753,.023f,16);
        skidShoe753=Begin("757-300 skid wear shoe",skidArm753,skidTip753,skidPivot753);
        CastPanel(0x4e5860,skidTip753,V(.24f,.13f,.296f),Quaternion.Euler(-11,0,0),.043f);
        Box(0xb7a36a,skidTip753+V(.119f,.011f,.037f),V(.006f,.024f,.168f));
        for(int side=-1;side<=1;side+=2)
            Rod(Al,skidTip753+V(side*.102f,.019f,-.055f),skidTip753+V(side*.123f,.019f,-.055f),.016f,10);
        Flush();
    }

    internal void PoseSkid753(float gear,float compression)
    {
        if(!skidArm753)return;
        float extend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.11f,.88f,gear));
        skidArm753.localRotation=Quaternion.Euler(46*(1-extend),0,0);
        skidShoe753.localPosition=skidTip753-skidPivot753+Vector3.up*(extend*Mathf.Clamp(compression,0,SkidStroke753));
    }
}
