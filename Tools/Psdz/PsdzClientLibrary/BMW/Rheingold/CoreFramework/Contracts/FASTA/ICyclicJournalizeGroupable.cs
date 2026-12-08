namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public interface ICyclicJournalizeGroupable
    {
        object CyclicalJournalizingDifferentiator { get; }

        bool CyclicJournalizeGroupingComparer(ICyclicJournalizeGroupable obj);

        int CyclicJournalizeHashCode();
    }
}
