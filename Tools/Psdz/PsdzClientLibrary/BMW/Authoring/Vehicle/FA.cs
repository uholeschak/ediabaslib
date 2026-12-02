using System;
using System.Collections;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BMW.Rheingold.Diagnostics;

namespace BMW.Authoring.Vehicle
{
    public class FA : IFA, IHideObjectMembers
    {
        private readonly Dictionary<string, string> dictOfSA = new Dictionary<string, string>();

        private readonly Dictionary<string, string> dictOfEWort = new Dictionary<string, string>();

        private readonly Dictionary<string, string> dictOfKWort = new Dictionary<string, string>();

        private readonly List<string> sxCodes = new List<string>();

        private readonly ICollection<LocalizedSAItem> vehicleSaLocalizedItems;

        private readonly string standardSA = string.Empty;

        private readonly ICollection<string> saValuesList = new Collection<string>();

        public FA(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            foreach (string item in vehicle.FA.SA)
            {
                string key = ((item.Length == 3) ? ("0" + item) : item);
                dictOfSA.Add(key, vehicle.FA.SaLocalizedItems.FirstOrDefault((LocalizedSAItem x) => x.Id.Equals(key))?.Title);
            }
            foreach (string EWort in vehicle.FA.E_WORT)
            {
                dictOfEWort.Add(EWort, vehicle.FA.SaLocalizedItems.FirstOrDefault((LocalizedSAItem x) => x.Id.Equals(EWort))?.Title);
            }
            foreach (string KWort in vehicle.FA.HO_WORT)
            {
                dictOfKWort.Add(KWort, vehicle.FA.SaLocalizedItems.FirstOrDefault((LocalizedSAItem x) => x.Id.Equals(KWort))?.Title);
            }
            vehicleSaLocalizedItems = vehicle?.FA?.SaLocalizedItems ?? new Collection<LocalizedSAItem>();
            standardSA = vehicle.FA?.STANDARD_FA;
            saValuesList = vehicle.FA?.SA;
            //[-] if (ServiceLocator.Current.TryGetService<INewVehicleIdent>(out var service) && service?.OrderDataDto?.SxCodes != null && service.OrderDataDto.SxCodes.Any())
            //[-] {
            //[-] sxCodes.AddRange(service.OrderDataDto.SxCodes);
            //[-] }
        }

        public bool SA_IsSet(ProductType produktart, string SA, params string[] SA_)
        {
            List<string> list = new List<string> { SA };
            list.AddRange(SA_);
            return SA_IsSet(produktart, list.ToArray());
        }

        public bool SA_IsSet(ProductType produktart, string[] SA)
        {
            foreach (string text in SA)
            {
                string key = ((text.Length == 3) ? ("0" + text) : text);
                if (dictOfSA.ContainsKey(key))
                {
                    return true;
                }
            }
            return false;
        }

        public bool EWort_IsSet(ProductType produktart, string EWort, params string[] EWort_)
        {
            List<string> list = new List<string> { EWort };
            list.AddRange(EWort_);
            return EWort_IsSet(produktart, list.ToArray());
        }

        public bool EWort_IsSet(ProductType produktart, string[] EWort)
        {
            foreach (string key in EWort)
            {
                if (dictOfEWort.ContainsKey(key))
                {
                    return true;
                }
            }
            return false;
        }

        public bool KWort_IsSet(ProductType produktart, string KWort, params string[] KWort_)
        {
            List<string> list = new List<string> { KWort };
            list.AddRange(KWort_);
            return KWort_IsSet(produktart, list.ToArray());
        }

        public bool KWort_IsSet(ProductType produktart, string[] KWort)
        {
            foreach (string key in KWort)
            {
                if (dictOfKWort.ContainsKey(key))
                {
                    return true;
                }
            }
            return false;
        }

        public ITextContent SA_GetTitel(ProductType produktart, string SA)
        {
            string key = ((SA.Length == 3) ? ("0" + SA) : SA);
            if (dictOfSA.ContainsKey(key))
            {
                return new TextContent(dictOfSA[key], toStringAsPlainText: true);
            }
            return new TextContent(string.Empty, toStringAsPlainText: true);
        }

        public ITextContent EWort_GetTitel(ProductType produktart, string EWort)
        {
            if (dictOfEWort.ContainsKey(EWort))
            {
                return new TextContent(dictOfEWort[EWort], toStringAsPlainText: true);
            }
            return new TextContent(string.Empty, toStringAsPlainText: true);
        }

        public ITextContent KWort_GetTitel(ProductType produktart, string kWort)
        {
            if (dictOfKWort.ContainsKey(kWort))
            {
                return new TextContent(dictOfKWort[kWort], toStringAsPlainText: true);
            }
            return new TextContent(string.Empty, toStringAsPlainText: true);
        }

        public bool SX_IsSet(ProductType produktart, string SX, params string[] SX_)
        {
            if (sxCodes.Contains(SX) || sxCodes.Any((string x) => SX_.Any((string y) => y.Equals(x))))
            {
                return true;
            }
            return false;
        }

        public bool SX_IsSet(ProductType produktart, string[] SX)
        {
            if (sxCodes.Any((string x) => SX.Any((string y) => y.Equals(x))))
            {
                return true;
            }
            return false;
        }

        public ICollection<LocalizedSAItem> SaLocalizedItems_GetList()
        {
            return vehicleSaLocalizedItems;
        }

        public ITextContent STANDARD_FA_Get()
        {
            return new TextContent(standardSA, toStringAsPlainText: true);
        }

        public ICollection SA_GetList()
        {
            return saValuesList.ToList();
        }

        public ICollection EWort_GetList()
        {
            return dictOfEWort.Select((KeyValuePair<string, string> x) => x.Key).ToList();
        }

        public ICollection KWort_GetList()
        {
            return dictOfKWort.Select((KeyValuePair<string, string> x) => x.Key).ToList();
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
