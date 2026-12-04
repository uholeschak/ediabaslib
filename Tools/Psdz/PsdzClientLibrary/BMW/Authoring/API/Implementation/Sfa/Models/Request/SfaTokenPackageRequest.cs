using System.Collections.Generic;

namespace BMW.Authoring.API.Implementation.Sfa.Models.Request
{
    public class SfaTokenPackageRequest : SfaBaseRequest
    {
        public string FeatureSetReference { get; set; }

        public List<SfaTokenRequest> TokenRequests { get; set; }
    }
}
