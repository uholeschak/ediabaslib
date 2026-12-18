using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.Print;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace BMW.Rheingold.RheingoldSessionController.Core
{
    public class GlobalSettingsObject : IGlobalSettingsObject, INotifyPropertyChanged
    {
        private bool initialized;

        private uint orderDataRetainingDays;

        private string zgwBroadCast;

        private UiBrand brand;

        private EnumOrderTypePreselection breakdownPreSelection;

        private EnumFASTATransferMode fastaTransferMode;

        private NewsPeriod newsPeriod;

        private PrintType printingConfiguration;

        private PrintFormat printingFormat;

        private EnumVCIConnectionType appVCIConnectionType;

        private EnumConfigTypes appLanguage;

        private bool isTraceEnabled;

        private bool isSpringbootDebugEnabled;

        private bool isInputNotificationEnabled;

        private AirJump airJumpConfiguration;

        private ICOMLogTracingMode icomLogTracingModeConfig;

        public bool IsTraceEnabled
        {
            get
            {
                return isTraceEnabled;
            }
            set
            {
                isTraceEnabled = value;
                OnPropertyChanged("IsTraceEnabled");
            }
        }

        public bool IsSpringbootDebugEnabled
        {
            get
            {
                return isSpringbootDebugEnabled;
            }
            set
            {
                isSpringbootDebugEnabled = value;
                OnPropertyChanged("IsSpringbootDebugEnabled");
            }
        }

        public bool IsInputNotificationEnabled
        {
            get
            {
                return isInputNotificationEnabled;
            }
            set
            {
                isInputNotificationEnabled = value;
                OnPropertyChanged("IsInputNotificationEnabled");
            }
        }

        public EnumOrderTypePreselection BreakdownPreSelection
        {
            get
            {
                return breakdownPreSelection;
            }
            set
            {
                breakdownPreSelection = value;
                OnPropertyChanged("BreakdownPreSelection");
            }
        }

        public EnumConfigTypes AppLanguage
        {
            get
            {
                return appLanguage;
            }
            set
            {
                if (appLanguage != value)
                {
                    appLanguage = value;
                    OnPropertyChanged("AppLanguage");
                    this.AppLanguageChanged?.Invoke(this, appLanguage);
                    GC.Collect();
                }
            }
        }

        public EnumVCIConnectionType AppVCIConnectionType
        {
            get
            {
                return appVCIConnectionType;
            }
            set
            {
                appVCIConnectionType = value;
                OnPropertyChanged("AppVCIConnectionType");
            }
        }

        public UiBrand Brand
        {
            get
            {
                return brand;
            }
            set
            {
                brand = value;
                OnPropertyChanged("Brand");
            }
        }

        public EnumFASTATransferMode FASTATransferMode
        {
            get
            {
                return fastaTransferMode;
            }
            set
            {
                fastaTransferMode = value;
                OnPropertyChanged("FASTATransferMode");
            }
        }

        public NewsPeriod NewsPeriod
        {
            get
            {
                return newsPeriod;
            }
            set
            {
                newsPeriod = value;
                OnPropertyChanged("NewsPeriod");
            }
        }

        public uint OrderDataRetainingDays
        {
            get
            {
                return orderDataRetainingDays;
            }
            set
            {
                orderDataRetainingDays = value;
                OnPropertyChanged("OrderDataRetainingDays");
            }
        }

        public string ZGWBroadCast
        {
            get
            {
                return zgwBroadCast;
            }
            set
            {
                zgwBroadCast = value;
                OnPropertyChanged("ZGWBroadCast");
            }
        }

        public PrintType PrintingConfiguration
        {
            get
            {
                return printingConfiguration;
            }
            set
            {
                printingConfiguration = value;
                OnPropertyChanged("PrintingConfiguration");
            }
        }

        public PrintFormat PrintingFormat
        {
            get
            {
                return printingFormat;
            }
            set
            {
                printingFormat = value;
                OnPropertyChanged("PrintingFormat");
            }
        }

        public AirJump AirJumpConfiguration
        {
            get
            {
                return airJumpConfiguration;
            }
            set
            {
                airJumpConfiguration = value;
                OnPropertyChanged("AirJumpConfiguration");
            }
        }

        public ICOMLogTracingMode ICOMLogTracingModeConfig
        {
            get
            {
                return icomLogTracingModeConfig;
            }
            set
            {
                icomLogTracingModeConfig = value;
                OnPropertyChanged("ICOMLogTracingModeConfig");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler<EnumConfigTypes> AppLanguageChanged;

        protected GlobalSettingsObject()
        {
            initialized = false;
        }

        public void CopyTo(IGlobalSettingsObject target)
        {
            foreach (PropertyInfo item in from x in typeof(GlobalSettingsObject).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                                          where x.CanRead && x.CanWrite
                                          select x)
            {
                item.SetValue(target, item.GetValue(this));
            }
        }

        public static GlobalSettingsObject TryLoadFromRegistry()
        {
            try
            {
                GlobalSettingsObject globalSettingsObject = new GlobalSettingsObject();
                EnumFASTATransferMode fASTATransferMode = ConfigSettings.getConfigString("BMW.Rheingold.RheingoldSessionController.FASTATransferMode", "BITSUpload").ParseEnum<EnumFASTATransferMode>();
                globalSettingsObject.Brand = ConfigSettings.SelectedBrand;
                globalSettingsObject.AppLanguage = LanguageEnumConverter.getEnumConfigType(ConfigSettings.InitCulture());
                globalSettingsObject.OrderDataRetainingDays = (uint)ConfigSettings.getConfigint("TesterGUI.OrderDataRetainingDays", 14);
                globalSettingsObject.ZGWBroadCast = ConfigSettings.getConfigString("xVM_ZGW_BROADCAST", "255.255.255.255,169.254.255.255");
                globalSettingsObject.IsTraceEnabled = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.Logging.Level.Trace.Enabled", defaultValue: false);
                globalSettingsObject.IsSpringbootDebugEnabled = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.Springboot.Logging.Level.Debug.Enabled", defaultValue: false);
                globalSettingsObject.isInputNotificationEnabled = ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.ISTAGUI.InputNotification.Enabled", defaultValue: false);
                globalSettingsObject.FASTATransferMode = fASTATransferMode;
                globalSettingsObject.BreakdownPreSelection = ConfigSettings.GetOrderTypePreSelection();
                globalSettingsObject.NewsPeriod = ConfigSettings.EnumParseConfig("TesterGUI.NewsPeriod", NewsPeriod.SIX_MONTH);
                globalSettingsObject.PrintingConfiguration = ConfigSettings.EnumParseConfig("BMW.Rheingold.CoreFramework.PrintingType", PrintType.DEFAULT);
                globalSettingsObject.AppVCIConnectionType = ConfigSettings.EnumParseConfig("TesterGUI.xVM_VCI_DefaultInterfaceType", EnumVCIConnectionType.ivm);
                globalSettingsObject.PrintingFormat = ConfigSettings.GetPrintingFormat();
                globalSettingsObject.AirJumpConfiguration = (ConfigSettings.GetFeatureEnabledStatus("JumpAirInAwp").IsActive ? ConfigSettings.EnumParseConfig("BMW.Rheingold.AIR.Jump.Select", AirJump.AirClient) : AirJump.AirClient);
                globalSettingsObject.ICOMLogTracingModeConfig = (ConfigSettings.GetFeatureEnabledStatus("ShowIcomTracingOption").IsActive ? ConfigSettings.EnumParseConfig("BMW.Rheingold.ICOM.Log.Tracing.Mode", ICOMLogTracingMode.Buffer) : ICOMLogTracingMode.Disabled);
                return globalSettingsObject;
            }
            catch (Exception exception)
            {
                Log.ErrorException("GlobalSettingsObject.LoadFromRegistry()", exception);
                return null;
            }
        }

        public static void TrySaveToRegistry(IGlobalSettingsObject settings)
        {
            try
            {
                ConfigSettings.CurrentUICulture = settings.AppLanguage.ToString().Replace("_", "-");
                ConfigSettings.putConfigString("TesterGUI.SelectedBrand", settings.Brand.ToString());
                ConfigSettings.putConfigString("TesterGUI.Language", settings.AppLanguage.ToString().Replace("_", "-"));
                ConfigSettings.putConfigString("TesterGUI.OrderDataRetainingDays", settings.OrderDataRetainingDays.ToString(CultureInfo.InvariantCulture));
                ConfigSettings.putConfigString("xVM_ZGW_BROADCAST", settings.ZGWBroadCast);
                ConfigSettings.putConfigString("BMW.Rheingold.Logging.Level.Trace.Enabled", settings.IsTraceEnabled.ToString());
                ConfigSettings.putConfigString("BMW.Rheingold.Springboot.Logging.Level.Debug.Enabled", settings.IsSpringbootDebugEnabled.ToString());
                ConfigSettings.putConfigString("BMW.Rheingold.ISTAGUI.InputNotification.Enabled", settings.IsInputNotificationEnabled.ToString());
                ConfigSettings.putConfigString("BMW.Rheingold.BreakdownSelection", settings.BreakdownPreSelection.ToString());
                ConfigSettings.putConfigString("TesterGUI.NewsPeriod", settings.NewsPeriod.ToString());
                ConfigSettings.putConfigString("BMW.Rheingold.CoreFramework.PrintingType", settings.PrintingConfiguration.ToString());
                ConfigSettings.putConfigString("BMW.Rheingold.Print.Formats", settings.PrintingFormat.ToString());
                ConfigSettings.putConfigString("TesterGUI.xVM_VCI_DefaultInterfaceType", settings.AppVCIConnectionType.ToString());
                if (ConfigSettings.GetFeatureEnabledStatus("JumpAirInAwp").IsActive)
                {
                    ConfigSettings.putConfigString("BMW.Rheingold.AIR.Jump.Select", settings.AirJumpConfiguration.ToString());
                }
                if (ConfigSettings.GetFeatureEnabledStatus("ShowIcomTracingOption").IsActive)
                {
                    ConfigSettings.putConfigString("BMW.Rheingold.ICOM.Log.Tracing.Mode", settings.ICOMLogTracingModeConfig.ToString());
                }
            }
            catch (Exception exception)
            {
                Log.ErrorException("GlobalSettingsObject.SaveToRegistry()", exception);
            }
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (PropertyInfo item in from x in typeof(GlobalSettingsObject).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                                          where x.CanRead
                                          select x)
            {
                stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}: \"{1}\"", item.Name, item.GetValue(this)));
            }
            initialized = true;
            return stringBuilder.ToString();
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (initialized)
            {
                Log.Info("GlobalSettingsObject.OnPropertyChanged()", "Found GlobalSettings: {0}", ToString());
            }
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
