using System;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public interface IMetaData
    {
        DateTime EndDate { get; }

        bool IsVehicleCommunicationDone { get; }

        string DisplayVIN17 { get; }

        string IstaCaseId { get; }

        bool IsLatestProgrammingSession { get; set; }

        bool IsProgrammingSession { get; }
    }
}
