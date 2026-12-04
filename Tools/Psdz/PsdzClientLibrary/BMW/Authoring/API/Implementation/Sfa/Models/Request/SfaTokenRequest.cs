using BMW.Authoring.API.Interface.Sfa.Models;
using System.Collections.Generic;

namespace BMW.Authoring.API.Implementation.Sfa.Models.Request
{
    public class SfaTokenRequest
    {
        public SfaTokenRequestType Type { get; set; }

        public List<ISfaFeature> Features { get; set; }
    }
}
