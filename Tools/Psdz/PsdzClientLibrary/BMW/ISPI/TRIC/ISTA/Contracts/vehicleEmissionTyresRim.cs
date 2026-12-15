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
    public class vehicleEmissionTyresRim
    {
        private string tyresDimAxfField;

        private string tyresDimAxrField;

        private string rimDimAxfField;

        private string rimDimAxrField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string tyresDimAxf
        {
            get
            {
                return tyresDimAxfField;
            }
            set
            {
                tyresDimAxfField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string tyresDimAxr
        {
            get
            {
                return tyresDimAxrField;
            }
            set
            {
                tyresDimAxrField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string rimDimAxf
        {
            get
            {
                return rimDimAxfField;
            }
            set
            {
                rimDimAxfField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string rimDimAxr
        {
            get
            {
                return rimDimAxrField;
            }
            set
            {
                rimDimAxrField = value;
            }
        }
    }
}
