using BMW.Authoring.API;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BMW.Rheingold.Diagnostics;
using BMW.Rheingold.Diagnostics.DiagnosticTransaction;
using PsdzClient;

namespace BMW.Authoring.Vehicle
{
    public class FaultList : IFaultList, IHideObjectMembers
    {
        private IAuthoringModule authoringModule;
        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider;
        private readonly Vehicle authoringVehicle;
        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle rheingoldVehicle;
        private readonly List<IFault> listOfFaults = new List<IFault>();
        private bool isAvailable;
        public IFault this[int index]
        {
            get
            {
                if (listOfFaults.Count > index)
                {
                    return listOfFaults[index];
                }

                return null;
            }
        }

        public IFault this[string CodeAsHexString]
        {
            get
            {
                foreach (IFault listOfFault in listOfFaults)
                {
                    if (listOfFault.FaultType == FaultType.Dtc && listOfFault.Dtc.CodeAsString == CodeAsHexString)
                    {
                        return listOfFault;
                    }

                    if (listOfFault.FaultType == FaultType.DtcVirtuell && listOfFault.DtcVirtuell.CodeAsString == CodeAsHexString)
                    {
                        return listOfFault;
                    }

                    if (listOfFault.FaultType == FaultType.DtcSammel && listOfFault.DtcSammel.CodeAsString == CodeAsHexString)
                    {
                        return listOfFault;
                    }
                }

                return null;
            }
        }

        bool IFaultList.IsAvailable => isAvailable;
        public int Count => listOfFaults.Count;

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public FaultList(IAuthoringModule authoringModule, PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            this.authoringModule = authoringModule;
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            foreach (ECU item in rheingoldVehicle.ECU)
            {
                foreach (DTC item2 in item.FEHLER)
                {
                    listOfFaults.Add(new Fault(databaseProvider, authoringVehicle, rheingoldVehicle, item, item2));
                }
            }

            foreach (DTC combinedFault in rheingoldVehicle.CombinedFaults)
            {
                List<IDtc> list = new List<IDtc>();
                foreach (DTC faultesRelatedDtc in combinedFault.CombinedFaultRelatedDtcs)
                {
                    list.AddRange(
                        from x in listOfFaults.Where((IFault x) =>
                        {
                            decimal isarID = x.IsarID;
                            decimal? id = faultesRelatedDtc.Id;
                            return (decimal? )isarID == id;
                        })select x.Dtc);
                }

                listOfFaults.Add(new Fault(databaseProvider, authoringVehicle, rheingoldVehicle, combinedFault, list));
            }

            //[-] isAvailable = SessionInfoAccessor.SessionInfo.FaultCodeSum.HasValue;
            //[+] isAvailable = ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.FaultCodeSum.HasValue == true;
            isAvailable = ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.FaultCodeSum.HasValue == true;
        }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        internal FaultList(IAuthoringModule authoringModule, PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, List<IFault> faultList)
        {
            this.authoringModule = authoringModule;
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            listOfFaults = faultList;
            //[-] isAvailable = SessionInfoAccessor.SessionInfo.FaultCodeSum.HasValue;
            //[+] isAvailable = ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.FaultCodeSum.HasValue == true;
            isAvailable = ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.FaultCodeSum.HasValue == true;
        }

        public IEnumerator<IFault> GetEnumerator()
        {
            return listOfFaults.GetEnumerator();
        }

        public bool Dtc_IsSet(long Code, string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>
            {
                Variante
            };
            list.AddRange(Variante_);
            return Dtc_IsSet(Code, list.ToArray());
        }

