using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class PostCbsListDto
    {
        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("serviceStatus")]
        public string ServiceStatus { get; set; }

        [JsonProperty("serviceCount")]
        public long ServiceCount { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("remainingTime")]
        public string RemainingTime { get; set; }

        [JsonProperty("includeRangeDistance")]
        public long IncludeRangeDistance { get; set; }

        [JsonProperty("remainingRange")]
        public RemainingRangeDto RemainingRange { get; set; }
    }
}
