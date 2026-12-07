using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BMW.Rheingold.Module.ISTA
{
    internal class MeasurementViewProtocoller
    {
        private List<LocalizedText> protocollMeldung;

        private List<LocalizedText> protocollTitel;

        private List<LocalizedText> protocollWert;

        private readonly Dictionary<string, StringBuilder> journalMeldung;

        private readonly Dictionary<string, StringBuilder> journalTitel;

        private readonly Dictionary<string, StringBuilder> journalWert;

        private readonly int protokollZeilenMaximal;

        private readonly List<IEnumerable<MeasuringDisplayMetaData>> allMeasuringData;

        private readonly IDictionary<string, ITextLocator> protocolText;

        private readonly IList<string> lang;

        public IList<LocalizedText> MessageProtocoll => protocollMeldung;

        public IList<LocalizedText> ValueProtocoll => protocollWert;

        public IList<LocalizedText> Title => new List<LocalizedText>(journalTitel.Select((KeyValuePair<string, StringBuilder> x) => new LocalizedText(x.Value.ToString(), x.Key)));

        public MeasurementViewProtocoller(IDictionary<string, ITextLocator> protocolText, IList<string> lang)
        {
            this.lang = lang;
            journalMeldung = new Dictionary<string, StringBuilder>();
            this.lang.ForEach(delegate (string x)
            {
                journalMeldung.Add(x, new StringBuilder());
            });
            journalTitel = new Dictionary<string, StringBuilder>();
            this.lang.ForEach(delegate (string x)
            {
                journalTitel.Add(x, new StringBuilder());
            });
            journalWert = new Dictionary<string, StringBuilder>();
            this.lang.ForEach(delegate (string x)
            {
                journalWert.Add(x, new StringBuilder());
            });
            protocollMeldung = new List<LocalizedText>();
            protocollTitel = new List<LocalizedText>();
            protocollWert = new List<LocalizedText>();
            this.protocolText = protocolText;
            InitProtocol();
            allMeasuringData = new List<IEnumerable<MeasuringDisplayMetaData>>();
            protokollZeilenMaximal = ConfigSettings.getConfigint("BMW.Rheingold.Module.ISTA.MeasurementCount", 100);
        }

        private void Journalize(ITextContent locText, Dictionary<string, StringBuilder> journal)
        {
            try
            {
                lang.ForEach(delegate (string x)
                {
                    journal[x].Append(locText.GetTextForUI(lang).FirstOrDefault((LocalizedText y) => y.Language == x));
                });
            }
            catch (Exception exception)
            {
                Log.Warning("MeasurementViewProtocoller.Journalize()", "Text not found.");
                Log.WarningException("MeasurementViewProtocoller.Journalize()", exception);
            }
        }

        private void InitProtocol()
        {
            Journalize(protocolText["Title"].TextContent, journalTitel);
            Journalize(protocolText["Meldung"].TextContent, journalMeldung);
        }

        private void ProtocolMessage(TextContent titel, TextContent meldungsText, StringBuilder journalContent)
        {
            journalContent.Append(titel.PlainText);
            journalContent.Append(((TextContent)protocolText["Meldung2"].TextContent).PlainText);
            journalContent.Append(meldungsText.PlainText);
        }

        private void ProtocolUnit(string unit, StringBuilder journalContent)
        {
            journalContent.Append("<spe:ENTRY>");
            journalContent.Append(unit);
            journalContent.Append("</spe:ENTRY>");
        }

        private void ProtocolUnit(IEnumerable<MeasuringDisplayData> measuringData, StringBuilder journalContent)
        {
            journalContent.Append("<spe:ROW>");
            journalContent.Append("<spe:ENTRY>");
            journalContent.Append("Einheit:");
            journalContent.Append("</spe:ENTRY>");
            foreach (MeasuringDisplayData measuringDatum in measuringData)
            {
                ProtocolUnit(measuringDatum.Unit, journalContent);
            }
            journalContent.Append("</spe:ROW>");
        }

        private static void ProtocolHeader(LocalizedText graphText, StringBuilder journalContent)
        {
            journalContent.Append("<spe:ENTRY>");
            journalContent.Append(graphText.TextItem);
            journalContent.Append("</spe:ENTRY>");
        }

        private static void ProtocolValue(double value, StringBuilder journalContent)
        {
            journalContent.Append("<spe:ENTRY>");
            journalContent.Append(string.Format(CultureInfo.InvariantCulture, "{0:0.000}", value));
            journalContent.Append("</spe:ENTRY>");
        }

        private void ProtocolValueHeader(IEnumerable<MeasuringDisplayMetaData> measuringData, StringBuilder journalContent)
        {
            journalContent.Append("<spe:TEXTITEM xmlns:spe=\"http://bmw.com/2014/Spe_Text_2.0\"><spe:TABLE><spe:TGROUP><spe:THEAD><spe:HEADROW><spe:HEADENTRY>");
            journalContent.Append("Zeit");
            journalContent.Append("</spe:HEADENTRY>");
            foreach (MeasuringDisplayMetaData measuringDatum in measuringData)
            {
                ProtocolHeader(measuringDatum.Content, journalContent);
            }
            journalContent.Append("</spe:HEADROW></spe:THEAD><spe:TBODY>");
        }

        private void ProtocolHeader(MeasuringDisplayData graphTextList, StringBuilder journalContent)
        {
            journalContent.Append("<spe:HEADENTRY>");
            journalContent.Append(graphTextList.GraphTextContent.PlainText);
            journalContent.Append("</spe:HEADENTRY>");
        }

        private void ProtocolValues(IEnumerable<MeasuringDisplayMetaData> measuringData, StringBuilder journalContent)
        {
            journalContent.Append("<spe:ROW>");
            journalContent.Append("<spe:ENTRY>");
            journalContent.Append(measuringData.First().TimeOfRegistration.ToString("HH:mm:ss.ff"));
            journalContent.Append("</spe:ENTRY>");
            foreach (MeasuringDisplayMetaData measuringDatum in measuringData)
            {
                ProtocolValue(measuringDatum.Content.Value, journalContent);
                measuringDatum.Content.ResetChangedFlag();
            }
            journalContent.Append("</spe:ROW>");
        }

        public void ProtocolValuesFooter(IEnumerable<MeasuringDisplayData> measuringData)
        {
            if (!allMeasuringData.Any())
            {
                return;
            }
            foreach (KeyValuePair<string, StringBuilder> item in journalWert)
            {
                ProtocolUnit(measuringData, item.Value);
                item.Value.Append("</spe:TBODY></spe:TGROUP></spe:TABLE></spe:TEXTITEM>");
            }
            CreateMessageJournal();
            TextContent textContent = new TextContent(journalWert.Select((KeyValuePair<string, StringBuilder> x) => new LocalizedText(x.Value.ToString(), x.Key)).ToList());
            protocollWert = textContent.GetTextForUI(lang).ToList();
        }

        public void CreateMessageJournal()
        {
            TextContent textContent = new TextContent(journalMeldung.Select((KeyValuePair<string, StringBuilder> x) => new LocalizedText(x.Value.ToString(), x.Key)).ToList());
            protocollMeldung = textContent.TextLocalized.ToList();
        }

        public void ProtocolAllValues(TextContent title, TextContent meldungsText, StringBuilder journalContent)
        {
            if (allMeasuringData.Any())
            {
                ProtocolValueHeader(allMeasuringData.First(), journalContent);
            }
            foreach (IEnumerable<MeasuringDisplayMetaData> allMeasuringDatum in allMeasuringData)
            {
                ProtocolValues(allMeasuringDatum, journalContent);
            }
        }

        public void ResetAllMeasuringdata()
        {
            journalMeldung.Clear();
            protocollMeldung.Clear();
            journalWert.Clear();
            protocollWert.Clear();
            journalTitel.Clear();
            allMeasuringData.Clear();
        }

        private void SetMeasuringDataAsJournaled()
        {
            allMeasuringData.ForEach(delegate (IEnumerable<MeasuringDisplayMetaData> x)
            {
                x.ForEach(delegate (MeasuringDisplayMetaData y)
                {
                    y.Content.ResetChangedFlag();
                });
            });
        }

        public void ProtocolAllValues(TextContent titelTextList, TextContent meldungstextList, IEnumerable<MeasuringDisplayData> measuringData, bool onlyChangedValues = false)
        {
            CollectMeasuringData(measuringData, onlyChangedValues);
            foreach (KeyValuePair<string, StringBuilder> item in journalWert)
            {
                ProtocolAllValues(titelTextList, meldungstextList, item.Value);
            }
            SetMeasuringDataAsJournaled();
        }

        public void CollectMeasuringData(IEnumerable<MeasuringDisplayData> measuringData, bool onlyChangedValues = false)
        {
            for (int num = allMeasuringData.Count - protokollZeilenMaximal; num > 0; num--)
            {
                allMeasuringData.Remove(allMeasuringData.First());
            }
            List<MeasuringDisplayMetaData> list = new List<MeasuringDisplayMetaData>();
            if (measuringData.Any((MeasuringDisplayData x) => !onlyChangedValues || x.IsChanged))
            {
                foreach (MeasuringDisplayData measuringDatum in measuringData)
                {
                    MeasuringDisplayMetaData item = new MeasuringDisplayMetaData(measuringDatum);
                    list.Add(item);
                    measuringDatum.ResetChangedFlag();
                }
            }
            if (list.Any())
            {
                allMeasuringData.Add(list);
            }
        }

        public override string ToString()
        {
            if (protocollMeldung?.FirstOrDefault() != null)
            {
                return protocollMeldung.FirstOrDefault().TextItem;
            }
            return string.Empty;
        }
    }
}
