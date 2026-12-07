using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class ReserveImibAdapterCmd : ServiceDialogCmdBase
    {
        public ReserveImibAdapterCmd(ISTAModule callingModule, string methodName, string path, IModuleExecutionParent globalTabModuleISTA, int elementNo) : base(callingModule, methodName, path, globalTabModuleISTA, elementNo)
        {
        }

        public override void CreateDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            Log.Info("ReserveImibAdapterCmd.CreateDialog()", "ReserveIMIBAdapter init started.");
            Display = false;
        }

        public override void DoInvoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if (MeasurmentService != null && MeasurmentService.IsConnectedToImib)
            {
                Log.Info("ServiceDialog.InitializeDialog()", "ReserveIMIBAdapter: nothing to do because MIB already connected.");
            }
            else
            {
                CheckConnectionToImib();
            }
        }
    }
}