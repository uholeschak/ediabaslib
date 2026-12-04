using System;

namespace BMW.Authoring.API.Implementation.Sfa.Models.Request
{
    public class SfaBaseRequest
    {
        public string Host { get; set; }

        public string System { get; set; }

        public int MessageFormatVersion { get; set; } = 2;

        public DateTime Date { get; set; }

        public string VIN17 { get; set; }
    }
}
