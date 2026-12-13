using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework
{
    [DataContract]
    public class TestAutomationData
    {
        [DataMember]
        public bool DefaultResponse { get; set; }

        [DataMember]
        public InteractionData[] InteractionData { get; set; }
    }
}
