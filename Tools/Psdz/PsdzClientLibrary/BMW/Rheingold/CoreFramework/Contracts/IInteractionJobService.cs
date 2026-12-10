namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface IInteractionJobService : IInteractionService
    {
        void UpdateProgress(double progress);

        void UpdateProgress(string description);

        void UpdateProgress(string description, double progress);

        void UpdateProgress(string title, string description);

        void UpdateProgress(string title, string description, double progress);
    }
}
