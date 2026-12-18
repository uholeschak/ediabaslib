using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SWTOnline
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [XmlType(AnonymousType = true, Namespace = "http://www.bmw.com/score")]
    public enum typeErrorErrorCategory
    {
        FATAL,
        REJECT,
        INFO
    }
}
