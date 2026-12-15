using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace BMW.ISPI.TRIC.ISTA.Contracts
{
    [Serializable]
    [GeneratedCode("xsd", "4.8.3928.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class vehicleEmissionRollFriction
    {
        private string resClass1fField;

        private string resEffClass1fField;

        private string resClass1rField;

        private string resEffClass1rField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string resClass1f
        {
            get
            {
                return resClass1fField;
            }
            set
            {
                resClass1fField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string resEffClass1f
        {
            get
            {
                return resEffClass1fField;
            }
            set
            {
                resEffClass1fField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string resClass1r
        {
            get
            {
                return resClass1rField;
            }
            set
            {
                resClass1rField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string resEffClass1r
        {
            get
            {
                return resEffClass1rField;
            }
            set
            {
                resEffClass1rField = value;
            }
        }
    }
}
