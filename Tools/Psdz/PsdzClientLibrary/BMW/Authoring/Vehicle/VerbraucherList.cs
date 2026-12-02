using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class VerbraucherList : IVerbraucherList, IHideObjectMembers
    {
        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle;

        private readonly IFFMDynamicResolver ffmResolver;

        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private readonly PsdzDatabase dbProvider;

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public VerbraucherList(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IFFMDynamicResolver ffmResolver, PsdzDatabase databaseProvider)
        {
            this.ffmResolver = ffmResolver;
            this.vehicle = vehicle;
            dbProvider = databaseProvider;
        }

        public IList<IVerbraucher> Verbraucher_GetByEFuseID(IEnumerable<int> eFuseIds)
        {
            IEnumerable<string> eFuseIds2 = eFuseIds.Select((int e) => "EF" + e);
            return Verbraucher_GetByEFuseID(eFuseIds2);
        }

        public IList<IVerbraucher> Verbraucher_GetByEFuseID(IEnumerable<string> eFuseIds)
        {
            List<Verbraucher> list = new List<Verbraucher>();
            ICollection<XEP_EFUSE> eFusesById = dbProvider.GetEFusesById(eFuseIds, vehicle, ffmResolver);
            foreach (string eFuseId in eFuseIds)
            {
                int eFuseId2 = ConvertEFuseIdToInt(eFuseId);
                IEnumerable<XEP_EFUSE> source = eFusesById.Where((XEP_EFUSE e) => string.Compare(e.Ve_Name, eFuseId.ToString(), ignoreCase: true) == 0);
                if (!source.Any())
                {
                    list.Add(new Verbraucher
                    {
                        EFuseId = eFuseId2,
                        EFuse_Nennwert = new List<double> { 0.0 },
                        Grobzeichen = new List<string> { "--" },
                        Kurznamen = new List<string> { "--" },
                        Langnamen = new List<ITextLocator>
                    {
                        new TextLocator("unbekannt")
                    },
                        Durchschliff = new List<string> { "--" }
                    });
                }
                else
                {
                    list.Add(new Verbraucher
                    {
                        EFuseId = eFuseId2,
                        EFuse_Nennwert = source.Select((XEP_EFUSE e) => e.Ve_Nennwert).ToList(),
                        Grobzeichen = source.Select((XEP_EFUSE e) => WrapPassthroughInParenthesis(e.Grobzeichen, e.IsPassthrough)).ToList(),
                        Kurznamen = source.Select((XEP_EFUSE e) => WrapPassthroughInParenthesis(e.Kurzname, e.IsPassthrough)).ToList(),
                        Langnamen = source.Select((XEP_EFUSE e) => new TextLocator(WrapPassthroughInParenthesis(e.Title, e.IsPassthrough))).Cast<ITextLocator>().ToList(),
                        Durchschliff = source.Select((XEP_EFUSE e) => e.Passthrough).ToList()
                    });
                }
            }
            return list.Cast<IVerbraucher>().ToList();
        }

        private int ConvertEFuseIdToInt(string id)
        {
            int result = -1;
            int.TryParse(id.ToLower().Replace("ef", string.Empty), out result);
            return result;
        }

        private string WrapPassthroughInParenthesis(string input, bool isPassthrough)
        {
            if (!isPassthrough)
            {
                return input;
            }
            return "[" + input + "]";
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
