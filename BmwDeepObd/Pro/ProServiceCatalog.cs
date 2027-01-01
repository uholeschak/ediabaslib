using System;
using System.Collections.Generic;
using System.Linq;
using BmwFileReader;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// Curated list of service functions. The ECU jobs are resolved against the ISTA service database (ServiceData.zip)
    /// and against the control units that the configuration generator found in the vehicle.
    /// Actuator tests are not in the database: they use fixed engine jobs, which the function screen checks on the control unit.
    /// </summary>
    public static class ProServiceCatalog
    {
        public enum Category
        {
            All,
            Engine,
            Brakes,
            Battery,
            Chassis,
            Transmission,
        }

        public enum FlowType
        {
            Cbs,
            Single,
            Status,
            Procedure,
            // drives an actuator in steps, reads it back and always ends the control
            Actuator,
        }

        public const string ActuatorDrive = "drive";
        public const string ActuatorRead = "read";
        public const string ActuatorEnd = "end";

        public class JobMatch
        {
            public JobMatch(string job, string argPrefix = null, string argContains = null)
            {
                Job = job;
                ArgPrefix = argPrefix;
                ArgContains = argContains;
            }

            public string Job { get; }
            public string ArgPrefix { get; }
            public string ArgContains { get; }

            public bool IsMatch(string job, string args)
            {
                if (string.Compare(job, Job, StringComparison.OrdinalIgnoreCase) != 0)
                {
                    return false;
                }

                args ??= string.Empty;
                if (ArgPrefix != null)
                {
                    string firstArg = args.Split(';')[0];
                    if (string.Compare(firstArg, ArgPrefix, StringComparison.OrdinalIgnoreCase) != 0)
                    {
                        return false;
                    }
                }

                if (ArgContains != null && args.IndexOf(ArgContains, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    return false;
                }

                return true;
            }
        }

        public class CbsItem
        {
            public CbsItem(string id, int titleRes, int iconRes, bool preselectOil, bool preselectBrakes)
            {
                Id = id;
                TitleRes = titleRes;
                IconRes = iconRes;
                PreselectOil = preselectOil;
                PreselectBrakes = preselectBrakes;
            }

            public string Id { get; }
            public int TitleRes { get; }
            public int IconRes { get; }
            public bool PreselectOil { get; }
            public bool PreselectBrakes { get; }
        }

        public class ServiceFunction
        {
            public string Id { get; set; }
            public int TitleRes { get; set; }
            public int SubTitleRes { get; set; }
            public int IconRes { get; set; }
            public Category Category { get; set; }
            public FlowType Flow { get; set; }
            public List<JobMatch> Matches { get; set; } = new List<JobMatch>();
            public int WarningRes { get; set; }
            // ISTA procedure: title from the database instead of a resource
            public string Title { get; set; }
            public bool IsIsta => Title != null;

            public string GetTitle(Android.Content.Context context)
            {
                return Title ?? context.GetString(TitleRes);
            }
        }

        private static readonly string[] WriteKeywords =
        {
            "STEUERN", "START", "STOP", "RESET", "RUECKSETZ", "LOESCH", "SCHREIB", "PROGRAMM", "CODIER", "INIT",
            "ABGLEICH", "EINLERN", "ANLERN", "SETZEN", "KALIBR", "FLASH", "WRITE", "CLEAR", "AKTIV", "ANSTEUER", "SPEICHER",
            "ERASE", "ENABLE", "DISABLE", "UNLOCK", "TEACH", "VERRIEGEL", "ENTRIEGEL", "UEBERNEHM",
        };

        /// <summary>
        /// Words that mark a write when a part of the job name (between "_") starts with them, e.g. SET_MODE, PROG_..., SPERREN.
        /// Matched per part, so OFFSET or BLOCK do not count.
        /// </summary>
        private static readonly string[] WriteWordStarts =
        {
            "SET", "SETZE", "PROG", "LOCK", "SPERR", "FREIGEB", "AENDER", "ERSETZ",
        };

        /// <summary>
        /// EDIABAS virtual jobs: they only read the SGBD file and never talk to the control unit.
        /// </summary>
        private static readonly string[] VirtualJobs =
        {
            "_JOBS", "_JOBCOMMENTS", "_ARGUMENTS", "_RESULTS", "_VERSIONINFO", "_TABLE", "_TABLES",
        };

        /// <summary>
        /// Conservative check: only jobs that are known to read (status, ident, *_LESEN) count as read only.
        /// </summary>
        public static bool IsReadOnlyJob(string job)
        {
            if (string.IsNullOrWhiteSpace(job))
            {
                return false;
            }

            string name = job.Trim().ToUpperInvariant();
            if (VirtualJobs.Contains(name))
            {
                return true;
            }

            // other jobs that start with "_" are internal or development jobs of the SGBD: never treated as read only
            bool read = !name.StartsWith("_") &&
                        (name.StartsWith("STATUS_") || name.StartsWith("IDENT") || name.StartsWith("LESEN") ||
                         name.EndsWith("_LESEN") || name.Contains("_LESEN_"));
            if (!read)
            {
                return false;
            }

            string withoutRead = name.Replace("LESEN", string.Empty);
            if (WriteKeywords.Any(x => withoutRead.Contains(x)))
            {
                return false;
            }

            return !name.Split('_').Any(part => WriteWordStarts.Any(x => part.StartsWith(x, StringComparison.Ordinal)));
        }

        /// <summary>
        /// Readable words of a job name, e.g. STEUERN_BATTERIETAUSCH_REGISTRIEREN -> "Steuern batterietausch registrieren".
        /// </summary>
        public static string JobWords(string job)
        {
            if (string.IsNullOrWhiteSpace(job))
            {
                return string.Empty;
            }

            string words = job.Trim().Trim('_').Replace('_', ' ').ToLowerInvariant();
            return words.Length == 0 ? job : char.ToUpperInvariant(words[0]) + words.Substring(1);
        }

        /// <summary>
        /// A concrete job for this vehicle.
        /// </summary>
        public class ResolvedJob
        {
            public ResolvedJob(string id, VehicleProfile.EcuEntry ecu, string groupSgbd, string job, string args, string methodName)
            {
                Id = id;
                Ecu = ecu;
                GroupSgbd = groupSgbd;
                Job = job;
                Args = args;
                MethodName = methodName;
            }

            public string Id { get; }
            public VehicleProfile.EcuEntry Ecu { get; }
            public string GroupSgbd { get; }
            public string Job { get; }
            public string Args { get; }
            public string MethodName { get; }
            public string Display => Ecu.Sgbd + " · " + Job + (string.IsNullOrEmpty(Args) ? string.Empty : " " + Args);
        }

        // CBS identifiers as used by the CBS_RESET job of the BMW ECUs
        public static readonly List<CbsItem> CbsItems = new List<CbsItem>
        {
            new CbsItem("Oel", Resource.String.pro_cbs_oil, Resource.Drawable.pro_ic_oil, true, false),
            new CbsItem("Br_v", Resource.String.pro_cbs_brake_front, Resource.Drawable.pro_ic_brake, false, true),
            new CbsItem("Br_h", Resource.String.pro_cbs_brake_rear, Resource.Drawable.pro_ic_brake, false, true),
            new CbsItem("Brfl", Resource.String.pro_cbs_brake_fluid, Resource.Drawable.pro_ic_brake, false, false),
            new CbsItem("Filt", Resource.String.pro_cbs_microfilter, Resource.Drawable.pro_ic_filter, false, false),
            new CbsItem("Kfl", Resource.String.pro_cbs_coolant, Resource.Drawable.pro_ic_oil, false, false),
            new CbsItem("ZKrz", Resource.String.pro_cbs_spark_plugs, Resource.Drawable.pro_ic_speed, false, false),
            new CbsItem("Sic", Resource.String.pro_cbs_vehicle_check, Resource.Drawable.pro_ic_car, false, false),
        };

        public const string FunctionOil = "oil";
        public const string FunctionBrakePads = "brake_pads";

        public static readonly List<ServiceFunction> Functions = new List<ServiceFunction>
        {
            new ServiceFunction
            {
                Id = FunctionOil, TitleRes = Resource.String.pro_fn_oil, SubTitleRes = Resource.String.pro_fn_oil_sub,
                IconRes = Resource.Drawable.pro_ic_oil, Category = Category.Engine, Flow = FlowType.Cbs,
                WarningRes = Resource.String.pro_warn_cbs,
            },
            new ServiceFunction
            {
                Id = FunctionBrakePads, TitleRes = Resource.String.pro_fn_brake_pads, SubTitleRes = Resource.String.pro_fn_brake_pads_sub,
                IconRes = Resource.Drawable.pro_ic_brake, Category = Category.Brakes, Flow = FlowType.Cbs,
                WarningRes = Resource.String.pro_warn_cbs,
            },
            new ServiceFunction
            {
                Id = "battery", TitleRes = Resource.String.pro_fn_battery, SubTitleRes = Resource.String.pro_fn_battery_sub,
                IconRes = Resource.Drawable.pro_ic_battery, Category = Category.Battery, Flow = FlowType.Single,
                Matches = { new JobMatch("STEUERN_BATTERIETAUSCH_REGISTRIEREN") },
                WarningRes = Resource.String.pro_warn_battery,
            },
            new ServiceFunction
            {
                Id = "gearbox", TitleRes = Resource.String.pro_fn_gearbox, SubTitleRes = Resource.String.pro_fn_gearbox_sub,
                IconRes = Resource.Drawable.pro_ic_gearbox, Category = Category.Transmission, Flow = FlowType.Single,
                Matches = { new JobMatch("STEUERN_ADAPTIONSWERTE_RUECKSETZEN") },
                WarningRes = Resource.String.pro_warn_gearbox,
            },
            new ServiceFunction
            {
                Id = "throttle", TitleRes = Resource.String.pro_fn_throttle, SubTitleRes = Resource.String.pro_fn_throttle_sub,
                IconRes = Resource.Drawable.pro_ic_speed, Category = Category.Engine, Flow = FlowType.Single,
                Matches = { new JobMatch("INIT_DK_EINSTELLEN") },
                WarningRes = Resource.String.pro_warn_throttle,
            },
            new ServiceFunction
            {
                Id = "throttle_test", TitleRes = Resource.String.pro_fn_throttle_test, SubTitleRes = Resource.String.pro_fn_throttle_test_sub,
                IconRes = Resource.Drawable.pro_ic_speed, Category = Category.Engine, Flow = FlowType.Actuator,
                // engine control unit (DME): drive the throttle, read its sensors, end the control
                Matches = { new JobMatch("STEUERN_DK"), new JobMatch("STATUS_DKP_VOLT"), new JobMatch("STEUERN_ENDE_DK") },
                WarningRes = Resource.String.pro_warn_throttle_test,
            },
            new ServiceFunction
            {
                Id = "steering", TitleRes = Resource.String.pro_fn_steering, SubTitleRes = Resource.String.pro_fn_steering_sub,
                IconRes = Resource.Drawable.pro_ic_steering, Category = Category.Chassis, Flow = FlowType.Single,
                Matches = { new JobMatch("LENKWINKEL_DSC_ABGLEICHEN"), new JobMatch("ABGLEICH_LENKWINKELSENSOR_RUECKSETZEN") },
                WarningRes = Resource.String.pro_warn_steering,
            },
            new ServiceFunction
            {
                Id = "dpf", TitleRes = Resource.String.pro_fn_dpf, SubTitleRes = Resource.String.pro_fn_dpf_sub,
                IconRes = Resource.Drawable.pro_ic_filter, Category = Category.Engine, Flow = FlowType.Status,
                Matches = { new JobMatch("STATUS_REGENERATION_CSF") },
            },
        };

        public static ServiceFunction GetFunction(string id)
        {
            return Functions.FirstOrDefault(x => x.Id == id);
        }

        private static List<VehicleStructsBmw.ServiceInfoData> _infoDataCache;
        private static string _infoDataCacheDir;
        private static readonly object CacheLock = new object();

        /// <summary>
        /// Reads all EDIABAS jobs of the ISTA service database (blocking).
        /// </summary>
        public static List<VehicleStructsBmw.ServiceInfoData> GetInfoData(string bmwDir)
        {
            lock (CacheLock)
            {
                if (_infoDataCache != null && _infoDataCacheDir == bmwDir)
                {
                    return _infoDataCache;
                }

                List<VehicleStructsBmw.ServiceInfoData> infoList = new List<VehicleStructsBmw.ServiceInfoData>();
                if (!string.IsNullOrEmpty(bmwDir))
                {
                    List<VehicleStructsBmw.ServiceDataItem> dataItems = VehicleInfoBmw.GetServiceDataItems(bmwDir);
                    if (dataItems != null)
                    {
                        foreach (VehicleStructsBmw.ServiceDataItem dataItem in dataItems)
                        {
                            if (dataItem.InfoDataList != null)
                            {
                                infoList.AddRange(dataItem.InfoDataList.Where(x => !string.IsNullOrEmpty(x.EdiabasJobBare)));
                            }
                        }
                    }
                }

                _infoDataCache = infoList.Count > 0 ? infoList : null;
                _infoDataCacheDir = bmwDir;
                return _infoDataCache;
            }
        }

        private static bool SplitJob(string ediabasJob, out string sgbd, out string job, out string args)
        {
            sgbd = null;
            job = null;
            args = string.Empty;
            if (string.IsNullOrEmpty(ediabasJob))
            {
                return false;
            }

            string[] parts = ediabasJob.Split('#');
            if (parts.Length < 2)
            {
                return false;
            }

            sgbd = parts[0].Trim();
            job = parts[1].Trim();
            if (parts.Length >= 3)
            {
                args = parts[2].Trim();
            }

            return !string.IsNullOrEmpty(sgbd) && !string.IsNullOrEmpty(job);
        }

        private static IEnumerable<ResolvedJob> Resolve(List<VehicleStructsBmw.ServiceInfoData> infoData, VehicleProfile profile, Func<string, string, string> matchFunc)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (VehicleStructsBmw.ServiceInfoData serviceInfo in infoData)
            {
                if (!SplitJob(serviceInfo.EdiabasJobBare, out string group, out string job, out string args))
                {
                    continue;
                }

                string id = matchFunc(job, args);
                if (id == null)
                {
                    continue;
                }

                VehicleProfile.EcuEntry ecu = profile.FindByGroup(group);
                if (ecu == null)
                {
                    continue;
                }

                string key = id + "|" + ecu.Sgbd + "|" + job + "|" + args;
                if (!seen.Add(key))
                {
                    continue;
                }

                yield return new ResolvedJob(id, ecu, group, job, args, serviceInfo.MethodName);
            }
        }

        /// <summary>
        /// Jobs for a single step function. Several candidates are possible (different ECUs), the runner uses the first one the ECU supports.
        /// </summary>
        public static List<ResolvedJob> ResolveFunction(ServiceFunction function, List<VehicleStructsBmw.ServiceInfoData> infoData, VehicleProfile profile)
        {
            if (function == null || infoData == null || profile == null || !profile.HasEcus)
            {
                return new List<ResolvedJob>();
            }

            if (function.Flow == FlowType.Actuator)
            {
                return ResolveActuator(function, profile);
            }

            if (function.Flow == FlowType.Cbs)
            {
                List<ResolvedJob> cbsJobs = ResolveCbs(infoData, profile);
                if (function.Id == FunctionBrakePads)
                {
                    cbsJobs = cbsJobs.Where(x => CbsItems.Any(y => y.Id == x.Id && y.PreselectBrakes)).ToList();
                }

                return cbsJobs;
            }

            return Resolve(infoData, profile, (job, args) =>
            {
                foreach (JobMatch match in function.Matches)
                {
                    if (match.IsMatch(job, args))
                    {
                        return function.Id;
                    }
                }

                return null;
            }).ToList();
        }

        /// <summary>
        /// Actuator test on the engine control unit: drive, read and end job, in this order of the matches.
        /// </summary>
        private static List<ResolvedJob> ResolveActuator(ServiceFunction function, VehicleProfile profile)
        {
            List<ResolvedJob> jobs = new List<ResolvedJob>();
            VehicleProfile.EcuEntry ecu = profile.EcuList.FirstOrDefault(x => string.Equals(x.GroupSgbd, "D_MOTOR", StringComparison.OrdinalIgnoreCase)) ??
                                          profile.EcuList.FirstOrDefault(x => x.Name.StartsWith("DME", StringComparison.OrdinalIgnoreCase));
            if (ecu == null || function.Matches.Count < 3)
            {
                return jobs;
            }

            string[] ids = { ActuatorDrive, ActuatorRead, ActuatorEnd };
            for (int i = 0; i < ids.Length; i++)
            {
                jobs.Add(new ResolvedJob(ids[i], ecu, ecu.GroupSgbd, function.Matches[i].Job, string.Empty, null));
            }

            return jobs;
        }

        /// <summary>
        /// CBS reset jobs (reset to 100 % availability) grouped by CBS item id.
        /// </summary>
        public static List<ResolvedJob> ResolveCbs(List<VehicleStructsBmw.ServiceInfoData> infoData, VehicleProfile profile)
        {
            if (infoData == null || profile == null || !profile.HasEcus)
            {
                return new List<ResolvedJob>();
            }

            return Resolve(infoData, profile, (job, args) =>
            {
                if (string.Compare(job, "CBS_RESET", StringComparison.OrdinalIgnoreCase) != 0)
                {
                    return null;
                }

                string[] argList = (args ?? string.Empty).Split(';');
                if (argList.Length < 2 || argList[1].Trim() != "100")
                {   // offsets or other special values are not used here
                    return null;
                }

                string cbsId = argList[0].Trim();
                CbsItem cbsItem = CbsItems.FirstOrDefault(x => string.Compare(x.Id, cbsId, StringComparison.OrdinalIgnoreCase) == 0);
                return cbsItem?.Id;
            }).ToList();
        }
    }
}
