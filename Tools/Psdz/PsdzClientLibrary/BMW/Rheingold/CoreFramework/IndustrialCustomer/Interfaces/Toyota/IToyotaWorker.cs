using System.Collections.Generic;
using System.Net;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Interfaces.Toyota
{
    public interface IToyotaWorker
    {
        void GetNetworkCredentialsAndUrls(string serviceType, out NetworkCredential networkCredentials, out string[] urls);

        object GetTechnicalCampaignForVin(string vin);

        bool UpdateFaultList(object vin, IList<Fault> faults);

        void ExtendFaultListColumns(object lvFaultList, object view);

        string GetAuthorizationHttpHeader();
    }
}
