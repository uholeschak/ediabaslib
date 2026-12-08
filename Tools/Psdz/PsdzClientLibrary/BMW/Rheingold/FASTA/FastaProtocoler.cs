using BMW.ISPI.TRIC.ISTA.Common;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.Utility;
using BMW.Rheingold.FASTA.Scheme2;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.UnitConverter;
using BMW.Rheingold.FASTA.Model;

#pragma warning disable CS0218, CS0219, CS0618
namespace BMW.Rheingold.FASTA
{
    public abstract class FastaProtocoler
    {
        private readonly bool HideBogusFaults = ConfigSettings.OperationalMode == OperationalMode.ISTA || ConfigSettings.OperationalMode == OperationalMode.OPAPI || ConfigSettings.getConfigStringAsBoolean("TesterGUI.HideBogusFaults", defaultValue: true);
        private readonly bool HideUnknownFaults = ConfigSettings.OperationalMode == OperationalMode.ISTA || ConfigSettings.OperationalMode == OperationalMode.OPAPI || ConfigSettings.getConfigStringAsBoolean("TesterGUI.HideUnknownFaults", defaultValue: false);
        private static readonly char[] VehicleOrderSeparationChars = new char[4]
        {
            '#',
            '*',
            '%',
            '&'
        };
        private const string UnknownEcuName = "UNKNOWN";
        protected readonly string Vin7Placeholder = "YYYYYYY";
        protected readonly string Vin17Placeholder = "YYYYYYYYYYYYYYYYY";
        public WarningManagement WarningManagement { get; }
        public Dealer Dealer { get; set; }

        protected string OutletNumber
        {
            get
            {
                if (Dealer.HasOutlet())
                {
                    return Dealer.DealerData?.OutletNumber;
                }

                Log.Error("Fasta2Service.OutletNumber", "No outlet available");
                return ConfigSettings.getConfigString("BMW.Rheingold.FASTA.FASTACfgBtrNr", "XX");
            }
        }

        protected FastaProtocoler()
        {
            WarningManagement = new WarningManagement(null);
        }

        protected FastaProtocoler(ICollection<HeaderTypeSessionInfoWarning> fastaWarningList)
        {
            WarningManagement = new WarningManagement(fastaWarningList);
        }

        public string GetDealerNumber(string outletNumber, BrandName? brandName)
        {
            string method = "FastaProtocoler.GetDealerNumber()";
            string text = "XXXXX";
            try
            {
                Contract contract = (brandName.HasValue ? Dealer.GetValidContract(outletNumber, EnumConverter.ConvertBrandNameToContractsBrandName(brandName.Value), null) : null);
                if (contract != null)
                {
                    if (!string.IsNullOrEmpty(contract.internationalDealerNumber))
                    {
                        Log.Info(method, "International Dealer Number is {0}", contract.internationalDealerNumber);
                        text = FormatConverterBase.FillWithZeros(contract.internationalDealerNumber.TrimStart('0'), 5, new NugetLogger());
                    }
                    else if (!string.IsNullOrEmpty(contract.nationalDealerNumber))
                    {
                        Log.Info(method, "National Dealer Number is {0}", contract.nationalDealerNumber);
                        text = FormatConverterBase.FillWithZeros(contract.nationalDealerNumber.TrimStart('0'), 5, new NugetLogger());
                    }
                }
                else
                {
                    Log.Warning(method, "Contract was null for brand name: {0} outlet: {1}", brandName, outletNumber);
                }
            }
            catch (Exception exception)
            {
                Log.ErrorException(method, exception);
            }

            if ("XXXXX".Equals(text))
            {
                return ConfigSettings.getConfigString("BMW.Rheingold.FASTA.FASTACfgHdlNr", "XXXXX");
            }

            return text;
        }

        protected string WrapInCData(string text)
        {
            return $"<![CDATA[{text}]]>";
        }

