using PsdzClient;
using System.Net;
using System.Threading;
using System.Xml;
using BMW.Rheingold.InfoProvider.WebcallSpy;

namespace System.Web.Services.Protocols
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public class SoapHttpClientProtocol : HttpWebClientProtocol
    {
        [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
        private class InvokeAsyncState
        {
            public string MethodName;

            public object[] Parameters;

            public InvokeAsyncState(string methodName, object[] parameters)
            {
                MethodName = methodName;
                Parameters = parameters;
            }
        }

        protected object[] Invoke(string methodName, object[] parameters)
        {
            return null;
        }

        protected void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback)
        {
        }

        protected void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback, object userState)
        {

        }

        protected virtual XmlWriter GetWriterForMessage(SoapClientMessage message, int bufferSize)
        {
            return null;
        }

        protected virtual WebResponse GetWebResponse(WebRequest request)
        {
            return null;
        }

        protected virtual WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
        {
            return null;
        }

        protected virtual XmlReader GetReaderForMessage(SoapClientMessage message, int bufferSize)
        {
            return null;
        }
    }
}
