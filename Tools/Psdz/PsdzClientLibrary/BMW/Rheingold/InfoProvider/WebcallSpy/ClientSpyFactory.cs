using System;
using System.Net;
using System.Web.Services.Protocols;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    internal static class ClientSpyFactory
    {
        internal static TService CreateClient<TService>(string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate = true)
            where TService : class, new()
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
            IHttpClientWrapper httpClientWrapper = (IHttpClientWrapper)Activator.CreateInstance(type);
            httpClientWrapper.Timeout = timeout;
            httpClientWrapper.Credentials = networkCredentials;
            httpClientWrapper.PreAuthenticate = preAuthenticate;
            httpClientWrapper.Url = url;
            return httpClientWrapper;
        }

        private static HttpWebClientProtocol CreateHttpWebClient(Type type, string url, NetworkCredential networkCredentials, int timeout, bool preAuthenticate)
        {
            HttpWebClientProtocol httpWebClientProtocol = (HttpWebClientProtocol)Activator.CreateInstance(type);
            httpWebClientProtocol.Timeout = timeout;
            httpWebClientProtocol.Credentials = networkCredentials;
            httpWebClientProtocol.PreAuthenticate = preAuthenticate;
            httpWebClientProtocol.Url = url;
            return httpWebClientProtocol;
        }
    }
}