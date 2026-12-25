using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Android.Content;
using ColorStateList = Android.Content.Res.ColorStateList;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using BmwFileReader;
using EdiabasLib;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Guided execution of one service function: check, (select), confirm, run, result.
    /// </summary>
    [Android.App.Activity(Label = "@string/pro_service_title",
        Name = ActivityCommon.AppNameSpace + "." + nameof(ProServiceRunActivity),
        WindowSoftInputMode = SoftInput.StateAlwaysHidden,
        ConfigurationChanges = ActivityConfigChanges)]
    public class ProServiceRunActivity : BaseActivity
    {
        public const string ExtraCloseAll = "pro_close_all";

        private enum StepType
        {
            Check,
            Select,
            Confirm,
            Result,
        }

        private enum CommState
        {
            NotTested,
            Testing,
            Ok,
            Failed,
            // the control unit answered, but does not have the jobs of this function: testing again does not help
            NotSupported,
        }

        private ProCommon.CommSettings _settings;
        private ProServiceCatalog.ServiceFunction _function;
        private VehicleProfile _profile;
        private ActivityCommon _activityCommon;
        private ProSession _session;
        private List<ProServiceCatalog.ResolvedJob> _jobs = new List<ProServiceCatalog.ResolvedJob>();
        private List<ProServiceCatalog.ResolvedJob> _supportedJobs = new List<ProServiceCatalog.ResolvedJob>();
        private readonly HashSet<string> _selectedCbs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<StepType> _steps = new List<StepType>();
        private readonly List<CheckBox> _checkBoxes = new List<CheckBox>();
        private readonly bool[] _preChecks = new bool[2];
        private int _stepIndex;
        private CommState _commState = CommState.NotTested;
        private string _commMessage;
        private string _voltageText;
        private bool _running;
        private bool _resultOk;
        private string _resultTitle;
        private List<string> _resultLog = new List<string>();
        private readonly Dictionary<string, string> _jobLabels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private bool _istaReadOnly;
        private List<ProServiceCatalog.ResolvedJob> _needsArgsJobs = new List<ProServiceCatalog.ResolvedJob>();
        private string _variant;

        // result names that are part of every EDIABAS job and say nothing about the function
        private static readonly HashSet<string> SystemResults = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "JOB_STATUS", "VARIANTE", "SAETZE", "OBJECT", "JOBNAME", "JOBSTATUS", "UBATTCURRENT", "UBATTHISTORY",
            "IGNITIONCURRENT", "IGNITIONHISTORY", "SAETZE_ANZ", "_TEL_ANTWORT", "_TEL_AUFTRAG", "_REQUEST", "_RESPONSE",
        };
        private LinearLayout _stepper;
        private LinearLayout _content;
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
            SetContentView(Resource.Layout.pro_run);
            SetResult(Android.App.Result.Canceled);

            _settings = ProCommon.CommSettings.FromIntent(Intent);
            _profile = string.IsNullOrEmpty(_settings.ConfigFile) ? null : VehicleProfile.Load(_settings.ConfigFile);
            _function = ProServiceCatalog.GetFunction(Intent.GetStringExtra(ProCommon.ExtraFunctionId));
            if (_function == null)
            {
                _function = CreateIstaFunction();
            }

            if (_function == null)
            {
                Finish();
                return;
            }

            _activityCommon = new ActivityCommon(this);
            _session = new ProSession(_activityCommon, _settings);

            ProCommon.SetupHeader(this, FunctionTitle, _profile?.Title);
            _stepper = FindViewById<LinearLayout>(Resource.Id.proStepper);
            _content = FindViewById<LinearLayout>(Resource.Id.proContent);
            _primaryButton = FindViewById<Button>(Resource.Id.proPrimaryButton);
            _secondaryButton = FindViewById<Button>(Resource.Id.proSecondaryButton);
            _primaryButton.Click += (sender, args) => PrimaryClicked();
            _secondaryButton.Click += (sender, args) => SecondaryClicked();

            _steps.Add(StepType.Check);
            switch (_function.Flow)
            {
                case ProServiceCatalog.FlowType.Cbs:
                    _steps.Add(StepType.Select);
                    _steps.Add(StepType.Confirm);
                    break;

                case ProServiceCatalog.FlowType.Single:
                case ProServiceCatalog.FlowType.Procedure:
                case ProServiceCatalog.FlowType.Actuator:
                    _steps.Add(StepType.Confirm);
                    break;
            }
            _steps.Add(StepType.Result);

            if (!_function.IsIsta)
            {
                List<VehicleStructsBmw.ServiceInfoData> infoData = ProServiceCatalog.GetInfoData(_settings.BmwDir);
                _jobs = ProServiceCatalog.ResolveFunction(_function, infoData, _profile);
            }

            TranslateJobLabels();
            ShowStep();
        }

        private string FunctionTitle => _function.GetTitle(this);

        /// <summary>
        /// ISTA procedure passed by the service list: title, control unit and the jobs with their arguments from the ISTA database.
        /// </summary>
        private ProServiceCatalog.ServiceFunction CreateIstaFunction()
        {
            string title = Intent.GetStringExtra(ProCommon.ExtraIstaTitle);
            string sgbd = Intent.GetStringExtra(ProCommon.ExtraIstaSgbd);
            string[] jobList = Intent.GetStringArrayExtra(ProCommon.ExtraIstaJobs);
            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(sgbd) || jobList == null || jobList.Length == 0)
            {
                return null;
            }

            VehicleProfile.EcuEntry ecu = new VehicleProfile.EcuEntry(Intent.GetStringExtra(ProCommon.ExtraIstaEcuName) ?? sgbd, sgbd,
                Intent.GetStringExtra(ProCommon.ExtraIstaGroupSgbd));
            int index = 0;
            foreach (string jobEntry in jobList)
            {
                string[] items = jobEntry.Split('#');
                if (items.Length == 0 || string.IsNullOrWhiteSpace(items[0]))
                {
                    continue;
                }

                string args = items.Length > 1 ? items[1].Trim() : string.Empty;
                _jobs.Add(new ProServiceCatalog.ResolvedJob((index++).ToString(CultureInfo.InvariantCulture), ecu, null, items[0].Trim(), args, null));
            }

            if (_jobs.Count == 0)
            {
                return null;
            }

            _istaReadOnly = _jobs.All(x => ProServiceCatalog.IsReadOnlyJob(x.Job));
            return new ProServiceCatalog.ServiceFunction
            {
                Id = "ista",
                Title = title,
                IconRes = _istaReadOnly ? Resource.Drawable.pro_ic_search : Resource.Drawable.pro_ic_wrench,
                Flow = _istaReadOnly ? ProServiceCatalog.FlowType.Status : ProServiceCatalog.FlowType.Procedure,
                WarningRes = _istaReadOnly ? 0 : Resource.String.pro_warn_ista,
            };
        }

        private string JobLabel(ProServiceCatalog.ResolvedJob job)
        {
            return _jobLabels.TryGetValue(job.Job, out string label) ? label : ProServiceCatalog.JobWords(job.Job);
        }

        /// <summary>
        /// The German job names as readable steps, translated offline when the translation is active.
        /// </summary>
        private void TranslateJobLabels()
        {
            if (!_function.IsIsta)
            {
                return;
            }

            List<string> jobs = _jobs.Select(x => x.Job).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            foreach (string job in jobs)
            {
                _jobLabels[job] = ProServiceCatalog.JobWords(job);
            }

            if (_activityCommon == null || !ActivityCommon.EnableTranslation || !_activityCommon.IsTranslationRequired())
            {
                return;
            }

            List<string> texts = jobs.Select(ProServiceCatalog.JobWords).ToList();
            _activityCommon.TranslateStrings(texts, transList =>
            {
                if (_activityDestroyed || transList == null || transList.Count != texts.Count)
                {
                    return;
                }

                for (int i = 0; i < jobs.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(transList[i]))
                    {
                        _jobLabels[jobs[i]] = transList[i];
                    }
                }

                if (!_running)
                {
                    ShowStep();
                }
            });
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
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
                Toast.MakeText(this, Resource.String.pro_running_wait, ToastLength.Short)?.Show();
                return;
            }

            base.OnBackPressedEvent();
        }

        private StepType CurrentStep => _steps[_stepIndex];

        private void ShowStep()
        {
            BuildStepper();
            _content.RemoveAllViews();
            _checkBoxes.Clear();
            _secondaryButton.Visibility = ViewStates.Gone;

            switch (CurrentStep)
            {
                case StepType.Check:
                    ShowCheck();
                    break;

                case StepType.Select:
                    ShowSelect();
                    break;

                case StepType.Confirm:
                    ShowConfirm();
                    break;

                case StepType.Result:
                    ShowResult();
                    break;
            }
        }

        private string StepName(StepType step)
        {
            switch (step)
            {
                case StepType.Check:
                    return GetString(Resource.String.pro_step_check);

                case StepType.Select:
                    return GetString(Resource.String.pro_step_select);

                case StepType.Confirm:
                    return _function.Flow == ProServiceCatalog.FlowType.Cbs ? GetString(Resource.String.pro_step_reset) : GetString(Resource.String.pro_step_confirm);
            }

            return GetString(Resource.String.pro_step_result);
        }

        private void BuildStepper()
        {
            _stepper.RemoveAllViews();
            for (int i = 0; i < _steps.Count; i++)
            {
                LinearLayout column = new LinearLayout(this) { Orientation = Orientation.Vertical };
                column.LayoutParameters = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1);
                View bar = new View(this);
                LinearLayout.LayoutParams barParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ProCommon.Dp(this, 3));
                barParams.MarginEnd = ProCommon.Dp(this, 6);
                bar.LayoutParameters = barParams;
                bar.SetBackgroundColor(ProCommon.GetColor(this, i <= _stepIndex ? Resource.Color.pro_accent : Resource.Color.pro_border));
                column.AddView(bar);
                TextView label = Text(StepName(_steps[i]), Resource.Style.ProLabel);
                label.SetTextColor(ProCommon.GetColor(this, i == _stepIndex ? Resource.Color.pro_text : Resource.Color.pro_faint));
                ((LinearLayout.LayoutParams)label.LayoutParameters).TopMargin = ProCommon.Dp(this, 6);
                column.AddView(label);
                _stepper.AddView(column);
            }
        }

        private TextView Text(string text, int styleRes)
        {
            TextView textView = new TextView(this, null, 0, styleRes)
            {
                Text = text
            };
            textView.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent);
            return textView;
        }

        private LinearLayout Card(int backgroundRes = 0)
        {
            LinearLayout card = new LinearLayout(this) { Orientation = Orientation.Vertical };
            card.SetBackgroundResource(backgroundRes != 0 ? backgroundRes : Resource.Drawable.pro_card_bg);
            int padding = ProCommon.Dp(this, 16);
            card.SetPadding(padding, padding, padding, padding);
            LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            layoutParams.TopMargin = ProCommon.Dp(this, 12);
            card.LayoutParameters = layoutParams;
            _content.AddView(card);
            return card;
        }

        private void AddSectionLabel(string text)
        {
            TextView label = Text(text, Resource.Style.ProLabel);
            ((LinearLayout.LayoutParams)label.LayoutParameters).TopMargin = ProCommon.Dp(this, 18);
            _content.AddView(label);
        }

        private LinearLayout IconRow(LinearLayout parent, int iconRes, int iconColorRes, string title, string sub)
        {
            LinearLayout row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            row.SetGravity(GravityFlags.CenterVertical);
            LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            if (parent.ChildCount > 0)
            {
                rowParams.TopMargin = ProCommon.Dp(this, 12);
            }
            row.LayoutParameters = rowParams;

            ImageView icon = new ImageView(this);
            icon.SetImageResource(iconRes);
            icon.SetColorFilter(ProCommon.GetColor(this, iconColorRes));
            icon.LayoutParameters = new LinearLayout.LayoutParams(ProCommon.Dp(this, 22), ProCommon.Dp(this, 22));
            row.AddView(icon);

            LinearLayout texts = new LinearLayout(this) { Orientation = Orientation.Vertical };
            LinearLayout.LayoutParams textParams = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1);
            textParams.MarginStart = ProCommon.Dp(this, 12);
            texts.LayoutParameters = textParams;
            texts.AddView(Text(title, Resource.Style.ProText));
            if (!string.IsNullOrEmpty(sub))
            {
                texts.AddView(Text(sub, Resource.Style.ProMuted));
            }
            row.AddView(texts);
            parent.AddView(row);
            return row;
        }

        private CheckBox AddCheckBox(LinearLayout parent, string title, string sub, bool isChecked, Action<bool> changed)
        {
            LinearLayout row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            row.SetGravity(GravityFlags.CenterVertical);
            LinearLayout.LayoutParams rowParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            if (parent.ChildCount > 0)
            {
                rowParams.TopMargin = ProCommon.Dp(this, 8);
            }
            row.LayoutParameters = rowParams;

            CheckBox checkBox = new CheckBox(this)
            {
                Checked = isChecked
            };
            checkBox.ButtonTintList = ColorStateList.ValueOf(ProCommon.GetColor(this, Resource.Color.pro_accent));
            row.AddView(checkBox);

            LinearLayout texts = new LinearLayout(this) { Orientation = Orientation.Vertical };
            LinearLayout.LayoutParams textParams = new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1);
            textParams.MarginStart = ProCommon.Dp(this, 4);
            texts.LayoutParameters = textParams;
            texts.AddView(Text(title, Resource.Style.ProText));
            if (!string.IsNullOrEmpty(sub))
            {
                texts.AddView(Text(sub, Resource.Style.ProMuted));
            }
            row.AddView(texts);
            row.Click += (sender, args) => checkBox.Checked = !checkBox.Checked;
            checkBox.CheckedChange += (sender, args) => changed?.Invoke(args.IsChecked);
            parent.AddView(row);
            return checkBox;
        }

        private void AddWarning(int textRes)
        {
            if (textRes == 0)
            {
                return;
            }

            LinearLayout card = Card(Resource.Drawable.pro_banner_warn_bg);
            IconRow(card, Resource.Drawable.pro_ic_warning, Resource.Color.pro_accent, GetString(textRes), null);
        }

        private void ShowCheck()
        {
            LinearLayout vehicleCard = Card();
            IconRow(vehicleCard, Resource.Drawable.pro_ic_car, Resource.Color.pro_accent,
                _profile?.Title ?? GetString(Resource.String.pro_vehicle_none),
                string.IsNullOrEmpty(_profile?.Vin) ? _profile?.SubTitle : string.Format(GetString(Resource.String.pro_vin_format), _profile.Vin));
            foreach (VehicleProfile.EcuEntry ecu in _jobs.Select(x => x.Ecu).Distinct())
            {
                IconRow(vehicleCard, Resource.Drawable.pro_ic_code, Resource.Color.pro_muted,
                    string.Format(GetString(Resource.String.pro_check_ecu), ecu.Name), ecu.Sgbd);
            }

            if (_function.IsIsta)
            {
                IconRow(vehicleCard, _function.IconRes, Resource.Color.pro_muted,
                    string.Format(GetString(_istaReadOnly ? Resource.String.pro_ista_steps_read : Resource.String.pro_ista_steps_write), _jobs.Count), null);
            }

            AddSectionLabel(GetString(Resource.String.pro_check_preconditions));
            LinearLayout checkCard = Card();
            _checkBoxes.Add(AddCheckBox(checkCard,
                GetString(_function.Flow == ProServiceCatalog.FlowType.Status ? Resource.String.pro_check_ignition_on : Resource.String.pro_check_ignition),
                null, _preChecks[0], isChecked =>
                {
                    _preChecks[0] = isChecked;
                    UpdateCheckButtons();
                }));
            if (_function.Flow != ProServiceCatalog.FlowType.Status)
            {
                _checkBoxes.Add(AddCheckBox(checkCard, GetString(Resource.String.pro_check_battery), GetString(Resource.String.pro_check_battery_sub),
                    _preChecks[1], isChecked =>
                    {
                        _preChecks[1] = isChecked;
                        UpdateCheckButtons();
                    }));
            }

            AddSectionLabel(GetString(Resource.String.pro_check_communication));
            LinearLayout commCard = Card();
            int iconRes = Resource.Drawable.pro_ic_search;
            int colorRes = Resource.Color.pro_muted;
            string title = GetString(Resource.String.pro_comm_not_tested);
            switch (_commState)
            {
                case CommState.Testing:
                    title = GetString(Resource.String.pro_comm_testing);
                    colorRes = Resource.Color.pro_accent;
                    break;

                case CommState.Ok:
                    iconRes = Resource.Drawable.pro_ic_check;
                    colorRes = Resource.Color.pro_ok;
                    title = GetString(Resource.String.pro_comm_ok);
                    break;

                case CommState.Failed:
                    iconRes = Resource.Drawable.pro_ic_error;
                    colorRes = Resource.Color.pro_danger;
                    title = GetString(Resource.String.pro_comm_failed);
                    break;

                case CommState.NotSupported:
                    iconRes = Resource.Drawable.pro_ic_warning;
                    colorRes = Resource.Color.pro_accent;
                    title = GetString(Resource.String.pro_comm_unsupported);
                    break;
            }

            string sub = _commMessage;
            if (!string.IsNullOrEmpty(_voltageText))
            {
                sub = string.IsNullOrEmpty(sub) ? _voltageText : sub + "\n" + _voltageText;
            }
            IconRow(commCard, iconRes, colorRes, title, sub);

            UpdateCheckButtons();
        }

        private void UpdateCheckButtons()
        {
            if (CurrentStep != StepType.Check)
            {
                return;
            }

            if (_commState == CommState.NotSupported)
            {
                _primaryButton.Text = GetString(Resource.String.pro_back);
                _primaryButton.Enabled = true;
                return;
            }

            if (_commState != CommState.Ok)
            {
                _primaryButton.Text = GetString(_commState == CommState.Failed ? Resource.String.pro_comm_retry : Resource.String.pro_comm_test);
                _primaryButton.Enabled = _commState != CommState.Testing;
                return;
            }

            _primaryButton.Text = GetString(Resource.String.pro_continue);
            _primaryButton.Enabled = _checkBoxes.All(x => x.Checked);
        }

        private void ShowSelect()
        {
            AddWarning(_function.WarningRes);
            AddSectionLabel(GetString(Resource.String.pro_select_items));
            LinearLayout card = Card();
            foreach (ProServiceCatalog.CbsItem cbsItem in ProServiceCatalog.CbsItems)
            {
                ProServiceCatalog.ResolvedJob job = _supportedJobs.FirstOrDefault(x => x.Id == cbsItem.Id);
                if (job == null)
                {
                    continue;
                }

                string id = cbsItem.Id;
                AddCheckBox(card, GetString(cbsItem.TitleRes), job.Ecu.Name + " · " + job.Ecu.Sgbd, _selectedCbs.Contains(id), isChecked =>
                {
                    if (isChecked)
                    {
                        _selectedCbs.Add(id);
                    }
                    else
                    {
                        _selectedCbs.Remove(id);
                    }

                    UpdateSelectButton();
                });
            }

            UpdateSelectButton();
        }

        private void UpdateSelectButton()
        {
            _primaryButton.Text = string.Format(GetString(Resource.String.pro_reset_selected), _selectedCbs.Count);
            _primaryButton.Enabled = _selectedCbs.Count > 0;
        }

        private List<ProServiceCatalog.ResolvedJob> JobsToRun()
        {
            if (_function.Flow == ProServiceCatalog.FlowType.Cbs)
            {
                List<ProServiceCatalog.ResolvedJob> jobs = new List<ProServiceCatalog.ResolvedJob>();
                foreach (ProServiceCatalog.CbsItem cbsItem in ProServiceCatalog.CbsItems)
                {
                    if (!_selectedCbs.Contains(cbsItem.Id))
                    {
                        continue;
                    }

                    ProServiceCatalog.ResolvedJob job = _supportedJobs.FirstOrDefault(x => x.Id == cbsItem.Id);
                    if (job != null)
                    {
                        jobs.Add(job);
                    }
                }

                return jobs;
            }

            if (_function.IsIsta || _function.Flow == ProServiceCatalog.FlowType.Actuator)
            {   // all steps, in their order
                return new List<ProServiceCatalog.ResolvedJob>(_supportedJobs);
            }

            ProServiceCatalog.ResolvedJob first = _supportedJobs.FirstOrDefault();
            return first != null ? new List<ProServiceCatalog.ResolvedJob> { first } : new List<ProServiceCatalog.ResolvedJob>();
        }

        private void ShowConfirm()
        {
            if (_running)
            {
                LinearLayout runCard = Card();
                ProgressBar progress = new ProgressBar(this) { Indeterminate = true };
                progress.IndeterminateTintList = ColorStateList.ValueOf(ProCommon.GetColor(this, Resource.Color.pro_accent));
                runCard.AddView(progress);
                TextView text = Text(GetString(Resource.String.pro_running), Resource.Style.ProText);
                text.Gravity = GravityFlags.Center;
                text.LayoutParameters = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
                runCard.AddView(text);
                _primaryButton.Text = GetString(Resource.String.pro_running);
                _primaryButton.Enabled = false;
                return;
            }

            if (_function.Flow != ProServiceCatalog.FlowType.Cbs)
            {
                AddWarning(_function.WarningRes);
            }

            AddSectionLabel(GetString(_function.IsIsta ? Resource.String.pro_ista_steps : Resource.String.pro_confirm_jobs));
            LinearLayout card = Card();
            int stepNumber = 1;
            foreach (ProServiceCatalog.ResolvedJob job in JobsToRun())
            {
                ProServiceCatalog.CbsItem cbsItem = ProServiceCatalog.CbsItems.FirstOrDefault(x => x.Id == job.Id);
                string title = cbsItem != null ? GetString(cbsItem.TitleRes) : FunctionTitle;
                int iconRes = cbsItem?.IconRes ?? _function.IconRes;
                if (_function.IsIsta)
                {
                    bool readOnly = ProServiceCatalog.IsReadOnlyJob(job.Job);
                    title = string.Format(CultureInfo.InvariantCulture, "{0}. {1}", stepNumber++, JobLabel(job));
                    iconRes = readOnly ? Resource.Drawable.pro_ic_search : Resource.Drawable.pro_ic_wrench;
                }

                LinearLayout row = IconRow(card, iconRes, Resource.Color.pro_accent, title, job.Display);
                TextView sub = (TextView)((LinearLayout)row.GetChildAt(1)).GetChildAt(1);
                sub.Typeface = Android.Graphics.Typeface.Monospace;
                sub.TextSize = 11;
            }

            if (_function.IsIsta)
            {
                if (_needsArgsJobs.Count > 0)
                {
                    LinearLayout argsCard = Card(Resource.Drawable.pro_banner_warn_bg);
                    IconRow(argsCard, Resource.Drawable.pro_ic_warning, Resource.Color.pro_accent,
                        string.Format(GetString(Resource.String.pro_ista_needs_args), _needsArgsJobs.Count),
                        string.Join(", ", _needsArgsJobs.Select(x => x.Job).Distinct()));
                }

                List<ProServiceCatalog.ResolvedJob> skipped = _jobs.Where(x => !_supportedJobs.Contains(x) && !_needsArgsJobs.Contains(x)).ToList();
                if (skipped.Count > 0)
                {
                    TextView skippedText = Text(string.Format(GetString(Resource.String.pro_ista_skipped), skipped.Count, _variant ?? "-",
                        string.Join(", ", skipped.Select(x => x.Job).Distinct())), Resource.Style.ProMuted);
                    ((LinearLayout.LayoutParams)skippedText.LayoutParameters).TopMargin = ProCommon.Dp(this, 12);
                    _content.AddView(skippedText);
                }
            }

            TextView hint = Text(GetString(Resource.String.pro_confirm_hint), Resource.Style.ProMuted);
            ((LinearLayout.LayoutParams)hint.LayoutParameters).TopMargin = ProCommon.Dp(this, 12);
            _content.AddView(hint);

            _primaryButton.Text = GetString(_function.Flow == ProServiceCatalog.FlowType.Cbs ? Resource.String.pro_reset_now : Resource.String.pro_run_now);
            _primaryButton.Enabled = true;
        }

        private void ShowResult()
        {
            LinearLayout header = Card(_resultOk ? Resource.Drawable.pro_card_bg : Resource.Drawable.pro_banner_danger_bg);
            IconRow(header, _resultOk ? Resource.Drawable.pro_ic_check : Resource.Drawable.pro_ic_error,
                _resultOk ? Resource.Color.pro_ok : Resource.Color.pro_danger, _resultTitle, DateTime.Now.ToString("g", CultureInfo.CurrentCulture));

            AddSectionLabel(GetString(Resource.String.pro_result_log));
            LinearLayout logCard = Card();
            foreach (string line in _resultLog)
            {
                TextView text = Text(line, Resource.Style.ProMono);
                text.TextSize = 12;
                logCard.AddView(text);
            }

            _secondaryButton.Visibility = ViewStates.Visible;
            _secondaryButton.Text = GetString(Resource.String.pro_back_to_list);
            _primaryButton.Text = GetString(Resource.String.pro_done);
            _primaryButton.Enabled = true;
        }

        private void PrimaryClicked()
        {
            switch (CurrentStep)
            {
                case StepType.Check:
                    if (_commState == CommState.NotSupported)
                    {
                        Finish();
                        return;
                    }

                    if (_commState != CommState.Ok)
                    {
                        TestCommunication();
                        return;
                    }

                    if (_function.Flow == ProServiceCatalog.FlowType.Status)
                    {
                        RunJobs();
                        return;
                    }

                    if (_function.Flow == ProServiceCatalog.FlowType.Cbs)
                    {
                        _selectedCbs.Clear();
                        foreach (ProServiceCatalog.CbsItem cbsItem in ProServiceCatalog.CbsItems)
                        {
                            bool preselect = _function.Id == ProServiceCatalog.FunctionBrakePads ? cbsItem.PreselectBrakes : cbsItem.PreselectOil;
                            if (preselect && _supportedJobs.Any(x => x.Id == cbsItem.Id))
                            {
                                _selectedCbs.Add(cbsItem.Id);
                            }
                        }
                    }

                    _stepIndex++;
                    ShowStep();
                    return;

                case StepType.Select:
                    _stepIndex++;
                    ShowStep();
                    return;

                case StepType.Confirm:
                    new AlertDialog.Builder(this)
                        .SetTitle(FunctionTitle)
                        .SetMessage(Resource.String.pro_confirm_question)
                        .SetPositiveButton(Resource.String.button_yes, (sender, args) => RunJobs())
                        .SetNegativeButton(Resource.String.button_no, (sender, args) => { })
                        .Show();
                    return;

                case StepType.Result:
                    Intent intent = new Intent();
                    intent.PutExtra(ExtraCloseAll, true);
                    SetResult(Android.App.Result.Ok, intent);
                    Finish();
                    return;
            }
        }

        private void SecondaryClicked()
        {
            if (CurrentStep == StepType.Result)
            {
                Finish();
            }
        }

        private void TestCommunication()
        {
            if (_running || _session == null)
            {
                return;
            }

            if (!_session.IsInterfaceSelected)
            {
                _commState = CommState.Failed;
                _commMessage = GetString(Resource.String.pro_comm_no_interface);
                ShowStep();
                return;
            }

            _commState = CommState.Testing;
            _commMessage = null;
            _voltageText = null;
            _running = true;
            ShowStep();

            List<ProServiceCatalog.ResolvedJob> jobs = _jobs;
            ProSession session = _session;
            VehicleProfile profile = _profile;
            Thread thread = new Thread(() =>
            {
                bool ok = false;
                bool notSupported = false;
                string message = null;
                string voltage = null;
                List<ProServiceCatalog.ResolvedJob> supported = new List<ProServiceCatalog.ResolvedJob>();
                List<ProServiceCatalog.ResolvedJob> needsArgs = new List<ProServiceCatalog.ResolvedJob>();
                string missingVariant = null;
                bool isIsta = _function.IsIsta;
                ProServiceCatalog.FlowType flow = _function.Flow;
                try
                {
                    VehicleProfile.EcuEntry firstEcu = jobs.Select(x => x.Ecu).FirstOrDefault();
                    if (firstEcu == null)
                    {
                        message = GetString(Resource.String.pro_unavail_vehicle);
                    }
                    else
                    {
                        List<Dictionary<string, EdiabasNet.ResultData>> identResults = session.RunJob(firstEcu.Sgbd, "IDENT", string.Empty);
                        if (!ProSession.IsJobOk(identResults))
                        {
                            message = string.Format(GetString(Resource.String.pro_comm_ecu_status), firstEcu.Name, ProSession.JobStatus(identResults) ?? "-");
                        }
                        else
                        {
                            HashSet<string> missing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            string variant = null;
                            foreach (IGrouping<VehicleProfile.EcuEntry, ProServiceCatalog.ResolvedJob> ecuJobs in jobs.GroupBy(x => x.Ecu))
                            {
                                missing.UnionWith(session.GetMissingJobs(ecuJobs.Key.Sgbd, ecuJobs.Select(x => x.Job), out string ecuVariant));
                                variant ??= ecuVariant;
                            }

                            missingVariant = variant;
                            foreach (ProServiceCatalog.ResolvedJob job in jobs)
                            {
                                if (missing.Contains(job.Job))
                                {
                                    continue;
                                }

                                if (isIsta && string.IsNullOrEmpty(job.Args) && !ProServiceCatalog.IsReadOnlyJob(job.Job) &&
                                    session.GetJobArgCount(job.Ecu.Sgbd, job.Job) != 0)
                                {   // a write job that expects values the ISTA database does not contain is never run with defaults
                                    needsArgs.Add(job);
                                    continue;
                                }

                                supported.Add(job);
                            }

                            if (flow == ProServiceCatalog.FlowType.Actuator && supported.Count < jobs.Count)
                            {   // an actuator test needs its drive, read and end job
                                supported.Clear();
                            }

                            if (supported.Count == 0)
                            {
                                notSupported = needsArgs.Count == 0;
                                message = needsArgs.Count > 0
                                    ? string.Format(GetString(Resource.String.pro_ista_needs_args), needsArgs.Count)
                                    : string.Format(GetString(Resource.String.pro_comm_missing_jobs), missingVariant ?? firstEcu.Sgbd,
                                        string.Join(", ", jobs.Select(x => x.Job).Distinct(StringComparer.OrdinalIgnoreCase)));
                            }
                            else
                            {
                                ok = true;
                                message = string.Format(GetString(Resource.String.pro_comm_ecu_ok), firstEcu.Name);
                            }
                        }

                        voltage = ReadBatteryVoltage(session, profile);
                    }
                }
                catch (Exception ex)
                {
                    message = ProSession.ShortError(ex);
                }

                RunOnUiThread(() =>
                {
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    _running = false;
                    _supportedJobs = supported;
                    _needsArgsJobs = needsArgs;
                    _variant = missingVariant;
                    _commState = ok ? CommState.Ok : notSupported ? CommState.NotSupported : CommState.Failed;
                    if ((ok || notSupported) && !_function.IsIsta)
                    {
                        ProServiceActivity.SetFunctionSupport(_settings.ConfigFile, _function.Id, ok, missingVariant);
                    }
                    _commMessage = message;
                    if (!string.IsNullOrEmpty(voltage))
                    {
                        _voltageText = string.Format(GetString(Resource.String.pro_comm_voltage), voltage);
                        ProStore.SetString(this, _settings.ConfigFile, ProStore.KeyBattery, voltage);
                    }

                    ShowStep();
                });
            });
            thread.Start();
        }

        /// <summary>
        /// Results of an ISTA step without the EDIABAS system results. Texts are marked for translation.
        /// </summary>
        private static void AddIstaResults(List<Dictionary<string, EdiabasNet.ResultData>> results, List<string> log, List<KeyValuePair<int, string>> translateLines)
        {
            const int maxLines = 60;
            int lines = 0;
            int setCount = results.Count;
            for (int setIndex = 1; setIndex < setCount; setIndex++)
            {
                Dictionary<string, EdiabasNet.ResultData> resultDict = results[setIndex];
                if (setCount > 2)
                {
                    log.Add(string.Format(CultureInfo.InvariantCulture, "  [{0}]", setIndex));
                }

                foreach (KeyValuePair<string, EdiabasNet.ResultData> entry in resultDict.OrderBy(x => x.Key, StringComparer.Ordinal))
                {
                    if (SystemResults.Contains(entry.Key) || entry.Key.StartsWith("_", StringComparison.Ordinal) ||
                        entry.Value.OpData is byte[])
                    {
                        continue;
                    }

                    if (++lines > maxLines)
                    {
                        log.Add("  …");
                        return;
                    }

                    string value = ProSession.FormatValue(entry.Value);
                    if (entry.Value.OpData is string && entry.Key.EndsWith("_TEXT", StringComparison.OrdinalIgnoreCase) &&
                        !string.IsNullOrWhiteSpace(value) && value.Any(char.IsLetter))
                    {
                        translateLines.Add(new KeyValuePair<int, string>(log.Count, "  " + entry.Key + ": "));
                    }

                    log.Add("  " + entry.Key + ": " + value);
                }
            }
        }

        /// <summary>
        /// German result texts of the ISTA steps translated offline (when active), the original stays in the line.
        /// </summary>
        private void TranslateResultLines(List<KeyValuePair<int, string>> translateLines)
        {
            if (_activityCommon == null || !ActivityCommon.EnableTranslation || !_activityCommon.IsTranslationRequired())
            {
                return;
            }

            List<string> log = _resultLog;
            List<string> texts = translateLines.Select(x => log[x.Key].Substring(x.Value.Length)).ToList();
            _activityCommon.TranslateStrings(texts, transList =>
            {
                if (_activityDestroyed || transList == null || transList.Count != texts.Count || !ReferenceEquals(log, _resultLog))
                {
                    return;
                }

                for (int i = 0; i < texts.Count; i++)
                {
                    string trans = transList[i];
                    if (!string.IsNullOrWhiteSpace(trans) && string.Compare(trans.Trim(), texts[i].Trim(), StringComparison.OrdinalIgnoreCase) != 0)
                    {
                        log[translateLines[i].Key] = translateLines[i].Value + trans + " (" + texts[i] + ")";
                    }
                }

                if (CurrentStep == StepType.Result)
                {
                    ShowStep();
                }
            });
        }

        /// <summary>
        /// Best effort battery voltage: adapter measurement first, then the engine ECU (if it offers a voltage job).
        /// </summary>
        public static string ReadBatteryVoltage(ProSession session, VehicleProfile profile)
        {
            try
            {
                return new ProVehicleData(session, profile).ReadBattery();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void RunJobs()
        {
            if (_running || _session == null)
            {   // a second tap on the confirm dialog must not write twice
                return;
            }

            List<ProServiceCatalog.ResolvedJob> jobs = _function.Flow == ProServiceCatalog.FlowType.Status && !_function.IsIsta ? _supportedJobs.Take(1).ToList() : JobsToRun();
            if (jobs.Count == 0)
            {
                return;
            }

            _running = true;
            if (CurrentStep != StepType.Confirm)
            {
                int confirmIndex = _steps.IndexOf(StepType.Confirm);
                if (confirmIndex >= 0)
                {
                    _stepIndex = confirmIndex;
                }
            }

            ShowStep();
            if (CurrentStep == StepType.Check)
            {
                _primaryButton.Text = GetString(Resource.String.pro_running);
                _primaryButton.Enabled = false;
            }

            ProSession session = _session;
            ProServiceCatalog.FlowType flow = _function.Flow;
            if (flow == ProServiceCatalog.FlowType.Actuator)
            {
                RunActuatorTest(session, jobs);
                return;
            }

            bool isIsta = _function.IsIsta;
            string functionTitle = FunctionTitle;
            Dictionary<string, string> labels = new Dictionary<string, string>(_jobLabels, StringComparer.OrdinalIgnoreCase);
            List<KeyValuePair<int, string>> translateLines = new List<KeyValuePair<int, string>>();
            Thread thread = new Thread(() =>
            {
                List<string> log = new List<string>();
                bool allOk = true;
                bool oilOk = false;
                int stepNumber = 1;
                for (int jobIndex = 0; jobIndex < jobs.Count; jobIndex++)
                {
                    ProServiceCatalog.ResolvedJob job = jobs[jobIndex];
                    ProServiceCatalog.CbsItem cbsItem = ProServiceCatalog.CbsItems.FirstOrDefault(x => x.Id == job.Id);
                    string name = cbsItem != null ? GetString(cbsItem.TitleRes) : functionTitle;
                    if (isIsta)
                    {
                        name = string.Format(CultureInfo.InvariantCulture, "{0}. {1}", stepNumber++,
                            labels.TryGetValue(job.Job, out string label) ? label : ProServiceCatalog.JobWords(job.Job));
                    }

                    try
                    {
                        List<Dictionary<string, EdiabasNet.ResultData>> results = session.RunJob(job.Ecu.Sgbd, job.Job, job.Args);
                        string status = ProSession.JobStatus(results) ?? "-";
                        bool ok = ProSession.IsJobOk(results);
                        log.Add((ok ? "✓ " : "✗ ") + name);
                        log.Add("  " + job.Display);
                        log.Add("  JOB_STATUS: " + status);
                        if (isIsta)
                        {
                            AddIstaResults(results, log, translateLines);
                        }
                        else if (flow == ProServiceCatalog.FlowType.Status)
                        {
                            foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results.Skip(1))
                            {
                                foreach (KeyValuePair<string, EdiabasNet.ResultData> entry in resultDict)
                                {
                                    if (entry.Key.StartsWith("STAT_", StringComparison.OrdinalIgnoreCase))
                                    {
                                        log.Add("  " + entry.Key + ": " + ProSession.FormatValue(entry.Value));
                                    }
                                }
                            }
                        }

                        if (!ok)
                        {
                            allOk = false;
                            if (isIsta && jobs.Skip(jobIndex + 1).Any(x => !ProServiceCatalog.IsReadOnlyJob(x.Job)))
                            {   // never go on writing after a failed step: a failed read is often the check before the write
                                log.Add(string.Format(GetString(Resource.String.pro_ista_stopped), jobs.Count - jobIndex - 1));
                                break;
                            }
                        }
                        else if (job.Id == "Oel")
                        {
                            oilOk = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        allOk = false;
                        log.Add("✗ " + name);
                        log.Add("  " + job.Display);
                        log.Add("  " + ProSession.ShortError(ex));
                        if (isIsta && jobIndex < jobs.Count - 1)
                        {   // communication error: the remaining steps are not run
                            log.Add(string.Format(GetString(Resource.String.pro_ista_stopped), jobs.Count - jobIndex - 1));
                            break;
                        }
                    }
                }

                RunOnUiThread(() =>
                {
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    _running = false;
                    _resultOk = allOk;
                    _resultLog = log;
                    if (flow == ProServiceCatalog.FlowType.Cbs)
                    {
                        _resultTitle = GetString(allOk ? Resource.String.pro_result_reset_ok : Resource.String.pro_result_failed);
                    }
                    else
                    {
                        _resultTitle = GetString(allOk ? Resource.String.pro_result_ok : Resource.String.pro_result_failed);
                    }

                    if (translateLines.Count > 0)
                    {
                        TranslateResultLines(translateLines);
                    }

                    if (oilOk)
                    {
                        ProStore.SetString(this, _settings.ConfigFile, ProStore.KeyOilService,
                            string.Format(GetString(Resource.String.pro_oil_reset_on), DateTime.Now.ToString("d MMM", CultureInfo.CurrentCulture)));
                    }

                    _stepIndex = _steps.Count - 1;
                    ShowStep();
                });
            });
            thread.Start();
        }
        private static readonly int[] ThrottleTargets = { 20, 50, 80, 20 };
        private const int ThrottleTimeoutSec = 5;
        private const int ThrottleSettleMs = 1500;
        private const double ThrottleMinRange = 20;

        /// <summary>
        /// Drives the throttle to some positions and reads it back. The control is always ended, and the DME ends it
        /// by itself after a short timeout if the connection is lost.
        /// </summary>
        private void RunActuatorTest(ProSession session, List<ProServiceCatalog.ResolvedJob> jobs)
        {
            ProServiceCatalog.ResolvedJob drive = jobs.FirstOrDefault(x => x.Id == ProServiceCatalog.ActuatorDrive);
            ProServiceCatalog.ResolvedJob read = jobs.FirstOrDefault(x => x.Id == ProServiceCatalog.ActuatorRead);
            ProServiceCatalog.ResolvedJob end = jobs.FirstOrDefault(x => x.Id == ProServiceCatalog.ActuatorEnd);
            if (drive == null || read == null || end == null)
            {
                _running = false;
                return;
            }

            Thread thread = new Thread(() =>
            {
                List<string> log = new List<string>();
                List<double> positions = new List<double>();
                bool allOk = true;

                string ReadThrottle()
                {
                    List<Dictionary<string, EdiabasNet.ResultData>> readResults = session.RunJob(read.Ecu.Sgbd, read.Job, string.Empty);
                    if (!ProSession.IsJobOk(readResults))
                    {
                        return null;
                    }

                    Dictionary<string, EdiabasNet.ResultData> values = readResults.Skip(1).FirstOrDefault() ?? new Dictionary<string, EdiabasNet.ResultData>();
                    double? position = ProSession.GetDouble(values, "STAT_STAT_DK_WERT");
                    double? volt1 = ProSession.GetDouble(values, "STAT_DKP_VOLT_WERT");
                    double? volt2 = ProSession.GetDouble(values, "STAT_ADC2_DK_WERT");
                    if (position.HasValue)
                    {
                        positions.Add(position.Value);
                    }

                    return string.Format(GetString(Resource.String.pro_throttle_values), Number(position), Number(volt1), Number(volt2));
                }

                try
                {
                    string baseline = ReadThrottle();
                    if (baseline != null)
                    {
                        log.Add(string.Format(GetString(Resource.String.pro_throttle_baseline), baseline));
                    }

                    positions.Clear();
                    foreach (int target in ThrottleTargets)
                    {
                        string args = string.Format(CultureInfo.InvariantCulture, "{0};{1}", target, ThrottleTimeoutSec);
                        List<Dictionary<string, EdiabasNet.ResultData>> driveResults = session.RunJob(drive.Ecu.Sgbd, drive.Job, args);
                        if (!ProSession.IsJobOk(driveResults))
                        {
                            allOk = false;
                            log.Add(string.Format(GetString(Resource.String.pro_throttle_drive_failed), target, ProSession.JobStatus(driveResults) ?? "-"));
                            break;
                        }

                        Thread.Sleep(ThrottleSettleMs);
                        string values = ReadThrottle();
                        log.Add(string.Format(GetString(Resource.String.pro_throttle_step), target, values ?? "-"));
                    }
                }
                catch (Exception ex)
                {
                    allOk = false;
                    log.Add("✗ " + ProSession.ShortError(ex));
                }
                finally
                {
                    try
                    {
                        List<Dictionary<string, EdiabasNet.ResultData>> endResults = session.RunJob(end.Ecu.Sgbd, end.Job, string.Empty);
                        if (ProSession.IsJobOk(endResults))
                        {
                            log.Add(GetString(Resource.String.pro_throttle_end_ok));
                        }
                        else
                        {
                            allOk = false;
                            log.Add(string.Format(GetString(Resource.String.pro_throttle_end_failed), ProSession.JobStatus(endResults) ?? "-", ThrottleTimeoutSec));
                        }
                    }
                    catch (Exception ex)
                    {
                        allOk = false;
                        log.Add(string.Format(GetString(Resource.String.pro_throttle_end_failed), ProSession.ShortError(ex), ThrottleTimeoutSec));
                    }
                }

                if (allOk)
                {
                    double range = positions.Count >= 2 ? positions.Max() - positions.Min() : 0;
                    bool moved = range >= ThrottleMinRange;
                    allOk = moved;
                    log.Add(string.Format(GetString(moved ? Resource.String.pro_throttle_moved : Resource.String.pro_throttle_not_moved), Number(range)));
                }

                RunOnUiThread(() =>
                {
                    if (_activityDestroyed)
                    {
                        return;
                    }

                    _running = false;
                    _resultOk = allOk;
                    _resultLog = log;
                    _resultTitle = GetString(allOk ? Resource.String.pro_result_ok : Resource.String.pro_result_failed);
                    _stepIndex = _steps.Count - 1;
                    ShowStep();
                });
            });
            thread.Start();
        }

        private static string Number(double? value)
        {
            return value.HasValue ? value.Value.ToString("0.#", CultureInfo.InvariantCulture) : "-";
        }
    }
}
