using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.Measurement.Common.Contract;
using System;
using System.Collections.Generic;
using BMW.Rheingold.Measurement.Common;

namespace BMW.Rheingold.Module.ISTA
{
    internal class IMIB_BT : ISTAServiceDialog
    {
        private IDeviceBth bth;
        private IDeviceBth GetBthDevice()
        {
            if (bth == null)
            {
                IDeviceImib deviceImib = MeasurementLauncher.ReserveMeasurementDevice();
                if (deviceImib == null)
                {
                    throw new ArgumentNullException("DeviceImib");
                }

                if (deviceImib.Bth == null)
                {
                    throw new ArgumentNullException("DeviceImib.Bth");
                }

                bth = deviceImib.Bth;
            }

            return bth;
        }

        public IMIB_BT(ParameterContainer InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }

            __handleInParameter();
        }

        public virtual void Prepare()
        {
        }

        public virtual void Reset()
        {
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if ("Bluetooth_Start".Equals(method))
            {
                bool status = false;
                Bluetooth_Start(ref status);
                outParam.setParameter("Status", status);
                return;
            }

            if ("Bluetooth_Stop".Equals(method) || "BT_Stop".Equals(method))
            {
                bool status2 = false;
                Bluetooth_Stop(ref status2);
                outParam.setParameter("Status", status2);
                return;
            }

            if ("Bluetooth_DiscoverDevices".Equals(method) || "BT_DiscoverDevices".Equals(method))
            {
                bool status3 = false;
                string[] deviceAddress = null;
                string[] deviceName = null;
                int deviceCount = 0;
                bool[] authenticated = null;
                bool[] connected = null;
                Bluetooth_DiscoverDevices(ref status3, ref deviceAddress, ref deviceName, ref deviceCount, ref authenticated, ref connected);
                outParam.setParameter("Status", status3);
                outParam.setParameter("DeviceAddress", deviceAddress);
                outParam.setParameter("DeviceName", deviceName);
                outParam.setParameter("DeviceCount", deviceCount);
                outParam.setParameter("Authenticated", authenticated);
                outParam.setParameter("Connected", connected);
                return;
            }

            if ("BT_PinRequest".Equals(method))
            {
                bool status4 = false;
                int pairingMethode = 0;
                string pin = null;
                string bluetoothAddress = inParam.getParameter("BluetoothAddress", "000000000000") as string;
                BT_PinRequest(bluetoothAddress, ref status4, ref pairingMethode, ref pin);
                outParam.setParameter("Status", status4);
                outParam.setParameter("PairingMethode", pairingMethode);
                outParam.setParameter("Pin", pin);
                return;
            }

            if ("BT_PairingRequest".Equals(method))
            {
                bool status5 = false;
                string errorReason = null;
                string bluetoothAddress2 = inParam.getParameter("BluetoothAddress", "000000000000") as string;
                string pin2 = inParam.getParameter("Pin", "0000") as string;
                int pairingDuration = Convert.ToInt32(inParam.getParameter("PairingDuration", 300));
                BT_PairingRequest(bluetoothAddress2, pin2, pairingDuration, ref status5, ref errorReason);
                outParam.setParameter("Status", status5);
                outParam.setParameter("Fehlergrund", errorReason);
                return;
            }

            if ("BT_ConnectionRequest".Equals(method))
            {
                string bluetoothAddress3 = inParam.getParameter("BluetoothAddress", "000000000000") as string;
                string pin3 = inoutParam.getParameter("Pin", "0000") as string;
                int pairingDuration2 = Convert.ToInt32(inParam.getParameter("PairingDuration", 300));
                bool status6 = false;
                Bluetooth_PairRequest(bluetoothAddress3, pairingDuration2, ref status6, ref pin3);
                outParam.setParameter("Status", status6);
                inoutParam.setParameter("Pin", pin3);
                return;
            }

            if ("Bluetooth_PairRequest".Equals(method))
            {
                string bluetoothAddress4 = inParam.getParameter("BluetoothAddress", "000000000000") as string;
                string pin4 = inParam.getParameter("Pin", "0000") as string;
                int pairingDuration3 = Convert.ToInt32(inParam.getParameter("PairingDuration", 300));
                bool status7 = false;
                Bluetooth_PairRequest(bluetoothAddress4, pin4, pairingDuration3, ref status7);
                outParam.setParameter("Status", status7);
                return;
            }

            if ("Bluetooth_GetDeviceInfo".Equals(method))
            {
                string bluetoothAddress5 = inParam.getParameter("BluetoothAddress", null) as string;
                bool status8 = false;
                string deviceName2 = null;
                bool authenticated2 = false;
                bool connected2 = false;
                string deviceAddress2 = null;
                Bluetooth_GetDeviceInfo(bluetoothAddress5, ref status8, ref deviceName2, ref authenticated2, ref connected2, ref deviceAddress2);
                outParam.setParameter("Status", status8);
                outParam.setParameter("DeviceName", deviceName2);
                outParam.setParameter("Authenticated", authenticated2);
                outParam.setParameter("Connected", connected2);
                outParam.setParameter("DeviceAddress", deviceAddress2);
                return;
            }

            throw new ServiceDialogMethodUnsupportedException(method);
        }

