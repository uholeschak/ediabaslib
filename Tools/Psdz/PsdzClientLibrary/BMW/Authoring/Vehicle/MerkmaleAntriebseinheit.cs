using System;

namespace BMW.Authoring.Vehicle
{
    public class MerkmaleAntriebseinheit : IMerkmaleAntriebseinheit, IHideObjectMembers
    {
        public string Nr8stellig { get; private set; }

        public string Nr3stellig { get; private set; }

        public string Leistungsklasse { get; private set; }

        public string Überarbeitung { get; private set; }

        public MerkmaleAntriebseinheit(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            Nr3stellig = (string.IsNullOrEmpty(vehicle.AEKurzbezeichnung) ? string.Empty : vehicle.AEKurzbezeichnung);
            Nr8stellig = (string.IsNullOrEmpty(vehicle.AEBezeichnung) ? string.Empty : vehicle.AEBezeichnung);
            Leistungsklasse = (string.IsNullOrEmpty(vehicle.AELeistungsklasse) ? string.Empty : vehicle.AELeistungsklasse);
            Überarbeitung = (string.IsNullOrEmpty(vehicle.AEUeberarbeitung) ? string.Empty : vehicle.AEUeberarbeitung);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
