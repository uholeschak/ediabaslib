using BMW.Rheingold.Measurement.Common.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public interface IDsoManager : IDisposable
    {
        DsoModel Model { get; }

        bool LogarithmicMode { get; set; }

        DsoRecorderModel RecorderModel { get; }

        DsoRecorderData RecorderData { get; }

        float TimePosition { get; set; }

        DsoCursor Cursor { get; }

        bool IsAnyChannelActive { get; }

        bool CanRecording { get; }

        TriggerModeImib TriggerMode { get; set; }

        float TriggerLevel { get; set; }

        int TriggerPosition { get; set; }

        IEnumerable<TriggerSensor> AvailableTriggerSensors { get; }

        event EventHandler<InfoEventArgs> InfoChanged;

        void Start();

        void Shutdown();

        void InitializeChannel(int number);

        void SetCoupling(int channelNo, MeasuringCoupling couplingName, string range);

        void SetOffset(int channelNumber, int offset);

        void ActivateCounter(int channelNo);

        void SetSensor(int channelNo, MeasuringSensor sensorName, bool withCommit = true, bool withClampCliabration = true, bool forceSetting = false);

        void SetSensor(int channel, MeasuringSensor sensor, MeasuringFunction? function, MeasuringCoupling? coupling, string range, bool withSetup = true, bool withClampCliabration = true, bool forceSetting = false);

        void Activate(int channelNo, bool activate);

        void SetRange(int channelNo, string range, bool withCommit = true);

        void SetSamplingRate(float samplingRate);

        Task SwitchModusAsync(RecordType state);

        void SwitchModus(RecordType state);

        void SwitchLogarithmicView(bool doActivate);

        void Hold(bool doHold);

        string RetrieveNotAvailableSensors();

        void Fill(MeasuringConfigurationType dataContainer);

        void StopCounter();

        void StartCounter(int channelNo);

        void ActivateTrigger(bool activate);

        void SetTriggerSlope(TriggerSlopeImib triggerSlope);

        void SetTriggerSource(string sourceName);

        void InterruptCalibration();

        new void Dispose();

        void ReadRecorderCompresseData(float timePosition);

        void SetRecorderTimePosition(float timePosition);

        void SaveModelInLastSetting(MeasuringConfigurationType dataContainer);

        void ResetLastSettingFlag();
    }
}
