using BMW.Rheingold.Measurement.Common.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.Measurement.Common.Contract;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class DsoModel : ModelBase, IDisposable
    {
        private float counterDutyCycle;

        private float counterFrequency;

        private float counterPeriodicTime;

        private bool isHold;

        private bool logarithmicMode;

        private EnumMeasuringStatus measuringStatus;

        private DsoRecorderModel recorderData;

        private float samplingRate;

        private float timePosition;

        [DataMember]
        private decimal remainingRecordingSpace;

        [DataMember]
        private RecordingWarningReason recordingWarningReason;

        [DataMember]
        private MeasuringConfigurationType configuration;

        private InfoEventArgs infoEvent;

        public IDeviceDso DsoDevice { get; set; }

        [DataMember]
        public InfoEventArgs InfoEvent
        {
            get
            {
                return infoEvent;
            }
            set
            {
                infoEvent = value;
                OnPropertyChanged("InfoEvent");
            }
        }

        public RecordingWarningReason RecordingWarningReason
        {
            get
            {
                return recordingWarningReason;
            }
            set
            {
                recordingWarningReason = value;
                OnPropertyChanged("RecordingWarningReason");
            }
        }

        [DataMember]
        public float CounterDutyCycle
        {
            get
            {
                return counterDutyCycle;
            }
            set
            {
                counterDutyCycle = value;
                NotifyModelChanged("CounterDutyCycle");
            }
        }

        [DataMember]
        public float CounterFrequency
        {
            get
            {
                return counterFrequency;
            }
            set
            {
                counterFrequency = value;
                NotifyModelChanged("CounterFrequency");
            }
        }

        [DataMember]
        public float CounterPeriodicTime
        {
            get
            {
                return counterPeriodicTime;
            }
            set
            {
                counterPeriodicTime = value;
                NotifyModelChanged("CounterPeriodicTime");
            }
        }

        public RecordType CurrentState
        {
            get
            {
                return RecorderData.CurrentState;
            }
            set
            {
                if (RecorderData != null)
                {
                    RecorderData.CurrentState = value;
                }
                OnPropertyChanged("CurrentState");
            }
        }

        [DataMember]
        public DsoCursor CursorData { get; private set; }

        [DataMember]
        public DsoChannel[] DsoChannel { get; private set; }

        [DataMember]
        public bool IsHold
        {
            get
            {
                return isHold;
            }
            set
            {
                if (isHold != value)
                {
                    isHold = value;
                    NotifyModelChanged("IsHold");
                }
            }
        }

        [DataMember]
        public bool LogarithmicMode
        {
            get
            {
                return logarithmicMode;
            }
            set
            {
                logarithmicMode = value;
                DsoChannel[1].CalculateLogarythmic = logarithmicMode;
                DsoChannel[2].CalculateLogarythmic = logarithmicMode;
                NotifyModelChanged("LogarithmicMode");
            }
        }

        [DataMember]
        public EnumMeasuringStatus MeasuringStatus
        {
            get
            {
                return measuringStatus;
            }
            set
            {
                if (measuringStatus != value)
                {
                    measuringStatus = value;
                    NotifyModelChanged("MeasuringStatus");
                }
            }
        }

        public decimal RemainingRecordingSpace
        {
            get
            {
                return remainingRecordingSpace;
            }
            set
            {
                remainingRecordingSpace = value;
                OnPropertyChanged("RemainingRecordingSpace");
            }
        }

        [DataMember]
        public DsoRecorderModel RecorderData
        {
            get
            {
                return recorderData;
            }
            private set
            {
                recorderData = value;
                OnPropertyChanged("RecorderData");
            }
        }

        public MeasuringConfigurationType Configuration
        {
            get
            {
                return configuration;
            }
            private set
            {
                configuration = value;
                OnPropertyChanged("Configuration");
            }
        }

        [DataMember]
        public float SamplingRate
        {
            get
            {
                return samplingRate;
            }
            set
            {
                samplingRate = value;
                if (RecorderData != null)
                {
                    RecorderData.SamplingRate = samplingRate;
                }
                NotifyModelChanged("SamplingRate");
                if (CurrentState.IsViewingRecord())
                {
                    NotifyModelChanged("TimeSliderEndPoint");
                }
            }
        }

        [DataMember]
        public float TimePosition
        {
            get
            {
                return timePosition;
            }
            set
            {
                timePosition = value;
                if (RecorderData != null)
                {
                    RecorderData.TimePosition = timePosition;
                }
                NotifyModelChanged("TimePosition");
                NotifyModelChanged("TimeSliderEndPoint");
            }
        }

        [DataMember]
        public DsoTrigger TriggerData { get; private set; }

        private bool DisplayCompress => CurrentState == RecordType.ViewRecordCompressed;

        public DsoModel()
        {
            RecorderData = new DsoRecorderModel(0, RecordType.Deactivated, 0f, null);
            DsoChannel = new DsoChannel[3];
            DsoChannel[1] = new DsoChannel(1);
            DsoChannel[1].AvailableSensors = new List<string>();
            DsoChannel[2] = new DsoChannel(2);
            DsoChannel[2].AvailableSensors = new List<string>();
            CursorData = new DsoCursor();
            TriggerData = new DsoTrigger("Probes1", 50, 0, isActivate: false, TriggerSlopeImib.Pos, TriggerModeImib.Auto);
            SamplingRate = 10000f;
            configuration = new MeasuringConfigurationType();
        }

        public DsoModel(IDeviceDso dsoDevice)
        {
            DsoDevice = dsoDevice;
            DsoDevice.RecordingStateEventHandler += DsoDevice_RecordingStateEventHandler;
            DsoChannel = new DsoChannel[3];
            DsoChannel[1] = new DsoChannel(1);
            DsoChannel[1].AvailableSensors = CreateCacheSensors(1);
            DsoChannel[2] = new DsoChannel(2);
            DsoChannel[2].AvailableSensors = CreateCacheSensors(2);
            CursorData = new DsoCursor();
            TriggerData = new DsoTrigger("Probes1", 50, 0, isActivate: false, TriggerSlopeImib.Pos, TriggerModeImib.Auto);
            SamplingRate = 10000f;
            configuration = new MeasuringConfigurationType();
        }

        private void DsoDevice_RecordingStateEventHandler(object sender, RecordingState e)
        {
            switch (e)
            {
                case RecordingState.CompressingProgress:
                    MeasuringStatus = EnumMeasuringStatus.BUSY;
                    ResetChannels();
                    break;
                case RecordingState.Recording:
                    MeasuringStatus = EnumMeasuringStatus.RECORDING;
                    break;
                default:
                    MeasuringStatus = EnumMeasuringStatus.OK;
                    break;
            }
        }

        public void SaveModel(MeasuringConfigurationType config)
        {
            config.Dso.Channel.Clear();
            config.Dso.Channel.Add(DsoChannel[1].Save());
            config.Dso.Channel.Add(DsoChannel[2].Save());
            config.Dso.Trigger = TriggerData.Save();
            config.Dso.Cursor = CursorData.Save();
            TimeType timeType = new TimeType();
            timeType.Position = TimePosition.ToString(CultureInfo.InvariantCulture);
            timeType.Samplerate = SamplingRate.ToString(CultureInfo.InvariantCulture);
            config.Dso.Time = timeType;
            DisplayType displayType = new DisplayType();
            displayType.Log = LogarithmicMode;
            config.Dso.Display = displayType;
        }

        public void UpdateMeasuringData(IEnumerable<DsoMeasuringValue> measuringValues)
        {
            foreach (DsoMeasuringValue measuringValue in measuringValues)
            {
                DsoChannel[measuringValue.ChannelNo].UpdateMeasuringData(measuringValue);
            }
        }

        public void ResetChannels()
        {
            DsoChannel.Where((DsoChannel x) => x != null).ForEach(delegate (DsoChannel x)
            {
                x.CleanMeasuringData();
            });
        }

        public void CreateRecordData()
        {
            if (RecorderData == null)
            {
                RecorderData = new DsoRecorderModel(500, CurrentState, SamplingRate, DsoDevice);
            }
            else
            {
                RecorderData.Initialize(500, CurrentState, SamplingRate, DsoDevice);
            }
        }

        public void KillRecorderData()
        {
            RecorderData.Clear();
        }

        private IEnumerable<string> CreateCacheSensors(int channel)
        {
            return from x in DsoDevice.AvailableSensors(channel)
                   where !x.Equals("TriggerClamp", StringComparison.OrdinalIgnoreCase)
                   select x;
        }

        private void NotifyModelChanged(string name)
        {
            OnPropertyChanged(name);
        }

        public void Dispose()
        {
            DsoDevice.RecordingStateEventHandler -= DsoDevice_RecordingStateEventHandler;
        }
    }
}