        public bool Dtc_IsSet(long Code, string[] Variante)
        {
            foreach (IFault fault in listOfFaults)
            {
                if (fault.FaultType == FaultType.Dtc && fault.Dtc.Code == Code && Variante.Any((string s) => s.Equals(fault.Dtc.Ecu.Variante, StringComparison.InvariantCultureIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Dtc_IsRelevant(long Code, string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>
            {
                Variante
            };
            list.AddRange(Variante_);
            return Dtc_IsRelevant(Code, list.ToArray());
        }

        public bool Dtc_IsRelevant(long Code, string[] Variante)
        {
            foreach (IFault fault in listOfFaults)
            {
                if (fault.FaultType == FaultType.Dtc && fault.Dtc.Code == Code && fault.Dtc.Relevanz && Variante.Any((string s) => s.Equals(fault.Dtc.Ecu.Variante, StringComparison.InvariantCultureIgnoreCase)))
                {
                    return true;
                }
            }

            return false;
        }

        public bool DtcVirtuell_IsRelevant(string CodeAsString)
        {
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.FaultType == FaultType.DtcVirtuell && listOfFault.DtcVirtuell.CodeAsString == CodeAsString)
                {
                    return true;
                }
            }

            return false;
        }

        public bool DtcSammel_IsRelevant(string CodeAsString)
        {
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.FaultType == FaultType.DtcSammel && listOfFault.DtcSammel.CodeAsString == CodeAsString)
                {
                    return true;
                }
            }

            return false;
        }

        public IDtc Dtc_GetByCode(long Code, string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>();
            list.Add(Variante);
            list.AddRange(Variante_);
            return Dtc_GetByCode(Code, list.ToArray());
        }

        public IDtc Dtc_GetByCode(long Code, string[] Variante)
        {
            foreach (IFault fault in listOfFaults)
            {
                if (fault.FaultType == FaultType.Dtc && fault.Dtc.Code == Code && Variante.Any((string s) => s.Equals(fault.Dtc.Ecu.Variante, StringComparison.InvariantCultureIgnoreCase)))
                {
                    return fault.Dtc;
                }
            }

            return null;
        }

        public IDtcVirtuell DtcVirtuell_GetByCode(string CodeAsString)
        {
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.FaultType == FaultType.DtcVirtuell && listOfFault.DtcVirtuell.CodeAsString == CodeAsString)
                {
                    return listOfFault.DtcVirtuell;
                }
            }

            return null;
        }

