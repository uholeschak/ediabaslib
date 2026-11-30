using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;
using System.ComponentModel;

namespace BMW.Authoring.Vehicle
{
    public class DtcVirtuell : IDtcVirtuell, IHideObjectMembers
    {
        [PreserveSource(Hint = "IDatabaseProvider changed", Placeholder = true)]
        private PsdzDatabase databaseProvider;

        private readonly BMW.Authoring.Vehicle.Vehicle authoringVehicle;

        private readonly BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle rheingoldVehicle;

        private readonly ECU rheingoldEcu;

        private readonly DTC rheingoldDtc;

        private XEP_VIRTUALFAULTLABELS faultLabel;

        private string titel = "";

        private readonly string codeAsString;

        private readonly bool relevanz;

        private string deFaultLabel = "";

        private FehlerklasseWert fehlerklasse;

        private FehlergruppeWert fehlergruppe;

        public ITextContent Titel
        {
            get
            {
                if (faultLabel == null)
                {
                    GetVirtuelFaultTitel(rheingoldDtc.Id ?? (-1m));
                }
                return new TextContent(titel, toStringAsPlainText: true);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        internal string DeFaultLabel
        {
            get
            {
                if (faultLabel == null)
                {
                    GetVirtuelFaultTitel(rheingoldDtc.Id ?? (-1m));
                }
                return deFaultLabel;
            }
        }

        public string CodeAsString => codeAsString;

        public bool Relevanz => relevanz;

        public WarnlampenStatus WarnlampenStatus { get; private set; }

        public FehlerklasseWert Fehlerklasse => fehlerklasse;

        public FehlergruppeWert Fehlergruppe => fehlergruppe;

        public IEcu Ecu { get; private set; }

        [PreserveSource(Hint = "IDatabaseProvider changed", SignatureModified = true)]
        public DtcVirtuell(PsdzDatabase dbProvider, BMW.Authoring.Vehicle.Vehicle v, BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle, ECU ecu, DTC dtc)
        {
            databaseProvider = dbProvider;
            authoringVehicle = v;
            rheingoldVehicle = vehicle;
            rheingoldEcu = ecu;
            rheingoldDtc = dtc;
            if (rheingoldDtc != null)
            {
                codeAsString = rheingoldDtc.FortAsHexString;
                relevanz = rheingoldDtc.Relevance == true;
                if (rheingoldEcu != null && rheingoldEcu.ECU_GRUPPE != null)
                {
                    Ecu = authoringVehicle.EcuList.Ecu_GetByGruppe(rheingoldEcu.ECU_GRUPPE);
                }
                else
                {
                    Ecu = null;
                }
                FillFehlerklasseFehlergruppe(dtc.FaultClass, dtc.FaultGroup);
                WarnlampenStatus = (WarnlampenStatus)rheingoldDtc.StateWarningLight;
            }
        }

        public void _Write_WarnlampenStatus(WarnlampenStatus newValue)
        {
            WarnlampenStatus = newValue;
            rheingoldVehicle.GetDTC(rheingoldDtc.Id.Value).StateWarningLight = (int)newValue;
        }

        private void GetVirtuelFaultTitel(decimal code)
        {
            faultLabel = databaseProvider.GetXepVirtualFaultLabelsByVirtualFaultCodeId(code);
            titel = faultLabel?.Title;
            deFaultLabel = faultLabel?.TITLE_DEDE;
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
