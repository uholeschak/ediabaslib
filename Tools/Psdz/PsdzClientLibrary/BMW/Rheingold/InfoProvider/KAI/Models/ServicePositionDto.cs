using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class ServicePositionDto
    {
        [JsonProperty("cbsCode")]
        public int CbsCode { get; set; }

        [JsonProperty("distanceExceededBy")]
        public int DistanceExceededBy { get; set; }

        [JsonProperty("positionState")]
        public int PositionState { get; set; }

        [JsonProperty("timeExceededBy")]
        public int TimeExceededBy { get; set; }
    }
}
