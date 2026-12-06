using BMW.ISPI.IstaOperation.Contract.ServiceProgram;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Rheingold.Module.ISTA
{
    internal class DatumeingabeDlgImpl : ServiceDlgImplBase<DatumeingabeDlgModel>
    {
        private readonly ParameterContainer outParameters;

        private bool bNextButtonState;

        private IProtocolBasic fasta;

        private IAction<IUiDialog> fastaUiDiaAction;

        private DateTime startTime;

        public DatumeingabeDlgImpl(ParameterContainer inParam)
            : base(inParam)
        {
            fasta = RetrieveFasta(inParam);
            outParameters = new ParameterContainer();
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            inParam.setParameter("methodname", method);
            Log.Info("DatumeingabeDlgImpl.Invoke()", "called with parameter: {0}", inParam);
            InitDialog(inParam, inoutParam);
            ServiceProgramNavigationAction serviceProgramNavigationAction = null;
            while (serviceProgramNavigationAction == null)
            {
                ServiceProgramAction serviceProgramAction = base.ServiceProgramController.AwaitUserAction(-1);
                if (serviceProgramAction is ServiceProgramCalendarSelectionAction serviceProgramCalendarSelectionAction)
                {
                    base.Model.DisplayedDate = serviceProgramCalendarSelectionAction.Displayed;
                    base.Model.SelectedDate = serviceProgramCalendarSelectionAction.Selected;
                    base.Model.DisplayedMode = serviceProgramCalendarSelectionAction.Mode;
                    SetNextButtonEnabled(base.Model.SelectedDate.HasValue);
                }
                else
                {
                    serviceProgramNavigationAction = serviceProgramAction as ServiceProgramNavigationAction;
                }
            }
            FinishDialog(inoutParam);
        }

        protected override ParameterContainer AfterInvoke(string method)
        {
            return outParameters;
        }

        private ParameterContainer FinishDialog(ParameterContainer inoutParam)
        {
            SetNextButtonEnabled(bNextButtonState);
            string date;
            if (base.Model.SelectedDate.HasValue)
            {
                date = base.Model.SelectedDate.Value.ToShortDateString();
                outParameters.setParameter("Datum", base.Model.SelectedDate.Value);
            }
            else
            {
                date = "null";
            }
            if (fastaUiDiaAction != null)
            {
                List<LocalizedText> list = new List<LocalizedText>();
                list.AddRange(logic.Lang.Select((string x) => new LocalizedText(date, x)));
                fastaUiDiaAction.SpecialAction.AddAnswer(list, null);
                fastaUiDiaAction.StartTime = startTime;
                fastaUiDiaAction.EndTime = DateTime.Now;
            }
            else
            {
                Log.Error("DatumeingabeDlgImpl.FinishDialog", "FASTA 2 not available.");
            }
            return outParameters;
        }

        private void InitDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            try
            {
                fasta = RetrieveFasta(inParam);
                startTime = DateTime.Now;
                ITextLocator textLocator = (ITextLocator)inParam.getParameter("vorangestellterText", TextLocator.Empty);
                DateTime value = (DateTime)inParam.getParameter("Vorauswahl", DateTime.Now);
                string methodName = inParam.getParameter("methodname") as string;
                bNextButtonState = IsNextButtonEnabled();
                IList<LocalizedText> textForUI = textLocator.TextContent.GetTextForUI(logic.Lang);
                base.Model.SelectedDate = value;
                base.Model.Title = textLocator.TextContent.PlainText;
                base.Model.TextPre = textForUI[0].TextItem;
                if (fasta != null)
                {
                    fastaUiDiaAction = fasta.CreateAndAddUiDialogFromServiceProgram("DatumeingabeDlg", methodName);
                    fastaUiDiaAction.SpecialAction.CreateAndAddMessageText(textForUI);
                }
                else
                {
                    Log.Error("DatumeingabeDlgImpl.InitDialog()", "FASTA 2 protocoling not possible.");
                }
            }
            catch (Exception exception)
            {
                Log.ErrorException("DatumeingabeDlgImpl.InitDialog()", exception);
            }
        }
    }
}
