using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.InfoProvider.BackendService
{
    public class BackendServiceConfiguration
    {
        public BackendServiceType BackendServiceType { get; set; }

        public string Url { get; set; }

        public Func<bool> Condition { get; set; }
    }
}