        public virtual void Bluetooth_Start(ref bool status)
        {
            Logger.WriteInformation("Bluetooth_Start called");
            try
            {
                status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_Stop()", exception);
                status = false;
            }
        }

        public virtual void Bluetooth_Stop(ref bool status)
        {
            Logger.WriteInformation("Bluetooth_Stop called");
            try
            {
                GetBthDevice().Stop();
                status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_Stop()", exception);
                status = false;
            }
        }

        public virtual void Bluetooth_DiscoverDevices(ref bool status, ref string[] deviceAddress, ref string[] deviceName, ref int deviceCount, ref bool[] authenticated, ref bool[] connected)
        {
            Logger.WriteInformation("Bluetooth_DiscoverDevices called");
            deviceName = new string[100];
            deviceAddress = new string[100];
            deviceCount = 0;
            try
            {
                IList<BthDeviceInfo> list = GetBthDevice().DiscoverDevices();
                if (list != null)
                {
                    deviceCount = list.Count;
                    for (int i = 0; i < deviceCount; i++)
                    {
                        deviceAddress[i] = list[i].DeviceAddress;
                        deviceName[i] = list[i].DeviceName;
                    }
                }

                status = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_DiscoverDevices()", exception);
                status = false;
            }
        }

        public virtual void Bluetooth_PairRequest(string bluetoothAddress, string pin, int pairingDuration, ref bool status)
        {
            Logger.WriteInformation("Bluetooth_PairRequest called");
            try
            {
                IDeviceBth bthDevice = GetBthDevice();
                status = bthDevice.Connect(pairingDuration, bluetoothAddress, pin);
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_PairRequest()", exception);
                status = false;
            }
        }

        public virtual void Bluetooth_PairRequest(string bluetoothAddress, int pairingDuration, ref bool status, ref string pin)
        {
            Logger.WriteInformation("Bluetooth_PairRequest called");
            try
            {
                BthDeviceInfo bthDeviceInfo = GetBthDevice().Connect(bluetoothAddress, pin);
                pin = bthDeviceInfo.SSPin;
                status = (!string.IsNullOrEmpty(bthDeviceInfo.SSPin) && bthDeviceInfo.SSPin.Length > 4) || (!string.IsNullOrEmpty(bthDeviceInfo.PairingStatus) && !bthDeviceInfo.PairingStatus.Equals("Pairing"));
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_PairRequest()", exception);
                status = false;
            }
        }

        private void Bluetooth_GetDeviceInfo(string bluetoothAddress, ref bool status, ref string deviceName, ref bool authenticated, ref bool connected, ref string deviceAddress)
        {
            Logger.WriteInformation("Bluetooth_GetDeviceInfo called");
            try
            {
                BthDeviceInfo deviceInfo = GetBthDevice().GetDeviceInfo(bluetoothAddress);
                if (deviceInfo != null)
                {
                    status = true;
                    deviceName = deviceInfo.DeviceName;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.Bluetooth_GetDeviceInfo()", exception);
                status = false;
            }
        }

        private void BT_PinRequest(string bluetoothAddress, ref bool status, ref int pairingMethode, ref string pin)
        {
            Logger.WriteInformation("BT_PinRequest called");
            try
            {
                BthDeviceInfo deviceInfo = GetBthDevice().GetDeviceInfo(bluetoothAddress);
                if (deviceInfo != null)
                {
                    status = deviceInfo.Connected;
                    pairingMethode = ((string.IsNullOrEmpty(deviceInfo.SSPin) || "-1".Equals(deviceInfo.SSPin)) ? 1 : 2);
                    if (pairingMethode == 2)
                    {
                        pin = deviceInfo.SSPin;
                    }
                }
                else
                {
                    pairingMethode = 1;
                    pin = "-1";
                    status = false;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.BT_PinRequest()", exception);
                status = false;
                pairingMethode = 1;
                pin = "-1";
            }
        }

        private void BT_PairingRequest(string bluetoothAddress, string pin, int pairingDuration, ref bool status, ref string errorReason)
        {
            Logger.WriteInformation("BT_PairingRequest called");
            try
            {
                BthDeviceInfo bthDeviceInfo = GetBthDevice().PairingRequest(bluetoothAddress, pin, pairingDuration);
                errorReason = (string.IsNullOrEmpty(bthDeviceInfo.ErrorReason) ? bthDeviceInfo.PairingStatus : bthDeviceInfo.ErrorReason);
                status = errorReason.ToLower().Contains("success");
            }
            catch (Exception exception)
            {
                Log.WarningException("IMIB_BT.BT_PinRequest()", exception);
                status = false;
            }
        }
    }
}