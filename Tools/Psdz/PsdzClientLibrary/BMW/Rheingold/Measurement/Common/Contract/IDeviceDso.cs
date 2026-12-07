using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public interface IDeviceDso : INotifyPropertyChanged
    {
        int TriggerChannel { get; }

        IEnumerable<TriggerSensor> AvailableTriggerSensors { get; }

        int TriggerPosition { get; set; }

        float TriggerLevel { get; set; }

        TriggerSlopeImib TriggerSlope { get; set; }

        TriggerModeImib TriggerModeImib { get; set; }

        TriggerSensor TriggerSensor { get; }

        bool CanRecording { get; }

        long RecorderSampleCount { get; }

        event MeasuredValueChangedEventHandler ValueMeasured;

        event EventHandler<ImibExceptionEventArg> ExceptionEventHandler;

        event EventHandler<RecordingState> RecordingStateEventHandler;

        event EventHandler<IEnumerable<DsoMeasuringValue>> RecordDataEventHandler;

        event EventHandler<decimal> RemainingRecordingSpaceEventHandler;

        event EventHandler<CompressionEventArgs> RemainingCompressTimeEventHandler;

        MeasuringFunctionData SetSensor(int channel, MeasuringSensor sensor, MeasuringFunction? function, MeasuringCoupling? coupling, string range, bool withSetup = true, bool forceSetting = false);

        void Activate(int channelNo, bool activate);

        void ActivateCounter(int channelNo);

        void StartCounter(int channelNo);

        void StopCounter();

        void SetCounter(int channelNo);

        void Start();

        void Stop();

        void Shutdown();

        IEnumerable<string> AvailableSensors(int channel);

        void ActivateTrigger(bool activate);

        void SetTriggerSource(TriggerSensor sensorToSet, bool stopAndStart = true, bool forceSetting = false);

        void Hold(bool doHold);

        void SwitchRecording(RecordType mode);

        void SetSampleRate(float samplingRate, uint frameLength);

        void ReadRecorderCompressedData(long start, long length, long count);
    }
}
