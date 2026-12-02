using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;

namespace BMW.Authoring.Vehicle
{
    public class MerkmaleHeat : IMerkmaleHeat, IHideObjectMembers
    {
        public string Nr8stellig { get; private set; }

        public string Nr3stellig { get; private set; }

        public string FortlaufendeNummer { get; private set; }

        public string Kraftstoffart { get; private set; }

        public string Lebenszyklus { get; private set; }

        public string Leistungsklasse { get; private set; }

        public string Platzhalter1 { get; private set; }

        public string Platzhalter2 { get; private set; }

        public MerkmaleHeat(HeatMotor heatMotor)
        {
            Nr8stellig = (string.IsNullOrEmpty(heatMotor.HeatMOTBezeichnung) ? string.Empty : heatMotor.HeatMOTBezeichnung);
            Nr3stellig = (string.IsNullOrEmpty(heatMotor.HeatMOTBaureihe) ? string.Empty : heatMotor.HeatMOTBaureihe);
            FortlaufendeNummer = (string.IsNullOrEmpty(heatMotor.HeatMOTFortlaufendeNum) ? string.Empty : heatMotor.HeatMOTFortlaufendeNum);
            Kraftstoffart = (string.IsNullOrEmpty(heatMotor.HeatMOTKraftstoffart) ? string.Empty : heatMotor.HeatMOTKraftstoffart);
            Lebenszyklus = (string.IsNullOrEmpty(heatMotor.HeatMOTLebenszyklus) ? string.Empty : heatMotor.HeatMOTLebenszyklus);
            Leistungsklasse = (string.IsNullOrEmpty(heatMotor.HeatMOTLeistungsklasse) ? string.Empty : heatMotor.HeatMOTLeistungsklasse);
            Platzhalter1 = (string.IsNullOrEmpty(heatMotor.HeatMOTPlatzhalter1) ? string.Empty : heatMotor.HeatMOTPlatzhalter1);
            Platzhalter2 = (string.IsNullOrEmpty(heatMotor.HeatMOTPlatzhalter2) ? string.Empty : heatMotor.HeatMOTPlatzhalter2);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