        public IDtcSammel DtcSammel_GetByCode(string CodeAsString)
        {
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.FaultType == FaultType.DtcSammel && listOfFault.DtcSammel.CodeAsString == CodeAsString)
                {
                    return listOfFault.DtcSammel;
                }
            }

            return null;
        }

        public IFaultList FilterLikeGUI()
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if ((listOfFault.FaultType == FaultType.Dtc && listOfFault.Dtc.Relevanz) || (listOfFault.FaultType == FaultType.DtcVirtuell && listOfFault.DtcVirtuell.Relevanz) || (listOfFault.FaultType == FaultType.DtcSammel && listOfFault.DtcSammel.Relevanz))
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByHfk(int HFK)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc != null && listOfFault.Dtc.HFK >= HFK)
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByVorhandenNr(int nr, params int[] nr_)
        {
            List<int> list = new List<int>();
            list.Add(nr);
            list.AddRange(nr_);
            return FilterByVorhandenNr(list.ToArray());
        }

        public IFaultList FilterByVorhandenNr(int[] nr)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc != null && listOfFault.Dtc.VorhandenNr_IsValue(nr))
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByFehlerklasse(FehlerklasseWert Fehlerklasse, params FehlerklasseWert[] Fehlerklasse_)
        {
            List<FehlerklasseWert> list = new List<FehlerklasseWert>();
            list.Add(Fehlerklasse);
            list.AddRange(Fehlerklasse_);
            return FilterByFehlerklasse(list.ToArray());
        }

        public IFaultList FilterByFehlerklasse(FehlerklasseWert[] Fehlerklasse)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc != null && Fehlerklasse.Contains(listOfFault.Dtc.Fehlerklasse))
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByFehlergruppe(FehlergruppeWert Fehlergruppe)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc != null && listOfFault.Dtc.Fehlergruppe == Fehlergruppe)
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByVarianten(string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>();
            list.Add(Variante);
            list.AddRange(Variante_);
            return FilterByVarianten(list.ToArray());
        }

        public IFaultList FilterByVarianten(string[] Variante)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc != null && Variante.Contains(listOfFault.Dtc.Ecu.Variante, StringComparer.OrdinalIgnoreCase))
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByUwKm(double Km, double Plus, double Minus, bool ohneKMberücksichtigen)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc == null)
                {
                    continue;
                }

                bool flag = false;
                foreach (IUwSaetze item in listOfFault.Dtc.UW_SAETZE)
                {
                    if (item.UW_KM >= Km - Minus && item.UW_KM <= Km + Plus)
                    {
                        list.Add(listOfFault);
                        break;
                    }

                    if (ohneKMberücksichtigen && (item.UW_KM == -1.0 || item.UW_KM == 0.0))
                    {
                        flag = true;
                    }
                }

                if (flag)
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByUwKm(double Km, double Plus, double Minus)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc == null)
                {
                    continue;
                }

                foreach (IUwSaetze item in listOfFault.Dtc.UW_SAETZE)
                {
                    if (item.UW_KM >= Km - Minus && item.UW_KM <= Km + Plus)
                    {
                        list.Add(listOfFault);
                        break;
                    }
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByUwKm(double Km, double PlusMinus)
        {
            return FilterByUwKm(Km, PlusMinus, PlusMinus);
        }

        public IFaultList FilterByUwKm(double Km)
        {
            return FilterByUwKm(Km, 0.0, 0.0);
        }

        public IFaultList FilterByUwZeit(double Zeit, double Plus, double Minus, bool ohneZeitberücksichtigen)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc == null)
                {
                    continue;
                }

                bool flag = false;
                foreach (IUwSaetze item in listOfFault.Dtc.UW_SAETZE)
                {
                    if (item.UW_ZEIT >= Zeit - Minus && item.UW_ZEIT <= Zeit + Plus)
                    {
                        list.Add(listOfFault);
                        break;
                    }

                    if (ohneZeitberücksichtigen && item.UW_ZEIT == -1.0)
                    {
                        flag = true;
                    }
                }

                if (flag)
                {
                    list.Add(listOfFault);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByUwZeit(double Zeit, double Plus, double Minus)
        {
            List<IFault> list = new List<IFault>();
            foreach (IFault listOfFault in listOfFaults)
            {
                if (listOfFault.Dtc == null)
                {
                    continue;
                }

                foreach (IUwSaetze item in listOfFault.Dtc.UW_SAETZE)
                {
                    if (item.UW_ZEIT >= Zeit - Minus && item.UW_ZEIT <= Zeit + Plus)
                    {
                        list.Add(listOfFault);
                        break;
                    }
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, list);
        }

        public IFaultList FilterByUwZeit(double Zeit, double PlusMinus)
        {
            return FilterByUwZeit(Zeit, PlusMinus, PlusMinus);
        }

        public IFaultList FilterByUwZeit(double Zeit)
        {
            return FilterByUwZeit(Zeit, 0.0, 0.0);
        }

        public IFaultList UpdateDtc(long Code, string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>();
            list.Add(Variante);
            list.AddRange(Variante_);
            return UpdateDtc(Code, list.ToArray());
        }

        public IFaultList UpdateDtc(long Code, string[] Variante)
        {
            BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle = authoringModule.VehicleDeepClone(rheingoldVehicle);
            foreach (string text in Variante)
            {
                IEcu authoringEcu = authoringVehicle.EcuList.Ecu_GetByVariante(text);
                if (authoringEcu == null)
                {
                    continue;
                }

                ECU eCU = vehicle.ECU.FirstOrDefault((ECU ecu) => string.Equals(ecu.ECU_GRUPPE, authoringEcu.Gruppe, StringComparison.InvariantCultureIgnoreCase));
                if (eCU == null)
                {
                    continue;
                }

                eCU.FEHLER = new ObservableCollection<DTC>();
                eCU.F_ANZ = 0;
                foreach (DTC item in rheingoldVehicle.ECU.FirstOrDefault((ECU ecu) => string.Equals(ecu.ECU_GRUPPE, authoringEcu.Gruppe, StringComparison.InvariantCultureIgnoreCase)).FEHLER)
                {
                    if (item.F_ORT != Code)
                    {
                        eCU.FEHLER.Add(item);
                        if (item.Relevance == true)
                        {
                            eCU.F_ANZ++;
                        }
                    }
                }

                DTC dTC = new DTC();
                dTC.F_ORT = Code;
                FaultCode faultCodeByCodeAndVariantName = databaseProvider.GetFaultCodeByCodeAndVariantName(dTC.F_ORT.Value, text, "F", rheingoldVehicle, authoringVehicle.FFMResolver);
                if (faultCodeByCodeAndVariantName != null)
                {
                    dTC.Id = faultCodeByCodeAndVariantName.ID;
                    dTC.Relevance = faultCodeByCodeAndVariantName.bRelevance;
                }
                else
                {
                    dTC.Id = -1;
                    dTC.Relevance = null;
                }

                List<IEcuJob> list = new List<IEcuJob>();
                VehicleIdent.SetDTCDetailValues(vehicle, eCU, authoringVehicle.EcuKom, 3, list, dTC);
                if (dTC.FS_LESEN_DETAIL_SUCCESSFULLY && dTC.F_HFK.HasValue && dTC.F_HFK > 0)
                {
                    if (dTC.Relevance == true)
                    {
                        eCU.F_ANZ++;
                    }

                    eCU.FEHLER.Add(dTC);
                }

                if (list != null && list.Count > 0)
                {
                    IEcuJob ecuJob = list[0];
                    string[] relevantJobResults = new string[8]
                    {
                        "JOB_STATUS",
                        "F_HFK",
                        "F_HEX_CODE",
                        "F_ORT_NR",
                        "F_ORT_TEXT",
                        "F_VORHANDEN_NR",
                        "F_UW_KM",
                        "F_UW_ZEIT"
                    };
                    ecuJob.JobResult.RemoveAll((IEcuResult j) => !relevantJobResults.Contains(j.Name, StringComparer.OrdinalIgnoreCase));
                    List<IEcuJob> ecuJobs = new List<IEcuJob>
                    {
                        ecuJob
                    };
                    authoringVehicle.FastaProtocoler.CreateAndAddEcuCommunication(eCU, ecuJobs, doFastaRelevantFiltering: false, LayoutGroup.D);
                }
            }

            return new FaultList(authoringModule, databaseProvider, authoringVehicle, vehicle)
            {
                isAvailable = true
            };
        }

        public IFaultList UpdateVarianten(string Variante, params string[] Variante_)
        {
            List<string> list = new List<string>();
            list.Add(Variante);
            list.AddRange(Variante_);
            return UpdateVarianten(list.ToArray());
        }

        public IFaultList UpdateVarianten(string[] Variante)
        {
            BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle = authoringModule.VehicleDeepClone(rheingoldVehicle);
            foreach (string text in Variante)
            {
                IEcu authoringEcu = authoringVehicle.EcuList.Ecu_GetByVariante(text);
                if (authoringEcu == null)
                {
                    continue;
                }

                ECU eCU = vehicle.ECU.FirstOrDefault((ECU ecu) => string.Equals(ecu.ECU_GRUPPE, authoringEcu.Gruppe, StringComparison.InvariantCultureIgnoreCase));
                if (eCU != null)
                {
                    eCU.FEHLER = new ObservableCollection<DTC>();
                    eCU.F_ANZ = 0;
                    IEcuJob ecuJob = authoringVehicle.EcuKom.ApiJob(text, "IDENT", "", 0, 0);
                    ecuJob.JobResult.RemoveAll((IEcuResult j) => j.Name != "JOB_STATUS");
                    ecuJob.FASTARelevant = true;
                    List<IEcuJob> list = new List<IEcuJob>
                    {
                        ecuJob
                    };
                    string stringResult = ecuJob.getStringResult(1, "JOB_STATUS");
                    if (string.IsNullOrEmpty(stringResult) || !stringResult.Equals("OKAY"))
                    {
                        CalculateVirtualFault(eCU);
                    }
                    else
                    {
                        HandleFSLesen(text, eCU, list);
                    }

                    authoringVehicle.FastaProtocoler.CreateAndAddEcuCommunication(eCU, list, doFastaRelevantFiltering: false, LayoutGroup.D);
                }
            }

            vehicle.CombinedFaults = new ObservableCollection<DTC>();
            vehicle.FaultList = new List<BMW.Rheingold.CoreFramework.DatabaseProvider.Fault>();
            new TransactionCalculateCombinedFaults(vehicle, authoringVehicle.FFMResolver).Execute(null);
            vehicle.CalculateFaultProperties(authoringVehicle.FFMResolver);
            return new FaultList(authoringModule, databaseProvider, authoringVehicle, vehicle);
        }

        private void HandleFSLesen(string variant, ECU clonedIstaVehicleEcu, List<IEcuJob> ecuJobsToProtocol)
        {
            IDiagnosticsBusinessData service = ServiceLocator.Current.GetService<IDiagnosticsBusinessData>();
            IEcuJob ecuJob = authoringVehicle.EcuKom.ApiJob(variant, "FS_LESEN", "", 0, 0);
            ProcessFSLesenResult(variant, clonedIstaVehicleEcu, ecuJobsToProtocol, ecuJob);
            if (ecuJob.IsOkay())
            {
                IEcuJob ecuJob2 = service.ExecuteFSLesenExpert(authoringVehicle.EcuKom, variant, 0);
                if (ecuJob2 != null)
                {
                    ProcessFSLesenResult(variant, clonedIstaVehicleEcu, ecuJobsToProtocol, ecuJob2);
                }
            }
        }

        private void ProcessFSLesenResult(string variant, ECU clonedIstaVehicleEcu, List<IEcuJob> ecuJobsToProtocol, IEcuJob fsLesenJob)
        {
            string[] relevantJobResults = new string[5]
            {
                "JOB_STATUS",
                "F_HEX_CODE",
                "F_ORT_NR",
                "F_ORT_TEXT",
                "F_VORHANDEN_NR"
            };
            fsLesenJob.JobResult.RemoveAll((IEcuResult j) => !relevantJobResults.Contains(j.Name, StringComparer.OrdinalIgnoreCase));
            for (int num = 1; num <= fsLesenJob.JobResultSets - 1; num++)
            {
                DTC dTC = new DTC();
                dTC.F_ORT = fsLesenJob.getintResult((ushort)num, "F_ORT_NR");
                if (dTC.F_ORT.HasValue)
                {
                    FaultCode faultCodeByCodeAndVariantName = databaseProvider.GetFaultCodeByCodeAndVariantName(dTC.F_ORT.Value, variant, "F", rheingoldVehicle, authoringVehicle.FFMResolver);
                    if (faultCodeByCodeAndVariantName != null)
                    {
                        dTC.Id = faultCodeByCodeAndVariantName.ID;
                        dTC.Relevance = faultCodeByCodeAndVariantName.bRelevance;
                    }
                    else
                    {
                        dTC.Id = -1;
                        dTC.Relevance = null;
                    }

                    List<IEcuJob> fsDetailJobs = new List<IEcuJob>();
                    VehicleIdent.SetDTCDetailValues(rheingoldVehicle, clonedIstaVehicleEcu, authoringVehicle.EcuKom, 3, fsDetailJobs, dTC);
                    if (dTC.Relevance == true)
                    {
                        clonedIstaVehicleEcu.F_ANZ++;
                    }

                    clonedIstaVehicleEcu.FEHLER.Add(dTC);
                }
            }

            string[] protocolRelevantJobResults = new string[4]
            {
                "JOB_STATUS",
                "F_HEX_CODE",
                "F_ORT_TEXT",
                "F_VORHANDEN_NR"
            };
            fsLesenJob.JobResult.RemoveAll((IEcuResult j) => !protocolRelevantJobResults.Contains(j.Name, StringComparer.OrdinalIgnoreCase));
            ecuJobsToProtocol.Add(fsLesenJob);
        }

        public IFaultList UpdateAlleVarianten()
        {
            _ = string.Empty;
            BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle = authoringModule.VehicleDeepClone(rheingoldVehicle);
            foreach (ECU item in vehicle.ECU)
            {
                item.FEHLER = new ObservableCollection<DTC>();
            }

            VehicleIdent vehicleIdent = new VehicleIdent(vehicle, 1, databaseProvider);
            vehicleIdent.EcuKom = authoringVehicle.EcuKom;
            vehicleIdent.DoVehicleTest(null);
            IEcuJob ecuJob = vehicleIdent.EcuKom.JobList.LastOrDefault((IEcuJob job) => string.Equals(job.JobName, "FS_LESEN_FUNKTIONAL", StringComparison.InvariantCultureIgnoreCase));
            string[] relevantJobResults = new string[3]
            {
                "JOB_STATUS",
                "ECUGROBNAME",
                "F_ANZ"
            };
            ecuJob.JobResult.RemoveAll((IEcuResult j) => !relevantJobResults.Contains(j.Name, StringComparer.OrdinalIgnoreCase) && !j.Name.Contains("F_ORT"));
            List<IEcuJob> ecuJobs = new List<IEcuJob>
            {
                ecuJob
            };
            authoringVehicle.FastaProtocoler.CreateAndAddEcuCommunication(ecuJob.EcuName, ecuJobs, doFastaRelevantFiltering: false, LayoutGroup.D);
            return new FaultList(authoringModule, databaseProvider, authoringVehicle, vehicle);
        }

        public IFaultList SetFaultList(List<IFault> FaultList)
        {
            return new FaultList(authoringModule, databaseProvider, authoringVehicle, rheingoldVehicle, FaultList);
        }

        private List<IFault> CalculateCombinedFault(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle clonedVehicle, string variant, List<IFault> updatedFaultList)
        {
            new TransactionCalculateCombinedFaults(clonedVehicle, null).Execute();
            foreach (DTC combinedFault in clonedVehicle.CombinedFaults)
            {
                ECU eCUbyDTC = clonedVehicle.GetECUbyDTC(combinedFault.FcId);
                if (eCUbyDTC == null || !(eCUbyDTC.VARIANTE == variant))
                {
                    continue;
                }

                List<IDtc> list = new List<IDtc>();
                foreach (DTC combinedFaultRelatedDtc in combinedFault.CombinedFaultRelatedDtcs)
                {
                    Dtc item = new Dtc(databaseProvider, authoringVehicle, clonedVehicle, eCUbyDTC, combinedFaultRelatedDtc, null);
                    list.Add(item);
                }

                Fault item2 = new Fault(databaseProvider, authoringVehicle, clonedVehicle, combinedFault, list);
                updatedFaultList.Add(item2);
            }

            return updatedFaultList;
        }

        private DTC CalculateVirtualFault(ECU Ecu)
        {
            Ecu.FEHLER.Clear();
            ICollection<XEP_VIRTUALFAULTCODES> xepVirtualFaultCodesByAnswerStateAndEcuGroup = databaseProvider.GetXepVirtualFaultCodesByAnswerStateAndEcuGroup(1m, Ecu.ECU_GRUPPE, rheingoldVehicle, authoringVehicle.FFMResolver);
            VehicleIdent.HandleVirtualErrorCodes(rheingoldVehicle, Ecu, xepVirtualFaultCodesByAnswerStateAndEcuGroup, authoringVehicle.FFMResolver, recalculateFaultProperties: false);
            if (Ecu.FEHLER.Count > 0)
            {
                return Ecu.FEHLER.FirstOrDefault();
            }

            return null;
        }

        public IEnumerable<IFault> FilterByIsarIds(HashSet<decimal> isarIds)
        {
            return listOfFaults.Where((IFault f) => isarIds.Contains(f.IsarID));
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}