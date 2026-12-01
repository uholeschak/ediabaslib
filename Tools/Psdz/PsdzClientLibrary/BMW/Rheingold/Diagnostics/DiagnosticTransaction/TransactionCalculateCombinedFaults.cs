using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace BMW.Rheingold.Diagnostics.DiagnosticTransaction
{
    public class TransactionCalculateCombinedFaults : DiagnosticTransactionBase
    {
        private static List<XEP_COMBINEDFAULTS> listCombinedFaults;
        private readonly IFFMDynamicResolver ffmResolver;
        public TransactionCalculateCombinedFaults(Vehicle vecInfo, IFFMDynamicResolver ffmResolver) : base(vecInfo)
        {
            this.ffmResolver = ffmResolver;
            if (listCombinedFaults == null)
            {
                //[-] listCombinedFaults = new List<XEP_COMBINEDFAULTS>(DatabaseProviderFactory.Instance.GetXepCombinedFaults());
                //[+] listCombinedFaults = ClientContext.GetClientContext(vecInfo)?.Database?.GetXepCombinedFaults()?.ToList();
                listCombinedFaults = ClientContext.GetClientContext(vecInfo)?.Database?.GetXepCombinedFaults()?.ToList();
            }
        }

        public override bool CanExecute(params object[] parameter)
        {
            if (vecInfo != null && listCombinedFaults != null && listCombinedFaults.Count > 0)
            {
                return true;
            }

            return false;
        }

        public override bool PreExecute(params object[] parameter)
        {
            try
            {
                if (vecInfo.CombinedFaults == null)
                {
                    vecInfo.CombinedFaults = new ObservableCollection<DTC>();
                }
                else
                {
                    vecInfo.CombinedFaults.Clear();
                }

                foreach (XEP_COMBINEDFAULTS listCombinedFault in listCombinedFaults)
                {
                    decimal fcID = 0m;
                    if (string.IsNullOrEmpty(listCombinedFault.RULE))
                    {
                        continue;
                    }

                    Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Checking for combined fault: {0} Code: {1} ", listCombinedFault.ID, listCombinedFault.CODE);
                    string[] separator = new string[2]
                    {
                        "AND",
                        "OR"
                    };
                    string[] array = listCombinedFault.RULE.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                    bool flag = !listCombinedFault.FAULTCODETYPE.Equals("OR");
                    long num = -1L;
                    long num2 = -1L;
                    long num3 = -1L;
                    long num4 = -1L;
                    long num5 = -1L;
                    long num6 = -1L;
                    string[] array2 = array;
                    foreach (string text in array2)
                    {
                        string[] array3 = text.Trim().Split('=');
                        if (array3.Length == 2)
                        {
                            bool flag2 = array3[0].Contains("NOT");
                            string text2 = array3[0].Replace("NOT", string.Empty).Trim();
                            if (text2 == "5720194" || text2 == "45118594")
                            {
                                fcID = Convert.ToDecimal(array3[1]);
                                DTC dTC = vecInfo.ECU?.SelectMany((ECU e) => e.FEHLER).FirstOrDefault((DTC d) => d.Id == (decimal? )fcID);
                                if (dTC != null)
                                {
                                    long num7 = ((!dTC.F_UW_KM.HasValue) ? (-1) : dTC.F_UW_KM.Value);
                                    if (num < num7)
                                    {
                                        num = num7;
                                    }

                                    if (num4 < dTC.F_UW_ZEIT)
                                    {
                                        num4 = dTC.F_UW_ZEIT;
                                    }

                                    if (num2 < num7)
                                    {
                                        num2 = num7;
                                    }

                                    if (num6 < dTC.F_UW_ZEIT)
                                    {
                                        num6 = dTC.F_UW_ZEIT;
                                    }

                                    if (num7 != -1 && (num3 > num7 || num3 == -1))
                                    {
                                        num3 = num7;
                                    }

                                    if (dTC.F_UW_ZEIT != -1 && (num5 > dTC.F_UW_ZEIT || num5 == -1))
                                    {
                                        num5 = dTC.F_UW_ZEIT;
                                    }
                                }
                                else if (!flag2)
                                {
                                    flag = false;
                                }

                                if (flag2)
                                {
                                    flag = ((!"AND".Equals(listCombinedFault.FAULTCODETYPE)) ? (flag | (dTC == null)) : (flag & (dTC == null)));
                                }
                                else
                                {
                                    flag = ((!"AND".Equals(listCombinedFault.FAULTCODETYPE)) ? (flag | (dTC != null)) : (flag & (dTC != null)));
                                }
                            }
                            else
                            {
                                Log.Warning("TransactionCalculateCombinedFaults.PreExecute()", "Found unknown operand: {0}", text);
                            }

                            if ("OR".Equals(listCombinedFault.FAULTCODETYPE) & flag)
                            {
                                break;
                            }
                        }
                        else
                        {
                            Log.Warning("TransactionCalculateCombinedFaults.PreExecute()", "Found illegal operand: {0}", text);
                        }
                    }

                    if (flag && num3 != -1 && num2 != -1 && listCombinedFault.KMBEREICH.HasValue)
                    {
                        if ((decimal)Math.Abs(num2 - num3) > Math.Abs(listCombinedFault.KMBEREICH.Value))
                        {
                            flag = false;
                        }

                        Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Combined fault: {0} relevance: {1} due to distance rule: {2} Min: {3} Max: {4}", listCombinedFault.ID, flag, listCombinedFault.KMBEREICH, num3, num2);
                    }

                    if (flag && num5 != -1 && num6 != -1 && listCombinedFault.ZEITBEREICH.HasValue)
                    {
                        if ((decimal)Math.Abs(num6 - num5) > Math.Abs(listCombinedFault.ZEITBEREICH.Value))
                        {
                            flag = false;
                        }

                        Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Combined fault: {0} relevance: {1} due to timespan rule: {2} {3} Min: {4} Max: {5}", listCombinedFault.ID, flag, listCombinedFault.ZEITBEREICH, listCombinedFault.ZEITBEREICHEINHEIT, num5, num6);
                    }

                    if (flag)
                    {
                        //[-] if (!DatabaseProviderFactory.Instance.EvaluateXepRulesById(listCombinedFault.ID, vecInfo, ffmResolver))
                        //[+] if (!ClientContext.GetClientContext(vecInfo).Database.EvaluateXepRulesById(listCombinedFault.ID.ToString(CultureInfo.InvariantCulture), vecInfo, ffmResolver))
                        if (!ClientContext.GetClientContext(vecInfo).Database.EvaluateXepRulesById(listCombinedFault.ID.ToString(CultureInfo.InvariantCulture), vecInfo, ffmResolver))
                        {
                            Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Found non relevant combined fault rule: {0} Code: {1} Type: {2} Rule: {3}", listCombinedFault.ID, listCombinedFault.CODE, listCombinedFault.FAULTCODETYPE, listCombinedFault.RULE);
                            continue;
                        }

                        DTC dTC2 = new DTC();
                        dTC2.IsVirtual = true;
                        dTC2.IsCombined = true;
                        dTC2.Id = listCombinedFault.ID;
                        dTC2.DTCContext = new ObservableCollection<typeDTCContext>();
                        dTC2.FcId = fcID;
                        typeDTCContext typeDTCContext2 = new typeDTCContext();
                        typeDTCContext2.F_UW = new ObservableCollection<F_UW>();
                        typeDTCContext2.F_UW_ANZ = 0;
                        dTC2.DTCContext.Add(typeDTCContext2);
                        string value = listCombinedFault.CODE.TrimStart('S').Trim();
                        dTC2.F_ORT = Convert.ToInt64(value, 16);
                        Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Adding Combined fault: {0}", listCombinedFault.ID);
                        vecInfo.CombinedFaults.AddIfNotContains(dTC2);
                        double num8 = -1.0;
                        double num9 = -1.0;
                        array2 = array;
                        for (int i = 0; i < array2.Length; i++)
                        {
                            string[] array4 = array2[i].Trim().Split('=');
                            if (array4.Length != 2)
                            {
                                continue;
                            }

                            decimal num10 = Convert.ToDecimal(array4[1], CultureInfo.InvariantCulture);
                            DTC dTC3 = vecInfo.GetDTC(num10);
                            if (dTC3 == null)
                            {
                                continue;
                            }

                            if (dTC3.F_UW_KM_SUPREME.HasValue && dTC3.F_UW_KM_SUPREME.Value != -1.0)
                            {
                                if (dTC3.F_UW_KM_SUPREME.Value > num8)
                                {
                                    num8 = dTC3.F_UW_KM_SUPREME.Value;
                                    num9 = dTC3.F_UW_ZEIT_SUPREME ?? ((double)dTC3.F_UW_ZEIT);
                                }
                            }
                            else if (dTC3.F_UW_KM.HasValue && dTC3.F_UW_KM.Value != -1 && (double)dTC3.F_UW_KM.Value > num8)
                            {
                                num8 = dTC3.F_UW_KM.Value;
                                num9 = dTC3.F_UW_ZEIT_SUPREME ?? ((double)dTC3.F_UW_ZEIT);
                            }

                            dTC2.CombinedFaultRelatedDtcs.Add(dTC3);
                            string text3 = string.Format("{0}{1:X}", (dTC3.IsCombined || dTC3.IsVirtual) ? "S" : string.Empty, dTC3.F_ORT);
                            Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Marking referenced fault as not relevant: {0} (id: {1})", text3, num10);
                            dTC3.Relevance = false;
                        }

                        dTC2.SetCombinedDtcFaultClass(vecInfo.Classification.IsNewFaultMemoryActive);
                        typeDTCContext2.F_UW_KM = (long)num8;
                        typeDTCContext2.F_UW_KM_SUPREME = num8;
                        typeDTCContext2.F_UW_ZEIT = (long)num9;
                        typeDTCContext2.F_UW_ZEIT_SUPREME = num9;
                    }
                    else
                    {
                        Log.Info("TransactionCalculateCombinedFaults.PreExecute()", "Ingnoring Combined fault: {0}", listCombinedFault.ID);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("TransactionCalculateCombinedFaults.PreExecute()", exception);
            }

            return true;
        }
    }
}