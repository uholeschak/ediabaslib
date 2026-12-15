using BMW.ISPI.IstaServices.Contract.PUK.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BMW.ISPI.IstaServices.Contract;
using BMW.ISPI.IstaServices.Contract.PUK;

namespace BMW.ISPI.IstaServices.Client
{
    public class IstaPukServiceClient : IstaServiceClient<IIstaPukService>, IIstaPukService, IIstaService, IDisposable
    {
        public void CreatePukVehicleCase(PukVehicleCaseData vehicleCase)
        {
            CallAction(delegate (IIstaPukService channel)
            {
                channel.CreatePukVehicleCase(vehicleCase);
            });
        }

        public void InitPuk(string systemVersion, string url)
        {
            CallAction(delegate (IIstaPukService channel)
            {
                channel.InitPuk(systemVersion, url);
            });
        }

        public bool IsPukActive()
        {
            return CallFunction((IIstaPukService channel) => channel.IsPukActive());
        }

        public bool IsIpsOnline()
        {
            return CallFunction((IIstaPukService channel) => channel.IsIpsOnline());
        }

        public PukStatus CheckPukStatus()
        {
            return CallFunction((IIstaPukService channel) => channel.CheckPukStatus());
        }

        public IList<TransactionMetaData> LoadPukVehicleCases(PukFilter caseFilter)
        {
            return CallFunction((IIstaPukService channel) => channel.LoadPukVehicleCases(caseFilter));
        }

        public TransactionMetaData LoadPukVehicleCasesWithId(string id)
        {
            return CallFunction((IIstaPukService channel) => channel.LoadPukVehicleCasesWithId(id));
        }

        public void DownloadPrivateDataFiles(string caseId, string destPath, string fileType)
        {
            CallAction(delegate (IIstaPukService channel)
            {
                channel.DownloadPrivateDataFiles(caseId, destPath, fileType);
            });
        }

        public void DeleteFilesFromVehicleCase(string caseID, string[] fileNames)
        {
            CallAction(delegate (IIstaPukService channel)
            {
                channel.DeleteFilesFromVehicleCase(caseID, fileNames);
            });
        }

        public bool CanLoadVehicleCasesFromOtherOutlets()
        {
            return CallFunction((IIstaPukService channel) => channel.CanLoadVehicleCasesFromOtherOutlets());
        }

        public Task StoreFaults(ISet<PukDtc> dtcFiltered, PukVehicleCaseData vehicleCase)
        {
            return CallFunctionAsync((IIstaPukService channel) => channel.StoreFaults(dtcFiltered, vehicleCase));
        }

        public Task StoreDiagnosisCodes(IEnumerable<PukDiagnosisCode> diagnosisCodes, PukVehicleCaseData vehicleCase)
        {
            return CallFunctionAsync((IIstaPukService channel) => channel.StoreDiagnosisCodes(diagnosisCodes, vehicleCase));
        }

        public Task StoreVfcs(IEnumerable<FastaPukVfc> vfcs, PukVehicleCaseData vehicleCase)
        {
            return CallFunctionAsync((IIstaPukService channel) => channel.StoreVfcs(vfcs, vehicleCase));
        }

        public void UpdateMetaData(TransactionMetaData meta)
        {
            CallAction(delegate (IIstaPukService channel)
            {
                channel.UpdateMetaData(meta);
            });
        }

        public PukData ImportRelatedVfcs(string vin17)
        {
            return CallFunction((IIstaPukService channel) => channel.ImportRelatedVfcs(vin17));
        }

        public PukMaintenanceScheduleInfo ImportMaintenanceScheduleInfo(string vin17)
        {
            return CallFunction((IIstaPukService channel) => channel.ImportMaintenanceScheduleInfo(vin17));
        }

        public List<ServiceConsultingModel> ImportServiceConsulting(string vin17, IEnumerable<FastaPukVfc> vfcs, ISet<string> repairVfcs)
        {
            return CallFunction((IIstaPukService channel) => channel.ImportServiceConsulting(vin17, vfcs, repairVfcs));
        }

        public bool SaveCurrentPukCase(PukVehicleData vehicle, ISet<PukDtc> dtcFiltered, IEnumerable<FastaPukVfc> vehiclePerceivedSymptoms, TransactionMetaData metaData, PukVehicleCaseData vehicleCase)
        {
            return CallFunction((IIstaPukService channel) => channel.SaveCurrentPukCase(vehicle, dtcFiltered, vehiclePerceivedSymptoms, metaData, vehicleCase));
        }

        public TransferStateType StoreVehicleCaseFiles(PukVehicleCaseData vehicleCaseData, IEnumerable<PukFile> files)
        {
            return CallFunction((IIstaPukService channel) => channel.StoreVehicleCaseFiles(vehicleCaseData, files));
        }

        public bool UpdateFbmFileStatusInPuk(string filename, TransferStateType transferState, PukFilter caseFilter, string caseId)
        {
            return CallFunction((IIstaPukService channel) => channel.UpdateFbmFileStatusInPuk(filename, transferState, caseFilter, caseId));
        }

        public string DownloadPrivateDataFile(string caseId, string destPath, string fileName)
        {
            return CallFunction((IIstaPukService channel) => channel.DownloadPrivateDataFile(caseId, destPath, fileName));
        }
    }
}
