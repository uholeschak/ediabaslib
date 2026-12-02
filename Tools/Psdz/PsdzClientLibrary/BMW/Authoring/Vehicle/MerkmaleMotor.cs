using System;

namespace BMW.Authoring.Vehicle
{
    public class MerkmaleMotor : IMerkmaleMotor, IHideObjectMembers
    {
        public string Einbaulage { get; private set; }

        public string Hubraum { get; private set; }

        public string Kraftstoffart { get; private set; }

        public string KraftstoffartEinbaulage { get; private set; }

        public string Leistungsklasse { get; private set; }

        public string Nr3stellig { get; private set; }

        public string Nr8stellig { get; private set; }

        public string Überarbeitung { get; private set; }

        public MerkmaleMotor(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            Nr3stellig = (string.IsNullOrEmpty(vehicle.Motor) ? string.Empty : vehicle.Motor);
            Nr8stellig = (string.IsNullOrEmpty(vehicle.MOTBezeichnung) ? string.Empty : vehicle.MOTBezeichnung);
            Einbaulage = (string.IsNullOrEmpty(vehicle.MOTEinbaulage) ? string.Empty : vehicle.MOTEinbaulage);
            Hubraum = (string.IsNullOrEmpty(vehicle.Hubraum) ? string.Empty : vehicle.Hubraum);
            Kraftstoffart = (string.IsNullOrEmpty(vehicle.MOTKraftstoffart) ? string.Empty : vehicle.MOTKraftstoffart);
            KraftstoffartEinbaulage = (string.IsNullOrEmpty(vehicle.Kraftstoffart) ? string.Empty : vehicle.Kraftstoffart);
            Leistungsklasse = (string.IsNullOrEmpty(vehicle.Leistungsklasse) ? string.Empty : vehicle.Leistungsklasse);
            Überarbeitung = (string.IsNullOrEmpty(vehicle.Ueberarbeitung) ? string.Empty : vehicle.Ueberarbeitung);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
