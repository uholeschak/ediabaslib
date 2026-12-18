using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider.SWT
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://bmw.com/Rheingold/SWT")]
    public class FscType : IFscType
    {
        private string codeField;

        private string idField;

        private string valueField;

        [XmlAttribute]
        public string Code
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
        public string Id
        {
            get
            {
                return idField;
            }
            set
            {
                idField = value;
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

        public byte[] GetBinaryValue()
        {
            if (Value != null)
            {
                if ("Base64".Equals(Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Base64.FromBase64String(Value);
                }
                if ("Base32".Equals(Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Base32.FromBase32String(Value);
                }
                Log.Warning("FscType.GetBinaryValue()", "found unsupported encoding type: {0}", Code);
            }
            else
            {
                Log.Warning("FscType.GetBinaryValue()", "no FSC value found");
            }
            return null;
        }
    }
}
