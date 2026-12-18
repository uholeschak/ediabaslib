using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SWTOnlineV301
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.8.3752.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://www.bmw.com/score")]
    public class certType
    {
        private string codeField;

        private string serialField;

        private string valueField;

        [XmlAttribute]
        public string code
        {
            get
            {
                return codeField;
            }
            set
            {
                codeField = value;
            }
        }

        [XmlAttribute]
        public string serial
        {
            get
            {
                return serialField;
            }
            set
            {
                serialField = value;
            }
        }

        [XmlText]
        public string Value
        {
            get
            {
                return valueField;
            }
            set
            {
                valueField = value;
            }
        }
    }
}
