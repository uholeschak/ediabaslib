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
    public class typeError
    {
        private string errorCodeField;

        private typeErrorErrorCategory errorCategoryField;

        private string errorDescriptionField;

        public string errorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        public typeErrorErrorCategory errorCategory
        {
            get
            {
                return errorCategoryField;
            }
            set
            {
                errorCategoryField = value;
            }
        }

        public string errorDescription
        {
            get
            {
                return errorDescriptionField;
            }
            set
            {
                errorDescriptionField = value;
            }
        }
    }
}
