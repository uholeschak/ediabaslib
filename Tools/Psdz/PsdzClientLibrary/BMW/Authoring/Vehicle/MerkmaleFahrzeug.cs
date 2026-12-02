using System;

namespace BMW.Authoring.Vehicle
{
    public class MerkmaleFahrzeug : IMerkmaleFahrzeug, IHideObjectMembers
    {
        public string Antrieb { get; private set; }

        public string Basisausführung { get; private set; }

        public string Baureihe { get; private set; }

        public string Baureihenverbund { get; private set; }

        public string EBezeichnung { get; private set; }

        public string ELebenszyklus { get; private set; }

        public string ElektrischeReichweite { get; private set; }

        public string Getriebe { get; private set; }

        public string Grundtyp { get; private set; }

        public string Hybridkennzeichen { get; private set; }

        public string Karosserie { get; private set; }

        public string Länderausführung { get; private set; }

        public string Lebenszyklus { get; private set; }

        public string Leittyp { get; private set; }

        public string Lenkung { get; private set; }

        public string Marke { get; private set; }

        public string Montageland { get; private set; }

        public string Produktart { get; private set; }

        public string Produktlinie { get; private set; }

        public string Sicherheitsfahrzeug { get; private set; }

        public string Türen { get; private set; }

        public string Typschlüssel { get; private set; }

        public string Verkaufsbezeichnung { get; private set; }

        public string Sportausfuehrung { get; private set; }

        public MerkmaleFahrzeug(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            Antrieb = (string.IsNullOrEmpty(vehicle.Antrieb) ? string.Empty : vehicle.Antrieb);
            Basisausführung = (string.IsNullOrEmpty(vehicle.BaseVersion) ? string.Empty : vehicle.BaseVersion);
            Baureihe = (string.IsNullOrEmpty(vehicle.Baureihe) ? string.Empty : vehicle.Baureihe);
            Baureihenverbund = (string.IsNullOrEmpty(vehicle.Baureihenverbund) ? string.Empty : vehicle.Baureihenverbund);
            EBezeichnung = (string.IsNullOrEmpty(vehicle.Ereihe) ? string.Empty : vehicle.Ereihe);
            ELebenszyklus = (string.IsNullOrEmpty(vehicle.ESeriesLifeCycle) ? string.Empty : vehicle.ESeriesLifeCycle);
            ElektrischeReichweite = (string.IsNullOrEmpty(vehicle.ElektrischeReichweite) ? string.Empty : vehicle.ElektrischeReichweite);
            Getriebe = (string.IsNullOrEmpty(vehicle.Getriebe) ? string.Empty : vehicle.Getriebe);
            Grundtyp = (string.IsNullOrEmpty(vehicle.TypeKeyBasic) ? string.Empty : vehicle.TypeKeyBasic);
            Hybridkennzeichen = (string.IsNullOrEmpty(vehicle.Hybridkennzeichen) ? string.Empty : vehicle.Hybridkennzeichen);
            Karosserie = (string.IsNullOrEmpty(vehicle.Karosserie) ? string.Empty : vehicle.Karosserie);
            Länderausführung = (string.IsNullOrEmpty(vehicle.Land) ? string.Empty : vehicle.Land);
            Lebenszyklus = (string.IsNullOrEmpty(vehicle.LifeCycle) ? string.Empty : vehicle.LifeCycle);
            Leittyp = (string.IsNullOrEmpty(vehicle.BasicType) ? string.Empty : vehicle.BasicType);
            Lenkung = (string.IsNullOrEmpty(vehicle.Lenkung) ? string.Empty : vehicle.Lenkung);
            Marke = (string.IsNullOrEmpty(vehicle.Marke) ? string.Empty : vehicle.Marke);
            Montageland = (string.IsNullOrEmpty(vehicle.CountryOfAssembly) ? string.Empty : vehicle.CountryOfAssembly);
            Produktart = (string.IsNullOrEmpty(vehicle.Prodart) ? string.Empty : vehicle.Prodart);
            Produktlinie = (string.IsNullOrEmpty(vehicle.Produktlinie) ? string.Empty : vehicle.Produktlinie);
            Sicherheitsfahrzeug = (string.IsNullOrEmpty(vehicle.Sicherheitsrelevant) ? string.Empty : vehicle.Sicherheitsrelevant);
            Türen = (string.IsNullOrEmpty(vehicle.Tueren) ? string.Empty : vehicle.Tueren);
            Typschlüssel = (string.IsNullOrEmpty(vehicle.Typ) ? string.Empty : vehicle.Typ);
            Verkaufsbezeichnung = (string.IsNullOrEmpty(vehicle.VerkaufsBezeichnung) ? string.Empty : vehicle.VerkaufsBezeichnung);
            Sportausfuehrung = (string.IsNullOrEmpty(vehicle.Sportausfuehrung) ? string.Empty : vehicle.Sportausfuehrung);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
