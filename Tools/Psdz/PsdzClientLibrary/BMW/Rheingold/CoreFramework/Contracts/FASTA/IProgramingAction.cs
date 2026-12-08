using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface IProgramingAction : IProtocolTransaction
    {
        IList<LocalizedText> Text { get; set; }

        DateTime Start { get; set; }

        DateTime End { get; set; }

        string Reason { get; set; }

        string ProgrammingResult { get; set; }

        string IsarId { get; set; }

        string Comment { get; set; }

        string Protocol { get; set; }

        string ActionAdded { get; set; }

        bool Visible { get; set; }

        void Fill(ITherapyPlanAction action, TherapyPlanItemCategory category, IList<SecureFeatureData> targetSecureFeatures = null, IList<SecureFeatureData> currentSecureFeatures = null, IEnumerable<EnablingCodeData> enablingCodes = null);

        void AddEcuData(IEcuProgrammingInfo ecuProgInfo);
    }
}
