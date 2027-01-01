using UnityEngine;

internal sealed partial class Jet
{
    Transform cabin;
    Transform[] rows;
    internal void ConfigureView(bool flightDeck)
    {
        if(!cabin)return;
        if(a388){
            foreach(var deck in decks388)Visible388(deck,!flightDeck);
            foreach(var seats in seating388)Visible388(seats,true);
            Visible388(flightInstruments388,true);
            return;
        }
        if(upperCabin && upperCabin.gameObject.activeSelf==flightDeck)upperCabin.gameObject.SetActive(!flightDeck);
        if(rows==null&&concorde){
            int sections=(ConcordeSystems.Passengers+15)/16;
            rows=new Transform[sections+1];
            for(int i=0;i<sections;i++)rows[i]=cabin.Find("Concorde passenger seating "+i);
            rows[sections]=cabin.Find("Concorde folding tables");
        }
        if(rows==null&&sevenFiftySeven){
            rows=new Transform[long757?7:6];
            for(int i=0;i<rows.Length-1;i++)rows[i]=cabin.Find("757 passenger seating section "+i);
            rows[rows.Length-1]=cabin.Find("757 passenger displays");
        }
        if(rows==null&&(a333||dreamliner)){
            int batch=a333?26:27;
            int sections=(JetModel.Capacity(type)-2+batch-1)/batch;
            rows=new Transform[sections+(a333?1:2)];
            string model=a333?"A330":"787";
            for(int i=0;i<sections;i++)rows[i]=cabin.Find(model+" passenger seats "+i);
            rows[sections]=cabin.Find(model+" passenger displays");
            if(!a333)rows[sections+1]=glassControls789;
        }
        if(rows==null&&b777){
            int sections=(JetModel.Capacity(type)-2+27)/28;
            rows=new Transform[sections+(short777?1:2)];
            for(int i=0;i<sections;i++)rows[i]=cabin.Find("777 passenger seats "+i);
            rows[sections]=cabin.Find("777 passenger screens");
            if(!short777)rows[sections+1]=cabin.Find("777 suite privacy panels");
        }
        if(rows==null&&b767){
            rows=new Transform[short767?6:7];
            for(int i=0;i<rows.Length-1;i++)rows[i]=cabin.Find("767 passenger seats "+i);
            rows[rows.Length-1]=cabin.Find("767 passenger monitors");
        }
        if(rows==null){
            var left=cabin.Find("Seating -1");
            var right=cabin.Find("Seating 1");
            rows=jumbo?new[]{cabin.Find("747 main seating"),cabin.Find("747 upper seating"),
                cabin.Find("747 stairway"),cabin.Find("747 cabin furniture"),cabin.Find("747 upper crown")}:
                xlr?new[]{left,right,cabin.Find("A321 XLR folding tables"),cabin.Find("A321 XLR sliding shades"),
                cabin.Find("A321 XLR service modules")}:a319n?new[]{left,right,cabin.Find("A319neo folding tables"),cabin.Find("A319neo sliding shades"),
                cabin.Find("A319neo service modules")}:a318?new[]{left,right,cabin.Find("A318 folding tables"),cabin.Find("A318 sliding shades"),
                cabin.Find("A318 service modules")}:original?new[]{left,right,cabin.Find("737-200 folding tables"),cabin.Find("737-200 sliding shades"),
                cabin.Find("737-200 service modules")}:six?new[]{left,right,cabin.Find("737-600 folding tables"),cabin.Find("737-600 sliding shades"),
                cabin.Find("737-600 service modules")}:cl500?new[]{left,right,cabin.Find("737-500 folding tables"),cabin.Find("737-500 sliding shades"),
                cabin.Find("737-500 service modules")}:cl400?new[]{left,right,cabin.Find("737-400 folding tables"),cabin.Find("737-400 sliding shades"),
                cabin.Find("737-400 service modules")}:cl300?new[]{left,right,cabin.Find("737-300 folding tables"),cabin.Find("737-300 sliding shades"),
                cabin.Find("737-300 service modules")}:er?new[]{left,right,cabin.Find("737-900ER folding tables"),cabin.Find("737-900ER sliding shades"),
                cabin.Find("737-900ER service areas")}:classic?new[]{left,right,cabin.Find("A321 classic folding tables"),
                cabin.Find("A321 classic sliding shades"),cabin.Find("A321 classic service modules")}:new[]{left,right};
        }
        foreach(var row in rows)if(row && row.gameObject.activeSelf==flightDeck)row.gameObject.SetActive(!flightDeck);
    }
    internal void ShowCabin(bool on)
    {
        if(on)EnsureCabin();
        if(cabin&&cabin.gameObject.activeSelf!=on)cabin.gameObject.SetActive(on);
    }

}
