using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Utility;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System;
using System.Net;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using BMW.Rheingold.InfoProvider.SWTOnlineV301;

namespace BMW.Rheingold.InfoProvider
{
    internal class SWTV3Service : fscv030200, IWebcallSpy
    {
        private XmlReaderSpy _xmlReaderSpy;

        private XmlWriterSpy _xmlWriterSpy;

        public string Request => _xmlWriterSpy?.Xml ?? string.Empty;

        public string Response => _xmlReaderSpy?.Xml ?? string.Empty;

        public HttpStatusCode? StatusCode { get; private set; }

        protected override WebRequest GetWebRequest(Uri uri)
        {
            HttpWebRequest httpWebRequest = new InfoProvider
            {
                PreAuthenticate = base.PreAuthenticate
            }.GetWebRequest(uri, BackendServiceType.BrokerMonitor) as HttpWebRequest;
            httpWebRequest.ContentType = "text/xml";
            if (BMW.Rheingold.CoreFramework.CoreFramework.OSSModeActive)
            {
                httpWebRequest.ClientCertificates.Add(CertificateInstaller.GetOssCertificateFromStore());
                httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Username", "istanext") + ":" + ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Password", "ZkvDkROqrRi36N0JhHYDbkPWuSmlUhgj")));
            }
            httpWebRequest.ServicePoint.Expect100Continue = InfoProvider.Expect100Continue;
            return httpWebRequest;
        }

        protected override WebResponse GetWebResponse(WebRequest request)
        {
            HttpWebResponse httpWebResponse = base.GetWebResponse(request) as HttpWebResponse;
            StatusCode = httpWebResponse?.StatusCode;
            return httpWebResponse;
        }

        protected override XmlWriter GetWriterForMessage(SoapClientMessage message, int bufferSize)
        {
            XmlWriter writerForMessage = base.GetWriterForMessage(message, bufferSize);
            _xmlWriterSpy = new XmlWriterSpy(writerForMessage);
            return _xmlWriterSpy;
        }

        protected override XmlReader GetReaderForMessage(SoapClientMessage message, int bufferSize)
        {
            XmlReader readerForMessage = base.GetReaderForMessage(message, bufferSize);
            _xmlReaderSpy = new XmlReaderSpy(readerForMessage);
            return _xmlReaderSpy;
        }
    }
}
