using UnityEngine;

internal sealed partial class Jet
{
    // Place the divider against the pier between the 11.224 and 11.732 m windows.
    const float EightDivider=11.42f;

    void ShortBoeingFloor(int carpet,int runner)
    {
        // Match the deck edge to the pressure barrel at both vestibules.
        // The common flight-deck floor starts at 15.87 m and spans 2.55 m.
        const float join=15.87f;
        float end=original?OriginalSeats.RearWall-.078f:six?SixSeats.RearGalley-.515f:cl500?FiveSeats.RearGalley-.515f:cl400?FourSeats.RearGalley-.515f:er?ErSeats.RearGalley-.515f:(seven||cl300)?SevenSeats.RearGalley-.515f:-12.035f;
        Box(carpet,V(0,-.505f,(join+end)/2),V(2.55f,.05f,join-end));
        for(int s=-1;s<=1;s+=2){
            Grid(carpet,1,48,(u,v)=>{
                float z=Mathf.Lerp(end,MaxEightSeats.FrontBulkhead,v);
                var rim=Skin(1,z,0,-.038f);
                float radius=Skin(1,z,Mathf.PI/2,-.038f).y-rim.y;
                float h=(.48f+rim.y)/radius;
                float edge=rim.x*Mathf.Sqrt(1-h*h);
                if(er&&z< -6.8f)edge=Mathf.Min(edge,BarrelEdge(z,-.48f)-.045f);
                return V(s*Mathf.Lerp(1.275f,edge,u),-.48f,z);
            },s>0);
        }
        float rear=original?OriginalSeats.RunnerEnd:six?SixSeats.RunnerEnd:cl500?FiveSeats.RunnerEnd:cl400?FourSeats.RunnerEnd:er?-13.43f:(seven||cl300)?SevenSeats.RunnerEnd:-10.47f;
        Box(runner,V(0,-.477f,(15.27f+rear)*.5f),V(.56f,.007f,15.27f-rear));
    }

