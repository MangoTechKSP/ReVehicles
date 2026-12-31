using UnityEngine;

internal sealed partial class Jet
{
    readonly Vector3[] entryClosed757=new Vector3[Boeing757Long.Doors.Length];
    readonly float[] entryTravel757=new float[Boeing757Long.Doors.Length];
    readonly Transform[] handle757=new Transform[Boeing757Long.Doors.Length];

    void BuildDoor757(int index)
    {
        int side=DoorSide757(index);
        float station=DoorStation757(index),width=DoorWidth757(index)*.5f;
        float height=DoorHeight757(index),sill=DoorSill757(index);
        bool wingExit=index==5||index==7;
        bool hatch=index>=8;
        Begin("757 door frame "+Doors757[index],root,Vector3.zero);
        Vector3 P(float u,float v,float inward)=>Skin757(side,station+u,sill+v,inward);
        for(int edge=-1;edge<=1;edge+=2){
            float d=edge;
            Grid(SkinPaint,4,22,(u,v)=>P(d*(width+.047f*u),v*(height+.075f),0),side<0);
            Grid(0x697179,4,22,(u,v)=>P(d*(width+.003f+.006f*u),height*v,.012f),side<0);
            Grid(0x9eabaf,5,24,(u,v)=>P(d*width,v*height,u*.085f),side*edge>0);
        }
        Grid(SkinPaint,20,4,(u,v)=>P((2*u-1)*width,height+.075f*v,0),side<0);
        Grid(0x56616c,20,4,(u,v)=>P((2*u-1)*width,v*.014f,.01f),side<0);
        var threshold=P(0,.004f,.051f);
        Box(Al,threshold,V(.145f,.026f,2*width-.014f));
        for(int i=0;i<4;i++)Box(0x69737b,threshold+V(side*(i-1.5f)*.025f,.013f,0),V(.005f,.005f,2*width-.027f));
        var lamp=P(0,height+.028f,.103f);
        if(!wingExit&&!hatch)Box(Reading,lamp,V(.042f,.038f,.319f));
        Vector3 pivot=entryClosed757[index]=P(wingExit||hatch?0:-width+.03f,wingExit?.028f:height*.53f,.038f);
        var node=exit757[index]=Begin("757 plug leaf "+Doors757[index],root,pivot);
        float outerWidth=width-.008f;
        float windowBottom=height*.49f,windowTop=height*.76f;
        void Leaf(int key,float low,float high,int samples,bool inner){
            Grid(key,18,samples,(u,v)=>{
                float t=Mathf.Lerp(low,high,v);
                float shrink=.035f*Mathf.Pow(Mathf.Abs(t/height*2-1),10);
                return P((2*u-1)*(outerWidth-shrink),t,inner?.083f:-.005f);
            },(side>0)==inner);
        }
        for(int f=0;f<2;f++){
            Leaf(f==0?SkinPaint:0xd8dcdc,.006f,height-.012f,20,f==1);
            Grid(0x6c7984,1,20,(u,v)=>P((outerWidth-u*.022f)*(f==0?-1:1),Mathf.Lerp(.035f,height-.032f,v),.028f),f==0);
        }
        var glass=P(0,(windowBottom+windowTop)*.5f,-.012f);
        // The dark viewer is small on the Type I exit and is backed by a
        // separate inside lens and frame, without an open escape route.
        Ball(Al,glass,V(.021f,wingExit?.105f:.136f,wingExit?.072f:.102f),24);
        Ball(Glass,glass+V(.012f*side,0,0),V(.017f,wingExit?.085f:.110f,wingExit?.057f:.086f),24);
        Ball(0x586a79,glass+V(-.108f*side,0,0),V(.017f,wingExit?.078f:.108f,wingExit?.050f:.081f),24);
        var grip=P(width*.36f,.722f,-.019f);
        Box(0x40515d,grip,V(.020f,.114f,.238f));
        Box(Al,grip+V(.018f*side,0,0),V(.016f,.039f,.195f));
        var gripInside=P(width*.52f,height*.54f,.135f);
        Box(0xd9dbd9,gripInside,V(.076f,.194f,.196f));
        Box(0xa03929,gripInside+V(-.042f*side,-.045f,0),V(.021f,.041f,.092f));
        if(!wingExit&&!hatch){
            var slide=P(0,.22f,.138f);
            CastPanel(0xc2c9cb,slide,V(.26f,.376f,2*width-.126f),Quaternion.identity,.037f);
            Box(0x77808c,slide+V(-.14f*side,.074f,0),V(.032f,.041f,.297f));
            Box(0xb54233,slide+V(-.154f*side,.077f,.068f),V(.013f,.024f,.071f));
        }
        for(int h=0;h<2;h++){
            var p=P(-width+.03f,height*(.27f+h*.49f),.071f);
            Rod(0x74838d,p-V(0,.074f,0),p+V(0,.102f,0),.028f,12);
            Box(Steel,p,V(.071f,.049f,.144f));
        }
        handle757[index]=Begin("757 release handle "+Doors757[index],node,gripInside,pivot);
        Rod(0x535a62,gripInside,gripInside+V(-.077f*side,0,0),.026f,14);
        Box(0xdaddd9,gripInside+V(-.081f*side,.051f,0),V(.034f,.096f,.172f));
        Flush();
    }

    internal void EntryPose757(int index,float travel)
    {
        if((uint)index>=(uint)Doors757.Length||!exit757[index])return;
        travel=Mathf.Clamp01(travel);
        entryTravel757[index]=travel;
        float release=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.22f,travel));
        float swing=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.18f,1,travel));
        int side=DoorSide757(index);
        bool wingExit=index==5||index==7;
        Vector3 p=entryClosed757[index];
        if(index>=8){
            p+=V(-side*.47f*swing,.086f*release-.954f*swing,.44f*swing);
            exit757[index].localRotation=Quaternion.Euler(52*swing,side*101*swing,side*15*swing);
        }else if(wingExit){
            p+=V(side*(.035f*swing-.072f*release),.132f*release,0);
            exit757[index].localRotation=Quaternion.Euler(0,0,-side*104*swing);
        }else{
            p+=V(side*(.244f*release+.323f*Mathf.Sin(swing*Mathf.PI)),.04f*release,.314f*swing);
            exit757[index].localRotation=Quaternion.Euler(0,-side*164*swing,side*3*release*(1-swing));
        }
        exit757[index].localPosition=p;
        handle757[index].localRotation=Quaternion.Euler(side*77*release,0,0);
    }

    internal bool EntryOpen757=>System.Array.Exists(entryTravel757,n=>n>.001f);
}
