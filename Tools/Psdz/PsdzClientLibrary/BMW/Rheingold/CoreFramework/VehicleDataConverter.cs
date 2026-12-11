using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.DatabaseProvider.EcuClique;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using PsdzClient;

namespace BMW.Rheingold.CoreFramework;

public class VehicleDataConverter
{
    [PreserveSource(Hint = "IDatabaseProvider replaced", Placeholder = true)]
    private readonly PsdzDatabase databaseProvider;

    [PreserveSource(Hint = "IDatabaseProvider replaced", SignatureModified = true)]
    public VehicleDataConverter(PsdzDatabase databaseProvider)
    {
        this.databaseProvider = databaseProvider;
    }

    public XEP_ECUVARIANTS FindEcuVariantFromBntn(string bntn, int? diagAddrAsInt, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
    {
        XEP_ECUVARIANTS xEP_ECUVARIANTS = null;
        if (!string.IsNullOrEmpty(bntn))
        {
            ICollection<XEP_ECUVARIANTS> collection = FindEcuVariantsFormBntn(bntn, vehicle, ffmResolver);
            int count = collection.Count;
            if (count == 0)
            {
                Log.Warning("VehicleDataConverter.FindEcuVariantFromBntn", "No ECU variant found for \"{0}\"", bntn);
            }
            else if (count > 1)
            {
                Log.Warning("VehicleDataConverter.FindEcuVariantFromBntn", "More than one ECU variants found {0} for \"{1}\"", collection.Select((XEP_ECUVARIANTS x) => x.Name).ToStringItems(), bntn);
                xEP_ECUVARIANTS = collection.FirstOrDefault((XEP_ECUVARIANTS x) => vehicle.ECU != null && vehicle.ECU.Any((ECU i) => string.Compare(x.Name, i.ECU_SGBD, StringComparison.InvariantCultureIgnoreCase) == 0));
                if (xEP_ECUVARIANTS != null)
                {
                    Log.Info("VehicleDataConverter.FindEcuVariantFromBntn", "Ecu variant is set to {0}", xEP_ECUVARIANTS.Name);
                }
                else if (diagAddrAsInt.HasValue)
                {
                    ECU eCU = vehicle.ECU?.FirstOrDefault((ECU v) => v.ID_SG_ADR == diagAddrAsInt);
                    if (eCU != null && !string.IsNullOrEmpty(eCU.ECU_SGBD))
                    {
                        //[-] xEP_ECUVARIANTS = databaseProvider.GetEcuVariantByName(eCU.ECU_SGBD);
                        //[+] xEP_ECUVARIANTS = XepConverter.Convert(databaseProvider.GetEcuVariantByName(eCU.ECU_SGBD));
                        xEP_ECUVARIANTS = XepConverter.Convert(databaseProvider.GetEcuVariantByName(eCU.ECU_SGBD));
                        if (xEP_ECUVARIANTS != null)
                        {
                            Log.Info("VehicleDataConverter.GetEcuVariantByName", "Ecu variant is set to {0}", xEP_ECUVARIANTS.Name);
                        }
                        else
                        {
                            Log.Warning("VehicleDataConverter.GetEcuVariantByName", "No ECU variant found for \"{0}\" and no diag address \"{1}\"", bntn, diagAddrAsInt);
                        }
                    }
                    else
                    {
                        Log.Warning("VehicleDataConverter.GetEcuVariantByName", "Using the first Variant from the BNTN: {0} with DiagnoseAdresse: {1}, Variant: {2}", bntn, diagAddrAsInt, collection.First());
                        xEP_ECUVARIANTS = collection.First();
                    }
                }
                else
                {
                    Log.Warning("VehicleDataConverter.FindEcuVariantsFormBntn", "No ECU variant found for \"{0}\" and no diag address found", bntn);
                }
            }
            else
            {
                xEP_ECUVARIANTS = collection.First();
            }
        }
        return xEP_ECUVARIANTS;
    }

    public XEP_ECUGROUPS FindEcuGroup(XEP_ECUVARIANTS xepEcuVariant, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
    {
        if (xepEcuVariant == null || !xepEcuVariant.EcuGroupId.HasValue)
        {
            return null;
        }
        XEP_ECUGROUPS xEP_ECUGROUPS = null;
        decimal value = xepEcuVariant.EcuGroupId.Value;
        //[-] xEP_ECUGROUPS = databaseProvider.GetEcuGroupById(value);
        //[+] xEP_ECUGROUPS = XepConverter.Convert(databaseProvider.GetEcuGroupById(value.ToString(CultureInfo.InvariantCulture)));
        xEP_ECUGROUPS = XepConverter.Convert(databaseProvider.GetEcuGroupById(value.ToString(CultureInfo.InvariantCulture)));
        if (xEP_ECUGROUPS == null)
        {
            Log.Warning("VehicleDataConverter.FindEcuGroup()", "No XEP_ECUGROUPS found for ECU variant \"{0}/{1}\". Returning null.", xepEcuVariant.Name, xepEcuVariant.Id);
        }
        return xEP_ECUGROUPS;
    }

    public XEP_ECUCLIQUES FindEcuClique(XEP_ECUVARIANTS xepEcuVariant)
    {
        XEP_ECUCLIQUES xEP_ECUCLIQUES = null;
        if (xepEcuVariant != null)
        {
            //[-] XEP_REFECUCLIQUES refEcuCliqueById = databaseProvider.GetRefEcuCliqueById(xepEcuVariant.Id);
            //[+] XEP_REFECUCLIQUES refEcuCliqueById = XepConverter.Convert(databaseProvider.GetRefEcuCliqueById(xepEcuVariant.Id.ToString(CultureInfo.InvariantCulture)));
            XEP_REFECUCLIQUES refEcuCliqueById = XepConverter.Convert(databaseProvider.GetRefEcuCliqueById(xepEcuVariant.Id.ToString(CultureInfo.InvariantCulture)));
            if (refEcuCliqueById == null)
            {
                Log.Warning("VehicleDataConverter.FindEcuClique()", "No XEP_REFECUCLIQUES found for ECU variant \"{0}/{1}\". Returning null.", xepEcuVariant.Name, xepEcuVariant.Id);
            }
            else
            {
                //[-] xEP_ECUCLIQUES = databaseProvider.GetEcuClique(refEcuCliqueById.ECUCLIQUEID);
                //[+] xEP_ECUCLIQUES = XepConverter.Convert(databaseProvider.GetEcuClique(refEcuCliqueById.ECUCLIQUEID.ToString(CultureInfo.InvariantCulture)));
                xEP_ECUCLIQUES = XepConverter.Convert(databaseProvider.GetEcuClique(refEcuCliqueById.ECUCLIQUEID.ToString(CultureInfo.InvariantCulture)));
                if (xEP_ECUCLIQUES == null)
                {
                    Log.Warning("VehicleDataConverter.FindEcuClique()", "No XEP_ECUCLIQUES found for ECU variant \"{0}/{1}\". Returning null.", xepEcuVariant.Name, xepEcuVariant.Id);
                }
            }
        }
        return xEP_ECUCLIQUES;
    }

    public XEP_ECUREPS FindEcuRep(XEP_ECUCLIQUES xepEcuClique)
    {
        XEP_ECUREPS xEP_ECUREPS = null;
        if (xepEcuClique != null && xepEcuClique.ECUREPID.HasValue)
        {
            //[-] xEP_ECUREPS = databaseProvider.GetEcuRepsById(xepEcuClique.ECUREPID.Value);
            //[+] xEP_ECUREPS = XepConverter.Convert(databaseProvider.GetEcuRepsById(xepEcuClique.ECUREPID.Value.ToString(CultureInfo.InvariantCulture)));
            xEP_ECUREPS = XepConverter.Convert(databaseProvider.GetEcuRepsById(xepEcuClique.ECUREPID.Value.ToString(CultureInfo.InvariantCulture)));
            if (xEP_ECUREPS == null)
            {
                Log.Warning("VehicleDataConverter.FindEcuRep", "No ECU rep found by ECU clique {0} {1}", xepEcuClique.ID, xepEcuClique.CLIQUENKURZBEZEICHNUNG);
            }
        }
        else
        {
            Log.Warning("VehicleDataConverter.FindEcuRep", "Could not find ECU reps because the given ECU clique is null or does not have valid ECU rep id.");
        }
        return xEP_ECUREPS;
    }

    public ICollection<XEP_ECUVARIANTS> FindEcuVariantsByGroupName(string groupName, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
    {
        ICollection<XEP_ECUVARIANTS> collection = new Collection<XEP_ECUVARIANTS>();
        if (!string.IsNullOrEmpty(groupName))
        {
            string[] array = groupName.Split('|');
            foreach (string groupName2 in array)
            {
                //[-] XEP_ECUGROUPS ecuGroupByName = databaseProvider.GetEcuGroupByName(groupName2);
                //[+] XEP_ECUGROUPS ecuGroupByName = XepConverter.Convert(databaseProvider.GetEcuGroupByName(groupName2));
                XEP_ECUGROUPS ecuGroupByName = XepConverter.Convert(databaseProvider.GetEcuGroupByName(groupName2));
                if (ecuGroupByName != null)
                {
                    ICollection<XEP_ECUVARIANTS> ecuVariantsByEcuGroupId = databaseProvider.GetEcuVariantsByEcuGroupId(ecuGroupByName.Id, vehicle, ffmResolver);
                    collection.AddRange(ecuVariantsByEcuGroupId);
                }
            }
        }
        return collection;
    }

    public void FillEcuNames(ECU ecu, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
    {
        ICollection<XEP_ECUVARIANTS> collection = new Collection<XEP_ECUVARIANTS>();
        if (!string.IsNullOrEmpty(ecu.ECU_SGBD))
        {
            //[-] XEP_ECUVARIANTS ecuVariantByName = databaseProvider.GetEcuVariantByName(ecu.ECU_SGBD);
            //[+] XEP_ECUVARIANTS ecuVariantByName = XepConverter.Convert(databaseProvider.GetEcuVariantByName(ecu.ECU_SGBD));
            XEP_ECUVARIANTS ecuVariantByName = XepConverter.Convert(databaseProvider.GetEcuVariantByName(ecu.ECU_SGBD));
            if (ecuVariantByName != null)
            {
                collection.Add(ecuVariantByName);
            }
        }
        if (!collection.Any())
        {
            collection.AddRange(FindEcuVariantsByGroupName(ecu.ECU_GRUPPE, vehicle, ffmResolver));
        }
        if (!collection.Any())
        {
            collection.AddRange(FindEcuVariantsFormBntn(ecu.ProgrammingVariantName, vehicle, ffmResolver));
        }
        FillEcuNamesByEcuVariants(ecu, collection);
    }

    public void FillEcuNamesByEcuVariants(ECU ecu, ICollection<XEP_ECUVARIANTS> xepEcuVar)
    {
        List<XEP_ECUCLIQUES> list = new List<XEP_ECUCLIQUES>();
        ISet<string> set = new HashSet<string>();
        ISet<string> set2 = new HashSet<string>();
        foreach (XEP_ECUVARIANTS item in xepEcuVar)
        {
            //[-] XEP_ECUCLIQUES ecuCliquesByEcuVariantsId = databaseProvider.GetEcuCliquesByEcuVariantsId(item.Id);
            //[+] XEP_ECUCLIQUES ecuCliquesByEcuVariantsId = databaseProvider.GetEcuCliquesByEcuVariantsId(item.Id);
            XEP_ECUCLIQUES ecuCliquesByEcuVariantsId = databaseProvider.GetEcuCliquesByEcuVariantsId(item.Id);
            if (ecuCliquesByEcuVariantsId == null)
            {
                continue;
            }
            list.Add(ecuCliquesByEcuVariantsId);
            set.Add(ecuCliquesByEcuVariantsId.Title);
            if (ecuCliquesByEcuVariantsId.ECUREPID.HasValue)
            {
                //[-] XEP_ECUREPS ecuRepsById = databaseProvider.GetEcuRepsById(ecuCliquesByEcuVariantsId.ECUREPID.Value);
                //[+] XEP_ECUREPS ecuRepsById = XepConverter.Convert(databaseProvider.GetEcuRepsById(ecuCliquesByEcuVariantsId.ECUREPID.Value.ToString(CultureInfo.InvariantCulture)));
                XEP_ECUREPS ecuRepsById = XepConverter.Convert(databaseProvider.GetEcuRepsById(ecuCliquesByEcuVariantsId.ECUREPID.Value.ToString(CultureInfo.InvariantCulture)));
                if (ecuRepsById != null)
                {
                    set2.Add(ecuRepsById.SteuergeraeteKuerzel);
                }
            }
        }
        if (xepEcuVar.Count == 1 && ecu.XepEcuVariant == null)
        {
            ecu.XepEcuVariant = xepEcuVar.First();
            if (ecu.XepEcuVariant.Name != null && string.IsNullOrEmpty(ecu.VARIANTE))
            {
                ecu.VARIANTE = ecu.XepEcuVariant.Name.ToUpperInvariant();
                ecu.ECU_SGBD = ecu.VARIANTE;
            }
        }
        if (ecu.XepEcuClique == null || ecu.XepEcuClique is InvalidEcuClique)
        {
            if (list.Count == 1 || set.Count == 1)
            {
                ecu.XepEcuClique = list.First();
                ecu.ECUTitle = ((list.First() != null) ? list.First().Title : string.Empty);
            }
            else
            {
                ecu.XepEcuClique = new InvalidEcuClique();
            }
        }
        ecu.FillEcuTitleTree(set2);
    }

    public string GetEngineDescription(object[] value)
    {
        if (value == null || value.Length != 3)
        {
            Log.Warning("VehicleDataConverter.GetEngineDescription", "no valid data structure found. Check your XAML.");
            return null;
        }
        return EngineString(new object[15]
        {
            null,
            null,
            null,
            null,
            null,
            value[0],
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            value[1],
            null
        });
    }

    public string GetVehicleShortDescription(object[] value)
    {
        int[] array = new int[10] { 1, 2, 3, 4, 5, 6, 7, 9, 10, 11 };
        int[] array2 = new int[7] { 1, 2, 4, 7, 8, 10, 11 };
        _ = new int[7] { 2, 3, 5, 6, 7, 8, 9 };
        if (value == null || value.Length != 15)
        {
            Log.Warning("VehicleDataConverter.GetVehicleShortDescription()", "no valid data structure found. Check your xaml");
            return null;
        }
        int[] array3 = ((value[0] == null || !value[0].ToString().Equals("M", StringComparison.Ordinal)) ? array : array2);
        StringBuilder stringBuilder = new StringBuilder();
        bool flag = false;
        int[] array4 = array3;
        foreach (int num in array4)
        {
            if (IndustrialCustomerManager.Instance.IsIndustrialCustomerBrand("TOYOTA") && num == 1 && value[2] != null && value[2].ToString().Equals("J29"))
            {
                stringBuilder.Append("TOYOTA/");
                continue;
            }
            string text = value[num] as string;
            if (!string.IsNullOrEmpty(text))
            {
                flag = true;
            }
            if (text == null && num != 5)
            {
                stringBuilder.Append(" - ");
            }
            else
            {
                try
                {
                    switch (num)
                    {
                        case 5:
                            {
                                if (!string.IsNullOrEmpty(text))
                                {
                                    flag = true;
                                }
                                string value2 = EngineString(value);
                                stringBuilder.Append(value2);
                                goto end_IL_0104;
                            }
                        case 11:
                            text = (string.IsNullOrEmpty(text) ? string.Empty : text.PadLeft(2, '0'));
                            break;
                    }
                    if (databaseProvider != null)
                    {
                        string name = text;
                        ICollection<XEP_CHARACTERISTICS> characteristicsByName = databaseProvider.GetCharacteristicsByName(name);
                        stringBuilder.Append((characteristicsByName.FirstOrDefault() != null) ? characteristicsByName.FirstOrDefault().Title : text);
                    }
                    else
                    {
                        stringBuilder.Append(text);
                    }
                    end_IL_0104:;
                }
                catch (Exception exception)
                {
                    Log.WarningException("VehicleDataConverter.GetVehicleShortDescription()", exception);
                    stringBuilder.Append(text);
                }
            }
            stringBuilder.Append("/");
        }
        if (flag)
        {
            stringBuilder.Length--;
            return stringBuilder.ToString();
        }
        return null;
    }

    private ICollection<XEP_ECUVARIANTS> FindEcuVariantsFormBntn(string bntn, Vehicle vehicle, IFFMDynamicResolver ffmResolver)
    {
        ICollection<XEP_ECUVARIANTS> collection = new Collection<XEP_ECUVARIANTS>();
        if (!string.IsNullOrEmpty(bntn))
        {
            //[-] foreach (XEP_ECUPROGRAMMINGVARIANT item in databaseProvider.GetEcuProgrammingVariantByName(bntn, vehicle, ffmResolver))
            //[+] foreach (XEP_ECUPROGRAMMINGVARIANT item in XepConverter.Convert(databaseProvider.GetEcuProgrammingVariantByName(bntn, vehicle, ffmResolver)))
            foreach (XEP_ECUPROGRAMMINGVARIANT item in XepConverter.Convert(databaseProvider.GetEcuProgrammingVariantByName(bntn, vehicle, ffmResolver)))
            {
                //[-] XEP_ECUVARIANTS ecuVariantById = databaseProvider.GetEcuVariantById(item.EcuVariantId);
                //[+] XEP_ECUVARIANTS ecuVariantById = XepConverter.Convert(databaseProvider.GetEcuVariantById(item.EcuVariantId.ToString(CultureInfo.InvariantCulture)));
                XEP_ECUVARIANTS ecuVariantById = XepConverter.Convert(databaseProvider.GetEcuVariantById(item.EcuVariantId.ToString(CultureInfo.InvariantCulture)));
                if (ecuVariantById != null)
                {
                    //[-] if (databaseProvider.EvaluateXepRulesById(ecuVariantById.Id, vehicle, ffmResolver))
                    //[+] if (databaseProvider.EvaluateXepRulesById(ecuVariantById.Id.ToString(CultureInfo.InvariantCulture), vehicle, ffmResolver))
                    if (databaseProvider.EvaluateXepRulesById(ecuVariantById.Id.ToString(CultureInfo.InvariantCulture), vehicle, ffmResolver))
                    {
                        collection.Add(ecuVariantById);
                        continue;
                    }
                    Log.Warning("VehicleDataConverter.FindEcuVariantsFromBnTn", "Ecu variant with id {0} is invalid.", item.EcuVariantId);
                }
            }
        }
        return collection;
    }

    private string EngineString(object[] value)
    {
        StringBuilder stringBuilder = new StringBuilder();
        string text = ((value[5] == null) ? string.Empty : value[5].ToString());
        string text2 = string.Empty;
        if (value[13] != null && value[13] != DependencyProperty.UnsetValue && !string.IsNullOrWhiteSpace(value[13].ToString()))
        {
            text2 = value[13].ToString();
        }
        if (!string.IsNullOrEmpty(text))
        {
            XEP_CHARACTERISTICS xEP_CHARACTERISTICS = databaseProvider.GetCharacteristicsByName(text).FirstOrDefault();
            stringBuilder.Append((xEP_CHARACTERISTICS != null) ? xEP_CHARACTERISTICS.Title : text);
        }
        if (!string.IsNullOrEmpty(text2))
        {
            XEP_CHARACTERISTICS xEP_CHARACTERISTICS2 = databaseProvider.GetCharacteristicsByName(text2).FirstOrDefault();
            stringBuilder.Append(",").Append((xEP_CHARACTERISTICS2 != null) ? xEP_CHARACTERISTICS2.Title : text2);
        }
        if (string.IsNullOrEmpty(stringBuilder.ToString()))
        {
            return " - ";
        }
        return stringBuilder.ToString().TrimStart(' ', ',');
    }
}
