using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class ImibGenericServiceCmd : ServiceDialogCmdBase
    {
        public ImibGenericServiceCmd(ISTAModule callingModule, string methodName, string path, IModuleExecutionParent globalTabModuleISTA, int elementNo)
            : base(callingModule, methodName, path, globalTabModuleISTA, elementNo)
        {
        }

        public override void DoInvoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            base.Display = false;
            base.DoInvoke(method, inParam, outParam, inoutParam);
        }
    }
}
