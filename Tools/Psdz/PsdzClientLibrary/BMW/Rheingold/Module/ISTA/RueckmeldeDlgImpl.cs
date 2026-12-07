using BMW.ISPI.IstaOperation.Contract.ServiceProgram;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Xml;
using PsdzClient;

namespace BMW.Rheingold.Module.ISTA
{
    internal class RueckmeldeDlgImpl : ServiceDlgImplBase<RueckmeldeDlgModel>
    {
        private readonly IProtocolBasic fasta;

        private IAction<IUiDialog> fastaUiDialog;

        private IMessageText fastaMsgTxt;

        private int rueckmeldeListSelectionIndex;

        private bool p_WeiterButtonEnabledStack;

        private bool display;

        private int result;

        private Dictionary<string, LocalizedText> fastaDcInstructionText;

        private ParameterContainer outParameter = new ParameterContainer();

        private Dictionary<string, string> programmingActions = new Dictionary<string, string>
    {
        { "Tausch", "2000080257559" },
        { "Tausch_Title", "2000080601892" }
    };

        public RueckmeldeDlgImpl(ParameterContainer inParam)
            : base(inParam)
        {
            fasta = RetrieveFasta(inParam);
            fastaDcInstructionText = new Dictionary<string, LocalizedText>();
            display = true;
            result = -1;
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            Log.Info("RueckmeldeDlgImpl.Invoke()", "called with parameter: {0}", inParam);
            SetUpInParameter(method, inParam);
            InitDialog(inParam, inoutParam);
            if (display)
            {
                WaitForContinue(-1);
            }
            FinishDialog(inoutParam);
        }

        protected override ParameterContainer AfterInvoke(string method)
        {
            return outParameter;
        }

        private void AddToFastaDcInstruction(IEnumerable<LocalizedText> locTexts)
        {
            foreach (LocalizedText locText in locTexts)
            {
                if (fastaDcInstructionText.ContainsKey(locText.Language))
                {
                    fastaDcInstructionText[locText.Language].TextItem += locText.TextItem;
                }
                else
                {
                    fastaDcInstructionText.Add(locText.Language, locText);
                }
            }
        }

        private string RemoveDiagcodeTag(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(text);
            XmlNode xmlNode = xmlDocument.SelectSingleNode("//DIV[span/span='DIAGCODE:']");
            if (xmlNode != null)
            {
                try
                {
                    xmlDocument.FirstChild.RemoveChild(xmlNode);
                    return xmlDocument.InnerXml;
                }
                catch (Exception)
                {
                    Log.Info("RueckmeldeDlgImpl.RemoveDiagcodeTag()", "Removing of not wanted diagnosiscode did not work.");
                    return text;
                }
            }
            return text;
        }

