using BMW.Authoring.Vehicle;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;
using System;

namespace BMW.Rheingold.RheingoldSessionController
{
    internal class UniversalDiagnosisState : IApplicationState
    {
        private readonly ILogic logic;

        public ApplicationStateType Type => ApplicationStateType.Diagnosis;

        public UniversalDiagnosisState(ILogic logic)
        {
            this.logic = logic;
            if (logic == null)
            {
                throw new ArgumentNullException("logic");
            }
        }

        public void OnStateChanged()
        {
        }

        public bool CanExecuteTransition(ApplicationStateTransition transition)
        {
            switch (transition)
            {
                case ApplicationStateTransition.AbortCalculatingTherapyPlan:
                    return true;
                case ApplicationStateTransition.ExecuteTherapyPlan:
                case ApplicationStateTransition.CalculateTherapyPlan:
                case ApplicationStateTransition.CalculateTherapyPlanContinue:
                case ApplicationStateTransition.ResetTherapyPlan:
                {
                    //[-] bool flag = (logic.VecInfo != null && logic.VecInfo.Status_FunctionState == StateType.running && !"ProgrammingEngine".Equals(SessionInfoAccessor.SessionInfo.Status_FunctionName)) || logic.IsModuleExecutionRunning();
                    //[-] if (logic.VecInfo != null && SessionInfoAccessor.SessionInfo.IsProgrammingSessionStartable)
                    //[+] bool flag = (logic.VecInfo != null && logic.VecInfo.Status_FunctionState == StateType.running) || logic.IsModuleExecutionRunning();
                    bool flag = (logic.VecInfo != null && logic.VecInfo.Status_FunctionState == StateType.running) || logic.IsModuleExecutionRunning();
                    //[+] if (logic.VecInfo != null)
                    if (logic.VecInfo != null)
                    {
                        return !flag;
                    }
                    return false;
                }
                default:
                    throw new Exception($"Unsupported application state transition \"{transition}\".");
            }
        }

        public void ExecuteTransition(ApplicationStateType type, ApplicationStateTransition transition)
        {
            throw new NotSupportedException();
        }
    }
}
