using BMW.ISPI.TRIC.ISTA.Configuration.Constants;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.ImportantLogging;
using PsdzClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using BMW.Rheingold.Diagnostics.Common;

#pragma warning disable CS0649, CS0618
namespace BMW.Rheingold.Diagnostics
{
    [PreserveSource(Hint = "No update", SuppressWarning = true)]
    public class VehicleIdent
    {
        private IEcuKom ecuKom;

        private Vehicle vecInfo;

        private static bool hideBogusFaults = true;

        private static bool hideUnknownFaults;

        private string sgbmIdNavD = "";

        private static readonly DateTime CarbDataRelevantChinaProductionDate = new DateTime(2023, 1, 1);

        private static bool allowFsLesenErrorInterpretationResult = ConfigSettings.GetFeatureEnabledStatus("AllowFsLesenErrorResult").IsActive;

        private PsdzDatabase dbConnector { get; set; }

        public static IList<IEcuJob> FastaRelevantJobsDuringVehicleTest { get; set; } = new List<IEcuJob>();

        public string SgbmIdNavD => sgbmIdNavD;

        public Vehicle VecInfo
        {
            get
            {
                return vecInfo;
            }
            internal set
            {
                vecInfo = value;
            }
        }

        public IEcuKom EcuKom
        {
            get
            {
                return ecuKom;
            }
            set
            {
                ecuKom = value;
            }
        }

        public int RetryCount => ConfigSettings.getConfigint("BMW.Rheingold.Diagnostics.VehicleIdent.RetryCount", 1);

        public bool IsCarbDataRelevant
        {
            get
            {
                Vehicle vehicle = VecInfo;
                if (vehicle == null)
                {
                    Log.Info("VehicleIdent.IsCarbDataRelevant", "VecInfo is null");
                    return false;
                }
                if (IsCarbRelevantBrand(vehicle))
                {
                    if (!IsCarbRelevantUsVehicle(vehicle))
                    {
                        return IsCarbRelevantChinaVehicle(vehicle);
                    }
                    return true;
                }
                return false;
            }
        }

        private bool IsCarbRelevantBrand(IVehicle vehicle)
        {
            if (!vehicle.Marke.Equals(BrandName.BMWPKW.ToString(useXmlEnumAttribute: true), StringComparison.OrdinalIgnoreCase) && !vehicle.Marke.Equals(BrandName.ROLLSROYCEPKW.ToString(useXmlEnumAttribute: true), StringComparison.OrdinalIgnoreCase))
            {
                return vehicle.Marke.Equals(BrandName.MINIPKW.ToString(useXmlEnumAttribute: true), StringComparison.OrdinalIgnoreCase);
            }
            return true;
        }

