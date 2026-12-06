using System.Collections.Generic;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public interface IDeviceUsbTest
    {
        ushort CoolingDuration { get; set; }

        ushort CriticalCurrent { get; set; }

        ushort Current { get; set; }

        float MinVoltage { get; set; }

        ushort PID { get; set; }

        ushort VID { get; set; }

        byte DeviceClass { get; set; }

        byte DeviceProtocol { get; set; }

        byte DeviceSubclass { get; set; }

        ushort Duration { get; set; }

        byte InterfaceClass { get; set; }

        byte InterfaceProtocol { get; set; }

        byte InterfaceSubclass { get; set; }

        IDictionary<string, object> Read();

        void Reset();

        void Start();

        void Stop();
    }
}
