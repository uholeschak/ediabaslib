using Android.Content;
using Android.Util;
using BmwFileReader;
using EdiabasLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
// ReSharper disable StringLiteralTypo

// ReSharper disable CanBeReplacedWithTryCastAndCheckForNull

namespace BmwDeepObd
{
    public class EdiabasThread : IDisposable
    {
        public enum UpdateState
        {
            Init,
            Error,
            DetectVehicle,
            ReadErrors,
            Connected
        }

        public class EdiabasErrorReport
        {
            public EdiabasErrorReport(string ecuName, string sgbd, string sgbdResolved, string vagDataFileName, string vagUdsFileName, bool readIs, bool isValid, bool isVisible, Dictionary<string, EdiabasNet.ResultData> errorDict = null, List<Dictionary<string, EdiabasNet.ResultData>> errorDetailSet = null, string exceptionText = null)
            {
                EcuName = ecuName;
                Sgbd = sgbd;
                SgbdResolved = sgbdResolved;
                VagDataFileName = vagDataFileName;
                VagUdsFileName = vagUdsFileName;
                ReadIs = readIs;
                IsValid = isValid;
                IsVisible = isVisible;
                ErrorDict = errorDict;
                ErrorDetailSet = errorDetailSet;
                ExceptionText = exceptionText;
                EcuVariant = null;
                LifeStartDate = null;
            }

            public string EcuName { get; }

            public string Sgbd { get; }

            public string SgbdResolved { get; }

            public string VagDataFileName { get; }

            public string VagUdsFileName { get; }

            public bool ReadIs { get; }

            public bool IsValid { get; }

            public bool IsVisible { get; }

            public Dictionary<string, EdiabasNet.ResultData> ErrorDict { get; }

            public List<Dictionary<string, EdiabasNet.ResultData>> ErrorDetailSet { get; }

            public string ExceptionText { get; }

            public EcuFunctionStructs.EcuVariant EcuVariant { get; set; }

            public DateTime? LifeStartDate { get; set; }
        }

        public class EdiabasErrorShadowReport : EdiabasErrorReport
        {
            public EdiabasErrorShadowReport(string ecuName, string sgbd, string sgbdResolved, Dictionary<string, EdiabasNet.ResultData> errorDict) :
                base(ecuName, sgbd, sgbdResolved, null, null, false, true, true, errorDict)
            {
            }
        }

        public class EdiabasErrorReportReset : EdiabasErrorReport
        {
            public enum ErrorRestState
            {
                Undefined,
                Ok,
                Failed,
                Condition
            }

            public EdiabasErrorReportReset(string ecuName, string sgbd, string sgbdResolved, string vagDataFileName, string vagUdsFileName, bool resetIs, ErrorRestState resetState) :
                base(ecuName, sgbd, sgbdResolved, vagDataFileName, vagUdsFileName, resetIs, true, true)
            {
                ResetState = resetState;
            }

            public void Reset()
            {
                ResetState = ErrorRestState.Undefined;
            }

            public ErrorRestState ResetState { get; private set; }
        }

        public class EcuFunctionResult : EdiabasNet.ResultData
        {
            public EcuFunctionResult(EcuFunctionStructs.EcuFixedFuncStruct ecuFixedFuncStruct, EcuFunctionStructs.EcuJob ecuJob, EcuFunctionStructs.EcuJobResult ecuJobResult, EdiabasNet.ResultData resultData,
                string resultString, double? resultValue) :
                base(resultData.ResType, resultData.Name, resultData.OpData)
            {
                EcuFixedFuncStruct = ecuFixedFuncStruct;
                EcuJob = ecuJob;
                EcuJobResult = ecuJobResult;
                ResultString = resultString;
                ResultValue = resultValue;
            }

            public EcuFunctionStructs.EcuFixedFuncStruct EcuFixedFuncStruct { get; }

            public EcuFunctionStructs.EcuJob EcuJob { get; }

            public EcuFunctionStructs.EcuJobResult EcuJobResult { get; }

            public string ResultString { get; }

            public double? ResultValue { get; }
        }

        [DataContract]
        private class BroadcastItem
        {
            [DataMember]
            internal string Name;

            [DataMember]
            internal string Result;

            [DataMember]
            internal string Value;
        }

        [DataContract]
        private class BroadcastFrame
        {
            public BroadcastFrame()
            {
                ObdData = new List<BroadcastItem>();
            }

            [DataMember]
            internal string PageName;

            [DataMember]
            internal List<BroadcastItem> ObdData;
        }

        private class EnvCondResultInfo
        {
            public EnvCondResultInfo(string result, string unit = null, int? resourceId = null, int? minLength = null, double? minValue = null, bool? convertDate = false)
            {
                Result = result;
                Unit = unit;
                ResourceId = resourceId;
                MinLength = minLength;
                MinValue = minValue;
                ConvertDate = convertDate;
            }

            public string Result { get; }

            public string Unit { get; }

            public int? ResourceId { get; }

            public int? MinLength { get; }

            public double? MinValue { get; }

            public bool? ConvertDate { get; }
        }

        private class EnvCondDetailInfo
        {
            public EnvCondDetailInfo(string name, string value)
            {
                Name = name;
                ValueList = new List<string> { value };
                Index = null;
            }

            public string Name { get; }

            public List<string> ValueList { get; }

            public int? Index { get; set; }
        }

        private class LogInfo
        {
            public LogInfo(string info)
            {
                Info = info;
            }

            public LogInfo(string format, params object[] args)
            {
                Format = format;
                Args = args;
            }

            public string Info { get; }

            public string Format { get; }

            public object[] Args { get; }
        }

        public delegate void DataUpdatedEventHandler(object sender, EventArgs e);
        public event DataUpdatedEventHandler DataUpdated;
        public delegate void PageChangedEventHandler(object sender, EventArgs e);
        public event PageChangedEventHandler PageChanged;

        public delegate void AutoTourRoundEventHandler(object sender, EventArgs e);
        public event AutoTourRoundEventHandler AutoTourRoundCompleted;
        public event AutoTourRoundEventHandler AutoTourConnectionLost;

        private readonly HashSet<JobReader.PageInfo> _autoTourDonePages = new HashSet<JobReader.PageInfo>();
        private readonly HashSet<JobReader.PageInfo> _autoTourFailedPages = new HashSet<JobReader.PageInfo>();
        private JobReader.PageInfo _autoTourPage;
        private int _autoTourSession;
        private long _autoTourPageStart;
        private bool _autoTourCycleIncomplete;
        private int _autoTourJobErrorStreak;
        private int _autoTourRequestFailStreak;
        private int _autoTourConnectFailCount;
        private bool _autoTourConnectionLostPending;
        private readonly Dictionary<JobReader.PageInfo, Dictionary<JobReader.JobInfo, int>> _autoTourJobFailCount = new Dictionary<JobReader.PageInfo, Dictionary<JobReader.JobInfo, int>>();
        private bool _autoTourPartialLogged;
        private int _autoTourPageCycles;
        private volatile int _autoTourPageNumber;
        private volatile int _autoTourPageTotal;
        private volatile int _autoTourValueNumber;
        private volatile int _autoTourValueTotal;
        private volatile int _autoTourCycleTarget = 1;
        // values of the running job within the page, for the progress of jobs with many data identifiers
        private volatile int _autoTourJobValueStart;
        private volatile int _autoTourJobValueEnd;
        // work of the running page and of its running job, the progress bar follows the number of requests and not the number of values
        private volatile int _autoTourWorkNumber;
        private volatile int _autoTourWorkTotal;
        private volatile int _autoTourJobWorkStart;
        private volatile int _autoTourJobWorkEnd;
        // work of the pages of the round that are finished and the work of all pages of the round
        private volatile int _autoTourRoundWorkBefore;
        private volatile int _autoTourRoundWorkTotal;
        // set by the UI when a tour is started: the cycle that is running is stopped and not used
        private volatile bool _autoTourAbortCycle;
        private readonly Dictionary<JobReader.PageInfo, int[]> _autoTourValueStarts = new Dictionary<JobReader.PageInfo, int[]>();
        private readonly Dictionary<JobReader.PageInfo, int[]> _autoTourWorkStarts = new Dictionary<JobReader.PageInfo, int[]>();
        private readonly Dictionary<JobReader.PageInfo, string> _autoTourIncompleteInfo = new Dictionary<JobReader.PageInfo, string>();

        public int AutoTourRounds { get; private set; }
        public int AutoTourLastRoundOk { get; private set; }
        public int AutoTourLastRoundFailed { get; private set; }
        public bool AutoTourFinished { get; private set; }
        // false until the worker has processed the start of the current tour, the counters still belong to the last tour
        public bool AutoTourSessionStarted => _autoTourSession == ActivityCommon.AutoTourSession;
        // progress of the tour, updated by the worker thread and polled by the UI
        public int AutoTourPageNumber => _autoTourPageNumber;
        public int AutoTourPageTotal => _autoTourPageTotal;
        // page of the tour that was active, when the connection to the adapter was lost
        public int AutoTourLostPageNumber { get; private set; }
        public int AutoTourLostPageTotal { get; private set; }
        public int AutoTourValueNumber => _autoTourValueNumber;
        public int AutoTourValueTotal => _autoTourValueTotal;
        public int AutoTourWorkNumber => _autoTourWorkNumber;
        public int AutoTourWorkTotal => _autoTourWorkTotal;
        public int AutoTourRoundWorkBefore => _autoTourRoundWorkBefore;
        public int AutoTourRoundWorkTotal => _autoTourRoundWorkTotal;
        public int AutoTourCycleTarget => _autoTourCycleTarget;
        public int AutoTourCyclesDone => _autoTourPageCycles;
        public List<string> AutoTourIncompletePages { get; private set; } = new List<string>();
        public List<string> AutoTourFailedJobPages { get; private set; } = new List<string>();
        public delegate void ThreadTerminatedEventHandler(object sender, EventArgs e);
        public event ThreadTerminatedEventHandler ThreadTerminated;
        public delegate Tuple<string, string> TranslateDelegate(Tuple<string, string> tupleText, ref List<string> transList);

        public Context ActiveContext
        {
            get
            {
                lock (DataLock)
                {
                    return _context;
                }
            }
            set
            {
                lock (DataLock)
                {
                    _context = value;
                }
            }
        }

        private JobReader.PageInfo _jobPageInfo;
        public JobReader.PageInfo JobPageInfo
        {
            get => _jobPageInfo;
            set
            {
                if (value == null)
                {
                    return;
                }

                bool changed = _jobPageInfo != value;
                if (changed)
                {
                    CommActive = !value.JobActivate;
                    _jobPageInfo = value;
                    PageChangedEvent();
                }
            }
        }

        public bool CommActive
        {
            get;
            set;
        }

        public bool Connected
        {
            get;
            private set;
        }

        public List<EdiabasErrorReport> EdiabasErrorReportList
        {
            get;
            private set;
        }

        public MultiMap<string, EdiabasNet.ResultData> EdiabasResultDict
        {
            get;
            private set;
        }

        public string EdiabasErrorMessage
        {
            get;
            private set;
        }

        public UpdateState UpdateProgressState
        {
            get;
            private set;
        }

        public int UpdateProgress
        {
            get;
            private set;
        }

        public JobReader.PageInfo ResultPageInfo
        {
            get;
            private set;
        }

        public List<string> ErrorResetList { get; set; }
        public string ErrorResetSgbdFunc { get; set; }
        public bool ErrorResetActive { get; private set; }
        public double? BatteryVoltage { get; private set; }
        public byte[] AdapterSerial { get; private set; }

        public EdiabasNet Ediabas { get; private set; }

        public DetectVehicleBmw DetectVehicleBmw
        {
            get => _detectVehicleBmw;
        }

#if DEBUG
        private static readonly string Tag = typeof(EdiabasThread).FullName;
#endif
        public static readonly Object DataLock = new Object();
        public const int UdsFuncAddr = 0x7DF;
        private const char DataLogSeparator = '\t';
        public const int UpdateDisplayDelay = 200;
        public const string NotificationBroadcastInfo = ActivityCommon.AppNameSpace + ".Notification.Info";
        public static readonly Tuple<string, bool>[] ErrorFaultModeResultList =
        {
            new Tuple<string, bool>("F_VORHANDEN_NR", false),
            new Tuple<string, bool>("F_SYMPTOM_NR", false),
            new Tuple<string, bool>("F_FEHLERKLASSE_NR", true),
            new Tuple<string, bool>("F_WARNUNG_NR", true),
        };

        private static readonly EnvCondResultInfo[] ErrorEnvCondResultList =
        {
            new EnvCondResultInfo("F_HFK", null, Resource.String.error_env_frequency),
            new EnvCondResultInfo("F_PCODE_STRING", null, null, 4),
            new EnvCondResultInfo("F_HLZ"),
            new EnvCondResultInfo("F_LZ", null, Resource.String.error_env_log_count),
            new EnvCondResultInfo("F_SAE_CODE_STRING", null, null, 4),
            new EnvCondResultInfo("F_PCODE", null, Resource.String.error_env_pcode),
            new EnvCondResultInfo("F_CODE"),
            new EnvCondResultInfo("F_EREIGNIS_DTC"),
            new EnvCondResultInfo("F_UW_KM", "km", Resource.String.error_env_km, null, 1),
            new EnvCondResultInfo("F_UW_ZEIT", "s", Resource.String.error_env_time, null, 1, true),
        };

        public static readonly Tuple<string, string>[] SpecialInfoResetJobs =
        {
            new Tuple<string, string>("IS_LOESCHEN_TMS", "0x01"),
            new Tuple<string, string>("IS_LOESCHEN_TMS", "0x02"),
            new Tuple<string, string>("IS_LOESCHEN_TMS_L_LEAR", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_TMS_R_LEAR", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_L_LEAR", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_R_LEAR", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_L", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_R", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_L_LEAR", string.Empty),
            new Tuple<string, string>("IS_LOESCHEN_SMC_R_LEAR", string.Empty),
            new Tuple<string, string>("STEUERN_ZFS_LOESCHEN", string.Empty),
        };

        private readonly string _resourceDatalogDate;
        private bool _disposed;
        private Context _context;
        private volatile bool _stopThread;
        private bool _threadRunning;
        private Thread _workerThread;
        private DetectVehicleBmw _detectVehicleBmw;
        private RuleEvalBmw _ruleEvalBmw;
        private Queue<LogInfo> _logQueue = new Queue<LogInfo>();
        private object _logQueueLock = new object();
        private bool _ediabasInitReq;
        private bool _ediabasJobAbort;
        private JobReader.PageInfo _lastPageInfo;
        private long? _lastUpdateTime;
        private string _ecuPath;
        private string _vagPath;
        private string _bmwPath;
        private string _logDir;
        private bool _appendLog;
        private bool _backupLog;
        private StreamWriter _swDataLog;

        public EdiabasThread(string ecuPath, ActivityCommon activityCommon, Context context)
        {
            _resourceDatalogDate = context.GetString(Resource.String.datalog_date);
            _context = context;
            _stopThread = false;
            _threadRunning = false;
            _workerThread = null;
            _ruleEvalBmw = new RuleEvalBmw();
            Ediabas = new EdiabasNet
            {
                EdInterfaceClass = activityCommon.GetEdiabasInterfaceClass(),
                AbortJobFunc = AbortEdiabasJob
            };
            Ediabas.SetConfigProperty("EcuPath", ecuPath);

            InitProperties(null);
        }

        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!_disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if (disposing)
                {
                    ProcessLogQueue();

                    _detectVehicleBmw = null;
                    // Dispose managed resources.
                    Ediabas.Dispose();
                    Ediabas = null;
                    CloseDataLog();
                }

