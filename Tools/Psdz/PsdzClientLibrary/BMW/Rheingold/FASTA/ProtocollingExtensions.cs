using System.Collections.Generic;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Localization;
using BMW.Rheingold.FASTA.Scheme2;
using System.Collections.ObjectModel;

namespace BMW.Rheingold.FASTA
{
    public static class ProtocollingExtensions
    {
        private const string DefaultEcuVariant = "-";

        private static readonly Dictionary<string, string> _serviceOrientedDesignations = new Dictionary<string, string>
    {
        { "0x400010", "#SodnDriversExteriorDoorHandleElectronics" },
        { "0x400020", "#SodnFrontLeftRemoteControlReceiver" },
        { "0x400021", "#SodnFrontRightRemoteControlReceiver" },
        { "0x400022", "#SodnRearLeftRemoteControlReceiver" },
        { "0x400023", "#SodnRemoteControlReceiverRearRight" },
        { "0x400024", "#SodnRemoteControlReceiverFrontCenter" },
        { "0x400026", "#SodnRemoteControlReceiverRearCenter" },
        { "0x630090", "#SodnCentralCisplay" },
        { "0x6300A0", "#SodnBwm3dHeadUpDisplay" },
        { "0x6300B0", "#SodnProjectorDriverDisplay" },
        { "0x6300B1", "#SodnProjectorPassengerDisplay" },
        { "0x6300B2", "#SodnProjectorDisplayCenter" },
        { "0x3D0050", "#SodnHighVoltageChargingConnection" },
        { "0x3D0051", "#SodnHighVoltageChargingConnection2" },
        { "0x0F5080", "#SodnButtonsMultifunctionSteeringWheelLeft" },
        { "0x5F0081", "#SodnButtonsMultifunctionSteeringWheelRight" },
        { "0x070001", "#SodnDcDcConverter" },
        { "0x760060", "#SodnAirSuplySystem" },
        { "0x9800D0", "#SodnPanoramaDisplay" },
        { "0x290040", "#SodnHafBrakeModule" },
        { "0x9900C0", "#SodnLidarSensor" }
    };

        public static void SetVariantOrDefault(this EcuIdentShortType ecu, string variant)
        {
            ecu.EcuVariant = GetEcuVariantOrDefault(variant);
        }

        public static void SetDfVariantOrDefault(this EcuIdentShortType ecu, string variant)
        {
            ecu.EcuDFVariant = GetEcuVariantOrDefault(variant);
        }

        public static void SetVariantForSmacOrDefault(this EcuTargetTypeSmAcClient ecu, string variant, string smacId)
        {
            ecu.EcuVariant = GetEcuVariantOrDefault(variant) + "-SMAC-" + smacId;
        }

        public static void SetEcuFullNameForSmacOrDefault(this EcuTargetTypeSmAcClient ecu)
        {
            if (_serviceOrientedDesignations.TryGetValue(ecu.DiagnosticAddress, out var value) && !string.IsNullOrEmpty(value))
            {
                if (ecu.EcuFullName == null)
                {
                    ecu.EcuFullName = new ObservableCollection<EcuTargetTypeSmAcClientEcuFullName>();
                }
                ecu.EcuFullName.Add(new EcuTargetTypeSmAcClientEcuFullName
                {
                    Value = FormatedData.Localize(value),
                    Language = ConfigSettings.CurrentUICulture
                });
            }
        }

        private static string GetEcuVariantOrDefault(string variant)
        {
            if (!string.IsNullOrEmpty(variant))
            {
                return variant.ToUpper();
            }
            return "-";
        }

        public static void SetVariantOrDefault(this EcuIdentForActionType ecu, string variant)
        {
            ecu.EcuVariant = GetEcuVariantOrDefault(variant);
        }

        public static void SetDfVariantOrDefault(this EcuIdentForActionType ecu, string variant)
        {
            ecu.EcuDFVariant = GetEcuVariantOrDefault(variant);
        }
    }
}
