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
    public class vehicleEmissionNEFZ
    {
        private string co2INNField;

        private string co2AUSSField;

        private string co2CombField;

        private string fcUrbanField;

        private string fcExUrbanField;

        private string fcCombField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Co2INN
        {
            get
            {
                return co2INNField;
            }
            set
            {
                co2INNField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Co2AUSS
        {
            get
            {
                return co2AUSSField;
            }
            set
            {
                co2AUSSField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Co2Comb
        {
            get
            {
                return co2CombField;
            }
            set
            {
                co2CombField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string fcUrban
        {
            get
            {
                return fcUrbanField;
            }
            set
            {
                fcUrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string fcExUrban
        {
            get
            {
                return fcExUrbanField;
            }
            set
            {
                fcExUrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string fcComb
        {
            get
            {
                return fcCombField;
            }
            set
            {
                fcCombField = value;
            }
        }
    }
}
