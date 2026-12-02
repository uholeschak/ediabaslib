using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System.Globalization;

namespace BMW.Authoring.Vehicle
{
    public class Fsc : IFsc, IHideObjectMembers
    {
        private readonly Vehicle authoringVehicle;

        public IEcu Ecu { get; }

        public int Applikationsnummer { get; }

        public int UpgradeIndex { get; }

        public ITextContent Titel { get; }

        public FscStatus FscStatus { get; }

        public Fsc(Vehicle authoringVehicle, EnablingCodeData enablingCode)
        {
            this.authoringVehicle = authoringVehicle;
            Ecu = this.authoringVehicle.EcuList.Ecu_GetByAdresse(enablingCode.DiagAddrAsInt);
            Applikationsnummer = enablingCode.ApplicationNumber;
            UpgradeIndex = enablingCode.SoftwareUpdateIndex;
            if (!string.IsNullOrEmpty(enablingCode.Title))
            {
                Titel = new TextContent(enablingCode.Title, toStringAsPlainText: true);
            }
            else
            {
                Titel = new TextContent("", toStringAsPlainText: true);
            }
            switch (enablingCode.FscState)
            {
                case FscState.Accepted:
                    FscStatus = FscStatus.Accepted;
                    break;
                case FscState.Cancelled:
                    FscStatus = FscStatus.Cancelled;
                    break;
                case FscState.Imported:
                    FscStatus = FscStatus.Imported;
                    break;
                case FscState.Invalid:
                    FscStatus = FscStatus.Invalid;
                    break;
                case FscState.NotAvailable:
                    FscStatus = FscStatus.NotAvailable;
                    break;
                case FscState.Rejected:
                    FscStatus = FscStatus.Rejected;
                    break;
                default:
                    FscStatus = FscStatus.NotAvailable;
                    break;
            }
        }

        public Fsc(Vehicle authoringVehicle, IFSCProvided fscProvided)
        {
            try
            {
                if (int.TryParse(fscProvided.FscItem?.SwID?.ApplicationNo, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result))
                {
                    Applikationsnummer = result;
                }
                else
                {
                    Log.Error(Log.CurrentMethod(), "Failed to retrieve Applikationsnummer. This is not normally supposed to happen, so maybe take a look.");
                }
                if (int.TryParse(fscProvided.FscItem?.SwID?.UpgradeIndex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result))
                {
                    UpgradeIndex = result;
                }
                else
                {
                    Log.Error(Log.CurrentMethod(), "Failed to retrieve UpgradeIndex. This is not normally supposed to happen, so maybe take a look.");
                }
                if (long.TryParse(fscProvided.FscItem?.DiagnoseAddr, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result2))
                {
                    Ecu = authoringVehicle.EcuList.Ecu_GetByAdresse(result2);
                }
                else
                {
                    Log.Warning(Log.CurrentMethod(), "Failed to retrieve Ecu. This honestly isn't that unusual, but just fyi.");
                }
            }
            catch (Exception exception)
            {
                Log.ErrorException(Log.CurrentMethod(), exception);
            }
            Titel = new TextContent("", toStringAsPlainText: true);
            FscStatus = FscStatus.Repair;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
