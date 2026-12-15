using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class Lp2EntriesDto
    {
        [JsonProperty("correctionCounter")]
        public int CorrectionCounter { get; set; }

        [JsonProperty("dealerNumber")]
        public string DealerNumber { get; set; }

        [JsonProperty("isBMWDealer")]
        public bool IsBMWDealer { get; set; }

        [JsonProperty("positionCounter")]
        public int PositionCounter { get; set; }

        [JsonProperty("serviceDay")]
        public int ServiceDay { get; set; }

        [JsonProperty("serviceMonth")]
        public int ServiceMonth { get; set; }

        [JsonProperty("servicePosition")]
        public List<ServicePositionDto> ServicePosition { get; set; }

        [JsonProperty("serviceState")]
        public int ServiceState { get; set; }

        [JsonProperty("serviceYear")]
        public int ServiceYear { get; set; }

        [JsonProperty("totalDistanceKM")]
        public int TotalDistanceKM { get; set; }
    }
}
