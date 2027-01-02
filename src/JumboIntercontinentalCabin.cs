using UnityEngine;

internal sealed partial class Jet
{
    void IntercontinentalRoom(string name,Transform deck,int first,int end)
    {
        Begin(name,deck,Vector3.zero);
        for(int i=first;i<end;i++)IntercontinentalChair(i);
        Flush();
    }

    void IntercontinentalChair(int index)
    {
        IntercontinentalSeats.Seat(index,out float x,out float z);
        float floor=IntercontinentalSeats.Floor(index);
        bool first=index<IntercontinentalSeats.BusinessStart;
        bool suite=first||index<IntercontinentalSeats.PlusStart||index>=IntercontinentalSeats.UpperStart;
        bool premium=index>=IntercontinentalSeats.PlusStart&&index<IntercontinentalSeats.EconomyStart;
        float width=first?.72f:suite?.57f:premium?.51f:.437f;
        float half=width*.5f;
        float skew=first?6*Mathf.Sign(x):suite&&index<IntercontinentalSeats.UpperStart?
            5*Mathf.Sign(Mathf.Abs(x)-1.0f)*Mathf.Sign(x):0;
        var q=Quaternion.Euler(0,skew,0);
        var frame=Quaternion.Euler(premium?-11:-8,skew,0);
        Vector3 P(float u,float y,float d)=>V(x,floor,z)+q*V(u,y,d);
        int fabric=first?0x705c49:suite?0x45556a:premium?0x415168:0x253956;
        int edge=first?0x9e8e75:suite?0x848e9d:0x525f6d;
        int plastic=first?0xd4c9b9:suite?0xd4d6d8:0x9ca7b4;
        for(int s=-1;s<=1;s+=2){
            var strut=P(s*half*.79f,.195f,-.058f);
            Box(Steel,strut,V(.036f,.396f,.189f),q*Quaternion.Euler(-11,0,0));
            var rail=P(s*half*.79f,.034f,.025f);
            Box(0x838d95,rail,V(.055f,.026f,.477f),q);
            Rod(0xa5a8aa,rail+q*V(0,.011f,.154f),rail+q*V(0,.028f,.154f),.013f,8);
            Rod(0x252d36,P(s*half*.76f,.27f,-.223f),P(s*half*.76f,.27f,.208f),.021f,9);
            Box(plastic,P(s*(half+.015f),.574f,.016f),V(.069f,.119f,suite?.635f:.427f),q);
            Upholstery(edge,P(s*(half+.018f),.635f,.027f),q*Quaternion.Euler(-90,0,0),
                .067f,suite?.547f:.383f,.045f,.026f,.005f);
            Box(0x4c525a,P(s*(half+.049f),.611f,.144f),V(.012f,.036f,.091f),q);
            Box(Al,P(s*(half+.055f),.617f,.164f),V(.004f,.014f,.035f),q);
            Rod(0x313c48,P(s*(half-.064f),.489f,-.180f),P(s*.066f,.477f,-.111f),.016f,8);
        }
        Box(0x37414c,P(0,.335f,.008f),V(width,.081f,.481f),q);
        WovenPad(fabric,P(0,.419f,.025f),q*Quaternion.Euler(-90,0,0),width,.473f,.116f,.069f,.006f);
        WovenPad(fabric,P(0,.741f,-.201f),frame,width,.717f,.132f,.052f,.013f,.066f);
        WovenPad(edge,P(0,1.033f,-.198f),frame,width*.843f,.201f,.164f,.051f,.012f);
        Upholstery(plastic,P(0,.751f,-.268f),frame,width-.014f,.692f,.043f,.052f,.004f,.057f);
        Box(Al,P(.048f,.484f,-.104f),V(.055f,.013f,.032f),q);
        if(first||suite){
            float privacy=Mathf.Abs(x)>.9f?Mathf.Sign(x):Mathf.Sign(x+0.01f);
            // Local side table, ottoman and arm electronics stand clear of
            // the aisle. The aft shell remains below the overhead lip.
            Upholstery(plastic,P(privacy*(half+.042f),.574f,.251f),q,.112f,.334f,.492f,.049f,.004f);
            CastPanel(0xa49685,P(privacy*(half+.036f),.754f,.251f),V(.146f,.039f,.452f),q,.015f);
            CastPanel(0x313940,P(privacy*(half-.027f),.776f,.363f),V(.078f,.009f,.147f),q,.004f);
            Rod(0x505b65,P(privacy*(half-.022f),.781f,.334f),P(privacy*(half-.022f),.787f,.334f),.012f,12);
            Rod(0xd5d8dc,P(privacy*(half-.022f),.786f,.334f),P(privacy*(half-.022f),.789f,.334f),.006f,12);
            Upholstery(plastic,P(0,.322f,.84f),q*Quaternion.Euler(-90,0,0),width*.85f,.379f,.132f,.056f,.009f);
            WovenPad(fabric,P(0,.411f,.841f),q*Quaternion.Euler(-90,0,0),width*.73f,.287f,.083f,.047f,.006f);
            float monitorZ=first?.923f:.851f;
            CastPanel(plastic,P(0,.689f,monitorZ+.069f),V(width*.88f,.519f,.146f),q,.044f);
            CastPanel(0x525c67,P(0,.507f,monitorZ-.012f),V(width*.77f,.134f,.029f),q,.011f);
            CastPanel(edge,P(0,.975f,monitorZ+.096f),V(width*.84f,.071f,.093f),q,.021f);
            for(int side=-1;side<=1;side+=2){
                // The forward first-class monitor foot follows the closing nose section.
                float leg=side*width*(first?.282f:.384f);
                CastPanel(plastic,P(leg,.208f,monitorZ+.012f),V(.058f,.39f,.204f),q,.018f);
                Box(Al,P(leg,.031f,monitorZ+.027f),V(.072f,.027f,.262f),q);
                Grid(0x7d8896,4,1,(u,v)=>P(side*width*.419f,.498f+.117f*u,monitorZ-.018f+.035f*v),side>0);
            }
        }else{
            Upholstery(0xc1c3c5,P(0,.646f,-.3f),frame,width*.81f,.245f,.026f,.029f,.003f);
            Box(0x49505c,P(0,.774f,-.316f),V(.086f,.018f,.009f),frame);
            Box(0x333f4b,P(0,.501f,-.309f),V(width*.813f,.056f,.023f),q);
            for(int j=0;j<=7;j++){
                float u=(j-3.5f)*width*.096f;
                Rod(0x44505a,P(u,.505f,-.315f),P(u-width*.067f,.418f,-.312f),.0035f,5);
                Rod(0x697177,P(u,.505f,-.316f),P(u+width*.067f,.418f,-.312f),.0035f,5);
            }
        }
        if(IntercontinentalDisplay(index,out Vector3 display,out Quaternion face,out Vector2 size)){
            CastPanel(0x3b424b,display+face*V(0,0,.014f),V(size.x+.041f,size.y+.038f,.035f),face,.012f);
            Box(0x141e28,display,V(size.x,size.y,.004f),face);
            Box(0xa0a9ae,display+face*V(size.x*.437f,-size.y*.55f,-.006f),V(.019f,.007f,.005f),face);
        }
        Legend(IntercontinentalSeats.Label(index),P(0,1.073f,-.289f),.025f,0xe1dfd8,0,skew);
    }

