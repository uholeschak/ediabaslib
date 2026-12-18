using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SWTOnline
{
    [Serializable]
    [GeneratedCode("System.Xml", "4.0.30319.233")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://www.bmw.com/score")]
    public class typeFSCProvided
    {
        private string vinShortField;

        private fscItemType fscItemField;

        private certType rootCertificateField;

        private certType certificateField;

        private string orderIDField;

        private string custOrderIDField;

        private string partNoField;

        private string dealerNoField;

        private string requestIDField;

        public string vinShort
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

        public fscItemType fscItem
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

        public certType rootCertificate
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

        public certType certificate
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
        public string orderID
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
        public string custOrderID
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
        public string partNo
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
        public string dealerNo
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
        public string requestID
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
