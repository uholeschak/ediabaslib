using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace BMW.Authoring.API.Implementation.Sfa.Models.Request
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum SfaTokenRequestType
    {
        [EnumMember(Value = "")]
        none,
        [EnumMember(Value = "vin")]
        vin,
        [EnumMember(Value = "ecu-uid")]
        ecu_uid,
        [EnumMember(Value = "vin-ecu-uid")]
        vin_ecu_uid,
        [EnumMember(Value = "ecu-uid-ecu-uid")]
        ecu_uid_ecu_uid,
        [EnumMember(Value = "hsm-jtag")]
        hsm_jtag
    }
}
