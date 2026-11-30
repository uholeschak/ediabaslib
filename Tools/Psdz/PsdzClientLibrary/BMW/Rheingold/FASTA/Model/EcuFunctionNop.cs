using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;

namespace BMW.Rheingold.FASTA.Model
{
    public class EcuFunctionNop : IEcuFunction, IJournalizeManager, IProtocolTransaction
    {
        public ActionResult Result { get; set; }

        public bool HasOrder { get; set; }

        public void AddArgument(string name, string value)
        {
            Log.Debug("EcuFunctionNop.AddArgument()", "Not operation executed.");
        }

        public void AddArgument(string jobParam)
        {
            Log.Debug("EcuFunctionNop.AddArgument()", "Not operation executed.");
        }

        public void AddJobResults(IEcuJob ecuJob, IEnumerable<DTC> dtcs, bool filterRelevantOnly)
        {
            Log.Debug("EcuFunctionNop.AddJobResults()", "Not operation executed.");
        }

        public void AddJobResults(IEcuJob ecuJob, Predicate<IEcuResult> ecuResultSetFilter, IEnumerable<DTC> dtcs, bool reduceZeroKmEntries)
        {
            Log.Debug("EcuFunctionNop.AddJobResults()", "Not operation executed.");
        }

        public void HandOverData()
        {
            Log.Debug("EcuFunctionNop.HandOverResult()", "Not operation executed.");
        }
    }
}
