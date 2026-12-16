using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml.Serialization;

#pragma warning disable SYSLIB0014
namespace BMW.Rheingold.InfoProvider.ProgrammingApi
{
    internal sealed class ProgrammingApiWorker
    {
        private const string ConfigFileName = "ProxyConfig.xml";
        private ProgrammingApiWorkerConfig _config;
        private string _cachedToken;
        private DateTime _tokenExpiresAt = DateTime.MinValue;
        private readonly object _tokenLock = new object ();
        private static readonly Lazy<ProgrammingApiWorker> _instance = new Lazy<ProgrammingApiWorker>(() =>
        {
            ProgrammingApiWorker programmingApiWorker = new ProgrammingApiWorker();
            programmingApiWorker.Initialize();
            return programmingApiWorker;
        });
        public static ProgrammingApiWorker Instance => _instance.Value;

        public static bool IsProxyEnabled
        {
            get
            {
                if (ConfigSettings.IsProgrammingApiModeActive)
                {
                    return ConfigSettings.IsOpapiTrcProxyEnabled;
                }

                return false;
            }
        }

        private ProgrammingApiWorker()
        {
        }

        public bool IsConfiguredFor(BackendServiceType serviceType)
        {
            if (_config != null && !string.IsNullOrEmpty(_config.ProxyBaseUrl))
            {
                return _config.AllowedServiceTypes.Any((ProxyServiceTypeConfig s) => s.BackendServiceType == serviceType && !string.IsNullOrEmpty(s.Endpoint));
            }

            return false;
        }

        private void Initialize()
        {
            string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProxyConfig.xml");
            if (!File.Exists(text))
            {
                Log.Info("ProgrammingApiWorker.Initialize()", "No proxy config found at '{0}'. Standard routing will be used.", text);
                return;
            }

            try
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProgrammingApiWorkerConfig));
                using (StreamReader textReader = new StreamReader(text))
                {
                    _config = (ProgrammingApiWorkerConfig)xmlSerializer.Deserialize(textReader);
                }

                Log.Info("ProgrammingApiWorker.Initialize()", "Proxy config loaded. ProxyBaseUrl='{0}', AllowedServiceTypes=[{1}].", _config?.ProxyBaseUrl, string.Join(", ", _config?.AllowedServiceTypes?.Select((ProxyServiceTypeConfig s) => $"{s.BackendServiceType}:{s.Endpoint}") ?? Enumerable.Empty<string>()));
            }
            catch (Exception exception)
            {
                Log.WarningException("ProgrammingApiWorker.Initialize()", exception);
            }
        }

        public void GetNetworkCredentialsAndUrls(BackendServiceType serviceType, out NetworkCredential networkCredentials, out string[] urls)
        {
            networkCredentials = new NetworkCredential();
            ProxyServiceTypeConfig proxyServiceTypeConfig = _config.AllowedServiceTypes.First((ProxyServiceTypeConfig s) => s.BackendServiceType == serviceType);
            string text = _config.ProxyBaseUrl.TrimEnd('/') + proxyServiceTypeConfig.Endpoint;
            Log.Info("ProgrammingApiWorker.GetNetworkCredentialsAndUrls()", "Routing {0} through proxy. Url='{1}'.", serviceType, text);
            urls = new string[1]
            {
                text
            };
        }

        private string GetToken()
        {
            lock (_tokenLock)
            {
                if (_cachedToken != null && DateTime.UtcNow < _tokenExpiresAt)
                {
                    return _cachedToken;
                }

                if (_config?.Auth == null || string.IsNullOrEmpty(_config.Auth.TokenEndpoint))
                {
                    Log.Info("ProgrammingApiWorker.GetToken()", "No auth config present, skipping token acquisition.");
                    return null;
                }

                try
                {
                    HttpWebRequest httpWebRequest = WebRequest.CreateHttp(_config.Auth.TokenEndpoint);
                    httpWebRequest.Method = "POST";
                    httpWebRequest.ContentType = "application/x-www-form-urlencoded";
                    byte[] bytes = Encoding.UTF8.GetBytes("grant_type=client_credentials&client_id=" + Uri.EscapeDataString(_config.Auth.ClientId) + "&client_secret=" + Uri.EscapeDataString(_config.Auth.ClientSecret));
                    httpWebRequest.ContentLength = bytes.Length;
                    using (Stream stream = httpWebRequest.GetRequestStream())
                    {
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
                    {
                        using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
                        {
                            TokenResponse tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(streamReader.ReadToEnd());
                            _cachedToken = tokenResponse.AccessToken;
                            _tokenExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 30);
                            Log.Info("ProgrammingApiWorker.GetToken()", "Token acquired, expires at {0}.", _tokenExpiresAt);
                            return _cachedToken;
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log.WarningException("ProgrammingApiWorker.GetToken()", exception);
                    return null;
                }
            }
        }

        public void ApplyHeaders(HttpWebRequest request)
        {
            request.Accept = "*/*";
            foreach (KeyValuePair<string, string> item in InfoProvider.GetHeaderIstaVersion())
            {
                request.Headers[item.Key] = item.Value;
            }

            request.Headers["X-Correlation-ID"] = InfoProvider.IstaCaseId;
            string token = GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers["Authorization"] = "Bearer bla" + token;
            }
        }
    }
}