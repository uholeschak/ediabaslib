using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class StiModel : ModelBase
    {
        private int cocurrentAmplitude;

        private StiGeneratorParameter generatorParameter;

        private bool isActive;

        private int resistance;

        private EnumStimulatorFunction selectedStimulatorFunction;

        [DataMember]
        public int CoCurrentAmplitude
        {
            get
            {
                return cocurrentAmplitude;
            }
            set
            {
                cocurrentAmplitude = value;
                OnPropertyChanged("CoCurrentAmplitude");
            }
        }

        [DataMember]
        public StiGeneratorParameter GeneratorParameter
        {
            get
            {
                return generatorParameter;
            }
            set
            {
                generatorParameter = value;
                OnPropertyChanged("GeneratorParameter");
            }
        }

        [DataMember]
        public bool IsActive
        {
            get
            {
                return isActive;
            }
            set
            {
                isActive = value;
                OnPropertyChanged("IsActive");
            }
        }

        [DataMember]
        public int Resistance
        {
            get
            {
                return resistance;
            }
            set
            {
                resistance = value;
                OnPropertyChanged("Resistance");
            }
        }

        [DataMember]
        public EnumStimulatorFunction SelectedStimulatorFunction
        {
            get
            {
                return selectedStimulatorFunction;
            }
            set
            {
                selectedStimulatorFunction = value;
                OnPropertyChanged("SelectedStimulatorFunction");
            }
        }

        public StiModel()
        {
            StiGeneratorParameter stiGeneratorParameter = new StiGeneratorParameter
            {
                Amplitude = 0f,
                Waveform = EnumStiWaveform.Rectangle,
                Offset = 0f,
                Frequency = 100f,
                DutyCycle = 50
            };
            GeneratorParameter = stiGeneratorParameter;
            selectedStimulatorFunction = EnumStimulatorFunction.Generator;
            Resistance = 12800;
            CoCurrentAmplitude = 1;
            isActive = false;
        }
    }
}
