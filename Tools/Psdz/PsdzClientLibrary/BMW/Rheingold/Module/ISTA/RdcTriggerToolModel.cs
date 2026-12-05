using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class RdcTriggerToolModel : ServiceDialogModelBase
    {
        private string txtParamFlow;

        [DataMember]
        public string TxtParamFlow
        {
            get
            {
                return txtParamFlow;
            }
            set
            {
                if (!object.Equals(txtParamFlow, value))
                {
                    txtParamFlow = value;
                    OnPropertyChanged("TxtParamFlow");
                }
            }
        }
    }
}
