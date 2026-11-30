using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class DtcSammel : IDtcSammel, IHideObjectMembers
    {
        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle rheingoldVehicle;

        private readonly DTC rheingoldDtc;

        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider;

        private string titel;

        private FehlerklasseWert fehlerklasse;

        private FehlergruppeWert fehlergruppe;

        public ITextContent Titel
        {
            get
            {
                if (string.IsNullOrEmpty(titel))
                {
                    titel = GetSammelFaultTitel(CodeAsString, rheingoldVehicle)?.Title;
                }
                return new TextContent(titel, toStringAsPlainText: true);
            }
        }

        public string CodeAsString { get; private set; }

        public bool Relevanz { get; private set; }

        public WarnlampenStatus WarnlampenStatus { get; private set; }

        public FehlerklasseWert Fehlerklasse => fehlerklasse;

        public FehlergruppeWert Fehlergruppe => fehlergruppe;

        public List<IDtc> ListOfDtc { get; private set; }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public DtcSammel(PsdzDatabase dbProvider, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, ECU ecu, DTC dtc, List<IDtc> relatedDtcs)
        {
            databaseProvider = dbProvider;
            rheingoldVehicle = vehicle;
            rheingoldDtc = dtc;
            if (rheingoldDtc != null)
            {
                CodeAsString = rheingoldDtc.FortAsHexString;
                Relevanz = rheingoldDtc.Relevance == true;
                FillFehlerklasseFehlergruppe(dtc.FaultClass, dtc.FaultGroup);
                ListOfDtc = relatedDtcs;
                WarnlampenStatus = (WarnlampenStatus)rheingoldDtc.StateWarningLight;
            }
        }

        public void _Write_WarnlampenStatus(WarnlampenStatus newValue)
        {
            WarnlampenStatus = newValue;
            rheingoldVehicle.GetDTC(rheingoldDtc.Id.Value).StateWarningLight = (int)newValue;
        }

        private XEP_COMBIFAULTLABELS GetSammelFaultTitel(string code, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            return databaseProvider.GetXepCombiFaultLabelByCode(code, vehicle, null);
        }

        private void FillFehlerklasseFehlergruppe(int faultClass, int faultGroup)
        {
            fehlerklasse = VehicleUtilities.GetFehlerklasseWert(faultClass);
            fehlergruppe = VehicleUtilities.GetFehlergruppeWert(faultGroup);
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
