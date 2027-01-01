using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BmwFileReader;

namespace BmwDeepObd.Pro
{
    /// <summary>
    /// All ISTA service procedures of the configured vehicle, per control unit.
    /// The same filter as the service menu of the configuration generator is used:
    /// vehicle rules (from the saved vehicle data), control unit group, variant and clique.
    /// </summary>
    public static class ProIstaFunctions
    {
        public class IstaFunction
        {
            public string Title { get; set; }
            public string Category { get; set; }
            public VehicleProfile.EcuEntry Ecu { get; set; }
            public string Sgbd { get; set; }
            public List<string> JobList { get; } = new List<string>();
            public bool ReadOnly => JobList.All(x => ProServiceCatalog.IsReadOnlyJob(x.Split('#')[0]));
        }

        public static List<IstaFunction> Load(string bmwDir, VehicleProfile profile, string language)
        {
            List<IstaFunction> result = new List<IstaFunction>();
            if (string.IsNullOrEmpty(bmwDir) || profile == null || !profile.HasEcus)
            {
                return result;
            }

            RuleEvalBmw ruleEval = null;
            string vehicleFile = profile.VehicleFile;
            if (!string.IsNullOrEmpty(vehicleFile) && File.Exists(vehicleFile))
            {
                try
                {
                    DetectVehicleBmw detectVehicleBmw = new DetectVehicleBmw(null, bmwDir);
                    lock (detectVehicleBmw.GlobalLockObject)
                    {
                        if (detectVehicleBmw.LoadDataFromFile(vehicleFile) && detectVehicleBmw.Valid)
                        {
                            ruleEval = new RuleEvalBmw();
                            if (!ruleEval.SetEvalProperties(detectVehicleBmw, null))
                            {
                                ruleEval = null;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    ruleEval = null;
                }
            }

            foreach (VehicleProfile.EcuEntry ecu in profile.EcuList)
            {
                if (string.IsNullOrEmpty(ecu.Sgbd))
                {
                    continue;
                }

                try
                {
                    AddEcuFunctions(result, bmwDir, ecu, ruleEval, language);
                }
                catch (Exception)
                {
                    // ignore this control unit
                }
            }

            return result;
        }

        private static void AddEcuFunctions(List<IstaFunction> result, string bmwDir, VehicleProfile.EcuEntry ecu, RuleEvalBmw ruleEval, string language)
        {
            Dictionary<string, bool> validSgbdDict = new Dictionary<string, bool>(); // value: is group name
            EcuFunctionStructs.EcuVariant ecuVariant = null;
            if (ActivityCommon.EcuFunctionsActive && ActivityCommon.EcuFunctionReader != null)
            {
                ecuVariant = ActivityCommon.EcuFunctionReader.GetEcuVariantCached(ecu.Sgbd);
                if (ecuVariant != null)
                {
                    if (!string.IsNullOrWhiteSpace(ecuVariant.GroupName))
                    {
                        validSgbdDict.TryAdd(ecuVariant.GroupName.ToUpperInvariant(), true);
                    }

                    string cliqueName = ecuVariant.EcuClique?.CliqueName;
                    if (!string.IsNullOrWhiteSpace(cliqueName))
                    {
                        validSgbdDict.TryAdd(cliqueName.ToUpperInvariant(), false);
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(ecu.GroupSgbd))
            {
                foreach (string groupName in ecu.GroupSgbd.Split('|'))
                {
                    if (!string.IsNullOrWhiteSpace(groupName))
                    {
                        validSgbdDict.TryAdd(groupName.Trim().ToUpperInvariant(), true);
                    }
                }
            }

            validSgbdDict.TryAdd(ecu.Sgbd.ToUpperInvariant(), false);

            List<VehicleStructsBmw.ServiceDataItem> dataItems;
            if (ruleEval != null)
            {
                lock (ruleEval)
                {
                    ruleEval.UpdateEvalEcuProperties(ecuVariant);
                    dataItems = VehicleInfoBmw.GetServiceDataItems(bmwDir, ruleEval);
                }
            }
            else
            {
                dataItems = VehicleInfoBmw.GetServiceDataItems(bmwDir);
            }

            VehicleInfoBmw.ServiceTreeItem tree = VehicleInfoBmw.GetServiceItemTree(dataItems, validSgbdDict.Keys.ToList());
            if (tree == null)
            {
                return;
            }

            HashSet<string> titles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            AddTreeItems(result, tree, null, ecu, validSgbdDict, language, titles);
        }

        private static void AddTreeItems(List<IstaFunction> result, VehicleInfoBmw.ServiceTreeItem item, string category, VehicleProfile.EcuEntry ecu,
            Dictionary<string, bool> validSgbdDict, string language, HashSet<string> titles)
        {
            string itemTitle = null;
            if (!string.IsNullOrEmpty(item.Id))
            {
                itemTitle = VehicleInfoBmw.GetServiceTextDataForHash(item.Id)?.Translation?.GetTitle(language)?.Trim();
            }

            if (item.ServiceDataItem != null && item.ServiceInfoList != null && item.ServiceInfoList.Count > 0)
            {
                string title = VehicleInfoBmw.GetServiceTextDataForHash(item.ServiceDataItem.InfoObjId)?.Translation?.GetTitle(language)?.Trim();
                if (!string.IsNullOrEmpty(title))
                {
                    IstaFunction function = new IstaFunction
                    {
                        Title = title,
                        Category = category,
                        Ecu = ecu,
                        Sgbd = ecu.Sgbd,
                    };

                    foreach (VehicleStructsBmw.ServiceInfoData infoData in item.ServiceInfoList.Concat(item.ServiceInfoListAux ?? new List<VehicleStructsBmw.ServiceInfoData>()))
                    {
                        string job = JobForEcu(infoData, ecu, validSgbdDict);
                        if (!string.IsNullOrEmpty(job) && !function.JobList.Contains(job, StringComparer.OrdinalIgnoreCase))
                        {
                            function.JobList.Add(job);
                        }
                    }

                    string key = title + "|" + category;
                    if (function.JobList.Count > 0 && titles.Add(key))
                    {
                        result.Add(function);
                    }
                }
            }

            string childCategory = !string.IsNullOrEmpty(itemTitle) && item.ServiceDataItem == null ? itemTitle : category;
            foreach (VehicleInfoBmw.ServiceTreeItem child in item.ChildItems)
            {
                AddTreeItems(result, child, childCategory, ecu, validSgbdDict, language, titles);
            }
        }

        /// <summary>
        /// "SGBD#JOB#ARGS" of the database as "JOB#ARGS" for the job list of the EDIABAS tool, only for this control unit.
        /// </summary>
        private static string JobForEcu(VehicleStructsBmw.ServiceInfoData infoData, VehicleProfile.EcuEntry ecu, Dictionary<string, bool> validSgbdDict)
        {
            if (string.IsNullOrEmpty(infoData?.EdiabasJobBare))
            {
                return null;
            }

            string[] items = infoData.EdiabasJobBare.Split('#');
            if (items.Length < 2 || string.IsNullOrWhiteSpace(items[1]))
            {
                return null;
            }

            string sgbd = items[0].Trim();
            if (!validSgbdDict.ContainsKey(sgbd.ToUpperInvariant()) && string.Compare(sgbd, ecu.Sgbd, StringComparison.OrdinalIgnoreCase) != 0)
            {
                return null;
            }

            return string.Join("#", items.Skip(1).Select(x => x.Trim()));
        }
    }
}
