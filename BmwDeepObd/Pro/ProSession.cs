using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using EdiabasLib;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Owns one EDIABAS instance for a Pro screen. All job methods are blocking and must run on a worker thread.
    /// </summary>
    public class ProSession : IDisposable
    {
        private readonly ActivityCommon _activityCommon;
        private readonly ProCommon.CommSettings _settings;
        private readonly object _lock = new object();
        private EdiabasNet _ediabas;
        private volatile bool _abort;
        private bool _disposed;

        public ProSession(ActivityCommon activityCommon, ProCommon.CommSettings settings)
        {
            _activityCommon = activityCommon;
            _settings = settings;
            _activityCommon.SelectedInterface = settings.Interface;
            _activityCommon.SelectedEnetIp = settings.EnetIp;
            _activityCommon.SelectedElmWifiIp = settings.ElmWifiIp;
            _activityCommon.SelectedDeepObdWifiIp = settings.DeepObdWifiIp;
            _activityCommon.SetPreferredNetworkInterface();
        }

        public bool IsInterfaceSelected => _settings.Interface != ActivityCommon.InterfaceType.None;

        public void Abort()
        {
            _abort = true;
            try
            {
                _ediabas?.EdInterfaceClass?.TransmitCancel(true);
            }
            catch (Exception)
            {
                // ignored
            }
        }

        private void Open()
        {
            if (_disposed)
            {   // never reopen the adapter after the screen has been closed
                throw new ObjectDisposedException(nameof(ProSession));
            }

            if (_ediabas != null)
            {
                return;
            }

            _ediabas = new EdiabasNet
            {
                EdInterfaceClass = _activityCommon.GetEdiabasInterfaceClass(),
                AbortJobFunc = () => _abort
            };
            _ediabas.SetConfigProperty("EcuPath", _settings.EcuDir);
            string simulationDir = _settings.Interface == ActivityCommon.InterfaceType.Simulation ? _settings.SimulationDir : null;
            EdiabasUtils.SetEdiabasConfigProperties(_ediabas, null, simulationDir);
            _activityCommon.SetEdiabasInterface(_ediabas, _settings.DeviceAddress, _settings.AppDataDir);
        }

        /// <summary>
        /// Allows jobs again after Abort, for a screen that starts a new run with the same session.
        /// </summary>
        public void ResetAbort()
        {
        }

        private void Resolve(string sgbd)
        {
            Open();
            if (_abort)
            {   // an abort stays in effect until ResetAbort: loops over several modules must not go on
                throw new OperationCanceledException();
            }

            _ediabas.EdInterfaceClass.TransmitCancel(false);
            EdiabasUtils.ResolveSgbdFile(_ediabas, sgbd);
        }

        public bool HasJob(string sgbd, string job)
        {
            lock (_lock)
            {
                Resolve(sgbd);
                try
                {
                    return JobNames().Contains(job);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception)
                {   // an optional job: a failing job list must not discard results already read
                    return false;
                }
            }
        }

        /// <summary>
        /// Jobs of the resolved SGBD, read with _JOBS. Resolving through a group file only sets the variant name, the variant
        /// file is loaded with the next job, so IsJobExisting would still see the group file. _JOBS loads the variant and
        /// also lists the jobs it takes over from its base SGBD.
        /// </summary>
        private HashSet<string> JobNames()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool noInit = _ediabas.NoInitForVJobs;
            try
            {
                _ediabas.ArgString = "ALL";
                _ediabas.ArgBinaryStd = null;
                _ediabas.ResultsRequests = string.Empty;
                _ediabas.NoInitForVJobs = true;
                _ediabas.ExecuteJob("_JOBS");
                foreach (Dictionary<string, EdiabasNet.ResultData> resultSet in (_ediabas.ResultSets ?? new List<Dictionary<string, EdiabasNet.ResultData>>()).Skip(1))
                {
                    string name = GetString(resultSet, "JOBNAME");
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        names.Add(name.Trim());
                    }
                }
            }
            finally
            {
                _ediabas.NoInitForVJobs = noInit;
            }

            return names;
        }

        /// <summary>
        /// Resolves the control unit once and returns the jobs (upper case) that its SGBD does not offer.
        /// The variant is the SGBD the control unit was identified as.
        /// </summary>
        public HashSet<string> GetMissingJobs(string sgbd, IEnumerable<string> jobs, out string variant)
        {
            lock (_lock)
            {
                Resolve(sgbd);
                HashSet<string> jobNames = JobNames();
                variant = System.IO.Path.GetFileNameWithoutExtension(_ediabas.SgbdFileName ?? sgbd);
                HashSet<string> missing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string job in jobs.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (_abort)
                    {
                        throw new OperationCanceledException();
                    }

                    if (!jobNames.Contains(job.Trim()))
                    {
                        missing.Add(job.Trim().ToUpperInvariant());
                    }
                }

                return missing;
            }
        }

        /// <summary>
        /// Number of arguments the SGBD declares for a job (-1 if unknown).
        /// </summary>
        public int GetJobArgCount(string sgbd, string job)
        {
            lock (_lock)
            {
                Resolve(sgbd);
                bool noInit = _ediabas.NoInitForVJobs;
                try
                {
                    _ediabas.ArgString = job;
                    _ediabas.ArgBinaryStd = null;
                    _ediabas.ResultsRequests = string.Empty;
                    _ediabas.NoInitForVJobs = true;
                    _ediabas.ExecuteJob("_ARGUMENTS");
                    List<Dictionary<string, EdiabasNet.ResultData>> resultSets = _ediabas.ResultSets;
                    if (resultSets == null)
                    {
                        return -1;
                    }

                    return resultSets.Skip(1).Count(x => x.TryGetValue("ARG", out EdiabasNet.ResultData resultData) &&
                                                         resultData.OpData is string arg && !string.IsNullOrWhiteSpace(arg));
                }
                catch (Exception)
                {
                    return -1;
                }
                finally
                {
                    _ediabas.NoInitForVJobs = noInit;
                }
            }
        }

        public List<Dictionary<string, EdiabasNet.ResultData>> RunJob(string sgbd, string job, string args)
        {
            lock (_lock)
            {
                Resolve(sgbd);
                _ediabas.ArgString = args ?? string.Empty;
                _ediabas.ArgBinaryStd = null;
                _ediabas.ResultsRequests = string.Empty;
                _ediabas.ExecuteJob(job);
                return new List<Dictionary<string, EdiabasNet.ResultData>>(_ediabas.ResultSets ?? new List<Dictionary<string, EdiabasNet.ResultData>>());
            }
        }

        /// <summary>
        /// Voltage reported by the adapter itself, if the adapter supports it.
        /// </summary>
        public double? AdapterVoltage
        {
            get
            {
                lock (_lock)
                {
                    try
                    {
                        return _ediabas?.EdInterfaceClass?.AdapterVoltage;
                    }
                    catch (Exception)
                    {
                        return null;
                    }
                }
            }
        }

        /// <summary>
        /// First line of an EDIABAS error, readable for the user.
        /// </summary>
        public static string ShortError(Exception ex)
        {
            string text = EdiabasNet.GetExceptionText(ex) ?? ex.Message ?? string.Empty;
            string firstLine = text.Split('\n')[0].Trim();
            if (firstLine.Contains("IFH_0018") || firstLine.Contains("IFH_0019") || firstLine.Contains("IFH_0056"))
            {
                return string.Format(Android.App.Application.Context.GetString(Resource.String.pro_err_adapter_unreachable), firstLine.Replace("Error occurred: ", string.Empty));
            }

            if (firstLine.Contains("IFH_0009") || firstLine.Contains("IFH_0010"))
            {
                return string.Format(Android.App.Application.Context.GetString(Resource.String.pro_err_no_response), firstLine.Replace("Error occurred: ", string.Empty));
            }

            return firstLine;
        }

        public static string JobStatus(List<Dictionary<string, EdiabasNet.ResultData>> resultSets)
        {
            if (resultSets == null)
            {
                return null;
            }

            for (int i = resultSets.Count - 1; i >= 0; i--)
            {
                string status = GetString(resultSets[i], "JOB_STATUS");
                if (status != null)
                {
                    return status;
                }
            }

            return null;
        }

        public static bool IsJobOk(List<Dictionary<string, EdiabasNet.ResultData>> resultSets)
        {
            string status = JobStatus(resultSets);
            return status != null && status.Trim().Equals("OKAY", StringComparison.OrdinalIgnoreCase);
        }

        public static string GetString(Dictionary<string, EdiabasNet.ResultData> resultDict, string name)
        {
            if (resultDict == null || !resultDict.TryGetValue(name, out EdiabasNet.ResultData resultData))
            {
                return null;
            }

            return FormatValue(resultData);
        }

        public static long? GetLong(Dictionary<string, EdiabasNet.ResultData> resultDict, string name)
        {
            if (resultDict == null || !resultDict.TryGetValue(name, out EdiabasNet.ResultData resultData))
            {
                return null;
            }

            if (resultData.OpData is long longValue)
            {
                return longValue;
            }

            return null;
        }

        public static double? GetDouble(Dictionary<string, EdiabasNet.ResultData> resultDict, string name)
        {
            if (resultDict == null || !resultDict.TryGetValue(name, out EdiabasNet.ResultData resultData))
            {
                return null;
            }

            switch (resultData.OpData)
            {
                case double doubleValue:
                    return doubleValue;

                case long longValue:
                    return longValue;

                case string stringValue:
                    if (double.TryParse(stringValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
                    {
                        return parsed;
                    }
                    break;
            }

            return null;
        }

        public static string FormatValue(EdiabasNet.ResultData resultData)
        {
            switch (resultData.OpData)
            {
                case string stringValue:
                    return stringValue;

                case long longValue:
                    return longValue.ToString(CultureInfo.InvariantCulture);

                case double doubleValue:
                    return doubleValue.ToString("0.###", CultureInfo.InvariantCulture);

                case byte[] byteValue:
                    return BitConverter.ToString(byteValue).Replace("-", " ");
            }

            return resultData.OpData?.ToString() ?? string.Empty;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Abort();
            lock (_lock)
            {
                try
                {
                    _ediabas?.Dispose();
                }
                catch (Exception)
                {
                    // ignored
                }

                _ediabas = null;
            }
        }
    }
}
