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
    public class SwIdType : ISwIdType
    {
        private string applicationNoField;

        private string upgradeIndexField;

        public string ApplicationNo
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

        public string UpgradeIndex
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
