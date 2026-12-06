using System.Collections.Generic;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public interface IDeviceUsbT
    {
        int Current { get; set; }

        void Stop();

        void Reset();

        void Start();

        void Setup();

        void SetupP();

        IDictionary<string, object> Read();
    }
}
