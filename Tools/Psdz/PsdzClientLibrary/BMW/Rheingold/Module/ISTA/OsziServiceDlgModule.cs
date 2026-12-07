using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.Module.ISTA
{
    public class OsziServiceDlgModule : ISTAModule, IModuleExecutionStep
    {
        private bool isDialogShown;

        public bool IsDialogShown
        {
            get
            {
                return isDialogShown;
            }
            set
            {
                if (isDialogShown != value)
                {
                    isDialogShown = value;
                }
            }
        }

        public object DataContext { get; set; }

        public OsziServiceDlgModule(ParameterContainer InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }
            __handleInParameter();
        }

        public void Show(ParameterContainer InParameters, ref ParameterContainer OutParameters, ref ParameterContainer InAndOutParameters)
        {
            InParameters.setParameter("Quittierung", true);
            base.Factory.CreateServiceDialog(this, "MessageServiceDlg", "MessageServiceDlg", _globalTabModuleISTA, 815, InParameters, InAndOutParameters).Invoke("InitializeDialog", InParameters, OutParameters, InAndOutParameters);
            base.Factory.CreateServiceDialog(this, "Wizard_Messtechnik_Oszi", "OsziServiceDlgPage2", _globalTabModuleISTA, 32716, InParameters, InAndOutParameters).Invoke("InitializeDialog", InParameters, OutParameters, InAndOutParameters);
        }
    }
}