                // Note disposing has been done.
                _disposed = true;
            }
        }

        public bool StartThread(string portName, object connectParameter, JobReader.PageInfo pageInfo, bool commActive, ActivityCommon.InstanceDataCommon instanceData)
        {
            if (_workerThread != null)
            {
                return false;
            }

            if (instanceData == null)
            {
                return false;
            }

            try
            {
                _stopThread = false;
                string simulationPath = string.Empty;
                if (string.Compare(portName, EdInterfaceBase.PortIdSimulation, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    simulationPath = instanceData.SimulationPath;
                }

                if (Ediabas.EdInterfaceClass is EdInterfaceObd edInterfaceObd)
                {
                    edInterfaceObd.UdsDtcStatusOverride = ActivityCommon.UdsDtcStatusOverride;
                    edInterfaceObd.ComPort = portName;
                }
                else if (Ediabas.EdInterfaceClass is EdInterfaceEnet edInterfaceEnet)
                {
                    if (!string.IsNullOrEmpty(portName))
                    {
                        edInterfaceEnet.RemoteHost = portName;
                    }

                    EdiabasUtils.SetDoIpSslProperties(edInterfaceEnet, instanceData.AppDataPath);
                }

                Ediabas.CloseSgbd();
                Ediabas.EdInterfaceClass.ConnectParameter = connectParameter;
                EdiabasUtils.SetEdiabasConfigProperties(Ediabas, instanceData.TraceDir, simulationPath, instanceData.TraceAppend);
                CloseDataLog();

                CommActive = commActive;
                JobPageInfo = pageInfo;
                _lastPageInfo = null;
                _lastUpdateTime = null;
                _ecuPath = instanceData.EcuPath;
                _vagPath = instanceData.VagPath;
                _bmwPath = instanceData.BmwPath;
                _logDir = instanceData.DataLogDir;
                _appendLog = instanceData.DataLogAppend;
                _backupLog = instanceData.DataLogBackup;
                _detectVehicleBmw = null;
                InitProperties(null);
                _ruleEvalBmw.SetEvalProperties(null, null);
                _workerThread = new Thread(ThreadFunc)
                {
                    Priority = ThreadPriority.Normal
                };
                _threadRunning = true;
                _workerThread.Start();
                SendActionBroadcast("connect");
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public void StopThread(bool wait)
        {
            if (_workerThread != null)
            {
                _stopThread = true;
                if (wait)
                {
                    SendActionBroadcast("disconnect");
                    _workerThread.Join();
                    _workerThread = null;
                }
            }
        }

        public bool ThreadRunning()
        {
            if (_workerThread == null) return false;
            return _threadRunning;
        }

        public bool ThreadStopping()
        {
            if (_workerThread == null) return false;
            return _stopThread;
        }

        public long GetResponseCount()
        {
            if (Ediabas?.EdInterfaceClass == null)
            {
                return 0;
            }

            return Ediabas.EdInterfaceClass.ResponseCount;
        }

        // ReSharper disable once UnusedMethodReturnValue.Local
        private bool OpenDataLog(JobReader.PageInfo pageInfo)
        {
            if (_swDataLog == null && pageInfo != null && !string.IsNullOrEmpty(_logDir) && !string.IsNullOrEmpty(pageInfo.LogFile))
            {
                try
                {
                    FileMode fileMode;
                    string logFileName = pageInfo.LogFile;
                    logFileName = logFileName.Replace("{D}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss", CultureInfo.InvariantCulture));

                    // header line
                    StringBuilder sbLog = new StringBuilder();
                    sbLog.Append(_resourceDatalogDate);
                    foreach (JobReader.DisplayInfo displayInfo in pageInfo.DisplayList)
                    {
                        if (!string.IsNullOrEmpty(displayInfo.LogTag))
                        {
                            sbLog.Append(DataLogSeparator);
                            sbLog.Append(displayInfo.LogTag.Replace(DataLogSeparator, ' '));
                        }
                    }
                    string headerLine = sbLog.ToString();

                    string fileName = Path.Combine(_logDir, logFileName);
                    if (File.Exists(fileName))
                    {
                        JobReader jobReader = ActivityCommon.JobReader;
                        fileMode = (_appendLog || jobReader.AppendLog) ? FileMode.Append : FileMode.Create;
                        if (fileMode == FileMode.Append && _backupLog && !IsLogHeaderMatching(fileName, headerLine))
                        {
                            // the columns have changed (optional setting), keep the old log as backup and start a new file
                            if (BackupLogFile(fileName))
                            {
                                fileMode = FileMode.Create;
                            }
                        }
                    }
                    else
                    {
                        fileMode = FileMode.Create;
                    }

                    bool createBom = fileMode == FileMode.Create;
                    _swDataLog = new StreamWriter(new FileStream(fileName, fileMode, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(createBom));
                    if (fileMode == FileMode.Create)
                    {
                        // add header
                        try
                        {
                            _swDataLog.Write(headerLine + "\r\n");
                        }
                        catch (Exception)
                        {
                            return false;
                        }
                    }
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks if the first line of an existing log file is the expected header.
        /// Returns true if the file could not be checked or is empty, so it is appended as before.
        /// </summary>
        private static bool IsLogHeaderMatching(string fileName, string headerLine)
        {
            try
            {
                using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Length == 0)
                    {
                        return true;
                    }

                    using (StreamReader sr = new StreamReader(fs, new UTF8Encoding(false), true))
                    {
                        string firstLine = sr.ReadLine();
                        if (firstLine == null)
                        {
                            return true;
                        }
                        return string.Compare(firstLine.TrimStart('\uFEFF'), headerLine, StringComparison.Ordinal) == 0;
                    }
                }
            }
            catch (Exception)
            {
                return true;
            }
        }

        /// <summary>
        /// Renames a log file to name.log.bak, name.log.1.bak, name.log.2.bak ... (the first free name).
        /// </summary>
        private static bool BackupLogFile(string fileName)
        {
            try
            {
                string backupName = fileName + ".bak";
                for (int index = 1; File.Exists(backupName) && index < 10000; index++)
                {
                    backupName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.bak", fileName, index);
                }

                if (File.Exists(backupName))
                {
                    return false;
                }

                File.Move(fileName, backupName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void CloseDataLog()
        {
            if (_swDataLog != null)
            {
                _swDataLog.Dispose();
                _swDataLog = null;
            }
        }

        public string FormatResult(JobReader.PageInfo pageInfo, JobReader.DisplayInfo displayInfo, MultiMap<string, EdiabasNet.ResultData> resultDict)
        {
            string result = EdiabasUtils.FormatResult(Ediabas, pageInfo, displayInfo, resultDict, out Android.Graphics.Color? _, out double? _);
            if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
            {
                if (ActivityCommon.VagUdsActive && !string.IsNullOrEmpty(pageInfo.JobsInfo.VagUdsFileName))
                {
                    string udsFileName = Path.Combine(_vagPath, pageInfo.JobsInfo.VagUdsFileName);
                    string resultUds = EdiabasUtils.FormatResultVagUds(udsFileName, pageInfo, displayInfo, resultDict, out double? _);
                    if (!string.IsNullOrEmpty(resultUds))
                    {
                        result = resultUds;
                    }
                }
            }
            else
            {
                string resultEcuFunc = EdiabasUtils.FormatResultEcuFunction(pageInfo, displayInfo, resultDict, out double? _);
                if (!string.IsNullOrEmpty(resultEcuFunc))
                {
                    result = resultEcuFunc;
                }
            }
            return result;
        }

        public string GenerateErrorMessage(Context context, ActivityCommon activityCommon, JobReader.PageInfo pageInfo, EdiabasErrorReport errorReport, int errorIndex, MethodInfo formatErrorResult,
            ref List<string> translationList, TranslateDelegate translateFunc, ref List<ActivityCommon.VagDtcEntry> dtcList)
        {
            StringBuilder srMessage = new StringBuilder();
            string language = activityCommon.GetCurrentLanguage();
            bool shadow = errorReport is EdiabasErrorShadowReport;
            string ecuTitle = ActivityMain.GetPageString(pageInfo, errorReport.EcuName);
            EcuFunctionStructs.EcuVariant ecuVariant = errorReport.EcuVariant;
            if (ecuVariant != null)
            {
                string title = ecuVariant.Title?.GetTitle(language);
                if (!string.IsNullOrEmpty(title))
                {
                    if (!string.IsNullOrEmpty(ecuTitle))
                    {
                        ecuTitle += " (" + title + ")";
                    }
                    else
                    {
                        ecuTitle = title;
                    }
                }
            }

            srMessage.Append(ecuTitle);
            srMessage.Append(": ");

            if (errorReport.ErrorDict == null)
            {
                srMessage.Append(context.GetString(Resource.String.error_no_response));
            }
            else
            {
                if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
                {
                    Int64 errorCode = 0;
                    if (errorReport.ErrorDict.TryGetValue("FNR_WERT", out EdiabasNet.ResultData resultData))
                    {
                        if (resultData.OpData is Int64)
                        {
                            errorCode = (Int64)resultData.OpData;
                        }
                    }

                    byte[] ecuResponse1 = null;
                    List<byte[]> ecuResponseList = new List<byte[]>();
                    foreach (string key in errorReport.ErrorDict.Keys)
                    {
                        if (key.StartsWith("ECU_RESPONSE", StringComparison.OrdinalIgnoreCase))
                        {
                            if (errorReport.ErrorDict.TryGetValue(key, out resultData))
                            {
                                if (resultData.OpData.GetType() == typeof(byte[]))
                                {
                                    if (string.Compare(key, "ECU_RESPONSE1", StringComparison.OrdinalIgnoreCase) == 0)
                                    {
                                        ecuResponse1 = (byte[])resultData.OpData;
                                    }
                                    else
                                    {
                                        ecuResponseList.Add((byte[])resultData.OpData);
                                    }
                                }
                            }
                        }
                    }

                    List<long> errorTypeList = new List<long>();
                    for (int i = 0; i < 1000; i++)
                    {
                        if (!errorReport.ErrorDict.TryGetValue(string.Format(CultureInfo.InvariantCulture, "FART{0}_WERT", i + 1), out resultData))
                        {
                            break;
                        }
                        if (!(resultData.OpData is Int64))
                        {
                            break;
                        }
                        Int64 errorType = (Int64)resultData.OpData;
                        errorTypeList.Add(errorType);
                    }
                    bool kwp1281 = false;
                    bool uds = false;
                    bool saeMode = false;
                    bool saeDetail = false;
                    if (errorReport.ErrorDict.TryGetValue("OBJECT", out resultData))
                    {
                        // ReSharper disable once UsePatternMatching
                        string objectName = resultData.OpData as string;
                        if (objectName != null)
                        {
                            if (XmlToolActivity.Is1281EcuName(objectName))
                            {
                                kwp1281 = true;
                            }
                            else if (XmlToolActivity.IsUdsEcuName(objectName))
                            {
                                uds = true;
                            }
                        }
                    }
                    if (errorReport.ErrorDict.TryGetValue("SAE", out resultData))
                    {
                        if (resultData.OpData is Int64)
                        {
                            if ((Int64)resultData.OpData != 0)
                            {
                                saeMode = true;
                                saeDetail = true;
                                errorCode <<= 8;
                            }
                        }
                    }

                    ActivityCommon.VagDtcEntry dtcEntry = null;
                    if (kwp1281)
                    {
                        dtcList = null;
                        byte dtcDetail = 0;
                        if (errorTypeList.Count >= 2)
                        {
                            dtcDetail = (byte)((errorTypeList[0] & 0x7F) | (errorTypeList[1] << 7));
                        }

                        dtcEntry = new ActivityCommon.VagDtcEntry((uint)errorCode, dtcDetail, UdsFileReader.DataReader.ErrorType.Iso9141);
                    }
                    else if (uds)
                    {
                        dtcList = null;
                        byte dtcDetail = 0;
                        if (errorTypeList.Count >= 8)
                        {
                            for (int idx = 0; idx < 8; idx++)
                            {
                                if (errorTypeList[idx] == 1)
                                {
                                    dtcDetail |= (byte)(1 << idx);
                                }
                            }
                        }

                        dtcEntry = new ActivityCommon.VagDtcEntry((uint)errorCode, dtcDetail, UdsFileReader.DataReader.ErrorType.Uds);
                        saeMode = true;
                        errorCode <<= 8;
                    }
                    else
                    {
                        if (ecuResponse1 != null)
                        {
                            errorIndex = 0;
                            dtcList = DtcUtils.ParseEcuDtcResponse(ecuResponse1, saeMode);
                        }

                        if (dtcList != null && errorIndex < dtcList.Count)
                        {
                            dtcEntry = dtcList[errorIndex];
                        }
                    }

                    List<string> textList = null;
                    if (ActivityCommon.VagUdsActive && dtcEntry != null)
                    {
                        if (dtcEntry.ErrorType != UdsFileReader.DataReader.ErrorType.Uds)
                        {
                            string dataFileName = null;
                            if (!string.IsNullOrEmpty(errorReport.VagDataFileName))
                            {
                                dataFileName = Path.Combine(_vagPath, errorReport.VagDataFileName);
                            }
                            UdsFileReader.UdsReader udsReader = ActivityCommon.GetUdsReader(dataFileName);
                            if (udsReader != null)
                            {
                                textList = udsReader.DataReader.ErrorCodeToString(
                                    dtcEntry.DtcCode, dtcEntry.DtcDetail, dtcEntry.ErrorType, udsReader);
                                if (saeDetail && ecuResponseList.Count > 0)
                                {
                                    byte[] detailData = DtcUtils.ParseSaeDetailDtcResponse(ecuResponseList[0]);
                                    if (detailData != null)
                                    {
                                        List<string> saeDetailList = udsReader.DataReader.SaeErrorDetailHeadToString(detailData, udsReader);
                                        if (saeDetailList != null)
                                        {
                                            textList.AddRange(saeDetailList);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(errorReport.VagUdsFileName))
                            {
                                string udsFileName = null;
                                if (!string.IsNullOrEmpty(errorReport.VagUdsFileName))
                                {
                                    udsFileName = Path.Combine(_vagPath, errorReport.VagUdsFileName);
                                }
                                UdsFileReader.UdsReader udsReader = ActivityCommon.GetUdsReader(udsFileName);
                                if (udsReader != null)
                                {
                                    textList = udsReader.ErrorCodeToString(udsFileName, dtcEntry.DtcCode, dtcEntry.DtcDetail);
                                    if (ecuResponseList.Count > 0)
                                    {
                                        byte[] response = DtcUtils.ExtractUdsEcuResponses(ecuResponseList[0]);
                                        if (response != null)
                                        {
                                            List<string> errorDetailList = udsReader.ErrorDetailBlockToString(udsFileName, response);
                                            if (errorDetailList != null)
                                            {
                                                textList.AddRange(errorDetailList);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        srMessage.Append("\r\n");
                        srMessage.Append(context.GetString(Resource.String.error_error_code));
                        srMessage.Append(": ");
                        srMessage.Append(string.Format("0x{0:X04} 0x{1:X02} {2}", dtcEntry.DtcCode, dtcEntry.DtcDetail, dtcEntry.ErrorType.ToString()));
                    }
                    if (textList == null)
                    {
                        textList = activityCommon.ConvertVagDtcCode(_ecuPath, errorCode, errorTypeList, kwp1281, saeMode);
                        srMessage.Append("\r\n");
                        srMessage.Append(context.GetString(Resource.String.error_error_code));
                        srMessage.Append(": ");
                        srMessage.Append(string.Format("0x{0:X}", errorCode));
                        foreach (long errorType in errorTypeList)
                        {
                            srMessage.Append(string.Format(";{0}", errorType));
                        }

                        if (saeMode)
                        {
                            srMessage.Append("\r\n");
                            srMessage.Append(string.Format("{0}-{1:X02}", DtcUtils.SaeCode16ToString(errorCode >> 8), errorCode & 0xFF));
                        }
                    }
                    if (textList != null)
                    {
                        // ReSharper disable once LoopCanBeConvertedToQuery
                        foreach (string text in textList)
                        {
                            srMessage.Append("\r\n");
                            srMessage.Append(text);
                        }
                    }
                }
                else
                {
                    // BMW
                    string text1 = string.Empty;
                    string text2 = string.Empty;
                    Int64 errorCode = ActivityMain.GetResultInt64(errorReport.ErrorDict, "F_ORT_NR", out bool errorCodeFound);
                    if (!errorCodeFound)
                    {
                        errorCode = 0x0000;
                    }

                    bool showUnknown = !(ActivityCommon.EcuFunctionsActive && ActivityCommon.ShowOnlyRelevantErrors);
                    List<EcuFunctionStructs.EcuEnvCondLabel> envCondLabelList = null;
                    if (ecuVariant != null)
                    {
#if false   // test code for result states
                        List<EcuFunctionStructs.EcuEnvCondLabel> envCondLabelResultList = ActivityCommon.EcuFunctionReader.GetEnvCondLabelListWithResultStates(ecuVariant, errorReport.ReadIs);
                        if (envCondLabelResultList != null && envCondLabelResultList.Count > 0)
                        {
                            string detailTestText = EdiabasThread.ConvertEnvCondErrorDetail(_context, errorReport, envCondLabelResultList);
                            if (!string.IsNullOrEmpty(detailTestText))
                            {
                                srMessage.Append("\r\n");
                                srMessage.Append(detailTestText);
                            }
                        }
#endif
                        if (errorCode != 0x0000)
                        {
                            envCondLabelList = ActivityCommon.EcuFunctionReader.GetEnvCondLabelList(errorCode, errorReport.ReadIs, ecuVariant);
                            List<string> faultResultList = ConvertFaultCodeError(context, errorCode, errorReport.ReadIs, errorReport, ecuVariant);

                            if (faultResultList != null && faultResultList.Count == 2)
                            {
                                text1 = faultResultList[0];
                                text2 = faultResultList[1];
                            }
                        }

                        bool isSuppressed = !(errorReport.IsValid && errorReport.IsVisible);
                        if (!showUnknown && isSuppressed)
                        {
                            errorCode = 0x0000;
                        }
                    }

                    if (showUnknown && errorCode != 0x0000 && string.IsNullOrEmpty(text1))
                    {
                        text1 = ActivityMain.FormatResultString(errorReport.ErrorDict, "F_ORT_TEXT", "{0}");
                        text2 = ActivityMain.FormatResultString(errorReport.ErrorDict, "F_VORHANDEN_TEXT", "{0}");
                        if (translateFunc != null)
                        {
                            Tuple<string, string> tupleTrans = translateFunc.Invoke(new Tuple<string, string>(text1, text2), ref translationList);
                            text1 = tupleTrans.Item1;
                            text2 = tupleTrans.Item2;
                        }
                    }

                    string textErrorCode = ActivityMain.FormatResultInt64(errorReport.ErrorDict, "F_ORT_NR", "0x{0:X06}");
                    if (errorCode == 0x0000 || (string.IsNullOrEmpty(text1) && string.IsNullOrEmpty(textErrorCode)))
                    {
                        srMessage.Clear();
                    }
                    else
                    {
                        srMessage.Append("\r\n");
                        if (!string.IsNullOrEmpty(textErrorCode))
                        {
                            if (errorReport.ReadIs)
                            {
                                srMessage.Append(context.GetString(Resource.String.error_info_code));
                            }
                            else
                            {
                                srMessage.Append(context.GetString(Resource.String.error_error_code));
                                if (shadow)
                                {
                                    srMessage.Append(" ");
                                    srMessage.Append(context.GetString(Resource.String.error_shadow));
                                }
                            }
                            srMessage.Append(": ");
                            srMessage.Append(textErrorCode);

                            if (!errorReport.IsValid)
                            {
                                srMessage.Append(" (");
                                srMessage.Append(context.GetString(Resource.String.error_unknown));
                                srMessage.Append(")");
                            }
                            else if (!errorReport.IsVisible)
                            {
                                srMessage.Append(" (");
                                srMessage.Append(context.GetString(Resource.String.error_hidden));
                                srMessage.Append(")");
                            }

                            srMessage.Append("\r\n");
                        }

                        srMessage.Append(text1);
                        if (!string.IsNullOrEmpty(text2))
                        {
                            srMessage.Append(", ");
                            srMessage.Append(text2);
                        }

                        string detailText = ConvertEnvCondErrorDetail(context, errorReport, envCondLabelList);
                        if (!string.IsNullOrEmpty(detailText))
                        {
                            srMessage.Append("\r\n");
                            srMessage.Append(detailText);
                        }
                    }
                }
            }

            string message = srMessage.ToString();
            if (formatErrorResult != null)
            {
                try
                {
                    object[] args = { pageInfo, errorReport, message };
                    message = formatErrorResult.Invoke(pageInfo.ClassObject, args) as string;
                }
                catch (Exception)
                {
                    // ignored
                }
            }

            return message;
        }


        private void ProcessResults(JobReader.PageInfo pageInfo, MultiMap<string, EdiabasNet.ResultData> resultDict)
        {
            if (pageInfo.ClassObject != null)
            {
                Type pageType = pageInfo.ClassObject.GetType();
                MethodInfo processResult = pageType.GetMethod("ProcessResults", new[] { typeof(Context), typeof(JobReader.PageInfo), typeof(MultiMap<string, EdiabasNet.ResultData>) });

                if (processResult != null)
                {
                    try
                    {
                        Context activeContext = ActiveContext;
                        if (activeContext != null)
                        {
                            object[] args = { activeContext, pageInfo, resultDict };
                            processResult.Invoke(pageInfo.ClassObject, args);
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
            }
        }

        private void LogData(JobReader.PageInfo pageInfo, MultiMap<string, EdiabasNet.ResultData> resultDict)
        {
            if (_swDataLog == null)
            {
                return;
            }
            StringBuilder sbLog = new StringBuilder();
            string currDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            sbLog.Append(currDateTime);
            bool logDataPresent = false;
            foreach (JobReader.DisplayInfo displayInfo in pageInfo.DisplayList)
            {
                string result = FormatResult(pageInfo, displayInfo, resultDict);
                if (result != null)
                {
                    if (!string.IsNullOrEmpty(displayInfo.LogTag))
                    {
                        if (!string.IsNullOrWhiteSpace(result))
                        {
                            logDataPresent = true;
                        }
                        sbLog.Append(DataLogSeparator);
                        // line breaks would split the row of the log
                        sbLog.Append(result.Replace(DataLogSeparator, ' ')
                            .Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", " | "));
                    }
                }
            }
            if (logDataPresent)
            {
                try
                {
                    sbLog.Append("\r\n");
                    _swDataLog.Write(sbLog.ToString());
                }
                catch (Exception)
                {
                    // ignored
                }
            }
        }

        private void SendActionBroadcast(string action)
        {
            if (!ActivityCommon.SendDataBroadcast)
            {
                return;
            }
            //Android.Util.Log.Debug("Broadcast", action);
            Intent broadcastIntent = new Intent(NotificationBroadcastInfo);
            broadcastIntent.PutExtra("action", action);
            Context activeContext = ActiveContext;
            activeContext?.SendBroadcast(broadcastIntent);
        }

        private void SendInfoBroadcast(JobReader.PageInfo pageInfo, MultiMap<string, EdiabasNet.ResultData> resultDict)
        {
            if (!ActivityCommon.SendDataBroadcast)
            {
                return;
            }
            BroadcastFrame broadcastFrame = new BroadcastFrame
            {
                PageName = pageInfo.Name
            };
            foreach (JobReader.DisplayInfo displayInfo in pageInfo.DisplayList)
            {
                string result = FormatResult(pageInfo, displayInfo, resultDict);
                if (result != null)
                {
                    BroadcastItem broadcastItem = new BroadcastItem
                    {
                        Name = displayInfo.Name,
                        Result = displayInfo.Result,
                        Value = result
                    };
                    broadcastFrame.ObdData.Add(broadcastItem);
                }
            }
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(BroadcastFrame));
            using (MemoryStream ms = new MemoryStream())
            {
                serializer.WriteObject(ms, broadcastFrame);
                ms.Position = 0;
                using (StreamReader sr = new StreamReader(ms))
                {
                    string jsonData = sr.ReadToEnd();
                    //Android.Util.Log.Debug("Broadcast", jsonData);
                    Intent broadcastIntent = new Intent(NotificationBroadcastInfo);
                    broadcastIntent.PutExtra("obd_data", jsonData);
                    Context activeContext = ActiveContext;
                    activeContext?.SendBroadcast(broadcastIntent);
                }
            }
        }

        private void ThreadFunc()
        {
            _lastPageInfo = null;
            DataUpdatedEvent(true);

            while (!_stopThread)
            {
                try
                {
                    if (!CommActive)
                    {
                        continue;
                    }
                    JobReader.PageInfo copyPageInfo = JobPageInfo;

                    if (_lastPageInfo != copyPageInfo)
                    {
                        _lastPageInfo = copyPageInfo;
                        InitProperties(copyPageInfo, true);
                    }

                    bool result = CommEdiabas(copyPageInfo);

                    if (result)
                    {
                        Connected = true;
                    }

                    AutoTourStep(copyPageInfo, result);
                }
                catch (Exception)
                {
                    break;
                }

                DataUpdatedEvent();
            }
            // the tour is bound to the connection, it must not start again with the next connection
            ActivityCommon.AutoTourActive = false;
            _threadRunning = false;
            DataUpdatedEvent(true);
            CloseDataLog();
            ThreadTerminatedEvent();
        }

        /// <summary>
        /// Auto tour: after one complete job cycle of a page (all values read and logged once)
        /// the next page is selected automatically. Pages that deliver no data for
        /// AutoTourPageTimeoutMs are skipped. Runs in the worker thread, so it works without
        /// any user interaction and independent of the display state.
        /// </summary>
        // parts of job names that indicate jobs which write or control something, in any case
        private static readonly string[] UnsafeJobHardWords =
        {
            "STEUERN", "SCHREIBEN", "WRITE"
        };

        // parts of job names that indicate jobs which change something,
        // but are harmless for status jobs (STATUS_...) and read jobs (...LESEN...)
        private static readonly string[] UnsafeJobSoftWords =
        {
            "LOESCHEN", "RESET", "CODIER", "PROGRAMM", "FLASH", "ERASE", "DELETE",
            "ABGLEICH", "ANLERNEN", "ADAPTION", "NULLSTELL", "AKTIVIER", "SPEICHERN", "KALIBR", "INIT_", "SET_", "_SET", "START_", "STOP_",
            "DIAGNOSE_MODE", "DIAGNOSEMODE", "ENERGIESPARMODE", "SLEEP_MODE"
        };

        // checks only the job name, used by the configuration generator to select the jobs automatically
        public static bool IsJobNameReadOnly(string name)
        {
            string jobName = name?.ToUpperInvariant().TrimStart('_');
            if (string.IsNullOrEmpty(jobName))
            {
                return true;
            }

            if (UnsafeJobHardWords.Any(word => jobName.Contains(word)))
            {
                return false;
            }

            bool readJob = jobName.StartsWith("STATUS_") || jobName.StartsWith("STAT_") || jobName.Contains("LESEN");
            if (!readJob && UnsafeJobSoftWords.Any(word => jobName.Contains(word)))
            {
                return false;
            }

            return true;
        }

        // the time for the current page is used up: the cycle is stopped between two jobs,
        // the values read so far are still logged
        private bool AutoTourCycleExpired(JobReader.PageInfo pageInfo)
        {
            if (!ActivityCommon.AutoTourActive || _autoTourPage != pageInfo)
            {
                return false;
            }

            if (ActivityCommon.AutoTourWaitUnlimited)
            {   // wait until all jobs of the page are read
                return false;
            }

            int maxWaitMs = Math.Max(ActivityCommon.AutoTourMaxWaitSeconds, ActivityCommon.AutoTourPageSeconds) * 1000;
            return Stopwatch.GetTimestamp() - _autoTourPageStart >= maxWaitMs * ActivityCommon.TickResolMs;
        }

        private static bool AutoTourIsErrorPageSkipped(JobReader.PageInfo pageInfo, int rounds)
        {
            // the error memory pages are slow, so they are only visited in the first round
            // and only if the messages are copied to the clipboard
            return pageInfo.ErrorsInfo != null && (rounds > 0 || !ActivityCommon.AutoTourCopyErrors);
        }

        private static List<JobReader.PageInfo> AutoTourGetTourPages(List<JobReader.PageInfo> pageList, int rounds)
        {
            return pageList.Where(page => !page.JobActivate && !AutoTourIsErrorPageSkipped(page, rounds)).ToList();
        }

        private static JobReader.PageInfo AutoTourFindNextPage(List<JobReader.PageInfo> pageList, JobReader.PageInfo pageInfo, int rounds)
        {
            int index = pageList.IndexOf(pageInfo);
            if (index < 0)
            {
                return null;
            }

            for (int offset = 1; offset < pageList.Count; offset++)
            {
                JobReader.PageInfo candidate = pageList[(index + offset) % pageList.Count];
                if (!candidate.JobActivate && !AutoTourIsErrorPageSkipped(candidate, rounds))
                {
                    return candidate;
                }
            }

            return null;
        }

        private void AutoTourSetPageProgress(List<JobReader.PageInfo> pageList, JobReader.PageInfo pageInfo)
        {
            List<JobReader.PageInfo> tourPages = AutoTourGetTourPages(pageList, AutoTourRounds);
            _autoTourPageTotal = tourPages.Count;
            // number of the page within the current round, independent of the position in the configuration
            _autoTourPageNumber = Math.Min(_autoTourDonePages.Count + _autoTourFailedPages.Count + 1, Math.Max(tourPages.Count, 1));
            _autoTourValueNumber = 0;
            _autoTourJobValueStart = 0;
            _autoTourJobValueEnd = 0;
            _autoTourValueTotal = pageInfo.DisplayList?.Count ?? 0;
            _autoTourWorkNumber = 0;
            _autoTourJobWorkStart = 0;
            _autoTourJobWorkEnd = 0;
            // the time of a page depends on its number of requests and not on its number of values
            // (a job with many values is often answered by one request), so the pages are weighted by their requests
            _autoTourWorkTotal = AutoTourGetPageWork(pageInfo);
            _autoTourRoundWorkTotal = tourPages.Sum(page => AutoTourGetPageWork(page));
            _autoTourRoundWorkBefore = tourPages.Where(page => _autoTourDonePages.Contains(page) || _autoTourFailedPages.Contains(page))
                .Sum(page => AutoTourGetPageWork(page));
            // the error memory is read only once per round, independent of the cycles per page
            _autoTourCycleTarget = pageInfo.ErrorsInfo != null ? 1 : Math.Max(ActivityCommon.AutoTourCountPerPage, 1);
        }

        /// <summary>
        /// Number of values that are read before each job of the page starts (plus the total at the end),
        /// used for the progress display.
        /// </summary>
        private int[] AutoTourGetValueStarts(JobReader.PageInfo pageInfo)
        {
            if (_autoTourValueStarts.TryGetValue(pageInfo, out int[] starts))
            {
                return starts;
            }

            List<JobReader.JobInfo> jobList = pageInfo.JobsInfo?.JobList;
            int jobCount = jobList?.Count ?? 0;
            int displayCount = pageInfo.DisplayList?.Count ?? 0;
            int[] counts = new int[jobCount];
            int matched = 0;
            for (int i = 0; i < jobCount; i++)
            {
                string prefix = "!JOB#" + jobList[i].Name + "#";
                counts[i] = pageInfo.DisplayList?.Count(display => display.Name != null && display.Name.StartsWith(prefix, StringComparison.Ordinal)) ?? 0;
                matched += counts[i];
            }

            if (matched != displayCount)
            {   // the values cannot be assigned to the jobs, distribute them evenly
                for (int i = 0; i < jobCount; i++)
                {
                    counts[i] = ((i + 1) * displayCount / jobCount) - (i * displayCount / jobCount);
                }
            }

            starts = new int[jobCount + 1];
            for (int i = 0; i < jobCount; i++)
            {
                starts[i + 1] = starts[i] + counts[i];
            }

            _autoTourValueStarts[pageInfo] = starts;
            return starts;
        }

        // Estimated time of a request in work units. A job with a huge list of data identifiers is mostly answered with
        // "not supported", which takes only about half of the time of a normal request.
        private const int AutoTourRequestWork = 2;
        private const int AutoTourBigListRequests = 500;
        private const int AutoTourErrorsEcuRequests = 3;

        /// <summary>
        /// Number of requests that are sent for a job (a job with many data identifiers is split into several requests)
        /// </summary>
        private static int AutoTourGetJobRequests(JobReader.JobInfo jobInfo)
        {
            if (jobInfo == null || jobInfo.ArgLimit <= 0 || string.IsNullOrEmpty(jobInfo.Args) || !string.IsNullOrEmpty(jobInfo.ArgsFirst))
            {   // with ArgsFirst the arguments are not split (see ExecuteBmwStandardJob)
                return 1;
            }

            bool statMbBlock = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStatMwBlock, StringComparison.OrdinalIgnoreCase) == 0;
            bool statBlock = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStatBlock, StringComparison.OrdinalIgnoreCase) == 0;
            bool statRead = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStat, StringComparison.OrdinalIgnoreCase) == 0;
            if (!statMbBlock && !statBlock && !statRead)
            {
                return 1;
            }

            // the start entries are not data identifiers: "JA" or "ARG", for the block job the block number and two more entries
            int argCount = jobInfo.Args.Split(';').Length - (statBlock ? 3 : 1);
            if (argCount <= 0)
            {
                return 1;
            }

            return (argCount + jobInfo.ArgLimit - 1) / jobInfo.ArgLimit;
        }

        private static int AutoTourGetJobWork(JobReader.JobInfo jobInfo)
        {
            int requests = AutoTourGetJobRequests(jobInfo);
            return requests > AutoTourBigListRequests ? requests * (AutoTourRequestWork / 2) : requests * AutoTourRequestWork;
        }

        /// <summary>
        /// Work (estimated time) before each job of the page (plus the total at the end), used for the progress bar.
        /// </summary>
        private int[] AutoTourGetWorkStarts(JobReader.PageInfo pageInfo)
        {
            lock (_autoTourWorkStarts)
            {
                if (_autoTourWorkStarts.TryGetValue(pageInfo, out int[] cachedStarts))
                {
                    return cachedStarts;
                }
            }

            int[] starts;
            List<JobReader.JobInfo> jobList = pageInfo.JobsInfo?.JobList;
            if (jobList != null && jobList.Count > 0)
            {
                starts = new int[jobList.Count + 1];
                for (int i = 0; i < jobList.Count; i++)
                {
                    starts[i + 1] = starts[i] + AutoTourGetJobWork(jobList[i]);
                }
            }
            else if (pageInfo.ErrorsInfo?.EcuList != null)
            {   // the error memory of each ECU is read with several requests
                starts = new int[] { 0, pageInfo.ErrorsInfo.EcuList.Count * AutoTourErrorsEcuRequests * AutoTourRequestWork };
            }
            else
            {
                starts = new int[] { 0, AutoTourRequestWork };
            }

            lock (_autoTourWorkStarts)
            {
                _autoTourWorkStarts[pageInfo] = starts;
            }
            return starts;
        }

        private int AutoTourGetPageWork(JobReader.PageInfo pageInfo)
        {
            int[] starts = AutoTourGetWorkStarts(pageInfo);
            return starts[starts.Length - 1];
        }

        // unlimited time per page: a page that does not deliver a single complete cycle in this time is skipped
        private const int AutoTourUnlimitedRetrySeconds = 30 * 60;
        private const int AutoTourJobRetries = 2;
        private const int AutoTourJobFailLimit = 1;
        private const int AutoTourFunctionFailLimit = 2;
        private const int AutoTourErrorStreakLimit = 3;
        // connect errors in a row after that the tour is ended, the adapter is not reachable any more
        private const int AutoTourConnectFailLimit = 3;
        private const string AutoTourConnectCountedKey = "AutoTourConnectCounted";

        /// <summary>
        /// A job that still failed after its retries is not read again in this tour, so the other values
        /// of the page can be read quickly. ECU function jobs are not retried, they get one more chance.
        /// The cycle counts as complete when all jobs were tried, failed jobs stay empty and are reported.
        /// </summary>
        private bool AutoTourIsJobBroken(JobReader.PageInfo pageInfo, JobReader.JobInfo jobInfo)
        {
            int limit = string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId) ? AutoTourJobFailLimit : AutoTourFunctionFailLimit;
            return _autoTourJobFailCount.TryGetValue(pageInfo, out Dictionary<JobReader.JobInfo, int> failCounts) &&
                   failCounts.TryGetValue(jobInfo, out int count) && count >= limit;
        }

        private void AutoTourNoteJobFailed(JobReader.PageInfo pageInfo, JobReader.JobInfo jobInfo)
        {
            if (!_autoTourJobFailCount.TryGetValue(pageInfo, out Dictionary<JobReader.JobInfo, int> failCounts))
            {
                failCounts = new Dictionary<JobReader.JobInfo, int>();
                _autoTourJobFailCount[pageInfo] = failCounts;
            }

            failCounts.TryGetValue(jobInfo, out int count);
            failCounts[jobInfo] = count + 1;
        }

        /// <summary>
        /// Called after a communication error of a job during the auto tour.
        /// </summary>
        /// <returns>True if the next job of the page should be read (the failed job stays empty)</returns>
        private bool AutoTourHandleJobError(JobReader.PageInfo pageInfo, JobReader.JobInfo jobInfo)
        {
            if (!ActivityCommon.AutoTourActive || AbortEdiabasJob())
            {
                return false;
            }

            _autoTourJobErrorStreak++;
            if (_autoTourJobErrorStreak >= AutoTourErrorStreakLimit)
            {   // the connection is probably lost, reconnect
                _autoTourJobErrorStreak = 0;
                return false;
            }

            AutoTourNoteJobFailed(pageInfo, jobInfo);
            AutoTourResyncInterface();
            return true;
        }

        /// <summary>
        /// Counts connect errors of the adapter during the auto tour.
        /// </summary>
        /// <returns>True if the connection is lost and the tour has to be ended</returns>
        private bool AutoTourCheckConnectionLost(Exception ex)
        {
            if (!ActivityCommon.AutoTourActive || ex == null)
            {
                return false;
            }

            if (_autoTourConnectionLostPending)
            {
                return true;
            }

            if (!(ex is EdiabasNet.EdiabasNetException ediabasEx) || ediabasEx.ErrorCode != EdiabasNet.ErrorCodes.EDIABAS_IFH_0018)
            {
                return false;
            }

            try
            {
                if (ex.Data.Contains(AutoTourConnectCountedKey))
                {   // this exception was already counted, it is passed on to the outer handler
                    return false;
                }
                ex.Data[AutoTourConnectCountedKey] = true;
            }
            catch (Exception)
            {
                // ignored
            }

            _autoTourConnectFailCount++;
            if (_autoTourConnectFailCount >= AutoTourConnectFailLimit)
            {
                _autoTourConnectionLostPending = true;
                return true;
            }

            return false;
        }

        private void AutoTourResyncInterface()
        {
            try
            {
                (Ediabas?.EdInterfaceClass as EdInterfaceObd)?.InterfacePurgeInBufferFunc?.Invoke();
            }
            catch (Exception)
            {
                // ignored
            }

            Thread.Sleep(300);
        }

        private void AutoTourStep(JobReader.PageInfo pageInfo, bool commResult)
        {
            bool cycleIncomplete = _autoTourCycleIncomplete;
            _autoTourCycleIncomplete = false;
            // every cycle that ends consumes the request to stop the running cycle, it must not stay set
            _autoTourAbortCycle = false;
            if (!ActivityCommon.AutoTourActive || pageInfo == null)
            {
                // the round results are kept until the next start, the UI may still read them
                if (_autoTourPage != null || _autoTourValueStarts.Count > 0)
                {
                    AutoTourResetPageState();
                }
                return;
            }

            int session = ActivityCommon.AutoTourSession;
            if (_autoTourSession != session)
            {
                // a new tour has been started, the worker may not have seen the end of the last one
                _autoTourSession = session;
                AutoTourResetPageState();
                AutoTourRounds = 0;
                AutoTourFinished = false;
                _autoTourJobFailCount.Clear();
            }

            long now = Stopwatch.GetTimestamp();
            if (_autoTourPage != pageInfo)
            {
                if (_autoTourPage != null)
                {
                    // the page has been selected by another source (e.g. Android Auto or broadcast), this page stays selected
                    ActivityCommon.AutoTourReturnPage = null;
                    ActivityCommon.AutoTourActive = false;
                    AutoTourResetPageState();
                    return;
                }

                // tour just started: the cycle that just ended may have been aborted,
                // so start counting with the next one
                _autoTourPage = pageInfo;
                _autoTourPageStart = now;
                _autoTourPageCycles = 0;
                _autoTourPartialLogged = false;
                List<JobReader.PageInfo> startPageList = ActivityCommon.JobReader?.PageList;
                if (startPageList != null)
                {
                    if (AutoTourIsErrorPageSkipped(pageInfo, AutoTourRounds))
                    {
                        // the error memory is not wanted, start with the next page
                        JobReader.PageInfo startPage = AutoTourFindNextPage(startPageList, pageInfo, AutoTourRounds);
                        if (startPage != null)
                        {
                            _autoTourPage = startPage;
                            AutoTourSetPageProgress(startPageList, startPage);
                            lock (DataLock)
                            {
                                if (ActivityCommon.AutoTourActive)
                                {   // the UI stops the tour inside the lock, then it may select the page again
                                    JobPageInfo = startPage;
                                }
                            }
                            return;
                        }
                    }

                    AutoTourSetPageProgress(startPageList, pageInfo);
                }
                return;
            }

            if (JobPageInfo != pageInfo)
            {
                // page changed during the cycle
                return;
            }

            if (cycleIncomplete)
            {
                // not all jobs were read in time
                commResult = false;
            }

            // minimum time a page stays selected, prevents flooding the UI with page changes
            // when the data is delivered very fast (e.g. in simulation mode)
            int minPageMs = Math.Max(ActivityCommon.AutoTourPageSeconds, 1) * 1000;
            // maximum time a page that does not deliver data is retried before it is skipped
            int maxWaitMs = Math.Max(ActivityCommon.AutoTourMaxWaitSeconds, ActivityCommon.AutoTourPageSeconds) * 1000;
            if (ActivityCommon.AutoTourWaitUnlimited)
            {   // the cycles of a page are always read completely, only a page that never delivers a complete cycle is given up
                maxWaitMs = AutoTourUnlimitedRetrySeconds * 1000;
            }
            long pageTime = now - _autoTourPageStart;

            if (commResult)
            {
                _autoTourPageCycles++;
            }

            if (pageTime < minPageMs * ActivityCommon.TickResolMs)
            {
                return;
            }

            // all requested cycles of this page are read, or the time for this page is used up
            bool timeout = pageTime >= maxWaitMs * ActivityCommon.TickResolMs;
            if (timeout && ActivityCommon.AutoTourWaitUnlimited && _autoTourPageCycles > 0)
            {   // at least one cycle is complete, the remaining cycles are read nevertheless
                timeout = false;
            }
            int countPerPage = _autoTourCycleTarget;
            if (_autoTourPageCycles < countPerPage && !timeout)
            {
                return;
            }

            // at least one complete cycle is needed for the page to count as read
            commResult = _autoTourPageCycles > 0;

            if (commResult)
            {
                // keep the page visible for a moment, so that the new values are displayed
                DataUpdatedEvent(true);
                for (int i = 0; i < 10 && !_stopThread && ActivityCommon.AutoTourActive && JobPageInfo == pageInfo; i++)
                {
                    Thread.Sleep(100);
                }

                if (_stopThread || !ActivityCommon.AutoTourActive || JobPageInfo != pageInfo)
                {
                    // stopped or page selected manually in the meantime
                    return;
                }
            }

            if (commResult && pageInfo.ErrorsInfo != null && ActivityCommon.AutoTourCopyErrors && !ActivityCommon.AutoTourErrorsCopied)
            {
                // give the UI some time to evaluate the error messages and copy them to the clipboard
                for (int i = 0; i < 100 && !_stopThread && ActivityCommon.AutoTourActive && !ActivityCommon.AutoTourErrorsCopied; i++)
                {
                    Thread.Sleep(100);
                }

                if (_stopThread)
                {
                    return;
                }
            }

            if (commResult)
            {
                _autoTourDonePages.Add(pageInfo);
                _autoTourIncompleteInfo.Remove(pageInfo);
            }
            else
            {
                _autoTourFailedPages.Add(pageInfo);
            }

            List<JobReader.PageInfo> pageList = ActivityCommon.JobReader?.PageList;
            if (pageList == null)
            {
                return;
            }

            List<JobReader.PageInfo> tourPages = AutoTourGetTourPages(pageList, AutoTourRounds);
            if (tourPages.All(page => _autoTourDonePages.Contains(page) || _autoTourFailedPages.Contains(page)))
            {
                AutoTourRounds++;
                AutoTourIncompletePages = pageList.Where(page => _autoTourFailedPages.Contains(page)).Select(page =>
                    _autoTourIncompleteInfo.TryGetValue(page, out string info) ? ActivityMain.GetPageString(page, page.Name) + " (" + info + ")" : ActivityMain.GetPageString(page, page.Name)).ToList();
                _autoTourIncompleteInfo.Clear();
                AutoTourFailedJobPages = pageList.Where(page => _autoTourDonePages.Contains(page) &&
                    _autoTourJobFailCount.TryGetValue(page, out Dictionary<JobReader.JobInfo, int> failCounts) && failCounts.Count > 0).Select(page =>
                    ActivityMain.GetPageString(page, page.Name) + " (" + _autoTourJobFailCount[page].Count + ")").ToList();
                // failed jobs are tried again in the next round, the failure may have been temporary
                _autoTourJobFailCount.Clear();
                AutoTourLastRoundOk = tourPages.Count(page => _autoTourDonePages.Contains(page));
                AutoTourLastRoundFailed = tourPages.Count - AutoTourLastRoundOk;
                _autoTourDonePages.Clear();
                _autoTourFailedPages.Clear();

                int roundLimit = ActivityCommon.AutoTourRoundLimit;
                AutoTourFinished = roundLimit > 0 && AutoTourRounds >= roundLimit;
                if (AutoTourFinished)
                {
                    // requested number of rounds done, the UI selects the page from before the tour again
                    ActivityCommon.AutoTourActive = false;
                    _autoTourPage = null;
                }
                AutoTourRoundCompleted?.Invoke(this, EventArgs.Empty);
                if (AutoTourFinished)
                {
                    return;
                }
            }

            JobReader.PageInfo nextPage = AutoTourFindNextPage(pageList, pageInfo, AutoTourRounds);

            _autoTourPageStart = Stopwatch.GetTimestamp();
            _autoTourPageCycles = 0;
            if (nextPage != null)
            {
                _autoTourPage = nextPage;
                _autoTourPartialLogged = false;
                AutoTourSetPageProgress(pageList, nextPage);
                lock (DataLock)
                {
                    if (ActivityCommon.AutoTourActive)
                    {   // the UI stops the tour inside the lock, then it may select the page again
                        JobPageInfo = nextPage;
                    }
                }
            }
        }

        private void AutoTourResetPageState()
        {
            _autoTourConnectFailCount = 0;
            _autoTourConnectionLostPending = false;
            _autoTourPage = null;
            _autoTourDonePages.Clear();
            _autoTourFailedPages.Clear();
            _autoTourIncompleteInfo.Clear();
            _autoTourValueStarts.Clear();
            lock (_autoTourWorkStarts)
            {
                _autoTourWorkStarts.Clear();
            }
        }

        private bool CommEdiabas(JobReader.PageInfo pageInfo)
        {
            if (EdiabasUtils.ReadBatteryVoltage(Ediabas, out double? batteryVoltage, out byte[] adapterSerial))
            {
                lock (DataLock)
                {
                    BatteryVoltage = batteryVoltage;
                    AdapterSerial = adapterSerial;
                }
            }

            if (pageInfo == null)
            {
                lock (DataLock)
                {
                    EdiabasResultDict = null;
                    EdiabasErrorReportList = null;
                    EdiabasErrorMessage = "No Page info";
                    ResultPageInfo = null;
                    UpdateProgressState = UpdateState.Init;
                    UpdateProgress = 0;
                }
                return false;
            }

            if (pageInfo.ErrorsInfo != null)
            {   // read errors
                if (_ediabasInitReq)
                {
                    lock (DataLock)
                    {
                        EdiabasErrorReportList = null;
                    }
                    _ediabasJobAbort = false;
                    _ediabasInitReq = false;
                }

                List<string> errorResetList;
                string errorResetSgbdFunc;
                lock (DataLock)
                {
                    errorResetList = ErrorResetList;
                    ErrorResetList = null;
                    errorResetSgbdFunc = ErrorResetSgbdFunc;
                    ErrorResetSgbdFunc = null;
                    ErrorResetActive = errorResetList != null || !string.IsNullOrEmpty(errorResetSgbdFunc);
                }

                List<EdiabasErrorReport> errorReportList = new List<EdiabasErrorReport>();

                if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw && !string.IsNullOrEmpty(errorResetSgbdFunc))
                {
                    try
                    {
                        EdiabasUtils.ResolveSgbdFile(Ediabas, errorResetSgbdFunc);
                        ForceLoadSgbd();

                        EdiabasErrorReportReset.ErrorRestState resetState = ResetErrorFunctional(false);
                        bool resetIs = false;
                        EdiabasErrorReportReset.ErrorRestState resetStateIs = ResetErrorFunctional(true);
                        if (resetStateIs != EdiabasErrorReportReset.ErrorRestState.Undefined)
                        {
                            resetIs = resetStateIs == EdiabasErrorReportReset.ErrorRestState.Ok;
                            if (!resetIs)
                            {
                                resetState = resetStateIs;
                            }
                        }

                        if (resetState == EdiabasErrorReportReset.ErrorRestState.Ok)
                        {
                            errorReportList.Add(new EdiabasErrorReportReset(string.Empty, string.Empty, string.Empty, null, null, resetIs, resetState));
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }

                if (_detectVehicleBmw == null)
                {
                    try
                    {
                        JobReader jobReader = ActivityCommon.JobReader;
                        string xmlFileName = jobReader.XmlFileName;
                        string xmlDir = null;
                        if (!string.IsNullOrEmpty(xmlFileName))
                        {
                            xmlDir = Path.GetDirectoryName(xmlFileName);
                        }

                        if (!string.IsNullOrEmpty(xmlDir))
                        {
                            string vehicleDataFile = Path.Combine(xmlDir, Path.GetFileNameWithoutExtension(xmlFileName) + DetectVehicleBmw.DataFileExtension);
                            DateTime xmlFileTime = File.GetLastWriteTimeUtc(xmlFileName);
                            string xmlTimeStamp = xmlFileTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                            DetectVehicleBmw detectVehicleBmw = new DetectVehicleBmw(Ediabas, _bmwPath);
                            detectVehicleBmw.AbortFunc = () => _ediabasJobAbort;
                            detectVehicleBmw.ProgressFunc = percent =>
                            {
                                lock (DataLock)
                                {
                                    UpdateProgressState = UpdateState.DetectVehicle;
                                    UpdateProgress = percent;
                                }

                                DataUpdatedEvent();
                            };

                            lock (detectVehicleBmw.GlobalLockObject)
                            {
                                if (!detectVehicleBmw.LoadDataFromFile(vehicleDataFile, xmlTimeStamp))
                                {
                                    bool detectMotorbike = jobReader.IsMotorbike;
                                    if (!string.IsNullOrEmpty(pageInfo.ErrorsInfo.SgbdFunctional))
                                    {
                                        detectVehicleBmw.DetectVehicleBmwFast(detectMotorbike);
                                    }
                                    else
                                    {
                                        detectVehicleBmw.DetectVehicleDs2();
                                    }

                                    if (detectVehicleBmw.Valid)
                                    {
                                        detectVehicleBmw.SaveDataToFile(vehicleDataFile, xmlTimeStamp);
                                    }
                                }
                            }

                            _detectVehicleBmw = detectVehicleBmw;
                        }
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }

                int index = -1;
                foreach (JobReader.EcuInfo ecuInfo in pageInfo.ErrorsInfo.EcuList)
                {
                    index++;
                    if (AbortEdiabasJob())
                    {
                        break;
                    }

                    try
                    {
                        EdiabasUtils.ResolveSgbdFile(Ediabas, ecuInfo.Sgbd);
                    }
                    catch (Exception ex)
                    {
                        string exText = string.Empty;
                        if (!AbortEdiabasJob())
                        {
                            exText = EdiabasNet.GetExceptionText(ex, false, false);
                        }
                        errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, string.Empty, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, false, true, true, null, null, exText));
                        lock (DataLock)
                        {
                            UpdateProgressState = UpdateState.Error;
                        }
                        DataUpdatedEvent();
                        continue;
                    }

                    try
                    {
                        string sgbdResolved = Ediabas.SgbdFileName ?? string.Empty;
                        if (!string.IsNullOrEmpty(sgbdResolved))
                        {
                            sgbdResolved = Path.GetFileNameWithoutExtension(sgbdResolved);
                        }

                        EcuFunctionStructs.EcuVariant ecuVariant = null;
                        DateTime? lifeStartDate = null;
                        if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw)
                        {
                            if (ActivityCommon.EcuFunctionsActive && ActivityCommon.EcuFunctionReader != null)
                            {
                                ecuVariant = ActivityCommon.EcuFunctionReader.GetEcuVariantCached(sgbdResolved);
                            }

                            if (_detectVehicleBmw != null)
                            {
                                lifeStartDate = _detectVehicleBmw.LifeStartDate;
                                _detectVehicleBmw.Ediabas = Ediabas;
                                _ruleEvalBmw.SetEvalProperties(_detectVehicleBmw, ecuVariant);
                            }
                        }

                        ForceLoadSgbd();
                        if (errorResetList != null && errorResetList.Any(ecu => string.CompareOrdinal(ecu, ecuInfo.Name) == 0))
                        {   // error reset requested
                            EdiabasErrorReportReset.ErrorRestState resetState = ResetError(false);

                            bool resetIs = false;
                            if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
                            {
                                try
                                {
                                    if (resetState != EdiabasErrorReportReset.ErrorRestState.Ok && XmlToolActivity.IsUdsEcuName(ecuInfo.Sgbd) &&
                                        Ediabas.EdInterfaceClass is EdInterfaceObd edInterfaceObd)
                                    {
                                        int dataOffset = XmlToolActivity.VagUdsRawDataOffset;
                                        byte[] clearDtcRequest = { 0x04 };  // ISO 15031-5

                                        edInterfaceObd.UdsEcuCanIdOverride = UdsFuncAddr;
                                        bool funcAddress = edInterfaceObd.UdsEcuCanIdOverride == UdsFuncAddr;
                                        for (; ; )
                                        {
                                            bool dataReceived = false;
                                            try
                                            {
                                                if (Ediabas.EdInterfaceClass.TransmitData(clearDtcRequest, out byte[] clearDtcResponse) && clearDtcResponse?.Length >= dataOffset)
                                                {
                                                    dataReceived = true;
                                                    if (clearDtcResponse.Length >= dataOffset + 1)
                                                    {
                                                        if (clearDtcResponse[dataOffset + 0] == 0x44)
                                                        {
                                                            if (resetState == EdiabasErrorReportReset.ErrorRestState.Undefined)
                                                            {
                                                                resetState = EdiabasErrorReportReset.ErrorRestState.Ok;
                                                            }
                                                        }
                                                        else if (clearDtcResponse[dataOffset + 0] == 0x7F)
                                                        {
                                                            if (clearDtcResponse.Length >= dataOffset + 3 && clearDtcResponse[dataOffset + 1] == 0x04 && clearDtcResponse[dataOffset + 2] == 0x22)
                                                            {
                                                                resetState = EdiabasErrorReportReset.ErrorRestState.Condition;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception)
                                            {
                                                // ignored
                                            }

                                            if (!funcAddress || !dataReceived)
                                            {
                                                break;
                                            }

                                            if (AbortEdiabasJob())
                                            {
                                                break;
                                            }

                                            clearDtcRequest = new []{ EdInterfaceObd.UdsNoSendData };   // no send data
                                        }

                                        // force reload
                                        Ediabas.CloseSgbd();
                                        EdiabasUtils.ResolveSgbdFile(Ediabas, ecuInfo.Sgbd);
                                    }
                                }
                                catch (Exception)
                                {
                                    // ignored
                                }
                            }
                            else
                            {   // BMW
                                EdiabasErrorReportReset.ErrorRestState resetStateIs = ResetError(true);
                                if (resetStateIs != EdiabasErrorReportReset.ErrorRestState.Undefined)
                                {
                                    resetIs = resetStateIs == EdiabasErrorReportReset.ErrorRestState.Ok;
                                    if (!resetIs)
                                    {
                                        resetState = resetStateIs;
                                    }
                                }
                            }

                            if (resetState != EdiabasErrorReportReset.ErrorRestState.Undefined)
                            {
                                errorReportList.Add(new EdiabasErrorReportReset(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, resetIs, resetState));
                            }
                        }

                        if (ReadErrors(ecuInfo, sgbdResolved, false, ecuVariant, lifeStartDate, errorReportList))
                        {
                            if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw)
                            {
                                ReadErrors(ecuInfo, sgbdResolved, true, ecuVariant, lifeStartDate, errorReportList);
                            }
                        }

                        if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw &&
                            ActivityCommon.EcuFunctionsActive && !ActivityCommon.ShowOnlyRelevantErrors)
                        {
                            try
                            {
                                string errorShadowJob = "FS_LESEN_SHADOW";
                                if (Ediabas.IsJobExisting(errorShadowJob))
                                {
                                    try
                                    {
                                        Ediabas.ArgString = string.Empty;
                                        Ediabas.ArgBinaryStd = null;
                                        Ediabas.ResultsRequests = string.Empty;
                                        Ediabas.ExecuteJob(errorShadowJob);
                                    }
                                    finally
                                    {
                                        ProcessLogQueue();
                                    }

                                    List<Dictionary<string, EdiabasNet.ResultData>> resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);

                                    bool jobOk = false;
                                    if (resultSets.Count > 1)
                                    {
                                        if (IsJobStatusOk(resultSets[^1]))
                                        {
                                            jobOk = true;
                                        }
                                    }

                                    if (jobOk)
                                    {
                                        int dictIndex = 0;
                                        foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                                        {
                                            if (dictIndex == 0)
                                            {
                                                dictIndex++;
                                                continue;
                                            }

                                            errorReportList.Add(new EdiabasErrorShadowReport(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, resultDictLocal));
                                        }
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string exText = string.Empty;
                        if (!AbortEdiabasJob())
                        {
                            exText = EdiabasNet.GetExceptionText(ex, false, false);
                        }
                        errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, string.Empty, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, false, true, true, null, null, exText));
                        lock (DataLock)
                        {
                            UpdateProgressState = UpdateState.Error;
                        }
                        DataUpdatedEvent();
                        continue;
                    }
                    if (EdiabasErrorReportList == null)
                    {   // first update
                        lock (DataLock)
                        {
                            UpdateProgressState = UpdateState.ReadErrors;
                            UpdateProgress = index * 100 / pageInfo.ErrorsInfo.EcuList.Count;
                        }
                        DataUpdatedEvent();
                    }
                }

                if (AutoTourAbortPending())
                {   // the error list is incomplete, it must not be displayed or copied
                    return false;
                }

                lock (DataLock)
                {
                    EdiabasResultDict = null;
                    EdiabasErrorReportList = errorReportList;
                    EdiabasErrorMessage = string.Empty;
                    ResultPageInfo = pageInfo;
                    UpdateProgressState = UpdateState.ReadErrors;
                    UpdateProgress = 100;
                }
                return true;
            }
            // execute jobs

            bool firstRequestCall = false;
            string currentSgbd = string.Empty;
            if (_ediabasInitReq)
            {
                firstRequestCall = true;
                _ediabasJobAbort = false;

                if (!string.IsNullOrEmpty(pageInfo.JobsInfo?.Sgbd))
                {
                    try
                    {
                        EdiabasUtils.ResolveSgbdFile(Ediabas, pageInfo.JobsInfo?.Sgbd);
                    }
                    catch (Exception ex)
                    {
                        EdInterfaceBase edInterfaceClass = Ediabas.EdInterfaceClass;
                        if (edInterfaceClass != null)
                        {
                            edInterfaceClass.InterfaceDisconnect();
                            // clear transmit cache
                            edInterfaceClass.EnableTransmitCache = false;
                            edInterfaceClass.EnableTransmitCache = true;
                        }

                        string exText = string.Empty;
                        if (!AbortEdiabasJob())
                        {
                            exText = EdiabasNet.GetExceptionText(ex, false, false);
                        }
                        lock (DataLock)
                        {
                            EdiabasResultDict = null;
                            EdiabasErrorReportList = null;
                            EdiabasErrorMessage = exText;
                            ResultPageInfo = pageInfo;
                            UpdateProgressState = UpdateState.Error;
                            UpdateProgress = 0;
                        }
                        return false;
                    }

                    if (pageInfo.JobsInfo != null)
                    {
                        currentSgbd = pageInfo.JobsInfo.Sgbd;
                    }
                }

                _ediabasInitReq = false;
            }

            MultiMap<string, EdiabasNet.ResultData> resultDict = null;
            try
            {
                if ((pageInfo.JobsInfo != null) && (pageInfo.JobsInfo.JobList.Count > 0))
                {
                    int[] valueStarts = ActivityCommon.AutoTourActive ? AutoTourGetValueStarts(pageInfo) : null;
                    int[] workStarts = ActivityCommon.AutoTourActive ? AutoTourGetWorkStarts(pageInfo) : null;
                    int jobPos = 0;
                    _autoTourJobErrorStreak = 0;
                    foreach (JobReader.JobInfo jobInfo in pageInfo.JobsInfo.JobList)
                    {
                        if (valueStarts != null && jobPos < valueStarts.Length)
                        {
                            _autoTourValueNumber = valueStarts[jobPos];
                            _autoTourJobValueStart = valueStarts[jobPos];
                            _autoTourJobValueEnd = jobPos + 1 < valueStarts.Length ? valueStarts[jobPos + 1] : valueStarts[jobPos];
                        }
                        if (workStarts != null && jobPos < workStarts.Length - 1)
                        {
                            _autoTourWorkNumber = workStarts[jobPos];
                            _autoTourJobWorkStart = workStarts[jobPos];
                            _autoTourJobWorkEnd = workStarts[jobPos + 1];
                        }
                        jobPos++;

                        if (AbortEdiabasJob())
                        {
                            break;
                        }

                        if (ActivityCommon.AutoTourActive && AutoTourIsJobBroken(pageInfo, jobInfo))
                        {   // fails every time, do not waste time
                            continue;
                        }

                        if (AutoTourCycleExpired(pageInfo))
                        {
                            // time is up: log the values read so far, the missing ones stay empty
                            _autoTourCycleIncomplete = true;
                            _autoTourIncompleteInfo[pageInfo] = string.Format("{0}/{1}",
                                pageInfo.JobsInfo.JobList.IndexOf(jobInfo), pageInfo.JobsInfo.JobList.Count);
                            break;
                        }

                        for (int jobTry = 0; ; jobTry++)
                        {
                            try
                            {
                                if (!string.IsNullOrEmpty(jobInfo.Name))
                                {
                                    string sgbd = string.Empty;
                                    if (!string.IsNullOrEmpty(jobInfo.Sgbd))
                                    {
                                        sgbd = jobInfo.Sgbd;
                                    }
                                    else if (!string.IsNullOrEmpty(pageInfo.JobsInfo.Sgbd))
                                    {
                                        sgbd = pageInfo.JobsInfo.Sgbd;
                                    }

                                    if (!string.IsNullOrEmpty(sgbd) &&
                                        string.Compare(currentSgbd, sgbd, StringComparison.OrdinalIgnoreCase) != 0)
                                    {
                                        EdiabasUtils.ResolveSgbdFile(Ediabas, sgbd);
                                        currentSgbd = sgbd;
                                    }

                                    EcuFunctionStructs.EcuFixedFuncStruct ecuFixedFuncStruct = GetEcuFixedFuncStruct(currentSgbd, jobInfo);
                                    if (ecuFixedFuncStruct != null)
                                    {
                                        if (ecuFixedFuncStruct.EcuJobList != null)
                                        {
                                            foreach (JobReader.DisplayInfo displayInfo in pageInfo.DisplayList)
                                            {
                                                if (!string.IsNullOrWhiteSpace(displayInfo.EcuJobId))
                                                {
                                                    List<EcuFunctionResult> ecuFunctionResultList = ExecuteEcuJobs(Ediabas, ecuFixedFuncStruct, displayInfo.EcuJobId, pageInfo.UseCompatIds);
                                                    if (ecuFunctionResultList != null)
                                                    {
                                                        Dictionary<string, EdiabasNet.ResultData> resultDictLocal = new Dictionary<string, EdiabasNet.ResultData>();
                                                        Dictionary<string, EdiabasNet.ResultData> resultDictLocalCompat = new Dictionary<string, EdiabasNet.ResultData>();
                                                        foreach (EcuFunctionResult ecuFunctionResult in ecuFunctionResultList)
                                                        {
                                                            string key = (ecuFunctionResult.EcuJob.Id.Trim() + "#" + ecuFunctionResult.EcuJobResult.Id.Trim()).ToUpperInvariant();
                                                            resultDictLocal.Add(key, ecuFunctionResult);

                                                            if (ecuFunctionResult.EcuJob.CompatIdListList != null && ecuFunctionResult.EcuJobResult.CompatIdListList != null)
                                                            {
                                                                foreach (string jobId in ecuFunctionResult.EcuJob.CompatIdListList)
                                                                {
                                                                    foreach (string resultId in ecuFunctionResult.EcuJobResult.CompatIdListList)
                                                                    {
                                                                        key = (jobId.Trim() + "#" + resultId.Trim()).ToUpperInvariant();
                                                                        resultDictLocalCompat.Add(key, ecuFunctionResult);
                                                                    }
                                                                }
                                                            }
                                                        }

                                                        MergeResultDictionarys(ref resultDict, resultDictLocal, ecuFixedFuncStruct.Id.Trim() + "#");

                                                        if (ecuFixedFuncStruct.CompatIdListList != null)
                                                        {
                                                            foreach (string structId in ecuFixedFuncStruct.CompatIdListList)
                                                            {
                                                                MergeResultDictionarys(ref resultDict, resultDictLocalCompat, structId.Trim() + "#");
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId))
                                        {
                                            for (int retry = 0; retry < 2; retry++)
                                            {
                                                if (!ExecuteBmwStandardJob(jobInfo, firstRequestCall, ref resultDict))
                                                {
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }

                                _autoTourJobErrorStreak = 0;
                                _autoTourConnectFailCount = 0;
                                break;
                            }
                            catch (Exception ex) when (ActivityCommon.AutoTourActive && !AbortEdiabasJob() && string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId))
                            {
                                if (AutoTourCheckConnectionLost(ex))
                                {
                                    throw;
                                }

                                // communication error: try this job again, then continue with the next one
                                if (jobTry < AutoTourJobRetries)
                                {
                                    AutoTourResyncInterface();
                                    continue;
                                }

                                if (!AutoTourHandleJobError(pageInfo, jobInfo))
                                {
                                    throw;
                                }
                                break;
                            }
                            catch (Exception ex) when (ActivityCommon.AutoTourActive && !AbortEdiabasJob() && !string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId))
                            {
                                if (AutoTourCheckConnectionLost(ex))
                                {
                                    throw;
                                }

                                if (!AutoTourHandleJobError(pageInfo, jobInfo))
                                {
                                    throw;
                                }
                                break;
                            }
                        }
                    }

                    if (valueStarts != null && !AbortEdiabasJob())
                    {
                        _autoTourValueNumber = _autoTourValueTotal;
                        _autoTourJobValueStart = 0;
                        _autoTourJobValueEnd = 0;
                        _autoTourWorkNumber = _autoTourWorkTotal;
                        _autoTourJobWorkStart = 0;
                        _autoTourJobWorkEnd = 0;
                    }
                }
                else
                {
                    if (pageInfo.ClassObject != null)
                    {
                        bool executeJob = false;
                        bool executeJobMulti = false;
                        Type pageType = pageInfo.ClassObject.GetType();
                        MethodInfo methodInfoJob = pageType.GetMethod("ExecuteJob");
                        if (methodInfoJob != null)
                        {
                            ParameterInfo[] parInfo = methodInfoJob.GetParameters();
                            if (parInfo.Length == 3)
                            {
                                if (parInfo[0].ParameterType == typeof(EdiabasNet) && parInfo[2].ParameterType == typeof(bool))
                                {
                                    if (parInfo[1].ParameterType == typeof(Dictionary<string, EdiabasNet.ResultData>).MakeByRefType())
                                    {
                                        executeJob = true;
                                    }
                                    if (parInfo[1].ParameterType == typeof(MultiMap<string, EdiabasNet.ResultData>).MakeByRefType())
                                    {
                                        executeJobMulti = true;
                                    }
                                }
                            }
                            if (executeJobMulti)
                            {
                                object[] args = { Ediabas, null, firstRequestCall };
                                methodInfoJob.Invoke(pageInfo.ClassObject, args);
                                resultDict = args[1] as MultiMap<string, EdiabasNet.ResultData>;
                                //pageInfo.ClassObject.ExecuteJob(Ediabas, ref resultDict, firstRequestCall);
                            }
                            else if (executeJob)
                            {
                                object[] args = { Ediabas, null, firstRequestCall };
                                methodInfoJob.Invoke(pageInfo.ClassObject, args);
                                // ReSharper disable once UsePatternMatching
                                Dictionary<string, EdiabasNet.ResultData> resultDictLocal = args[1] as Dictionary<string, EdiabasNet.ResultData>;
                                //pageInfo.ClassObject.ExecuteJob(Ediabas, ref resultDictLocal, firstRequestCall);
                                if (resultDictLocal != null)
                                {
                                    MergeResultDictionarys(ref resultDict, resultDictLocal);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // communication error, or the tour was stopped while the page was read (e.g. by selecting another page):
                // log the values read so far (once per page visit). A cycle that is stopped because a new tour starts is not logged.
                bool tourStopped = !ActivityCommon.AutoTourActive && _autoTourSession == ActivityCommon.AutoTourSession && _autoTourPage == pageInfo;
                if (resultDict != null && !_autoTourPartialLogged && !AutoTourAbortPending() &&
                    ((ActivityCommon.AutoTourActive && !AbortEdiabasJob()) || tourStopped))
                {
                    _autoTourPartialLogged = true;
                    try
                    {
                        LogData(pageInfo, resultDict);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }

                _ediabasInitReq = true;
                string exText = string.Empty;
                if (!AbortEdiabasJob())
                {
                    exText = EdiabasNet.GetExceptionText(ex, false, false);
                }
                lock (DataLock)
                {
                    EdiabasResultDict = null;
                    EdiabasErrorReportList = null;
                    EdiabasErrorMessage = exText;
                    ResultPageInfo = pageInfo;
                    UpdateProgressState = UpdateState.Error;
                    UpdateProgress = 0;
                }

                if (AutoTourCheckConnectionLost(ex) && !AbortEdiabasJob())
                {
                    // the adapter does not answer any more: end the tour, instead of waiting on every page
                    AutoTourLostPageNumber = _autoTourPageNumber;
                    AutoTourLostPageTotal = _autoTourPageTotal;
                    _autoTourConnectionLostPending = false;
                    _autoTourConnectFailCount = 0;
                    ActivityCommon.AutoTourActive = false;
                    AutoTourConnectionLost?.Invoke(this, EventArgs.Empty);
                }
                return false;
            }

            if (AutoTourAbortPending())
            {   // the tour was just started, the cycle that was running is not used and not logged
                return false;
            }

            ProcessResults(pageInfo, resultDict);
            LogData(pageInfo, resultDict);
            SendInfoBroadcast(pageInfo, resultDict);

            lock (DataLock)
            {
                EdiabasResultDict = resultDict;
                EdiabasErrorReportList = null;
                EdiabasErrorMessage = string.Empty;
                ResultPageInfo = pageInfo;
                UpdateProgressState = UpdateState.Connected;
                UpdateProgress = 0;
            }
            return true;
        }

        public EdiabasErrorReportReset.ErrorRestState ResetErrorFunctional(bool resetIs)
        {
            try
            {
                EdiabasErrorReportReset.ErrorRestState errorRestState = EdiabasErrorReportReset.ErrorRestState.Undefined;
                string resetJob = resetIs ? "IS_LOESCHEN_FUNKTIONAL" : "FS_LOESCHEN_FUNKTIONAL";
                if (!Ediabas.IsJobExisting(resetJob))
                {
                    return EdiabasErrorReportReset.ErrorRestState.Undefined;
                }

                try
                {
                    Ediabas.ArgString = string.Empty;
                    Ediabas.ArgBinaryStd = null;
                    Ediabas.ResultsRequests = string.Empty;
                    Ediabas.ExecuteJob(resetJob);
                }
                finally
                {
                    ProcessLogQueue();
                }

                List<Dictionary<string, EdiabasNet.ResultData>> resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);
                if (resultSets.Count > 1)
                {
                    int dictIndex = 0;
                    foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                    {
                        if (dictIndex == 0)
                        {
                            dictIndex++;
                            continue;
                        }

                        if (IsJobStatusOk(resultDictLocal))
                        {
                            errorRestState = EdiabasErrorReportReset.ErrorRestState.Ok;
                            break;
                        }

                        dictIndex++;
                    }
                }

                return errorRestState;
            }
            catch (Exception)
            {
                return EdiabasErrorReportReset.ErrorRestState.Failed;
            }
        }

        public EdiabasErrorReportReset.ErrorRestState ResetError(bool resetIs)
        {
            try
            {
                EdiabasErrorReportReset.ErrorRestState resetState = EdiabasErrorReportReset.ErrorRestState.Undefined;
                string resetJob;
                if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw)
                {
                    resetJob = resetIs ? "IS_LOESCHEN" : "FS_LOESCHEN";
                }
                else
                {
                    if (resetIs)
                    {
                        return EdiabasErrorReportReset.ErrorRestState.Undefined;
                    }

                    resetJob = "Fehlerspeicher_loeschen";
                }

                if (!Ediabas.IsJobExisting(resetJob))
                {
                    return EdiabasErrorReportReset.ErrorRestState.Undefined;
                }

                try
                {
                    Ediabas.ArgString = string.Empty;
                    Ediabas.ArgBinaryStd = null;
                    Ediabas.ResultsRequests = string.Empty;
                    Ediabas.ExecuteJob(resetJob);
                }
                finally
                {
                    ProcessLogQueue();
                }

                List<Dictionary<string, EdiabasNet.ResultData>> resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);
                if (resultSets.Count > 1)
                {
                    string resultName;
                    Dictionary<string, EdiabasNet.ResultData> resultDictCheck;
                    if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw)
                    {
                        resultName = "JOB_STATUS";
                        resultDictCheck = resultSets[1];
                    }
                    else
                    {
                        resultName = "JOBSTATUS";
                        resultDictCheck = resultSets[0];
                    }
                    if (resultDictCheck.TryGetValue(resultName, out EdiabasNet.ResultData resultData))
                    {
                        if (resultData.OpData is string)
                        {
                            // read details
                            string jobStatus = (string)resultData.OpData;
                            if (String.Compare(jobStatus, "OKAY", StringComparison.OrdinalIgnoreCase) == 0)
                            {
                                resetState = EdiabasErrorReportReset.ErrorRestState.Ok;
                            }
                        }
                    }
                }

                if (resetIs)
                {
                    foreach (Tuple<string, string> infoResetJob in SpecialInfoResetJobs)
                    {
                        try
                        {
                            if (Ediabas.IsJobExisting(infoResetJob.Item1))
                            {
                                Ediabas.ArgString = infoResetJob.Item2;
                                Ediabas.ArgBinaryStd = null;
                                Ediabas.ResultsRequests = string.Empty;
                                Ediabas.ExecuteJob(infoResetJob.Item1);
                            }
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                        finally
                        {
                            ProcessLogQueue();
                        }
                    }
                }

                return resetState;
            }
            catch (Exception)
            {
                return EdiabasErrorReportReset.ErrorRestState.Failed;
            }
        }

        public bool ReadErrors(JobReader.EcuInfo ecuInfo, string sgbdResolved, bool readIs, EcuFunctionStructs.EcuVariant ecuVariant, DateTime? lifeStartDate, List <EdiabasErrorReport> errorReportList)
        {
            string errorJob;
            string errorDetailJob = string.Empty;
            string argString = string.Empty;
            if (ActivityCommon.SelectedManufacturer == ActivityCommon.ManufacturerType.Bmw)
            {
                errorJob = readIs ? "IS_LESEN" : "FS_LESEN";
                errorDetailJob = readIs ? "IS_LESEN_DETAIL" : "FS_LESEN_DETAIL";
            }
            else
            {
                if (readIs)
                {
                    return false;
                }

                errorJob = "Fehlerspeicher_abfragen";
                if (!string.IsNullOrEmpty(ecuInfo.VagUdsFileName))
                {
                    argString = "MW_LESEN";
                }
            }

            if (!Ediabas.IsJobExisting(errorJob))
            {
                return false;
            }

            try
            {
                Ediabas.ArgString = argString;
                Ediabas.ArgBinaryStd = null;
                Ediabas.ResultsRequests = string.Empty;
                Ediabas.ExecuteJob(errorJob);
            }
            finally
            {
                ProcessLogQueue();
            }

            List<Dictionary<string, EdiabasNet.ResultData>> resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);

            bool jobOk = false;
            bool jobRejected = false;
            bool saeMode = false;
            if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
            {
                if (resultSets.Count > 0)
                {
                    if (resultSets[0].TryGetValue("JOBSTATUS", out EdiabasNet.ResultData resultData))
                    {
                        if (resultData.OpData is string)
                        {
                            // read details
                            string jobStatus = (string)resultData.OpData;
                            if (String.Compare(jobStatus, "OKAY", StringComparison.OrdinalIgnoreCase) == 0)
                            {
                                jobOk = true;
                            }
                        }
                    }
                }

                if (!jobOk)
                {
                    if (Ediabas.IsJobExisting("FehlerspeicherSAE_abfragen"))
                    {
                        try
                        {
                            Ediabas.ArgString = "MW_LESEN";
                            Ediabas.ArgBinaryStd = null;
                            Ediabas.ResultsRequests = string.Empty;
                            Ediabas.ExecuteJob("FehlerspeicherSAE_abfragen");
                        }
                        finally
                        {
                            ProcessLogQueue();
                        }

                        resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);
                        if (resultSets.Count > 0)
                        {
                            if (resultSets[0].TryGetValue("JOBSTATUS", out EdiabasNet.ResultData resultData))
                            {
                                if (resultData.OpData is string)
                                {
                                    // read details
                                    string jobStatus = (string)resultData.OpData;
                                    if (String.Compare(jobStatus, "OKAY", StringComparison.OrdinalIgnoreCase) == 0)
                                    {
                                        jobOk = true;
                                        saeMode = true;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        jobOk = true;
                    }
                }
            }
            else
            {
                if (resultSets.Count > 1)
                {
                    if (IsJobStatusOk(resultSets[resultSets.Count - 1]))
                    {
                        jobOk = true;
                    }
                    else
                    {
                        jobRejected = true;
                    }
                }
            }

            if (jobOk)
            {
                bool showOnlyRelevant = ActivityCommon.EcuFunctionsActive && ActivityCommon.ShowOnlyRelevantErrors;
                Dictionary<string, EdiabasNet.ResultData> resultDict0 = null;
                int dictIndex = 0;
                foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                {
                    EdiabasNet.ResultData resultData;
                    if (dictIndex == 0)
                    {
                        resultDict0 = resultDictLocal;
                        dictIndex++;
                        continue;
                    }

                    if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
                    {
                        if (resultDictLocal.TryGetValue("FNR_WERT", out resultData))
                        {
                            if (resultData.OpData is Int64)
                            {
                                Dictionary<string, EdiabasNet.ResultData> resultDictTemp = null;
                                MergeResultDictionarys(ref resultDictTemp, resultDictLocal);
                                MergeResultDictionarys(ref resultDictTemp, resultDict0);
                                resultDictTemp.Add("SAE", new EdiabasNet.ResultData(EdiabasNet.ResultType.TypeI, "SAE", (Int64)(saeMode ? 1 : 0)));
                                errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, false, true, true, resultDictTemp));
                            }
                        }
                        dictIndex++;
                        continue;
                    }
                    // BMW only
                    if (resultDictLocal.TryGetValue("F_ORT_NR", out resultData))
                    {
                        if (resultData.OpData is Int64 errorCode)
                        {
                            bool isValid = true;
                            bool isVisible = true;
                            if (ecuVariant != null)
                            {
                                isValid = ActivityCommon.EcuFunctionReader.IsValidFaultCode(errorCode, readIs, ecuVariant, _ruleEvalBmw, out isVisible);
                            }

                            bool readDetail = !showOnlyRelevant;
                            if (isValid && isVisible)
                            {
                                readDetail = true;
                            }

                            bool details = false;
                            if (readDetail && Ediabas.IsJobExisting(errorDetailJob))
                            {
                                // read details
                                Ediabas.ArgString = string.Format("0x{0:X02}", (Int64)resultData.OpData);
                                Ediabas.ArgBinaryStd = null;
                                Ediabas.ResultsRequests = string.Empty;

                                try
                                {
                                    Ediabas.ExecuteJob(errorDetailJob);
                                    details = true;
                                }
                                catch (Exception)
                                {
                                    // no details
                                    details = false;
                                }
                                finally
                                {
                                    ProcessLogQueue();
                                }
                            }

                            if (details)
                            {
                                List<Dictionary<string, EdiabasNet.ResultData>> resultSetsDetail = new List<Dictionary<string, EdiabasNet.ResultData>>(Ediabas.ResultSets);
                                errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, readIs, isValid, isVisible, resultDictLocal, resultSetsDetail)
                                {
                                    EcuVariant = ecuVariant,
                                    LifeStartDate = lifeStartDate
                                });
                            }
                            else
                            {
                                errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, readIs, isValid, isVisible, resultDictLocal)
                                {
                                    EcuVariant = ecuVariant,
                                    LifeStartDate = lifeStartDate
                                });
                            }
                        }
                    }
                    dictIndex++;
                }
            }
            else
            {
                if (!(readIs && jobRejected))
                {
                    errorReportList.Add(new EdiabasErrorReport(ecuInfo.Name, ecuInfo.Sgbd, sgbdResolved, ecuInfo.VagDataFileName, ecuInfo.VagUdsFileName, readIs, true, true)
                    {
                        EcuVariant = ecuVariant,
                        LifeStartDate = lifeStartDate
                    });
                }
            }

            return jobOk;
        }

        public bool ExecuteBmwStandardJob(JobReader.JobInfo jobInfo, bool firstRequestCall, ref MultiMap<string, EdiabasNet.ResultData> resultDict)
        {
            string argString;
            if (firstRequestCall && !string.IsNullOrEmpty(jobInfo.ArgsFirst))
            {
                argString = jobInfo.ArgsFirst;
            }
            else
            {
                argString = jobInfo.Args;
            }

            bool parameterChanged = false;
            List<string> edArgList = new List<string>();
            bool statMbBlock = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStatMwBlock, StringComparison.OrdinalIgnoreCase) == 0;
            bool statBlock = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStatBlock, StringComparison.OrdinalIgnoreCase) == 0;
            bool statRead = string.Compare(jobInfo.Name, XmlToolActivity.JobReadStat, StringComparison.OrdinalIgnoreCase) == 0;
            if ((statMbBlock || statBlock || statRead) && jobInfo.ArgLimit > 0)
            {
                List<string> argList = argString.Split(";").ToList();
                int? argStartBlock = null;
                StringBuilder sbArgStart = new StringBuilder();
                bool validArg = false;
                if (statMbBlock)
                {
                    if (argList.Count >= 1)
                    {
                        validArg = string.IsNullOrEmpty(jobInfo.ArgsFirst) && string.Compare(argList[0].Trim(), "JA", StringComparison.OrdinalIgnoreCase) == 0;
                        sbArgStart.Append(argList[0]);
                        argList.RemoveAt(0);
                    }
                }
                else if (statBlock)
                {
                    if (argList.Count >= 3)
                    {
                        Int64 blockNumber = EdiabasNet.StringToValue(argList[0], out bool valid);
                        if (valid)
                        {
                            argStartBlock = (int)blockNumber;
                        }
                        argList.RemoveAt(0);

                        validArg = argStartBlock.HasValue;
                        sbArgStart.Append(argList[0]);
                        argList.RemoveAt(0);

                        sbArgStart.Append(";");
                        sbArgStart.Append(argList[0]);
                        argList.RemoveAt(0);
                    }
                }
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                else if (statRead)
                {
                    if (argList.Count >= 1)
                    {
                        validArg = string.IsNullOrEmpty(jobInfo.ArgsFirst);
                        sbArgStart.Append(argList[0]);
                        argList.RemoveAt(0);
                    }
                }

                if (validArg && argList.Count >= 1)
                {
                    for (; ; )
                    {
                        StringBuilder sbArg = new StringBuilder();
                        if (argStartBlock.HasValue)
                        {
                            int blockNumber = argStartBlock.Value + edArgList.Count;
                            sbArg.Append(string.Format(CultureInfo.InvariantCulture, "{0}", blockNumber));
                            sbArg.Append(";");
                        }
                        sbArg.Append(sbArgStart);

                        int argCount = 0;
                        while (argList.Count > 0)
                        {
                            if (argCount >= jobInfo.ArgLimit)
                            {
                                break;
                            }

                            sbArg.Append(";");
                            sbArg.Append(argList[0]);
                            argList.RemoveAt(0);
                            argCount++;
                        }

                        if (argCount == 0)
                        {
                            break;
                        }

                        edArgList.Add(sbArg.ToString());
                    }
                }
            }

            if (edArgList.Count == 0)
            {
                edArgList.Add(argString);
            }

            int edArgIndex = 0;
            foreach (string edArg in edArgList)
            {
                if (edArgList.Count > 1 && ActivityCommon.AutoTourActive && _autoTourJobValueEnd > _autoTourJobValueStart)
                {
                    // a job with many data identifiers is read in many requests, the progress must move with each of them
                    // (also if the request is rejected and delivers no value)
                    _autoTourValueNumber = _autoTourJobValueStart +
                        (int) ((long) (_autoTourJobValueEnd - _autoTourJobValueStart) * edArgIndex / edArgList.Count);
                }
                if (edArgList.Count > 1 && ActivityCommon.AutoTourActive && _autoTourJobWorkEnd > _autoTourJobWorkStart)
                {
                    _autoTourWorkNumber = _autoTourJobWorkStart +
                        (int) ((long) (_autoTourJobWorkEnd - _autoTourJobWorkStart) * edArgIndex / edArgList.Count);
                }
                edArgIndex++;

                bool requestFailed = false;
                for (int requestTry = 0; ; requestTry++)
                {
                    try
                    {
                        Ediabas.ArgString = edArg;
                        Ediabas.ArgBinaryStd = null;
                        Ediabas.ResultsRequests = jobInfo.Results;
                        Ediabas.ExecuteJob(jobInfo.Name);
                        _autoTourRequestFailStreak = 0;
                        break;
                    }
                    catch (Exception ex) when (edArgList.Count > 1 && ActivityCommon.AutoTourActive && !AbortEdiabasJob() &&
                                               string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId) &&
                                               !(ex is EdiabasNet.EdiabasNetException ediabasEx && ediabasEx.ErrorCode == EdiabasNet.ErrorCodes.EDIABAS_IFH_0018))
                    {
                        // a job with many data identifiers is read in many requests: repeat only the failed request,
                        // repeating the whole job would read all identifiers again from the start
                        if (requestTry < AutoTourJobRetries)
                        {
                            AutoTourResyncInterface();
                            continue;
                        }

                        _autoTourRequestFailStreak++;
                        if (_autoTourRequestFailStreak >= AutoTourErrorStreakLimit)
                        {   // the connection is probably lost, the job level handler decides
                            _autoTourRequestFailStreak = 0;
                            throw;
                        }

                        // this request stays empty, continue with the next one
                        requestFailed = true;
                        break;
                    }
                    finally
                    {
                        ProcessLogQueue();
                    }
                }

                if (requestFailed)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(jobInfo.RawTelegrams))
                {
                    string[] rawTelegrams = jobInfo.RawTelegrams.Split(';');
                    for (int telIdx = 0; telIdx < rawTelegrams.Length; telIdx++)
                    {
                        string rawTelegram = rawTelegrams[telIdx].Replace(" ", string.Empty);
                        byte[] sendData = EdiabasNet.HexToByteArray(rawTelegram);
                        if (sendData.Length > 0)
                        {
                            bool funcAddress = false;
                            if (Ediabas.EdInterfaceClass.BmwFastProtocol)
                            {
                                funcAddress = (sendData[0] & 0xC0) == 0xC0;     // functional address
                            }

                            List<byte> responseList = new List<byte>();
                            for (; ; )
                            {
                                bool dataReceived = false;
                                try
                                {
                                    if (Ediabas.EdInterfaceClass.TransmitData(sendData, out byte[] receiveData) && receiveData?.Length > 0)
                                    {
                                        dataReceived = true;
                                        responseList.AddRange(receiveData);
                                    }
                                }
                                catch (Exception)
                                {
                                    // ignored
                                }

                                if (!funcAddress || !dataReceived)
                                {
                                    break;
                                }

                                if (AbortEdiabasJob())
                                {
                                    break;
                                }

                                sendData = Array.Empty<byte>();
                            }

                            if (responseList.Count > 0)
                            {
                                string telName = string.Format(CultureInfo.InvariantCulture, "RAW_TELEGRAM_{0}", telIdx + 1);
                                Dictionary<string, EdiabasNet.ResultData> resultDictTel = new Dictionary<string, EdiabasNet.ResultData>
                                {
                                    { telName, new EdiabasNet.ResultData(EdiabasNet.ResultType.TypeY, telName, responseList.ToArray()) }
                                };

                                if (string.IsNullOrEmpty(jobInfo.Id))
                                {
                                    MergeResultDictionarys(ref resultDict, resultDictTel, jobInfo.Name + "#");
                                }
                                else
                                {
                                    MergeResultDictionarys(ref resultDict, resultDictTel, jobInfo.Id + "#");
                                }
                            }

                            if (AbortEdiabasJob())
                            {
                                break;
                            }
                        }
                    }
                }

                List<Dictionary<string, EdiabasNet.ResultData>> resultSets = Ediabas.ResultSets;
                if (resultSets != null && resultSets.Count >= 2)
                {
                    int dictIndex = 0;
                    foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                    {
                        if (dictIndex == 0)
                        {
                            dictIndex++;
                            continue;
                        }

                        if (resultDictLocal.TryGetValue("JOB_MESSAGE", out EdiabasNet.ResultData resultDataMsg))
                        {
                            if (resultDataMsg.OpData is string messageText)
                            {
                                Regex maxArgRegex = new Regex(@"MAX_ARGUMENT_STATUS_LESEN\s*=\s*'([0-9]+)'", RegexOptions.Singleline | RegexOptions.IgnoreCase);
                                MatchCollection argMatches = maxArgRegex.Matches(messageText);
                                if (argMatches.Count == 1 && argMatches[0].Groups.Count == 2)
                                {
                                    string maxArgs = argMatches[0].Groups[1].Value;
                                    if (int.TryParse(maxArgs, NumberStyles.Integer, CultureInfo.InvariantCulture, out int argLimit))
                                    {
                                        if (argLimit > 0 && jobInfo.ArgLimit != argLimit)
                                        {
                                            jobInfo.ArgLimit = argLimit;
                                            parameterChanged = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(jobInfo.Id))
                        {
                            MergeResultDictionarys(ref resultDict, resultDictLocal, jobInfo.Name + "#");
                            if (statRead && jobInfo.ArgLimit == 1)
                            {
                                // single data identifier request: additionally provide the results qualified by the identifier
                                string[] edArgParts = edArg.Split(';');
                                if (edArgParts.Length == 2 && !string.IsNullOrWhiteSpace(edArgParts[1]))
                                {
                                    MergeResultDictionarys(ref resultDict, resultDictLocal, jobInfo.Name + "#" + edArgParts[1].Trim() + "#");
                                }
                            }
                        }
                        else
                        {
                            MergeResultDictionarys(ref resultDict, resultDictLocal, jobInfo.Id + "#" + dictIndex + "#");
                        }
                        dictIndex++;
                    }
                }
            }

            return parameterChanged;
        }

        public static bool IsJobStatusOk(Dictionary<string, EdiabasNet.ResultData> resultDict)
        {
            if (resultDict.TryGetValue("JOB_STATUS", out EdiabasNet.ResultData resultData))
            {
                if (resultData.OpData is string)
                {
                    // read details
                    string jobStatus = (string)resultData.OpData;
                    if (String.Compare(jobStatus, "OKAY", StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static void MergeResultDictionarys(ref Dictionary<string, EdiabasNet.ResultData> resultDict, Dictionary<string, EdiabasNet.ResultData> mergeDict, string prefix = null)
        {
            if (resultDict == null)
            {
                resultDict = new Dictionary<string, EdiabasNet.ResultData>();
            }

            foreach (string key in mergeDict.Keys)
            {
                string newKey = key;
                if (prefix != null)
                {
                    newKey = (prefix + key).ToUpperInvariant();
                }
                if (!resultDict.ContainsKey(newKey))
                {
                    resultDict.Add(newKey, mergeDict[key]);
                }
            }
        }

        public static void MergeResultDictionarys(ref MultiMap<string, EdiabasNet.ResultData> resultDict, Dictionary<string, EdiabasNet.ResultData> mergeDict, string prefix = null)
        {
            if (resultDict == null)
            {
                resultDict = new MultiMap<string,EdiabasNet.ResultData>();
            }

            foreach (string key in mergeDict.Keys)
            {
                string newKey = key;
                if (prefix != null)
                {
                    newKey = (prefix + key).ToUpperInvariant();
                }
                resultDict.Add(newKey, mergeDict[key]);
            }
        }

        public static EcuFunctionStructs.EcuFixedFuncStruct GetEcuFixedFuncStruct(string sgbd, JobReader.JobInfo jobInfo)
        {
            if (ActivityCommon.SelectedManufacturer != ActivityCommon.ManufacturerType.Bmw)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(jobInfo.FixedFuncStructId))
            {
                return null;
            }

            EcuFunctionStructs.EcuVariant ecuVariant = null;
            if (ActivityCommon.EcuFunctionsActive && ActivityCommon.EcuFunctionReader != null)
            {
                string ecuSgbdName = sgbd ?? string.Empty;
                ecuVariant = ActivityCommon.EcuFunctionReader.GetEcuVariantCached(ecuSgbdName);
            }

            if (ecuVariant == null)
            {
                return null;
            }

            List<Tuple<EcuFunctionStructs.EcuFixedFuncStruct, EcuFunctionStructs.EcuFuncStruct>> fixedFuncStructList = ActivityCommon.EcuFunctionReader.GetFixedFuncStructList(ecuVariant);
            foreach (var ecuFixedFuncStructPair in fixedFuncStructList)
            {
                EcuFunctionStructs.EcuFixedFuncStruct ecuFixedFuncStruct = ecuFixedFuncStructPair.Item1;
                if (ecuFixedFuncStruct.IdPresent(jobInfo.FixedFuncStructId, jobInfo.UseCompatIds))
                {
                    return ecuFixedFuncStruct;
                }
            }

            return null;
        }

        public static List<EcuFunctionResult> ExecuteEcuJobs(EdiabasNet ediabas, EcuFunctionStructs.EcuFixedFuncStruct ecuFixedFuncStruct,
            string ecuJobId = null, bool useCompatIds = false, EcuFunctionStructs.EcuJob.PhaseType phaseType = EcuFunctionStructs.EcuJob.PhaseType.Unknown)
        {
            List<EcuFunctionResult> ecuFunctionResultList = new List<EcuFunctionResult>();
            EcuFunctionStructs.EcuFixedFuncStruct.NodeClassType nodeClassType = ecuFixedFuncStruct.GetNodeClassType();
            List<EcuFunctionStructs.EcuJob> ecuJobList = new List<EcuFunctionStructs.EcuJob>();
            if (ecuFixedFuncStruct.EcuJobList != null)
            {
                foreach (EcuFunctionStructs.EcuJob ecuJob in ecuFixedFuncStruct.EcuJobList)
                {
                    if (string.IsNullOrEmpty(ecuJobId) || ecuJob.IdPresent(ecuJobId, useCompatIds))
                    {
                        bool addJob = false;
                        if (nodeClassType == EcuFunctionStructs.EcuFixedFuncStruct.NodeClassType.ControlActuator &&
                            phaseType != EcuFunctionStructs.EcuJob.PhaseType.Unknown)
                        {
                            if (ecuJob.GetPhaseType() == phaseType)
                            {
                                addJob = true;
                            }
                        }
                        else
                        {
                            addJob = true;
                        }

                        if (addJob)
                        {
                            ecuJobList.Add(ecuJob);
                        }
                    }
                }
            }

            if (nodeClassType == EcuFunctionStructs.EcuFixedFuncStruct.NodeClassType.ControlActuator)
            {
                ecuJobList = ecuJobList.OrderBy(ecuJob => ecuJob.Rank.ConvertToInt()).ToList();
            }

            foreach (EcuFunctionStructs.EcuJob ecuJob in ecuJobList)
            {
                List<EcuFunctionResult> resultList = ExecuteEcuJob(ediabas, ecuJob, ecuFixedFuncStruct);
                if (resultList == null)
                {
                    return null;
                }

                if (resultList.Count > 0)
                {
                    ecuFunctionResultList.AddRange(resultList);
                }
            }

            return ecuFunctionResultList;
        }

        public static List<EcuFunctionResult> ExecuteEcuJob(EdiabasNet ediabas, EcuFunctionStructs.EcuJob ecuJob, EcuFunctionStructs.EcuFixedFuncStruct ecuFixedFuncStruct)
        {
            EcuFunctionStructs.EcuFixedFuncStruct.NodeClassType nodeClassType = ecuFixedFuncStruct.GetNodeClassType();
            StringBuilder sbParameter = new StringBuilder();
            if (ecuJob.EcuJobParList != null)
            {
                // from: RheingoldCoreFramework.dll BMW.Rheingold.CoreFramework.DatabaseProvider.XEP_ECUJOBSEX.GetParameterString
                foreach (EcuFunctionStructs.EcuJobParameter ecuJobParameter in ecuJob.EcuJobParList.OrderBy(x => x.Name))
                {
                    if (sbParameter.Length > 0)
                    {
                        sbParameter.Append(";");
                    }
                    sbParameter.Append(ecuJobParameter.Value);
                }
            }

#if DEBUG
            Log.Info(Tag, string.Format("ExecuteEcuJob EcuJob: {0}", ecuJob));
            string ecuName = Path.GetFileNameWithoutExtension(ediabas.SgbdFileName) ?? string.Empty;
            Log.Info(Tag, string.Format("ExecuteEcuJob Ecu: {0}, Name: {1}, Params: {2}", ecuName, ecuJob.Name, sbParameter));
#endif
            ediabas.ArgString = sbParameter.ToString();
            ediabas.ArgBinaryStd = null;
            ediabas.ResultsRequests = string.Empty;
            ediabas.ExecuteJob(ecuJob.Name);

            bool jobOk = false;
            List<Dictionary<string, EdiabasNet.ResultData>> resultSets = new List<Dictionary<string, EdiabasNet.ResultData>>(ediabas.ResultSets);
            if (resultSets.Count > 1)
            {
                int dictIndex = 0;
                foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                {
                    if (dictIndex == 0)
                    {
                        dictIndex++;
                        continue;
                    }

                    if (IsJobStatusOk(resultDictLocal))
                    {
                        jobOk = true;
                        break;
                    }

                    dictIndex++;
                }
            }

#if DEBUG
            Log.Info(Tag, string.Format("ExecuteEcuJob Status: {0}", jobOk));
#endif
            List<EcuFunctionResult> ecuFunctionResultList = null;
            if (jobOk)
            {
                ecuFunctionResultList = new List<EcuFunctionResult>();
                if (ecuJob.EcuJobResultList != null)
                {
                    foreach (EcuFunctionStructs.EcuJobResult ecuJobResult in ecuJob.EcuJobResultList)
                    {
                        if (ecuJobResult.EcuFuncRelevant.ConvertToInt() <= 0)
                        {
                            continue;
                        }

                        int dictIndex = 0;
                        foreach (Dictionary<string, EdiabasNet.ResultData> resultDictLocal in resultSets)
                        {
                            if (dictIndex == 0)
                            {
                                dictIndex++;
                                continue;
                            }

                            bool statusOk = IsJobStatusOk(resultDictLocal);
                            if (statusOk)
                            {
                                if (resultDictLocal.TryGetValue(ecuJobResult.Name.ToUpperInvariant(), out EdiabasNet.ResultData resultData))
                                {
                                    if (ecuJobResult.EcuFuncRelevant.ConvertToInt() > 0)
                                    {
                                        string resultString = null;
                                        double? resultValue = null;
                                        if (ecuJobResult.EcuResultStateValueList != null && ecuJobResult.EcuResultStateValueList.Count > 0)
                                        {
                                            EcuFunctionStructs.EcuResultStateValue ecuResultStateValue = MatchEcuResultStateValue(ecuJobResult.EcuResultStateValueList, resultData);
                                            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                                            if (ecuResultStateValue != null)
                                            {
                                                resultString = ecuResultStateValue.Title?.GetTitle(LocaleUtils.GetCurrentLanguageStatic());
                                            }
                                        }

                                        if (resultString == null)
                                        {
                                            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                                            if (nodeClassType == EcuFunctionStructs.EcuFixedFuncStruct.NodeClassType.Identification)
                                            {
                                                resultString = ConvertEcuResultValueIdent(resultData, out resultValue);
                                            }
                                            else
                                            {
                                                resultString = ConvertEcuResultValueStatus(ecuJobResult, resultData, out resultValue);
                                            }
                                        }

                                        ecuFunctionResultList.Add(new EcuFunctionResult(ecuFixedFuncStruct, ecuJob, ecuJobResult, resultData, resultString, resultValue));
                                    }
                                }
                            }
                            dictIndex++;
                        }
                    }
                }
            }

            return ecuFunctionResultList;
        }

        // from: RheingoldCoreFramework.dll BMW.Rheingold.CoreFramework.FormatConverter.ConvertECUResultToString
        public static string ConvertEcuResultValueIdent(EdiabasNet.ResultData resultData, out double? resultValue)
        {
            resultValue = null;
            try
            {
                string result = string.Empty;
                if (resultData.OpData is Int64)
                {
                    Int64 value = (Int64)resultData.OpData;
                    result = value.ToString(CultureInfo.InvariantCulture);
                    resultValue = value;
                }
                else if (resultData.OpData is Double)
                {
                    Double value = (Double)resultData.OpData;
                    result = value.ToString("0.00", CultureInfo.InvariantCulture);
                    resultValue = value;
                }
                else if (resultData.OpData is string)
                {
                    string value = (string)resultData.OpData;
                    result = value;
                    try
                    {
                        resultValue = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
                else if (resultData.OpData.GetType() == typeof(byte[]))
                {
                    StringBuilder sb = new StringBuilder();
                    byte[] data = (byte[])resultData.OpData;
                    foreach (byte value in data)
                    {
                        sb.Append(string.Format(CultureInfo.InvariantCulture, "{0:X02} ", value));
                    }
                    result = sb.ToString();
                }

                return result;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        // from: RheingoldPresentationFramework.dll BMW.Rheingold.PresentationFramework.FUWFormatConverter.Convert
        public static string ConvertEcuResultValueEnv(EdiabasNet.ResultData resultData, out double? resultValue)
        {
            resultValue = null;
            try
            {
                string result = string.Empty;
                if (resultData.OpData is Int64)
                {
                    Int64 value = (Int64)resultData.OpData;
                    result = value.ToString(CultureInfo.InvariantCulture);
                    resultValue = value;
                }
                else if (resultData.OpData is Double)
                {
                    Double value = (Double)resultData.OpData;
                    result = string.Format(CultureInfo.InvariantCulture, "{0:0.##}", value);
                    resultValue = value;
                }
                else if (resultData.OpData is string)
                {
                    string value = (string)resultData.OpData;
                    result = value;
                }

                return result;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public static string ConvertEcuEnvCondResultValue(EcuFunctionStructs.EcuEnvCondLabel envCondLabel, EdiabasNet.ResultData resultData, out double? resultValue)
        {
            resultValue = null;
            if (resultData == null)
            {
                return null;
            }

            string resultString = null;
            if (envCondLabel != null && envCondLabel.EcuResultStateValueList != null && envCondLabel.EcuResultStateValueList.Count > 0)
            {
                EcuFunctionStructs.EcuResultStateValue ecuResultStateValue = MatchEcuResultStateValue(envCondLabel.EcuResultStateValueList, resultData);
                // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                if (ecuResultStateValue != null)
                {
                    resultString = ecuResultStateValue.Title?.GetTitle(LocaleUtils.GetCurrentLanguageStatic());
                }
            }

            if (resultString == null)
            {
                resultString = ConvertEcuResultValueEnv(resultData, out resultValue);
            }

            return resultString;
        }

        // from: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.ConvertResultValue
        public static string ConvertEcuResultValueStatus(EcuFunctionStructs.EcuJobResult ecuJobResult, EdiabasNet.ResultData resultData, out double? resultValue)
        {
            resultValue = null;
            try
            {
                // corresponds to: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.FindMatchingValue
                string result = string.Empty;
                double? number = null;
                if (resultData.OpData is Int64)
                {
                    Int64 value = (Int64)resultData.OpData;
                    result = value.ToString(CultureInfo.InvariantCulture);
                    number = value;
                }
                else if (resultData.OpData is Double)
                {
                    Double value = (Double)resultData.OpData;
                    result = value.ToString(CultureInfo.InvariantCulture);
                    number = value;
                }
                else if (resultData.OpData is string)
                {
                    // corresponds to: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.TryConvertToDecimal
                    string value = (string)resultData.OpData;
                    result = value;
                    try
                    {
                        number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }
                }
                else if (resultData.OpData.GetType() == typeof(byte[]))
                {
                    StringBuilder sb = new StringBuilder();
                    byte[] data = (byte[])resultData.OpData;
                    foreach (byte value in data)
                    {
                        sb.Append(string.Format(CultureInfo.InvariantCulture, "{0:X02} ", value));
                    }
                    result = sb.ToString();
                }

                if (number != null)
                {
                    double mult = 1;
                    double offset = 0;

                    try
                    {
                        mult = Convert.ToDouble(ecuJobResult.Mult, CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    try
                    {
                        offset = Convert.ToDouble(ecuJobResult.Offset, CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        // ignored
                    }

                    number = number.Value * mult + offset;
                    resultValue = number.Value;

                    result = UseEcuResultNumberFormat(number.Value, ecuJobResult);
                    if (string.IsNullOrEmpty(result))
                    {
                        result = TryEcuResultRounding(number.Value, ecuJobResult);
                    }

                    if (string.IsNullOrEmpty(result))
                    {
                        result = number.ToString();
                    }
                }

                if (!string.IsNullOrWhiteSpace(ecuJobResult.Unit))
                {
                    result += " " + ecuJobResult.Unit;
                }

                return result;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        // from: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.CheckAndUseNumberFormat
        public static string UseEcuResultNumberFormat(double value, EcuFunctionStructs.EcuJobResult ecuJobResult)
        {
            try
            {
                string numberFormat = ecuJobResult.NumberFormat;
                if (string.IsNullOrWhiteSpace(numberFormat))
                {
                    return null;
                }

                if (numberFormat.Contains(","))
                {
                    numberFormat = numberFormat.Replace(",", ".");
                }

                if (numberFormat.Contains("#"))
                {
                    int index = numberFormat.IndexOf(".", StringComparison.Ordinal);
                    if (-1 < index && index < numberFormat.Length - 1)
                    {
                        numberFormat = "{0:0." + numberFormat.Substring(numberFormat.IndexOf('.') + 1) + "}";
                    }
                    else
                    {
                        numberFormat = "{0:0}";
                    }
                }
                else
                {
                    numberFormat = "{0:" + numberFormat + "}";
                }

                string result = string.Format(CultureInfo.InvariantCulture, numberFormat, value);
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // from: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.TryRounding
        public static string TryEcuResultRounding(double value, EcuFunctionStructs.EcuJobResult ecuJobResult)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ecuJobResult.NumberFormat))
                {
                    return null;
                }

                string result;
                if (!string.IsNullOrWhiteSpace(ecuJobResult.Round) && ecuJobResult.Round.ConvertToInt() > 0)
                {
                    // from: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.RoundLastDigit
                    string text = value.ToString(CultureInfo.InvariantCulture);
                    int num = text.Contains(".") ? text.LastIndexOf(".", StringComparison.Ordinal) : text.LastIndexOf(",", StringComparison.Ordinal);
                    int length = text.Substring(num + 1, text.Length - num - 1).Length;
                    double number = Math.Round(value, length - 1, MidpointRounding.ToEven);
                    result = number.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    result = string.Format(CultureInfo.InvariantCulture, "{0:0.00}", value);
                }
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static List<string> ConvertFaultCodeError(Context context, Int64 errorCode, bool info, EdiabasErrorReport errorReport, EcuFunctionStructs.EcuVariant ecuVariant)
        {
            List<string> resultList = new List<string>();
            string language = LocaleUtils.GetCurrentLanguageStatic(false, context);
            EcuFunctionStructs.EcuFaultCodeLabel ecuFaultCodeLabel = ActivityCommon.EcuFunctionReader.GetFaultCodeLabel(errorCode, info, ecuVariant);
            if (ecuFaultCodeLabel != null)
            {
                string label = ecuFaultCodeLabel.Title.GetTitle(language);
                if (!string.IsNullOrEmpty(label))
                {
                    resultList.Add(label);
                }
            }

            if (resultList.Count == 0)
            {
                return resultList;
            }

            List<EcuFunctionStructs.EcuFaultModeLabel> ecuFaultModeLabelList = ActivityCommon.EcuFunctionReader.GetFaultModeLabelList(errorCode, info, ecuVariant);
            if (ecuFaultModeLabelList != null)
            {
                List<Tuple<string, bool>> faultModeResultList = ErrorFaultModeResultList.ToList();
                Int64 typeCount = ActivityMain.GetResultInt64(errorReport.ErrorDict, "F_ART_ANZ", out bool found);
                if (!found || typeCount == 0)
                {
                    typeCount = 1;
                }

                for (int index = 0; index < typeCount; index++)
                {
                    string typeName = string.Format(CultureInfo.InvariantCulture, "F_ART{0}_NR", index + 1);
                    faultModeResultList.Add(new Tuple<string, bool>(typeName, false));
                }

                StringBuilder sbDetail = new StringBuilder();
                foreach (Tuple<string, bool> faultModeResult in faultModeResultList)
                {
                    Int64 modeNumber = ActivityMain.GetResultInt64(errorReport.ErrorDict, faultModeResult.Item1, out found);
                    if (found)
                    {
                        if (!faultModeResult.Item2 || modeNumber != 0)
                        {
                            EcuFunctionStructs.EcuFaultModeLabel ecuFaultModeLabel =
                                ActivityCommon.EcuFunctionReader.GetFaultModeLabelMatchList(ecuFaultModeLabelList, modeNumber).LastOrDefault();
                            if (ecuFaultModeLabel != null)
                            {
                                string label = ecuFaultModeLabel.Title.GetTitle(language);
                                if (!string.IsNullOrEmpty(label))
                                {
                                    if (sbDetail.Length > 0)
                                    {
                                        sbDetail.Append(", ");
                                    }
                                    sbDetail.Append(label);
                                }
                            }
                        }
                    }
                }

                resultList.Add(sbDetail.ToString());
            }

            return resultList;
        }

        // from: RheingoldDiagnostics.dll BMW.Rheingold.Diagnostics.VehicleIdent.SetDTCDetailValues
        public static string ConvertEnvCondErrorDetail(Context context, EdiabasErrorReport errorReport, List<EcuFunctionStructs.EcuEnvCondLabel> envCondLabelList)
        {
            OrderedDictionary detailDict = new OrderedDictionary();
            if (errorReport.ErrorDetailSet == null)
            {
                ConvertEnvCondErrorDetailSingle(context, errorReport, ref detailDict, errorReport.ErrorDict, envCondLabelList);
            }
            else
            {
                int dictIndex = 0;
                foreach (Dictionary<string, EdiabasNet.ResultData> errorDetail in errorReport.ErrorDetailSet)
                {
                    if (dictIndex == 0)
                    {
                        dictIndex++;
                        continue;
                    }

                    Int64 envCount = ActivityMain.GetResultInt64(errorDetail, "F_UW_ANZ", out bool countFound);
                    if (!countFound || envCount < 1)
                    {
                        dictIndex++;
                        continue;
                    }

                    ConvertEnvCondErrorDetailSingle(context, errorReport, ref detailDict, errorDetail, envCondLabelList);
                    dictIndex++;
                }
            }

#if false   // test code for result states
            if (envCondLabelList != null)
            {
                int iTextIndex = 0;
                Dictionary<string, int> envCountTestDict = new Dictionary<string, int>();
                foreach (EcuFunctionStructs.EcuEnvCondLabel envCondLabel in envCondLabelList)
                {
                    string language = LocaleUtils.GetCurrentLanguageStatic(false, context);
                    if (envCondLabel.EcuResultStateValueList != null && envCondLabel.EcuResultStateValueList.Count > 0)
                    {
                        string envName = envCondLabel.Title?.GetTitle(language);
                        if (!string.IsNullOrWhiteSpace(envName))
                        {
                            envName = envName.Trim();
                            try
                            {
                                Int64 testVal = Convert.ToInt64(envCondLabel.EcuResultStateValueList[^1].StateValue, CultureInfo.InvariantCulture);
                                EdiabasNet.ResultData testDataVal = new EdiabasNet.ResultData(EdiabasNet.ResultType.TypeI, "test", testVal);
                                string envVal = ConvertEcuEnvCondResultValue(envCondLabel, testDataVal, out double? _) ?? string.Empty;
                                if (!string.IsNullOrWhiteSpace(envVal))
                                {
                                    AddEnvCondErrorDetail(ref detailDict, envCountTestDict, envName, "@T" + iTextIndex.ToString(CultureInfo.InvariantCulture), envVal);
                                }
                            }
                            catch (Exception)
                            {
                                // ignored
                            }
                        }
                    }

                    iTextIndex++;
                }
            }
#endif

            if (detailDict.Count == 0)
            {
                return null;
            }

            StringBuilder sbResult = new StringBuilder();
            sbResult.Append(context.GetString(Resource.String.error_env_title));

            foreach (DictionaryEntry detailEntry in detailDict)
            {
                if (detailEntry.Value is EnvCondDetailInfo envCondDetailInfo && envCondDetailInfo.ValueList.Count > 0)
                {
                    sbResult.Append("\r\n- ");
                    if (envCondDetailInfo.Index.HasValue && envCondDetailInfo.Index.Value > 0)
                    {
                        sbResult.Append(string.Format(CultureInfo.InvariantCulture, "({0}.) ", envCondDetailInfo.Index + 1));
                    }

                    StringBuilder sbDetail = new StringBuilder();
                    sbDetail.Append(envCondDetailInfo.Name);
                    sbDetail.Append(": ");
                    int index = 0;
                    foreach (string value in envCondDetailInfo.ValueList)
                    {
                        if (index > 0)
                        {
                            sbDetail.Append(" | ");
                        }

                        sbDetail.Append(value);
                        index++;
                    }

                    sbResult.Append(sbDetail.ToString());
                }
            }

            return sbResult.ToString();
        }

        // from: RheingoldDiagnostics.dll BMW.Rheingold.Diagnostics.VehicleIdent.doECUReadFS, doECUReadFSDetails
        public static bool ConvertEnvCondErrorDetailSingle(Context context, EdiabasErrorReport errorReport, ref OrderedDictionary detailDict, Dictionary<string, EdiabasNet.ResultData> errorDetail, List<EcuFunctionStructs.EcuEnvCondLabel> envCondLabelList)
        {
            if (errorDetail == null)
            {
                return false;
            }

            string language = LocaleUtils.GetCurrentLanguageStatic(false, context);
            Int64 envCount = ActivityMain.GetResultInt64(errorDetail, "F_UW_ANZ", out bool countFound);
            if (!countFound || envCount < 1)
            {
                return false;
            }

            Dictionary<string, int> envCountDict = new Dictionary<string, int>();
            ConvertEnvCondErrorStd(ref envCountDict, ref detailDict, context, errorReport, errorDetail, envCondLabelList);

            if (envCondLabelList != null)
            {
                for (int index = 0; index < envCount; index++)
                {
                    string envNumName = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_NR", index + 1);
                    Int64 envNum = ActivityMain.GetResultInt64(errorDetail, envNumName, out bool numFound);

                    string envValName = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_WERT", index + 1);
                    bool valueFound = errorDetail.TryGetValue(envValName.ToUpperInvariant(), out EdiabasNet.ResultData resultDataVal);
                    string envUnitName = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_EINH", index + 1);
                    string envUnit = ActivityMain.GetResultString(errorDetail, envUnitName, out bool unitFound);
                    if (!unitFound)
                    {
                        envUnit = string.Empty;
                    }

                    if (numFound && valueFound)
                    {
                        EcuFunctionStructs.EcuEnvCondLabel envCondLabel = ActivityCommon.EcuFunctionReader.GetEnvCondLabelMatchList(envCondLabelList, envNum).LastOrDefault();
                        if (envCondLabel != null)
                        {
                            string envName = envCondLabel.Title?.GetTitle(language);
                            if (!string.IsNullOrWhiteSpace(envName))
                            {
                                envName = envName.Trim();
                                string envVal = ConvertEcuEnvCondResultValue(envCondLabel, resultDataVal, out double? _) ?? string.Empty;
                                if (!string.IsNullOrWhiteSpace(envVal))
                                {
                                    envVal = envVal.Trim();
                                    if (!string.IsNullOrWhiteSpace(envCondLabel.Unit))
                                    {
                                        envUnit = envCondLabel.Unit;
                                    }

                                    StringBuilder sbValue = new StringBuilder();
                                    sbValue.Append(envVal);
                                    if (!string.IsNullOrWhiteSpace(envUnit))
                                    {
                                        sbValue.Append(" ");
                                        sbValue.Append(envUnit.Trim());
                                    }

                                    AddEnvCondErrorDetail(ref detailDict, ref envCountDict, envName, "@" + envNum.ToString(CultureInfo.InvariantCulture), sbValue.ToString());
                                }
                            }
                        }
                    }
                }
            }

            foreach (KeyValuePair<string, int> envCountPair in envCountDict)
            {
                if (envCountPair.Value > 0)
                {
                    for (int index = 0; index <= envCountPair.Value; index++)
                    {
                        string detailKey = envCountPair.Key + "_" + index.ToString(CultureInfo.InvariantCulture);
                        if (detailDict[detailKey] is EnvCondDetailInfo envCondDetailInfo)
                        {
                            envCondDetailInfo.Index = index;
                        }
                    }
                }
            }

            return true;
        }

        public static bool ConvertEnvCondErrorStd(ref Dictionary<string, int> envCountDict, ref OrderedDictionary detailDict, Context context, EdiabasErrorReport errorReport, Dictionary<string, EdiabasNet.ResultData> errorDetail, List<EcuFunctionStructs.EcuEnvCondLabel> envCondLabelList)
        {
            DateTime? lifeStartDate = errorReport.LifeStartDate;
            string language = LocaleUtils.GetCurrentLanguageStatic(false, context);
            int envCondIndex = 0;
            foreach (EnvCondResultInfo envCondResult in ErrorEnvCondResultList)
            {
                string envCondName = envCondResult.Result;
                string envValText = null;
                bool valueFound = errorDetail.TryGetValue(envCondName.ToUpperInvariant(), out EdiabasNet.ResultData resultDataVal);
                if (!valueFound && string.Compare(envCondName, "F_UW_KM", StringComparison.OrdinalIgnoreCase) == 0)
                {
                    string kmText = GetEnvCondKmLast(errorDetail);
                    if (!string.IsNullOrEmpty(kmText))
                    {
                        envValText = kmText;
                    }
                }

                if (valueFound || !string.IsNullOrEmpty(envValText))
                {
                    string envName = null;
                    EcuFunctionStructs.EcuEnvCondLabel envCondLabel = null;
                    if (envCondLabelList != null)
                    {
                        envCondLabel = ActivityCommon.EcuFunctionReader.GetEnvCondLabelMatchList(envCondLabelList, envCondName).LastOrDefault();
                    }

                    if (envCondLabel != null)
                    {
                        envName = envCondLabel.Title?.GetTitle(language);
                    }

                    if (string.IsNullOrWhiteSpace(envName))
                    {
                        if (envCondResult.ResourceId.HasValue)
                        {
                            envName = context.GetString(envCondResult.ResourceId.Value);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(envName))
                    {
                        envName = envName.Trim();

                        string envVal;
                        if (!string.IsNullOrEmpty(envValText))
                        {
                            envVal = envValText;
                        }
                        else
                        {
                            envVal = ConvertEcuEnvCondResultValue(envCondLabel, resultDataVal, out double? _) ?? string.Empty;
                        }

                        double? resultValue = null;
                        if (resultDataVal != null)
                        {
                            if (resultDataVal.OpData is Int64)
                            {
                                resultValue = (Int64)resultDataVal.OpData;
                            }
                            else if (resultDataVal.OpData is Double)
                            {
                                resultValue = (Double)resultDataVal.OpData;
                            }
                        }

                        if (envCondResult.MinLength.HasValue)
                        {
                            if (envVal.Length < envCondResult.MinLength.Value)
                            {
                                envVal = string.Empty;
                            }
                        }

                        if (envCondResult.MinValue.HasValue)
                        {
                            if (resultValue.HasValue && resultValue < envCondResult.MinValue.Value)
                            {
                                envVal = string.Empty;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(envVal))
                        {
                            envVal = envVal.Trim();
                            string envUnit = envCondResult.Unit;
                            if (!string.IsNullOrWhiteSpace(envCondLabel?.Unit))
                            {
                                envUnit = envCondLabel.Unit;
                            }

                            if (envCondResult.ConvertDate.HasValue && envCondResult.ConvertDate.Value)
                            {
                                envVal = FormatTimeStampEntry(resultValue.Value, lifeStartDate);
                                envUnit = string.Empty;
                            }

                            StringBuilder sbValue = new StringBuilder();
                            sbValue.Append(envVal);
                            if (!string.IsNullOrWhiteSpace(envUnit))
                            {
                                sbValue.Append(" ");
                                sbValue.Append(envUnit.Trim());
                            }

                            AddEnvCondErrorDetail(ref detailDict, ref envCountDict, envName, "#" + (envCondIndex + 1).ToString(CultureInfo.InvariantCulture), sbValue.ToString());
                        }
                    }
                }

                envCondIndex++;
            }

            return true;
        }

        public static string GetEnvCondKmLast(Dictionary<string, EdiabasNet.ResultData> errorDetail)
        {
            string kmLastText = ActivityMain.FormatResultString(errorDetail, "F_KM_LAST", "{0}");
            if (!string.IsNullOrEmpty(kmLastText))
            {
                string[] kmArrary = kmLastText.Split(' ');
                if (kmArrary.Length > 0)
                {
                    return kmArrary[0];
                }
            }

            return string.Empty;
        }

        // from: BMW.Rheingold.CoreFramework.DatabaseProvider.FaultCode.GetTimeStampDisplayItem
        public static string FormatTimeStampEntry(double timeStamp, DateTime? lifeStartDate)
        {
            try
            {
                if (lifeStartDate.HasValue && lifeStartDate.Value != default(DateTime))
                {
                    DateTime timeStampDate = lifeStartDate.Value.AddSeconds(timeStamp);
                    return timeStampDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                }

                if (timeStamp < TimeSpan.MinValue.TotalSeconds || timeStamp > TimeSpan.MaxValue.TotalSeconds)
                {
                    return string.Empty;
                }

                TimeSpan ts = TimeSpan.FromSeconds(timeStamp);
                return string.Format(CultureInfo.InvariantCulture, "{0}:{1:D2}:{2:D2}:{3:D2}s", ts.Days, ts.Hours, ts.Minutes, ts.Seconds);
            }
            catch (Exception)
            {
                return string.Empty;
            }

        }

        public static void AddEnvCondErrorDetail(ref OrderedDictionary detailDict, ref Dictionary<string, int> envCountDict, string name, string key, string value)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(value))
            {
                return;
            }

            if (envCountDict.TryGetValue(key, out int envIndex))
            {
                envIndex++;
            }
            else
            {
                envIndex = 0;
            }

            envCountDict[key] = envIndex;

            string detailKey = key + "_" + envIndex.ToString(CultureInfo.InvariantCulture);
            EnvCondDetailInfo envCondDetailInfo = detailDict[detailKey] as EnvCondDetailInfo;
            if (envCondDetailInfo == null)
            {
                envCondDetailInfo = new EnvCondDetailInfo(name, value);
                detailDict.Add(detailKey, envCondDetailInfo);
            }
            else
            {
                if (!envCondDetailInfo.ValueList.Contains(value))
                {
                    envCondDetailInfo.ValueList.Add(value);
                }
            }
        }

        // from: RheingoldSessionController.dll BMW.Rheingold.RheingoldSessionController.EcuFunctions.EcuFunctionReadStatus.FindMatchingValue
        public static EcuFunctionStructs.EcuResultStateValue MatchEcuResultStateValue(List<EcuFunctionStructs.EcuResultStateValue> ecuResultStateValueList, EdiabasNet.ResultData resultData)
        {
            try
            {
                if (ecuResultStateValueList == null)
                {
                    return null;
                }

                Predicate<EcuFunctionStructs.EcuResultStateValue> predicateStateValue = null;
                EcuFunctionStructs.EcuResultStateValue ecuResultStateValue = null;
                if (resultData.OpData is Int64)
                {
                    Int64 value = (Int64)resultData.OpData;
                    predicateStateValue = stateValue => Convert.ToInt64(stateValue.StateValue, CultureInfo.InvariantCulture) == value;
                }
                else if (resultData.OpData is Double)
                {
                    Double value = (Double)resultData.OpData;
                    predicateStateValue = stateValue => Math.Abs(value - Convert.ToDouble(stateValue.StateValue, CultureInfo.InvariantCulture)) < 0.0001;
                }
                else if (resultData.OpData is string)
                {
                    string value = (string)resultData.OpData;
                    predicateStateValue = stateValue => stateValue.StateValue.Equals(value, StringComparison.OrdinalIgnoreCase);
                }

                if (predicateStateValue != null)
                {
                    ecuResultStateValue = ecuResultStateValueList.FirstOrDefault(stateValue => predicateStateValue(stateValue));
                }
                return ecuResultStateValue;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Called by the UI when a tour is started. The cycle that is running when the tour starts is not used,
        /// so it is stopped instead of being read to the end (a large page needs minutes).
        /// </summary>
        public void AutoTourAbortRunningCycle()
        {
            _autoTourAbortCycle = true;
        }

        /// <summary>
        /// Only the cycle that was running when the tour was started is stopped. If the worker has already
        /// seen the new tour, the request came too late and the cycle belongs to the new tour.
        /// </summary>
        private bool AutoTourAbortPending()
        {
            return _autoTourAbortCycle && _autoTourSession != ActivityCommon.AutoTourSession;
        }

        private bool AbortEdiabasJob()
        {
            if (_ediabasJobAbort || _stopThread || AutoTourAbortPending())
            {
                return true;
            }

            if (_lastPageInfo != null && _lastPageInfo != JobPageInfo)
            {
                return true;
            }

            return false;
        }

        private void ForceLoadSgbd()
        {
            Ediabas.ArgString = string.Empty;
            Ediabas.ArgBinaryStd = null;
            Ediabas.ResultsRequests = string.Empty;
            Ediabas.NoInitForVJobs = false;
            Ediabas.ExecuteJob("_JOBS");    // force to load file
        }

        private void InitProperties(JobReader.PageInfo pageInfo, bool deviceChange = false)
        {
            if (!deviceChange)
            {
                Connected = false;
            }
            CloseDataLog();
            EdiabasResultDict = null;
            EdiabasErrorMessage = string.Empty;
            EdiabasErrorReportList = null;
            ErrorResetList = null;
            ErrorResetSgbdFunc = null;
            ErrorResetActive = false;
            BatteryVoltage = null;
            AdapterSerial = null;
            ResultPageInfo = null;
            UpdateProgressState = UpdateState.Init;
            UpdateProgress = 0;

            _ediabasInitReq = true;
            _ediabasJobAbort = deviceChange;
            OpenDataLog(pageInfo);
            if (pageInfo != null)
            {
                SendActionBroadcast("page_change");
            }
        }

        public bool LogFormat(string format, params object[] args)
        {
            lock (_logQueueLock)
            {
                _logQueue.Enqueue(new LogInfo(format, args));
            }

            return true;
        }

        public bool LogString(string info)
        {
            lock (_logQueueLock)
            {
                _logQueue.Enqueue(new LogInfo(info));
            }

            return true;
        }

        private void ProcessLogQueue()
        {
            try
            {
                for (; ; )
                {
                    LogInfo logInfo = null;

                    lock (_logQueueLock)
                    {
                        if (_logQueue.Count > 0)
                        {
                            logInfo = _logQueue.Dequeue();
                        }
                    }

                    if (logInfo == null || Ediabas == null)
                    {
                        break;
                    }

                    if (!string.IsNullOrEmpty(logInfo.Info))
                    {
                        Ediabas.LogString(EdiabasNet.EdLogLevel.Ifh, logInfo.Info);
                    }

                    if (!string.IsNullOrEmpty(logInfo.Format))
                    {
                        Ediabas.LogFormat(EdiabasNet.EdLogLevel.Ifh, logInfo.Format, logInfo.Args);
                    }
                }
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public bool TriggerDisplayUpdate()
        {
            try
            {
                DataUpdated?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        private void DataUpdatedEvent(bool forceUpdate = false)
        {
            ProcessLogQueue();

            bool update = forceUpdate;
            if (_lastUpdateTime != null)
            {
                if (Stopwatch.GetTimestamp() - _lastUpdateTime >= UpdateDisplayDelay * ActivityCommon.TickResolMs)
                {
                    update = true;
                }
            }
            else
            {
                update = true;
            }

            if (update)
            {
                DataUpdated?.Invoke(this, EventArgs.Empty);
                _lastUpdateTime = Stopwatch.GetTimestamp();
            }
            else
            {
#if DEBUG
                Log.Info(Tag, "DataUpdatedEvent: ignored");
#endif
            }
        }

        private void PageChangedEvent()
        {
            PageChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ThreadTerminatedEvent()
        {
            ThreadTerminated?.Invoke(this, EventArgs.Empty);
        }
    }
}
