using System;
using BMW.Rheingold.CoreFramework;

namespace BMW.Authoring.Vehicle
{
    public class SvkEinheit : ISvkEinheit, IHideObjectMembers
    {
        private readonly string sgbmid = string.Empty;

        private readonly Version version = new Version();

        private readonly string identifier = string.Empty;

        private readonly SvkProzessklasse prozessklasse_kurztext = SvkProzessklasse._;

        public string SGBMID => sgbmid;

        public Version VERSION => version;

        public string IDENTIFIER => identifier;

        public SvkProzessklasse Prozessklasse_Kurztext => prozessklasse_kurztext;

        public SvkEinheit(string sgmid)
        {
            sgbmid = sgmid;
            string[] array = sgmid.Split('-');
            if (array.Length == 3)
            {
                Enum.TryParse<SvkProzessklasse>(array[0], out prozessklasse_kurztext);
                identifier = array[1];
                Version.TryParse(array[2], out version);
            }
            else
            {
                Log.Warning("SvkEinheit()", "Invalid sgmid received: " + sgmid);
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
