using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public enum ErrorTypeEnum
    {
        [EnumMember]
        DATA_QUERY_INCOMPLETE,
        [EnumMember]
        DATA_QUERY_TEMPORARILY_INCOMPLETE
    }
}
