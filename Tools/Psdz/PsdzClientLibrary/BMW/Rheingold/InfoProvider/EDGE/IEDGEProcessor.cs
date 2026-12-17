using System.Net;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.EDGE
{
    public interface IEDGEProcessor
    {
        HttpStatusCode SendDataToBackend(string vin17, object data, BackendServiceType backendServiceType);
    }
}
