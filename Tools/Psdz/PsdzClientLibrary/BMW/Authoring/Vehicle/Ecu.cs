using BMW.Authoring.Vehicle.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.ComponentModel;
using BMW.Authoring.Helper;

namespace BMW.Authoring.Vehicle
{
    public class Ecu : IEcu, IHideObjectMembers
    {
        private readonly string ecuGroup;

        private readonly string sgVariant;

        private readonly string pveName;

        private readonly string textTitle;

        private readonly string ecuTreeName;

        private readonly long address;

        private readonly long lieferantennummer;

        private readonly DateTime herstelldatum;

        private readonly ECU rheingoldEcu;

        private readonly string seriennummer;

        private readonly Svk svk;

        private readonly ILcSwitchList lcSwitches;

        public string Gruppe => ecuGroup;

        public string Variante => sgVariant;

        public string PVEName => pveName;

        public ITextContent Titel => new TextContent(textTitle, toStringAsPlainText: true);

        public string Kurzname => ecuTreeName;

        public long Adresse => address;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public ECU RheingoldEcu => rheingoldEcu;

        public long Lieferantennummer => lieferantennummer;

        public DateTime Herstelldatum => herstelldatum;

        public string Seriennummer => seriennummer;

        public ISvk Svk => svk;

        public ILcSwitchList LcSwitchList => lcSwitches;

        public EcuGeneration Generation => ConvertEnumGenerationTypeToEcuGeneration(rheingoldEcu.Generation);

        private EcuGeneration ConvertEnumGenerationTypeToEcuGeneration(GenerationType type)
        {
            switch (type)
            {
                case GenerationType.Classic:
                    return EcuGeneration.Classic;
                case GenerationType.Next:
                    return EcuGeneration.Next;
                case GenerationType.Unknown:
                    return EcuGeneration.Unknown;
                default:
                    return EcuGeneration.Unknown;
            }
        }

        public Ecu(ECU ecu)
        {
            ecuGroup = ecu.ECU_GRUPPE;
            sgVariant = ecu.VARIANTE;
            pveName = ecu.ProgrammingVariantName;
            textTitle = ecu.XepEcuClique?.Title;
            ecuTreeName = ecu.TITLE_ECUTREE;
            address = ecu.ID_SG_ADR;
            if (ecu.ID_LIEF_NR.HasValue)
            {
                lieferantennummer = Convert.ToInt64(ecu.ID_LIEF_NR);
            }
            herstelldatum = Utils.CreateDateTimeWithFallback(ecu.ID_DATUM_JAHR, ecu.ID_DATUM_MONAT, ecu.ID_DATUM_TAG);
            seriennummer = ecu.SERIENNUMMER;
            if (ecu.SVK != null && ecu.SVK.XWE_SGBMID.Count > 0)
            {
                svk = new Svk(ecu.SVK);
            }
            lcSwitches = new BMW.Authoring.Vehicle.LcSwitchList(ecu.LCSwitchList);
            rheingoldEcu = ecu;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
