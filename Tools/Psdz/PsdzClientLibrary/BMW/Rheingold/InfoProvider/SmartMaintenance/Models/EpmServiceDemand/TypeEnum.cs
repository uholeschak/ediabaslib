using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public enum TypeEnum
    {
        [EnumMember]
        WEAR,
        [EnumMember]
        DEFECT
    }
}
