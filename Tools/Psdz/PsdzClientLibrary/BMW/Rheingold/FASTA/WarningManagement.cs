using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using BMW.Rheingold.FASTA.Scheme2;

namespace BMW.Rheingold.FASTA;

public class WarningManagement
{
    private static int substituionIndex;

    private readonly Regex regExMarker = new Regex("^invalid\\d+$");

    private readonly List<Warning> warnings;

    public ICollection<HeaderTypeSessionInfoWarning> FastaWarningList { get; set; }

    public ICollection<Warning> Warnings => warnings;

    public WarningManagement(ICollection<HeaderTypeSessionInfoWarning> fastaWarningList)
    {
        warnings = new List<Warning>();
        FastaWarningList = fastaWarningList;
    }

    public void AddXlinkToWarnings(XmlDocument fastaXmlDocument)
    {
        XmlNodeList xmlNodeList = fastaXmlDocument.SelectNodes("/SessionData/Protocol//*[starts-with(., 'invalid')] | /SessionData/Protocol//@*[starts-with(.,'invalid')]");
        XmlNode xmlNode = null;
        if (xmlNodeList == null)
        {
            return;
        }
        foreach (XmlNode item in xmlNodeList)
        {
            if (xmlNode == null)
            {
                xmlNode = GetWarningList(fastaXmlDocument);
            }
            if (xmlNode == null)
            {
                Log.Error("WarningManagement.AddXlinkToWarnings()", "No warninglist found although invalid content exists.");
                break;
            }
            string[] array = item.InnerText.Split(':');
            if (array.Length != 0 && regExMarker.IsMatch(array[0]))
            {
                XmlNode xmlNode3 = xmlNode.SelectSingleNode($"Warning[starts-with(SubstituteValue,'{array[0]}')]");
                if (xmlNode3 != null)
                {
                    string xPathToNode = GetXPathToNode(item);
                    XmlAttribute xmlAttribute = fastaXmlDocument.CreateAttribute("XLink");
                    xmlAttribute.Value = xPathToNode;
                    xmlNode3.Attributes?.Append(xmlAttribute);
                    item.InnerXml = "invalid";
                    xmlNode3.SelectSingleNode("SubstituteValue").InnerXml = "invalid";
                    XmlNode xmlNode4 = xmlNode3.SelectSingleNode("OriginalValue");
                    string innerXml = xmlNode4.InnerXml;
                    xmlNode4.InnerXml = string.Empty;
                    xmlNode4.AppendChild(fastaXmlDocument.CreateCDataSection(innerXml));
                }
                else
                {
                    Log.Info("WarningManagement.AddXlinkToWarnings()", "No warninglistentry found although invalid content exists.");
                }
            }
        }
    }

    public void CreateAndAddToJournal(string original, string text, string category, string substitueValue, string source = null)
    {
        Warning warning = new Warning(category, text);
        warning.OriginaValue = original;
        warning.SubstituteValue = null;
        warning.Source = source;
        FastaWarningList.Add(new HeaderTypeSessionInfoWarning
        {
            Category = category,
            OriginalValue = original,
            Text = text,
            Source = source,
            SubstituteValue = null,
            XLink = null
        });
    }

    public Warning CreateAndAddWarningWithSubstitutionValue(string original, string text, string category, string source = null)
    {
        Warning warning = CreateWarning(original, text, category, source);
        Warnings.Add(warning);
        return warning;
    }

    public Warning CreateAndAddWarning(string text, string category, string source)
    {
        Warning warning = new Warning(category, text);
        warning.Source = source;
        Warnings.Add(warning);
        return warning;
    }

    public Warning CreateWarning(string original, string text, string category, string source = null)
    {
        string substituteValue = NextSubstitutionValue();
        Warning result = new Warning(category, text);
        result.OriginaValue = original;
        result.SubstituteValue = substituteValue;
        result.Source = source;
        return result;
    }

    public void FillFastaWarningList()
    {
        if (FastaWarningList != null)
        {
            FastaWarningList.AddRange(Warnings.Select((Warning x) => new HeaderTypeSessionInfoWarning
            {
                Category = x.Category,
                OriginalValue = x.OriginaValue,
                Text = x.Text,
                Source = x.Source,
                SubstituteValue = x.SubstituteValue,
                XLink = null
            }));
            Warnings.Clear();
        }
        else if (Warnings.Any())
        {
            Log.Error("FastaProtocoler.FillFastaWarningList", "The warninglistreference is null but there are warnings wanted to be journalized.");
        }
    }

    public string GetXPathToNode(XmlNode node)
    {
        if (node.NodeType == XmlNodeType.Attribute)
        {
            return $"{GetXPathToNode(((XmlAttribute)node).OwnerElement)}/@{node.Name}";
        }
        if (node.ParentNode == null)
        {
            return "";
        }
        int num = 1;
        for (XmlNode previousSibling = node.PreviousSibling; previousSibling != null; previousSibling = previousSibling.PreviousSibling)
        {
            if (previousSibling.Name == node.Name)
            {
                num++;
            }
        }
        return $"{GetXPathToNode(node.ParentNode)}/{node.Name}[{num}]";
    }

    public bool HasIllegalXMLChar(string str)
    {
        bool flag = false;
        if (!string.IsNullOrEmpty(str))
        {
            flag = true;
            foreach (char c in str)
            {
                flag &= IsLegalXMLChar(c);
                if (!flag)
                {
                    break;
                }
            }
        }
        return !flag;
    }

    public bool IsLegalXMLChar(char c)
    {
        if (c != '\t' && c != '\n' && c != '\r' && (c < ' ' || c > '\ud7ff') && (c < '\ue000' || c > '\ufffd'))
        {
            if (c >= 65536)
            {
                return c <= 1114111;
            }
            return false;
        }
        return true;
    }

    public static void ResetWarningManagement()
    {
        substituionIndex = 0;
    }

    public string WrapInCData(string text)
    {
        return $"<![CDATA[{text}]]>";
    }

    private XmlNode GetWarningList(XmlDocument xDoc)
    {
        return xDoc.SelectSingleNode("/SessionData/Header/SessionInfo/WarningList");
    }

    private static string NextSubstitutionValue()
    {
        return $"invalid{++substituionIndex}";
    }
}
