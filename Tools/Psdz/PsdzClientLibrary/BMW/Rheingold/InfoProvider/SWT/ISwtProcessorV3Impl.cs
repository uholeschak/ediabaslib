using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SWTOnlineV301;

namespace BMW.Rheingold.InfoProvider.SWT
{
    public interface ISwtProcessorV3Impl : ISWTProcessor, ISWTProcessorInternal
    {
        typeFSCProvided[] getFSCList(string vin7, string vin17, string[] internationalDealerNumber, typeResourceIndicator indicator, string applicationNo, string upgradeIndex, int retry);

        IFSCProvided ConvertToIFSCProvided(typeFSCProvided provided);

        List<IFSCProvided> GetIFscProvidedList(string svin, string[] sHaendlernummer);
    }
}
