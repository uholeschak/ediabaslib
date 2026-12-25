using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Android.Content;

using Android.Views;
using Android.Widget;
using BmwFileReader;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Shared helpers for the "Pro" user interface (home dashboard, service functions, module scan).
    /// </summary>
    public static class ProCommon
    {
        public const string ExtraAppDataDir = "pro_app_data_dir";
        public const string ExtraEcuDir = "pro_ecu_dir";
        public const string ExtraBmwDir = "pro_bmw_dir";
        public const string ExtraConfigFile = "pro_config_file";
        public const string ExtraSimulationDir = "pro_simulation_dir";
        public const string ExtraInterface = "pro_interface";
        public const string ExtraDeviceName = "pro_device_name";
        public const string ExtraDeviceAddress = "pro_device_address";
        public const string ExtraEnetIp = "pro_enet_ip";
        public const string ExtraElmWifiIp = "pro_elmwifi_ip";
        public const string ExtraDeepObdWifiIp = "pro_deepobdwifi_ip";
        public const string ExtraFunctionId = "pro_function_id";
        public const string ExtraIstaTitle = "pro_ista_title";
        public const string ExtraIstaEcuName = "pro_ista_ecu_name";
        public const string ExtraIstaSgbd = "pro_ista_sgbd";
        public const string ExtraIstaGroupSgbd = "pro_ista_group_sgbd";
        public const string ExtraIstaJobs = "pro_ista_jobs";

        public const string ReportsSubDir = "Reports";

        public class CommSettings
        {
            public string AppDataDir { get; set; }
            public string EcuDir { get; set; }
            public string BmwDir { get; set; }
            public string ConfigFile { get; set; }
            public string SimulationDir { get; set; }
            public ActivityCommon.InterfaceType Interface { get; set; }
            public string DeviceName { get; set; }
            public string DeviceAddress { get; set; }
            public string EnetIp { get; set; }
            public string ElmWifiIp { get; set; }
            public string DeepObdWifiIp { get; set; }

            public void PutExtras(Intent intent)
            {
                intent.PutExtra(ExtraAppDataDir, AppDataDir);
                intent.PutExtra(ExtraEcuDir, EcuDir);
                intent.PutExtra(ExtraBmwDir, BmwDir);
                intent.PutExtra(ExtraConfigFile, ConfigFile);
                intent.PutExtra(ExtraSimulationDir, SimulationDir);
                intent.PutExtra(ExtraInterface, (int)Interface);
                intent.PutExtra(ExtraDeviceName, DeviceName);
                intent.PutExtra(ExtraDeviceAddress, DeviceAddress);
                intent.PutExtra(ExtraEnetIp, EnetIp);
                intent.PutExtra(ExtraElmWifiIp, ElmWifiIp);
                intent.PutExtra(ExtraDeepObdWifiIp, DeepObdWifiIp);
            }

            public static CommSettings FromIntent(Intent intent)
            {
                return new CommSettings
                {
                    AppDataDir = intent.GetStringExtra(ExtraAppDataDir),
                    EcuDir = intent.GetStringExtra(ExtraEcuDir),
                    BmwDir = intent.GetStringExtra(ExtraBmwDir),
                    ConfigFile = intent.GetStringExtra(ExtraConfigFile),
                    SimulationDir = intent.GetStringExtra(ExtraSimulationDir),
                    Interface = (ActivityCommon.InterfaceType)intent.GetIntExtra(ExtraInterface, (int)ActivityCommon.InterfaceType.None),
                    DeviceName = intent.GetStringExtra(ExtraDeviceName),
                    DeviceAddress = intent.GetStringExtra(ExtraDeviceAddress),
                    EnetIp = intent.GetStringExtra(ExtraEnetIp),
                    ElmWifiIp = intent.GetStringExtra(ExtraElmWifiIp),
                    DeepObdWifiIp = intent.GetStringExtra(ExtraDeepObdWifiIp),
                };
            }
        }

        public static string InterfaceDisplayName(ActivityCommon.InterfaceType interfaceType)
        {
            switch (interfaceType)
            {
                case ActivityCommon.InterfaceType.Bluetooth:
                    return "Bluetooth";

                case ActivityCommon.InterfaceType.Enet:
                    return "ENET";

                case ActivityCommon.InterfaceType.ElmWifi:
                    return "ELM Wi-Fi";

                case ActivityCommon.InterfaceType.DeepObdWifi:
                    return "Deep OBD Wi-Fi";

                case ActivityCommon.InterfaceType.Ftdi:
                    return "USB";

                case ActivityCommon.InterfaceType.Simulation:
                    return "Simulation";
            }

            return null;
        }

        public static string ReportsDir(string appDataDir)
        {
            if (string.IsNullOrEmpty(appDataDir))
            {
                return null;
            }

            return System.IO.Path.Combine(appDataDir, ReportsSubDir);
        }

        public static string StripEcuPrefix(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }

            const string prefix = "!ECU#";
            if (name.StartsWith(prefix, StringComparison.Ordinal))
            {
                return name.Substring(prefix.Length);
            }

            return name;
        }

        public static void SetupHeader(Android.App.Activity activity, string title, string subTitle)
        {
            TextView textTitle = activity.FindViewById<TextView>(Resource.Id.proHeaderTitle);
            TextView textSub = activity.FindViewById<TextView>(Resource.Id.proHeaderSub);
            ImageView back = activity.FindViewById<ImageView>(Resource.Id.proBack);
            if (textTitle != null)
            {
                textTitle.Text = title;
            }

            if (textSub != null)
            {
                textSub.Text = subTitle ?? string.Empty;
                textSub.Visibility = string.IsNullOrEmpty(subTitle) ? ViewStates.Gone : ViewStates.Visible;
            }

            if (back != null)
            {
                back.Click += (sender, args) => activity.Finish();
            }
        }

        public static int Dp(Context context, float dp)
        {
            return (int)(dp * context.Resources.DisplayMetrics.Density + 0.5f);
        }

        public static Android.Graphics.Color GetColor(Context context, int resId)
        {
            return new Android.Graphics.Color(AndroidX.Core.Content.ContextCompat.GetColor(context, resId));
        }
    }

    /// <summary>
    /// Vehicle information that the configuration generator stored for the current configuration.
    /// </summary>
    public class VehicleProfile
    {
        public class EcuEntry
        {
            public EcuEntry(string name, string sgbd, string groupSgbd)
            {
                Name = name;
                Sgbd = sgbd;
                GroupSgbd = groupSgbd;
            }

            public string Name { get; }
            public string Sgbd { get; }
            public string GroupSgbd { get; }
        }

        public string ConfigFile { get; private set; }
        public string VehicleFile { get; private set; }
        public string Vin { get; private set; }
        public string Series { get; private set; }
        public string Motor { get; private set; }
        public string TypeKey { get; private set; }
        public string Transmission { get; private set; }
        public string ConstructYear { get; private set; }
        public string Brand { get; private set; }
        public string InterfaceName { get; private set; }
        public List<EcuEntry> EcuList { get; } = new List<EcuEntry>();

        public bool HasEcus => EcuList.Count > 0;

        public string Title
        {
            get
            {
                string brand = "BMW";
                if (!string.IsNullOrEmpty(Brand) && Brand.Contains("MINI", StringComparison.OrdinalIgnoreCase))
                {
                    brand = "MINI";
                }
                else if (!string.IsNullOrEmpty(Brand) && Brand.Contains("ROLLS", StringComparison.OrdinalIgnoreCase))
                {
                    brand = "Rolls-Royce";
                }

                if (string.IsNullOrEmpty(Series))
                {
                    return brand;
                }

                return brand + " " + Series;
            }
        }

        public string SubTitle
        {
            get
            {
                List<string> parts = new List<string>();
                if (!string.IsNullOrEmpty(Motor))
                {
                    parts.Add(Motor);
                }

                if (!string.IsNullOrEmpty(Transmission))
                {
                    parts.Add(Transmission.Equals("AUT", StringComparison.OrdinalIgnoreCase) ? "Automatic" :
                        Transmission.Equals("MECH", StringComparison.OrdinalIgnoreCase) ? "Manual" : Transmission);
                }

                if (!string.IsNullOrEmpty(ConstructYear))
                {
                    parts.Add(ConstructYear);
                }

                return string.Join(" · ", parts);
            }
        }

        public EcuEntry FindByGroup(string groupSgbd)
        {
            if (string.IsNullOrEmpty(groupSgbd))
            {
                return null;
            }

            foreach (EcuEntry ecuEntry in EcuList)
            {
                if (string.IsNullOrEmpty(ecuEntry.GroupSgbd))
                {
                    continue;
                }

                string[] groups = ecuEntry.GroupSgbd.Split('|');
                if (groups.Any(group => string.Compare(group.Trim(), groupSgbd, StringComparison.OrdinalIgnoreCase) == 0))
                {
                    return ecuEntry;
                }
            }

            foreach (EcuEntry ecuEntry in EcuList)
            {
                if (string.Compare(ecuEntry.Sgbd, groupSgbd, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return ecuEntry;
                }
            }

            return null;
        }

        public static VehicleProfile Load(string configFile)
        {
            VehicleProfile profile = new VehicleProfile
            {
                ConfigFile = configFile
            };

            JobReader jobReader = ActivityCommon.JobReader;
            if (jobReader != null && !string.IsNullOrEmpty(configFile) &&
                string.Compare(jobReader.XmlFileName ?? string.Empty, configFile, StringComparison.OrdinalIgnoreCase) == 0)
            {
                profile.Series = jobReader.VehicleSeries;
                profile.Brand = jobReader.BrandName;
                profile.InterfaceName = jobReader.InterfaceName;
            }

            Dictionary<string, string> groupDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!string.IsNullOrEmpty(configFile))
                {
                    string configDir = Path.GetDirectoryName(configFile);
                    if (!string.IsNullOrEmpty(configDir))
                    {
                        string vehicleFile = Path.Combine(configDir, Path.GetFileNameWithoutExtension(configFile) + DetectVehicleBmw.DataFileExtension);
                        profile.VehicleFile = vehicleFile;
                        if (File.Exists(vehicleFile))
                        {
                            XDocument document = XDocument.Load(vehicleFile);
                            XElement root = document.Root;
                            if (root != null)
                            {
                                profile.Vin = root.Element("Vin")?.Value;
                                profile.Series = NonEmpty(root.Element("Series")?.Value, profile.Series);
                                profile.Motor = root.Element("Motor")?.Value;
                                profile.TypeKey = root.Element("TypeKey")?.Value;
                                profile.Transmission = root.Element("TransmissionType")?.Value;
                                profile.ConstructYear = root.Element("ConstructYear")?.Value;
                                profile.Brand = NonEmpty(root.Element("Brand")?.Value, profile.Brand);

                                XElement seriesInfo = root.Element("VehicleSeriesInfo");
                                if (seriesInfo != null)
                                {
                                    foreach (XElement ecuElement in seriesInfo.Elements("EL"))
                                    {
                                        string name = ecuElement.Element("Nm")?.Value;
                                        string group = ecuElement.Element("GS")?.Value;
                                        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(group))
                                        {
                                            groupDict.TryAdd(name.Trim(), group.Trim());
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }

            if (jobReader != null)
            {
                foreach (JobReader.PageInfo pageInfo in jobReader.PageList)
                {
                    if (pageInfo.ErrorsInfo?.EcuList == null)
                    {
                        continue;
                    }

                    foreach (JobReader.EcuInfo ecuInfo in pageInfo.ErrorsInfo.EcuList)
                    {
                        string name = ProCommon.StripEcuPrefix(ecuInfo.Name);
                        if (string.IsNullOrEmpty(ecuInfo.Sgbd) || profile.EcuList.Any(x => string.Compare(x.Sgbd, ecuInfo.Sgbd, StringComparison.OrdinalIgnoreCase) == 0))
                        {
                            continue;
                        }

                        groupDict.TryGetValue(name, out string group);
                        profile.EcuList.Add(new EcuEntry(name, ecuInfo.Sgbd, group));
                    }

                    if (profile.EcuList.Count > 0)
                    {
                        break;
                    }
                }
            }

            return profile;
        }

        private static string NonEmpty(string value, string fallback)
        {
            return string.IsNullOrEmpty(value) ? fallback : value;
        }
    }

    /// <summary>
    /// Small persistent store for values the dashboard shows (last scan, voltage, mileage).
    /// </summary>
    public static class ProStore
    {
        private const string PrefsName = "pro_state";

        private static ISharedPreferences Prefs(Context context)
        {
            return context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        }

        private static string Key(string configFile, string name)
        {
            string id = string.IsNullOrEmpty(configFile) ? "none" : configFile.ToLowerInvariant().GetHashCode().ToString("X08", CultureInfo.InvariantCulture);
            return id + "_" + name;
        }

        public static void SetString(Context context, string configFile, string name, string value)
        {
            ISharedPreferencesEditor editor = Prefs(context).Edit();
            editor?.PutString(Key(configFile, name), value);
            editor?.Apply();
        }

        public static string GetString(Context context, string configFile, string name)
        {
            return Prefs(context).GetString(Key(configFile, name), null);
        }

        public const string KeyScanTime = "scan_time";
        public const string KeyScanModules = "scan_modules";
        public const string KeyScanFaults = "scan_faults";
        public const string KeyScanFaultModules = "scan_fault_modules";
        public const string KeyBattery = "battery";
        public const string KeyMileage = "mileage";
        public const string KeyOilService = "oil_service";
    }
}
