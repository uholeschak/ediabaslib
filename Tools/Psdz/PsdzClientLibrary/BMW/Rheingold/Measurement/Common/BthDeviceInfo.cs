using BMW.Rheingold.CoreFramework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BMW.Rheingold.Measurement.Common
{
    public class BthDeviceInfo
    {
        public bool Authenticated { get; set; }

        public bool Connected { get; set; }

        public string DeviceAddress { get; set; }

        public string DeviceName { get; set; }

        public string PairingStatus { get; set; }

        public string SSPin { get; set; }

        public string ErrorReason { get; set; }

        public BthDeviceInfo(string deviceName, string deviceAdress)
        {
            DeviceName = deviceName;
            DeviceAddress = deviceAdress;
        }

        public BthDeviceInfo(string deviceName, string deviceAdress, string bAuthenticated, string bConnected)
        {
            DeviceName = deviceName;
            DeviceAddress = deviceAdress;
            Authenticated = bool.Parse(bAuthenticated);
            Connected = bool.Parse(bConnected);
        }

        public static IEnumerable<BthDeviceInfo> ParseImibR2Devices(string imibR2String)
        {
            List<BthDeviceInfo> list = new List<BthDeviceInfo>();
            string[] array = imibR2String.Split(',');
            if (array.Length % 2 == 0)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (i % 2 != 0)
                    {
                        list.Add(new BthDeviceInfo(array[i].Trim(), array[i - 1].Trim()));
                    }
                }
            }
            return list;
        }

        public static BthDeviceInfo ParseImibR2DeviceInfo(string deviceInfo)
        {
            BthDeviceInfo bthDeviceInfo = new BthDeviceInfo(string.Empty, string.Empty, "false", "false");
            if (!string.IsNullOrEmpty(deviceInfo))
            {
                string[] array = deviceInfo.Split(',');
                if (array.Length > 3)
                {
                    bthDeviceInfo.DeviceAddress = array[0].Trim();
                    bthDeviceInfo.DeviceName = array[1].Trim();
                    int result = -1;
                    if (!int.TryParse(array[2].Trim(), out result))
                    {
                        result = -1;
                        Log.Warning("BthDeviceInfo.ParseImibR2DeviceInfo()", "Couldn't parse authentication.");
                    }
                    bthDeviceInfo.Authenticated = result == 1;
                    int result2 = -1;
                    if (!int.TryParse(array[3].Trim(), out result2))
                    {
                        result2 = -1;
                        Log.Warning("BthDeviceInfo.ParseImibR2DeviceInfo()", "Couldn't parse connection.");
                    }
                    bthDeviceInfo.Connected = result2 == 1;
                    if (array.Length > 5)
                    {
                        bthDeviceInfo.PairingStatus = array[4].Trim();
                        bthDeviceInfo.SSPin = array[5].Trim();
                    }
                }
                else
                {
                    Log.Warning("BthDeviceInfo.ParseImibR2DeviceInfo()", "Parameterconent '{0}' is not a corrent deviceinfo-structur of IMIB R2.", deviceInfo);
                }
            }
            return bthDeviceInfo;
        }

        public static IEnumerable<BthDeviceInfo> ParseImibR1Devices(byte[] rawData)
        {
            List<BthDeviceInfo> list = new List<BthDeviceInfo>();
            string text = Encoding.ASCII.GetString(rawData);
            int num = text.IndexOf("DeviceAddress:String=", StringComparison.Ordinal);
            if (num > 0)
            {
                text = text.Substring(num, text.IndexOf("}", StringComparison.Ordinal) - num);
                string[] array = text.Split(',');
                for (int i = 0; i < array.Length; i++)
                {
                    num = array[i].IndexOf("DeviceAddress:String=", StringComparison.Ordinal);
                    BthDeviceInfo bthDeviceInfo = new BthDeviceInfo(string.Empty, string.Empty, "false", "false");
                    array[i] = array[i].Substring(num);
                    array[i] = array[i].Replace("}", string.Empty);
                    array[i] = array[i].Insert(array[i].Length, "\r");
                    if (0 < (num = array[i].IndexOf("=", StringComparison.Ordinal)))
                    {
                        int num2 = array[i].IndexOf("\r", num, StringComparison.Ordinal);
                        bthDeviceInfo.DeviceAddress = array[i].Substring(num + 2, num2 - 1 - num - 2).Trim();
                    }
                    num = array[i].IndexOf("DeviceName:String=", StringComparison.Ordinal);
                    array[i] = array[i].Substring(num);
                    if (0 < (num = array[i].IndexOf("=", StringComparison.Ordinal)))
                    {
                        int num2 = array[i].IndexOf("\r", num, StringComparison.Ordinal);
                        bthDeviceInfo.DeviceName = array[i].Substring(num + 2, num2 - 1 - num - 2);
                    }
                    num = array[i].IndexOf("Authenticated:Boolean=", StringComparison.Ordinal);
                    array[i] = array[i].Substring(num);
                    if (0 < (num = array[i].IndexOf("=", StringComparison.Ordinal)))
                    {
                        int num2 = array[i].IndexOf("\r", num, StringComparison.Ordinal);
                        bthDeviceInfo.Authenticated = bool.Parse(array[i].Substring(num + 1, num2 - 1 - num));
                    }
                    num = array[i].IndexOf("Connected:Boolean=", StringComparison.Ordinal);
                    array[i] = array[i].Substring(num);
                    if (0 < (num = array[i].IndexOf("=", StringComparison.Ordinal)))
                    {
                        int num2 = array[i].IndexOf("\r", num, StringComparison.Ordinal);
                        bthDeviceInfo.Connected = bool.Parse(array[i].Substring(num + 1, num2 - 1 - num));
                    }
                    list.Add(bthDeviceInfo);
                }
            }
            return list;
        }

        private static bool ParseBooleanValue(string boolValueAsString)
        {
            bool result = false;
            if (!bool.TryParse(boolValueAsString.Trim(), out result))
            {
                Log.Error("BthDeviceInfo.ParseBooleanValue", "The value '{0}' is not a boolean.", boolValueAsString);
            }
            return result;
        }

        public static BthDeviceInfo ParseImibR1Result(string bthDevice)
        {
            BthDeviceInfo bthDeviceInfo = new BthDeviceInfo(string.Empty, string.Empty, "false", "false");
            bool flag = false;
            if (!string.IsNullOrEmpty(bthDevice))
            {
                string[] array = bthDevice.Split(new string[2] { "=", "\r\n" }, StringSplitOptions.None);
                int num = array.Length;
                for (int i = 0; i < num; i++)
                {
                    switch (array[i].Trim())
                    {
                        case "DeviceAddress:String":
                            if (num > i + 1)
                            {
                                bthDeviceInfo.DeviceAddress = array[++i].Replace("\"", string.Empty).Trim();
                                flag = true;
                            }
                            break;
                        case "DeviceName:String":
                            if (num > i + 1)
                            {
                                string text = array[++i].Replace("\"", string.Empty).Trim();
                                bthDeviceInfo.DeviceName = ("null".Equals(text) ? string.Empty : text);
                                flag = true;
                            }
                            break;
                        case "Authenticated:Boolean":
                            if (num > i + 1)
                            {
                                bthDeviceInfo.Authenticated = ParseBooleanValue(array[++i]);
                                flag = true;
                            }
                            break;
                        case "Connected:Boolean":
                            if (num > i + 1)
                            {
                                bthDeviceInfo.Connected = ParseBooleanValue(array[++i]);
                                flag = true;
                            }
                            break;
                    }
                }
            }
            if (!flag)
            {
                Log.Warning("BthDeviceInfo.ParseImibR1Result", "The parametervalue '{0}' has no usable values.");
            }
            return bthDeviceInfo;
        }
    }
}
