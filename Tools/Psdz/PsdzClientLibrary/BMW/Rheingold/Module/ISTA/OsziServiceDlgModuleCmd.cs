using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class OsziServiceDlgModuleCmd : ServiceDialogCmdBase
    {
        private OsziServiceDlgModule oszi;

        public OsziServiceDlgModuleCmd(ISTAModule callingModule, string methodName, string path, IModuleExecutionParent globalTabModuleISTA, int elementNo)
            : base(callingModule, methodName, path, globalTabModuleISTA, elementNo)
        {
        }

        public override void CreateDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            if (CheckConnectionToImib())
            {
                ModuleParameter value = base.CallingModule.__RheinGoldCoreModuleParameters__.Clone();
                inParam.Parameter.Add("__RheinGoldCoreModuleParameters__", value);
                inParam.Parameter.Add("__RheinGoldTabModuleISTA__", base.CallingModule.GlobalTabModuleISTA);
                inParam.Parameter.Add("__RheinGoldSOCAccessor__", base.CallingModule.SOCAccessor);
                inParam.setParameter("FASTA", fasta);
                oszi = new OsziServiceDlgModule(inParam);
                base.CurrentStep = oszi;
            }
            else
            {
                Log.Info("OsziServiceDlgModuleCmd.CreateDialog()", "No connection to an IMIB, so DSO service dialog isn't started.");
            }
        }

        public override void DoInvoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if (oszi == null)
            {
                Log.Error("OsziServiceDlgModuleCmd.DoInvoke()", "No object OsziServiceDlgModule created ({0}).", method);
            }
            else
            {
                oszi.Show(inParam, ref outParam, ref inoutParam);
            }
        }
    }
}
