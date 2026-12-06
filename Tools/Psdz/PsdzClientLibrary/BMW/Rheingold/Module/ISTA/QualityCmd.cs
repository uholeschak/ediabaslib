using System;
using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    internal class QualityCmd : ServiceDialogCmdBase
    {
        public QualityCmd(ISTAModule callingModule, string methodName, string path, IModuleExecutionParent globalTabModuleISTA, int elementNo) : base(callingModule, methodName, path, globalTabModuleISTA, elementNo)
        {
        }

        public override void CreateDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            Log.Info("QualityCmd.CreateDialog()", "Qualität init started.");
            Display = false;
        }

        public override void DoInvoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if (CallingModule == null)
            {
                Log.Error("QualityCmd.Invoke()", "Failed to invoke method {0}, because calling module is null.", method);
                return;
            }

            ModuleParameter value = CallingModule.__RheinGoldCoreModuleParameters__.Clone();
            inParam.Parameter.Add("__RheinGoldCoreModuleParameters__", value);
            inParam.Parameter.Add("__RheinGoldTabModuleISTA__", CallingModule.GlobalTabModuleISTA);
            inParam.Parameter.Add("__RheinGoldSOCAccessor__", CallingModule.SOCAccessor);
            if ("Rückfall_Verzweigung_Selektiert".Equals(method))
            {
                string f_SELEKT_ORT_NR_HEX = inParam.getParameter("F_SELEKT_ORT_NR_HEX", string.Empty) as string;
                string f_SELEKT_ORT_TEXT = inParam.getParameter("F_SELEKT_ORT_TEXT", string.Empty) as string;
                string f_SELEKT_VORHANDEN_TEXT = inParam.getParameter("F_SELEKT_VORHANDEN_TEXT", string.Empty) as string;
                int f_SELEKT_HFK = (int)inParam.getParameter("F_SELEKT_HFK", 0);
                try
                {
                    new Qualität(inParam).Rückfall_Verzweigung_Selektiert(f_SELEKT_ORT_NR_HEX, f_SELEKT_ORT_TEXT, f_SELEKT_VORHANDEN_TEXT, f_SELEKT_HFK);
                    return;
                }
                catch (Exception exception)
                {
                    Log.WarningException("QualityCmd.DoInvoke()", exception);
                    return;
                }
            }

            throw new ServiceDialogMethodUnsupportedException();
        }
    }
}