using System.Net;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.EDGE
{
    public class EDGEProcessor : IEDGEProcessor
    {
        private IEDGEProcessorImpl edgeProcessImpl;

        public EDGEProcessor(IEDGEProcessorImpl iEdgeProcessorImpl)
        {
            edgeProcessImpl = iEdgeProcessorImpl;
        }

        public HttpStatusCode SendDataToBackend(string vin17, object data, BackendServiceType backendServiceType)
        {
            return edgeProcessImpl.SendDataToBackend(vin17, data, backendServiceType);
        }
    }
}
