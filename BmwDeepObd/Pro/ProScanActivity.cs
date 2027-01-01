using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using EdiabasLib;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Reads the fault memory of all control units of the configured vehicle.
    /// </summary>
    [Android.App.Activity(Label = "@string/pro_scan_title",
        Name = ActivityCommon.AppNameSpace + "." + nameof(ProScanActivity),
        WindowSoftInputMode = SoftInput.StateAlwaysHidden,
        ConfigurationChanges = ActivityConfigChanges)]
    public class ProScanActivity : BaseActivity
    {
        private enum ModuleState
        {
            Pending,
            Reading,
            Ok,
            Faults,
            NoResponse,
        }

        private class FaultEntry
        {
            public string Code { get; set; }
            public long CodeValue { get; set; }
            public string Text { get; set; }
            public string TextTranslated { get; set; }
            public string Present { get; set; }
            public string PresentTranslated { get; set; }
            public List<FaultDetail> Details { get; } = new List<FaultDetail>();
        }

        private class FaultDetail
        {
            public FaultDetail(string label, string value, bool translateLabel = false, bool translateValue = false)
            {
                Label = label;
                Value = value;
                TranslateLabel = translateLabel;
                TranslateValue = translateValue;
            }

            public string Label { get; set; }
            public string Value { get; set; }
            public bool TranslateLabel { get; }
            public bool TranslateValue { get; }
        }

        private class ModuleEntry
        {
            public ModuleEntry(VehicleProfile.EcuEntry ecu)
            {
                Ecu = ecu;
            }

            public VehicleProfile.EcuEntry Ecu { get; }
            public ModuleState State { get; set; } = ModuleState.Pending;
            public string Message { get; set; }
            // replaced as a whole by the scan thread, the UI only reads the published list
            public List<FaultEntry> Faults { get; set; } = new List<FaultEntry>();
            public bool Expanded { get; set; }
            public bool Selected { get; set; }
        }

        private ProCommon.CommSettings _settings;
        private VehicleProfile _profile;
        private ActivityCommon _activityCommon;
        private ProSession _session;
        private readonly List<ModuleEntry> _modules = new List<ModuleEntry>();
        private List<ModuleEntry> _scanModules = new List<ModuleEntry>();
        private string _clearResult;
        private volatile bool _stopRequested;
        private bool _running;
        private DateTime _scanTime;
        private TextView _textModules;
        private TextView _textFaults;
        private TextView _textOk;
        private TextView _textStatus;
        private ProgressBar _progress;
        private LinearLayout _list;
        private Button _primaryButton;
        private Button _secondaryButton;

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
            SetContentView(Resource.Layout.pro_scan);

            _settings = ProCommon.CommSettings.FromIntent(Intent);
            _profile = string.IsNullOrEmpty(_settings.ConfigFile) ? null : VehicleProfile.Load(_settings.ConfigFile);
            _activityCommon = new ActivityCommon(this);
            _session = new ProSession(_activityCommon, _settings);

            ProCommon.SetupHeader(this, GetString(Resource.String.pro_scan_title), _profile?.Title);
            _textModules = FindViewById<TextView>(Resource.Id.proScanModules);
            _textFaults = FindViewById<TextView>(Resource.Id.proScanFaults);
            _textOk = FindViewById<TextView>(Resource.Id.proScanOk);
            _textStatus = FindViewById<TextView>(Resource.Id.proScanStatus);
            _progress = FindViewById<ProgressBar>(Resource.Id.proScanProgress);
            _list = FindViewById<LinearLayout>(Resource.Id.proScanList);
            _primaryButton = FindViewById<Button>(Resource.Id.proPrimaryButton);
            _secondaryButton = FindViewById<Button>(Resource.Id.proSecondaryButton);
            _primaryButton.Click += (sender, args) => PrimaryClicked();
            _secondaryButton.Click += (sender, args) => SaveReport();

            if (_profile != null)
            {
                foreach (VehicleProfile.EcuEntry ecu in _profile.EcuList)
                {
                    _modules.Add(new ModuleEntry(ecu));
                }
            }

            UpdateDisplay();
            if (_modules.Count > 0 && _session.IsInterfaceSelected)
            {
                StartScan();
            }
            else
            {
                _textStatus.Text = GetString(_modules.Count == 0 ? Resource.String.pro_unavail_no_vehicle : Resource.String.pro_comm_no_interface);
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _stopRequested = true;
            ProSession session = _session;
            _session = null;
            if (session != null)
            {
                session.Abort();
                new Thread(() => session.Dispose()).Start();
            }

            _activityCommon?.Dispose();
            _activityCommon = null;
        }

        public override void OnBackPressedEvent()
        {
            if (_running)
            {
                _stopRequested = true;
                _session?.Abort();
            }

            base.OnBackPressedEvent();
        }

        private int FaultCount => _modules.Sum(x => x.Faults.Count);
        private int FaultModuleCount => _modules.Count(x => x.Faults.Count > 0);
        private int OkCount => _modules.Count(x => x.State == ModuleState.Ok);
        private List<ModuleEntry> SelectedModules => _modules.Where(x => x.Selected && x.Faults.Count > 0).ToList();

        private void PrimaryClicked()
        {
            if (_running)
            {
                _stopRequested = true;
                _session?.Abort();
                _primaryButton.Enabled = false;
                return;
            }

            List<ModuleEntry> selected = SelectedModules;
            if (selected.Count > 0)
            {
                string moduleText = string.Join("\n", selected.Select(x =>
                    x.Ecu.Name + ": " + string.Format(GetString(Resource.String.pro_state_faults), x.Faults.Count)));
                new AlertDialog.Builder(this)
                    .SetTitle(string.Format(GetString(Resource.String.pro_scan_clear_selected), selected.Count))
                    .SetMessage(string.Format(GetString(Resource.String.pro_scan_clear_selected_question), moduleText))
                    .SetPositiveButton(Resource.String.button_yes, (sender, args) => StartScan(selected, true))
                    .SetNegativeButton(Resource.String.button_no, (sender, args) => { })
                    .Show();
                return;
            }

            if (FaultCount > 0)
            {
                new AlertDialog.Builder(this)
                    .SetTitle(Resource.String.pro_scan_clear)
                    .SetMessage(string.Format(GetString(Resource.String.pro_scan_clear_question), FaultCount, FaultModuleCount))
                    .SetPositiveButton(Resource.String.button_yes, (sender, args) => StartScan(_modules.Where(x => x.Faults.Count > 0).ToList()))
                    .SetNegativeButton(Resource.String.button_no, (sender, args) => { })
                    .Show();
                return;
            }

            StartScan();
        }

        /// <summary>
        /// Scans the control units.
        /// </summary>
        /// <param name="clearModules">Modules whose fault memory is cleared before the scan. FS_LOESCHEN always clears all faults of a control unit.</param>
        /// <param name="clearModulesOnly">Scan only the cleared modules again, the results of the other modules are kept.</param>
        private void StartScan(List<ModuleEntry> clearModules = null, bool clearModulesOnly = false)
        {
            if (_running || _session == null)
            {
                return;
            }

            List<ModuleEntry> clearList = clearModules ?? new List<ModuleEntry>();
            _scanModules = clearModulesOnly ? clearList : _modules.ToList();
            _clearResult = null;
            foreach (ModuleEntry module in _scanModules)
            {
                module.Selected = false;
                module.State = ModuleState.Pending;
                module.Message = null;
                module.Faults = new List<FaultEntry>();
            }

            _running = true;
            _stopRequested = false;
            _session.ResetAbort();
            if (!clearModulesOnly)
            {
                _scanTime = DateTime.Now;
            }

            UpdateDisplay();

            ProSession session = _session;
            VehicleProfile profile = _profile;
            List<ModuleEntry> modules = _scanModules;
            Thread thread = new Thread(() =>
            {
                foreach (ModuleEntry module in clearList)
                {
                    if (_stopRequested)
                    {
                        break;
                    }

                    RunOnUiThread(() => _textStatus.Text = string.Format(GetString(Resource.String.pro_scan_clearing), module.Ecu.Name));
                    try
                    {
                        session.RunJob(module.Ecu.Sgbd, "FS_LOESCHEN", string.Empty);
                    }
                    catch (Exception)
                    {
                        // checked by the following scan
                    }
                }

                for (int i = 0; i < modules.Count && !_stopRequested; i++)
                {
                    ModuleEntry module = modules[i];
                    module.State = ModuleState.Reading;
                    RunOnUiThread(UpdateDisplay);

                    ReadModule(session, module);
                    RunOnUiThread(UpdateDisplay);
                }

                string voltage = null;
                string mileage = null;
                string oilService = null;
                if (!_stopRequested && !clearModulesOnly)
                {
                    RunOnUiThread(() => _textStatus.Text = GetString(Resource.String.pro_scan_vehicle_data));
                    ProVehicleData vehicleData = new ProVehicleData(session, profile);
                    vehicleData.ReadAll(modules.Where(x => x.State == ModuleState.NoResponse).Select(x => x.Ecu.Sgbd).ToList());
                    vehicleData.WriteLog(_settings.AppDataDir);
                    voltage = vehicleData.Battery;
                    mileage = vehicleData.Mileage;
                    oilService = vehicleData.OilService;
                }

                RunOnUiThread(() =>
                {
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    _running = false;
                    bool complete = _modules.All(x => x.State != ModuleState.Pending && x.State != ModuleState.Reading);
                    if (complete)
                    {
                        string configFile = _settings.ConfigFile;
                        ProStore.SetString(this, configFile, ProStore.KeyScanTime, _scanTime.Ticks.ToString(CultureInfo.InvariantCulture));
                        ProStore.SetString(this, configFile, ProStore.KeyScanModules, _modules.Count.ToString(CultureInfo.InvariantCulture));
                        ProStore.SetString(this, configFile, ProStore.KeyScanFaults, FaultCount.ToString(CultureInfo.InvariantCulture));
                        ProStore.SetString(this, configFile, ProStore.KeyScanFaultModules, FaultModuleCount.ToString(CultureInfo.InvariantCulture));
                        if (!string.IsNullOrEmpty(voltage))
                        {
                            ProStore.SetString(this, configFile, ProStore.KeyBattery, voltage);
                        }

                        if (!string.IsNullOrEmpty(mileage))
                        {
                            ProStore.SetString(this, configFile, ProStore.KeyMileage, mileage);
                        }

                        if (!string.IsNullOrEmpty(oilService))
                        {
                            ProStore.SetString(this, configFile, ProStore.KeyOilService, oilService);
                        }
                    }

                    foreach (ModuleEntry module in modules)
                    {
                        if (module.State == ModuleState.Pending || module.State == ModuleState.Reading)
                        {
                            module.State = ModuleState.Pending;
                        }
                    }

                    if (clearModulesOnly && !_stopRequested)
                    {
                        _clearResult = GetClearResult(modules);
                    }

                    UpdateDisplay();
                    TranslateFaults(modules);
                });
            });
            thread.Start();
        }

        /// <summary>
        /// Summary after clearing selected modules: which modules are free of faults and which faults are still present.
        /// </summary>
        private string GetClearResult(List<ModuleEntry> modules)
        {
            List<string> lines = new List<string>();
            List<string> cleared = modules.Where(x => x.State == ModuleState.Ok).Select(x => x.Ecu.Name).ToList();
            if (cleared.Count > 0)
            {
                lines.Add(string.Format(GetString(Resource.String.pro_scan_cleared), string.Join(", ", cleared)));
            }

            List<string> present = modules.Where(x => x.State == ModuleState.Faults).Select(x => x.Ecu.Name + " (" + x.Faults.Count.ToString(CultureInfo.InvariantCulture) + ")").ToList();
            if (present.Count > 0)
            {
                lines.Add(string.Format(GetString(Resource.String.pro_scan_still_present), string.Join(", ", present)));
            }

            foreach (ModuleEntry module in modules.Where(x => x.State == ModuleState.NoResponse))
            {
                lines.Add(module.Ecu.Name + ": " + GetString(Resource.String.pro_state_no_response));
            }

            return string.Join("\n", lines);
        }

        private void ReadModule(ProSession session, ModuleEntry module)
        {
            try
            {
                List<Dictionary<string, EdiabasNet.ResultData>> results = session.RunJob(module.Ecu.Sgbd, "FS_LESEN", string.Empty);
                if (!ProSession.IsJobOk(results))
                {
                    module.State = ModuleState.NoResponse;
                    module.Message = ProSession.JobStatus(results);
                    return;
                }

                List<FaultEntry> faults = new List<FaultEntry>();
                foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
                {
                    long? code = ProSession.GetLong(resultDict, "F_ORT_NR");
                    if (code == null)
                    {
                        continue;
                    }

                    FaultEntry fault = new FaultEntry
                    {
                        Code = string.Format(CultureInfo.InvariantCulture, "{0:X04}", code.Value),
                        CodeValue = code.Value,
                        Text = ProSession.GetString(resultDict, "F_ORT_TEXT") ?? string.Empty,
                        Present = ProSession.GetString(resultDict, "F_VORHANDEN_TEXT"),
                    };
                    AddDetails(fault, new List<Dictionary<string, EdiabasNet.ResultData>> { resultDict });
                    faults.Add(fault);
                }

                if (faults.Count > 0 && session.HasJob(module.Ecu.Sgbd, "FS_LESEN_DETAIL"))
                {
                    foreach (FaultEntry fault in faults)
                    {
                        if (_stopRequested)
                        {
                            break;
                        }

                        ReadFaultDetail(session, module, fault);
                    }
                }

                module.Faults = faults;
                module.State = faults.Count > 0 ? ModuleState.Faults : ModuleState.Ok;
            }
            catch (Exception ex)
            {
                module.State = ModuleState.NoResponse;
                module.Message = ProSession.ShortError(ex);
            }
        }

        private void ReadFaultDetail(ProSession session, ModuleEntry module, FaultEntry fault)
        {
            try
            {
                string args = string.Format(CultureInfo.InvariantCulture, "0x{0:X02}", fault.CodeValue);
                List<Dictionary<string, EdiabasNet.ResultData>> results = session.RunJob(module.Ecu.Sgbd, "FS_LESEN_DETAIL", args);
                if (!ProSession.IsJobOk(results))
                {
                    return;
                }

                fault.Details.Clear();
                AddDetails(fault, results);
            }
            catch (Exception)
            {
                // keep the details of FS_LESEN
            }
        }

        /// <summary>
        /// Status, frequency, mileage and environment conditions of a fault, as returned by FS_LESEN / FS_LESEN_DETAIL.
        /// A detail result can hold several occurrences (one result set each).
        /// </summary>
        private void AddDetails(FaultEntry fault, List<Dictionary<string, EdiabasNet.ResultData>> results)
        {
            List<string> kmList = new List<string>();
            bool envAdded = false;
            foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
            {
                string present = ProSession.GetString(resultDict, "F_VORHANDEN_TEXT");
                if (!string.IsNullOrWhiteSpace(present) && string.IsNullOrWhiteSpace(fault.Present))
                {
                    fault.Present = present;
                }

                AddDetailOnce(fault, GetString(Resource.String.pro_fault_type), ProSession.GetString(resultDict, "F_SYMPTOM_TEXT"), true);
                AddDetailOnce(fault, GetString(Resource.String.pro_fault_warning), ProSession.GetString(resultDict, "F_WARNUNG_TEXT"), true);
                AddDetailOnce(fault, GetString(Resource.String.pro_fault_class), ProSession.GetString(resultDict, "F_FEHLERKLASSE_TEXT"), true);

                long? frequency = ProSession.GetLong(resultDict, "F_HFK");
                if (frequency.HasValue)
                {
                    AddDetailOnce(fault, GetString(Resource.String.pro_fault_frequency), frequency.Value.ToString(CultureInfo.InvariantCulture), false);
                }

                long? logCount = ProSession.GetLong(resultDict, "F_LZ");
                if (logCount.HasValue)
                {
                    AddDetailOnce(fault, GetString(Resource.String.pro_fault_log_count), logCount.Value.ToString(CultureInfo.InvariantCulture), false);
                }

                double? km = ProSession.GetDouble(resultDict, "F_UW_KM");
                if (km.HasValue && km.Value > 0 && km.Value < 3000000)
                {
                    string kmText = ProVehicleData.FormatKm(km.Value);
                    if (!kmList.Contains(kmText))
                    {
                        kmList.Add(kmText);
                    }
                }

                if (envAdded)
                {
                    continue;
                }

                long? envCount = ProSession.GetLong(resultDict, "F_UW_ANZ");
                int count = (int)Math.Min(envCount ?? 0, 20);
                for (int index = 1; index <= count; index++)
                {
                    string name = ProSession.GetString(resultDict, string.Format(CultureInfo.InvariantCulture, "F_UW{0}_TEXT", index));
                    string value = ProSession.GetString(resultDict, string.Format(CultureInfo.InvariantCulture, "F_UW{0}_WERT", index));
                    string unit = ProSession.GetString(resultDict, string.Format(CultureInfo.InvariantCulture, "F_UW{0}_EINH", index));
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value))
                    {
                        continue;
                    }

                    value = value.Trim();
                    if (!string.IsNullOrWhiteSpace(unit) && unit.Trim() != "-")
                    {
                        value += " " + unit.Trim();
                    }

                    fault.Details.Add(new FaultDetail(name.Trim(), value, true, !double.TryParse(value.Split(' ')[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double _)));
                    envAdded = true;
                }
            }

            if (kmList.Count > 0)
            {
                FaultDetail kmDetail = new FaultDetail(GetString(Resource.String.pro_fault_mileage), string.Join(", ", kmList));
                int insertAt = fault.Details.FindLastIndex(x => !x.TranslateLabel) + 1;
                fault.Details.Insert(Math.Max(0, Math.Min(insertAt, fault.Details.Count)), kmDetail);
            }
        }

        private static void AddDetailOnce(FaultEntry fault, string label, string value, bool translateValue)
        {
            if (string.IsNullOrWhiteSpace(value) || fault.Details.Any(x => x.Label == label))
            {
                return;
            }

            fault.Details.Add(new FaultDetail(label, value.Trim(), false, translateValue));
        }

        private void TranslateFaults(List<ModuleEntry> modules)
        {
            if (_activityCommon == null || !ActivityCommon.EnableTranslation || !_activityCommon.IsTranslationRequired())
            {
                return;
            }

            List<FaultEntry> faults = modules.SelectMany(x => x.Faults).ToList();
            List<string> texts = new List<string>();
            List<Action<string>> setters = new List<Action<string>>();
            foreach (FaultEntry fault in faults)
            {
                FaultEntry faultLocal = fault;
                if (!string.IsNullOrWhiteSpace(fault.Text))
                {
                    texts.Add(fault.Text);
                    setters.Add(trans => faultLocal.TextTranslated = trans);
                }

                if (!string.IsNullOrWhiteSpace(fault.Present))
                {
                    texts.Add(fault.Present);
                    setters.Add(trans => faultLocal.PresentTranslated = trans);
                }

                foreach (FaultDetail detail in fault.Details)
                {
                    FaultDetail detailLocal = detail;
                    if (detail.TranslateLabel)
                    {
                        texts.Add(detail.Label);
                        setters.Add(trans => detailLocal.Label = trans);
                    }

                    if (detail.TranslateValue)
                    {
                        texts.Add(detail.Value);
                        setters.Add(trans => detailLocal.Value = trans);
                    }
                }
            }

            if (texts.Count == 0)
            {
                return;
            }

            _activityCommon.TranslateStrings(texts, transList =>
            {
                if (_activityDestroyed || transList == null || transList.Count != texts.Count)
                {
                    return;
                }

                for (int i = 0; i < texts.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(transList[i]))
                    {
                        setters[i](transList[i]);
                    }
                }

                UpdateDisplay();
            });
        }

        private void UpdateDisplay()
        {
            if (_activityDestroyed)
            {
                return;
            }

            List<ModuleEntry> scanModules = _running ? _scanModules : _modules;
            int done = scanModules.Count(x => x.State != ModuleState.Pending && x.State != ModuleState.Reading);
            _textModules.Text = _modules.Count.ToString(CultureInfo.InvariantCulture);
            _textFaults.Text = FaultCount.ToString(CultureInfo.InvariantCulture);
            _textOk.Text = OkCount.ToString(CultureInfo.InvariantCulture);
            _progress.Max = Math.Max(1, scanModules.Count);
            _progress.Progress = done;

            if (_running)
            {
                ModuleEntry reading = _modules.FirstOrDefault(x => x.State == ModuleState.Reading);
                if (reading != null)
                {
                    _textStatus.Text = string.Format(GetString(Resource.String.pro_scan_reading), reading.Ecu.Name, done + 1, scanModules.Count);
                }

                _primaryButton.Text = GetString(Resource.String.pro_scan_stop);
                _primaryButton.Enabled = !_stopRequested;
                _secondaryButton.Enabled = false;
            }
            else
            {
                if (!string.IsNullOrEmpty(_clearResult))
                {
                    _textStatus.Text = _clearResult;
                }
                else if (_modules.Count > 0 && done == _modules.Count)
                {
                    _textStatus.Text = string.Format(GetString(Resource.String.pro_scan_done), _scanTime.ToString("t", CultureInfo.CurrentCulture));
                }
                else if (done > 0)
                {
                    _textStatus.Text = GetString(Resource.String.pro_scan_stopped);
                }

                UpdateClearButton();
                _primaryButton.Enabled = _modules.Count > 0;
                _secondaryButton.Enabled = done > 0;
            }

            BuildList();
        }

        private void UpdateClearButton()
        {
            int selected = SelectedModules.Count;
            _primaryButton.Text = selected > 0
                ? string.Format(GetString(Resource.String.pro_scan_clear_selected), selected)
                : GetString(FaultCount > 0 ? Resource.String.pro_scan_clear : Resource.String.pro_scan_again);
        }

        private void BuildList()
        {
            _list.RemoveAllViews();
            IEnumerable<ModuleEntry> ordered = _modules
                .OrderBy(x => x.State == ModuleState.Faults ? 0 : x.State == ModuleState.NoResponse ? 1 : x.State == ModuleState.Reading ? 2 : x.State == ModuleState.Ok ? 4 : 3);
            foreach (ModuleEntry module in ordered)
            {
                View view = LayoutInflater.Inflate(Resource.Layout.pro_scan_module, _list, false);
                ImageView dot = view.FindViewById<ImageView>(Resource.Id.proModuleDot);
                TextView name = view.FindViewById<TextView>(Resource.Id.proModuleName);
                TextView sgbd = view.FindViewById<TextView>(Resource.Id.proModuleSgbd);
                TextView state = view.FindViewById<TextView>(Resource.Id.proModuleState);
                ImageView expand = view.FindViewById<ImageView>(Resource.Id.proModuleExpand);
                LinearLayout details = view.FindViewById<LinearLayout>(Resource.Id.proModuleDetails);

                name.Text = module.Ecu.Name;
                sgbd.Text = module.Ecu.Sgbd;

                int dotColor = Resource.Color.pro_faint;
                switch (module.State)
                {
                    case ModuleState.Reading:
                        dotColor = Resource.Color.pro_accent;
                        state.Text = GetString(Resource.String.pro_state_reading);
                        state.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_accent));
                        break;

                    case ModuleState.Ok:
                        dotColor = Resource.Color.pro_ok;
                        state.Text = GetString(Resource.String.pro_state_ok);
                        state.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_ok_text));
                        state.SetBackgroundResource(Resource.Drawable.pro_chip_ok_bg);
                        break;

                    case ModuleState.Faults:
                        dotColor = Resource.Color.pro_danger;
                        state.Text = string.Format(GetString(Resource.String.pro_state_faults), module.Faults.Count);
                        state.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_danger_text));
                        state.SetBackgroundResource(Resource.Drawable.pro_chip_danger_bg);
                        break;

                    case ModuleState.NoResponse:
                        dotColor = Resource.Color.pro_muted;
                        state.Text = GetString(Resource.String.pro_state_no_response);
                        state.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_muted));
                        break;

                    default:
                        state.Text = "—";
                        state.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_faint));
                        break;
                }

                dot.SetColorFilter(ProCommon.GetColor(this, dotColor));
                if (!_running && module.Faults.Count > 0)
                {   // only modules with faults can be selected for clearing
                    CheckBox select = view.FindViewById<CheckBox>(Resource.Id.proModuleSelect);
                    dot.Visibility = ViewStates.Gone;
                    select.Visibility = ViewStates.Visible;
                    select.ContentDescription = string.Format(GetString(Resource.String.pro_scan_select), module.Ecu.Name);
                    select.Checked = module.Selected;
                    select.CheckedChange += (sender, args) =>
                    {
                        module.Selected = args.IsChecked;
                        if (!_running)
                        {
                            UpdateClearButton();
                        }
                    };
                }

                bool expandable = module.Faults.Count > 0 || !string.IsNullOrEmpty(module.Message);
                expand.Visibility = expandable ? ViewStates.Visible : ViewStates.Invisible;
                expand.Rotation = module.Expanded ? 180 : 0;
                if (expandable && module.Expanded)
                {
                    details.Visibility = ViewStates.Visible;
                    FillDetails(details, module);
                }

                view.FindViewById(Resource.Id.proModuleHeader).Click += (sender, args) =>
                {
                    if (!expandable)
                    {
                        return;
                    }

                    module.Expanded = !module.Expanded;
                    BuildList();
                };
                _list.AddView(view);
            }
        }

        private TextView Text(string text, int styleRes)
        {
            TextView textView = new TextView(this, null, 0, styleRes)
            {
                Text = text
            };
            textView.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            return textView;
        }

        private void FillDetails(LinearLayout details, ModuleEntry module)
        {
            if (!string.IsNullOrEmpty(module.Message))
            {
                details.AddView(Text(module.Message, Resource.Style.ProMuted));
            }

            foreach (FaultEntry fault in module.Faults)
            {
                LinearLayout box = new LinearLayout(this) { Orientation = Orientation.Vertical };
                box.SetBackgroundResource(Resource.Drawable.pro_card2_bg);
                int padding = ProCommon.Dp(this, 12);
                box.SetPadding(padding, padding, padding, padding);
                LinearLayout.LayoutParams boxParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
                boxParams.TopMargin = ProCommon.Dp(this, 8);
                box.LayoutParameters = boxParams;

                TextView code = Text(fault.Code, Resource.Style.ProMono);
                code.SetTextColor(ProCommon.GetColor(this, Resource.Color.pro_danger_text));
                code.TextSize = 12;
                box.AddView(code);

                bool hasTranslation = !string.IsNullOrEmpty(fault.TextTranslated) &&
                                      string.Compare(fault.TextTranslated.Trim(), fault.Text.Trim(), StringComparison.OrdinalIgnoreCase) != 0;
                TextView text = Text(hasTranslation ? fault.TextTranslated : fault.Text, Resource.Style.ProText);
                ((LinearLayout.LayoutParams)text.LayoutParameters).TopMargin = ProCommon.Dp(this, 4);
                box.AddView(text);

                if (hasTranslation)
                {
                    TextView original = Text(fault.Text, Resource.Style.ProMuted);
                    original.SetTypeface(original.Typeface, Android.Graphics.TypefaceStyle.Italic);
                    box.AddView(original);
                }

                string present = !string.IsNullOrWhiteSpace(fault.PresentTranslated) ? fault.PresentTranslated : fault.Present;
                if (!string.IsNullOrWhiteSpace(present))
                {
                    AddDetailRow(box, GetString(Resource.String.pro_fault_status), present, true);
                }

                foreach (FaultDetail detail in fault.Details)
                {
                    AddDetailRow(box, detail.Label, detail.Value, false);
                }

                if (hasTranslation && ActivityCommon.SelectedTranslator == ActivityCommon.TranslatorType.MlKitOnDevice)
                {
                    TextView note = Text(GetString(Resource.String.pro_translated_on_device), Resource.Style.ProLabel);
                    ((LinearLayout.LayoutParams)note.LayoutParameters).TopMargin = ProCommon.Dp(this, 8);
                    box.AddView(note);
                }

                details.AddView(box);
            }
        }

        private void AddDetailRow(LinearLayout box, string label, string value, bool first)
        {
            LinearLayout row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            rowParams.TopMargin = ProCommon.Dp(this, first ? 10 : 4);
            row.LayoutParameters = rowParams;

            TextView labelView = new TextView(this, null, 0, Resource.Style.ProMuted) { Text = label };
            labelView.TextSize = 13;
            labelView.LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f);
            TextView valueView = new TextView(this, null, 0, Resource.Style.ProText) { Text = value };
            valueView.TextSize = 13;
            valueView.Gravity = GravityFlags.End;
            LinearLayout.LayoutParams valueParams = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1.2f);
            valueParams.LeftMargin = ProCommon.Dp(this, 8);
            valueView.LayoutParameters = valueParams;
            row.AddView(labelView);
            row.AddView(valueView);
            box.AddView(row);
        }

        private void SaveReport()
        {
            string reportsDir = ProCommon.ReportsDir(_settings.AppDataDir);
            if (string.IsNullOrEmpty(reportsDir))
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Deep OBD module scan");
            sb.AppendLine(_scanTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            if (_profile != null)
            {
                sb.AppendLine(_profile.Title + (string.IsNullOrEmpty(_profile.SubTitle) ? string.Empty : " · " + _profile.SubTitle));
                if (!string.IsNullOrEmpty(_profile.Vin))
                {
                    sb.AppendLine("VIN " + _profile.Vin);
                }
            }

            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "Modules {0} · Faults {1} · OK {2}", _modules.Count, FaultCount, OkCount));
            sb.AppendLine();
            foreach (ModuleEntry module in _modules)
            {
                sb.Append(module.Ecu.Name).Append(" (").Append(module.Ecu.Sgbd).Append("): ");
                switch (module.State)
                {
                    case ModuleState.Ok:
                        sb.AppendLine("OK");
                        break;

                    case ModuleState.Faults:
                        sb.AppendLine(module.Faults.Count.ToString(CultureInfo.InvariantCulture) + " fault(s)");
                        break;

                    case ModuleState.NoResponse:
                        sb.AppendLine("no response " + (module.Message ?? string.Empty));
                        break;

                    default:
                        sb.AppendLine("not read");
                        break;
                }

                foreach (FaultEntry fault in module.Faults)
                {
                    sb.Append("  ").Append(fault.Code).Append("  ");
                    if (!string.IsNullOrEmpty(fault.TextTranslated) && fault.TextTranslated != fault.Text)
                    {
                        sb.Append(fault.TextTranslated).Append(" [").Append(fault.Text).Append(']');
                    }
                    else
                    {
                        sb.Append(fault.Text);
                    }

                    sb.AppendLine();
                    string present = !string.IsNullOrWhiteSpace(fault.PresentTranslated) ? fault.PresentTranslated : fault.Present;
                    if (!string.IsNullOrWhiteSpace(present))
                    {
                        sb.Append("      Status: ").AppendLine(present);
                    }

                    foreach (FaultDetail detail in fault.Details)
                    {
                        sb.Append("      ").Append(detail.Label).Append(": ").AppendLine(detail.Value);
                    }
                }
            }

            try
            {
                Directory.CreateDirectory(reportsDir);
                string fileName = Path.Combine(reportsDir, "Scan_" + _scanTime.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture) + ".txt");
                File.WriteAllText(fileName, sb.ToString());
                Toast.MakeText(this, string.Format(GetString(Resource.String.pro_report_saved), Path.GetFileName(fileName)), ToastLength.Long)?.Show();
            }
            catch (Exception ex)
            {
                Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show();
            }
        }
    }
}
