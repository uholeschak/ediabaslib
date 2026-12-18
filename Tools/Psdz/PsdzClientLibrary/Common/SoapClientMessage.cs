
#pragma warning disable CS0649
using PsdzClient;

namespace System.Web.Services.Protocols
{
    [PreserveSource(Hint = "Dummy class", SuppressWarning = true)]
    public sealed class SoapClientMessage
    {
        private SoapHttpClientProtocol protocol;

        private string url;

        public SoapHttpClientProtocol Client => protocol;


        public string Url => url;
    }
}
