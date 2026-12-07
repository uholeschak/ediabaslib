using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace BMW.Rheingold.Module.ISTA
{
    internal abstract class MesswertanzeigeImpl<TModel> : ServiceDlgImplBase<TModel> where TModel : MesswertanzeigeModel, new()
    {
        private MeasurementViewProtocoller measurementViewProtocoller;

        private bool alreadyFired;

        private bool dialogAngezeigt;

        private int digitsAfterComma;

        protected ParameterContainer fastaParameter = new ParameterContainer();

        private int mgAnzahl;

        private ParameterContainer outParameter = new ParameterContainer();

        protected int protocoll;

        private int protokollGesamtZaehler;

        private ScreenMode? screenmode;

        private int timeOut;

        private TextContent meldungstextList;

        private TextContent titelTextList;

        private DateTime startTime;

        protected abstract string KindOfDialog { get; }

        public virtual int Angle => 0;

        protected MesswertanzeigeImpl(ParameterContainer inParam)
            : base(inParam)
        {
            timeOut = 0;
            protocoll = -1;
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            Dictionary<string, ITextLocator> dictionary = new Dictionary<string, ITextLocator>();
            dictionary.Add("Title", __Text("66433251723"));
            dictionary.Add("Meldung", __Text("66433251723"));
            dictionary.Add("Meldung2", __Text("66432343179"));
            dictionary.Add("Wert", __Text("66433251723"));
            if (measurementViewProtocoller == null)
            {
                startTime = DateTime.Now;
                measurementViewProtocoller = new MeasurementViewProtocoller(dictionary, logic.Lang);
            }
            if (!screenmode.HasValue)
            {
                screenmode = GetScreenMode();
            }
            meldungstextList = (TextContent)((ITextLocator)inParam.getParameter("Meldungstext", TextLocator.Empty)).TextContent;
            titelTextList = (TextContent)((ITextLocator)inParam.getParameter("Titel", TextLocator.Empty)).TextContent;
            IProtocolBasic protocolBasic = RetrieveFasta(inParam);
            if (method.StartsWith("Messwert", StringComparison.Ordinal))
            {
                mgAnzahl = MeasurevalueHAmountOfParams(method);
                base.Model.Title = titelTextList.PlainText;
                base.Model.Meldungstext = meldungstextList.GetTextForUI(logic.Lang)[0].TextItem;
                base.Model.TitleText = titelTextList.GetTextForUI(logic.Lang)[0].TextItem;
                if (mgAnzahl != base.Model.MeasuringData.Count)
                {
                    InitializeParams(inParam, inoutParam);
                }
                else
                {
                    UpdateMeasureValues(inParam);
                }
                base.Model.IsRightLegendVisible = base.Model.MeasuringData.Count > 5;
                if (!dialogAngezeigt)
                {
                    NavigateTo(base.Model);
                    SetNextButtonEnabled(value: true);
                    dialogAngezeigt = true;
                }
                if (base.Model is MesswertanzeigeVerticalModel && mgAnzahl >= 6)
                {
                    SetScreenMode(ScreenMode.TestModulTabFullScreen);
                }
                if (screenmode == ScreenMode.TestModulTabFullScreen)
                {
                    SetDisplayWidth(setWide: true);
                }
                else
                {
                    SetDisplayWidth(setWide: false);
                }
                outParam.setParameter("Quit", WaitForContinue(parentTab, timeOut));
                return;
            }
            if (method.Equals("Dialog_Ausblenden"))
            {
                MeasurementEnd();
                if (protocolBasic != null)
                {
                    if (protocoll == 0)
                    {
                        measurementViewProtocoller.CreateMessageJournal();
                    }
                    IAction<IUiDialog> action = protocolBasic.CreateAndAddUiDialogFromServiceProgram(KindOfDialog, method);
                    action.SpecialAction.CreateAndAddMessageText(meldungstextList.GetTextForUI(logic.Lang));
                    action.SpecialAction.SetTitle(titelTextList.GetTextForUI(logic.Lang));
                    action.StartTime = startTime;
                    if (protocoll != 0)
                    {
                        action.SpecialAction.AddAnswer(measurementViewProtocoller.ValueProtocoll, null);
                    }
                }
                else
                {
                    Log.Warning("Messwertanzeige.Invoke()", "No FASTA available.");
                }
                SetDisplayWidth(setWide: false);
                Hide(outParam);
                return;
            }
            if (protocolBasic != null)
            {
                IAction<IUiDialog> action2 = protocolBasic.CreateAndAddUiDialogFromServiceProgram(KindOfDialog, method);
                List<LocalizedText> list = new List<LocalizedText>();
                list.AddRange(logic.Lang.Select((string x) => new LocalizedText("n/a", x)));
                action2.SpecialAction.CreateAndAddMessageText(list);
            }
            else
            {
                Log.Warning("Messwertanzeige.Invoke()", "No FASTA available.");
            }
            Log.Error("Messwertanzeige.Invoke()", "Unsupported method {0} will be ignored.", method);
        }

        public ParameterContainer FinishDialog(ParameterContainer inoutParam)
        {
            return outParameter;
        }

        public void InitDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
        }

        public bool WaitForContinue(IModuleExecutionParent parent, int timeout)
        {
            bool flag = false;
            try
            {
                flag = WaitForContinueButton(timeout);
                if (flag)
                {
                    alreadyFired = true;
                    SetNextButtonEnabled(value: false);
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("StaticMessageServiceDlg.WaitForContinue()", exception);
            }
            if (!flag)
            {
                return alreadyFired;
            }
            return true;
        }

        private void SetDisplayWidth(bool setWide)
        {
        }

        public void InitializeParams(ParameterContainer inParameters, ParameterContainer outParameters)
        {
            outParameter = outParameters;
            Initialize(inParameters);
        }

        private void Hide(ParameterContainer outParam)
        {
            dialogAngezeigt = false;
            alreadyFired = false;
            if (parentTab != null)
            {
                if (screenmode.HasValue)
                {
                    SetScreenMode(screenmode.Value);
                }
                else
                {
                    Log.Error("MesswertanzeigeImpl.Hide()", "Screenmode has no value.");
                }
            }
            ProtocolEnd();
            screenmode = null;
        }

        public static int MeasurevalueHAmountOfParams(string calledMethod)
        {
            int result = 0;
            if (calledMethod.StartsWith("Messwert", StringComparison.Ordinal))
            {
                Match match = new Regex("\\d+$").Match(calledMethod);
                if (match.Success)
                {
                    result = int.Parse(match.Value);
                }
            }
            return result;
        }

        private void ProtocolValues(bool onlyChangedValues = false)
        {
            measurementViewProtocoller.CollectMeasuringData(base.Model.MeasuringData, onlyChangedValues);
        }

        private void ProtocolValuesFooter()
        {
            measurementViewProtocoller.ProtocolValuesFooter(base.Model.MeasuringData);
        }

        private void Protocoll()
        {
            protokollGesamtZaehler++;
            switch (protocoll)
            {
                case -3:
                    ProtocolValues(onlyChangedValues: true);
                    break;
                case -2:
                    if (protokollGesamtZaehler == 1)
                    {
                        ProtocolValues();
                    }
                    break;
                default:
                    if (protokollGesamtZaehler % protocoll == 0)
                    {
                        ProtocolValues();
                    }
                    break;
                case -1:
                case 0:
                    break;
            }
        }

        private void MeasurementEnd()
        {
            if (protocoll != 0)
            {
                measurementViewProtocoller.ProtocolAllValues(titelTextList, meldungstextList, base.Model.MeasuringData, protocoll == -3);
                ProtocolValuesFooter();
            }
            Log.Info("Messertanzeige_H.ProtocollEnd()", "Meldungsprotocoll: {0}", measurementViewProtocoller.MessageProtocoll);
            Log.Info("Messertanzeige_H.ProtocollEnd()", "Valueprotocoll: {0}", measurementViewProtocoller.ValueProtocoll);
        }

        private void ProtocolEnd()
        {
            protokollGesamtZaehler = 0;
            measurementViewProtocoller.ResetAllMeasuringdata();
            measurementViewProtocoller = null;
            mgAnzahl = 0;
        }

        private void Initialize(ParameterContainer inParameters)
        {
            if (inParameters == null)
            {
                return;
            }
            timeOut = (int)inParameters.getParameter("Timeout", 0);
            protocoll = (int)inParameters.getParameter("Protokoll", -1);
            object parameter = inParameters.getParameter("Graph_Min");
            if (parameter != null)
            {
                try
                {
                    base.Model.GraphData.Min = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception);
                    base.Model.GraphData.Min = double.NaN;
                }
            }
            parameter = inParameters.getParameter("Graph_Max");
            if (parameter != null)
            {
                try
                {
                    base.Model.GraphData.Max = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception2)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception2);
                    base.Model.GraphData.Max = double.NaN;
                }
            }
            parameter = inParameters.getParameter("Graph_Min_Limit");
            if (parameter != null)
            {
                try
                {
                    base.Model.GraphData.MinLimit = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception3)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception3);
                    base.Model.GraphData.MinLimit = double.NaN;
                }
            }
            else
            {
                base.Model.GraphData.MinLimit = base.Model.GraphData.Min;
            }
            parameter = inParameters.getParameter("Graph_Max_Limit");
            if (parameter != null)
            {
                try
                {
                    base.Model.GraphData.MaxLimit = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception4)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception4);
                    base.Model.GraphData.MaxLimit = double.NaN;
                }
            }
            else
            {
                base.Model.GraphData.MaxLimit = base.Model.GraphData.Max;
            }
            parameter = inParameters.getParameter("Graph_Einheit");
            if (parameter != null)
            {
                try
                {
                    base.Model.GraphData.Unit = (string)Convert.ChangeType(parameter, typeof(string), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception5)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception5);
                    base.Model.GraphData.Unit = string.Empty;
                }
            }
            parameter = inParameters.getParameter("Nachkommastellen");
            if (parameter != null)
            {
                try
                {
                    digitsAfterComma = (int)Convert.ChangeType(parameter, typeof(int), CultureInfo.InvariantCulture);
                }
                catch (InvalidCastException exception6)
                {
                    Log.ErrorException("Messwertanzeige.Initialize()", exception6);
                    digitsAfterComma = 0;
                }
            }
            base.Model.MeasuringData.Clear();
            ReadMeasurmentValues(inParameters);
            Protocoll();
        }

        private void ReadMeasurmentValues(ParameterContainer inParameters)
        {
            int i;
            for (i = 1; i < mgAnzahl + 1; i++)
            {
                string name = string.Format(CultureInfo.InvariantCulture, "Graph_{0:00}_Text", i);
                TextContent textContent = (TextContent)((ITextLocator)inParameters.getParameter(name, TextLocator.Empty)).TextContent;
                if (base.Model is MesswertanzeigeVerticalModel)
                {
                    textContent = new TextContent(i.ToString());
                }
                if (string.IsNullOrEmpty(textContent.PlainText))
                {
                    name = string.Format(CultureInfo.InvariantCulture, "M{0:00}_Name", i);
                    textContent = (TextContent)((ITextLocator)inParameters.getParameter(name, TextLocator.Empty)).TextContent;
                }
                IList<LocalizedText> textForUI = textContent.GetTextForUI(logic.Lang);
                object parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Min", i));
                if (parameter != null)
                {
                    double min = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                    base.Model.GraphData.Min = min;
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Max", i));
                if (parameter != null)
                {
                    double max = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                    base.Model.GraphData.Max = max;
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Limit_Min", i));
                if (parameter != null)
                {
                    double? num = (double?)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                    base.Model.GraphData.MinLimit = num ?? double.NaN;
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Limit_Max", i));
                if (parameter != null)
                {
                    double? num2 = (double?)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                    base.Model.GraphData.MaxLimit = num2 ?? double.NaN;
                }
                object parameter2 = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "Graph_{0:00}_Wert", i), 0.0);
                double value;
                try
                {
                    value = (double)Convert.ChangeType(parameter2, typeof(double), CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    Log.Error("Messwertanzeige.ReadMeasurmentValues()", "Failed to convert \"{0}\" to double. Using value 0 instead. {1}", parameter2, ex.ToString());
                    value = 0.0;
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Wert", i));
                if (parameter != null)
                {
                    value = (double)Convert.ChangeType(parameter, typeof(double), CultureInfo.InvariantCulture);
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Einheit", i));
                if (parameter != null)
                {
                    ITextLocator textLocator = (ITextLocator)parameter;
                    base.Model.GraphData.Unit = textLocator.TextContent.PlainText;
                }
                else
                {
                    ITextLocator textLocator = TextLocator.Empty;
                }
                parameter = inParameters.getParameter(string.Format(CultureInfo.InvariantCulture, "M{0:00}_Nachkomma", i));
                if (parameter != null)
                {
                    int num3 = (int)Convert.ChangeType(parameter, typeof(int), CultureInfo.InvariantCulture);
                    digitsAfterComma = num3;
                }
                MeasuringDisplayData measuringDisplayData = base.Model.MeasuringData.FirstOrDefault((MeasuringDisplayData item) => item.Id == i);
                if (measuringDisplayData == null)
                {
                    measuringDisplayData = new MeasuringDisplayData(i);
                    base.Model.MeasuringData.Add(measuringDisplayData);
                }
                measuringDisplayData.GraphTextList = textForUI;
                measuringDisplayData.GraphTextContent = textContent;
                measuringDisplayData.GraphText = ((textForUI != null && textForUI.Any()) ? textForUI[0].TextItem : null);
                measuringDisplayData.AmountOfDigitsAfterCommata = digitsAfterComma;
                measuringDisplayData.Unit = base.Model.GraphData.Unit;
                measuringDisplayData.Max = base.Model.GraphData.Max;
                measuringDisplayData.Min = base.Model.GraphData.Min;
                measuringDisplayData.MaxLimit = base.Model.GraphData.MaxLimit;
                measuringDisplayData.MinLimit = base.Model.GraphData.MinLimit;
                measuringDisplayData.Value = value;
            }
        }

        private void UpdateMeasureValues(ParameterContainer inParameters)
        {
            ReadMeasurmentValues(inParameters);
            Protocoll();
        }
    }
}
