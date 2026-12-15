using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.ICS.Data
{
    [DataContract]
    public class IcsNetworkCredential
    {
        [DataMember]
        public string UserName { get; set; }

        [DataMember]
        public string Password { get; set; }
    }
}
