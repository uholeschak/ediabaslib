using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Authoring.Vehicle
{
    public class Details : IDetails, IHideObjectMembers
    {
        public class MerkmalHeat_Matching : IMerkmalHeat_Matching, IHideObjectMembers
        {
            private readonly List<IMerkmaleHeat> matchingHeats;

            private readonly bool result;

            [EditorBrowsable(EditorBrowsableState.Always)]
            public bool Result => result;

            public MerkmalHeat_Matching(List<IMerkmaleHeat> MatchingHeats)
            {
                matchingHeats = MatchingHeats;
                if (matchingHeats != null && matchingHeats.Count > 0)
                {
                    result = true;
                }
            }

            [EditorBrowsable(EditorBrowsableState.Always)]
            public IMerkmalHeat_Matching And(MerkmalHeat merkmal, string wert, params string[] wert_)
            {
                List<string> list = new List<string> { wert };
                list.AddRange(wert_);
                return And(merkmal, list.ToArray());
            }

            [EditorBrowsable(EditorBrowsableState.Always)]
            public IMerkmalHeat_Matching And(MerkmalHeat merkmal, string[] wert)
            {
                List<IMerkmaleHeat> list = new List<IMerkmaleHeat>();
                foreach (IMerkmaleHeat matchingHeat in matchingHeats)
                {
                    bool flag = false;
                    switch (merkmal)
                    {
                        case MerkmalHeat.FortlaufendeNummer:
                            if (wert.Contains(matchingHeat.FortlaufendeNummer))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Kraftstoffart:
                            if (wert.Contains(matchingHeat.Kraftstoffart))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Lebenszyklus:
                            if (wert.Contains(matchingHeat.Lebenszyklus))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Leistungsklasse:
                            if (wert.Contains(matchingHeat.Leistungsklasse))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Nr3stellig:
                            if (wert.Contains(matchingHeat.Nr3stellig))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Nr8stellig:
                            if (wert.Contains(matchingHeat.Nr8stellig))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Platzhalter1:
                            if (wert.Contains(matchingHeat.Platzhalter1))
                            {
                                flag = true;
                            }
                            break;
                        case MerkmalHeat.Platzhalter2:
                            if (wert.Contains(matchingHeat.Platzhalter2))
                            {
                                flag = true;
                            }
                            break;
                    }
                    if (flag)
                    {
                        list.Add(matchingHeat);
                    }
                }
                return new MerkmalHeat_Matching(list);
            }

            Type IHideObjectMembers.GetType()
            {
                return GetType();
            }
        }

        private readonly IFA fA;

        private readonly IIStufe iStufe;

        private readonly IFscList fscList;

        private readonly IFscRepList repfscList;

        private readonly IMerkmaleFahrzeug merkmaleFahrzeug;

        private readonly IMerkmaleAntriebseinheit merkmaleAntriebseinheit;

        private readonly IMerkmaleEMaschine merkmaleEMaschine;

        private readonly IMerkmaleMotor merkmaleMotor;

        private readonly List<IMerkmaleHeat> merkmaleHeats;

        public DateTime Baustand { get; private set; }

        public double Gwsz { get; private set; }

        public string HmiVersion { get; private set; }

        public DateTime Produktionsdatum { get; private set; }

        public string VIN7 { get; private set; }

        public string VIN17 { get; private set; }

        public string TestGroup { get; private set; } = "DEFAULT.ISTA";

        public string SoftwareId { get; private set; }

        public string F2Date { get; private set; }

        public IFA FA => fA;

        public IIStufe IStufe => iStufe;

        public IFscList FscList => fscList;

        public IFscRepList FscRepList => repfscList;

        public IMerkmaleFahrzeug Fahrzeug => merkmaleFahrzeug;

        public IMerkmaleAntriebseinheit Antriebseinheit => merkmaleAntriebseinheit;

        public IMerkmaleEMaschine EMaschine => merkmaleEMaschine;

        public IMerkmaleMotor Motor => merkmaleMotor;

        public List<IMerkmaleHeat> Heats => merkmaleHeats;

        public ITechCampaignList TechCampaignList { get; set; }

        public DateTime Systemzeit { get; private set; }

        public double SysTimeVehicle { get; private set; }

        public DateTime Erstzulassung { get; private set; }

        public string Typgenehmigungsnummer { get; private set; }

        public Details(BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, IProgrammingSessionData programmingSessionData)
        {
            fA = new BMW.Authoring.Vehicle.FA(vehicle);
            iStufe = new IStufe(vehicle);
            fscList = new FscList(v, programmingSessionData);
            repfscList = new FscRepList(v, programmingSessionData);
            merkmaleFahrzeug = new MerkmaleFahrzeug(vehicle);
            merkmaleAntriebseinheit = new MerkmaleAntriebseinheit(vehicle);
            merkmaleEMaschine = new MerkmaleEMaschine(vehicle);
            merkmaleMotor = new MerkmaleMotor(vehicle);
            merkmaleHeats = new List<IMerkmaleHeat>();
            foreach (HeatMotor heatMotor in vehicle.HeatMotors)
            {
                merkmaleHeats.Add(new MerkmaleHeat(heatMotor));
            }
            Baustand = ((!vehicle.C_DATETIME.HasValue) ? DateTime.MinValue : vehicle.C_DATETIME.Value);
            Gwsz = ((!vehicle.Gwsz.HasValue) ? (-1.0) : decimal.ToDouble(vehicle.Gwsz.Value));
            HmiVersion = vehicle.HmiVersion ?? string.Empty;
            VIN7 = (string.IsNullOrEmpty(vehicle.VIN7) ? string.Empty : vehicle.VIN7);
            VIN17 = (string.IsNullOrEmpty(vehicle.VIN17) ? string.Empty : vehicle.VIN17);
            Produktionsdatum = vehicle.ProductionDate;
            Erstzulassung = vehicle.FirstRegistration ?? DateTime.MinValue;
            Systemzeit = vehicle.VehicleLifeStartDate;
            SysTimeVehicle = vehicle.VehicleSystemTime;
            Typgenehmigungsnummer = vehicle.ECTypeApproval;
            TechCampaignList = new TechCampaignList(vehicle);
            F2Date = vehicle.F2Date;
            //[-] if (ServiceLocator.Current.TryGetService<INewVehicleIdent>(out var service))
            //[-] {
            //[-] string text = service.OrderDataDto?.TestGroup;
            //[-] if (!string.IsNullOrWhiteSpace(text))
            //[-] {
            //[-] TestGroup = text;
            //[-] }
            //[-] SoftwareId = ((!string.IsNullOrEmpty(service.OrderDataDto?.SoftwareId)) ? service.OrderDataDto.SoftwareId : "-");
            //[-] }
        }

        public bool MerkmalFahrzeug_IsValue(MerkmalFahrzeug merkmal, string wert, params string[] wert_)
        {
            List<string> list = new List<string> { wert };
            list.AddRange(wert_);
            return MerkmalFahrzeug_IsValue(merkmal, list.ToArray());
        }

        public bool MerkmalFahrzeug_IsValue(MerkmalFahrzeug merkmal, string[] wert)
        {
            if (merkmal <= MerkmalFahrzeug.Türen)
            {
                switch (merkmal)
                {
                    case MerkmalFahrzeug.Antrieb:
                        return wert.Contains(merkmaleFahrzeug.Antrieb);
                    case MerkmalFahrzeug.Baureihe:
                        return wert.Contains(merkmaleFahrzeug.Baureihe);
                    case MerkmalFahrzeug.EBezeichnung:
                        return wert.Contains(merkmaleFahrzeug.EBezeichnung);
                    case MerkmalFahrzeug.Getriebe:
                        return wert.Contains(merkmaleFahrzeug.Getriebe);
                    case MerkmalFahrzeug.Grundtyp:
                        return wert.Contains(merkmaleFahrzeug.Grundtyp);
                    case MerkmalFahrzeug.Lenkung:
                        return wert.Contains(merkmaleFahrzeug.Lenkung);
                    case MerkmalFahrzeug.Produktart:
                        return wert.Contains(merkmaleFahrzeug.Produktart);
                    case MerkmalFahrzeug.Türen:
                        return wert.Contains(merkmaleFahrzeug.Türen);
                    case MerkmalFahrzeug.Typschlüssel:
                        return wert.Contains(merkmaleFahrzeug.Typschlüssel);
                    case MerkmalFahrzeug.Verkaufsbezeichnung:
                        return wert.Contains(merkmaleFahrzeug.Verkaufsbezeichnung);
                }
            }
            else if (merkmal <= MerkmalFahrzeug.Produktlinie)
            {
                switch (merkmal)
                {
                    case MerkmalFahrzeug.Karosserie:
                        return wert.Contains(merkmaleFahrzeug.Karosserie);
                    case MerkmalFahrzeug.Länderausführung:
                        return wert.Contains(merkmaleFahrzeug.Länderausführung);
                    case MerkmalFahrzeug.Marke:
                        return wert.Contains(merkmaleFahrzeug.Marke);
                    case MerkmalFahrzeug.Produktlinie:
                        return wert.Contains(merkmaleFahrzeug.Produktlinie);
                    case MerkmalFahrzeug.Sicherheitsfahrzeug:
                        return wert.Contains(merkmaleFahrzeug.Sicherheitsfahrzeug);
                }
            }
            else if (merkmal <= MerkmalFahrzeug.Sportausfuehrung)
            {
                switch (merkmal)
                {
                    case MerkmalFahrzeug.Hybridkennzeichen:
                        return wert.Contains(merkmaleFahrzeug.Hybridkennzeichen);
                    case MerkmalFahrzeug.Sportausfuehrung:
                        return wert.Contains(merkmaleFahrzeug.Sportausfuehrung);
                }
            }
            else
            {
                MerkmalFahrzeug num = merkmal - 99999999850L;
                if ((ulong)num <= 8uL)
                {
                    switch (num)
                    {
                        case (MerkmalFahrzeug)0L:
                            return wert.Contains(merkmaleFahrzeug.Basisausführung);
                        case (MerkmalFahrzeug)8L:
                            return wert.Contains(merkmaleFahrzeug.ELebenszyklus);
                        case (MerkmalFahrzeug)4L:
                            return wert.Contains(merkmaleFahrzeug.ElektrischeReichweite);
                        case (MerkmalFahrzeug)6L:
                            return wert.Contains(merkmaleFahrzeug.Lebenszyklus);
                        case (MerkmalFahrzeug)1L:
                            return wert.Contains(merkmaleFahrzeug.Montageland);
                        case (MerkmalFahrzeug)2L:
                        case (MerkmalFahrzeug)3L:
                        case (MerkmalFahrzeug)5L:
                        case (MerkmalFahrzeug)7L:
                            goto IL_034d;
                    }
                }
                switch (merkmal)
                {
                    case MerkmalFahrzeug.Baureihenverbund:
                        return wert.Contains(merkmaleFahrzeug.Baureihenverbund);
                    case MerkmalFahrzeug.Leittyp:
                        return wert.Contains(merkmaleFahrzeug.Leittyp);
                }
            }
            goto IL_034d;
            IL_034d:
            return false;
        }

        public bool MerkmalAntriebseinheit_IsValue(MerkmalAntriebseinheit merkmal, string wert, params string[] wert_)
        {
            List<string> list = new List<string> { wert };
            list.AddRange(wert_);
            return MerkmalAntriebseinheit_IsValue(merkmal, list.ToArray());
        }

        public bool MerkmalAntriebseinheit_IsValue(MerkmalAntriebseinheit merkmal, string[] wert)
        {
            switch (merkmal)
            {
                case MerkmalAntriebseinheit.Nr8stellig:
                    return wert.Contains(merkmaleAntriebseinheit.Nr8stellig);
                case MerkmalAntriebseinheit.Nr3stellig:
                    return wert.Contains(merkmaleAntriebseinheit.Nr3stellig);
                case MerkmalAntriebseinheit.Leistungsklasse:
                    return wert.Contains(merkmaleAntriebseinheit.Leistungsklasse);
                case MerkmalAntriebseinheit.Überarbeitung:
                    return wert.Contains(merkmaleAntriebseinheit.Überarbeitung);
                default:
                    return false;
            }
        }

        public bool MerkmalEMaschine_IsValue(MerkmalEMaschine merkmal, string wert, params string[] wert_)
        {
            List<string> list = new List<string> { wert };
            list.AddRange(wert_);
            return MerkmalEMaschine_IsValue(merkmal, list.ToArray());
        }

        public bool MerkmalEMaschine_IsValue(MerkmalEMaschine merkmal, string[] wert)
        {
            MerkmalEMaschine num = merkmal - 20000143363271L;
            if ((ulong)num <= 7uL)
            {
                switch (num)
                {
                    case (MerkmalEMaschine)5L:
                        return wert.Contains(merkmaleEMaschine.Nr8stellig);
                    case (MerkmalEMaschine)0L:
                        return wert.Contains(merkmaleEMaschine.Nr3stellig);
                    case (MerkmalEMaschine)2L:
                        return wert.Contains(merkmaleEMaschine.Drehmoment);
                    case (MerkmalEMaschine)7L:
                        return wert.Contains(merkmaleEMaschine.Einbaulage);
                    case (MerkmalEMaschine)6L:
                        return wert.Contains(merkmaleEMaschine.Kraftstoffart);
                    case (MerkmalEMaschine)3L:
                        return wert.Contains(merkmaleEMaschine.Leistungsklasse);
                    case (MerkmalEMaschine)1L:
                        return wert.Contains(merkmaleEMaschine.Motorarbeitsverfahren);
                    case (MerkmalEMaschine)4L:
                        return wert.Contains(merkmaleEMaschine.Überarbeitung);
                }
            }
            return false;
        }

        public bool MerkmalMotor_IsValue(MerkmalMotor merkmal, string wert, params string[] wert_)
        {
            List<string> list = new List<string> { wert };
            list.AddRange(wert_);
            return MerkmalMotor_IsValue(merkmal, list.ToArray());
        }

        public bool MerkmalMotor_IsValue(MerkmalMotor merkmal, string[] wert)
        {
            switch (merkmal)
            {
                case MerkmalMotor.Nr8stellig:
                    return wert.Contains(merkmaleMotor.Nr8stellig);
                case MerkmalMotor.Nr3stellig:
                    return wert.Contains(merkmaleMotor.Nr3stellig);
                case MerkmalMotor.Einbaulage:
                    return wert.Contains(merkmaleMotor.Einbaulage);
                case MerkmalMotor.Hubraum:
                    return wert.Contains(merkmaleMotor.Hubraum);
                case MerkmalMotor.Kraftstoffart:
                    return wert.Contains(merkmaleMotor.Kraftstoffart);
                case MerkmalMotor.KraftstoffartEinbaulage:
                    return wert.Contains(merkmaleMotor.KraftstoffartEinbaulage);
                case MerkmalMotor.Leistungsklasse:
                    return wert.Contains(merkmaleMotor.Leistungsklasse);
                case MerkmalMotor.Überarbeitung:
                    return wert.Contains(merkmaleMotor.Überarbeitung);
                default:
                    return false;
            }
        }

        public IMerkmalHeat_Matching MerkmalHeat_IsValue(MerkmalHeat merkmal, string wert, params string[] wert_)
        {
            List<string> list = new List<string> { wert };
            list.AddRange(wert_);
            return MerkmalHeat_IsValue(merkmal, list.ToArray());
        }

        public IMerkmalHeat_Matching MerkmalHeat_IsValue(MerkmalHeat merkmal, string[] wert)
        {
            return new MerkmalHeat_Matching(Heats).And(merkmal, wert);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
