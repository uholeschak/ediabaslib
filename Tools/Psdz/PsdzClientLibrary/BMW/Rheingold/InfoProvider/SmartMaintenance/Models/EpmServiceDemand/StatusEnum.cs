using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public enum StatusEnum
    {
        [EnumMember]
        OK,
        [EnumMember]
        PENDING,
        [EnumMember]
        OVERDUE,
        [EnumMember]
        IMMEDIATE
    }
}