    internal static bool IntercontinentalDisplay(int index,out Vector3 center,out Quaternion frame,out Vector2 size)
    {
        center=Vector3.zero;frame=Quaternion.identity;size=Vector2.zero;
        if(!IntercontinentalSeats.Seat(index,out float x,out float z))return false;
        bool first=index<IntercontinentalSeats.BusinessStart;
        bool suite=first||index<IntercontinentalSeats.PlusStart||index>=IntercontinentalSeats.UpperStart;
        bool premium=index>=IntercontinentalSeats.PlusStart&&index<IntercontinentalSeats.EconomyStart;
        float floor=IntercontinentalSeats.Floor(index);
        if(!suite){
            // Use a fixed backrest ahead only if it is in the same class and
            // within one seat pitch. Bulkhead rows carry arm displays.
            string label=IntercontinentalSeats.Label(index);
            for(int prev=index-1;prev>=IntercontinentalSeats.PlusStart;prev--){
                if(!IntercontinentalSeats.Seat(prev,out float xx,out float zz))continue;
                if(zz-z>1.05f)break;
                string test=IntercontinentalSeats.Label(prev);
                if(zz-z<.65f||test[test.Length-1]!=label[label.Length-1])continue;
                if((prev<IntercontinentalSeats.EconomyStart)!=premium)continue;
                frame=Quaternion.Euler(premium?-11:-8,0,0);
                center=V(xx,floor+.965f,zz-.302f);
                size=new Vector2(premium?.254f:.217f,premium?.153f:.126f);
                return true;
            }
        }
        float travel=first?.923f:suite?.851f:.392f;
        center=V(x,floor+(suite?.905f:.619f),z+travel);
        frame=Quaternion.Euler(suite?0:19,0,0);
        size=new Vector2(first?.363f:suite?.288f:premium?.247f:.192f,suite?.183f:.118f);
        return true;
    }
}
