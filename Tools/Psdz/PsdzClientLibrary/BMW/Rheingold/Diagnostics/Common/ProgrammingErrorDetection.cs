using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.EcuTree.Bordnet;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;

#pragma warning disable CS0618
namespace BMW.Rheingold.Diagnostics.Common
{
    public static class ProgrammingErrorDetection
    {
        private const string PrefixOfIPB = "IPB_";
        private static readonly ImmutableList<string> DefinedListOfEcus = ImmutableList.Create<string>("BCP-01-BCP", "BDC-03-GATEWAY", "BDC-CT02-GATEWAY", "BDC-LR01-GATEWAY", "FEM-LR01-GATEWAY", "ZGW-01-ZGW", "ZGW-02-ZGW");
        public static IEnumerable<int> GetZgwEcusToProgram(IVehicle vehicle, ISvt svt = null, bool specialCaseOfGatewayIssue = false)
        {
            string method = Log.CurrentMethod();
            Log.Info(method, "called. {0} is {1}; {2} is {3}; {4} is {5}.", "vehicle", (vehicle != null) ? "NOT null" : "null", "svt", (svt != null) ? "NOT null" : "null", "specialCaseOfGatewayIssue", specialCaseOfGatewayIssue.ToString());
            IEnumerable<IEcu> enumerable = vehicle?.ECU;
            if (enumerable == null)
            {
                return Enumerable.Empty<int>();
            }

            List<int> result = new List<int>();
            IDiagnosticsBusinessData service = ServiceLocator.Current.GetService<IDiagnosticsBusinessData>();
            HashSet<int> zgwDiagAddressesToCheck = new HashSet<int>(service.GetGatewayEcuAdresses(vehicle));
            if (zgwDiagAddressesToCheck != null && zgwDiagAddressesToCheck.Any())
            {
                Log.Info(method, "Following diag-addresses are determined as gateway ecus using the database: {0}", string.Join(",", zgwDiagAddressesToCheck));
                IEnumerable<int> source = Enumerable.Empty<int>();
                if (enumerable.Any())
                {
                    Log.Info(method, "Checking using the ecus list");
                    IEnumerable<int> enumerable2;
                    if (!enumerable.Where((IEcu ecu) => zgwDiagAddressesToCheck.Contains((int)ecu.ID_SG_ADR)).Any((IEcu ecu) => HasEcuProgrammingError(ecu, svt)))
                    {
                        enumerable2 = Enumerable.Empty<int>();
                    }
                    else
                    {
                        IEnumerable<int> enumerable3 = zgwDiagAddressesToCheck;
                        enumerable2 = enumerable3;
                    }

                    source = enumerable2;
                    Log.Info(method, "Check of ecus list returned {0} ecus", source.Count());
                }

                if (svt != null && !source.Any())
                {
                    Log.Info(method, "Checking using the psdz svt");
                    List<long> ipbSwfkIdsOnDelivery = new List<long>
                    {
                        Convert.ToInt64("0000CED0", 16),
                        Convert.ToInt64("0000CFBC", 16)
                    };
                    source = svt.Ecus?.Where((IEcuObj a) =>
                    {
                        if (a?.EcuIdentifier != null && zgwDiagAddressesToCheck.Contains(a.EcuIdentifier.DiagAddrAsInt))
                        {
                            if (a.StandardSvk?.ProgDepChecked != 2)
                            {
                                if (a.StandardSvk?.SgbmIds != null)
                                {
                                    if (!a.StandardSvk.SgbmIds.Any((ISgbmId b) => b?.ProcessClass == "UNKN"))
                                    {
                                        string baseVariant = a.BaseVariant;
                                        if (baseVariant != null && baseVariant.StartsWith("IPB_"))
                                        {
                                            return a.StandardSvk.SgbmIds.Any((ISgbmId b) => b?.ProcessClass == "SWFK" && ipbSwfkIdsOnDelivery.Contains(b.Id));
                                        }

                                        return false;
                                    }

                                    return true;
                                }

                                return false;
                            }

                            return true;
                        }

                        return false;
                    }).Select((IEcuObj s) => s.EcuIdentifier.DiagAddrAsInt);
                    Log.Info(method, "Check of psdz svt returned {0} ecus", source.Count());
                }

                if (source.Any() | specialCaseOfGatewayIssue)
                {
                    result.AddRange(zgwDiagAddressesToCheck);
                    Log.Info(method, "A programming error was detecte on following ECUs: {0}", string.Join(", ", result));
                }
            }

            if (VehicleLogistics.CasNeedsZgmRepair(vehicle as Vehicle) && enumerable.Any((IEcu ecu) => ecu.ID_SG_ADR == 64 && HasEcuProgrammingError(ecu, svt)))
            {
                result.AddIfNotContains(64);
                Log.Info(Log.CurrentMethod(), "0x40 was added to the list of the ecus with programming error");
            }

            IEnumerable<IEcuObj> enumerable4 = svt?.Ecus?.Where((IEcuObj a) => zgwDiagAddressesToCheck.Contains(a.EcuIdentifier.DiagAddrAsInt) && (a.StandardSvk?.ProgDepChecked == 2 || (a.StandardSvk?.SgbmIds != null && a.StandardSvk.SgbmIds.Any((ISgbmId b) => b.ProcessClass == "UNKN"))));
            if (enumerable4 != null && enumerable4.Any() && !result.Any())
            {
                enumerable4.Select((IEcuObj s) => s.EcuIdentifier.DiagAddrAsInt).ForEach((int d) =>
                {
                    result.AddIfNotContains(d);
                });
            }

            if (vehicle.BrandName != BrandName.BMWMOTORRAD && !result.Any() && HasInvalidCAFD(zgwDiagAddressesToCheck, svt, checkOnlyZgw: true))
            {
                result.AddRangeIfNotContains(zgwDiagAddressesToCheck);
                Log.Info(Log.CurrentMethod(), "Invalid CAFDs detected.");
            }

            Log.Info(Log.CurrentMethod(), "Final result: A programming error was detected on following ECUs: {0}", string.Join(", ", result));
            return result;
        }

