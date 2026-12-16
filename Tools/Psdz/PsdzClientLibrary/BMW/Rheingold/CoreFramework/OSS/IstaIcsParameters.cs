using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Xml.Schema;
using System.Xml.Serialization;
using Windows.Foundation;
using BMW.Rheingold.CoreFramework.Net.OSS;

namespace BMW.Rheingold.CoreFramework.OSS
{
    [Serializable]
    [GeneratedCode("xsd", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlRoot("BDRParameters", Namespace = "", IsNullable = false)]
    public class IstaIcsParameters : IIstaPortalParameters, IMutableIstaPortalParameters, INotifyPropertyChanged
    {
        private string tricCentralServer;
        private string aprilUrl;
        private string dataServer;
        private string logisticBaseVersion;
        private string language;
        private string portal;
        private string istaedge;
        private string sermiUrl;
        private string ecuValidationUrl;
        private string sec4Diag;
        private string aprilUrlCloud;
        private string tricCentralServerCloud;
        private string sessionIdField;
        private string environmentField;
        private string environmentUrlField;
        private string environmentUrlCloudField;
        private string certificateField;
        private string userIdField;
        private string organizationIdField;
        private string jWTField;
        private propertyType[] propertiesField;
        public string TricCentralServer
        {
            get
            {
                if (tricCentralServer != null)
                {
                    return tricCentralServer;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "TricCentralServer")
                    {
                        tricCentralServer = properties[i].Value.Trim();
                        break;
                    }
                }

                return tricCentralServer;
            }

            set
            {
                tricCentralServer = value;
            }
        }

        public string AprilUrl
        {
            get
            {
                if (aprilUrl != null)
                {
                    return aprilUrl;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "AprilUrl")
                    {
                        aprilUrl = properties[i].Value.Trim();
                        break;
                    }
                }

                return aprilUrl;
            }
        }

        public string DataServer
        {
            get
            {
                if (dataServer != null)
                {
                    return dataServer;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "DataServer")
                    {
                        dataServer = properties[i].Value.Trim();
                        break;
                    }
                }

                return dataServer;
            }
        }

        public string LogisticBaseVersion
        {
            get
            {
                if (logisticBaseVersion != null)
                {
                    return logisticBaseVersion;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "LogisticBaseVersion")
                    {
                        logisticBaseVersion = properties[i].Value.Trim();
                        break;
                    }
                }

                return logisticBaseVersion;
            }
        }

        public string Language
        {
            get
            {
                if (language != null)
                {
                    return language;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "Language")
                    {
                        language = properties[i].Value.Trim();
                        break;
                    }
                }

                return language;
            }
        }

        public string Portal
        {
            get
            {
                if (portal != null)
                {
                    return portal;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "Portal")
                    {
                        portal = properties[i].Value.Trim();
                        break;
                    }
                }

                return portal;
            }
        }

        public string ISTAEdgeUrl
        {
            get
            {
                if (istaedge != null)
                {
                    return istaedge;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "istaedge")
                    {
                        istaedge = properties[i].Value.Trim();
                        break;
                    }
                }

                return istaedge;
            }
        }

        public string SERMIUrl
        {
            get
            {
                if (sermiUrl != null)
                {
                    return sermiUrl;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "SERMIUrl")
                    {
                        sermiUrl = properties[i].Value.Trim();
                        break;
                    }
                }

                return sermiUrl;
            }
        }

        public string Sec4Diag
        {
            get
            {
                if (sec4Diag != null)
                {
                    return sec4Diag;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "Sec4Diag")
                    {
                        sec4Diag = properties[i].Value.Trim();
                        break;
                    }
                }

                return sec4Diag;
            }
        }

        public string ECUValidationUrl
        {
            get
            {
                if (ecuValidationUrl != null)
                {
                    return ecuValidationUrl;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "ECUValidationUrl")
                    {
                        ecuValidationUrl = properties[i].Value.Trim();
                        break;
                    }
                }

                return ecuValidationUrl;
            }
        }

        public bool IsIcsConfig { get; } = true;

        public string AprilUrlCloud
        {
            get
            {
                if (aprilUrlCloud != null)
                {
                    return aprilUrlCloud;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "AprilUrlCloud")
                    {
                        aprilUrlCloud = properties[i].Value.Trim();
                        break;
                    }
                }

                return aprilUrlCloud;
            }
        }

        public string TricCentralServerCloud
        {
            get
            {
                if (tricCentralServerCloud != null)
                {
                    return tricCentralServerCloud;
                }

                for (int i = 0; i < properties.Length; i++)
                {
                    if (properties[i].key == "TricCentralServerCloud")
                    {
                        tricCentralServerCloud = properties[i].Value.Trim();
                        break;
                    }
                }

                return tricCentralServerCloud;
            }

            set
            {
                tricCentralServerCloud = value;
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string SessionId
        {
            get
            {
                return sessionIdField;
            }

            set
            {
                sessionIdField = value;
                RaisePropertyChanged("SessionID");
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
        public string EnvironmentUrl
        {
            get
            {
                return environmentUrlField;
            }

            set
            {
                environmentUrlField = value;
                RaisePropertyChanged("EnvironmentUrl");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified, DataType = "anyURI")]
        public string EnvironmentUrlCloud
        {
            get
            {
                return environmentUrlCloudField;
            }

            set
            {
                environmentUrlCloudField = value;
                RaisePropertyChanged("EnvironmentUrlCloud");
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

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string UserId
        {
            get
            {
                return userIdField;
            }

            set
            {
                userIdField = value;
                RaisePropertyChanged("UserId");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string OrganizationId
        {
            get
            {
                return organizationIdField;
            }

            set
            {
                organizationIdField = value;
                RaisePropertyChanged("OrganizationId");
            }
        }

        [XmlElement(Form = XmlSchemaForm.Unqualified)]
        public string JWT
        {
            get
            {
                return jWTField;
            }

            set
            {
                jWTField = value;
                RaisePropertyChanged("JWT");
            }
        }

        [XmlArrayItem("property", IsNullable = true)]
        public propertyType[] properties
        {
            get
            {
                return propertiesField;
            }

            set
            {
                propertiesField = value;
                RaisePropertyChanged("BDRParametersProperties");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("OSSParameters:");
            stringBuilder.AppendFormat("SessionId: {0}", SessionId);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Environment: {0}", Environment);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("UserId: {0}", UserId);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("Certificate: {0}", Certificate);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("EnvironmentUrl: {0}", EnvironmentUrl);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("OrganizationId: {0}", OrganizationId);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("JWT: {0}", JWT);
            stringBuilder.AppendLine();
            stringBuilder.AppendFormat("EnvironmentUrlCloud: {0}", EnvironmentUrlCloud);
            stringBuilder.AppendLine();
            if (properties == null)
            {
                Log.Error(Log.CurrentMethod(), "Properties are null");
                stringBuilder.AppendFormat("BDRProperties are {0}", "null");
                stringBuilder.AppendLine();
                return stringBuilder.ToString();
            }

            for (int i = 0; i < properties.Length; i++)
            {
                if (!(properties[i].key == "FastaUrl"))
                {
                    stringBuilder.AppendFormat(properties[i].key + ": " + properties[i].Value);
                    stringBuilder.AppendLine();
                }
            }

            return stringBuilder.ToString();
        }

        protected void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}