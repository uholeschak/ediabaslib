using System;
using System.Runtime.Serialization;
using BMW.Rheingold.Measurement.Common.Contract;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class DsoRecorderModel : ModelBase
    {
        [DataMember]
        private long sampleCount;

        [DataMember]
        private float timePosition;

        [DataMember]
        private int amountOfChannelData;

        [DataMember]
        private bool calcCompressed;

        [DataMember]
        private bool isRecordingEnabled;

        [DataMember]
        private float recordedTime;

        [DataMember]
        private float samplingRate;

        [DataMember]
        private RecordType currentState;

        [DataMember]
        private CompressionEventArgs compressionProgress;

        public CompressionEventArgs CompressionProgress
        {
            get
            {
                return compressionProgress;
            }
            set
            {
                compressionProgress = value;
                OnPropertyChanged("CompressionProgress");
            }
        }

        public long SampleCount
        {
            get
            {
                return sampleCount;
            }
            set
            {
                sampleCount = value;
                OnPropertyChanged("SampleCount");
            }
        }

        public float TimePosition
        {
            get
            {
                return timePosition;
            }
            set
            {
                timePosition = value;
                OnPropertyChanged("TimePosition");
            }
        }

        public int AmountOfChannelData
        {
            get
            {
                return amountOfChannelData;
            }
            set
            {
                amountOfChannelData = value;
                OnPropertyChanged("AmountOfChannelData");
            }
        }

        public bool CalcCompressed
        {
            get
            {
                return calcCompressed;
            }
            set
            {
                calcCompressed = value;
                OnPropertyChanged("CalcCompressed");
            }
        }

        public bool IsRecordingEnabled
        {
            get
            {
                return isRecordingEnabled;
            }
            set
            {
                isRecordingEnabled = value;
                OnPropertyChanged("IsRecordingEnabled");
            }
        }

        public float RecordedTime
        {
            get
            {
                return recordedTime;
            }
            set
            {
                recordedTime = value;
                OnPropertyChanged("RecordedTime");
            }
        }

        public float SamplingRate
        {
            get
            {
                return samplingRate;
            }
            set
            {
                samplingRate = value;
                OnPropertyChanged("SamplingRate");
            }
        }

        public RecordType CurrentState
        {
            get
            {
                return currentState;
            }
            set
            {
                currentState = value;
                IsRecordingEnabled = currentState == RecordType.Recording;
                CalcCompressed = currentState == RecordType.ViewRecordCompressed;
                OnPropertyChanged("CurrentState");
            }
        }

        public void SetSampleCount(long sampleCount)
        {
            SampleCount = sampleCount;
        }

        private static float RecordedTimeCalculator(bool isRecordEnabled, float samplingRate, long sampleCount)
        {
            if (isRecordEnabled)
            {
                return -1f;
            }
            if (sampleCount == 0L)
            {
                throw new ArgumentException("Samplecount is 0.");
            }
            return (float)sampleCount * 1f / samplingRate;
        }

        public void UpdateView()
        {
            OnPropertyChanged("CurrentState");
        }

        public DsoRecorderModel(int amountOfChannelData, RecordType currentState, float samplingRate, IDeviceDso dsoDevice)
        {
            Initialize(amountOfChannelData, currentState, samplingRate, dsoDevice);
        }

        public void Initialize(int amountOfChannelData, RecordType currentState, float samplingRate, IDeviceDso dsoDevice)
        {
            AmountOfChannelData = amountOfChannelData;
            CurrentState = currentState;
            SamplingRate = samplingRate;
            SampleCount = dsoDevice?.RecorderSampleCount ?? 0;
            TimePosition = 0.5f;
            RecordedTime = RecordedTimeCalculator(currentState == RecordType.Deactivated, SamplingRate, SampleCount);
        }

        public void Clear()
        {
            AmountOfChannelData = 0;
            CurrentState = RecordType.Deactivated;
            SamplingRate = 0f;
            SampleCount = 0L;
            TimePosition = 0.5f;
        }
    }
}
