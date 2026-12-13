using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.DatabaseProvider.SmartMaintenance;
using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using PsdzClient;

namespace BMW.Rheingold.RheingoldSessionController.Utilities
{
    public class EslProtocoller
    {
        private const string TestModuleNodeTitle = "EslProtocolling";

        private const string TestModuleNodeIdentifier = "EslProtocolling";

        private const string ModuleStepNodeTitle = "ESL";

        private readonly string dealerNumber;

        private readonly string outletCountry;

        private readonly IVehicle vehicle;

        private readonly IFasta2Service fastaService;

        private readonly IBackendCallsWatchDog watchDog;

        private string currentLanguage = ConfigSettings.getConfigString("TesterGUI.Language");

        private HashSet<long> protocolledIds = new HashSet<long>();

        private static readonly object lockObject = new object();

        public EslProtocoller(IDealerData dealer, IVehicle vehicle, IFasta2Service fastaService, IBackendCallsWatchDog watchDog)
        {
            //[-] dealerNumber = SessionInfoAccessor.SessionInfo.BuNo;
            //[+] dealerNumber = ClientContext.GetClientContext(vehicle as Vehicle)?.SessionInfo?.BuNo;
            dealerNumber = ClientContext.GetClientContext(vehicle as Vehicle)?.SessionInfo?.BuNo;
            outletCountry = dealer.OutletCountry;
            this.vehicle = vehicle;
            this.fastaService = fastaService;
            this.watchDog = watchDog;
        }

        [PreserveSource(Cleaned = true)]
        public void GetAndProtocolEslDocumentsInBackground()
        {
        }

        [PreserveSource(Cleaned = true)]
        public void ProtocolEslDocuments(IList<EslDocumentIsta> eslDocs)
        {
        }
    }
}
