using System;
using BMW.Authoring.API;
using BMW.Rheingold.CoreFramework;
using Newtonsoft.Json;

namespace BMW.Authoring.Session;

public class DealerData : IDealerData, IHideObjectMembers
{
    private string händlernummer;

    public string Vertriebspartnernummer { get; set; }

    public string Betriebsnummer { get; set; }

    public string Händlernummer => händlernummer;

    public Testerland Testerland { get; set; }

    [JsonConstructor]
    public DealerData()
    {
    }

    public DealerData(IAuthoringModule module)
    {
        Vertriebspartnernummer = module.DealerData.DistributionPartnerNumber;
        Betriebsnummer = module.DealerData.OutletNumber;
        händlernummer = module.SessionInfo.BuNo;
        string outletCountry = module.DealerData.OutletCountry;
        if (!Enum.TryParse<Testerland>(outletCountry, out var result))
        {
            Log.Warning(Log.CurrentMethod(), "There is an error during the parsing of value DealerData.OutletCountry: {0}", outletCountry);
            result = Testerland.Unknown;
        }
        Testerland = result;
    }

    public bool Betriebsnummer_IsValue(string wert, params string[] wert_)
    {
        if (!(wert == Betriebsnummer))
        {
            return Betriebsnummer_IsValue(wert_);
        }
        return true;
    }

    public bool Betriebsnummer_IsValue(string[] wert)
    {
        return Array.IndexOf(wert, Betriebsnummer) != -1;
    }

    public bool Händlernummer_IsValue(string wert, params string[] wert_)
    {
        if (!(wert == Händlernummer))
        {
            return Händlernummer_IsValue(wert_);
        }
        return true;
    }

    public bool Händlernummer_IsValue(string[] wert)
    {
        return Array.IndexOf(wert, Händlernummer) != -1;
    }

    public bool Vertriebspartnernummer_IsValue(string wert, params string[] wert_)
    {
        if (!(wert == Vertriebspartnernummer))
        {
            return Vertriebspartnernummer_IsValue(wert_);
        }
        return true;
    }

    public bool Vertriebspartnernummer_IsValue(string[] wert)
    {
        return Array.IndexOf(wert, Vertriebspartnernummer) != -1;
    }

    public bool Testerland_IsValue(Testerland wert, params Testerland[] wert_)
    {
        if (wert != Testerland)
        {
            return Testerland_IsValue(wert_);
        }
        return true;
    }

    public bool Testerland_IsValue(Testerland[] wert)
    {
        return Array.IndexOf(wert, Testerland) != -1;
    }

    Type IHideObjectMembers.GetType()
    {
        return GetType();
    }
}
