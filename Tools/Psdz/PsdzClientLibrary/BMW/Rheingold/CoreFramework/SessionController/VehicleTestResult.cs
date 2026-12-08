using System;
using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;

namespace BMW.Rheingold.CoreFramework.SessionController
{
    public class VehicleTestResult
    {
        public bool SendFstdat { get; private set; }

        public DateTime TimeStarted { get; private set; }

        public DateTime TimeFinished { get; private set; }

        public IEnumerable<IEcuJob> JobList { get; private set; }

        public IDictionary<IEcu, IEnumerable<IEcuJob>> AdditionalEcuToEcuJob { get; private set; }

        public string IstaCaseId { get; private set; }

        public VehicleTestResult(DateTime vehicleTestStart, DateTime vehicleTestEnd, IEnumerable<IEcuJob> jobList, IDictionary<IEcu, IEnumerable<IEcuJob>> missingEcuToEcuJob, string istaCaseId, bool sendFst)
        {
            TimeStarted = vehicleTestStart;
            TimeFinished = vehicleTestEnd;
            JobList = jobList;
            AdditionalEcuToEcuJob = missingEcuToEcuJob;
            IstaCaseId = istaCaseId;
            SendFstdat = sendFst;
        }
    }
}
