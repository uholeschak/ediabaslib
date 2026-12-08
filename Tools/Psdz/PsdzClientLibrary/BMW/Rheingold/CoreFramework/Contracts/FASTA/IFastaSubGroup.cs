using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface IFastaSubGroup : IProtocolBasic, IProtocolBasicBase, IFastaGroupingBase, IFastaGrouping, ICyclicJournalizeGroupable
    {
        bool IsValid { get; }

        void SetStatus(IEnumerable<JobResultData> jobResults);

        void SetStatus(IList<LocalizedText> statusNameList, IList<LocalizedText> statusValueList);

        void SetTitle(IList<LocalizedText> messageTextList);

        void CheckCyclicRestriction(IFastaSubGroup subgroup);

        void HandOverData();
    }
}
