using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using BMW.Rheingold.Measurement.Common.Data;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class OsziServiceDlgModel : ServiceDialogModelBase
    {
        [DataMember]
        private string priorText;

        [DataMember]
        private MeasuringConfigurationType configuration;

        public string PriorText
        {
            get
            {
                return priorText;
            }
            set
            {
                if (!object.Equals(priorText, value))
                {
                    priorText = value;
                    OnPropertyChanged("PriorText");
                }
            }
        }

        public MeasuringConfigurationType Configuration
        {
            get
            {
                return configuration;
            }
            set
            {
                if (!object.Equals(configuration, value))
                {
                    configuration = value;
                    OnPropertyChanged("Configuration");
                }
            }
        }
    }
}
