using BMW.Authoring.API.Interface.Sfa.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMW.Authoring.API.Implementation.Sfa.Models.Request;

public class SfaFeature : SfaFeatureBase, ISfaFeature
{
    public int EnableType { get; set; }

    [JsonProperty(PropertyName = "ECU-UID")]
    public string ECU_UID { get; set; }

    public List<SfaValidityCondition> ValidityConditions { get; set; }

    public List<SfaFeatureSpecificField> FeatureSpecificFields { get; set; }
}
