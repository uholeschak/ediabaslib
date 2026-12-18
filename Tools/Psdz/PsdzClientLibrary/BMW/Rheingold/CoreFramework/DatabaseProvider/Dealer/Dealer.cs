
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Interfaces;
using BMW.Rheingold.CoreFramework.Contracts;
using PsdzClient;
using System.Collections.Generic;
using System.Text;

#pragma warning disable CS0649, CS0618
namespace BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer
{
    [PreserveSource(Hint = "No update", SuppressWarning = true)]
    public class Dealer : IDealer
    {
        private static Dealer dealerInstanceOverride;

        public static Dealer DealerInstance
        {
            get
            {
                if (dealerInstanceOverride == null)
                {
                    dealerInstanceOverride = new Dealer();
                }
                return dealerInstanceOverride;
            }
            set
            {
                dealerInstanceOverride = value;
            }
        }

        public BMW.Rheingold.CoreFramework.DatabaseProvider.Outlet FirstOutlet
        {
            get
            {
                if (dealerDataLogic == null)
                {
                    return null;
                }
                return dealerDataLogic.FirstOutlet;
            }
        }

        private DealerDataLogic dealerDataLogic;

        public IDealerData DealerData => dealerDataLogic;

        public string OutletCountry => DealerData?.OutletCountry;

        public bool HasLicenseForBrand(BrandName? brandName)
        {
            if (DealerData != null)
            {
                return DealerData.HasLicenseForBrand(brandName);
            }
            return false;
        }

        public BMW.Rheingold.CoreFramework.DatabaseProvider.Contract GetValidContract(string outletNumber, BrandName brandName, string salesBranch)
        {
            if (dealerDataLogic == null)
            {
                return null;
            }
            return dealerDataLogic.GetValidContract(outletNumber, brandName, salesBranch);
        }

        public bool HasOutlet()
        {
            if (dealerDataLogic != null)
            {
                return dealerDataLogic.HasOutlet;
            }
            return false;
        }

        public bool HasProtectionVehicleService(BrandName brandName)
        {
            if (dealerDataLogic != null)
            {
                return dealerDataLogic.HasProtectionVehicleService();
            }
            return false;
        }

        public string GetRelevantBrandNames(OperationalMode operationalMode)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (BrandName baseBrandName in BrandMapping.BaseBrandNames)
            {
                if (HasLicenseForBrand(baseBrandName))
                {
                    string arg = baseBrandName.ToString(useXmlEnumAttribute: true);
                    stringBuilder.AppendFormat(", {0}", arg);
                }
            }
            return stringBuilder.ToString().TrimStart(',', ' ');
        }

        public string GetDistributionPartnerNumber(int length)
        {
            return ConfigSettings.TEST_DISTRIBUTION_PARTNER_NUMBER;
        }

        public ISet<string> RetrieveInternationalDealerNumbers()
        {
            return new HashSet<string>();
        }
    }
}
