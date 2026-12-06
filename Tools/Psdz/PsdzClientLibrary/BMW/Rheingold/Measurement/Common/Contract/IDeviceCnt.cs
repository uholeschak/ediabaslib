using System.Collections.Generic;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public delegate void MeasuredValueChangedEventHandler(object sender, MeasuredValueEventArgs eventData);

    public interface IDeviceCnt
    {
        bool IsActive { get; }

        event MeasuredValueChangedEventHandler ValueMeasured;

        void Initialize(ImibCounterConfigData data);

        void Initialize(ChannelData channelData, EnumLowPassFilter filter, float triggerLevel);

        bool Stop();

        bool Start();

        void StartProtocol(ChannelData channel, EnumLowPassFilter filter, float triggerLevel);

        void StartProtocol();

        void StopProtocol();

        void ActivateProtocol(ChannelData channel, EnumLowPassFilter filter, float triggerLevel);

        void StartReading();

        void StopReading();

        bool Reset();

        bool Setup();

        IDictionary<string, object> Read();

        void Activate(ChannelData channel, EnumLowPassFilter filter, float triggerLevel);
    }
}
