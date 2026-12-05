using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using System.Threading.Tasks;

namespace BMW.Rheingold.Module.ISTA
{
    internal class RdcTriggerToolDialog : ServiceDlgImplBase<RdcTriggerToolModel>
    {
        public RdcTriggerToolDialog(ParameterContainer InParameter)
            : base(InParameter)
        {
            if (InParameter != null)
            {
                _globalModuleInParameter = InParameter;
            }
            __handleInParameter();
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if ("WarteAufRDCDaten".Equals(method))
            {
                ITextLocator anzeigetext = inParam.getParameter("Anzeigetext", null) as ITextLocator;
                int Version = 0;
                string Daten = null;
                bool Abbruch = false;
                WarteAufRDCDaten(anzeigetext, ref Version, ref Daten, ref Abbruch);
                outParam.setParameter("Version", Version);
                outParam.setParameter("Daten", Daten);
                outParam.setParameter("Abbruch", Abbruch);
                return;
            }
            if ("WarteAufBauteilcode".Equals(method))
            {
                ITextLocator anzeigetext2 = inParam.getParameter("Anzeigetext", null) as ITextLocator;
                string Daten2 = null;
                bool Abbruch2 = false;
                WarteAufBauteilcode(anzeigetext2, ref Daten2, ref Abbruch2);
                outParam.setParameter("Daten", Daten2);
                outParam.setParameter("Abbruch", Abbruch2);
                return;
            }
            throw new ServiceDialogMethodUnsupportedException(method);
        }

        public virtual void WarteAufRDCDaten(ITextLocator Anzeigetext, ref int Version, ref string Daten, ref bool Abbruch)
        {
            int num = 0;
            Logger.WriteInformation("WarteAufRDCDaten called");
            Log.Debug("ISTA.RdcTriggerToolDialog.WarteAufRDCDaten", $"Method called with patameter Anzeigezext: {Anzeigetext}");
            RdcTriggerToolConnector con = new RdcTriggerToolConnector();
            con.ClearBuffer();
            base.Model.TxtParamFlow = ((TextContent)Anzeigetext.TextContent).GetTextForUI(logic.Lang)[0].TextItem;
            HandleGui();
            string report = string.Empty;
            string version = string.Empty;
            Task task = Task.Factory.StartNew(delegate
            {
                con.OpenCommunication();
                (bool, string, string) tuple = con.WaitForData(-1);
                report = tuple.Item2;
                version = tuple.Item3;
                Log.Debug("ISTA.RdcTriggerToolDialog.WarteAufRDCDaten", "RDC Data received: " + report);
            });
            bool cancelPressed = false;
            Task task2 = Task.Factory.StartNew(delegate
            {
                cancelPressed = WaitForContinueButton(-1);
                Log.Debug("ISTA.RdcTriggerToolDialog.WarteAufRDCDaten", "Cancel has been pressed.");
            });
            if (Task.WaitAny(task, task2) == 0)
            {
                base.ServiceProgramController.HandleRDCToolDataAction();
            }
            Daten = report;
            if (!string.IsNullOrEmpty(version))
            {
                Version = int.Parse(version);
            }
            else
            {
                Version = -1;
            }
            Abbruch = cancelPressed;
            Log.Debug("ISTA.RdcTriggerToolDialog.WarteAufRDCDaten", $"Method exiting. Out parameters - Abbruch: {Abbruch}; Version: {Version}; Data: {report}");
            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }

        private void HandleGui()
        {
            NavigateTo(base.Model);
            base.Model.IsDialogShown = true;
            parentTab.ResetNextButtonLatency();
            SetNextButtonEnabled(value: true);
        }

        public virtual void WarteAufBauteilcode(ITextLocator Anzeigetext, ref string Daten, ref bool Abbruch)
        {
            int num = 0;
            Logger.WriteInformation("WarteAufBauteilcode called");
            Logger.WriteInformation("_ExitIndex is: {0}", num);
        }
    }
}
