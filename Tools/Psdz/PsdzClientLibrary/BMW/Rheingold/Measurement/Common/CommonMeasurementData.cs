using BMW.Rheingold.Measurement.Common.Data;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class CommonMeasurementData : ModelBase
    {
        [DataMember]
        private MeasuringConfigurationType lastConfiguration;

        [DataMember]
        private bool useLastSettings;

        [DataMember]
        private bool isDsoAlreadyConfigured;

        [DataMember]
        private bool isDmmAlreadyConfigured;

        public MeasuringConfigurationType LastConfiguration
        {
            get
            {
                return lastConfiguration;
            }
            set
            {
                lastConfiguration = value;
                OnPropertyChanged("LastConfiguration");
            }
        }

        public bool UseLastSettings
        {
            get
            {
                return useLastSettings;
            }
            set
            {
                useLastSettings = value;
                OnPropertyChanged("UseLastSettings");
            }
        }

        public bool IsDsoAlreadyConfigured
        {
            get
            {
                return isDsoAlreadyConfigured;
            }
            set
            {
                isDsoAlreadyConfigured = value;
                OnPropertyChanged("IsDsoAlreadyConfigured");
            }
        }

        public bool IsDmmAlreadyConfigured
        {
            get
            {
                return isDmmAlreadyConfigured;
            }
            set
            {
                isDmmAlreadyConfigured = value;
                OnPropertyChanged("IsDmmAlreadyConfigured");
            }
        }

        public CommonMeasurementData()
        {
            lastConfiguration = new MeasuringConfigurationType();
            useLastSettings = false;
        }
    }
}
