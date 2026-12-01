using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace BMW.Authoring.Vehicle
{
    public class Dtc : IDtc, IHideObjectMembers
    {
        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider;
        private readonly Vehicle authoringVehicle;
        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle rheingoldVehicle;
        private readonly DTC rheingoldDtc;
        private string titel;
        private string vorhandenText;
        private bool sammelfehlerSet;
        private decimal sammelfehlerId = -1m;
        private FehlerklasseWert fehlerklasse;
        private FehlergruppeWert fehlergruppe;
        public IEcu Ecu { get; private set; }
        public long Code { get; private set; }

        public ITextContent Titel
        {
            get
            {
                if (string.IsNullOrEmpty(titel))
                {
                    titel = GetFaultTitel(Code.ToString(), Ecu.Variante, rheingoldVehicle, rheingoldVehicle.FaultList.FirstOrDefault((BMW.Rheingold.CoreFramework.DatabaseProvider.Fault w) => w.DTC.Id == rheingoldDtc.Id));
                }

                return new TextContent(titel, toStringAsPlainText: true);
            }
        }

        public string CodeAsString { get; private set; }
        public bool Relevanz { get; private set; }
        public long HFK { get; private set; }
        public long HLZ { get; private set; }
        public int ReadyNr { get; private set; }
        public int VorhandenNr { get; private set; }

        public ITextContent VorhandenText
        {
            get
            {
                if (string.IsNullOrEmpty(vorhandenText))
                {
                    vorhandenText = GetVorhandenText(Code.ToString(), Ecu.Variante, rheingoldVehicle, rheingoldVehicle.FaultList.FirstOrDefault((BMW.Rheingold.CoreFramework.DatabaseProvider.Fault w) => w.DTC.Id == rheingoldDtc.Id));
                }

                return new TextContent(vorhandenText, toStringAsPlainText: true);
            }
        }

        public int WarnungNr { get; private set; }
        public List<ISaeContext> SaeContext { get; private set; }

        public string SaeCodeString
        {
            get
            {
                if (SaeContext.Count > 0)
                {
                    return SaeContext[0].SaeCodeString;
                }

                return "";
            }
        }

        public ITextContent SaeCodeTitel
        {
            get
            {
                if (SaeContext.Count > 0)
                {
                    return SaeContext[0].SaeCodeTitel;
                }

                return new TextContent(string.Empty, toStringAsPlainText: true);
            }
        }

        public List<IUwSaetze> UW_SAETZE { get; private set; }

        public List<IUw> UWs
        {
            get
            {
                if (UW_SAETZE != null && UW_SAETZE.Count > 0)
                {
                    return UW_SAETZE[UW_SAETZE.Count - 1].UWs;
                }

                return null;
            }
        }

        public int UW_ANZ
        {
            get
            {
                if (UW_SAETZE != null && UW_SAETZE.Count > 0)
                {
                    return UW_SAETZE[UW_SAETZE.Count - 1].UW_ANZ;
                }

                return -1;
            }
        }

        public double UW_KM
        {
            get
            {
                if (UW_SAETZE != null && UW_SAETZE.Count > 0)
                {
                    return UW_SAETZE[UW_SAETZE.Count - 1].UW_KM;
                }

                return -1.0;
            }
        }

        public double UW_ZEIT
        {
            get
            {
                if (UW_SAETZE != null && UW_SAETZE.Count > 0)
                {
                    return UW_SAETZE[UW_SAETZE.Count - 1].UW_ZEIT;
                }

                return -1.0;
            }
        }

        public DateTime UW_ZEITasDateTime
        {
            get
            {
                if (UW_SAETZE != null && UW_SAETZE.Count > 0)
                {
                    return UW_SAETZE[UW_SAETZE.Count - 1].UW_ZEITasDateTime;
                }

                return DateTime.MinValue;
            }
        }

        public List<IZfsContext> ZfsContext { get; private set; }
        public bool SammelfehlerSet => sammelfehlerSet;

        public IDtcSammel SammelfehlerRef
        {
            get
            {
                foreach (IFault fault in authoringVehicle.FaultList)
                {
                    if (fault.IsarID == sammelfehlerId)
                    {
                        return fault.DtcSammel;
                    }
                }

                return null;
            }
        }

        public WarnlampenStatus WarnlampenStatus { get; private set; }
        public FehlerklasseWert Fehlerklasse => fehlerklasse;
        public FehlergruppeWert Fehlergruppe => fehlergruppe;

        public SaeCodeStatus SaeCodeStatus
        {
            get
            {
                if (SaeContext.Count > 0)
                {
                    return SaeContext[0].SaeCodeStatus;
                }

                return SaeCodeStatus.Unknown;
            }
        }

        public void _Write_WarnlampenStatus(WarnlampenStatus newValue)
        {
            WarnlampenStatus = newValue;
            rheingoldVehicle.GetDTC(rheingoldDtc.Id.Value).StateWarningLight = (int)newValue;
        }

        public void _Write_FirstSaeContextEntry(string newValue)
        {
            int num = -1;
            foreach (ISaeContext item2 in SaeContext)
            {
                num++;
                if (item2.SaeCodeString == newValue)
                {
                    if (num != 0)
                    {
                        SaeContext.RemoveAt(num);
                        SaeContext.Insert(0, item2);
                        typeSAEContext item = rheingoldDtc.SAEContext[num];
                        rheingoldDtc.SAEContext.RemoveAt(num);
                        rheingoldDtc.SAEContext.Insert(0, item);
                    }

                    break;
                }
            }
        }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public Dtc(PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, ECU ecu, DTC dtc, BMW.Authoring.Vehicle.Fault fault)
        {
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            rheingoldDtc = dtc;
            if (dtc != null)
            {
                FillSaeContext();
                FillUwSaetze();
                if (ecu != null && ecu.ECU_GRUPPE != null)
                {
                    Ecu = authoringVehicle.EcuList.Ecu_GetByGruppe(ecu.ECU_GRUPPE);
                }
                else
                {
                    Ecu = null;
                }

                Code = rheingoldDtc.F_ORT ?? (-1);
                CodeAsString = rheingoldDtc.FortAsHexString;
                Relevanz = rheingoldDtc.Relevance == true;
                HFK = rheingoldDtc.F_HFK ?? (-1);
                HLZ = rheingoldDtc.F_HLZ ?? (-1);
                ReadyNr = rheingoldDtc.F_READY_NR ?? (-1);
                VorhandenNr = rheingoldDtc.F_VORHANDEN_NR ?? (-1);
                WarnungNr = rheingoldDtc.F_WARNUNG_NR ?? (-1);
                FillFehlerKlasseFehlerGruppe(dtc.FaultClass, dtc.FaultGroup);
                WarnlampenStatus = (WarnlampenStatus)rheingoldDtc.StateWarningLight;
                GetSammelfehler();
                FillZfsContext();
            }
        }

        public bool UW_IsAvailableByNrName(long UW_NR, string UW_NAME)
        {
            if (UW_SAETZE != null && UW_SAETZE.Count > 0)
            {
                foreach (IUw uW in UW_SAETZE[UW_SAETZE.Count - 1].UWs)
                {
                    if (uW.UW_NR == UW_NR && (string.IsNullOrEmpty(UW_NAME) || string.Equals(uW.UW_NAME, UW_NAME, StringComparison.OrdinalIgnoreCase)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public T UW_getWertByNrName<T>(long UW_NR, string UW_NAME)
        {
            if (UW_SAETZE != null && UW_SAETZE.Count > 0)
            {
                foreach (IUw uW in UW_SAETZE[UW_SAETZE.Count - 1].UWs)
                {
                    if (uW.UW_NR == UW_NR && (string.IsNullOrEmpty(UW_NAME) || string.Equals(uW.UW_NAME, UW_NAME, StringComparison.OrdinalIgnoreCase)))
                    {
                        return uW.UW_WERT_getAs<T>();
                    }
                }
            }

            Type typeFromHandle = typeof(T);
            if (new List<Type>
            {
                typeof(short),
                typeof(int),
                typeof(long),
                typeof(double)
            }.Contains(typeFromHandle))
            {
                return (T)Convert.ChangeType(-1, typeof(T));
            }

            _ = typeFromHandle == typeof(byte[]);
            return default;
        }

        public T UW_getWertByName<T>(string UW_NAME_Regelement)
        {
            Regex regex = new Regex("^" + UW_NAME_Regelement + "$");
            if (UW_SAETZE != null && UW_SAETZE.Count > 0)
            {
                foreach (IUw uW in UW_SAETZE[UW_SAETZE.Count - 1].UWs)
                {
                    if (regex.Match(uW.UW_NAME).Success)
                    {
                        return uW.UW_WERT_getAs<T>();
                    }
                }
            }

            Type typeFromHandle = typeof(T);
            if (new List<Type>
            {
                typeof(short),
                typeof(int),
                typeof(long),
                typeof(double)
            }.Contains(typeFromHandle))
            {
                return (T)Convert.ChangeType(-1, typeof(T));
            }

            _ = typeFromHandle == typeof(byte[]);
            return default;
        }

        public List<T> UW_getWerteByName<T>(string UW_NAME_Regelement)
        {
            List<T> list = new List<T>();
            if (UW_SAETZE != null && UW_SAETZE.Count > 0)
            {
                foreach (IUwSaetze item in UW_SAETZE)
                {
                    list.Add(item.UW_getWertByName<T>(UW_NAME_Regelement));
                }
            }

            return list;
        }

        public bool VorhandenNr_IsValue(int nr, params int[] nr_)
        {
            List<int> list = new List<int>
            {
                nr
            };
            list.AddRange(nr_);
            return VorhandenNr_IsValue(list.ToArray());
        }

        public bool VorhandenNr_IsValue(int[] nr)
        {
            return nr.Contains(VorhandenNr);
        }

        private string GetFaultTitel(string fort, string variante, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, BMW.Rheingold.CoreFramework.DatabaseProvider.Fault dtcFault)
        {
            if (dtcFault != null && dtcFault.FaultLabel != null)
            {
                return dtcFault.FaultLabel;
            }

            return databaseProvider.GetEcuFaultLabelByFaultCodeAndEcuVariant(fort, (variante != null) ? variante.ToLowerInvariant() : string.Empty, vehicle, null)?.Title;
        }

        private string GetVorhandenText(string fort, string variante, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, BMW.Rheingold.CoreFramework.DatabaseProvider.Fault dtcFault)
        {
            string result = null;
            if (dtcFault != null && dtcFault.ExistingLabel != null)
            {
                result = dtcFault.ExistingLabel;
            }
            else
            {
                foreach (XEP_FAULTMODELABELS item in databaseProvider.GetEcuFaultAdditionalLabel(fort, variante).ToList())
                {
                    //[-] if (databaseProvider.EvaluateXepRulesById(item.ID, vehicle, null) && !string.IsNullOrEmpty(item.Code) && Convert.ToInt64(item.Code, CultureInfo.InvariantCulture) == VorhandenNr)
                    //[+] if (databaseProvider.EvaluateXepRulesById(item.ID.ToString(CultureInfo.InvariantCulture), vehicle, null) && !string.IsNullOrEmpty(item.Code) && Convert.ToInt64(item.Code, CultureInfo.InvariantCulture) == VorhandenNr)
                    if (databaseProvider.EvaluateXepRulesById(item.ID.ToString(CultureInfo.InvariantCulture), vehicle, null) && !string.IsNullOrEmpty(item.Code) && Convert.ToInt64(item.Code, CultureInfo.InvariantCulture) == VorhandenNr)
                    {
                        result = item.Title;
                    }
                }
            }

            return result;
        }

        private void GetSammelfehler()
        {
            foreach (BMW.Rheingold.CoreFramework.DatabaseProvider.Fault fault in rheingoldVehicle.FaultList)
            {
                if (!fault.DTC.IsCombined)
                {
                    continue;
                }

                foreach (DTC combinedFaultRelatedDtc in fault.DTC.CombinedFaultRelatedDtcs)
                {
                    if (combinedFaultRelatedDtc.Id == rheingoldDtc.Id)
                    {
                        sammelfehlerSet = true;
                        sammelfehlerId = fault.DTC.Id ?? (-1m);
                        return;
                    }
                }
            }

            sammelfehlerSet = false;
        }

        private void FillSaeContext()
        {
            SaeContext = new List<ISaeContext>();
            foreach (typeSAEContext item in rheingoldDtc.SAEContext)
            {
                SaeContext.Add(new SaeContext(item, databaseProvider));
            }
        }

        private void FillUwSaetze()
        {
            UW_SAETZE = new List<IUwSaetze>();
            foreach (typeDTCContext item in rheingoldDtc.DTCContext)
            {
                UW_SAETZE.Add(new UwSaetze(rheingoldVehicle, item));
            }
        }

        private void FillZfsContext()
        {
            ZfsContext = new List<IZfsContext>();
            //[-] if (!SessionInfoAccessor.SessionInfo.ZfsSuccessfull || rheingoldVehicle.ZFS.Count <= 0)
            //[+] if (ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.ZfsSuccessfull != true || rheingoldVehicle.ZFS.Count <= 0)
            if (ClientContext.GetClientContext(rheingoldVehicle)?.SessionInfo?.ZfsSuccessfull != true || rheingoldVehicle.ZFS.Count <= 0)
            {
                return;
            }

            foreach (ZFSResult zF in rheingoldVehicle.ZFS)
            {
                if (zF.STAT_DM_MELDUNG_NR == Code)
                {
                    ZfsContext.Add(new ZfsContext(zF));
                }
            }
        }

        private void FillFehlerKlasseFehlerGruppe(int faultClass, int faultGroup)
        {
            fehlerklasse = VehicleUtilities.GetFehlerklasseWert(faultClass);
            fehlergruppe = VehicleUtilities.GetFehlergruppeWert(faultGroup);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}