        protected string ContentOrNull(string content)
        {
            return ContentOrDefault(content, null);
        }

        protected string ContentOrDefault(string content, string alternative = "n/a")
        {
            if (!string.IsNullOrEmpty(content))
            {
                return content;
            }

            return alternative;
        }

        protected string ConvertEcuDiagnosisAddressToHex(long diagnosisAddress)
        {
            return string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", diagnosisAddress);
        }

        protected string ConvertEcuDiagnosisAddressToHex(int diagnosisAddress)
        {
            return string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", diagnosisAddress);
        }

        protected void Fill(IEcu fromEcu, EcuIdentShortType toEcu)
        {
            if (fromEcu != null && toEcu != null)
            {
                toEcu.SetDfVariantOrDefault(string.IsNullOrEmpty(fromEcu.ECU_SGBD) ? fromEcu.VARIANTE : fromEcu.ECU_SGBD);
                toEcu.SetVariantOrDefault(fromEcu.ProgrammingVariantName);
                toEcu.DiagnosticAddress = ConvertEcuDiagnosisAddressToHex(fromEcu.ID_SG_ADR);
                if (!string.IsNullOrEmpty(fromEcu.EcuFullName))
                {
                    toEcu.EcuFullName.AddIfNotContains(new EcuIdentShortTypeEcuFullName { Value = fromEcu.EcuFullName });
                }
            }
            else
            {
                Log.Info("FastaProtocoler.Fill()", "Ecu parameter are null.");
            }
        }

        protected void Fill(IEcu fromEcu, EcuIdentForActionType toEcu)
        {
            if (fromEcu != null && toEcu != null)
            {
                toEcu.SetDfVariantOrDefault(string.IsNullOrEmpty(fromEcu.ECU_SGBD) ? fromEcu.VARIANTE : fromEcu.ECU_SGBD);
                toEcu.SetVariantOrDefault(fromEcu.ProgrammingVariantName);
                toEcu.DiagnosticAddress = ConvertEcuDiagnosisAddressToHex(fromEcu.ID_SG_ADR);
            }
            else
            {
                Log.Info("FastaProtocoler.Fill()", "Ecu parameter are null.");
            }
        }

        protected string RetrieveEcuName(KindOfVehicleTestType type, ECU ecu)
        {
            string text = "UNKNOWN";
            if (type == KindOfVehicleTestType.einzel)
            {
                text = (string.IsNullOrEmpty(ecu.ECU_GROBNAME) ? ecu.ECU_GRUPPE : ecu.ECU_GROBNAME);
            }
            else if (!string.IsNullOrEmpty(ecu.TITLE_ECUTREE))
            {
                text = ecu.TITLE_ECUTREE;
            }
            else if (string.IsNullOrEmpty(ecu.TITLE_ECUTREE) && !string.IsNullOrEmpty(ecu.ECU_SGBD))
            {
                if (ecu.ECU_SGBD.Length <= 3)
                {
                    text = ecu.ECU_SGBD;
                }
                else if ("CAN_".Equals(ecu.ECU_SGBD.Substring(0, 4), StringComparison.OrdinalIgnoreCase))
                {
                    text = "CANSYS";
                }
                else
                {
                    text = ((!"MOST".Equals(ecu.ECU_SGBD.Substring(0, 4), StringComparison.OrdinalIgnoreCase)) ? ecu.ECU_SGBD : "MOST");
                }
            }

            if (string.IsNullOrEmpty(text) || string.CompareOrdinal(text, "UNKNOWN") == 0)
            {
                Log.Warning("FastaProtocoler.RetrieveEcuName()", "No ECU name could be derived; falling back to '{0}'. VehicleTestType: '{1}'; ID_SG_ADR: '0x{2:X2}'; ECU_GROBNAME: '{3}'; ECU_GRUPPE: '{4}'; ECU_SGBD: '{5}'; VARIANTE: '{6}'; TITLE_ECUTREE: '{7}'; IDENT_SUCCESSFULLY: '{8}'.", text, type, ecu.ID_SG_ADR, ecu.ECU_GROBNAME, ecu.ECU_GRUPPE, ecu.ECU_SGBD, ecu.VARIANTE, ecu.TITLE_ECUTREE, ecu.IDENT_SUCCESSFULLY);
            }

            return text;
        }