        public void InitDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            p_WeiterButtonEnabledStack = IsNextButtonEnabled();
            SetNextButtonEnabled(value: false);
            ITextLocator textLocator = inParam.getParameter("_Anfang", null) as ITextLocator;
            if (textLocator == null)
            {
                textLocator = inParam.getParameter("__Anfang", null) as ITextLocator;
            }
            ITextLocator textLocator2 = inParam.getParameter("_Ende", TextLocator.Empty) as ITextLocator;
            List<ITextLocator> list = inParam.getParameter("_Buttons", new List<ITextLocator>()) as List<ITextLocator>;
            List<ITextLocator> list2 = inParam.getParameter("_Diagnosekodes", new List<ITextLocator>()) as List<ITextLocator>;
            display = (bool)inParam.getParameter("Display", true);
            string methodName = inParam.getParameter("methodname") as string;
            if (fasta != null)
            {
                fastaUiDialog = fasta.CreateAndAddUiDialogFromServiceProgram("RueckmeldeDialog", methodName);
                fastaUiDialog.SpecialAction.Display = display;
            }
            else
            {
                Log.Error("RueckmeldeDialog.InitDialog", "FASTA 2 protocoling is not possible.");
            }
            TextContent textContent = ((textLocator != null) ? (textLocator.TextContent as TextContent) : null);
            TextContent textContent2 = ((textLocator2 != null) ? (textLocator2.TextContent as TextContent) : null);
            IList<LocalizedText> list3 = textContent?.GetTextForUI(logic.Lang);
            IList<LocalizedText> list4 = textContent2?.GetTextForUI(logic.Lang);
            base.Model.PrioText = RemoveDiagcodeTag(list3?[0].TextItem);
            base.Model.PostText = list4?[0].TextItem;
            if (list3 != null)
            {
                base.Model.Title = textContent.PlainText;
                if (fastaUiDialog != null)
                {
                    List<LocalizedText> list5 = new List<LocalizedText>();
                    list5.AddRange(list3);
                    fastaMsgTxt = fastaUiDialog.SpecialAction.CreateAndAddMessageText(list5);
                    AddToFastaDcInstruction(list3);
                }
                else
                {
                    Log.Error("RueckmeldeDialog.InitDialog", "FASTA 2 protocoling is not possible.");
                }
            }
            else
            {
                base.Model.Title = "RueckmeldeDialog";
            }
            try
            {
                if (list.Count == list2.Count)
                {
                    int num = 0;
                    ObservableCollection<RueckmeldeItem> observableCollection = new ObservableCollection<RueckmeldeItem>();
                    foreach (ITextLocator item2 in list)
                    {
                        ITextLocator textLocator3 = list2[num];
                        RueckmeldeItem item = new RueckmeldeItem();
                        item.Index = (num + 1).ToString(CultureInfo.InvariantCulture);
                        IList<LocalizedText> list6 = new List<LocalizedText>();
                        list6.AddRange(logic.Lang.Select((string x) => new LocalizedText(" -" + item.Index + "- ", x)));
                        IList<LocalizedText> list7;
                        if (string.IsNullOrEmpty(item2.TextContent?.PlainText))
                        {
                            list7 = new List<LocalizedText>();
                            list7.AddRange(logic.Lang.Select((string x) => new LocalizedText(string.Empty, x)));
                        }
                        else
                        {
                            list7 = item2.TextContent.GetTextForUI(logic.Lang);
                            list6 = ((TextContent)item2.TextContent).ConcatPlainText(list6, inFront: true).GetTextForUI(logic.Lang);
                        }
                        item.ButtonItem = list7[0].TextItem;
                        item.Diagnosekode = textLocator3.TextContent.PlainText;
                        observableCollection.Add(item);
                        num++;
                        if (fastaUiDialog != null)
                        {
                            list6.ForEach(delegate (LocalizedText x)
                            {
                                x.TextItem += item.Diagnosekode;
                            });
                            if (fastaMsgTxt == null)
                            {
                                fastaMsgTxt = fastaUiDialog.SpecialAction.CreateAndAddMessageText(list6);
                                AddToFastaDcInstruction(list6);
                            }
                            else
                            {
                                fastaMsgTxt.AddText(list6);
                                AddToFastaDcInstruction(list6);
                            }
                        }
                        else
                        {
                            Log.Error("RueckmeldeDialog.InitDialog", "FASTA 2 protocoling is not possible.");
                        }
                    }
                    if (observableCollection.Any())
                    {
                        base.Model.Items.AddRange(observableCollection);
                    }
                }
                else
                {
                    Log.Warning("RueckmeldeDialog.InitDialog()", "Count of buttons differs to count of diagcodes!!!");
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("RueckmeldeDialog.RueckmeldeDialog()", exception);
            }
            if (list4 != null)
            {
                if (fastaUiDialog != null)
                {
                    AddToFastaDcInstruction(list4);
                    if (fastaMsgTxt == null)
                    {
                        fastaMsgTxt = fastaUiDialog.SpecialAction.CreateAndAddMessageText(list4);
                    }
                    else
                    {
                        fastaMsgTxt.AddText(list4);
                    }
                }
                else
                {
                    Log.Error("RueckmeldeDialog.InitDialog", "FASTA 2 protocoling is not possible.");
                }
            }
            if (display)
            {
                if (base.Model.Items.Count == 1)
                {
                    SelectionDone(base.Model.Items.First());
                }
            }
            else
            {
                rueckmeldeListSelectionIndex = 1;
            }
        }

