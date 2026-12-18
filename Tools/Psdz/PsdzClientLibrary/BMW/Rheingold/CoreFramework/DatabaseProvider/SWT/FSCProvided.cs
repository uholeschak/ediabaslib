using System;
using BMW.Rheingold.CoreFramework.Contracts;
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
    public class FSCProvided : IFSCProvided
    {
        private string vinShortField;

        private IFscItemType fscItemField;

        private ICertType rootCertificateField;

        private ICertType certificateField;

        private string orderIDField;

        private string custOrderIDField;

        private string partNoField;

        private string dealerNoField;

        private string requestIDField;

        [XmlAttribute]
        public string VinShort
        {
            get
            {
                return vinShortField;
            }
            set
            {
                vinShortField = value;
            }
        }

        [XmlAttribute]
        public IFscItemType FscItem
        {
            get
            {
                return fscItemField;
            }
            set
            {
                fscItemField = value;
            }
        }

        [XmlAttribute]
        public ICertType RootCertificate
        {
            get
            {
                return rootCertificateField;
            }
            set
            {
                rootCertificateField = value;
            }
        }

        [XmlAttribute]
        public ICertType Certificate
        {
            get
            {
                return certificateField;
            }
            set
            {
                certificateField = value;
            }
        }

        [XmlAttribute]
        public string OrderID
        {
            get
            {
                return orderIDField;
            }
            set
            {
                orderIDField = value;
            }
        }

        [XmlAttribute]
        public string CustOrderID
        {
            get
            {
                return custOrderIDField;
            }
            set
            {
                custOrderIDField = value;
            }
        }

        [XmlAttribute]
        public string PartNo
        {
            get
            {
                return partNoField;
            }
            set
            {
                partNoField = value;
            }
        }

        [XmlAttribute]
        public string DealerNo
        {
            get
            {
                return dealerNoField;
            }
            set
            {
                dealerNoField = value;
            }
        }

        [XmlAttribute]
        public string RequestID
        {
            get
            {
                return requestIDField;
            }
            set
            {
                requestIDField = value;
            }
        }
    }
}
