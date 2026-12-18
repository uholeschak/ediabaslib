using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SWTOnline
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://www.bmw.com/score")]
    public class typeSchemaVersionReference
    {
        private string refSchemaField;

        private string versionField;

        [XmlAttribute]
        public string refSchema
        {
            get
            {
                return refSchemaField;
            }
            set
            {
                refSchemaField = value;
            }
        }

        [XmlAttribute]
        public string version
        {
            get
            {
                return versionField;
            }
            set
            {
                versionField = value;
            }
        }

        public typeSchemaVersionReference()
        {
            refSchemaField = "fsc";
            versionField = "02.00.00";
        }
    }
}
