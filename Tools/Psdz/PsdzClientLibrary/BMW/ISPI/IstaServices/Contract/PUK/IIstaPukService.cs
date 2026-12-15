using BMW.ISPI.IstaServices.Contract.PUK.Data;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

namespace BMW.ISPI.IstaServices.Contract.PUK
{
    [ServiceContract]
    [ServiceKnownType(typeof(HashSet<string>))]
    [ServiceKnownType(typeof(HashSet<PukDtc>))]
    public interface IIstaPukService : IIstaService, IDisposable
    {
        [OperationContract]
        void InitPuk(string systemVersion, string url);

        [OperationContract]
        bool IsPukActive();

        [OperationContract]
        bool IsIpsOnline();

        [OperationContract]
        void CreatePukVehicleCase(PukVehicleCaseData vehicleCase);

        [OperationContract]
        PukStatus CheckPukStatus();

        [OperationContract]
        IList<TransactionMetaData> LoadPukVehicleCases(PukFilter caseFilter);

        [OperationContract]
        bool UpdateFbmFileStatusInPuk(string filename, TransferStateType transferState, PukFilter caseFilter, string caseId);

        [OperationContract]
        TransactionMetaData LoadPukVehicleCasesWithId(string id);

        [OperationContract]
        void DownloadPrivateDataFiles(string caseId, string destPath, string fileType);

        [OperationContract]
        void DeleteFilesFromVehicleCase(string caseID, string[] fileNames);

        [OperationContract]
        bool CanLoadVehicleCasesFromOtherOutlets();

        [OperationContract]
        Task StoreFaults(ISet<PukDtc> dtcFiltered, PukVehicleCaseData vehicleCase);

        [OperationContract]
        Task StoreDiagnosisCodes(IEnumerable<PukDiagnosisCode> diagnosisCodes, PukVehicleCaseData vehicleCase);

        [OperationContract]
        Task StoreVfcs(IEnumerable<FastaPukVfc> vfcs, PukVehicleCaseData vehicleCase);

        [OperationContract]
        void UpdateMetaData(TransactionMetaData meta);

        [OperationContract]
        PukData ImportRelatedVfcs(string vin17);

        [OperationContract]
        PukMaintenanceScheduleInfo ImportMaintenanceScheduleInfo(string vin17);

        [OperationContract]
        List<ServiceConsultingModel> ImportServiceConsulting(string vin17, IEnumerable<FastaPukVfc> vfcs, ISet<string> repairVfcs);

        [OperationContract]
        bool SaveCurrentPukCase(PukVehicleData vehicle, ISet<PukDtc> dtcFiltered, IEnumerable<FastaPukVfc> vehiclePerceivedSymptoms, TransactionMetaData metaData, PukVehicleCaseData vehicleCase);

        [OperationContract]
        TransferStateType StoreVehicleCaseFiles(PukVehicleCaseData vehicleCaseData, IEnumerable<PukFile> files);

        [OperationContract]
        string DownloadPrivateDataFile(string caseId, string destPath, string fileName);
    }
}
