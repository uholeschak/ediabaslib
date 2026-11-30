using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class Svk : ISvk, IHideObjectMembers
    {
        private readonly DateTime programmierdatum;

        private readonly int progTest;

        public List<ISvkEinheit> iSvkEinheitList;

        public DateTime Programmierdatum => programmierdatum;

        public int ProgTest => progTest;

        public int Count => iSvkEinheitList.Count;

        public IEnumerator<ISvkEinheit> GetEnumerator()
        {
            return iSvkEinheitList.GetEnumerator();
        }

        public Version Svk_getVersion(SvkProzessklasse Prozessklasse, string Identifier)
        {
            return iSvkEinheitList.FirstOrDefault((ISvkEinheit x) => x.IDENTIFIER == Identifier && x.Prozessklasse_Kurztext == Prozessklasse)?.VERSION;
        }

        public Svk(SVK svk)
        {
            if (!string.IsNullOrEmpty(svk.PROG_DATUM) && svk.PROG_DATUM != "99.99.99" && !DateTime.TryParse(svk.PROG_DATUM, out programmierdatum))
            {
                Log.Info(Log.CurrentMethod(), "Failed to parse the following string as DateTime: " + svk.PROG_DATUM);
            }
            iSvkEinheitList = new List<ISvkEinheit>();
            foreach (string item2 in svk.XWE_SGBMID)
            {
                if (!string.IsNullOrEmpty(item2) && item2 != "--00000000-000.000.000" && item2 != "--FFFFFFFF-255.255.255")
                {
                    SvkEinheit item = new SvkEinheit(item2);
                    iSvkEinheitList.Add(item);
                }
            }
            progTest = (svk.PROG_TEST.HasValue ? svk.PROG_TEST.Value : (-1));
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
