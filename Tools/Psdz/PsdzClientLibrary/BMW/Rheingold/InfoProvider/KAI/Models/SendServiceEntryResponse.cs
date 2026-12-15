using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class SendServiceEntryResponse
    {
        [JsonProperty("serviceEventId")]
        public string ServiceEventId { get; set; }

        [JsonProperty("serviceHistoryTransferId")]
        public string ServiceHistoryTransferId { get; set; }

        [JsonProperty("errors")]
        public List<ErrorDto> Errors { get; set; }
    }
}
