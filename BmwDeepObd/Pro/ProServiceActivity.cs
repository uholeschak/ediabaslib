using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using BmwFileReader;

namespace BmwDeepObd.Pro
{
    [Android.App.Activity(Label = "@string/pro_service_title",
        Name = ActivityCommon.AppNameSpace + "." + nameof(ProServiceActivity),
        WindowSoftInputMode = SoftInput.StateAlwaysHidden,
        ConfigurationChanges = ActivityConfigChanges)]
    public class ProServiceActivity : BaseActivity
    {
        public const string ExtraOpenXmlTool = "pro_open_xml_tool";
        private const int RequestRun = 1;

        private ProCommon.CommSettings _settings;
        private VehicleProfile _profile;
        private List<VehicleStructsBmw.ServiceInfoData> _infoData;
        private readonly Dictionary<string, List<ProServiceCatalog.ResolvedJob>> _resolved = new Dictionary<string, List<ProServiceCatalog.ResolvedJob>>();
        private bool _loaded;
        private List<ProIstaFunctions.IstaFunction> _istaFunctions = new List<ProIstaFunctions.IstaFunction>();
        private readonly HashSet<string> _expandedEcus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Which jobs of the ISTA procedures a control unit really offers, checked once per module and kept while the app runs.
        /// </summary>
        private class EcuCheck
        {
            public bool Running { get; set; }
            public bool Responded { get; set; }
            public string Variant { get; set; }
            public string Error { get; set; }
            public HashSet<string> Missing { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        private static readonly Dictionary<string, EcuCheck> EcuChecks = new Dictionary<string, EcuCheck>(StringComparer.OrdinalIgnoreCase);
        // built-in functions the function screen found not supported by the control unit: key config|function, value variant
        private static readonly Dictionary<string, string> UnsupportedFunctions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Called by the function screen after its check: the list then shows the function as not supported.
        /// </summary>
        public static void SetFunctionSupport(string configFile, string functionId, bool supported, string variant)
        {
            if (string.IsNullOrEmpty(functionId))
            {
                return;
            }

            lock (UnsupportedFunctions)
            {
                string key = (configFile ?? string.Empty) + "|" + functionId;
                if (supported)
                {
                    UnsupportedFunctions.Remove(key);
                }
                else
                {
                    UnsupportedFunctions[key] = variant ?? string.Empty;
                }
            }
        }

        /// <summary>
        /// Variant of the control unit when a built-in function is known not to be supported, otherwise null.
        /// Known from the function screen, or from a module check of the service list that misses all its jobs.
        /// </summary>
        private string UnsupportedVariant(ProServiceCatalog.ServiceFunction function, List<ProServiceCatalog.ResolvedJob> jobs)
        {
            lock (UnsupportedFunctions)
            {
                if (UnsupportedFunctions.TryGetValue((_settings.ConfigFile ?? string.Empty) + "|" + function.Id, out string variant))
                {
                    return variant;
                }
            }

            string checkedVariant = null;
            foreach (IGrouping<VehicleProfile.EcuEntry, ProServiceCatalog.ResolvedJob> ecuJobs in jobs.GroupBy(x => x.Ecu))
            {
                EcuCheck check = GetCheck(ecuJobs.Key);
                if (check == null || !check.Responded || ecuJobs.Any(x => !check.Missing.Contains(x.Job)))
                {
                    return null;
                }

                checkedVariant ??= check.Variant;
            }

            return checkedVariant;
        }
        private ActivityCommon _activityCommon;
        private ProSession _checkSession;
        private int _checksRunning;
        private ProServiceCatalog.Category _category = ProServiceCatalog.Category.All;
        private EditText _search;
        private LinearLayout _chips;
        private LinearLayout _list;

        public override void ShowActionBar(bool show = true)
        {
            // the Pro screens use their own header
            base.ShowActionBar(false);
        }

        protected override void OnResume()
        {
            base.OnResume();
            ShowActionBar(false);
        }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            SetTheme();
            base.OnCreate(savedInstanceState);
            _allowTitleHiding = false;
            ShowActionBar(false);
            SetContentView(Resource.Layout.pro_service);
            SetResult(Android.App.Result.Canceled);

            _settings = ProCommon.CommSettings.FromIntent(Intent);
            _profile = string.IsNullOrEmpty(_settings.ConfigFile) ? null : VehicleProfile.Load(_settings.ConfigFile);
            ProCommon.SetupHeader(this, GetString(Resource.String.pro_service_title), VehicleSubTitle());

            _search = FindViewById<EditText>(Resource.Id.proSearch);
            _chips = FindViewById<LinearLayout>(Resource.Id.proChips);
            _list = FindViewById<LinearLayout>(Resource.Id.proList);
            _search.TextChanged += (sender, args) => BuildList();

            _activityCommon = new ActivityCommon(this);
            BuildChips();
            BuildList();
            LoadDatabase();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            CloseCheckSession(null);
            _activityCommon?.Dispose();
            _activityCommon = null;
        }

