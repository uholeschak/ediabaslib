using System.Collections.Generic;

namespace BMW.Rheingold.Measurement.Common.Contract
{
    public interface IDeviceBth
    {
        bool Connect(int pairingDuration, string btAddress, string pin);

        BthDeviceInfo Connect(string btAddress, string pin);

        IList<BthDeviceInfo> DiscoverDevices();

        void Stop();

        BthDeviceInfo GetDeviceInfo(string bluetoothAddress);

        BthDeviceInfo PairingRequest(string bluetoothAddress, string pin, int pairingDuration);
    }
}
