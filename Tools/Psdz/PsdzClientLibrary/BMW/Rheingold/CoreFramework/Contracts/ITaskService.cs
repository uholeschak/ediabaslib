using System.Threading;

namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface ITaskService
    {
        CancellationToken CancellationToken { get; }

        bool IsAborted { get; }

        bool CanAborted { get; }

        ProgressCancelBehavior CancelBehavior { get; }

        bool IsRunningInBackground { get; }

        void SetCancelBehavior(ProgressCancelBehavior cancelBehavior);

        void SetTaskMode(TaskMode mode);
    }
}
