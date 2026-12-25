using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using EdiabasLib;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Reads mileage, battery voltage and the oil service interval for the dashboard.
    /// The job names differ between control unit variants, so known jobs are tried first and
    /// otherwise the job list of the control unit (_JOBS) is searched.
    /// Every attempt is written to Log/ProVehicleData.txt to tune the job lists.
    /// </summary>
    public class ProVehicleData
    {
        public string Mileage { get; private set; }
        public string Battery { get; private set; }
        public string OilService { get; private set; }

        private readonly ProSession _session;
        private readonly VehicleProfile _profile;
        private readonly StringBuilder _log = new StringBuilder();
        private readonly Dictionary<string, List<string>> _jobListCache = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        private static readonly string[] MileageGroups = { "D_KOMBI", "G_KOMBI", "D_CAS", "D_MOTOR", "G_MOTOR", "D_DSC", "D_EGS" };
        private static readonly string[] MileageJobs = { "STATUS_GLOBAL_KM", "STATUS_KILOMETERSTAND", "KILOMETERSTAND_LESEN", "STATUS_KM_STAND", "STATUS_KILOMETER", "STATUS_GESAMTWEGSTRECKE", "STATUS_KM" };
        private static readonly Regex MileageJobRegex = new Regex(@"^STATUS_(?!.*WOCHEN).*(KILOMETER|KM_?STAND|WEGSTRECKE|GESAMT_?KM|GLOBAL_?KM|ABSOLUTER_GWSZ|_KM$)", RegexOptions.IgnoreCase);
        private static readonly Regex MileageResultRegex = new Regex(@"(KILOMETER|KM_?STAND|WEGSTRECKE|GWSZ_(RAM|EEPROM|CAS|WERT|ANZEIGE)|(^|_)KM(_|$))", RegexOptions.IgnoreCase);

        private static readonly string[] BatteryGroups = { "D_MOTOR", "G_MOTOR", "D_CAS", "D_KOMBI" };
        private static readonly Regex BatteryJobRegex = new Regex(@"^STATUS_.*(UBATT|BATTERIESPANNUNG|BORDNETZSPANNUNG|KL_?30)", RegexOptions.IgnoreCase);
        private static readonly Regex BatteryResultRegex = new Regex(@"(UBATT|BATTERIESPANNUNG|BORDNETZSPANNUNG|SPANNUNG_KL_?30|KL30_SPANNUNG)", RegexOptions.IgnoreCase);

        private static readonly string[] CbsGroups = { "D_KOMBI", "G_KOMBI", "D_MOTOR", "G_MOTOR" };
        private static readonly string[] CbsJobs = { "CBS_DATEN_LESEN", "STATUS_CBS_DATEN_LESEN", "CBS_INFO", "STATUS_CBS_INFO", "STATUS_CBS" };

        public ProVehicleData(ProSession session, VehicleProfile profile)
        {
            _session = session;
            _profile = profile;
        }

        public void ReadAll(ICollection<string> unreachableSgbds = null)
        {
            _log.AppendLine("Deep OBD vehicle data " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            _log.AppendLine(_profile?.Title + " " + _profile?.SubTitle);

            Battery = Safe("battery", () => ReadBattery(unreachableSgbds));
            Mileage = Safe("mileage", () => ReadMileage(unreachableSgbds));
            OilService = Safe("oil", () => ReadOilService(unreachableSgbds));
            _log.AppendLine(string.Format(CultureInfo.InvariantCulture, "=> mileage '{0}', battery '{1}', oil '{2}'", Mileage, Battery, OilService));
        }

        public void WriteLog(string appDataDir)
        {
            if (string.IsNullOrEmpty(appDataDir))
            {
                return;
            }

            try
            {
                string logDir = Path.Combine(appDataDir, "Log");
                Directory.CreateDirectory(logDir);
                File.WriteAllText(Path.Combine(logDir, "ProVehicleData.txt"), _log.ToString());
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private string Safe(string name, Func<string> func)
        {
            try
            {
                return func();
            }
            catch (Exception ex)
            {
                _log.AppendLine(name + " failed: " + ProSession.ShortError(ex));
                return null;
            }
        }

        private IEnumerable<VehicleProfile.EcuEntry> EcusForGroups(IEnumerable<string> groups, ICollection<string> unreachableSgbds)
        {
            List<VehicleProfile.EcuEntry> result = new List<VehicleProfile.EcuEntry>();
            if (_profile == null)
            {
                return result;
            }

            foreach (string group in groups)
            {
                VehicleProfile.EcuEntry ecu = _profile.FindByGroup(group);
                if (ecu == null || result.Contains(ecu))
                {
                    continue;
                }

                if (unreachableSgbds != null && unreachableSgbds.Contains(ecu.Sgbd))
                {
                    continue;
                }

                result.Add(ecu);
            }

            return result;
        }

        private List<string> JobList(string sgbd)
        {
            if (_jobListCache.TryGetValue(sgbd, out List<string> cached))
            {
                return cached;
            }

            List<string> jobs = new List<string>();
            try
            {
                List<Dictionary<string, EdiabasNet.ResultData>> results = _session.RunJob(sgbd, "_JOBS", string.Empty);
                foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
                {
                    string name = ProSession.GetString(resultDict, "JOBNAME");
                    if (!string.IsNullOrEmpty(name))
                    {
                        jobs.Add(name);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.AppendLine(sgbd + " _JOBS failed: " + ProSession.ShortError(ex));
            }

            _jobListCache[sgbd] = jobs;
            _log.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} jobs ({1}): {2}", sgbd, jobs.Count, string.Join(", ", jobs)));
            return jobs;
        }

        private List<Dictionary<string, EdiabasNet.ResultData>> Run(string sgbd, string job, string args)
        {
            List<Dictionary<string, EdiabasNet.ResultData>> results = _session.RunJob(sgbd, job, args);
            _log.Append(sgbd).Append(' ').Append(job).Append(' ').Append(args).Append(" -> ").AppendLine(ProSession.JobStatus(results));
            foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
            {
                foreach (KeyValuePair<string, EdiabasNet.ResultData> entry in resultDict)
                {
                    _log.Append("    ").Append(entry.Key).Append(" = ").AppendLine(ProSession.FormatValue(entry.Value));
                }

                _log.AppendLine("    --");
            }

            return results;
        }

        private string ReadMileage(ICollection<string> unreachableSgbds)
        {
            foreach (VehicleProfile.EcuEntry ecu in EcusForGroups(MileageGroups, unreachableSgbds))
            {
                List<string> jobs = JobList(ecu.Sgbd);
                List<string> candidates = MileageJobs.Where(x => jobs.Contains(x, StringComparer.OrdinalIgnoreCase)).ToList();
                candidates.AddRange(jobs.Where(x => MileageJobRegex.IsMatch(x) && !candidates.Contains(x, StringComparer.OrdinalIgnoreCase)));
                foreach (string job in candidates)
                {
                    List<Dictionary<string, EdiabasNet.ResultData>> results = Run(ecu.Sgbd, job, string.Empty);
                    if (!ProSession.IsJobOk(results))
                    {
                        continue;
                    }

                    double? km = FindNumber(results, MileageResultRegex, 1, 3000000);
                    if (km.HasValue)
                    {
                        return FormatKm(km.Value);
                    }
                }
            }

            return null;
        }

        public string ReadBattery(ICollection<string> unreachableSgbds = null)
        {
            double? adapterVoltage = _session.AdapterVoltage;
            _log.AppendLine("adapter voltage: " + (adapterVoltage?.ToString(CultureInfo.InvariantCulture) ?? "-"));
            if (adapterVoltage.HasValue && adapterVoltage.Value > 5.0 && adapterVoltage.Value < 20.0)
            {
                return FormatVolt(adapterVoltage.Value);
            }

            foreach (VehicleProfile.EcuEntry ecu in EcusForGroups(BatteryGroups, unreachableSgbds))
            {
                List<string> jobs = JobList(ecu.Sgbd);
                List<Tuple<string, string>> candidates = new List<Tuple<string, string>>();
                if (jobs.Contains("STATUS_UBATT", StringComparer.OrdinalIgnoreCase))
                {
                    candidates.Add(Tuple.Create("STATUS_UBATT", string.Empty));
                }

                if (jobs.Contains("STATUS_MESSWERTBLOCK_LESEN", StringComparer.OrdinalIgnoreCase))
                {
                    // measurement block of the MEV/MSV engine control units, IBATT = battery voltage
                    candidates.Add(Tuple.Create("STATUS_MESSWERTBLOCK_LESEN", "JA;IBATT"));
                    candidates.Add(Tuple.Create("STATUS_MESSWERTBLOCK_LESEN", "1;IBATT"));
                }

                candidates.AddRange(jobs.Where(x => BatteryJobRegex.IsMatch(x) && !string.Equals(x, "STATUS_UBATT", StringComparison.OrdinalIgnoreCase))
                    .Select(x => Tuple.Create(x, string.Empty)));

                foreach (Tuple<string, string> candidate in candidates)
                {
                    List<Dictionary<string, EdiabasNet.ResultData>> results = Run(ecu.Sgbd, candidate.Item1, candidate.Item2);
                    if (!ProSession.IsJobOk(results))
                    {
                        continue;
                    }

                    double? value = FindNumber(results, BatteryResultRegex, 1, 30000, true);
                    if (value.HasValue)
                    {
                        double volts = value.Value > 100 ? value.Value / 1000.0 : value.Value;
                        if (volts > 5.0 && volts < 20.0)
                        {
                            return FormatVolt(volts);
                        }
                    }
                }
            }

            return null;
        }

        private string ReadOilService(ICollection<string> unreachableSgbds)
        {
            foreach (VehicleProfile.EcuEntry ecu in EcusForGroups(CbsGroups, unreachableSgbds))
            {
                List<string> jobs = JobList(ecu.Sgbd);
                foreach (string job in CbsJobs.Where(x => jobs.Contains(x, StringComparer.OrdinalIgnoreCase)))
                {
                    List<Dictionary<string, EdiabasNet.ResultData>> results = Run(ecu.Sgbd, job, string.Empty);
                    if (!ProSession.IsJobOk(results))
                    {
                        continue;
                    }

                    string oil = ParseCbsOil(results);
                    if (!string.IsNullOrEmpty(oil))
                    {
                        return oil;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// The CBS jobs return one result set per service item, or one set with numbered results.
        /// The oil item is found by its text or name, then the remaining distance and the due date are taken.
        /// </summary>
        private static string ParseCbsOil(List<Dictionary<string, EdiabasNet.ResultData>> results)
        {
            foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
            {
                bool oilSet = resultDict.Any(x => x.Value.OpData is string text &&
                                                  (text.IndexOf("oel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                   text.IndexOf("öl", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                   text.IndexOf("oil", StringComparison.OrdinalIgnoreCase) >= 0));
                string prefix = string.Empty;
                if (!oilSet)
                {
                    // numbered results, e.g. CBS_OEL_RESTWEG_WERT
                    string oilKey = resultDict.Keys.FirstOrDefault(x => x.Contains("OEL", StringComparison.OrdinalIgnoreCase) && IsRemainingDistance(x));
                    if (oilKey == null)
                    {
                        continue;
                    }

                    prefix = "OEL";
                }

                string distance = null;
                string due = null;
                if (prefix.Length == 0)
                {   // CBS 4 record: RMMI_CBS_WERT remaining distance in RMMI_CBS_EINH units ("x 10 km"), ZIEL_MM/ZIEL_YY due date
                    double? remaining = ProSession.GetDouble(resultDict, "RMMI_CBS_WERT");
                    if (remaining.HasValue && remaining.Value > -32768 && remaining.Value < 100000)
                    {
                        double scale = 1;
                        Match scaleMatch = Regex.Match(ProSession.GetString(resultDict, "RMMI_CBS_EINH") ?? string.Empty, @"x\s*(\d+)", RegexOptions.IgnoreCase);
                        if (scaleMatch.Success && double.TryParse(scaleMatch.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out double factor))
                        {
                            scale = factor;
                        }

                        distance = FormatKm(remaining.Value * scale);
                    }

                    double? month = ProSession.GetDouble(resultDict, "ZIEL_MM_WERT");
                    double? year = ProSession.GetDouble(resultDict, "ZIEL_YY_WERT");
                    if (month is >= 1 and <= 12 && year is >= 0 and < 100)
                    {
                        due = string.Format(CultureInfo.InvariantCulture, "{0:00}/{1}", month.Value, 2000 + (int)year.Value);
                    }
                }

                foreach (KeyValuePair<string, EdiabasNet.ResultData> entry in resultDict)
                {
                    string key = entry.Key;
                    if (prefix.Length > 0 && !key.Contains(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (distance == null && IsRemainingDistance(key))
                    {
                        double? value = ProSession.GetDouble(resultDict, key);
                        if (value.HasValue && value.Value > -100000 && value.Value < 100000)
                        {
                            distance = FormatKm(value.Value);
                        }
                    }

                    if (due == null && (key.Contains("DATUM", StringComparison.OrdinalIgnoreCase) || key.Contains("FAELLIG", StringComparison.OrdinalIgnoreCase)) &&
                        key.EndsWith("_TEXT", StringComparison.OrdinalIgnoreCase))
                    {
                        due = ProSession.GetString(resultDict, key);
                    }
                }

                if (distance != null)
                {
                    return string.IsNullOrWhiteSpace(due) ? distance : distance + " · " + due.Trim();
                }
            }

            return null;
        }

        private static bool IsRemainingDistance(string key)
        {
            return (key.Contains("REST", StringComparison.OrdinalIgnoreCase) || key.Contains("RW", StringComparison.OrdinalIgnoreCase)) &&
                   (key.Contains("KM", StringComparison.OrdinalIgnoreCase) || key.Contains("WEG", StringComparison.OrdinalIgnoreCase) || key.Contains("STRECKE", StringComparison.OrdinalIgnoreCase)) &&
                   !key.EndsWith("_EINH", StringComparison.OrdinalIgnoreCase) && !key.EndsWith("_TEXT", StringComparison.OrdinalIgnoreCase);
        }

        private static double? FindNumber(List<Dictionary<string, EdiabasNet.ResultData>> results, Regex keyRegex, double min, double max, bool preferWert = false)
        {
            foreach (bool wertOnly in preferWert ? new[] { true, false } : new[] { false })
            {
                foreach (Dictionary<string, EdiabasNet.ResultData> resultDict in results)
                {
                    foreach (string key in resultDict.Keys)
                    {
                        if (!keyRegex.IsMatch(key) || key.EndsWith("_EINH", StringComparison.OrdinalIgnoreCase) || key.EndsWith("_TEXT", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (wertOnly && !key.EndsWith("_WERT", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        double? value = ProSession.GetDouble(resultDict, key);
                        if (value.HasValue && value.Value >= min && value.Value <= max)
                        {
                            return value.Value;
                        }
                    }
                }
            }

            return null;
        }

        public static string FormatKm(double km)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:#,0} km", km).Replace(",", " ");
        }

        private static string FormatVolt(double volts)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:0.0} V", volts);
        }
    }
}
