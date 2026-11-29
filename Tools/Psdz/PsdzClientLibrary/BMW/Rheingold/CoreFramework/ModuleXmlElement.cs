using System;
using BMW.Rheingold.CoreFramework.Module;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.XPath;

namespace BMW.Rheingold.CoreFramework
{
    public class ModuleXmlElement : IXmlElement
    {
        private readonly XElement element;

        public ModuleXmlElement(XElement xmlDoc)
        {
            element = xmlDoc;
        }

        public IXmlElement SelectElement(string xpath)
        {
            XElement xElement = element.XPathSelectElement(xpath);
            if (xElement != null)
            {
                return new ModuleXmlElement(xElement);
            }
            return null;
        }

        public IEnumerable<IXmlElement> SelectElements(string xpath)
        {
            IList<IXmlElement> list = new List<IXmlElement>();
            IEnumerable<XElement> enumerable = element.XPathSelectElements(xpath);
            if (!enumerable.Any())
            {
                return list;
            }
            foreach (XElement item in enumerable)
            {
                list.Add(new ModuleXmlElement(item));
            }
            return list;
        }

        public string GetValue(string xpath)
        {
            string result = null;
            try
            {
                if (element.XPathEvaluate(xpath) is IEnumerable<object> source)
                {
                    object obj = source.First();
                    XElement obj2 = obj as XElement;
                    result = obj2?.Value;
                    if (obj2 == null)
                    {
                        result = (obj as XAttribute)?.Value;
                    }
                }
                else
                {
                    Log.Warning("ModuleXmlElement.GetValue()", "Returned value for the XPath expression: {0} is null.", xpath);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Log.Warning("ModuleXmlElement.GetValue()", "Exception occurred: {0}", ex);
            }
            return result;
        }

        public override string ToString()
        {
            return element.ToString();
        }
    }
}
