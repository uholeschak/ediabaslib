using BMW.ISPI.IstaOperation.Contract.ServiceProgram;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Localization;
using BMW.Rheingold.ISTA.CoreFramework;
using BMW.Rheingold.Measurement.Common;
using BMW.Rheingold.Measurement.Common.Contract;
using BMW.Rheingold.Measurement.Common.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace BMW.Rheingold.Module.ISTA
{
    internal class ZaehlerServiceDlgImpl : ServiceDlgImplBase<ZaehlerServiceDlgModel>
    {
        private bool display;

        private ConfigurationContainer dscConfig;

        private ImibCounterConfigData cntConfig;

        private ITextLocator adaptionsText;

        private ITextLocator toleranzFeldFrageText;

        private IProtocolBasic fasta;

        private string callingMethod;

        private DateTime measuringStartTime;

        private IDeviceCnt cnt;

        private DateTime measuringEndTime;

        private ParameterContainer outParameter = new ParameterContainer();

        private bool isToleranzbuttonClicked;

        private int toleranceQuestionResult = -1;

        public bool Done
        {
            get
            {
                if (toleranzFeldFrageText != null)
                {
                    if (toleranzFeldFrageText != null)
                    {
                        return isToleranzbuttonClicked;
                    }
                    return false;
                }
                return true;
            }
        }

        public ZaehlerServiceDlgImpl(ParameterContainer inParam)
            : base(inParam)
        {
            isToleranzbuttonClicked = false;
            base.Model.ShowTolerance = false;
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            RetriveInParameter(inParam);
            StartMeasuring();
            WaitOnUserInteraction();
            FinishDialog(inoutParam);
        }

        public ParameterContainer FinishDialog(ParameterContainer inoutParam)
        {
            return outParameter;
        }

        private void RetriveInParameter(ParameterContainer inParam)
        {
            display = (bool)inParam.getParameter("Display");
            DisplayWaitCursor(value: false);
            dscConfig = inParam.getParameter("DSCConfig1") as ConfigurationContainer;
            if (dscConfig == null)
            {
                Log.Error("ZaehlerServiceDlgImpl.RetriveInParameter()", "InParameter DSCConfig is null.");
            }
            else
            {
                MeasuringConfigurationType measuringConfigurationType = new MeasuringConfigurationAdapter(dscConfig).ParseParametrization();
                cntConfig = measuringConfigurationType.CntField;
            }
            adaptionsText = inParam.getParameter("Adaptionstext") as ITextLocator;
            if (adaptionsText == null)
            {
                adaptionsText = TextLocator.Empty;
                Log.Info("ZaehlerServiceDlgImpl.RetriveInParameter()", "Adaptionstext was empty.");
            }
            base.Model.PrioText = GetContent(adaptionsText.TextContent);
            toleranzFeldFrageText = inParam.getParameter("ToleranzFeldFrageText") as ITextLocator;
            base.Model.ResultName = inParam.getParameter("ResultName1") as string;
            if (string.IsNullOrEmpty(base.Model.ResultName))
            {
                Log.Error("ZaehlerServiceDlgImpl.RetriveInParameter()", "InParameter ResultName1 is null.");
            }
            base.Model.Unit = inParam.getParameter("Unit1") as string;
            if (string.IsNullOrEmpty(base.Model.ResultName))
            {
                Log.Error("ZaehlerServiceDlgImpl.RetriveInParameter()", "InParameter Unit1 is null.");
            }
            SetUnit();
            fasta = RetrieveFasta(inParam);
            if (fasta == null)
            {
                Log.Error("ZaehlerServiceDlgImpl.RetriveInParameter()", "FASTA protocoling not possible.");
            }
            callingMethod = inParam.getParameter("methodname") as string;
        }

        private void SetUnit()
        {
            if ("ValueCont".Equals(base.Model.ResultName))
            {
                base.Model.Unit = __Text("49557612939").TextContent.PlainText;
            }
        }

        private void StartMeasuring()
        {
            measuringStartTime = DateTime.Now;
            IDeviceCnt imibCounterDevice = GetImibCounterDevice();
            bool flag = true;
            if (!StartCounter(imibCounterDevice))
            {
                Log.Error("ZaehlerServiceDlgImpl.StartMeasuring()", "Starting counter failed.");
                return;
            }
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            IDictionary<string, object> dictionary;
            do
            {
                dictionary = imibCounterDevice.Read();
            }
            while ((bool)dictionary["/Result/BUSY"]);
            stopwatch.Stop();
            imibCounterDevice.Start();
            imibCounterDevice.Reset();
            measuringEndTime = DateTime.Now;
            CntData cntData = new CntData(dictionary);
            base.Model.CounterData = cntData;
            SetOutParameters(cntData, stopwatch.Elapsed);
        }

        private void SetOutParameters(CntData data, TimeSpan measurementDuration)
        {
            data.Fill(ref outParameter);
            long num = measurementDuration.Ticks / 10;
            outParameter.setParameter("TimeStamp", num);
        }

        private bool StartCounter(IDeviceCnt cnt)
        {
            bool flag = false;
            if (cnt.Stop() && cnt.Reset())
            {
                this.cnt.Initialize(cntConfig);
                return cnt.Setup() && cnt.Start();
            }
            return false;
        }

        private IDeviceCnt GetImibCounterDevice()
        {
            if (cnt == null)
            {
                IDeviceImib deviceImib = base.MeasurementLauncher.ReserveMeasurementDevice();
                if (deviceImib == null)
                {
                    throw new ArgumentNullException("IMIB device is not available.");
                }
                if (deviceImib.Cnt == null)
                {
                    throw new ArgumentNullException("Counter instance is not available.");
                }
                cnt = deviceImib.Cnt;
            }
            return cnt;
        }

        private void WaitOnUserInteraction()
        {
            try
            {
                ServiceProgramNavigationAction serviceProgramNavigationAction;
                while (true)
                {
                    ServiceProgramAction serviceProgramAction = base.ServiceProgramController.AwaitUserAction(-1);
                    serviceProgramNavigationAction = serviceProgramAction as ServiceProgramNavigationAction;
                    if (serviceProgramNavigationAction != null)
                    {
                        break;
                    }
                    if (serviceProgramAction is ServiceProgramButtonSelectionAction serviceProgramButtonSelectionAction)
                    {
                        Log.Info("ZaehlerServiceDlgImpl.WaitOnUserInteraction()", "Selected button index: {0}", serviceProgramButtonSelectionAction.SelectedIndex);
                        ButtonSelection(serviceProgramButtonSelectionAction.SelectedIndex);
                    }
                }
                Log.Info("ZaehlerServiceDlgImpl.WaitOnUserInteraction()", "Navigation action: {0}", serviceProgramNavigationAction.NavigationAction);
                DisplayWaitCursor(value: false);
                CreateFastaProtocol();
            }
            catch (Exception exception)
            {
                Log.WarningException("ZaehlerServiceDlgImpl.WaitOnUserInteraction()", exception);
            }
        }

        private void CreateFastaProtocol()
        {
            if (fasta != null)
            {
                IAction<IUiDialog> action = fasta.CreateAndAddUiDialogFromServiceProgram("ZaehlerServiceDlg", callingMethod);
                action.SpecialAction.Display = display;
                IList<LocalizedText> list = new List<LocalizedText>();
                List<LocalizedText> list2 = new List<LocalizedText>();
                if (toleranzFeldFrageText != null)
                {
                    list = toleranzFeldFrageText.TextContent.GetTextForUI(logic.Lang);
                    action.SpecialAction.CreateAndAddMessageText(list);
                    string fmtStrId = ((toleranceQuestionResult == 1) ? "#Yes" : "#No");
                    action.SpecialAction.AddAnswer(new FormatedData(fmtStrId).Localize(logic.Lang), "na");
                }
                else
                {
                    list.AddRange(logic.Lang.Select((string x) => new LocalizedText("n/a", x)));
                    action.SpecialAction.CreateAndAddMessageText(list);
                    list2.AddRange(logic.Lang.Select((string x) => new LocalizedText("NEXT button pressed", x)));
                    action.SpecialAction.AddAnswer(list2, "na");
                }
                fasta.AddMeasuringAction(measuringStartTime, measuringEndTime, ActionResult.Success, "n/a", base.Model.MeasuringValue, base.Model.Unit, base.Model.MeasuringValue, base.Model.Unit, (adaptionsText == null) ? "na" : adaptionsText.TextContent.PlainText, base.Model.ResultName, "Messtechnik", logic.Lang);
            }
            else
            {
                Log.Warning("ZaehlerServiceDlgImpl.CreateFastaProtocol", "No FASTA available.");
            }
        }

        private void ButtonSelection(int buttonIdx)
        {
            isToleranzbuttonClicked = true;
            Log.Info("ZaehlerServiceDlgImpl.ButtonSelection()", "called");
            try
            {
                switch (buttonIdx)
                {
                    case 1:
                        toleranceQuestionResult = 1;
                        break;
                    case 2:
                        toleranceQuestionResult = 2;
                        break;
                }
                IsNextButtonEnabled();
            }
            catch (Exception exception)
            {
                Log.WarningException("ZaehlerServiceDlgImpl.ButtonSelection()", exception);
            }
        }
    }
}
