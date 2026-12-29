using UnityEngine;

internal sealed partial class Jet
{
    Transform cabin;
    Transform[] rows;
    internal void ConfigureView(bool flightDeck)
    {
        if(!cabin)return;
        if(upperCabin && upperCabin.gameObject.activeSelf==flightDeck)upperCabin.gameObject.SetActive(!flightDeck);
        if(rows==null)rows=new[]{cabin.Find("Seating -1"),cabin.Find("Seating 1")};
        foreach(var row in rows)if(row && row.gameObject.activeSelf==flightDeck)row.gameObject.SetActive(!flightDeck);
    }
    internal void ShowCabin(bool on)
    {
        if(on)EnsureCabin();
        if(cabin&&cabin.gameObject.activeSelf!=on)cabin.gameObject.SetActive(on);
    }

}
