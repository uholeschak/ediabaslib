using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class ImibGenericServiceDlgModel : ServiceDialogModelBase
    {
        [DataMember]
        private string infoText;

        public string InfoText
        {
            get
            {
                return infoText;
            }
            set
            {
                if (!object.Equals(infoText, value))
                {
                    infoText = value;
                    OnPropertyChanged("InfoText");
                }
            }
        }
    }
}