        private string CheckKey(VehicleProfile.EcuEntry ecu)
        {
            return (_settings.ConfigFile ?? string.Empty) + "|" + _settings.Interface + "|" + ecu.Sgbd;
        }

        private EcuCheck GetCheck(VehicleProfile.EcuEntry ecu)
        {
            lock (EcuChecks)
            {
                return EcuChecks.TryGetValue(CheckKey(ecu), out EcuCheck check) ? check : null;
            }
        }

        /// <summary>
        /// Opening a module checks it again: the ignition or the vehicle may have changed since the last check.
        /// </summary>
        private void ForgetCheck(VehicleProfile.EcuEntry ecu)
        {
            lock (EcuChecks)
            {
                string key = CheckKey(ecu);
                if (EcuChecks.TryGetValue(key, out EcuCheck check) && !check.Running)
                {
                    EcuChecks.Remove(key);
                }
            }
        }

        private static string JobName(string jobEntry)
        {
            return jobEntry.Split('#')[0].Trim();
        }

        /// <summary>
        /// Reads once which jobs of the module's procedures the control unit offers (one identification of the control unit).
        /// </summary>
        private void StartEcuCheck(VehicleProfile.EcuEntry ecu, List<string> jobs)
        {
            if (_settings.Interface == ActivityCommon.InterfaceType.None || _activityCommon == null || jobs.Count == 0)
            {
                return;
            }

            EcuCheck check;
            lock (EcuChecks)
            {
                string key = CheckKey(ecu);
                if (EcuChecks.TryGetValue(key, out check) && (check.Running || check.Responded))
                {
                    return;
                }

                check = new EcuCheck { Running = true };
                EcuChecks[key] = check;
            }

            _checkSession ??= new ProSession(_activityCommon, _settings);
            ProSession session = _checkSession;
            _checksRunning++;
            Thread thread = new Thread(() =>
            {
                try
                {
                    check.Missing = session.GetMissingJobs(ecu.Sgbd, jobs, out string variant);
                    check.Variant = variant;
                    check.Responded = true;
                }
                catch (Exception ex)
                {
                    check.Error = ProSession.ShortError(ex);
                }

                check.Running = false;
                RunOnUiThread(() =>
                {
                    _checksRunning--;
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    BuildList();
                });
            });
            thread.Start();
        }

        /// <summary>
        /// The service screens open their own connection: the check connection is closed first.
        /// </summary>
        private void CloseCheckSession(Action closed)
        {
            ProSession session = _checkSession;
            _checkSession = null;
            if (session == null)
            {
                closed?.Invoke();
                return;
            }

            session.Abort();
            Thread thread = new Thread(() =>
            {
                session.Dispose();
                if (closed != null)
                {
                    RunOnUiThread(() =>
                    {
                        if (!_activityDestroyed)
                        {
                            closed();
                        }
                    });
                }
            });
            thread.Start();
        }

        private string VehicleSubTitle()
        {
            if (_profile == null || string.IsNullOrEmpty(_settings.ConfigFile))
            {
                return GetString(Resource.String.pro_vehicle_none);
            }

            return _profile.Title;
        }

