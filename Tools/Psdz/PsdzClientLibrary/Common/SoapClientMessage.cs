
#pragma warning disable CS0649
namespace System.Web.Services.Protocols
{
    public sealed class SoapClientMessage
    {
        private SoapHttpClientProtocol protocol;

        private string url;

        public SoapHttpClientProtocol Client => protocol;


        public string Url => url;
    }
}
