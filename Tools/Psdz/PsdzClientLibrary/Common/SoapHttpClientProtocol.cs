using System.IO;
using System.Net;
using System.Threading;
using System.Web.Services.Protocols;
using System.Xml;

namespace System.Web.Services.Protocols
{
    public class SoapHttpClientProtocol : HttpWebClientProtocol
    {
        private class InvokeAsyncState
        {
            public string MethodName;

            public object[] Parameters;

            //public SoapClientMessage Message;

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
    }
}