        private void LoadDatabase()
        {
            string bmwDir = _settings.BmwDir;
            VehicleProfile profile = _profile;
            string language = LocaleUtils.GetCurrentLanguageStatic(false, this);
            Thread thread = new Thread(() =>
            {
                List<VehicleStructsBmw.ServiceInfoData> infoData = null;
                List<ProIstaFunctions.IstaFunction> istaFunctions = new List<ProIstaFunctions.IstaFunction>();
                try
                {
                    infoData = ProServiceCatalog.GetInfoData(bmwDir);
                    istaFunctions = ProIstaFunctions.Load(bmwDir, profile, language);
                }
                catch (Exception)
                {
                    // ignored
                }

                RunOnUiThread(() =>
                {
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    _infoData = infoData;
                    _istaFunctions = istaFunctions;
                    _resolved.Clear();
                    foreach (ProServiceCatalog.ServiceFunction function in ProServiceCatalog.Functions)
                    {
                        _resolved[function.Id] = ProServiceCatalog.ResolveFunction(function, _infoData, _profile);
                    }

                    _loaded = true;
                    BuildList();
                });
            });
            thread.Start();
        }

        private void BuildChips()
        {
            _chips.RemoveAllViews();
            foreach (ProServiceCatalog.Category category in Enum.GetValues(typeof(ProServiceCatalog.Category)))
            {
                TextView chip = new TextView(this)
                {
                    Text = CategoryName(category),
                    TextSize = 13
                };
                bool selected = category == _category;
                chip.SetBackgroundResource(selected ? Resource.Drawable.pro_chip_on_bg : Resource.Drawable.pro_chip_bg);
                chip.SetTextColor(ProCommon.GetColor(this, selected ? Resource.Color.pro_on_accent : Resource.Color.pro_text));
                int padH = ProCommon.Dp(this, 14);
                int padV = ProCommon.Dp(this, 7);
                chip.SetPadding(padH, padV, padH, padV);
                LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent);
                layoutParams.MarginEnd = ProCommon.Dp(this, 8);
                chip.LayoutParameters = layoutParams;
                ProServiceCatalog.Category chipCategory = category;
                chip.Click += (sender, args) =>
                {
                    _category = chipCategory;
                    BuildChips();
                    BuildList();
                };
                _chips.AddView(chip);
            }
        }

        private string CategoryName(ProServiceCatalog.Category category)
        {
            switch (category)
            {
                case ProServiceCatalog.Category.Engine:
                    return GetString(Resource.String.pro_cat_engine);

                case ProServiceCatalog.Category.Brakes:
                    return GetString(Resource.String.pro_cat_brakes);

                case ProServiceCatalog.Category.Battery:
                    return GetString(Resource.String.pro_cat_battery);

                case ProServiceCatalog.Category.Chassis:
                    return GetString(Resource.String.pro_cat_chassis);

                case ProServiceCatalog.Category.Transmission:
                    return GetString(Resource.String.pro_cat_transmission);
            }

            return GetString(Resource.String.pro_cat_all);
        }

