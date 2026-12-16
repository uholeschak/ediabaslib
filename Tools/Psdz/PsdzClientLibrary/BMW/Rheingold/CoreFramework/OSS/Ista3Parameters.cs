using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Xml.Schema;
using System.Xml.Serialization;
using BMW.Rheingold.CoreFramework.Net.OSS;

namespace BMW.Rheingold.CoreFramework.OSS
{
    [Serializable]
    [GeneratedCode("xsd", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlRoot("OSSParameters", Namespace = "", IsNullable = false)]
    public class Ista3Parameters : IIstaPortalParameters, IMutableIstaPortalParameters, INotifyPropertyChanged
    {
        private string sessionIDField;
        private string languageField;
        private string portalField;
        private string tricCentralServerField;
        private string tricCentralServerCloudField;
        private string aprilUrlField;
        private string environmentField;
        private string dataServerField;
        private string logisticBaseVersionField;
        private string certificateField;
        public bool IsIcsConfig { get; }
        public string SessionId => SessionID;

        public string UserId
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string OrganizationId
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string JWT
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string EnvironmentUrl
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string ISTAEdgeUrl
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string SERMIUrl
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string ECUValidationUrl
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string Sec4Diag
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string AprilUrlCloud
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public string EnvironmentUrlCloud
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string SessionID
        {
            get
            {
                return sessionIDField;
            }

            set
            {
                sessionIDField = value;
                RaisePropertyChanged("SessionID");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Language
        {
            get
            {
                return languageField;
            }

            set
            {
                languageField = value;
                RaisePropertyChanged("Language");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Portal
        {
            get
            {
                return portalField;
            }

            set
            {
                portalField = value;
                RaisePropertyChanged("Portal");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string TricCentralServer
        {
            get
            {
                return tricCentralServerField.Trim();
            }

            set
            {
                tricCentralServerField = value.Trim();
                RaisePropertyChanged("TricCentralServer");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string TricCentralServerCloud
        {
            get
            {
                return tricCentralServerCloudField.Trim();
            }

            set
            {
                tricCentralServerCloudField = value.Trim();
                RaisePropertyChanged("TricCentralServerCloud");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string AprilUrl
        {
            get
            {
                return aprilUrlField.Trim();
            }

            set
            {
                aprilUrlField = value.Trim();
                RaisePropertyChanged("AprilUrl");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Environment
        {
            get
            {
                return environmentField;
            }

            set
            {
                environmentField = value;
                RaisePropertyChanged("Environment");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified, DataType = "anyURI")]
        public string DataServer
        {
            get
            {
                return dataServerField;
            }

            set
            {
                dataServerField = value;
                RaisePropertyChanged("DataServer");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string LogisticBaseVersion
        {
            get
            {
                return logisticBaseVersionField;
            }

            set
            {
                logisticBaseVersionField = value;
                RaisePropertyChanged("LogisticBaseVersion");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string Certificate
        {
            get
            {
                return certificateField;
            }

            set
            {
                certificateField = value;
                RaisePropertyChanged("Certificate");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("OSSParameters:");
            stringBuilder.AppendFormat("SessionId: {0}", SessionID);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Portal: {0}", Portal);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("DataServer: {0}", DataServer);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("TricCentralServer: {0}", TricCentralServer);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Language: {0}", Language);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("AprilUrl: {0}", AprilUrl);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Environment: {0}", Environment);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("LogisticBaseVersion: {0}", LogisticBaseVersion);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("ISTA Edge: {0}", ISTAEdgeUrl);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("SERMI Url: {0}", SERMIUrl);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("ECUValidation Url: {0}", ECUValidationUrl);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Sec4Diag Url: {0}", Sec4Diag);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("April Rest Url: {0}", AprilUrlCloud);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("EnvironmentUrlCloud: {0}", EnvironmentUrlCloud);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("TricCentralServerCloud: {0}", TricCentralServerCloud);
            stringBuilder.AppendLine();
            return stringBuilder.ToString();
        }

        protected void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}