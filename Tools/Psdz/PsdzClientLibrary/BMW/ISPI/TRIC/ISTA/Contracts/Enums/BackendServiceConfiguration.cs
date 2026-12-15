using System;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Enums
{
    public class BackendServiceConfiguration
    {
        public BackendServiceType BackendServiceType { get; set; }

        public string Url { get; set; }

        public Func<bool> Condition { get; set; }
    }
}