        private void BuildList()
        {
            _list.RemoveAllViews();
            string filter = _search.Text?.Trim() ?? string.Empty;

            foreach (ProServiceCatalog.ServiceFunction function in ProServiceCatalog.Functions)
            {
                if (_category != ProServiceCatalog.Category.All && function.Category != _category)
                {
                    continue;
                }

                string title = GetString(function.TitleRes);
                if (filter.Length > 0 && title.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                List<ProServiceCatalog.ResolvedJob> jobs = null;
                if (_loaded)
                {
                    _resolved.TryGetValue(function.Id, out jobs);
                }

                string tag;
                string sub;
                bool available = jobs != null && jobs.Count > 0;
                string unsupportedVariant = null;
                if (!_loaded)
                {
                    tag = "…";
                    sub = GetString(Resource.String.pro_service_loading);
                }
                else if (available && (unsupportedVariant = UnsupportedVariant(function, jobs)) != null)
                {
                    available = false;
                    tag = "—";
                    sub = string.Format(GetString(Resource.String.pro_ista_not_supported), unsupportedVariant);
                }
                else if (available)
                {
                    tag = string.Join(" ", jobs.Select(x => x.Ecu.Name).Distinct().Take(2));
                    sub = GetString(function.SubTitleRes);
                }
                else
                {
                    tag = "—";
                    sub = GetString(UnavailableReason());
                }

                View item = AddItem(function.IconRes, title, sub, tag, available || !_loaded);
                string itemSub = sub;
                bool itemAvailable = available;
                item.Click += (sender, args) =>
                {
                    if (_loaded && !itemAvailable && unsupportedVariant != null)
                    {
                        Toast.MakeText(this, itemSub, ToastLength.Long)?.Show();
                        return;
                    }

                    OpenFunction(function, itemAvailable);
                };
            }

            if (_category == ProServiceCatalog.Category.All)
            {
                BuildIstaList(filter);
            }
        }

        /// <summary>
        /// All ISTA procedures of the vehicle, grouped by control unit. A group opens on tap, a search opens all matching groups.
        /// </summary>
        private void BuildIstaList(string filter)
        {
            if (!_loaded)
            {
                return;
            }

            List<ProIstaFunctions.IstaFunction> functions = _istaFunctions
                .Where(x => filter.Length == 0 ||
                            x.Title.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            (x.Category?.IndexOf(filter, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                            x.Ecu.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            TextView header = new TextView(this, null, 0, Resource.Style.ProLabel)
            {
                Text = string.Format(GetString(Resource.String.pro_ista_section), functions.Count)
            };
            LinearLayout.LayoutParams headerParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            headerParams.TopMargin = ProCommon.Dp(this, 22);
            header.LayoutParameters = headerParams;
            _list.AddView(header);

            if (_istaFunctions.Count > 0)
            {
                TextView hint = new TextView(this, null, 0, Resource.Style.ProMuted)
                {
                    Text = GetString(Resource.String.pro_ista_hint)
                };
                hint.SetPadding(0, ProCommon.Dp(this, 4), 0, 0);
                _list.AddView(hint);
            }

            if (functions.Count == 0)
            {
                TextView empty = new TextView(this, null, 0, Resource.Style.ProMuted)
                {
                    Text = GetString(_istaFunctions.Count == 0 ? UnavailableReason() : Resource.String.pro_ista_no_match)
                };
                empty.SetPadding(0, ProCommon.Dp(this, 8), 0, 0);
                _list.AddView(empty);
                return;
            }

            foreach (IGrouping<VehicleProfile.EcuEntry, ProIstaFunctions.IstaFunction> group in functions.GroupBy(x => x.Ecu))
            {
                VehicleProfile.EcuEntry ecu = group.Key;
                bool expanded = filter.Length > 0 || _expandedEcus.Contains(ecu.Sgbd);
                EcuCheck check = GetCheck(ecu);
                List<ProIstaFunctions.IstaFunction> groupFunctions = group.ToList();
                string groupSub = string.Format(GetString(Resource.String.pro_ista_group_sub), groupFunctions.Count, ecu.Sgbd);
                string groupTag = groupFunctions.Count.ToString();
                if (check != null && check.Running)
                {
                    groupSub = GetString(Resource.String.pro_ista_checking);
                }
                else if (check != null && check.Responded)
                {
                    int supportedCount = groupFunctions.Count(x => IsSupported(x, check));
                    groupSub = string.Format(GetString(Resource.String.pro_ista_group_checked), supportedCount, groupFunctions.Count, check.Variant);
                    groupTag = supportedCount.ToString();
                }
                else if (check != null && check.Error != null)
                {
                    groupSub = string.Format(GetString(Resource.String.pro_ista_check_failed), check.Error);
                }

                View groupItem = AddItem(Resource.Drawable.pro_ic_code, ecu.Name, groupSub, groupTag, true);
                ImageView chevron = (ImageView)((ViewGroup)groupItem).GetChildAt(((ViewGroup)groupItem).ChildCount - 1);
                chevron.Rotation = expanded ? 90 : 0;
                groupItem.Click += (sender, args) =>
                {
                    if (!_expandedEcus.Remove(ecu.Sgbd))
                    {
                        _expandedEcus.Add(ecu.Sgbd);
                        ForgetCheck(ecu);
                        StartEcuCheck(ecu, groupFunctions.SelectMany(x => x.JobList).Select(JobName).ToList());
                    }

                    BuildList();
                };

                if (!expanded)
                {
                    continue;
                }

                bool checkedOk = check != null && check.Responded;
                foreach (ProIstaFunctions.IstaFunction function in groupFunctions
                             .OrderBy(x => checkedOk && !IsSupported(x, check) ? 1 : 0)
                             .ThenBy(x => x.Category ?? string.Empty).ThenBy(x => x.Title))
                {
                    bool readOnly = function.ReadOnly;
                    bool supported = !checkedOk || IsSupported(function, check);
                    string sub = string.IsNullOrEmpty(function.Category) ? ecu.Name : function.Category;
                    if (supported)
                    {
                        sub += " · " + GetString(readOnly ? Resource.String.pro_ista_read_only : Resource.String.pro_ista_writes);
                    }
                    else
                    {
                        sub = string.Format(GetString(Resource.String.pro_ista_not_supported), check.Variant);
                    }

                    View item = AddItem(readOnly ? Resource.Drawable.pro_ic_search : Resource.Drawable.pro_ic_wrench, function.Title, sub,
                        checkedOk ? (supported ? "✓ " + ecu.Name : "—") : ecu.Name, supported);
                    LinearLayout.LayoutParams itemParams = new LinearLayout.LayoutParams((LinearLayout.LayoutParams)item.LayoutParameters)
                    {
                        LeftMargin = ProCommon.Dp(this, 16)
                    };
                    item.LayoutParameters = itemParams;
                    item.Click += (sender, args) =>
                    {
                        if (!supported)
                        {
                            Toast.MakeText(this, string.Format(GetString(Resource.String.pro_comm_missing_jobs), check.Variant,
                                string.Join(", ", function.JobList.Select(JobName).Distinct(StringComparer.OrdinalIgnoreCase))), ToastLength.Long)?.Show();
                            return;
                        }

                        OpenIstaWizard(function);
                    };
                    item.LongClick += (sender, args) => OpenIstaFunction(function);
                }
            }
        }

        /// <summary>
        /// A procedure can run when the control unit offers at least one of its jobs (the wizard runs the offered ones).
        /// </summary>
        private static bool IsSupported(ProIstaFunctions.IstaFunction function, EcuCheck check)
        {
            return function.JobList.Select(JobName).Any(x => !check.Missing.Contains(x));
        }

        private void OpenIstaWizard(ProIstaFunctions.IstaFunction function)
        {
            CloseCheckSession(() => StartIstaWizard(function));
        }

        private void StartIstaWizard(ProIstaFunctions.IstaFunction function)
        {
            Intent intent = new Intent(this, typeof(ProServiceRunActivity));
            _settings.PutExtras(intent);
            intent.PutExtra(ProCommon.ExtraIstaTitle, function.Title);
            intent.PutExtra(ProCommon.ExtraIstaEcuName, function.Ecu.Name);
            intent.PutExtra(ProCommon.ExtraIstaSgbd, function.Sgbd);
            intent.PutExtra(ProCommon.ExtraIstaGroupSgbd, function.Ecu.GroupSgbd);
            intent.PutExtra(ProCommon.ExtraIstaJobs, function.JobList.ToArray());
            StartActivityForResult(intent, RequestRun);
        }

        /// <summary>
        /// Expert access (long press): the raw jobs in the EDIABAS tool.
        /// </summary>
        private void OpenIstaFunction(ProIstaFunctions.IstaFunction function)
        {
            if (_settings.Interface == ActivityCommon.InterfaceType.None)
            {
                Toast.MakeText(this, Resource.String.pro_comm_no_interface, ToastLength.Long)?.Show();
                return;
            }

            new AlertDialog.Builder(this)
                .SetTitle(function.Title)
                .SetMessage(string.Format(GetString(Resource.String.pro_ista_open_question), function.Ecu.Name, function.JobList.Count) + "\n\n" +
                            GetString(Resource.String.xml_tool_service_jobs_warning))
                .SetPositiveButton(Resource.String.button_yes, (sender, args) => CloseCheckSession(() => StartEdiabasTool(function)))
                .SetNegativeButton(Resource.String.button_no, (sender, args) => { })
                .Show();
        }

        private void StartEdiabasTool(ProIstaFunctions.IstaFunction function)
        {
            Intent intent = new Intent(this, typeof(EdiabasToolActivity));
            intent.PutExtra(EdiabasToolActivity.ExtraInitDir, _settings.EcuDir);
            intent.PutExtra(EdiabasToolActivity.ExtraAppDataDir, _settings.AppDataDir);
            if (_settings.Interface == ActivityCommon.InterfaceType.Simulation && !string.IsNullOrEmpty(_settings.SimulationDir))
            {
                intent.PutExtra(EdiabasToolActivity.ExtraSimulationDir, _settings.SimulationDir);
            }

            string configDir = string.IsNullOrEmpty(_settings.ConfigFile) ? null : System.IO.Path.GetDirectoryName(_settings.ConfigFile);
            if (!string.IsNullOrEmpty(configDir))
            {
                intent.PutExtra(EdiabasToolActivity.ExtraConfigDir, configDir);
            }

            intent.PutExtra(EdiabasToolActivity.ExtraSgbdFile, System.IO.Path.Combine(_settings.EcuDir, function.Sgbd));
            intent.PutExtra(EdiabasToolActivity.ExtraJobList, function.JobList.ToArray());
            intent.PutExtra(EdiabasToolActivity.ExtraInterface, (int)_settings.Interface);
            intent.PutExtra(EdiabasToolActivity.ExtraDeviceName, _settings.DeviceName);
            intent.PutExtra(EdiabasToolActivity.ExtraDeviceAddress, _settings.DeviceAddress);
            intent.PutExtra(EdiabasToolActivity.ExtraEnetIp, _settings.EnetIp);
            intent.PutExtra(EdiabasToolActivity.ExtraElmWifiIp, _settings.ElmWifiIp);
            intent.PutExtra(EdiabasToolActivity.ExtraDeepObdWifiIp, _settings.DeepObdWifiIp);
            StartActivity(intent);
        }

        private int UnavailableReason()
        {
            if (string.IsNullOrEmpty(_settings.ConfigFile) || _profile == null || !_profile.HasEcus)
            {
                return Resource.String.pro_unavail_no_vehicle;
            }

            if (_infoData == null)
            {
                return Resource.String.pro_unavail_no_database;
            }

            return Resource.String.pro_unavail_vehicle;
        }

        private View AddItem(int iconRes, string title, string sub, string tag, bool enabled)
        {
            View item = LayoutInflater.Inflate(Resource.Layout.pro_service_item, _list, false);
            item.FindViewById<ImageView>(Resource.Id.proItemIcon).SetImageResource(iconRes);
            item.FindViewById<TextView>(Resource.Id.proItemTitle).Text = title;
            item.FindViewById<TextView>(Resource.Id.proItemSub).Text = sub;
            item.FindViewById<TextView>(Resource.Id.proItemTag).Text = tag;
            item.Alpha = enabled ? 1.0f : 0.5f;
            _list.AddView(item);
            return item;
        }

        private void OpenFunction(ProServiceCatalog.ServiceFunction function, bool available)
        {
            if (!_loaded)
            {
                return;
            }

            if (!available)
            {
                Toast.MakeText(this, UnavailableReason(), ToastLength.Long)?.Show();
                return;
            }

            Intent intent = new Intent(this, typeof(ProServiceRunActivity));
            _settings.PutExtras(intent);
            intent.PutExtra(ProCommon.ExtraFunctionId, function.Id);
            CloseCheckSession(() => StartActivityForResult(intent, RequestRun));
        }

        protected override void OnActivityResult(int requestCode, Android.App.Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);
            if (requestCode == RequestRun && _loaded && !_activityDestroyed)
            {   // the function screen may have found a function not supported
                BuildList();
            }

            if (requestCode == RequestRun && resultCode == Android.App.Result.Ok && data != null &&
                data.GetBooleanExtra(ProServiceRunActivity.ExtraCloseAll, false))
            {
                SetResult(Android.App.Result.Ok, new Intent());
                Finish();
            }
        }
    }
}
