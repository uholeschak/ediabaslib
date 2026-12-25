using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Android.Content;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Home dashboard shown on the main screen while no vehicle communication is active.
    /// </summary>
    public class ProHomeController
    {
        public class HomeState
        {
            public ActivityCommon.InterfaceType Interface { get; set; }
            public bool CommActive { get; set; }
            // the adapter can be used now (USB adapter plugged in with permission, Bluetooth on, network connected)
            public bool AdapterAvailable { get; set; } = true;
            public bool ShowHome { get; set; }
            public string ConfigFile { get; set; }
            public string AppDataDir { get; set; }
        }

        public class HomeActions
        {
            public Action Diagnose { get; set; }
            public Action Service { get; set; }
            public Action LiveData { get; set; }
            public Action Coding { get; set; }
            public Action Settings { get; set; }
            public Action ChangeVehicle { get; set; }
        }

        private readonly AppCompatActivity _activity;
        private readonly View _root;
        private readonly HomeActions _actions;
        private readonly ImageView _chipDot;
        private readonly TextView _chipText;
        private readonly TextView _vehicleTitle;
        private readonly TextView _vehicleSubtitle;
        private readonly TextView _statMileage;
        private readonly TextView _statBattery;
        private readonly TextView _statOil;
        private readonly TextView _vin;
        private readonly LinearLayout _faultBanner;
        private readonly ImageView _faultIcon;
        private readonly TextView _faultTitle;
        private readonly TextView _faultSub;
        private string _appDataDir;
        private string _profileConfigFile;
        private VehicleProfile _profile;

        public ProHomeController(AppCompatActivity activity, View root, HomeActions actions)
        {
            _activity = activity;
            _root = root;
            _actions = actions;

            _chipDot = root.FindViewById<ImageView>(Resource.Id.homeChipDot);
            _chipText = root.FindViewById<TextView>(Resource.Id.homeChipText);
            _vehicleTitle = root.FindViewById<TextView>(Resource.Id.homeVehicleTitle);
            _vehicleSubtitle = root.FindViewById<TextView>(Resource.Id.homeVehicleSubtitle);
            _statMileage = root.FindViewById<TextView>(Resource.Id.homeStatMileage);
            _statBattery = root.FindViewById<TextView>(Resource.Id.homeStatBattery);
            _statOil = root.FindViewById<TextView>(Resource.Id.homeStatOil);
            _vin = root.FindViewById<TextView>(Resource.Id.homeVin);
            _faultBanner = root.FindViewById<LinearLayout>(Resource.Id.homeFaultBanner);
            _faultIcon = root.FindViewById<ImageView>(Resource.Id.homeFaultIcon);
            _faultTitle = root.FindViewById<TextView>(Resource.Id.homeFaultTitle);
            _faultSub = root.FindViewById<TextView>(Resource.Id.homeFaultSub);

            Bind(Resource.Id.homeTileDiagnose, () => _actions.Diagnose?.Invoke());
            Bind(Resource.Id.homeTileService, () => _actions.Service?.Invoke());
            Bind(Resource.Id.homeTileLive, () => _actions.LiveData?.Invoke());
            Bind(Resource.Id.homeTileCoding, () => _actions.Coding?.Invoke());
            Bind(Resource.Id.homeTileReports, ShowReports);
            Bind(Resource.Id.homeTileSettings, () => _actions.Settings?.Invoke());
            Bind(Resource.Id.homeVehicleChange, () => _actions.ChangeVehicle?.Invoke());
            Bind(Resource.Id.homeFaultBanner, () => _actions.Diagnose?.Invoke());
        }

        public bool Visible => _root.Visibility == ViewStates.Visible;

        private void Bind(int id, Action action)
        {
            View view = _root.FindViewById(id);
            if (view != null)
            {
                view.Click += (sender, args) => action();
            }
        }

        public void InvalidateProfile()
        {
            _profileConfigFile = null;
            _profile = null;
        }

        /// <summary>
        /// Updates the dashboard and returns true if it is visible.
        /// </summary>
        public bool Update(HomeState state)
        {
            bool visible = state.ShowHome;
            _root.Visibility = visible ? ViewStates.Visible : ViewStates.Gone;
            if (!visible)
            {
                return false;
            }

            _appDataDir = state.AppDataDir;
            UpdateChip(state);
            UpdateLiveTile(state);
            UpdateVehicle(state);
            UpdateStats(state.ConfigFile);
            return true;
        }

        /// <summary>
        /// The connection of the live data pages is shown on its tile (the connect button is only on the pages).
        /// </summary>
        private void UpdateLiveTile(HomeState state)
        {
            TextView liveSub = _root.FindViewById<TextView>(Resource.Id.homeTileLiveSub);
            if (liveSub == null)
            {
                return;
            }

            liveSub.Text = _activity.GetString(state.CommActive ? Resource.String.pro_tile_live_connected : Resource.String.pro_tile_live_sub);
            liveSub.SetTextColor(ProCommon.GetColor(_activity, state.CommActive ? Resource.Color.pro_ok_text : Resource.Color.pro_muted));
        }

        private void UpdateChip(HomeState state)
        {
            string interfaceName = ProCommon.InterfaceDisplayName(state.Interface);
            if (string.IsNullOrEmpty(interfaceName))
            {
                _chipText.Text = _activity.GetString(Resource.String.pro_status_no_adapter);
                _chipDot.SetColorFilter(ProCommon.GetColor(_activity, Resource.Color.pro_faint));
                return;
            }

            if (!state.AdapterAvailable)
            {
                int textRes = state.Interface == ActivityCommon.InterfaceType.Ftdi ? Resource.String.pro_status_usb_missing : Resource.String.pro_status_unavailable;
                _chipText.Text = string.Format(_activity.GetString(textRes), interfaceName);
                _chipText.SetTextColor(ProCommon.GetColor(_activity, Resource.Color.pro_danger));
                _chipDot.SetColorFilter(ProCommon.GetColor(_activity, Resource.Color.pro_danger));
                return;
            }

            if (state.CommActive)
            {
                _chipText.Text = string.Format(_activity.GetString(Resource.String.pro_status_connected), interfaceName);
                _chipText.SetTextColor(ProCommon.GetColor(_activity, Resource.Color.pro_ok_text));
                _chipDot.SetColorFilter(ProCommon.GetColor(_activity, Resource.Color.pro_ok));
                return;
            }

            _chipText.Text = string.Format(_activity.GetString(Resource.String.pro_status_ready), interfaceName);
            _chipText.SetTextColor(ProCommon.GetColor(_activity, Resource.Color.pro_muted));
            _chipDot.SetColorFilter(ProCommon.GetColor(_activity, Resource.Color.pro_accent));
        }

        private void UpdateVehicle(HomeState state)
        {
            if (_profile == null || _profileConfigFile != state.ConfigFile)
            {
                _profileConfigFile = state.ConfigFile;
                _profile = string.IsNullOrEmpty(state.ConfigFile) ? null : VehicleProfile.Load(state.ConfigFile);
            }

            if (_profile == null)
            {
                _vehicleTitle.Text = _activity.GetString(Resource.String.pro_vehicle_none);
                _vehicleSubtitle.Text = _activity.GetString(Resource.String.pro_vehicle_none_sub);
                _vin.Visibility = ViewStates.Gone;
                return;
            }

            _vehicleTitle.Text = _profile.Title;
            string subTitle = _profile.SubTitle;
            if (string.IsNullOrEmpty(subTitle))
            {
                subTitle = string.Format(_activity.GetString(Resource.String.pro_vehicle_modules), _profile.EcuList.Count);
            }
            _vehicleSubtitle.Text = subTitle;

            if (!string.IsNullOrEmpty(_profile.Vin))
            {
                _vin.Text = string.Format(_activity.GetString(Resource.String.pro_vin_format), _profile.Vin);
                _vin.Visibility = ViewStates.Visible;
            }
            else
            {
                _vin.Visibility = ViewStates.Gone;
            }
        }

        private void UpdateStats(string configFile)
        {
            string mileage = ProStore.GetString(_activity, configFile, ProStore.KeyMileage);
            string battery = ProStore.GetString(_activity, configFile, ProStore.KeyBattery);
            string oil = ProStore.GetString(_activity, configFile, ProStore.KeyOilService);
            _statMileage.Text = string.IsNullOrEmpty(mileage) ? "—" : mileage;
            _statBattery.Text = string.IsNullOrEmpty(battery) ? "—" : battery;
            _statOil.Text = string.IsNullOrEmpty(oil) ? "—" : oil;

            string scanTime = ProStore.GetString(_activity, configFile, ProStore.KeyScanTime);
            if (string.IsNullOrEmpty(configFile))
            {
                _faultBanner.Visibility = ViewStates.Gone;
                return;
            }

            _faultBanner.Visibility = ViewStates.Visible;
            if (string.IsNullOrEmpty(scanTime))
            {
                SetBanner(Resource.Drawable.pro_banner_warn_bg, Resource.Drawable.pro_ic_search, Resource.Color.pro_accent, Resource.Color.pro_text,
                    _activity.GetString(Resource.String.pro_banner_no_scan), _activity.GetString(Resource.String.pro_banner_no_scan_sub));
                return;
            }

            int.TryParse(ProStore.GetString(_activity, configFile, ProStore.KeyScanFaults), out int faults);
            int.TryParse(ProStore.GetString(_activity, configFile, ProStore.KeyScanFaultModules), out int faultModules);
            string when = FormatScanTime(scanTime);
            if (faults > 0)
            {
                SetBanner(Resource.Drawable.pro_banner_danger_bg, Resource.Drawable.pro_ic_error, Resource.Color.pro_danger, Resource.Color.pro_danger_text,
                    string.Format(_activity.GetString(Resource.String.pro_banner_faults), faults, faultModules),
                    string.Format(_activity.GetString(Resource.String.pro_banner_last_scan), when));
            }
            else
            {
                SetBanner(Resource.Drawable.pro_card_bg, Resource.Drawable.pro_ic_check, Resource.Color.pro_ok, Resource.Color.pro_ok_text,
                    _activity.GetString(Resource.String.pro_banner_no_faults),
                    string.Format(_activity.GetString(Resource.String.pro_banner_last_scan), when));
            }
        }

        private void SetBanner(int backgroundRes, int iconRes, int iconColorRes, int titleColorRes, string title, string sub)
        {
            _faultBanner.SetBackgroundResource(backgroundRes);
            _faultIcon.SetImageResource(iconRes);
            _faultIcon.SetColorFilter(ProCommon.GetColor(_activity, iconColorRes));
            _faultTitle.SetTextColor(ProCommon.GetColor(_activity, titleColorRes));
            _faultTitle.Text = title;
            _faultSub.Text = sub;
        }

        public static string FormatScanTime(string ticksText)
        {
            if (!long.TryParse(ticksText, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticks))
            {
                return string.Empty;
            }

            DateTime time = new DateTime(ticks, DateTimeKind.Local);
            if (time.Date == DateTime.Now.Date)
            {
                return time.ToString("HH:mm", CultureInfo.CurrentCulture);
            }

            return time.ToString("d MMM HH:mm", CultureInfo.CurrentCulture);
        }

        private void ShowReports()
        {
            string reportsDir = ProCommon.ReportsDir(_appDataDir);
            string[] files = null;
            try
            {
                if (!string.IsNullOrEmpty(reportsDir) && Directory.Exists(reportsDir))
                {
                    files = Directory.GetFiles(reportsDir, "*.txt").OrderByDescending(x => x).ToArray();
                }
            }
            catch (Exception)
            {
                files = null;
            }

            if (files == null || files.Length == 0)
            {
                Toast.MakeText(_activity, Resource.String.pro_reports_empty, ToastLength.Long)?.Show();
                return;
            }

            string[] names = files.Select(Path.GetFileNameWithoutExtension).ToArray();
            new AlertDialog.Builder(_activity)
                .SetTitle(Resource.String.pro_tile_reports)
                .SetItems(names, (sender, args) => ShowReport(files[args.Which]))
                .SetNegativeButton(Resource.String.button_ok, (sender, args) => { })
                .Show();
        }

        private void ShowReport(string fileName)
        {
            string text;
            try
            {
                text = File.ReadAllText(fileName);
            }
            catch (Exception ex)
            {
                text = ex.Message;
            }

            TextView textView = new TextView(_activity)
            {
                Text = text,
                TextSize = 12
            };
            textView.SetTextIsSelectable(true);
            textView.Typeface = Android.Graphics.Typeface.Monospace;
            int padding = ProCommon.Dp(_activity, 16);
            textView.SetPadding(padding, padding, padding, padding);
            ScrollView scrollView = new ScrollView(_activity);
            scrollView.AddView(textView);

            new AlertDialog.Builder(_activity)
                .SetTitle(Path.GetFileNameWithoutExtension(fileName))
                .SetView(scrollView)
                .SetPositiveButton(Resource.String.button_ok, (sender, args) => { })
                .SetNeutralButton(Resource.String.pro_share, (sender, args) => ShareText(text))
                .Show();
        }

        private void ShareText(string text)
        {
            try
            {
                Intent intent = new Intent(Intent.ActionSend);
                intent.SetType("text/plain");
                intent.PutExtra(Intent.ExtraText, text);
                _activity.StartActivity(Intent.CreateChooser(intent, _activity.GetString(Resource.String.pro_share)));
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}
