using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.DatabaseProvider.SWT
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://bmw.com/Rheingold/SWT")]
    public class FscItemType : IFscItemType
    {
        private DateTime genTimeField;

        private IFscType fscField;

        private string diagnoseAddrField;

        private ISwIdType swIDField;

        private string buildPurposeField;

        private string individualizationField;

        private string ecuDataField;

        [XmlAttribute]
        public DateTime GenTime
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

        [XmlAttribute]
        public IFscType Fsc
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

        [XmlAttribute]
        public string DiagnoseAddr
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

        [XmlAttribute]
        public ISwIdType SwID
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

        [XmlAttribute]
        public string BuildPurpose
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

        [XmlAttribute]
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

        [XmlAttribute]
        public string EcuData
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
