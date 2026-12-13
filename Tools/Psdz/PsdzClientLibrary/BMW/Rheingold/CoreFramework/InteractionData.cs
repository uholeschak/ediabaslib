using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework
{
    [DataContract]
    public class InteractionData
    {
        [DataMember]
        public string ContainsText { get; set; }

        [DataMember]
        public string Question { get; set; }

        [DataMember]
        public string Answer { get; set; }
    }
}