        protected int ConvertDistance(decimal distance, GwszUnitType unit)
        {
            int result;
            try
            {
                result = Convert.ToInt32(distance);
                if (unit == GwszUnitType.miles)
                {
                    result = Convert.ToInt32(UnitConverter.ConvertUnit(LengthUnit.Mile, LengthUnit.Kilometer, (double)distance));
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("FastaProtocoler.ConvertDistance()", exception);
                Log.Warning("FastaProtocoler.ConvertDistance()", "The distance value: {0} is not valid. The value '0' will be returned instead.", distance.ToString(CultureInfo.InvariantCulture));
                result = 0;
            }

            return result;
        }

        protected string ShowAsHex(string numberToConvert)
        {
            if (!string.IsNullOrEmpty(numberToConvert))
            {
                if (!numberToConvert.StartsWith("0x", ignoreCase: false, CultureInfo.InvariantCulture))
                {
                    return string.Format(CultureInfo.InvariantCulture, "0x{0}", numberToConvert.ToUpper());
                }

                return numberToConvert;
            }

            return "0x0";
        }

        protected T EnumerationConverter<T>(Enum source)
        {
            return source.ToString().ParseEnum<T>();
        }

        protected CurrentContextTypeVehicleBnGeneration ConvertBn(BNType boardNetType)
        {
            switch (boardNetType)
            {
                case BNType.BEV2010:
                    return CurrentContextTypeVehicleBnGeneration.BN2020_BN2000;
                case BNType.BN2000:
                case BNType.BN2000_MOTORBIKE:
                    return CurrentContextTypeVehicleBnGeneration.BN2000;
                case BNType.BN2020:
                case BNType.BN2020_MOTORBIKE:
                    return CurrentContextTypeVehicleBnGeneration.BN2020;
                case BNType.IBUS:
                case BNType.BNK01X_MOTORBIKE:
                    return CurrentContextTypeVehicleBnGeneration.PREBN2000;
                default:
                    return CurrentContextTypeVehicleBnGeneration.UNKNOWN;
            }
        }

        protected CurrentContextTypeVehicleBnGeneration MapBoardNetType(CurrentContextTypeVehicleBnGeneration sourceBoardNet, typeDiagProtocoll diagProtocoll)
        {
            if (sourceBoardNet == CurrentContextTypeVehicleBnGeneration.BN2020_BN2000)
            {
                switch (diagProtocoll)
                {
                    case typeDiagProtocoll.KWP:
                    case typeDiagProtocoll.DS2:
                        return CurrentContextTypeVehicleBnGeneration.BN2000;
                    case typeDiagProtocoll.UDS:
                        return CurrentContextTypeVehicleBnGeneration.BN2020;
                    default:
                        return CurrentContextTypeVehicleBnGeneration.UNKNOWN;
                }
            }

            return sourceBoardNet;
        }

        protected List<SgbmType> AddSgbmIds(IEnumerable<string> sgbmIds)
        {
            List<SgbmType> list = new List<SgbmType>();
            SgbmIdParser sgbmIdParser = new SgbmIdParser();
            foreach (string sgbmId in sgbmIds)
            {
                if (sgbmIdParser.ParseDec(sgbmId))
                {
                    int num = 0;
                    if (Enum.TryParse<SgbmClassId>(sgbmIdParser.ProcessClass, ignoreCase: true, out var result))
                    {
                        num = (int)result;
                    }

                    string number = string.Format(CultureInfo.InvariantCulture, "{0:X8}", sgbmIdParser.Id);
                    string version = string.Format(CultureInfo.InvariantCulture, "{0:D3}.{1:D3}.{2:D3}", sgbmIdParser.MainVersion, sgbmIdParser.SubVersion, sgbmIdParser.PatchVersion);
                    list.Add(new SgbmType { ClassId = string.Format(CultureInfo.InvariantCulture, "0x{0:X2}", num), Class = sgbmIdParser.ProcessClass, Number = number, Version = version });
                }
                else
                {
                    Log.Warning("FastaProtocoler.AddSgbmIds()", "'{0}' is not a valid SGBMID.", sgbmId);
                }
            }

            return list;
        }

        protected void FillVfcData(VfcType fastaVfc, XEP_PERCEIVEDSYMPTOMSEX perceivedSymptom)
        {
            FillVfcData(fastaVfc, perceivedSymptom.VfcNr, perceivedSymptom.VfcType);
            if ("FA".Equals(perceivedSymptom.VfcType) && perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX != null && ("FO_F".Equals(perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcType) || "FO_K".Equals(perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcType)))
            {
                FillVfcData(fastaVfc, perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcNr, perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcType);
            }
            else if ("FL_F".Equals(perceivedSymptom.VfcType) && perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX != null && "FA".Equals(perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcType))
            {
                FillVfcData(fastaVfc, perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcNr, perceivedSymptom.ParentNodeAsXEP_PERCEIVEDSYMPTOMSEX.VfcType);
            }
        }

        private void FillVfcData(VfcType fastaVfc, string vfcCode, string vfcType)
        {
            switch (vfcType)
            {
                case "FO_F":
                case "FO_K":
                    fastaVfc.VfcLocation.VfcLocationType = vfcType;
                    fastaVfc.VfcLocation.VfcLocationCode = ContentOrDefault(vfcCode);
                    break;
                case "FA":
                    fastaVfc.VfcObservation.VfcObservationType = vfcType;
                    fastaVfc.VfcObservation.VfcObservationCode = ContentOrDefault(vfcCode);
                    break;
                case "FL_F":
                    fastaVfc.VfcPositionVehicle.VfcPositionType = vfcType;
                    fastaVfc.VfcPositionVehicle.VfcPositionCode = ContentOrDefault(vfcCode);
                    break;
                case "FL_B":
                {
                    VfcTypeVfcPositionComponent vfcTypeVfcPositionComponent = new VfcTypeVfcPositionComponent();
                    vfcTypeVfcPositionComponent.VfcPositionType = vfcType;
                    vfcTypeVfcPositionComponent.VfcPositionCode = ContentOrDefault(vfcCode);
                    fastaVfc.VfcPositionComponentList.Add(vfcTypeVfcPositionComponent);
                    break;
                }

                case "FB":
                {
                    VfcTypeVfcBackground vfcTypeVfcBackground = new VfcTypeVfcBackground();
                    vfcTypeVfcBackground.VfcBackgroundType = vfcType;
                    vfcTypeVfcBackground.VfcBackgroundCode = ContentOrDefault(vfcCode);
                    fastaVfc.VfcBackgroundList.Add(vfcTypeVfcBackground);
                    break;
                }

                default:
                    Log.Warning("FastaProtocoler.FillVfcData()", "For vfc-type '{0}' doesn't exist a FASTA tag.", vfcType);
                    break;
            }
        }

        protected bool IsVisible(IDtc dtc)
        {
            bool result = false;
            bool? relevance = dtc.Relevance;
            if (relevance.HasValue)
            {
                if (relevance == true)
                {
                    result = true;
                }
                else if (!HideBogusFaults)
                {
                    result = true;
                }
            }
            else if (!HideUnknownFaults)
            {
                result = true;
            }

            return result;
        }

        protected ActionresultType ActionResultMapper(ActionResult istaResult)
        {
            ActionresultType actionresultType = ActionresultType.UNKNOWN;
            switch (istaResult)
            {
                case ActionResult.None:
                    return ActionresultType.UNKNOWN;
                case ActionResult.Success:
                    return ActionresultType.SUCCESS;
                case ActionResult.Canceled:
                    return ActionresultType.Canceled;
                case ActionResult.Skipped:
                    return ActionresultType.SKIPPED;
                case ActionResult.Warning:
                    return ActionresultType.WARNING;
                case ActionResult.Unknown:
                    return ActionresultType.UNKNOWN;
                case ActionResult.Failure:
                    return ActionresultType.FAILURE;
                case ActionResult.NotExecutable:
                    return ActionresultType.NotExecutable;
                case ActionResult.ToDo:
                    return ActionresultType.TODO;
                case ActionResult.Performed:
                    return ActionresultType.Performed;
                case ActionResult.Suspected:
                    return ActionresultType.Suspected;
                default:
                    throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Actionresult '{0}' not supported.", istaResult));
            }
        }

        protected ActionResult ActionResultMapper(ActionresultType fastaResult)
        {
            ActionResult actionResult = ActionResult.Unknown;
            switch (fastaResult)
            {
                case ActionresultType.SUCCESS:
                    return ActionResult.Success;
                case ActionresultType.Canceled:
                    return ActionResult.Canceled;
                case ActionresultType.SKIPPED:
                    return ActionResult.Skipped;
                case ActionresultType.WARNING:
                    return ActionResult.Warning;
                case ActionresultType.UNKNOWN:
                    return ActionResult.Unknown;
                case ActionresultType.FAILURE:
                    return ActionResult.Failure;
                case ActionresultType.NotExecutable:
                    return ActionResult.NotExecutable;
                case ActionresultType.TODO:
                    return ActionResult.ToDo;
                case ActionresultType.Performed:
                    return ActionResult.Performed;
                case ActionresultType.Suspected:
                    return ActionResult.Suspected;
                default:
                    throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Actionresult '{0}' not supported.", fastaResult));
            }
        }

        protected bool IsVehicleOrderValid(string vehicleOrder)
        {
            if (string.IsNullOrEmpty(vehicleOrder))
            {
                return false;
            }

            return !(
                from x in vehicleOrder.ToCharArray()
                where !VehicleOrderSeparationChars.Contains(x)select x).All((char y) => y == '\0');
        }

        protected void Clone(PropertyInfo[] source, PropertyInfo[] target, object sourceObj, object targetObj)
        {
            foreach (PropertyInfo propInfoSource in source)
            {
                Type type = propInfoSource.PropertyType.GetInterface("IEnumerable");
                if (sourceObj != null)
                {
                    if (propInfoSource.PropertyType.IsValueType || propInfoSource.PropertyType == typeof(string))
                    {
                        object value = propInfoSource.GetValue(sourceObj);
                        target.Single((PropertyInfo x) => x.Name == propInfoSource.Name).SetValue(targetObj, value);
                    }
                    else if (type != null)
                    {
                        object value2 = propInfoSource.GetValue(sourceObj);
                        target.Single((PropertyInfo x) => x.Name == propInfoSource.Name).SetValue(targetObj, value2);
                    }
                    else
                    {
                        PropertyInfo propertyInfo = target.Single((PropertyInfo x) => x.Name == propInfoSource.Name);
                        Clone(propInfoSource.PropertyType.GetProperties(BindingFlags.Instance | BindingFlags.Public), propertyInfo.PropertyType.GetProperties(BindingFlags.Instance | BindingFlags.Public), propInfoSource.GetValue(sourceObj), propertyInfo.GetValue(targetObj));
                    }
                }
                else if (targetObj == null)
                {
                    Log.Warning("FastaProtocoler.Clone()", "Target object is null");
                }
                else
                {
                    Type type2 = targetObj.GetType();
                    Log.Warning("FastaProtocoler.Clone()", "Field of type {0} not implemented in the source object", type2.Name);
                }
            }
        }
    }
}