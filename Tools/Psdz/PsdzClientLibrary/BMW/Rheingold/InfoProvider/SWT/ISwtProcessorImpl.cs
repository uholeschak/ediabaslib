using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SWTOnline;

namespace BMW.Rheingold.InfoProvider.SWT
{
    public interface ISwtProcessorImpl : ISWTProcessor, ISWTProcessorInternal
    {
        IFSCProvided ConvertFromtypeFSCProvidedToIFSCProvided(typeFSCProvided provided);

        void doFSCPrefetch(object vin7obj);

        typeFSCProvided[] getFSCList(string vin7);
    }
}
