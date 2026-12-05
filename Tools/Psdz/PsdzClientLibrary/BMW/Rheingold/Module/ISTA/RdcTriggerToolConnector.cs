using System;
using System.Threading;
using Windows.Devices.HumanInterfaceDevice;
using PsdzClient;

namespace BMW.Rheingold.Module.ISTA
{
    public class RdcTriggerToolConnector
    {
        private const int VENDOR_ID = 1155;
        private const int PRODUCT_ID = 41497;
        private const string RDC_TRIGGER_TOOL_USB_DEVICE_PATH = "\\\\?\\hid#vid_0483&pid_a219&mi_00&col01#8&59dc2b4&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}";
        private HidDevice _device;
        private ManualResetEvent _waiter = new ManualResetEvent(initialState: false);
        private string _lastData = string.Empty;
        private string _lastVersion = string.Empty;
        public bool BarcodeScan;
        public HidDevice Device
        {
            get
            {
                return _device;
            }

            set
            {
                _device = value;
            }
        }

        [PreserveSource(Cleaned = true)]
        public void ClearBuffer()
        {
        }

        [PreserveSource(Cleaned = true)]
        public void OpenCommunication()
        {
        }

        private void Device_Removed()
        {
        }

        [PreserveSource(Cleaned = true)]
        private void Device_Inserted()
        {
        }

        [PreserveSource(SignatureModified = true)]
        private void UsbHidReportCallback()
        {
            //[-] if (report.ReportId != 0)
            {
                try
                {
                    //[-] (_lastData, _lastVersion) = RdcTriggerToolDataConverter.Convert(report.Data, BarcodeScan);
                    //[-] _waiter.Set();
                }
                catch (Exception)
                {
                }

                //[-] Device.ReadReport(UsbHidReportCallback);
            }
        }

        public (bool success, string report, string version) WaitForData(int timeout)
        {
            _waiter.Reset();
            if (_waiter.WaitOne(timeout))
            {
                return (success: true, report: _lastData, version: _lastVersion);
            }

            return (success: false, report: null, version: null);
        }
    }
}