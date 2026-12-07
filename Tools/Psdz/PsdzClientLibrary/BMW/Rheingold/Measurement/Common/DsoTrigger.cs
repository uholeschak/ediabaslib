using BMW.iLean.CommonServiceSec.Logging;
using BMW.Rheingold.Measurement.Common.Data;
using System.Globalization;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class DsoTrigger : ModelBase
    {
        private bool isActivate;

        private int level;

        private TriggerModeImib mode;

        private int position;

        private TriggerSlopeImib slope;

        private string source;

        private TriggerInfos status;

        private int channelNumber;

        private TriggerSensor sensor;

        private bool sourceSetSuccessfully;

        [DataMember]
        public int ChannelNumber
        {
            get
            {
                return channelNumber;
            }
            set
            {
                channelNumber = value;
                RaiseModelChanged("ChannelNumber");
            }
        }

        [DataMember]
        public bool IsActivate
        {
            get
            {
                return isActivate;
            }
            set
            {
                isActivate = value;
                RaiseModelChanged("IsActivate");
            }
        }

        [DataMember]
        public int Level
        {
            get
            {
                return level;
            }
            set
            {
                level = value;
                RaiseModelChanged("Level");
            }
        }

        [DataMember]
        public TriggerModeImib Mode
        {
            get
            {
                return mode;
            }
            set
            {
                mode = value;
                RaiseModelChanged("Mode");
            }
        }

        [DataMember]
        public int Position
        {
            get
            {
                return position;
            }
            set
            {
                position = value;
                RaiseModelChanged("Position");
            }
        }

        [DataMember]
        public TriggerSlopeImib Slope
        {
            get
            {
                return slope;
            }
            set
            {
                slope = value;
                RaiseModelChanged("Slope");
            }
        }

        public string Source
        {
            get
            {
                return Sensor.ToText();
            }
            set
            {
            }
        }

        [DataMember]
        public TriggerSensor Sensor
        {
            get
            {
                return sensor;
            }
            set
            {
                sensor = value;
                RaiseModelChanged("Source");
                RaiseModelChanged("Sensor");
            }
        }

        [DataMember]
        public bool SourceSetSuccessfully
        {
            get
            {
                return sourceSetSuccessfully;
            }
            set
            {
                sourceSetSuccessfully = value;
                RaiseModelChanged("SourceSetSuccessfully");
            }
        }

        [DataMember]
        public TriggerInfos Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
                RaiseModelChanged("Status");
            }
        }

        public DsoTrigger(string source, int position, int level, bool isActivate, TriggerSlopeImib slope, TriggerModeImib mode)
        {
            this.source = source;
            this.position = position;
            this.level = level;
            this.isActivate = isActivate;
            this.slope = slope;
            this.mode = mode;
            channelNumber = -1;
        }

        public TriggerType Save()
        {
            return new TriggerType
            {
                SourceName = Source,
                Position = Position,
                Level = Level.ToString(new CultureInfo("en-GB")),
                Slope = Slope.ToString(),
                Mode = Mode.ToString()
            };
        }

        private void RaiseModelChanged(string propertyName)
        {
            OnPropertyChanged(propertyName);
        }
    }
}
