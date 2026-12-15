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
    public class vehicleEmissionNEDC
    {
        private string nCo2UrbanField;

        private string nfcUrbanField;

        private string nCo2ExUrbanField;

        private string nfcExUrbanField;

        private string nCo2CombField;

        private string nfcCombField;

        private string nCo2wCombField;

        private string nfcwCombField;

        private string necField;

        private string nerField;

        private string nDeviationField;

        private string nVerificationField;

        private string nemSavField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NCo2Urban
        {
            get
            {
                return nCo2UrbanField;
            }
            set
            {
                nCo2UrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NfcUrban
        {
            get
            {
                return nfcUrbanField;
            }
            set
            {
                nfcUrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NCo2ExUrban
        {
            get
            {
                return nCo2ExUrbanField;
            }
            set
            {
                nCo2ExUrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NfcExUrban
        {
            get
            {
                return nfcExUrbanField;
            }
            set
            {
                nfcExUrbanField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NCo2Comb
        {
            get
            {
                return nCo2CombField;
            }
            set
            {
                nCo2CombField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NfcComb
        {
            get
            {
                return nfcCombField;
            }
            set
            {
                nfcCombField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NCo2wComb
        {
            get
            {
                return nCo2wCombField;
            }
            set
            {
                nCo2wCombField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NfcwComb
        {
            get
            {
                return nfcwCombField;
            }
            set
            {
                nfcwCombField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Nec
        {
            get
            {
                return necField;
            }
            set
            {
                necField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Ner
        {
            get
            {
                return nerField;
            }
            set
            {
                nerField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NDeviation
        {
            get
            {
                return nDeviationField;
            }
            set
            {
                nDeviationField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NVerification
        {
            get
            {
                return nVerificationField;
            }
            set
            {
                nVerificationField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string NemSav
        {
            get
            {
                return nemSavField;
            }
            set
            {
                nemSavField = value;
            }
        }
    }
}
