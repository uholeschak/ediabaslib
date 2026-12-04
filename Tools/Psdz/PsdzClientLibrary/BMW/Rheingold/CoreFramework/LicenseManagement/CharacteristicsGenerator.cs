using System;
using System.Management;
using System.Security.Cryptography;

namespace BMW.Rheingold.CoreFramework.LicenseManagement
{
    internal class CharacteristicsGenerator
    {
        internal byte[] GetComputerCharacteristics()
        {
            Log.Info(string.Empty, "ComputerName: {0}", Environment.MachineName);
            Log.Info(string.Empty, "User: {0}\\{1}", Environment.UserDomainName, Environment.UserName);
            return GetCommonCharacteristics();
        }

        internal byte[] GetCommonCharacteristics()
        {
            string text = string.Empty;
            string text2 = string.Empty;
            string text3 = string.Empty;
            string text4 = string.Empty;
            try
            {
                using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS"))
                {
                    foreach (ManagementBaseObject item in managementObjectSearcher.Get())
                    {
                        text = item["SerialNumber"].ToString();
                        text2 = item["SMBIOSBIOSVersion"].ToString();
                    }
                }
            }
            catch
            {
                Log.Warning(string.Empty, "ISTA Activation has some problems");
                text = string.Empty;
                text2 = string.Empty;
            }
            try
            {
                using (ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject item2 in managementObjectSearcher2.Get())
                    {
                        text3 = item2["SerialNumber"].ToString();
                        text4 = ManagementDateTimeConverter.ToDateTime(item2["InstallDate"].ToString()).ToUniversalTime().ToString("R");
                    }
                }
            }
            catch
            {
                Log.Warning(string.Empty, "ISTA Activation has some problems");
            }
            try
            {
                string asciiText = text + text2 + text3 + text4;
                int len = 0;
                byte[] buffer = FormatConverter.Ascii2ByteArray(asciiText, out len);
                byte[] array = SHA1.Create().ComputeHash(buffer);
                Log.Info(string.Empty, "{0}", Convert.ToBase64String(array));
                return array;
            }
            catch
            {
                Log.Warning(string.Empty, "ISTA Activation has some problems");
            }
            return null;
        }
    }
}
