using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning.Services
{
    internal class SessionResponse
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }
    }
}
