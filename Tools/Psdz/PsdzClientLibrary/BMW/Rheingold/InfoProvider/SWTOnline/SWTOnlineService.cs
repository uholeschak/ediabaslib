using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using ystem.Web.Services.Protocols;

namespace BMW.Rheingold.InfoProvider.SWTOnline
{
    [GeneratedCode("System.Web.Services", "4.0.30319.1")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [WebServiceBinding(Name = "SWTOnlineServiceProvider", Namespace = "http://www.bmw.com/score")]
    public class SWTOnlineService : SoapHttpClientProtocol
    {
        private SendOrPostCallback getFSCListOperationCompleted;

        private SendOrPostCallback getFSCListAsynchOperationCompleted;

        private bool useDefaultCredentialsSetExplicitly;

        public new string Url
        {
            get
            {
                return base.Url;
            }
            set
            {
                if (IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value))
                {
                    base.UseDefaultCredentials = false;
                }
                base.Url = value;
            }
        }

        public new bool UseDefaultCredentials
        {
            get
            {
                return base.UseDefaultCredentials;
            }
            set
            {
                base.UseDefaultCredentials = value;
                useDefaultCredentialsSetExplicitly = true;
            }
        }

        public event getFSCListCompletedEventHandler getFSCListCompleted;

        public event getFSCListAsynchCompletedEventHandler getFSCListAsynchCompleted;

        public SWTOnlineService()
        {
            //[-] Url = Settings.Default.RheingoldInfoProvider_SWTOnline_SWTOnlineService;
            //[+] Url = "http://localhost:12080/axis/services";
            Url = "http://localhost:12080/axis/services";
            if (IsLocalFileSystemWebService(Url))
            {
                UseDefaultCredentials = true;
                useDefaultCredentialsSetExplicitly = false;
            }
            else
            {
                useDefaultCredentialsSetExplicitly = true;
            }
        }

        [SoapDocumentMethod("http://www.bmw.com/score/FSCRequest", RequestElementName = "fscRequest", RequestNamespace = "http://www.bmw.com/score", ResponseElementName = "fscResponse", ResponseNamespace = "http://www.bmw.com/score", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        [return: XmlElement("exception")]
        public typeError getFSCList(string vehicleIdentification, ref typeSchemaVersionReference schemaRef, [XmlElement("dealerNo")] string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder, [XmlArrayItem("fscProvided", IsNullable = false)] out typeFSCProvided[] fscList)
        {
            object[] array = Invoke("getFSCList", new object[5] { vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder });
            schemaRef = (typeSchemaVersionReference)array[1];
            fscList = (typeFSCProvided[])array[2];
            return (typeError)array[0];
        }

        public void getFSCListAsync(string vehicleIdentification, typeSchemaVersionReference schemaRef, string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder)
        {
            getFSCListAsync(vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder, null);
        }

        public void getFSCListAsync(string vehicleIdentification, typeSchemaVersionReference schemaRef, string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder, object userState)
        {
            if (getFSCListOperationCompleted == null)
            {
                getFSCListOperationCompleted = OngetFSCListOperationCompleted;
            }
            InvokeAsync("getFSCList", new object[5] { vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder }, getFSCListOperationCompleted, userState);
        }

        private void OngetFSCListOperationCompleted(object arg)
        {
            if (this.getFSCListCompleted != null)
            {
                InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
                this.getFSCListCompleted(this, new getFSCListCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
            }
        }

        [SoapDocumentMethod("http://www.bmw.com/score/FSCRequestAsynchron", RequestElementName = "fscRequestAsynchron", RequestNamespace = "http://www.bmw.com/score", OneWay = true, Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public void getFSCListAsynch(string vehicleIdentification, typeSchemaVersionReference schemaRef, [XmlElement("dealerNo")] string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder)
        {
            Invoke("getFSCListAsynch", new object[5] { vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder });
        }

        public void getFSCListAsynchAsync(string vehicleIdentification, typeSchemaVersionReference schemaRef, string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder)
        {
            getFSCListAsynchAsync(vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder, null);
        }

        public void getFSCListAsynchAsync(string vehicleIdentification, typeSchemaVersionReference schemaRef, string[] dealerNo, typeResourceIndicator resourceIndicator, string FSCFolder, object userState)
        {
            if (getFSCListAsynchOperationCompleted == null)
            {
                getFSCListAsynchOperationCompleted = OngetFSCListAsynchOperationCompleted;
            }
            InvokeAsync("getFSCListAsynch", new object[5] { vehicleIdentification, schemaRef, dealerNo, resourceIndicator, FSCFolder }, getFSCListAsynchOperationCompleted, userState);
        }

        private void OngetFSCListAsynchOperationCompleted(object arg)
        {
            if (this.getFSCListAsynchCompleted != null)
            {
                InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
                this.getFSCListAsynchCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
            }
        }

        public new void CancelAsync(object userState)
        {
            base.CancelAsync(userState);
        }

        private bool IsLocalFileSystemWebService(string url)
        {
            if (url == null || url == string.Empty)
            {
                return false;
            }
            Uri uri = new Uri(url);
            if (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0)
            {
                return true;
            }
            return false;
        }
    }
}
