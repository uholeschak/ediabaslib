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
    public class swIdType
    {
        private string applicationNoField;

        private string upgradeIndexField;

        public string applicationNo
        {
            get
            {
                return applicationNoField;
            }
            set
            {
                applicationNoField = value;
            }
        }

        public string upgradeIndex
        {
            get
            {
                return upgradeIndexField;
            }
            set
            {
                upgradeIndexField = value;
            }
        }
    }
}