        public void FinishDialog(ParameterContainer inoutParam)
        {
            try
            {
                RueckmeldeItem rueckmeldeItem = null;
                if (rueckmeldeListSelectionIndex > 0 && rueckmeldeListSelectionIndex <= base.Model.Items.Count)
                {
                    rueckmeldeItem = base.Model.Items.SingleOrDefault((RueckmeldeItem obj) => obj.Index.Equals(rueckmeldeListSelectionIndex.ToString()));
                    result = rueckmeldeListSelectionIndex;
                }
                if (rueckmeldeItem != null && !string.IsNullOrEmpty(rueckmeldeItem.Diagnosekode))
                {
                    string diagCode = rueckmeldeItem.Diagnosekode.Replace("__", "_");
                    diagCode = diagCode.Replace("DIAGCODE:", string.Empty);
                    diagCode = diagCode.Trim();
                    if (fastaUiDialog != null)
                    {
                        List<LocalizedText> list = new List<LocalizedText>();
                        list.AddRange(logic.Lang.Select((string x) => new LocalizedText(diagCode, x)));
                        fastaUiDialog.SpecialAction.AddAnswer(list, null);
                    }
                    else
                    {
                        Log.Warning("RueckmeldeDialog.FinishDialog", "No FASTA available");
                    }
                    if (fasta != null)
                    {
                        fasta.CreateAndAddUiDiagnosis(LayoutGroup.X).SpecialAction.Add(diagCode, fastaDcInstructionText.Values);
                    }
                    else
                    {
                        Log.Warning("RueckmeldeDialog.FinishDialog", "No FASTA available");
                    }
                    if (logic.VecInfo != null)
                    {
                        logic.VecInfo.AddDiagCode(diagCode, null, FindIdentifierInfoObjStarted(), null);
                        if (display && logic.ProgrammingSessionDataContext?.EcuProgrammingInfos?.ECUsWithIndividualData != null)
                        {
                            ShowPopupMessageIfNeeded(diagCode);
                        }
                    }
                }
                outParameter.setParameter("Result", result);
                SetNextButtonEnabled(p_WeiterButtonEnabledStack);
                if (fastaUiDialog != null)
                {
                    fastaUiDialog.EndTime = DateTime.Now;
                }
                else
                {
                    Log.Error("RueckmeldeDialog.FinishDialog()", "FASTA 2 not available.");
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("RueckmeldeDialog.FinishDialog()", exception);
                if (fastaUiDialog != null)
                {
                    fastaUiDialog.SpecialAction.Result = ActionResult.Failure;
                }
                else
                {
                    Log.Error("RueckmeldeDialog.FinishDialog()", "FASTA 2 not available.");
                }
            }
        }

        public void WaitForContinue(int timeout)
        {
            try
            {
                DisplayWaitCursor(value: false);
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
                        Log.Info("RueckmeldeDialog.WaitOnUserInteraction()", "Selected item index: {0}", serviceProgramButtonSelectionAction.SelectedIndex);
                        SelectItemByIndex(serviceProgramButtonSelectionAction.SelectedIndex);
                    }
                }
                Log.Info("RueckmeldeDialog.WaitOnUserInteraction()", "Navigation action: {0}", serviceProgramNavigationAction.NavigationAction);
            }
            catch (Exception exception)
            {
                Log.WarningException("RueckmeldeDialog.WaitForContinue()", exception);
            }
        }

