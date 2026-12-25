using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.DocumentFile.Provider;
using BmwDeepObd.Dialogs;
using BmwDeepObd.FilePicker;
using Skydoves.BalloonLib;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace BmwDeepObd
{
    [Android.App.Activity(Label = "@string/settings_title",
        Name = ActivityCommon.AppNameSpace + "." + nameof(GlobalSettingsActivity),
        WindowSoftInputMode = SoftInput.StateAlwaysHidden,
        ConfigurationChanges = ActivityConfigChanges)]
    public class GlobalSettingsActivity : BaseActivity, View.IOnTouchListener
    {
        public class InstanceData
        {
            public string CopyToAppSrcUri { get; set; }
            public string CopyToAppDstPath { get; set; }
            public string CopyFromAppSrcPath { get; set; }
            public string CopyFromAppDstUri { get; set; }
            public bool BootHintShown { get; set; }
        }

        // Intent extra
        public const string ExtraVagDir = "vag_dir";
        public const string ExtraBmwDir = "bmw_dir";
        public const string ExtraAppDataDir = "app_data_dir";
        public const string ExtraCopyFileName = "copy_file_name";
        public const string ExtraDeleteFile = "delete_file";
        public const string ExtraSelection = "selection";
        public const string SelectionStorageLocation = "storage_location";
        public const string SelectionCopyFromApp = "copy_from_app";
        public const string ExtraOpenConfigDir = "open_config_dir";
        public const string ExtraExportFile = "export_file";
        public const string ExtraImportFile = "import_file";
        public const string ExtraSettingsMode = "settings_mode";

        public const string SettingsFileName = "DeepObdSettings.xml";
        public const string ExportsDir = "Exports";

        public const string IbusAppUrl = @"https://download.speedy-pics.de/uploads/android/DeepOBD.zip";
        public const string IbusAppUserCfgUrl = @"https://download.speedy-pics.de/uploads/android/DeepOBD/userconfigs/get.php";
        public const string IbusAppConfiguratorUrl = @"https://www.ibus-app.de/deepobdconfig";
        public const string IbusAppEmail = "info@ibus-app.de";
        public const string IbusAppFolder = "IBUS_APP";
        public const string IbusAppUserCfgFolder = "IBUS_APP_USER";

        public enum DownloadType
        {
            IbusApp,
            IbusAppUserCfg,
        }

        private enum ActivityRequest
        {
            RequestDevelopmentSettings,
            RequestLocaleSettings,
            RequestApplicationSettings,
            RequestNotificationSettings,
            RequestOpenDocumentTreeToApp,
            RequestOpenDocumentTreeFromApp,
            RequestSelDirToApp,
            RequestSelDirFromApp,
            RequestSelDirDelApp,
        }

        public delegate void DownloadSourceSelected(DownloadType? downloadType, string url, string email, string infoFolder, string targetFolder);
        public delegate void DownloadIbusAppUserIdHandler(string id);

        private InstanceData _instanceData = new InstanceData();
        private string _vagDir;
        private string _bmwDir;
        private string _appDataDir;
        private string _copyFileName;
        private bool _deleteFile;
        private string _selection;
        private bool _internalStorageLocation;
        private bool _hasAppConfigUtility;
#pragma warning disable CS0414 // Field is assigned but its value is never used
        private bool _ignoreCheckChange;
#pragma warning restore CS0414 // Field is assigned but its value is never used
        private ActivityCommon _activityCommon;
        private string _exportFileName;

        private RadioButton _radioButtonLocaleDefault;
        private RadioButton _radioButtonLocaleEn;
        private RadioButton _radioButtonLocaleDe;
        private RadioButton _radioButtonLocaleRu;
        private RadioButton _radioButtonThemeDark;
        private RadioButton _radioButtonThemeLight;
        private RadioButton _radioButtonThemeSystem;
        private CheckBox _checkBoxAutoHideTitleBar;
        private CheckBox _checkBoxSuppressTitleBar;
        private CheckBox _checkBoxFullScreenMode;
        private TextView _textViewCaptionMultiWindow;
        private CheckBox _checkBoxSwapMultiWindowOrientation;
        private TextView _textViewCaptionInternet;
        private RadioGroup _radioGroupInternet;
        private RadioButton _radioButtonInternetCellular;
        private RadioButton _radioButtonInternetWifi;
        private RadioButton _radioButtonInternetEthernet;
        private RadioButton _radioButtonAskForBtEnable;
        private RadioButton _radioButtonAlwaysEnableBt;
        private RadioButton _radioButtonNoBtHandling;
        private TextView _textViewCaptionBtDisable;
        private CheckBox _checkBoxDisableBtAtExit;
        private RadioButton _radioButtonCommLockNone;
        private RadioButton _radioButtonCommLockCpu;
        private RadioButton _radioButtonCommLockDim;
        private RadioButton _radioButtonCommLockBright;
        private RadioButton _radioButtonLogLockNone;
        private RadioButton _radioButtonLogLockCpu;
        private RadioButton _radioButtonLogLockDim;
        private RadioButton _radioButtonLogLockBright;
        private CheckBox _checkBoxStoreDataLogSettings;
        private RadioButton _radioButtonStartOffline;
        private RadioButton _radioButtonStartConnect;
        private RadioButton _radioButtonStartConnectClose;
        private RadioButton _radioButtonStartBoot;
        private Button _buttonManageSysConfig;
        private CheckBox _checkBoxDoubleClickForAppExit;
        private CheckBox _checkBoxSendDataBroadcast;
        private RadioButton _radioButtonUpdateOff;
        private RadioButton _radioButtonUpdate1Day;
        private RadioButton _radioButtonUpdate1Week;
        private TextView _textViewCaptionCpuUsage;
        private CheckBox _checkBoxCheckCpuUsage;
        private CheckBox _checkBoxCheckEcuFiles;
        private CheckBox _checkBoxShowBatteryVoltageWarning;
        private CheckBox _checkBoxOldVagMode;
        private CheckBox _checkBoxUseBmwDatabase;
        private CheckBox _checkBoxShowOnlyRelevantErrors;
        private CheckBox _checkBoxScanAllEcus;
        private LinearLayout _layoutFileManage;
        private Button _buttonStorageCopyTreeToApp;
        private Button _buttonStorageCopyTreeFromApp;
        private Button _buttonStorageDelTreeFromApp;
        private Button _buttonDownloadConfigFiles;
        private Button _buttonStorageLocation;
        private TextView _textViewCaptionNotifications;
        private Button _buttonManageNotifications;
        private CheckBox _checkBoxCollectDebugInfo;
        private CheckBox _checkBoxUncompressedTrace;
        private CheckBox _checkBoxHciSnoopLog;
        private Button _buttonHciSnoopLog;
        private Button _buttonDefaultSettings;
        private Button _buttonExportSettings;
        private Button _buttonImportSettings;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            SetTheme();
            base.OnCreate(savedInstanceState);
            _allowFullScreenMode = false;

            _instanceData.CopyToAppSrcUri = ActivityCommon.CopyToAppSrc;
            _instanceData.CopyToAppDstPath = ActivityCommon.CopyToAppDst;
            _instanceData.CopyFromAppSrcPath = ActivityCommon.CopyFromAppSrc;
            _instanceData.CopyFromAppDstUri = ActivityCommon.CopyFromAppDst;
            if (savedInstanceState != null)
            {
                _instanceData = GetInstanceState(savedInstanceState, _instanceData) as InstanceData;
            }

            SupportActionBar.SetHomeButtonEnabled(true);
            SupportActionBar.SetDisplayShowHomeEnabled(true);
            SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            SetContentView(Resource.Layout.global_settings);
            if (FindViewById<ViewGroup>(Android.Resource.Id.Content)?.GetChildAt(0) is ScrollView settingsScroll &&
                settingsScroll.GetChildAt(0) is LinearLayout settingsRoot)
            {
                Pro.ProStyler.ApplyCardSections(this, settingsRoot);
            }

            SetResult(Android.App.Result.Canceled);
            _vagDir = Intent.GetStringExtra(ExtraVagDir);
            _bmwDir = Intent.GetStringExtra(ExtraBmwDir);
            _appDataDir = Intent.GetStringExtra(ExtraAppDataDir);
            _copyFileName = Intent.GetStringExtra(ExtraCopyFileName);
            _deleteFile = Intent.GetBooleanExtra(ExtraDeleteFile, false);
            _selection = Intent.GetStringExtra(ExtraSelection);

            _activityCommon = new ActivityCommon(this);
            _internalStorageLocation = _activityCommon.IsAppStorageLocationInternal();
            _hasAppConfigUtility = _activityCommon.IsAppInstalled(ActivityCommon.FreeflaxAutosetAppName);

            bool allowExport = false;
            bool allowImport = false;
            try
            {
                if (!string.IsNullOrEmpty(_appDataDir))
                {
                    _exportFileName = Path.Combine(_appDataDir, ExportsDir, SettingsFileName);
                    allowExport = true;
                    allowImport = true;
                }
            }
            catch (Exception)
            {
                // ignored
            }

            _radioButtonLocaleDefault = FindViewById<RadioButton>(Resource.Id.radioButtonLocaleDefault);
            _radioButtonLocaleEn = FindViewById<RadioButton>(Resource.Id.radioButtonLocaleEn);
            _radioButtonLocaleDe = FindViewById<RadioButton>(Resource.Id.radioButtonLocaleDe);
            _radioButtonLocaleRu = FindViewById<RadioButton>(Resource.Id.radioButtonLocaleRu);

            _radioButtonThemeDark = FindViewById<RadioButton>(Resource.Id.radioButtonThemeDark);
            _radioButtonThemeLight = FindViewById<RadioButton>(Resource.Id.radioButtonThemeLight);
            _radioButtonThemeSystem = FindViewById<RadioButton>(Resource.Id.radioButtonThemeSystem);

            _checkBoxAutoHideTitleBar = FindViewById<CheckBox>(Resource.Id.checkBoxAutoHideTitleBar);
            _checkBoxSuppressTitleBar = FindViewById<CheckBox>(Resource.Id.checkBoxSuppressTitleBar);
            _checkBoxFullScreenMode = FindViewById<CheckBox>(Resource.Id.checkBoxFullScreenMode);

            ViewStates viewStateMultiWindow = Build.VERSION.SdkInt >= BuildVersionCodes.N ? ViewStates.Visible : ViewStates.Gone;
            _textViewCaptionMultiWindow = FindViewById<TextView>(Resource.Id.textViewCaptionMultiWindow);
            _checkBoxSwapMultiWindowOrientation = FindViewById<CheckBox>(Resource.Id.checkBoxSwapMultiWindowOrientation);
            _textViewCaptionMultiWindow.Visibility = viewStateMultiWindow;
            _checkBoxSwapMultiWindowOrientation.Visibility = viewStateMultiWindow;

            ViewStates viewStateInternet = Build.VERSION.SdkInt >= BuildVersionCodes.Lollipop ? ViewStates.Visible : ViewStates.Gone;
            _textViewCaptionInternet = FindViewById<TextView>(Resource.Id.textViewCaptionInternet);
            _radioGroupInternet = FindViewById<RadioGroup>(Resource.Id.radioGroupInternet);
            _textViewCaptionInternet.Visibility = viewStateInternet;
            _radioGroupInternet.Visibility = viewStateInternet;

            _radioButtonInternetCellular = FindViewById<RadioButton>(Resource.Id.radioButtonInternetCellular);
            _radioButtonInternetWifi = FindViewById<RadioButton>(Resource.Id.radioButtonInternetWifi);
            _radioButtonInternetEthernet = FindViewById<RadioButton>(Resource.Id.radioButtonInternetEthernet);

            _radioButtonAskForBtEnable = FindViewById<RadioButton>(Resource.Id.radioButtonAskForBtEnable);
            _radioButtonAlwaysEnableBt = FindViewById<RadioButton>(Resource.Id.radioButtonAlwaysEnableBt);
            _radioButtonNoBtHandling = FindViewById<RadioButton>(Resource.Id.radioButtonNoBtHandling);

            ViewStates viewStateDisableBt = Build.VERSION.SdkInt < BuildVersionCodes.Tiramisu ? ViewStates.Visible : ViewStates.Gone;
            _textViewCaptionBtDisable = FindViewById<TextView>(Resource.Id.textViewCaptionBtDisable);
            _checkBoxDisableBtAtExit = FindViewById<CheckBox>(Resource.Id.checkBoxDisableBtAtExit);
            _textViewCaptionBtDisable.Visibility = viewStateDisableBt;
            _checkBoxDisableBtAtExit.Visibility = viewStateDisableBt;

            _radioButtonCommLockNone = FindViewById<RadioButton>(Resource.Id.radioButtonCommLockNone);
            _radioButtonCommLockCpu = FindViewById<RadioButton>(Resource.Id.radioButtonCommLockCpu);
            _radioButtonCommLockDim = FindViewById<RadioButton>(Resource.Id.radioButtonCommLockDim);
            _radioButtonCommLockBright = FindViewById<RadioButton>(Resource.Id.radioButtonCommLockBright);

            _radioButtonLogLockNone = FindViewById<RadioButton>(Resource.Id.radioButtonLogLockNone);
            _radioButtonLogLockCpu = FindViewById<RadioButton>(Resource.Id.radioButtonLogLockCpu);
            _radioButtonLogLockDim = FindViewById<RadioButton>(Resource.Id.radioButtonLogLockDim);
            _radioButtonLogLockBright = FindViewById<RadioButton>(Resource.Id.radioButtonLogLockBright);

            _checkBoxStoreDataLogSettings = FindViewById<CheckBox>(Resource.Id.checkBoxStoreDataLogSettings);

            _radioButtonStartOffline = FindViewById<RadioButton>(Resource.Id.radioButtonStartOffline);
            _radioButtonStartOffline.SetOnTouchListener(this);

            _radioButtonStartConnect = FindViewById<RadioButton>(Resource.Id.radioButtonStartConnect);
            _radioButtonStartConnect.SetOnTouchListener(this);

            _radioButtonStartConnectClose = FindViewById<RadioButton>(Resource.Id.radioButtonStartConnectClose);
            _radioButtonStartConnectClose.SetOnTouchListener(this);

            _radioButtonStartBoot = FindViewById<RadioButton>(Resource.Id.radioButtonStartBoot);
            _radioButtonStartBoot.Enabled = _internalStorageLocation;
            _radioButtonStartBoot.SetOnTouchListener(this);

            _buttonManageSysConfig = FindViewById<Button>(Resource.Id.buttonManageSysConfig);
            _buttonManageSysConfig.Visibility = _hasAppConfigUtility || _activityCommon.MtcBtService ? ViewStates.Visible : ViewStates.Gone;
            _buttonManageSysConfig.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                if (_hasAppConfigUtility)
                {
                    if (!_activityCommon.StartApp(ActivityCommon.FreeflaxAutosetAppName))
                    {
                        _activityCommon.ShowAlert(GetString(Resource.String.settings_start_app_failed), Resource.String.alert_title_error);
                    }
                    return;
                }

                bool hasAutomationApp = _activityCommon.IsAppInstalled(ActivityCommon.AutomationAppName);
                bool hasMacrodroidApp = _activityCommon.IsAppInstalled(ActivityCommon.MacrodroidAppName);
                bool installApp = !hasAutomationApp && !hasMacrodroidApp;

                if (hasAutomationApp || installApp)
                {
                    if (!_activityCommon.StartApp(ActivityCommon.AutomationAppName, installApp))
                    {
                        _activityCommon.ShowAlert(GetString(Resource.String.settings_start_app_failed), Resource.String.alert_title_error);
                    }
                    return;
                }

                if (!_activityCommon.StartApp(ActivityCommon.MacrodroidAppName))
                {
                    _activityCommon.ShowAlert(GetString(Resource.String.settings_start_app_failed), Resource.String.alert_title_error);
                }
            };

            _checkBoxDoubleClickForAppExit = FindViewById<CheckBox>(Resource.Id.checkBoxDoubleClickForAppExit);
            _checkBoxSendDataBroadcast = FindViewById<CheckBox>(Resource.Id.checkBoxSendDataBroadcast);

            _radioButtonUpdateOff = FindViewById<RadioButton>(Resource.Id.radioButtonUpdateOff);
            _radioButtonUpdate1Day = FindViewById<RadioButton>(Resource.Id.radioButtonUpdate1Day);
            _radioButtonUpdate1Week = FindViewById<RadioButton>(Resource.Id.radioButtonUpdate1Week);

            _textViewCaptionCpuUsage = FindViewById<TextView>(Resource.Id.textViewCaptionCpuUsage);
            _checkBoxCheckCpuUsage = FindViewById<CheckBox>(Resource.Id.checkBoxCheckCpuUsage);
            ViewStates viewStateCpuUsage = SystemUtils.IsCpuStatisticsSupported() ? ViewStates.Visible : ViewStates.Gone;
            _textViewCaptionCpuUsage.Visibility = viewStateCpuUsage;
            _checkBoxCheckCpuUsage.Visibility = viewStateCpuUsage;

            _checkBoxCheckEcuFiles = FindViewById<CheckBox>(Resource.Id.checkBoxCheckEcuFiles);
            _checkBoxShowBatteryVoltageWarning = FindViewById<CheckBox>(Resource.Id.checkBoxShowBatteryVoltageWarning);
            _checkBoxOldVagMode = FindViewById<CheckBox>(Resource.Id.checkBoxOldVagMode);
            _checkBoxOldVagMode.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                if (_ignoreCheckChange)
                {
                    return;
                }

                if (_checkBoxOldVagMode.Checked)
                {
                    Balloon.Builder balloonBuilder = UiUtils.GetBalloonBuilder(this);
                    balloonBuilder.SetText(GetString(Resource.String.settings_old_vag_mode_hint));
                    Balloon balloon = balloonBuilder.Build();
                    balloon.ShowAtCenter(_checkBoxOldVagMode);
                }
            };

            _checkBoxUseBmwDatabase = FindViewById<CheckBox>(Resource.Id.checkBoxUseBmwDatabase);
            _checkBoxUseBmwDatabase.Click += (sender, args) =>
            {
                UpdateDisplay();
            };

            _checkBoxShowOnlyRelevantErrors = FindViewById<CheckBox>(Resource.Id.checkBoxShowOnlyRelevantErrors);

            _checkBoxScanAllEcus = FindViewById<CheckBox>(Resource.Id.checkBoxScanAllEcus);

            _layoutFileManage = FindViewById<LinearLayout>(Resource.Id.layoutFileManage);
            _layoutFileManage.Visibility = DocumentUtils.IsDocumentTreeSupported() ? ViewStates.Visible : ViewStates.Gone;

            _buttonStorageCopyTreeToApp = FindViewById<Button>(Resource.Id.buttonStorageCopyTreeToApp);
            _buttonStorageCopyTreeToApp.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                SelectCopyDocumentTree(false);
            };

            _buttonStorageCopyTreeFromApp = FindViewById<Button>(Resource.Id.buttonStorageCopyTreeFromApp);
            _buttonStorageCopyTreeFromApp.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                SelectCopyAppDir(true);
            };

            _buttonStorageDelTreeFromApp = FindViewById<Button>(Resource.Id.buttonStorageDelTreeFromApp);
            _buttonStorageDelTreeFromApp.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                SelectDeleteAppDir();
            };

            _buttonDownloadConfigFiles = FindViewById<Button>(Resource.Id.buttonDownloadConfigFiles);
            _buttonDownloadConfigFiles.Visibility = string.IsNullOrEmpty(_appDataDir) ? ViewStates.Gone : ViewStates.Visible;
            _buttonDownloadConfigFiles.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                DownloadConfigFiles();
            };

            _buttonStorageLocation = FindViewById<Button>(Resource.Id.buttonStorageLocation);
            _buttonStorageLocation.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                SelectMedia();
            };

            ViewStates viewStateNotifications = Build.VERSION.SdkInt >= BuildVersionCodes.O ? ViewStates.Visible : ViewStates.Gone;
            _textViewCaptionNotifications = FindViewById<TextView>(Resource.Id.textViewCaptionNotifications);
            _buttonManageNotifications = FindViewById<Button>(Resource.Id.buttonManageNotifications);
            _buttonManageNotifications.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                _activityCommon.ShowNotificationSettings((int) ActivityRequest.RequestNotificationSettings);
            };
            _textViewCaptionNotifications.Visibility = viewStateNotifications;
            _buttonManageNotifications.Visibility = viewStateNotifications;

            _checkBoxCollectDebugInfo = FindViewById<CheckBox>(Resource.Id.checkBoxCollectDebugInfo);
            _checkBoxUncompressedTrace = FindViewById<CheckBox>(Resource.Id.checkBoxUncompressedTrace);

            ViewStates viewStateSnoopLog = _activityCommon.GetConfigHciSnoopLog(out bool _) ? ViewStates.Visible : ViewStates.Gone;
            _checkBoxHciSnoopLog = FindViewById<CheckBox>(Resource.Id.checkBoxHciSnoopLog);
            _checkBoxHciSnoopLog.Visibility = viewStateSnoopLog;
            _checkBoxHciSnoopLog.Enabled = false;

            _buttonHciSnoopLog = FindViewById<Button>(Resource.Id.buttonHciSnoopLog);
            _buttonHciSnoopLog.Visibility = viewStateSnoopLog;
            _buttonHciSnoopLog.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                ShowDevelopmentSettings();
            };

            _buttonDefaultSettings = FindViewById<Button>(Resource.Id.buttonDefaultSettings);
            _buttonDefaultSettings.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                DefaultSettings();
            };

            _buttonExportSettings = FindViewById<Button>(Resource.Id.buttonExportSettings);
            _buttonExportSettings.Enabled = allowExport;
            _buttonExportSettings.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                new AlertDialog.Builder(this)
                    .SetPositiveButton(Resource.String.button_yes, (o, eventArgs) =>
                    {
                        ExportSettings(ActivityCommon.SettingsMode.Private);
                    })
                    .SetNegativeButton(Resource.String.button_no, (o, eventArgs) =>
                    {
                        ExportSettings(ActivityCommon.SettingsMode.Public);
                    })
                    .SetNeutralButton(Resource.String.button_abort, (o, eventArgs) => { })
                    .SetCancelable(true)
                    .SetMessage(Resource.String.settings_export_private)
                    .SetTitle(Resource.String.alert_title_info)
                    .Show();
            };

            _buttonImportSettings = FindViewById<Button>(Resource.Id.buttonImportSettings);
            _buttonImportSettings.Enabled = allowImport;
            _buttonImportSettings.Click += (sender, args) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                if (!File.Exists(_exportFileName))
                {
                    string message = GetString(Resource.String.settings_import_no_file) + "\r\n" + _exportFileName;
                    _activityCommon.ShowAlert(message, Resource.String.alert_title_error);
                    return;
                }

                ImportSettings();
            };

            ReadSettings();
            CheckSelection(_selection);
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            StoreInstanceState(outState, _instanceData);
            base.OnSaveInstanceState(outState);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _activityCommon?.Dispose();
            _activityCommon = null;
        }

        public override void OnBackPressedEvent()
        {
            StoreSettings();
            base.OnBackPressedEvent();
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            switch (item.ItemId)
            {
                case Android.Resource.Id.Home:
                    StoreSettings();
                    Finish();
                    return true;
            }
            return base.OnOptionsItemSelected(item);
        }

        public override bool IsFinishAllowed()
        {
            if (_activityCommon == null)
            {
                return false;
            }

            if (_activityCommon.IsCopyDocumentJobRunning())
            {
                return false;
            }

            if (_activityCommon.IsDeleteDocumentJobRunning())
            {
                return false;
            }

            return true;
        }

        public bool OnTouch(View v, MotionEvent e)
        {
            if (_activityCommon == null)
            {
                return false;
            }

            switch (e.Action)
            {
                case MotionEventActions.Down:
                    if (v == _radioButtonStartOffline || v == _radioButtonStartConnect ||
                        v == _radioButtonStartConnectClose || v == _radioButtonStartBoot)
                    {
                        string message = null;
                        if (!_radioButtonStartBoot.Enabled)
                        {
                            message = GetString(Resource.String.settings_internal_location_boot_hint);
                        }
                        else
                        {
                            if (v == _radioButtonStartBoot && (_hasAppConfigUtility || _activityCommon.MtcBtService))
                            {
                                message = GetString(Resource.String.settings_mtc_boot_hint_title) + "\r\n";
                                if (_hasAppConfigUtility)
                                {
                                    message += GetString(Resource.String.settings_mtc_boot_hint_app_manger);
                                }
                                else
                                {
                                    message += GetString(Resource.String.settings_mtc_boot_hint_start);
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(message))
                        {
                            if (!_instanceData.BootHintShown)
                            {
                                Balloon.Builder balloonBuilder = UiUtils.GetBalloonBuilder(this);
                                balloonBuilder.SetText(message);
                                Balloon balloon = balloonBuilder.Build();
                                balloon.ShowAtCenter(_radioButtonStartBoot);

                                _instanceData.BootHintShown = true;
                            }
                        }
                    }
                    break;
            }
            return false;
        }

        protected override void OnActivityResult(int requestCode, Android.App.Result resultCode, Intent data)
        {
            switch ((ActivityRequest) requestCode)
            {
                case ActivityRequest.RequestDevelopmentSettings:
                    UpdateDisplay();
                    break;

                case ActivityRequest.RequestLocaleSettings:
                    UpdateDisplay();
                    break;

                case ActivityRequest.RequestApplicationSettings:
                    UpdateDisplay();
                    break;

                case ActivityRequest.RequestNotificationSettings:
                    UpdateDisplay();
                    break;

                case ActivityRequest.RequestOpenDocumentTreeToApp:
                    if (data != null && resultCode == Android.App.Result.Ok)
                    {
                        Android.Net.Uri treeUri = data.Data;
                        if (treeUri != null)
                        {
                            _instanceData.CopyToAppSrcUri = treeUri.ToString();
                            if (!string.IsNullOrEmpty(_instanceData.CopyToAppSrcUri))
                            {
                                SelectCopyAppDir(false);
                            }
                        }
                    }
                    break;

                case ActivityRequest.RequestOpenDocumentTreeFromApp:
                    if (data != null && resultCode == Android.App.Result.Ok)
                    {
                        Android.Net.Uri treeUri = data.Data;
                        if (treeUri != null)
                        {
                            _instanceData.CopyFromAppDstUri = treeUri.ToString();
                            if (!string.IsNullOrEmpty(_instanceData.CopyFromAppSrcPath) && !string.IsNullOrEmpty(_instanceData.CopyFromAppDstUri))
                            {
                                try
                                {
                                    DocumentFile srcDir = DocumentFile.FromFile(new Java.IO.File(_instanceData.CopyFromAppSrcPath));
                                    DocumentFile dstDir = DocumentFile.FromTreeUri(this, Android.Net.Uri.Parse(_instanceData.CopyFromAppDstUri));
                                    if (_activityCommon.RequestCopyDocumentsThread(srcDir, dstDir, (result, aborted) =>
                                        {
                                            if (HasSelection())
                                            {
                                                if (result && !aborted && _deleteFile)
                                                {
                                                    try
                                                    {
                                                        File.Delete(_copyFileName);
                                                    }
                                                    catch (Exception)
                                                    {
                                                        // ignored
                                                    }
                                                }

                                                StoreSettings();
                                                Finish();
                                            }
                                        }))
                                    {
                                        if (HasSelection())
                                        {
                                            break;
                                        }

                                        ActivityCommon.CopyFromAppSrc = _instanceData.CopyFromAppSrcPath;
                                        ActivityCommon.CopyFromAppDst = _instanceData.CopyFromAppDstUri;
                                    }
                                }
                                catch (Exception)
                                {
                                    // ignored
                                }
                            }
                        }
                    }

                    if (HasSelection())
                    {
                        StoreSettings();
                        Finish();
                    }
                    break;

                case ActivityRequest.RequestSelDirToApp:
                    if (data?.Extras != null && resultCode == Android.App.Result.Ok)
                    {
                        _instanceData.CopyToAppDstPath = data.Extras.GetString(FilePickerActivity.ExtraFileName);
                        if (!string.IsNullOrEmpty(_instanceData.CopyToAppSrcUri) && !string.IsNullOrEmpty(_instanceData.CopyToAppDstPath))
                        {
                            try
                            {
                                DocumentFile srcDir = DocumentFile.FromTreeUri(this, Android.Net.Uri.Parse(_instanceData.CopyToAppSrcUri));
                                DocumentFile dstDir = DocumentFile.FromFile(new Java.IO.File(_instanceData.CopyToAppDstPath));
                                if (_activityCommon.RequestCopyDocumentsThread(srcDir, dstDir, (result, aborted) => { }))
                                {
                                    ActivityCommon.CopyToAppDst = _instanceData.CopyToAppDstPath;
                                    ActivityCommon.CopyFromAppDst = _instanceData.CopyFromAppDstUri;
                                }
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }
                    break;

                case ActivityRequest.RequestSelDirFromApp:
                    if (data?.Extras != null && resultCode == Android.App.Result.Ok)
                    {
                        _instanceData.CopyFromAppSrcPath = data.Extras.GetString(FilePickerActivity.ExtraFileName);
                        if (!string.IsNullOrEmpty(_instanceData.CopyFromAppSrcPath))
                        {
                            SelectCopyDocumentTree(true);
                        }
                    }
                    break;

                case ActivityRequest.RequestSelDirDelApp:
                    if (data?.Extras != null && resultCode == Android.App.Result.Ok)
                    {
                        string delPath = data.Extras.GetString(FilePickerActivity.ExtraFileName);
                        if (!string.IsNullOrEmpty(delPath))
                        {
                            try
                            {
                                DocumentFile delDir = DocumentFile.FromFile(new Java.IO.File(delPath));
                                _activityCommon.RequestDeleteDocumentsThread(delDir, (result, aborted) => { });
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }
                    break;
            }
        }

        private void ReadSettings()
        {
            try
            {
                _ignoreCheckChange = true;
                string locale = LocaleUtils.GetLocaleSetting(this);
                switch (locale.ToLowerInvariant())
                {
                    case "en":
                        _radioButtonLocaleEn.Checked = true;
                        break;

                    case "de":
                        _radioButtonLocaleDe.Checked = true;
                        break;

                    case "ru":
                        _radioButtonLocaleRu.Checked = true;
                        break;

                    default:
                        _radioButtonLocaleDefault.Checked = true;
                        break;
                }

                switch (ActivityCommon.SelectedTheme ?? ActivityCommon.ThemeDefault)
                {
                    case ActivityCommon.ThemeType.Light:
                        _radioButtonThemeLight.Checked = true;
                        break;

                    case ActivityCommon.ThemeType.System:
                        _radioButtonThemeSystem.Checked = true;
                        break;

                    default:
                        _radioButtonThemeDark.Checked = true;
                        break;
                }

                _checkBoxAutoHideTitleBar.Checked = ActivityCommon.AutoHideTitleBar;
                _checkBoxSuppressTitleBar.Checked = ActivityCommon.SuppressTitleBar;
                _checkBoxFullScreenMode.Checked = ActivityCommon.FullScreenMode;

                _checkBoxSwapMultiWindowOrientation.Checked = ActivityCommon.SwapMultiWindowOrientation;

                switch (ActivityCommon.SelectedInternetConnection)
                {
                    case ActivityCommon.InternetConnectionType.Wifi:
                        _radioButtonInternetWifi.Checked = true;
                        break;

                    case ActivityCommon.InternetConnectionType.Ethernet:
                        _radioButtonInternetEthernet.Checked = true;
                        break;

                    default:
                        _radioButtonInternetCellular.Checked = true;
                        break;
                }

                switch (ActivityCommon.BtEnbaleHandling)
                {
                    case ActivityCommon.BtEnableType.Ask:
                        _radioButtonAskForBtEnable.Checked = true;
                        break;

                    case ActivityCommon.BtEnableType.Always:
                        _radioButtonAlwaysEnableBt.Checked = true;
                        break;

                    default:
                        _radioButtonNoBtHandling.Checked = true;
                        break;
                }

                _checkBoxDisableBtAtExit.Checked = ActivityCommon.BtDisableHandling == ActivityCommon.BtDisableType.DisableIfByApp;

                switch (ActivityCommon.LockTypeCommunication)
                {
                    case ActivityCommon.LockType.None:
                        _radioButtonCommLockNone.Checked = true;
                        break;

                    case ActivityCommon.LockType.Cpu:
                        _radioButtonCommLockCpu.Checked = true;
                        break;

                    case ActivityCommon.LockType.ScreenDim:
                        _radioButtonCommLockDim.Checked = true;
                        break;

                    case ActivityCommon.LockType.ScreenBright:
                        _radioButtonCommLockBright.Checked = true;
                        break;
                }

                switch (ActivityCommon.LockTypeLogging)
                {
                    case ActivityCommon.LockType.None:
                        _radioButtonLogLockNone.Checked = true;
                        break;

                    case ActivityCommon.LockType.Cpu:
                        _radioButtonLogLockCpu.Checked = true;
                        break;

                    case ActivityCommon.LockType.ScreenDim:
                        _radioButtonLogLockDim.Checked = true;
                        break;

                    case ActivityCommon.LockType.ScreenBright:
                        _radioButtonLogLockBright.Checked = true;
                        break;
                }

                _checkBoxStoreDataLogSettings.Checked = ActivityCommon.StoreDataLogSettings;

                switch (ActivityCommon.AutoConnectHandling)
                {
                    case ActivityCommon.AutoConnectType.Offline:
                        _radioButtonStartOffline.Checked = true;
                        break;

                    case ActivityCommon.AutoConnectType.Connect:
                        _radioButtonStartConnect.Checked = true;
                        break;

                    case ActivityCommon.AutoConnectType.ConnectClose:
                        _radioButtonStartConnectClose.Checked = true;
                        break;

                    case ActivityCommon.AutoConnectType.StartBoot:
                        if (!_radioButtonStartBoot.Enabled)
                        {
                            _radioButtonStartOffline.Checked = true;
                            break;
                        }
                        _radioButtonStartBoot.Checked = true;
                        break;
                }

                _checkBoxDoubleClickForAppExit.Checked = ActivityCommon.DoubleClickForAppExit;

                if (ActivityCommon.UpdateCheckDelay == TimeSpan.TicksPerDay * 7)
                {
                    _radioButtonUpdate1Week.Checked = true;
                }
                else if (ActivityCommon.UpdateCheckDelay < 0)
                {
                    _radioButtonUpdateOff.Checked = true;
                }
                else
                {
                    _radioButtonUpdate1Day.Checked = true;
                }

                _checkBoxSendDataBroadcast.Checked = ActivityCommon.SendDataBroadcast;
                _checkBoxCheckCpuUsage.Checked = ActivityCommon.CheckCpuUsage;
                _checkBoxCheckEcuFiles.Checked = ActivityCommon.CheckEcuFiles;
                _checkBoxShowBatteryVoltageWarning.Checked = ActivityCommon.ShowBatteryVoltageWarning;
                _checkBoxOldVagMode.Checked = ActivityCommon.OldVagMode;
                _checkBoxUseBmwDatabase.Checked = ActivityCommon.UseBmwDatabase;
                _checkBoxShowOnlyRelevantErrors.Checked = ActivityCommon.ShowOnlyRelevantErrors;
                _checkBoxScanAllEcus.Checked = ActivityCommon.ScanAllEcus;
                _checkBoxCollectDebugInfo.Checked = ActivityCommon.CollectDebugInfo;
                _checkBoxUncompressedTrace.Checked = !ActivityCommon.CompressTrace;
            }
            finally
            {
                _ignoreCheckChange = false;
            }

            UpdateDisplay();
        }

        private void StoreSettings()
        {
            string locale = LocaleUtils.GetLocaleSetting(this);
            if (_radioButtonLocaleEn.Checked)
            {
                locale = "en";
            }
            else if (_radioButtonLocaleDe.Checked)
            {
                locale = "de";
            }
            else if (_radioButtonLocaleRu.Checked)
            {
                locale = "ru";
            }
            else if (_radioButtonLocaleDefault.Checked)
            {
                locale = string.Empty;
            }

            // update locale settings in system
            if (string.IsNullOrEmpty(locale))
            {
                AppCompatDelegate.ApplicationLocales = AndroidX.Core.OS.LocaleListCompat.EmptyLocaleList;
                ActivityCommon.RecentLocale = string.Empty;
            }
            else
            {
                AppCompatDelegate.ApplicationLocales = AndroidX.Core.OS.LocaleListCompat.ForLanguageTags(locale);
                ActivityCommon.RecentLocale = locale;
            }

            ActivityCommon.ThemeType themeType = ActivityCommon.SelectedTheme ?? ActivityCommon.ThemeDefault;
            if (_radioButtonThemeLight.Checked)
            {
                themeType = ActivityCommon.ThemeType.Light;
            }
            else if (_radioButtonThemeDark.Checked)
            {
                themeType = ActivityCommon.ThemeType.Dark;
            }
            else if (_radioButtonThemeSystem.Checked)
            {
                themeType = ActivityCommon.ThemeType.System;
            }
            ActivityCommon.SelectedTheme = themeType;

            ActivityCommon.AutoHideTitleBar = _checkBoxAutoHideTitleBar.Checked;
            ActivityCommon.SuppressTitleBar = _checkBoxSuppressTitleBar.Checked;
            ActivityCommon.FullScreenMode = _checkBoxFullScreenMode.Checked;

            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
            if (_checkBoxSwapMultiWindowOrientation.Visibility == ViewStates.Visible)
            {
                ActivityCommon.SwapMultiWindowOrientation = _checkBoxSwapMultiWindowOrientation.Checked;
            }
            else
            {
                ActivityCommon.SwapMultiWindowOrientation = false;
            }

            ActivityCommon.InternetConnectionType internetConnectionType = ActivityCommon.SelectedInternetConnection;
            if (_radioGroupInternet.Visibility == ViewStates.Visible)
            {
                if (_radioButtonInternetCellular.Checked)
                {
                    internetConnectionType = ActivityCommon.InternetConnectionType.Cellular;
                }
                else if (_radioButtonInternetWifi.Checked)
                {
                    internetConnectionType = ActivityCommon.InternetConnectionType.Wifi;
                }
                else if (_radioButtonInternetEthernet.Checked)
                {
                    internetConnectionType = ActivityCommon.InternetConnectionType.Ethernet;
                }
            }
            else
            {
                internetConnectionType = ActivityCommon.InternetConnectionType.Cellular;
            }
            ActivityCommon.SelectedInternetConnection = internetConnectionType;

            ActivityCommon.BtEnableType enableType = ActivityCommon.BtEnbaleHandling;
            if (_radioButtonAskForBtEnable.Checked)
            {
                enableType = ActivityCommon.BtEnableType.Ask;
            }
            else if (_radioButtonAlwaysEnableBt.Checked)
            {
                enableType = ActivityCommon.BtEnableType.Always;
            }
            else if (_radioButtonNoBtHandling.Checked)
            {
                enableType = ActivityCommon.BtEnableType.Nothing;
            }
            ActivityCommon.BtEnbaleHandling = enableType;

            if (_checkBoxDisableBtAtExit.Visibility == ViewStates.Visible)
            {
                ActivityCommon.BtDisableHandling = _checkBoxDisableBtAtExit.Checked ? ActivityCommon.BtDisableType.DisableIfByApp : ActivityCommon.BtDisableType.Nothing;
            }
            else
            {
                ActivityCommon.BtDisableHandling = ActivityCommon.BtDisableType.Nothing;
            }

            ActivityCommon.LockType lockType = ActivityCommon.LockTypeCommunication;
            if (_radioButtonCommLockNone.Checked)
            {
                lockType = ActivityCommon.LockType.None;
            }
            else if(_radioButtonCommLockCpu.Checked)
            {
                lockType = ActivityCommon.LockType.Cpu;
            }
            else if (_radioButtonCommLockDim.Checked)
            {
                lockType = ActivityCommon.LockType.ScreenDim;
            }
            else if (_radioButtonCommLockBright.Checked)
            {
                lockType = ActivityCommon.LockType.ScreenBright;
            }
            ActivityCommon.LockTypeCommunication = lockType;

            lockType = ActivityCommon.LockTypeLogging;
            if (_radioButtonLogLockNone.Checked)
            {
                lockType = ActivityCommon.LockType.None;
            }
            else if (_radioButtonLogLockCpu.Checked)
            {
                lockType = ActivityCommon.LockType.Cpu;
            }
            else if (_radioButtonLogLockDim.Checked)
            {
                lockType = ActivityCommon.LockType.ScreenDim;
            }
            else if (_radioButtonLogLockBright.Checked)
            {
                lockType = ActivityCommon.LockType.ScreenBright;
            }
            ActivityCommon.LockTypeLogging = lockType;

            ActivityCommon.StoreDataLogSettings = _checkBoxStoreDataLogSettings.Checked;

            ActivityCommon.AutoConnectType autoConnectType = ActivityCommon.AutoConnectType.Offline;
            if (_radioButtonStartOffline.Checked)
            {
                autoConnectType = ActivityCommon.AutoConnectType.Offline;
            }
            else if (_radioButtonStartConnect.Checked)
            {
                autoConnectType = ActivityCommon.AutoConnectType.Connect;
            }
            else if (_radioButtonStartConnectClose.Checked)
            {
                autoConnectType = ActivityCommon.AutoConnectType.ConnectClose;
            }
            else if (_radioButtonStartBoot.Checked)
            {
                autoConnectType = ActivityCommon.AutoConnectType.StartBoot;
            }
            ActivityCommon.AutoConnectHandling = autoConnectType;

            ActivityCommon.DoubleClickForAppExit = _checkBoxDoubleClickForAppExit.Checked;

            long updateCheckDelay = ActivityCommon.UpdateCheckDelayDefault;
            if (_radioButtonUpdateOff.Checked)
            {
                updateCheckDelay = -1;
            }
            else if (_radioButtonUpdate1Day.Checked)
            {
                updateCheckDelay = TimeSpan.TicksPerDay;
            }
            else if (_radioButtonUpdate1Week.Checked)
            {
                updateCheckDelay = TimeSpan.TicksPerDay * 7;
            }
            ActivityCommon.UpdateCheckDelay = updateCheckDelay;

            ActivityCommon.SendDataBroadcast = _checkBoxSendDataBroadcast.Checked;
            ActivityCommon.CheckCpuUsage = _checkBoxCheckCpuUsage.Checked;
            ActivityCommon.CheckEcuFiles = _checkBoxCheckEcuFiles.Checked;
            ActivityCommon.ShowBatteryVoltageWarning = _checkBoxShowBatteryVoltageWarning.Checked;
            ActivityCommon.OldVagMode = _checkBoxOldVagMode.Checked;
            ActivityCommon.UseBmwDatabase = _checkBoxUseBmwDatabase.Checked;
            ActivityCommon.ShowOnlyRelevantErrors = _checkBoxShowOnlyRelevantErrors.Checked;
            ActivityCommon.ScanAllEcus = _checkBoxScanAllEcus.Checked;
            ActivityCommon.CollectDebugInfo = _checkBoxCollectDebugInfo.Checked;
            ActivityCommon.CompressTrace = !_checkBoxUncompressedTrace.Checked;
        }

        private void UpdateDisplay()
        {
            if (_activityCommon == null)
            {
                return;
            }

            string displayName = GetString(Resource.String.default_media);
            if (!string.IsNullOrEmpty(ActivityCommon.CustomStorageMedia))
            {
                string shortName = PathUtils.GetTruncatedPathName(ActivityCommon.CustomStorageMedia);
                if (!string.IsNullOrEmpty(shortName))
                {
                    displayName = shortName;
                }
            }
            _buttonStorageLocation.Text = displayName;

            bool snoopLogEnabled = false;
            if (_activityCommon.GetConfigHciSnoopLog(out bool enabledConfig))
            {
                snoopLogEnabled = enabledConfig;
            }
            if (ActivityCommon.ReadHciSnoopLogSettings(out bool enabledSettings, out string logFileName))
            {
                if (!enabledSettings)
                {
                    snoopLogEnabled = false;
                }
            }
            _checkBoxHciSnoopLog.Checked = snoopLogEnabled;
            _checkBoxHciSnoopLog.Text = string.Format(GetString(Resource.String.settings_hci_snoop_log), logFileName ?? "-");

            _checkBoxShowOnlyRelevantErrors.Visibility = _checkBoxUseBmwDatabase.Checked ? ViewStates.Visible : ViewStates.Gone;
        }

        private void DownloadConfigFiles()
        {
            SelectDownloadSourceDialog((downloadType, url, email, infoFolder, targetFolder) =>
            {
                if (downloadType != null && !string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(targetFolder))
                {
                    if (downloadType == DownloadType.IbusAppUserCfg)
                    {
                        string defaultUserId = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(2)).ToString("yyyyMMdd-", CultureInfo.InvariantCulture);
                        SelectIbusAppUserId(id =>
                        {
                            if (!string.IsNullOrEmpty(id))
                            {
                                DownloadConfigFiles(downloadType, url, email, infoFolder, targetFolder, id);
                            }
                        }, defaultUserId);
                    }
                    else
                    {
                        DownloadConfigFiles(downloadType, url, email, infoFolder, targetFolder);
                    }
                }
            });
        }

        public void SelectIbusAppUserId(DownloadIbusAppUserIdHandler handler, string defaultUserId = null)
        {
            NumberInputDialog numberInputDialog = new NumberInputDialog(this);
            numberInputDialog.InfoHtml = HttpUtils.FormatHtmlLinkText(GetString(Resource.String.settings_enter_ibus_app_user_id), IbusAppConfiguratorUrl);
            numberInputDialog.LinkClickHandler = url => IntentUtils.OpenWebUrl(this, url);
            numberInputDialog.InfoVisible = true;

            numberInputDialog.Message1 = GetString(Resource.String.settings_ibus_app_user_id);
            numberInputDialog.Digits1 = "0123456789-";
            numberInputDialog.Number1 = defaultUserId ?? string.Empty;
            numberInputDialog.Visible1 = true;

            numberInputDialog.SetPositiveButton(Resource.String.button_ok, (s, arg) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }

                string userId = numberInputDialog.Number1.Trim();
                if (ValidateUserId(userId))
                {
                    handler(userId);
                }
                else
                {
                    new AlertDialog.Builder(this)
                        .SetPositiveButton(Resource.String.button_yes, (sender, args) =>
                        {
                            SelectIbusAppUserId(handler, userId);
                        })
                        .SetNegativeButton(Resource.String.button_no, (sender, args) =>
                        {
                        })
                        .SetCancelable(true)
                        .SetMessage(Resource.String.settings_ibus_app_user_id_invalid)
                        .SetTitle(Resource.String.alert_title_error)
                        .Show();
                }
            });
            numberInputDialog.SetNeutralButton(Resource.String.button_abort, (s, arg) =>
            {
            });
            numberInputDialog.Show();
        }

        public bool ValidateUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            return Regex.IsMatch(userId, @"^[0-9]+-[0-9]+-[0-9]+\z", RegexOptions.CultureInvariant);
        }

        public void SelectDownloadSourceDialog(DownloadSourceSelected handler)
        {
            if (_activityCommon == null)
            {
                return;
            }

            AlertDialog.Builder builder = new AlertDialog.Builder(this);
            builder.SetTitle(Resource.String.settings_select_download_source);
            ListView listView = new ListView(this);
            bool handlerCalled = false;

            List<(DownloadType Type, string Name, string Url, string Email, string InfoFolder, string TargetFolder)> downloadList =
            [
                (DownloadType.IbusApp, GetString(Resource.String.settings_download_ibus_app), IbusAppUrl, IbusAppEmail,
                    Path.Combine(ActivityCommon.ConfigBaseSubDir, IbusAppFolder),
                    Path.Combine(_appDataDir, ActivityCommon.ConfigBaseSubDir, IbusAppFolder)),
                (DownloadType.IbusAppUserCfg, GetString(Resource.String.settings_download_ibus_app_user_cfg), IbusAppUserCfgUrl, IbusAppEmail,
                    Path.Combine(ActivityCommon.ConfigBaseSubDir, IbusAppUserCfgFolder),
                    Path.Combine(_appDataDir, ActivityCommon.ConfigBaseSubDir, IbusAppUserCfgFolder)),
            ];

            ArrayAdapter<string> adapter = new ArrayAdapter<string>(this,
                Android.Resource.Layout.SimpleListItemSingleChoice, downloadList.Select(item => item.Name).ToArray());
            listView.Adapter = adapter;
            listView.ChoiceMode = ChoiceMode.Single;
            listView.SetItemChecked(0, true);
            builder.SetView(listView);
            builder.SetPositiveButton(Resource.String.button_ok, (sender, args) =>
            {
                var downloadItem = downloadList[listView.CheckedItemPosition];
                handlerCalled = true;
                handler(downloadItem.Type, downloadItem.Url, downloadItem.Email, downloadItem.InfoFolder, downloadItem.TargetFolder);
            });
            builder.SetNegativeButton(Resource.String.button_abort, (sender, args) =>
            {
                handlerCalled = true;
                handler(null, null, null, null, null);
            });

            AlertDialog alertDialog = builder.Create();
            if (alertDialog != null)
            {
                alertDialog.ShowEvent += (sender, args) =>
                {
                    if (_activityCommon == null)
                    {
                        return;
                    }

                    UiUtils.ShowAlertDialogBalloon(this, alertDialog, Resource.String.config_match_vehicle, 20000);
                };

                alertDialog.DismissEvent += (sender, args) =>
                {
                    if (_activityCommon == null)
                    {
                        return;
                    }

                    if (!handlerCalled)
                    {
                        handler(null, null, null, null, null);
                    }
                };

                alertDialog.Show();
            }
        }

        private void DownloadConfigFiles(DownloadType? downloadType, string url, string email, string infoFolder, string targetFolder, string userId = null)
        {
            if (_activityCommon == null)
            {
                return;
            }

            if (downloadType == null)
            {
                return;
            }

            string downloadUrl = url;
            if (!string.IsNullOrEmpty(userId))
            {
                downloadUrl += "?id=" + Uri.EscapeDataString(userId);
            }

            bool deleteRootDirectory = downloadType != DownloadType.IbusAppUserCfg;
            if (!_activityCommon.DownloadConfigThread(downloadUrl, email, infoFolder, targetFolder, deleteRootDirectory,
                    (result, retry, aborted, zipRootFolder) =>
                    {
                        if (_activityCommon == null)
                        {
                            return;
                        }

                        if (aborted)
                        {
                            return;
                        }

                        if (result)
                        {
                            string displayFolder = infoFolder;
                            if (zipRootFolder != null)
                            {
                                // Show the last two directory levels, e.g. IBUS_APP_USER/<zip folder>
                                displayFolder = Path.Combine(Path.GetFileName(Path.GetDirectoryName(zipRootFolder)) ?? string.Empty, Path.GetFileName(zipRootFolder));
                            }

                            string message = string.Format(GetString(Resource.String.settings_extract_config_success), displayFolder, email);
                            AlertDialog alertDialog = new AlertDialog.Builder(this)
                                .SetMessage(message)
                                .SetTitle(Resource.String.alert_title_info)
                                .SetPositiveButton(Resource.String.button_yes, (o, eventArgs) =>
                                {
                                    Intent intent = new Intent();
                                    intent.PutExtra(ExtraOpenConfigDir, zipRootFolder ?? targetFolder);
                                    SetResult(Android.App.Result.Ok, intent);
                                    StoreSettings();
                                    Finish();
                                })
                                .SetNegativeButton(Resource.String.button_no, (o, eventArgs) =>
                                {
                                })
                                .SetCancelable(true)
                                .Show();
                        }
                        else
                        {
                            if (retry)
                            {
                                if (downloadType == DownloadType.IbusAppUserCfg)
                                {
                                    SelectIbusAppUserId(id =>
                                    {
                                        if (!string.IsNullOrEmpty(id))
                                        {
                                            DownloadConfigFiles(downloadType, url, email, infoFolder, targetFolder, id);
                                        }
                                    }, userId);
                                }
                                else
                                {
                                    DownloadConfigFiles(downloadType, url, email, infoFolder, targetFolder, userId);
                                }
                            }
                        }
                    }))
            {
                return;
            }
        }

        private void SelectMedia()
        {
            // ReSharper disable once UseNullPropagation
            if (_activityCommon == null)
            {
                return;
            }
            _activityCommon.SelectMedia((s, a) =>
            {
                if (_activityCommon == null)
                {
                    return;
                }
                UpdateDisplay();
            });
        }

        private void CheckSelection(string selection)
        {
            if (selection == null)
            {
                return;
            }
            switch (selection)
            {
                case SelectionStorageLocation:
                    SelectMedia();
                    break;

                case SelectionCopyFromApp:
                    _instanceData.CopyFromAppSrcPath = _copyFileName;
                    if (!SelectCopyDocumentTree(true))
                    {
                        StoreSettings();
                        Finish();
                    }
                    break;
            }
        }

        private bool HasSelection()
        {
            return !string.IsNullOrEmpty(_selection);
        }

        // ReSharper disable once UnusedMethodReturnValue.Local
        private bool ShowDevelopmentSettings()
        {
            try
            {
                Intent intent = new Intent(Android.Provider.Settings.ActionApplicationDevelopmentSettings);
                StartActivityForResult(intent, (int)ActivityRequest.RequestDevelopmentSettings);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ReSharper disable once UnusedMethodReturnValue.Local
        private bool ShowLocaleSettings()
        {
            try
            {
                Intent intent = new Intent(Android.Provider.Settings.ActionLocaleSettings);
                StartActivityForResult(intent, (int)ActivityRequest.RequestLocaleSettings);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416: Validate platform compatibility")]
        private bool SelectCopyDocumentTree(bool fromApp)
        {
            if (!DocumentUtils.IsDocumentTreeSupported())
            {
                return false;
            }

            try
            {
                ActivityRequest request;
                Intent intent = new Intent(Intent.ActionOpenDocumentTree);
                intent.PutExtra(Intent.ExtraTitle, GetString(Resource.String.settings_storage_sel_public_dir));
                if (fromApp)
                {
                    request = ActivityRequest.RequestOpenDocumentTreeFromApp;
                    if (!string.IsNullOrEmpty(_instanceData.CopyFromAppDstUri))
                    {
                        intent.PutExtra(Android.Provider.DocumentsContract.ExtraInitialUri, _instanceData.CopyFromAppDstUri);
                    }
                }
                else
                {
                    request = ActivityRequest.RequestOpenDocumentTreeToApp;
                    if (!string.IsNullOrEmpty(_instanceData.CopyToAppSrcUri))
                    {
                        intent.PutExtra(Android.Provider.DocumentsContract.ExtraInitialUri, _instanceData.CopyToAppSrcUri);
                    }
                }

                StartActivityForResult(intent, (int)request);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void SelectCopyAppDir(bool fromApp)
        {
            ActivityRequest request;
            Intent serverIntent = new Intent(this, typeof(FilePickerActivity));
            string initDir = string.Empty;
            if (fromApp)
            {
                request = ActivityRequest.RequestSelDirFromApp;
                if (!string.IsNullOrEmpty(_instanceData.CopyFromAppSrcPath))
                {
                    initDir = _instanceData.CopyFromAppSrcPath;
                }
            }
            else
            {
                request = ActivityRequest.RequestSelDirToApp;
                if (!string.IsNullOrEmpty(_instanceData.CopyToAppDstPath))
                {
                    initDir = _instanceData.CopyToAppDstPath;
                }
            }

            if (!string.IsNullOrEmpty(initDir))
            {
                try
                {
                    FileAttributes attr = File.GetAttributes(initDir);
                    if (!attr.HasFlag(FileAttributes.Directory))
                    {
                        initDir = Path.GetDirectoryName(initDir);
                    }
                }
                catch (Exception)
                {
                    initDir = string.Empty;
                }
            }

            serverIntent.PutExtra(FilePickerActivity.ExtraTitle, GetString(Resource.String.settings_storage_sel_app_dir));
            serverIntent.PutExtra(FilePickerActivity.ExtraDirSelect, true);
            serverIntent.PutExtra(FilePickerActivity.ExtraShowCurrentDir, true);
            serverIntent.PutExtra(FilePickerActivity.ExtraShowFiles, fromApp);
            serverIntent.PutExtra(FilePickerActivity.ExtraInitDir, initDir);
            StartActivityForResult(serverIntent, (int)request);
        }

        private void SelectDeleteAppDir()
        {
            Intent serverIntent = new Intent(this, typeof(FilePickerActivity));
            string initDir = string.Empty;
            if (!string.IsNullOrEmpty(_instanceData.CopyFromAppSrcPath) && File.Exists(_instanceData.CopyFromAppSrcPath))
            {
                initDir = _instanceData.CopyFromAppSrcPath;
            }

            if (!string.IsNullOrEmpty(initDir))
            {
                try
                {
                    FileAttributes attr = File.GetAttributes(initDir);
                    if (!attr.HasFlag(FileAttributes.Directory))
                    {
                        initDir = Path.GetDirectoryName(initDir);
                    }
                }
                catch (Exception)
                {
                    initDir = string.Empty;
                }
            }

            serverIntent.PutExtra(FilePickerActivity.ExtraTitle, GetString(Resource.String.settings_storage_sel_app_dir));
            serverIntent.PutExtra(FilePickerActivity.ExtraDirSelect, true);
            serverIntent.PutExtra(FilePickerActivity.ExtraShowCurrentDir, true);
            serverIntent.PutExtra(FilePickerActivity.ExtraShowFiles, true);
            serverIntent.PutExtra(FilePickerActivity.ExtraInitDir, initDir);
            StartActivityForResult(serverIntent, (int)ActivityRequest.RequestSelDirDelApp);
        }

        private void DefaultSettings()
        {
            _activityCommon.SetDefaultSettings(true, true);
            ReadSettings();
        }

        private void ExportSettings(ActivityCommon.SettingsMode settingsMode)
        {
            Intent intent = new Intent();
            intent.PutExtra(ExtraExportFile, _exportFileName);
            intent.PutExtra(ExtraSettingsMode, (int)settingsMode);
            SetResult(Android.App.Result.Ok, intent);
            StoreSettings();
            Finish();
        }

        private void ImportSettings()
        {
            Intent intent = new Intent();
            intent.PutExtra(ExtraImportFile, _exportFileName);
            SetResult(Android.App.Result.Ok, intent);
            Finish();
        }
    }
}
