using System;

namespace BMW.Authoring.Vehicle
{
    public class MerkmaleEMaschine : IMerkmaleEMaschine, IHideObjectMembers
    {
        public string Drehmoment { get; private set; }

        public string Einbaulage { get; private set; }

        public string Kraftstoffart { get; private set; }

        public string Leistungsklasse { get; private set; }

        public string Motorarbeitsverfahren { get; private set; }

        public string Nr3stellig { get; private set; }

        public string Nr8stellig { get; private set; }

        public string Überarbeitung { get; private set; }

        public MerkmaleEMaschine(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            Nr3stellig = (string.IsNullOrEmpty(vehicle.EMotor.EMOTBaureihe) ? string.Empty : vehicle.EMotor.EMOTBaureihe);
            Nr8stellig = (string.IsNullOrEmpty(vehicle.EMotor.EMOTBezeichnung) ? string.Empty : vehicle.EMotor.EMOTBezeichnung);
            Drehmoment = (string.IsNullOrEmpty(vehicle.EMotor.EMOTDrehmoment) ? string.Empty : vehicle.EMotor.EMOTDrehmoment);
            Einbaulage = (string.IsNullOrEmpty(vehicle.EMotor.EMOTEinbaulage) ? string.Empty : vehicle.EMotor.EMOTEinbaulage);
            Kraftstoffart = (string.IsNullOrEmpty(vehicle.EMotor.EMOTKraftstoffart) ? string.Empty : vehicle.EMotor.EMOTKraftstoffart);
            Leistungsklasse = (string.IsNullOrEmpty(vehicle.EMotor.EMOTLeistungsklasse) ? string.Empty : vehicle.EMotor.EMOTLeistungsklasse);
            Motorarbeitsverfahren = (string.IsNullOrEmpty(vehicle.EMotor.EMOTArbeitsverfahren) ? string.Empty : vehicle.EMotor.EMOTArbeitsverfahren);
            Überarbeitung = (string.IsNullOrEmpty(vehicle.EMotor.EMOTUeberarbeitung) ? string.Empty : vehicle.EMotor.EMOTUeberarbeitung);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
