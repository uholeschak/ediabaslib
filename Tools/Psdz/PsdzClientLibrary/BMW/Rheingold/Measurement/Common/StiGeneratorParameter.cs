using System.Globalization;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class StiGeneratorParameter : ModelBase
    {
        private float amplitude;

        private int dutyCycle;

        private float frequency;

        private float offset;

        private EnumStiWaveform waveForm;

        [DataMember]
        public float Amplitude
        {
            get
            {
                return amplitude;
            }
            set
            {
                amplitude = value;
                OnPropertyChanged("Amplitude");
            }
        }

        public string AmplitudeAsString => Amplitude.ToString(CultureInfo.GetCultureInfo("en-GB"));

        [DataMember]
        public int DutyCycle
        {
            get
            {
                return dutyCycle;
            }
            set
            {
                dutyCycle = value;
                OnPropertyChanged("DutyCycle");
            }
        }

        [DataMember]
        public float Frequency
        {
            get
            {
                return frequency;
            }
            set
            {
                frequency = value;
                OnPropertyChanged("Frequency");
            }
        }

        public string FrequencyAsString => Frequency.ToString(CultureInfo.GetCultureInfo("en-GB"));

        [DataMember]
        public float Offset
        {
            get
            {
                return offset;
            }
            set
            {
                offset = value;
                OnPropertyChanged("Offset");
            }
        }

        public string OffsetAsString => Offset.ToString(CultureInfo.GetCultureInfo("en-GB"));

        [DataMember]
        public EnumStiWaveform Waveform
        {
            get
            {
                return waveForm;
            }
            set
            {
                waveForm = value;
                OnPropertyChanged("Waveform");
            }
        }
    }
}
