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
    public class vehicleEmissionWLTPprfTyp
    {
        private string iCOField;

        private string iTHCField;

        private string iNMHCField;

        private string iNOXField;

        private string iHCPLNOXField;

        private string iPartField;

        private string iPartCntField;

        private string iPartExpField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string ICO
        {
            get
            {
                return iCOField;
            }
            set
            {
                iCOField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string ITHC
        {
            get
            {
                return iTHCField;
            }
            set
            {
                iTHCField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string INMHC
        {
            get
            {
                return iNMHCField;
            }
            set
            {
                iNMHCField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string INOX
        {
            get
            {
                return iNOXField;
            }
            set
            {
                iNOXField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string IHCPLNOX
        {
            get
            {
                return iHCPLNOXField;
            }
            set
            {
                iHCPLNOXField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string IPart
        {
            get
            {
                return iPartField;
            }
            set
            {
                iPartField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string IPartCnt
        {
            get
            {
                return iPartCntField;
            }
            set
            {
                iPartCntField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string IPartExp
        {
            get
            {
                return iPartExpField;
            }
            set
            {
                iPartExpField = value;
            }
        }
    }
}
