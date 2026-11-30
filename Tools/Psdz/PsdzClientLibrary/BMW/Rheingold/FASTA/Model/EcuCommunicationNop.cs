using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;

namespace BMW.Rheingold.FASTA.Model
{
    public class EcuCommunicationNop : IEcuCommunication, IJournalizeManager, IProtocolTransaction
    {
        public bool HasOrder { get; set; }

        public object CyclicalJournalizingDifferentiator { get; set; }

        public ActionResult Result { get; set; }

        public IEcuFunction CreateAndAddFunction(string jobName, JobStatus jobStatus, int duration)
        {
            Log.Debug("EcuCommunicationNop.CreateAndAddFunction()", "Not operation executed.");
            return new EcuFunctionNop();
        }

        public void AddEcuJob(IEcuJob ecuJob, IEnumerable<DTC> dtcs, bool doFastaRelevantFiltering)
        {
            Log.Debug("EcuCommunicationNop.AddEcuJob()", "Not operation executed.");
        }

        public void Initialize(IEcu ecu, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering)
        {
            Log.Debug("EcuCommunicationNop.Initialize()", "Not operation executed.");
        }

        public void Initialize(string ecuName, IEnumerable<IEcuJob> ecuJobs, bool doFastaRelevantFiltering)
        {
            Log.Debug("EcuCommunicationNop.Initialize()", "Not operation executed.");
        }

        public void Initialize(IEcu ecu, IEnumerable<IEcuJob> ecuJobs, IEnumerable<JobResultData> jobFormatedResults, bool doFastaRelevantFiltering)
        {
            Log.Debug("EcuCommunicationNop.Initialize()", "Not operation executed.");
        }

        public void HandOverData()
        {
            Log.Debug("EcuCommunicationNop.HandOverResult()", "Not operation executed.");
        }
    }
}