    void MaxEightCabin()
    {
        ShortBoeingFloor(0x413942,0x302c34);
        CabinCrown();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<MaxEightSeats.Rows;row++){
                bool premium=row<3;
                int count=premium?2:3;
                float pitch=premium?.69f:.49f;
                int index=(premium?2+4*row:MaxEightSeats.FirstEconomy+6*(row-3))+(s>0?1:0);
                float z=MaxEightSeats.Row(row);
                Box(Steel,V(.99f*s,-.132f,z),V(1.32f,.042f,.09f));
                for(int col=0;col<count;col++){
                    MaxEightSeats.Seat(index+2*col,out float x,out float station);
                    Armrest(x-s*pitch*.5f,z,premium,col==0,false);
                    CabinSeat(x,station,pitch-(premium?.12f:.054f),premium);
                    if(col==count-1)Armrest(x+s*pitch*.5f,z,premium,false,true);
                }
            }
        }
        Begin("737-8 service areas",cabin,Vector3.zero);
        CrewStation(1,MaxEightSeats.FrontPartition,-1);
        Galley(-1,MaxEightSeats.FrontGalley,1);
        CrewStation(-1,MaxEightSeats.RearPartition);
        Galley(-1,MaxEightSeats.RearGalley);
        EightPartitions();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        MaxDetailPass();
    }

    void EightBins()
    {
        // One break at the class divider, with shorter forward bins.
        for(int s=-1;s<=1;s+=2){
            Box(0xc4a983,V(.264f*s,-.471f,2.40f),V(.011f,.006f,25.74f));
            Box(0x756664,V(.595f*s,1.569f,2.405f),V(.028f,.02f,24.42f));
            void Bays(float front,float rear,int count){
                float length=(front-rear)/count;
                for(int n=0;n<count;n++)Bin(s,front-(n+.5f)*length,length*.5f-.005f);
            }
            Bays(14.615f,EightDivider+.025f,2);
            Bays(EightDivider-.025f,-9.805f,13);
            for(int row=0;row<MaxEightSeats.Rows;row++)
                ServiceUnit(s,MaxEightSeats.Row(row),row<3,row+1);
        }
        // Suspended placards are visible from each end of the aisle.
        ExitSign(1,MaxEightSeats.ForwardExit);
        ExitSign(-1,MaxEightSeats.AftExit);
        foreach(float z in new[]{MaxEightSeats.FrontPartition,MaxEightSeats.ForwardExit,
                                MaxEightSeats.AftExit,MaxEightSeats.RearPartition})
            Box(Tray,V(0,1.657f,z),V(.339f,.141f,.034f));
    }

    void EightPartitions(float divider=EightDivider)
    {
        const float bulk=MaxEightSeats.FrontBulkhead;
        int curtain=original?0x7e452c:six?0x314262:cl500?0x434958:cl400?0x2a3748:cl300?0x263856:seven?0x314843:ng?0x345267:0x643943,band=original?0xc08443:six?0x7a9db5:cl500?0xd6a641:cl400?0x61869e:cl300?0x955d57:seven?0x658177:ng?0x446d81:0x772e42;
        Box(0xe5e3dd,V(0,1.563f,bulk),V(1.27f,.322f,.045f));
        Legend("FLIGHT DECK",V(0,1.52f,bulk-.024f),.045f,Dark);
        for(int s=-1;s<=1;s+=2){
            // Carry the vestibule lining out to the actual pressure shell.
            // Cover the shoulder and crown behind the flat monument panels.
            const float linerZ=bulk-.012f;
            var mid=Skin(s,linerZ,0,-.026f);
            float r=Skin(s,linerZ,Mathf.PI*.5f,-.026f).y-mid.y;
            float angle=Mathf.Asin(Mathf.Clamp((-.48f-mid.y)/r,-1,1));
            for(int face=0;face<2;face++){
                Grid(0xd5d5cf,1,40,(u,v)=>{
                    var edge=Skin(s,linerZ,Mathf.Lerp(angle,Mathf.PI*.5f,v),-.026f);
                    float t=Mathf.Clamp01((edge.y-1.402f)/.12f);
                    return Vector3.Lerp(V(s*.384f*(1-t),edge.y,linerZ),edge,u);
                },(s>0)!=(face==0));
            }
            // A 760 mm clear door, with the jambs outside the opening.
            Box(0xe5e3dd,V(.907f*s,.213f,bulk),V(1.054f,1.386f,.045f));
            Box(0xe5e3dd,V(.684f*s,1.154f,bulk),V(.608f,.496f,.045f));
            Box(Steel,V(.391f*s,.46f,bulk),V(.022f,1.88f,.052f));
            if(!vintage&&!six)Box(curtain,V(.904f*s,.436f,bulk-.025f),V(.89f,.052f,.008f));
            if(s==1&&!vintage&&!six){
                Box(Dark,V(.539f,.691f,bulk-.035f),V(.104f,.181f,.026f));
                for(int k=0;k<12;k++)
                    Box(k==11?Annun:Steel,V(.514f+(k%3)*.025f,.74f-(k/3)*.031f,bulk-.05f),V(.019f,.021f,.009f));
            }
            if(er)continue; // No premium cabin or divider in the 204-seat fit.
            // A tied-back pleated divider follows the bin underside.
            // The wall side of the divider rolls in with the liner.
            Vector3 Screen(float u,float v,float d){
                float h=.432f+.57f*v;
                float edge=1.821f*Mathf.Sqrt(1-h*h/(1.885f*1.885f));
                return V(s*Mathf.Lerp(.754f,edge,u),h,divider+d);
            }
            for(int face=-1;face<=1;face+=2)
                Grid(0xe5e3dd,1,8,(u,v)=>Screen(u,v,.016f*face),face!=s);
            Grid(band,1,1,(u,v)=>Screen(u,.032f+.05f*v,-.017f),s>0);
            Box(0xb98d71,V(.754f*s,.717f,divider),V(.016f,.57f,.033f));
            Box(0xb98d71,V(1.261f*s,.432f,divider),V(1.014f,.012f,.033f));
            Rod(Al,V(.394f*s,1.355f,divider),V(.597f*s,1.355f,divider),.013f,8);
            Rod(Al,V(.42f*s,1.355f,divider),V(.42f*s,1.701f,divider),.012f,8);
            Vector3 Pleat(float u,float v){
                float waist=Mathf.Exp(-85*(v-.38f)*(v-.38f));
                return V(s*(.402f+.21f*u+waist*(.14f-.14f*u)),.018f+1.333f*v,
                    divider+.021f*Mathf.Sin(5*Tau*u)*(1-.59f*waist));
            }
            Grid(curtain,24,16,Pleat);
            Grid(curtain,24,16,Pleat,true);
            Box(0xb98d71,V(.578f*s,.522f,divider),V(.092f,.063f,.031f));
            foreach(float z in original?new[]{OriginalSeats.Exit}:six?new[]{SixSeats.Exit}:cl500?new[]{FiveSeats.Exit}:cl400?new[]{FourSeats.ForwardExit,FourSeats.AftExit}:(seven||cl300)?new[]{SevenSeats.Exit}:new[]{MaxEightSeats.ForwardExit,MaxEightSeats.AftExit}){
                var p=Skin(s,z,.436f,-.074f);
                var q=Quaternion.Euler(0,0,s*25);
                Box(0xebe0cc,p,V(.026f,.094f,.23f),q);
                Legend("EXIT",p+q*V(-.014f*s,0,0),.042f,0xa72824,-25,s*90);
                Box(0x772e42,p+q*V(-.01f*s,-.069f,0),V(.032f,.032f,.14f),q);
            }
        }
    }
}
