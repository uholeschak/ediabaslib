using System.Collections.Generic;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Enums
{
    public interface IBackendServiceUrlFactory
    {
        List<BackendServiceConfiguration> GetRegisteredServices();

        string Create(BackendServiceType serviceType, string host, bool ignoreCondition = false);
    }
}
