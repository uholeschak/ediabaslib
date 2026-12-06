using BMW.Rheingold.ISTA.CoreFramework.ServiceDialoge;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public class ZaehlerServiceDlgModel : ServiceDialogModelBase
    {
        [DataMember]
        private string prioText;

        [DataMember]
        private string measuringValue;

        [DataMember]
        private string unit;

        [DataMember]
        private string toleranceText;

        [DataMember]
        private bool showTolerance;

        [DataMember]
        private string resultName;

        [DataMember]
        private CntData counterData;

        public string PrioText
        {
            get
            {
                return prioText;
            }
            set
            {
                if (!object.Equals(prioText, value))
                {
                    prioText = value;
                    OnPropertyChanged("PrioText");
                }
            }
        }

        public string MeasuringValue
        {
            get
            {
                return measuringValue;
            }
            set
            {
                if (!object.Equals(measuringValue, value))
                {
                    measuringValue = value;
                    OnPropertyChanged("MeasuringValue");
                }
            }
        }

        public string ToleranceText
        {
            get
            {
                return toleranceText;
            }
            set
            {
                if (!object.Equals(toleranceText, value))
                {
                    toleranceText = value;
                    OnPropertyChanged("ToleranceText");
                }
            }
        }

        public string Unit
        {
            get
            {
                return unit;
            }
            set
            {
                if (!object.Equals(unit, value))
                {
                    unit = value;
                    OnPropertyChanged("Unit");
                }
            }
        }

        public bool ShowTolerance
        {
            get
            {
                return showTolerance;
            }
            set
            {
                if (!object.Equals(showTolerance, value))
                {
                    showTolerance = value;
                    OnPropertyChanged("ShowTolerance");
                }
            }
        }

        public string ResultName
        {
            get
            {
                return resultName;
            }
            set
            {
                if (!object.Equals(resultName, value))
                {
                    resultName = value;
                    OnPropertyChanged("ResultName");
                }
            }
        }

        public CntData CounterData
        {
            get
            {
                return counterData;
            }
            set
            {
                counterData = value;
                if (!string.IsNullOrEmpty(resultName))
                {
                    MeasuringValue = counterData.ToString(resultName);
                }
            }
        }
    }
}
