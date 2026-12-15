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
    public class vehicleEmissionRollResistTerms
    {
        private string roadLoadCoeffF0Field;

        private string roadLoadCoeffF1Field;

        private string roadLoadCoeffF2Field;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string roadLoadCoeffF0
        {
            get
            {
                return roadLoadCoeffF0Field;
            }
            set
            {
                roadLoadCoeffF0Field = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string roadLoadCoeffF1
        {
            get
            {
                return roadLoadCoeffF1Field;
            }
            set
            {
                roadLoadCoeffF1Field = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string roadLoadCoeffF2
        {
            get
            {
                return roadLoadCoeffF2Field;
            }
            set
            {
                roadLoadCoeffF2Field = value;
            }
        }
    }
}
