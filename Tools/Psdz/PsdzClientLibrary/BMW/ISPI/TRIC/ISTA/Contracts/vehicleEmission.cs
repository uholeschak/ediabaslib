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
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class vehicleEmission
    {
        private string vehicle_vinShortField;

        private string eCTypeApprovalField;

        private string aTypKeyField;

        private string variantField;

        private string versionField;

        private string kBATypField;

        private string vVSField;

        private string vVSPZField;

        private string powerField;

        private vehicleEmissionNEFZ nEFZField;

        private string vinLongField;

        private string emissionClassField;

        private string wLTPFlagField;

        private vehicleEmissionRollFriction rollFrictionField;

        private string actMassField;

        private string testMassField;

        private string frontAreaField;

        private vehicleEmissionRollResistTerms rollResistTermsField;

        private vehicleEmissionWLTPprfTyp wLTPprfTypField;

        private vehicleEmissionNEDC nEDCField;

        private vehicleEmissionWLTP wLTPField;

        private vehicleEmissionTyresRim tyresRimField;

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string vehicle_vinShort
        {
            get
            {
                return vehicle_vinShortField;
            }
            set
            {
                vehicle_vinShortField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string ECTypeApproval
        {
            get
            {
                return eCTypeApprovalField;
            }
            set
            {
                eCTypeApprovalField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string aTypKey
        {
            get
            {
                return aTypKeyField;
            }
            set
            {
                aTypKeyField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string variant
        {
            get
            {
                return variantField;
            }
            set
            {
                variantField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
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

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string KBATyp
        {
            get
            {
                return kBATypField;
            }
            set
            {
                kBATypField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string VVS
        {
            get
            {
                return vVSField;
            }
            set
            {
                vVSField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string VVSPZ
        {
            get
            {
                return vVSPZField;
            }
            set
            {
                vVSPZField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string power
        {
            get
            {
                return powerField;
            }
            set
            {
                powerField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionNEFZ NEFZ
        {
            get
            {
                return nEFZField;
            }
            set
            {
                nEFZField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string vinLong
        {
            get
            {
                return vinLongField;
            }
            set
            {
                vinLongField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string emissionClass
        {
            get
            {
                return emissionClassField;
            }
            set
            {
                emissionClassField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string WLTPFlag
        {
            get
            {
                return wLTPFlagField;
            }
            set
            {
                wLTPFlagField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionRollFriction rollFriction
        {
            get
            {
                return rollFrictionField;
            }
            set
            {
                rollFrictionField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string actMass
        {
            get
            {
                return actMassField;
            }
            set
            {
                actMassField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string testMass
        {
            get
            {
                return testMassField;
            }
            set
            {
                testMassField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string frontArea
        {
            get
            {
                return frontAreaField;
            }
            set
            {
                frontAreaField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionRollResistTerms rollResistTerms
        {
            get
            {
                return rollResistTermsField;
            }
            set
            {
                rollResistTermsField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionWLTPprfTyp WLTPprfTyp
        {
            get
            {
                return wLTPprfTypField;
            }
            set
            {
                wLTPprfTypField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionNEDC NEDC
        {
            get
            {
                return nEDCField;
            }
            set
            {
                nEDCField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionWLTP WLTP
        {
            get
            {
                return wLTPField;
            }
            set
            {
                wLTPField = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public vehicleEmissionTyresRim tyresRim
        {
            get
            {
                return tyresRimField;
            }
            set
            {
                tyresRimField = value;
            }
        }
    }
}
