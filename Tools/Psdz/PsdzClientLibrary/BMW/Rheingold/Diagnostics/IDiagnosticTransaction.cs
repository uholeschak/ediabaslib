namespace BMW.Rheingold.Diagnostics
{
    public interface IDiagnosticTransaction
    {
        bool CanExecute(params object[] parameter);

        bool PreExecute(params object[] parameter);

        void DoExecute(params object[] parameter);

        void PostExecute(params object[] parameter);

        void Execute(params object[] parameter);

        bool IsAbortable(params object[] parameter);
    }
}
