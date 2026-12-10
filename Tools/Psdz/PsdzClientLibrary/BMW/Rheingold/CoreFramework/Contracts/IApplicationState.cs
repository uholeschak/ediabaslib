namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface IApplicationState
    {
        ApplicationStateType Type { get; }

        void OnStateChanged();

        bool CanExecuteTransition(ApplicationStateTransition transition);

        void ExecuteTransition(ApplicationStateType type, ApplicationStateTransition transition);
    }
}
