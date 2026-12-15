using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Models
{
    public class ErrorDto
    {
        [JsonProperty("eventId")]
        public string EventId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("cavorsRequestId")]
        public string CavorsRequestId { get; set; }

        [JsonProperty("cavorsSessionId")]
        public string CavorsSessionId { get; set; }

        [JsonProperty("parameters")]
        public ErrorParametersDto Parameters { get; set; }
    }
}
