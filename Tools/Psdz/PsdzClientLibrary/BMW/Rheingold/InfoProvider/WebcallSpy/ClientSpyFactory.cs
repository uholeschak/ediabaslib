using System;
using System.Net;
using System.Web.Services.Protocols;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    internal static class ClientSpyFactory
    {
        internal static TService CreateClient<TService>(string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate = true) where TService : class, new()
        {
            if (typeof(HttpWebClientProtocol).IsAssignableFrom(typeof(TService)))
            {
                return CreateHttpWebClient(typeof(TService), url, networkCredentials, timeout, preAuthenticate) as TService;
            }
            if (typeof(IHttpClientWrapper).IsAssignableFrom(typeof(TService)))
            {
                return CreateHttpClient(typeof(TService), url, networkCredentials, timeout, preAuthenticate) as TService;
            }
            throw new NotSupportedException($"The given service type \"{typeof(TService)}\" is not supported.");
        }

        private static IHttpClientWrapper CreateHttpClient(Type type, string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate)
        {
            IHttpClientWrapper obj = (IHttpClientWrapper)Activator.CreateInstance(type);
            obj.Timeout = timeout;
            obj.Credentials = networkCredentials;
            obj.PreAuthenticate = preAuthenticate;
            obj.Url = url;
            return obj;
        }

        private static HttpWebClientProtocol CreateHttpWebClient(Type type, string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate)
        {
            HttpWebClientProtocol obj = (HttpWebClientProtocol)Activator.CreateInstance(type);
            obj.Timeout = timeout;
            obj.Credentials = networkCredentials;
            obj.PreAuthenticate = preAuthenticate;
            obj.Url = url;
            return obj;
        }
    }
}
