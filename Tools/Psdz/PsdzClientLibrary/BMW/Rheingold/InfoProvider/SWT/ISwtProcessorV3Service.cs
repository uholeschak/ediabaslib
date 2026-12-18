using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SWT.DTOs;

namespace BMW.Rheingold.InfoProvider.SWT
{
    public interface ISwtProcessorV3Service : ISWTProcessor, ISWTProcessorInternal
    {
        TypeFSCProvidedDto[] GetFSCList(string vin7, string vin17, string[] internationalDealerNumber, TypeResourceIndicatorDto indicator, string applicationNo, string upgradeIndex, int retry);

        IFSCProvided ConvertToIFSCProvided(TypeFSCProvidedDto provided);

        List<IFSCProvided> GetIFscProvidedList(string svin, string[] sHaendlernummer);
    }
}