        private void ShowPopupMessageIfNeeded(string diagCode)
        {
            //[-] IEnumerable<Tuple<string, string, string>> linkedInfoToValidateIfProgrammingActionRequired = DatabaseProviderFactory.Instance.GetLinkedInfoToValidateIfProgrammingActionRequired(diagCode);
            //[+] IEnumerable<Tuple<string, string, string>> linkedInfoToValidateIfProgrammingActionRequired = ClientContext.GetDatabase(logic.VecInfo)?.GetLinkedInfoToValidateIfProgrammingActionRequired(diagCode);
            IEnumerable<Tuple<string, string, string>> linkedInfoToValidateIfProgrammingActionRequired = ClientContext.GetDatabase(logic.VecInfo)?.GetLinkedInfoToValidateIfProgrammingActionRequired(diagCode);
            if (!linkedInfoToValidateIfProgrammingActionRequired.Any())
            {
                return;
            }
            foreach (IEcuProgrammingInfoData eCUsWithIndividualDatum in logic.ProgrammingSessionDataContext.EcuProgrammingInfos.ECUsWithIndividualData)
            {
                if (eCUsWithIndividualDatum.Ecu.StatusInfo == null || !eCUsWithIndividualDatum.Ecu.StatusInfo.HasIndividualData)
                {
                    continue;
                }
                foreach (Tuple<string, string, string> item in linkedInfoToValidateIfProgrammingActionRequired)
                {
                    if (item.Item1 == null && item.Item2 == null && item.Item3 == null)
                    {
                        Log.Warning(Log.CurrentMethod(), "No linked information found! There might be an issue with query or data.");
                    }
                    else if ((item.Item1 == null || item.Item1.Equals(eCUsWithIndividualDatum.Ecu.ECU_GRUPPE, StringComparison.InvariantCultureIgnoreCase)) && (item.Item2 == null || item.Item2.Equals(eCUsWithIndividualDatum.Ecu.VARIANTE, StringComparison.InvariantCultureIgnoreCase)) && (item.Item3 == null || item.Item3.Equals(eCUsWithIndividualDatum.Ecu.ProgrammingVariantName, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        ITextLocator textLocator = __Text(programmingActions["Tausch"]);
                        ITextLocator textLocator2 = __Text(programmingActions["Tausch_Title"]);
                        ShowQuestionPopup(buttonTexts: new ITextContent[3]
                        {
                        null,
                        new TextContent(new FormatedData("#Button.OK").Localize()),
                        null
                        }, title: textLocator2.TextContent, question: textLocator.TextContent, size: 1);
                        return;
                    }
                }
            }
        }

        private void SelectionDone(RueckmeldeItem item)
        {
            try
            {
                if (item != null)
                {
                    SelectItemByIndex(int.Parse(item.Index));
                    rueckmeldeListSelectionIndex = int.Parse(item.Index);
                    SetNextButtonEnabled(value: true);
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("RueckmeldeDialog.SelectionDone()", exception);
            }
        }

        private void SelectItemByIndex(int index)
        {
            foreach (RueckmeldeItem item in base.Model.Items)
            {
                try
                {
                    if (int.Parse(item.Index) == index)
                    {
                        item.IsSelected = true;
                    }
                    else
                    {
                        item.IsSelected = false;
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("RueckmeldeDialog.SelectItemByIndex()", exception);
                }
            }
            rueckmeldeListSelectionIndex = index;
            SetNextButtonEnabled(value: true);
        }

        private void SetUpInParameter(string method, ParameterContainer inParam)
        {
            inParam.setParameter("methodname", method);
            List<ITextLocator> list = new List<ITextLocator>();
            List<ITextLocator> list2 = new List<ITextLocator>();
            switch (method)
            {
                case "Maximal_6_Diagnosekodes":
                    {
                        object parameter2 = inParam.getParameter("_1er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as ITextLocator);
                            parameter2 = inParam.getParameter("_1er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        parameter2 = inParam.getParameter("_2er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as TextLocator);
                            parameter2 = inParam.getParameter("_2er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        parameter2 = inParam.getParameter("_3er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as TextLocator);
                            parameter2 = inParam.getParameter("_3er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        parameter2 = inParam.getParameter("_4er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as TextLocator);
                            parameter2 = inParam.getParameter("_4er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        parameter2 = inParam.getParameter("_5er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as TextLocator);
                            parameter2 = inParam.getParameter("_5er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        parameter2 = inParam.getParameter("_6er_Button", null);
                        if (parameter2 is TextLocator)
                        {
                            list.Add(parameter2 as TextLocator);
                            parameter2 = inParam.getParameter("_6er_Diagnosekode", null);
                            if (parameter2 is TextLocator)
                            {
                                list2.Add(parameter2 as TextLocator);
                            }
                            else
                            {
                                list2.Add(new TextLocator());
                            }
                        }
                        inParam.setParameter("_Buttons", list);
                        inParam.setParameter("_Diagnosekodes", list2);
                        break;
                    }
                case "Maximal_12_Diagnosekodes":
                    {
                        for (int i = 1; i <= 12; i++)
                        {
                            string name = $"_{i:00}_Text";
                            string name2 = $"_{i:00}_Diagnosekode";
                            object parameter = inParam.getParameter(name, null);
                            if (parameter is TextLocator)
                            {
                                list.Add(parameter as ITextLocator);
                                parameter = inParam.getParameter(name2, null);
                                if (parameter is TextLocator)
                                {
                                    list2.Add(parameter as TextLocator);
                                }
                                else
                                {
                                    list2.Add(new TextLocator());
                                }
                            }
                        }
                        inParam.setParameter("_Buttons", list);
                        inParam.setParameter("_Diagnosekodes", list2);
                        break;
                    }
                default:
                    throw new ServiceDialogMethodUnsupportedException();
            }
        }
    }
}
