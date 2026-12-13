using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using System;
using BMW.Rheingold.VehicleCommunication.Ptd;

namespace BMW.Rheingold.VehicleCommunication
{
    public class PassThruD
    {
        private static readonly PtdXCtrl ptdCtrl;

        static PassThruD()
        {
            try
            {
                ptdCtrl = new PtdXCtrl();
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.PassThruD()", exception);
            }
        }

        public static int InitPttDeviceRplus()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.InitPttDeviceRplus", "Initializing PTT device");
                    return ptdCtrl.InitPttDeviceRplus();
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.InitPttDeviceRplus", exception);
            }
            return -1;
        }

        public static int GetPttDeviceEnetCapability(out int enetCapability)
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.GetPttDeviceEnetCapability", "Initializing PTT device");
                    return ptdCtrl.GetPttDeviceEnetCapability(out enetCapability);
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.GetPttDeviceEnetCapability", exception);
            }
            enetCapability = 0;
            return -1;
        }

        public static int InitPttDeviceEnet()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.InitPttDeviceEnet", "Initializing PTT device");
                    return ptdCtrl.InitPttDeviceEnet();
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.InitPttDeviceEnet", exception);
            }
            return -1;
        }

        public static int InitPttDeviceEnetEx()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.InitPttDeviceEnetEx", "Initializing PTT device");
                    object pInfo;
                    return ptdCtrl.InitPttDeviceEnetEx(out pInfo);
                }
            }
            catch (Exception ex)
            {
                Log.WarningException("PassThruD.InitPttDeviceEnetEx", ex);
                Console.WriteLine(ex.GetType().FullName);
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.HResult.ToString("X"));
            }
            return -1;
        }

        public static int GetPttDeviceEnetAdapterInfo()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.GetPttDeviceEnetAdapterInfo", "Initializing PTT device");
                    object pInfo;
                    int pttDeviceEnetAdapterInfo = ptdCtrl.GetPttDeviceEnetAdapterInfo(out pInfo);
                    if (pInfo is byte[] bytesReceived)
                    {
                        RetrieveEnetAdapterObjectData(bytesReceived);
                    }
                    return pttDeviceEnetAdapterInfo;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.GetPttDeviceEnetAdapterInfo", exception);
            }
            return -1;
        }

        public static int DeInitPttDevice()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    Log.Info("PassThruD.InitPttDeviceRplus", "Deinitializing PTT device");
                    return ptdCtrl.DeInitPttDevice();
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.DeInitPttDevice()", exception);
            }
            return -1;
        }

        public static int GetClamp15Voltage()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    return ptdCtrl.GetClamp15Voltage();
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.GetClamp15Voltage()", exception);
            }
            return -1;
        }

        public static int GetClamp30Voltage()
        {
            try
            {
                if (ptdCtrl != null)
                {
                    return ptdCtrl.GetClamp30Voltage();
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.GetClamp30Voltage()", exception);
            }
            return -1;
        }

        public static string GetPwfState(IEcuKom ecuKom)
        {
            if (ecuKom == null)
            {
                return null;
            }
            IEcuJob ecuJob = ecuKom.ApiJob("OPPS", "STATUS_CAN_KL_15", string.Empty, string.Empty);
            string text = string.Empty;
            if (ecuJob.IsOkay())
            {
                string stringResult = ecuJob.getStringResult("STAT_PWF");
                if (VehicleCommunication.DebugLevel > 0)
                {
                    Log.Info("PassThruD.GetPwfState()", "The current Pwf-State is {0}.", stringResult);
                }
                switch (stringResult)
                {
                    case "Reserviert:0x00":
                        text = "0";
                        break;
                    case "Parken_BN_niO":
                        text = "1";
                        break;
                    case "Parken_BN_iO;":
                        text = "2";
                        break;
                    case "Standfunktionen_Kunde_nicht_im_FZG":
                        text = "3";
                        break;
                    case "Wohnen":
                        text = "5";
                        break;
                    case "Pruefen_Analyse_Diagnose":
                        text = "7";
                        break;
                    case "Fahrbereitschaft_herstellen":
                        text = "8";
                        break;
                    case "Fahren":
                        text = "10";
                        break;
                    case "Fahrbereitschaft_beenden":
                        text = "12";
                        break;
                    case "Reserviert_0x0D":
                        text = "13";
                        break;
                    case "Reseviert_0xoE":
                        text = "14";
                        break;
                    case "Signal_unbefuellt":
                        text = "15";
                        break;
                }
                if (text.Length == 0)
                {
                    return null;
                }
                return text;
            }
            return null;
        }

        public static string GetDeviceName()
        {
            try
            {
                return ConfigSettings.IniReadValue(ConfigSettings.getPathString("BMW.Rheingold.VehicleCommunication.PassThruDIniPath", "%PROGRAMDATA%\\BMW AG\\PassThruD\\PassThruD.ini"), "PassThru", "PttDevice");
            }
            catch (Exception exception)
            {
                Log.WarningException("PassThruD.GetDeviceName()", exception);
            }
            return null;
        }

        private static void RetrieveEnetAdapterObjectData(byte[] bytesReceived)
        {
            EnetAdapterMapper.Map(bytesReceived);
        }
    }
}
