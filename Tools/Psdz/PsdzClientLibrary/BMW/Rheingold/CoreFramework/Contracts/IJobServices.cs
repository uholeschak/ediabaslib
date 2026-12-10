namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface IJobServices
    {
        ITaskService TaskService { get; }

        IInteractionJobService InteractionService { get; }

        INavigationService NavigationService { get; }
    }
}
