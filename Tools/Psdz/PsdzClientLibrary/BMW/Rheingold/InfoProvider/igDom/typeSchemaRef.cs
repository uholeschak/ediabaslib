using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.igDom
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    public class typeSchemaRef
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

        public typeSchemaRef()
        {
            refSchemaField = "igDomService";
            versionField = "05.00";
        }
    }
}