        private bool IsCarbRelevantUsVehicle(IVehicle vehicle)
        {
            if ("US".Equals(vehicle.Land, StringComparison.OrdinalIgnoreCase) || "USA".Equals(vehicle.Land, StringComparison.OrdinalIgnoreCase))
            {
                return "US".Equals(vehicle.BaseVersion, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        private bool IsCarbRelevantChinaVehicle(IVehicle vehicle)
        {
            if (vehicle.HasSA("8AA"))
            {
                return vehicle.ProductionDate >= CarbDataRelevantChinaProductionDate;
            }
            return false;
        }

        public VehicleIdent(Vehicle gvecInfo, PsdzDatabase dbConnector)
        {
            vecInfo = gvecInfo;
            this.dbConnector = dbConnector;
        }

        public VehicleIdent(Vehicle gvecInfo, int x, PsdzDatabase dbConnector) : this(gvecInfo, dbConnector)
        {

        }

        public bool DoVehicleTest(IProgressMonitor monitor)
        {
            return true;
        }

        public static void SetECUColor(IEcu myECU, IdentificationLevel identLevel)
        {
            if (myECU == null)
            {
                Log.Warning("VehicleIdent.setECUColor()", "myECU was null");
            }
            else if (ProgrammingErrorDetection.HasEcuProgrammingError(myECU))
            {
                myECU.ECUTreeColor = "#4169E1";
            }
            else if (ConfigSettings.OperationalMode == OperationalMode.ISTA || ConfigSettings.OperationalMode == OperationalMode.OPAPI || ConfigSettings.IsLightModeActive)
            {
                if (myECU.IDENT_SUCCESSFULLY)
                {
                    myECU.ECUTreeColor = "#008000";
                    return;
                }
                myECU.ECUTreeColor = "#C39F0D";
                if ((identLevel == IdentificationLevel.VINVehicleReadout || identLevel == IdentificationLevel.VINVehicleReadoutOnlineUpdated) && myECU.ECU_ASSEMBLY_CONFIRMED)
                {
                    myECU.ECUTreeColor = "#C39F0D";
                }
                else
                {
                    myECU.ECUTreeColor = "#A9A9A9";
                }
            }
            else if (myECU.IDENT_SUCCESSFULLY)
            {
                int num = 0;
                if (myECU.FS_SUCCESSFULLY)
                {
                    if (myECU.FEHLER != null)
                    {
                        foreach (IDtc item in myECU.FEHLER)
                        {
                            bool? relevance = item.Relevance;
                            if (relevance.HasValue)
                            {
                                if (relevance == true)
                                {
                                    num++;
                                }
                                else if (!hideBogusFaults)
                                {
                                    num++;
                                }
                            }
                            else if (!hideUnknownFaults)
                            {
                                num++;
                            }
                        }
                        if (num > 0)
                        {
                            myECU.ECUTreeColor = "#C39F0D";
                        }
                        else
                        {
                            myECU.ECUTreeColor = "#008000";
                        }
                    }
                    else
                    {
                        myECU.ECUTreeColor = "#A9A9A9";
                    }
                }
                else
                {
                    myECU.ECUTreeColor = "#A9A9A9";
                }
            }
            else if ((identLevel == IdentificationLevel.VINVehicleReadout || identLevel == IdentificationLevel.VINVehicleReadoutOnlineUpdated) && myECU.ECU_ASSEMBLY_CONFIRMED)
            {
                myECU.ECUTreeColor = "#A52A2A";
            }
            else
            {
                myECU.ECUTreeColor = "#A9A9A9";
            }
        }


        private static bool DoEcuJob(Vehicle vecInfo, IEcu ecu, string jobNames)
        {
            if (vecInfo == null)
            {
                return true;
            }
            try
            {
                if (ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.Diagnostics.VehicleIdent.SkipECUJobNotResp", defaultValue: true) && vecInfo.BNType == BNType.BN2020)
                {
                    if (ecu == null || ecu.IDENT_SUCCESSFULLY)
                    {
                        return true;
                    }
                    Log.Warning("DoEcuJob", "For the ECU 'sgbd:" + ecu.ECU_SGBD + "_adr:" + ecu.ECU_ADR + "_name:" + ecu.ECU_NAME + "' the following jobs are not executed: " + jobNames + ", because the indexing failed.");
                    SetECUColor(ecu, vecInfo.VehicleIdentLevel);
                    return false;
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("DoEcuJob", exception);
            }
            return true;
        }

        private static F_UW ProcessEnvironmentConditions(ushort resultSet, int i, IEcuJob ecuJob)
        {
            string resultName = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_TEXT", i);
            string resultName2 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_EINH", i);
            string resultName3 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_NR", i);
            string resultName4 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_WERT", i);
            string resultName5 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_NAME", i);
            string text = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_TYP", i);
            string resultName6 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}_DATA", i);
            string resultName7 = string.Format(CultureInfo.InvariantCulture, "F_UW{0}", i);
            return new F_UW
            {
                F_UW_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(resultSet, resultName)),
                F_UW_EINH = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(resultSet, resultName2)),
                F_UW_NR = ecuJob.getintResult(resultSet, resultName3),
                F_UW_WERT = ecuJob.getResult(resultSet, resultName4),
                F_UW_NAME = ecuJob.getResultsAs(resultName5, "", resultSet),
                F_UW_TYP = ProcessEnvironmentConditionsUWTyp(text, ecuJob.getResultsAs(text, "", resultSet)),
                F_UW_DATA = ecuJob.getResultsAs<byte[]>(resultName6, null, resultSet),
                F_UW_RAW = ecuJob.getResult(resultSet, resultName7)
            };
        }

        private static UwType ProcessEnvironmentConditionsUWTyp(string f_UWx_TYP, string f_UWx_TYP_Value)
        {
            if (!string.IsNullOrEmpty(f_UWx_TYP_Value))
            {
                switch (f_UWx_TYP_Value)
                {
                    case "0-n":
                        return UwType.Discrete;
                    case "DATA":
                        return UwType.DATA;
                    case "LP":
                        return UwType.LP;
                    case "TEXT":
                        return UwType.TEXT;
                    case "WMU":
                        return UwType.WMU;
                    default:
                        Log.Warning("VehicleIdent.ReadFSLesenUWTyp()", "Value of {1} is unknown: {2}", f_UWx_TYP, f_UWx_TYP_Value);
                        return UwType.UNKNOWN;
                }
            }
            return UwType.NONE;
        }

        private static void SetDtcRelevanceBasedOnStatusByte(DTC dtc, IEcuJob fsDetailJob, ushort set)
        {
            try
            {
                short? num = fsDetailJob.getshortResult(set, "F_UW_ANZ");
                if (!num.HasValue || num <= 0)
                {
                    short? num2 = fsDetailJob.getshortResult(set, "F_STATUSBYTE");
                    if (num2 == 96 || num2 == 32)
                    {
                        dtc.Relevance = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warning("VehicleIdent.SetDtcRelevanceBasedOnStatusByte()", "DTC: {0} query environment parameters failed with exception: {1}", dtc.F_ORT, ex.ToString());
            }
        }

        private static void ReadFSLesenBasicInfo(ECU sg, DTC fDTC, IEcuJob physFSJob)
        {
            ushort num = 1;
            bool flag = false;
            for (ushort num2 = 0; num2 <= physFSJob.JobResultSets; num2++)
            {
                if (fDTC.F_ORT == physFSJob.getintResult(num2, "F_ORT_NR"))
                {
                    num = num2;
                    flag = true;
                    break;
                }
            }
            if (physFSJob.IsOkay())
            {
                if (flag)
                {
                    fDTC.F_ART = physFSJob.getintResult(num, "F_ART_NR");
                    fDTC.F_ORT = physFSJob.getintResult(num, "F_ORT_NR");
                    fDTC.F_VERSION = physFSJob.getintResult(num, "F_VERSION");
                    if (!fDTC.F_VERSION.HasValue)
                    {
                        fDTC.F_VERSION = 0L;
                    }
                    if (sg.DiagProtocoll == typeDiagProtocoll.DS2 || sg.DiagProtocoll == typeDiagProtocoll.UNKNOWN || !fDTC.F_ART.HasValue)
                    {
                        fDTC.DTCContext = new ObservableCollection<typeDTCContext>();
                        fDTC.F_ORT_TEXT = FormatConverter.Ascii2UTF8(physFSJob.getStringResult(num, "F_ORT_TEXT"));
                        fDTC.F_HFK = physFSJob.getintResult(num, "F_HFK");
                        fDTC.F_LZ = physFSJob.getintResult(num, "F_LZ");
                        fDTC.F_FEHLERKLASSE_NR = physFSJob.getintResult(num, "F_CLA");
                        typeDTCContext typeDTCContext = new typeDTCContext();
                        typeDTCContext.F_UW = new ObservableCollection<F_UW>();
                        typeDTCContext.F_UW_KM = physFSJob.getintResult(num, "F_UW_KM");
                        if (!typeDTCContext.F_UW_KM.HasValue)
                        {
                            try
                            {
                                string stringResult = physFSJob.getStringResult(num, "F_KM_LAST");
                                if (!string.IsNullOrEmpty(stringResult))
                                {
                                    string[] array = stringResult.Split(' ');
                                    if (array.Length != 0)
                                    {
                                        typeDTCContext.F_UW_KM = Convert.ToInt32(array[0]);
                                    }
                                }
                            }
                            catch (Exception)
                            {
                            }
                        }
                        typeDTCContext.F_UW_ZEIT = physFSJob.getintResult(num, "F_UW_ZEIT");
                        typeDTCContext.F_UW_ANZ = physFSJob.getshortResult(num, "F_UW_ANZ");
                        try
                        {
                            for (int i = 1; i <= typeDTCContext.F_UW_ANZ; i++)
                            {
                                typeDTCContext.F_UW.Add(ProcessEnvironmentConditions(num, i, physFSJob));
                            }
                        }
                        catch (Exception ex2)
                        {
                            Log.Warning("VehicleIdent.doECUReadFS()", "DTC: {0} query environment parameters failed with exception: {1}", fDTC.F_ORT, ex2.ToString());
                        }
                        fDTC.DTCContext.Add(typeDTCContext);
                        int? num3 = physFSJob.getintResult(num, "F_ART_ANZ");
                        if (num3.HasValue && num3 > 0)
                        {
                            fDTC.F_ART_EXT = new ObservableCollection<typeFArtExt>();
                            for (int j = 1; j <= num3; j++)
                            {
                                string resultName = string.Format(CultureInfo.InvariantCulture, "F_ART{0}_TEXT", j);
                                string resultName2 = string.Format(CultureInfo.InvariantCulture, "F_ART{0}_NR", j);
                                typeFArtExt typeFArtExt = new typeFArtExt();
                                typeFArtExt.F_ART_TEXT = FormatConverter.Ascii2UTF8(physFSJob.getStringResult(num, resultName));
                                short? num4 = physFSJob.getshortResult(num, resultName2);
                                typeFArtExt.F_ART_NR = (num4.HasValue ? num4.Value : (-1));
                                if (!fDTC.F_ART_EXT.Contains(typeFArtExt))
                                {
                                    fDTC.F_ART_EXT.Add(typeFArtExt);
                                }
                            }
                        }
                        else
                        {
                            fDTC.F_ART = physFSJob.getintResult(num, "F_ART1_NR");
                        }
                    }
                    if (fDTC.F_ORT.HasValue)
                    {
                        fDTC.F_HEX_CODE = physFSJob.getByteArrayResult(num, "F_HEX_CODE", out var _);
                    }
                }
                else
                {
                    sg.FS_SUCCESSFULLY = true;
                }
            }
            else
            {
                Log.Warning("VehicleIdent.doECUReadFSDetails()", "JOB_STATUS for ecu: {0:X2}/{1} was not OKAY! was: {2}", sg.ID_SG_ADR, sg.ECU_GRUPPE, physFSJob.getStringResult("JOB_STATUS"));
                if (physFSJob.IsJobState("ERROR_ECU_NACK"))
                {
                    sg.FS_SUCCESSFULLY = true;
                }
            }
        }


        public static bool SetDTCDetailValues(Vehicle vecInfo, ECU sg, IEcuKom ecuKom, int retries, IList<IEcuJob> fsDetailJobs, DTC fDTC)
        {
            if (!DoEcuJob(vecInfo, sg, "FS_LESEN_DETAIL,FS_LESEN"))
            {
                return false;
            }
            if (!fDTC.IsVirtual)
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                IEcuJob ecuJob = ecuKom.ApiJob(sg.ECU_SGBD, "FS_LESEN_DETAIL", fDTC.F_ORT.ToString(), string.Empty, retries);
                fsDetailJobs.Add(ecuJob);
                stopwatch.Stop();
                ImportantLoggingItem.DurationFSLesen += stopwatch.Elapsed;
                if (ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.Diagnostics.VehicleIdent.InjectFSLesenDetailJobsToFasta", defaultValue: true))
                {
                    ecuJob.maskResultFASTARelevant(defRelevant: true);
                    FastaRelevantJobsDuringVehicleTest.Add(ecuJob);
                }
                bool flag = ecuJob.IsOkay();
                if (!flag && allowFsLesenErrorInterpretationResult && ServiceLocator.Current.GetService<IDiagnosticsBusinessData>().IsEES25Vehicle(vecInfo))
                {
                    string stringResult = ecuJob.getStringResult("JOB_STATUS");
                    if (!string.IsNullOrEmpty(stringResult) && stringResult.Equals("ERROR_INTERPRETATION", StringComparison.InvariantCultureIgnoreCase))
                    {
                        flag = true;
                        ServiceLocator.Current.GetService<IFasta2Service>().AddServiceCode(value: sg.VARIANTE + ", " + fDTC.FortAsHexString, name: ServiceCodes.ANA13_ErrorInterpretationFsLesenDetail_nu_LF, layoutGroup: LayoutGroup.D, allowMultipleEntries: true);
                    }
                }
                if (flag)
                {
                    fDTC.DTCContext = new ObservableCollection<typeDTCContext>();
                    fDTC.F_VERSION = ecuJob.getintResult("F_VERSION");
                    fDTC.F_HEX_CODE = ecuJob.getByteArrayResult("F_HEX_CODE", out var _);
                    fDTC.F_CODE = ecuJob.getStringResult(1, "F_CODE");
                    fDTC.F_PCODE = ecuJob.getushortResult(1, "F_PCODE");
                    fDTC.F_PCODE_STRING = ecuJob.getStringResult(1, "F_PCODE_STRING");
                    fDTC.F_PCODE_TEXT = ecuJob.getStringResult(1, "F_PCODE_TEXT");
                    fDTC.F_SAE_CODE = ecuJob.getuintResult(1, "F_SAE_CODE");
                    fDTC.F_SAE_CODE_STRING = ecuJob.getStringResult(1, "F_SAE_CODE_STRING");
                    fDTC.F_SAE_CODE_TEXT = ecuJob.getStringResult(1, "F_SAE_CODE_TEXT");
                    fDTC.F_LZ = ecuJob.getintResult(1, "F_LZ");
                    if (fDTC.F_VERSION == 3 || sg.DiagProtocoll == typeDiagProtocoll.UDS)
                    {
                        fDTC.F_EREIGNIS_DTC = ecuJob.getintResult("F_EREIGNIS_DTC");
                    }
                    if (ConfigSettings.GetFeatureEnabledStatus("FsLesenExpertOldCode").IsActive)
                    {
                        for (ushort num = 1; num < ecuJob.JobResultSets; num++)
                        {
                            typeDTCContext typeDTCContext = new typeDTCContext();
                            typeDTCContext.F_UW = new ObservableCollection<F_UW>();
                            typeDTCContext.F_UW_KM = ecuJob.getintResult(num, "F_UW_KM");
                            typeDTCContext.F_UW_KM_SUPREME = ecuJob.getdoubleResult(num, "F_UW_KM_SUPREME");
                            typeDTCContext.F_UW_ZEIT = ecuJob.getintResult(num, "F_UW_ZEIT");
                            typeDTCContext.F_UW_ZEIT_SUPREME = ecuJob.getdoubleResult(num, "F_UW_ZEIT_SUPREME");
                            typeDTCContext.F_UW_ANZ = ecuJob.getshortResult(num, "F_UW_ANZ");
                            if (typeDTCContext.F_UW_ANZ <= 0)
                            {
                                short? num2 = ecuJob.getshortResult(num, "F_STATUSBYTE");
                                if (num2 == 96 || num2 == 32)
                                {
                                    fDTC.Relevance = false;
                                }
                            }
                            try
                            {
                                for (int i = 1; i <= typeDTCContext.F_UW_ANZ; i++)
                                {
                                    typeDTCContext.F_UW.Add(ProcessEnvironmentConditions(num, i, ecuJob));
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Warning("VehicleIdent.doECUReadFSDetails()", "DTC: {0} query environment parameters failed with exception: {1}", fDTC.F_ORT, ex.ToString());
                            }
                            fDTC.DTCContext.Add(typeDTCContext);
                        }
                    }
                    else
                    {
                        for (ushort num3 = 1; num3 < ecuJob.JobResultSets; num3++)
                        {
                            typeDTCContext typeDTCContext2 = new typeDTCContext();
                            typeDTCContext2.F_UW = new ObservableCollection<F_UW>();
                            typeDTCContext2.F_UW_KM = ecuJob.getintResult(num3, "F_UW_KM");
                            typeDTCContext2.F_UW_KM_SUPREME = ecuJob.getdoubleResult(num3, "F_UW_KM_SUPREME");
                            typeDTCContext2.F_UW_ZEIT = ecuJob.getintResult(num3, "F_UW_ZEIT");
                            typeDTCContext2.F_UW_ZEIT_SUPREME = ecuJob.getdoubleResult(num3, "F_UW_ZEIT_SUPREME");
                            typeDTCContext2.F_UW_ANZ = ecuJob.getshortResult(num3, "F_UW_ANZ");
                            SetDtcRelevanceBasedOnStatusByte(fDTC, ecuJob, num3);
                            try
                            {
                                for (int j = 1; j <= typeDTCContext2.F_UW_ANZ; j++)
                                {
                                    typeDTCContext2.F_UW.Add(ProcessEnvironmentConditions(num3, j, ecuJob));
                                }
                            }
                            catch (Exception ex2)
                            {
                                Log.Warning("VehicleIdent.doECUReadFSDetails()", "DTC: {0} query environment parameters failed with exception: {1}", fDTC.F_ORT, ex2.ToString());
                            }
                            fDTC.DTCContext.Add(typeDTCContext2);
                        }
                        SetDtcRelevanceBasedOnStatusByte(fDTC, ecuJob, (ushort)ecuJob.JobResultSets);
                    }
                    if (!new ObservableCollection<typeDTCContext>(from c in fDTC.DTCContext
                                                                  orderby c.F_UW_KM_SUPREME ?? ((double?)c.F_UW_KM), c.F_UW_ZEIT_SUPREME ?? ((double?)c.F_UW_ZEIT)
                                                                  select c).SequenceEqual(fDTC.DTCContext))
                    {
                        Log.Warning(Log.CurrentMethod(), "Sorting DTCContext collection by mileage and timestamp gave different ordering than the ordering provided via 'FS_LESEN_DETAIL' JobResultSets.");
                    }
                    fDTC.F_ORT_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_ORT_TEXT"));
                    fDTC.F_READY_NR = ecuJob.getshortResult("F_READY_NR");
                    fDTC.F_READY_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_READY_TEXT"));
                    fDTC.F_VORHANDEN_NR = ecuJob.getshortResult("F_VORHANDEN_NR");
                    fDTC.F_VORHANDEN_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_VORHANDEN_TEXT"));
                    fDTC.F_WARNUNG_NR = ecuJob.getshortResult("F_WARNUNG_NR");
                    fDTC.F_WARNUNG_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_WARNUNG_TEXT"));
                    if (vecInfo.Classification.IsNewFaultMemoryActive)
                    {
                        object result = ecuJob.getResult("F_FEHLERKLASSE");
                        if (result != null)
                        {
                            fDTC.F_FEHLERKLASSE_NR = int.Parse(result.ToString());
                        }
                        else
                        {
                            fDTC.F_FEHLERKLASSE_NR = null;
                        }
                    }
                    else
                    {
                        fDTC.F_FEHLERKLASSE_NR = ecuJob.getshortResult("F_FEHLERKLASSE_NR");
                    }
                    fDTC.F_FEHLERKLASSE_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_FEHLERKLASSE_TEXT"));
                    fDTC.F_SYMPTOM_NR = ecuJob.getushortResult("F_SYMPTOM_NR");
                    fDTC.F_SYMPTOM_TEXT = FormatConverter.Ascii2UTF8(ecuJob.getStringResult(1, "F_SYMPTOM_TEXT"));
                    fDTC.F_HFK = ecuJob.getshortResult("F_HFK");
                    fDTC.F_HLZ = ecuJob.getshortResult("F_HLZ");
                    fDTC.F_UEBERLAUF = ecuJob.getshortResult("F_UEBERLAUF");
                    fDTC.FS_LESEN_DETAIL_SUCCESSFULLY = true;
                }
                else
                {
                    if (ecuJob.JobErrorCode != 98)
                    {
                        return false;
                    }
                    Log.Warning("VehicleIdent.doECUReadFSDetails()", "no FS_LESEN_DETAIL available (SYS_0008)");
                    IEcuJob physFSJob = ecuKom.ApiJob(sg.ECU_SGBD, "FS_LESEN", fDTC.F_ORT.ToString(), string.Empty, retries);
                    ReadFSLesenBasicInfo(sg, fDTC, physFSJob);
                }
            }
            else
            {
                fDTC.FS_LESEN_DETAIL_SUCCESSFULLY = true;
            }
            return true;
        }

        public static void HandleVirtualErrorCodes(Vehicle vecInfo, ECU mECU, ICollection<XEP_VIRTUALFAULTCODES> faultList, IFFMDynamicResolver resolver, bool recalculateFaultProperties = true)
        {
            if (faultList != null && faultList.Any())
            {
                Log.Info("VehicleIdent.HandleVirtualErrorCodes()", "Found {0} virtual fault codes", faultList.Count);
                foreach (XEP_VIRTUALFAULTCODES fault in faultList)
                {
                    Log.Info("VehicleIdent.HandleVirtualErrorCodes()", "Fault code: {0}", fault.CODE);
                    DTC dTCByFaultCode = DTC.GetDTCByFaultCode(fault);
                    if (dTCByFaultCode.DTCContext == null)
                    {
                        dTCByFaultCode.DTCContext = new ObservableCollection<typeDTCContext>();
                    }
                    typeDTCContext typeDTCContext = new typeDTCContext();
                    typeDTCContext.F_UW = new ObservableCollection<F_UW>();
                    typeDTCContext.F_UW_ANZ = 0;
                    typeDTCContext.SetCurrentMileage(vecInfo);
                    typeDTCContext.SetCurrentTimestamp(vecInfo);
                    dTCByFaultCode.DTCContext.Add(typeDTCContext);
                    if (dTCByFaultCode != null)
                    {
                        mECU.FEHLER.AddIfNotContains(dTCByFaultCode);
                        mECU.F_ANZ++;
                    }
                }
                if (recalculateFaultProperties)
                {
                    vecInfo.CalculateFaultProperties(resolver);
                }
            }
            else
            {
                Log.Info("VehicleIdent.HandleVirtualErrorCodes()", "No virtual fault codes found; faultList was null or empty");
            }
        }

        public static string CreateSaeTitle(string saeCode, string saeText)
        {
            string result = null;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            if (string.IsNullOrEmpty(saeCode) && string.IsNullOrEmpty(saeText))
            {
                Log.Error(Log.CurrentMethod(), "No SAE Code and no SAE Text could be retrieved");
                return null;
            }
            if (string.IsNullOrEmpty(saeCode))
            {
                Log.Warning(Log.CurrentMethod(), "No SAE Code retrieved for SAE Text: {0}", saeText);
                flag2 = true;
            }
            if (string.IsNullOrEmpty(saeText))
            {
                Log.Warning(Log.CurrentMethod(), "No SAE Text retrieved for SAE Code: {0}", saeCode);
                flag3 = true;
            }
            if (!flag3 && (saeText.StartsWith("P") || saeText.StartsWith("U") || saeText.StartsWith("C") || saeText.StartsWith("B")) && int.TryParse(saeText.Substring(0, 5).Substring(1, 1), out var _))
            {
                result = saeText;
                flag = true;
            }
            if (!flag3 && !flag2 && !flag)
            {
                result = saeCode + " " + saeText;
                flag = true;
            }
            if (flag3 && !flag2 && !flag)
            {
                result = saeCode;
                flag = true;
            }
            if (!flag3 && flag2 && !flag)
            {
                result = saeText;
                flag = true;
            }
            return result;
        }
    }
}
