using BMW.Rheingold.CoreFramework;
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
    public class swIdType
    {
        private string applicationNoField;

        private string upgradeIndexField;

        public uint applicationNoUI
        {
            get
            {
                try
                {
                    return Convert.ToUInt32(applicationNo, 16);
                }
                catch (Exception exception)
                {
                    Log.WarningException("swIdType.get_applicationNoUI()", exception);
                }
                return 0u;
            }
        }

        public uint upgradeIndexUI
        {
            get
            {
                try
                {
                    return Convert.ToUInt32(upgradeIndex, 16);
                }
                catch (Exception exception)
                {
                    Log.WarningException("swIdType.get_upgradeIndexUI()", exception);
                }
                return 0u;
            }
        }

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
