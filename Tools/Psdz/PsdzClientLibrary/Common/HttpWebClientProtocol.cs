using System.Net;
using PsdzClient;

#pragma warning disable SYSLIB0014
namespace System.Web.Services.Protocols
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public class HttpWebClientProtocol
    {
        public int Timeout { get; set; }

        public NetworkCredential Credentials { get; set; }
        public bool PreAuthenticate { get; set; }

        public bool UseDefaultCredentials { get; set; }

        public string Url { get; set; }

        protected void CancelAsync(object userState)
        {

        }

        protected virtual WebRequest GetWebRequest(Uri uri)
        {
            return WebRequest.Create(uri);
        }
    }
}
