using System.Runtime.Serialization;

namespace BMW.Rheingold.InfoProvider.SmartMaintenance.Models.EpmServiceDemand
{
    [DataContract]
    public class EslDocument
    {
        [DataMember]
        public long IsarObjectId { get; set; }

        [DataMember]
        public string MainGroup { get; set; }

        [DataMember]
        public string SubCategory { get; set; }

        [DataMember]
        public string PublishedAt { get; set; }

        [DataMember]
        public string SubGroup { get; set; }

        [DataMember]
        public string BusinessId { get; set; }

        [DataMember]
        public string EpmFilterId { get; set; }

        [DataMember]
        public string MainCategory { get; set; }

        [DataMember]
        public string Language { get; set; }

        [DataMember]
        public string Title { get; set; }
    }
}
