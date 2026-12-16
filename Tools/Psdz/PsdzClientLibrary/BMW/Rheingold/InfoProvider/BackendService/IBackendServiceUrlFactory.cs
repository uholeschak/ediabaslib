using System.Collections.Generic;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.BackendService
{
    public interface IBackendServiceUrlFactory
    {
        List<BackendServiceConfiguration> GetRegisteredServices();

        string Create(BackendServiceType serviceType, string host, bool ignoreCondition = false);
    }
}
