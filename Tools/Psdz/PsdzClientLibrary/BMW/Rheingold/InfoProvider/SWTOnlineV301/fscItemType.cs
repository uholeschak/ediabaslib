using BMW.Rheingold.InfoProvider.SWTOnline;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SWTOnlineV301
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.8.3752.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://www.bmw.com/score")]
    public class fscItemType
    {
        private DateTime genTimeField;

        private bool genTimeFieldSpecified;

        private fscType fscField;

        private string diagnoseAddrField;

        private swIdType swIDField;

        private string buildPurposeField;

        private string individualizationField;

        private string ecuDataField;

        public DateTime genTime
        {
            get
            {
                return genTimeField;
            }
            set
            {
                genTimeField = value;
            }
        }

        [XmlIgnore]
        public bool genTimeSpecified
        {
            get
            {
                return genTimeFieldSpecified;
            }
            set
            {
                genTimeFieldSpecified = value;
            }
        }

        public fscType fsc
        {
            get
            {
                return fscField;
            }
            set
            {
                fscField = value;
            }
        }

        public string diagnoseAddr
        {
            get
            {
                return diagnoseAddrField;
            }
            set
            {
                diagnoseAddrField = value;
            }
        }

        public swIdType swID
        {
            get
            {
                return swIDField;
            }
            set
            {
                swIDField = value;
            }
        }

        public string buildPurpose
        {
            get
            {
                return buildPurposeField;
            }
            set
            {
                buildPurposeField = value;
            }
        }

        public string Individualization
        {
            get
            {
                return individualizationField;
            }
            set
            {
                individualizationField = value;
            }
        }

        public string ecuData
        {
            get
            {
                return ecuDataField;
            }
            set
            {
                ecuDataField = value;
            }
        }
    }
}