        private static bool HasInvalidCAFD(ICollection<int> diagAddressesToCheck, ISvt svt, bool checkOnlyZgw)
        {
            if (svt?.Ecus == null || !diagAddressesToCheck.Any())
            {
                return false;
            }

            IEnumerable<IEcuObj> source = new List<IEcuObj>();
            try
            {
                if (checkOnlyZgw)
                {
                    source = svt.Ecus.Where((IEcuObj a) => diagAddressesToCheck.Contains(a.EcuIdentifier.DiagAddrAsInt) && a.StandardSvk?.SgbmIds != null && a.StandardSvk.SgbmIds.Any((ISgbmId b) => b.ProcessClass == "CAFD" && b.MainVersion == 255 && b.SubVersion == 255 && b.PatchVersion == 255));
                }
                else if (shouldCheckForMissingCafds(svt))
                {
                    source = svt.Ecus.Where((IEcuObj a) => diagAddressesToCheck.Contains(a.EcuIdentifier.DiagAddrAsInt) && a.StandardSvk?.SgbmIds != null && a.StandardSvk.SgbmIds.Any((ISgbmId b) => b.ProcessClass == "CAFD" && b.Id.ToString("X").Equals("FFFFFFFF", StringComparison.InvariantCultureIgnoreCase) && b.MainVersion == 255 && b.SubVersion == 255 && b.PatchVersion == 255));
                }
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
            }

            return source.Any();
        }

        private static bool shouldCheckForMissingCafds(ISvt svt)
        {
            if (svt?.Ecus == null)
            {
                return false;
            }

            return !svt.Ecus.Any((IEcuObj e) => DefinedListOfEcus.Contains(e.BnTnName));
        }

        public static bool HasEcuProgrammingError(IEcu ecu, ISvt svt = null)
        {
            bool flag = !ecu.IDENT_SUCCESSFULLY && !ecu.FS_SUCCESSFULLY && ecu.SVK_SUCCESSFULLY;
            bool result = false;
            if (ecu == null)
            {
                return result;
            }

            if (flag)
            {
                return true;
            }

            if (ecu.DiagProtocoll == typeDiagProtocoll.UDS)
            {
                IEnumerable<int> enumerable = ecu.SVK?.XWE_PROZESSKLASSE_WERT;
                result = enumerable != null && enumerable.Any((int prozessklasseWert) => prozessklasseWert == 0 || prozessklasseWert == 255);
            }
            else
            {
                result = ecu.FLASH_STATE != -1 && ecu.FLASH_STATE != 0 && ecu.FLASH_STATE != 1 && (ecu.FLASH_STATE <= 127 || ecu.FLASH_STATE >= 256);
            }

            if ((svt == null) | result)
            {
                return result;
            }

            result = svt.Ecus.Where((IEcuObj x) => x.EcuIdentifier.DiagAddrAsInt == ecu.ID_SG_ADR).Any((IEcuObj x) => x.StandardSvk.ProgDepChecked == 2);
            if (!result)
            {
                int item = Convert.ToInt32(ecu.ID_SG_ADR);
                result = HasInvalidCAFD(new HashSet<int> { item }, svt, checkOnlyZgw: false);
            }

            return result;
        }
    }
}