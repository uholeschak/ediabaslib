using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class SendServiceEntryRequest
    {
        [JsonProperty("dealerData")]
        public DealerDataInputDto DealerData { get; set; }

        [JsonProperty("serviceEntry")]
        public PostServiceEntryDto ServiceEntry { get; set; }
    }
}
