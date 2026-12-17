using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;

#pragma warning disable SYSLIB0014, SYSLIB0057
namespace BMW.Rheingold.CoreFramework.Net
{
    public sealed class ClientBaseCertificateValidator : IDisposable
    {
        private static readonly ReadOnlyCollection<string> ForcedPublicUrls;

        private static readonly HashSet<EndpointAddress> NocheckUrls;

        private static readonly HashSet<EndpointAddress> ForcedUrls;

        static ClientBaseCertificateValidator()
        {
            ForcedPublicUrls = new ReadOnlyCollection<string>(new string[8] { "https://sosb-cert-i.bmwgroup.com/server-osp/", "https://sosb-cert.bmwgroup.com/server-osp/", "https://s-osb-cert-qa1.bmwgroup.com/server-osp/", "https://s-osb-cert-qa2.bmwgroup.com/server-osp/", "https://april-cert-qa1.bmwgroup.com/", "https://april-cert-qa2.bmwgroup.com/", "https://april-cert.bmwgroup.com/", "https://april-cert-i.bmwgroup.com/" });
            NocheckUrls = new HashSet<EndpointAddress>();
            ForcedUrls = new HashSet<EndpointAddress>();
            ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(CustomCertificateCheck));
        }

        public ClientBaseCertificateValidator(EndpointAddress endPoint, bool enabledCustomCheck)
            : this(endPoint, enabledCustomCheck, forcedUrl: false)
        {
        }

        public ClientBaseCertificateValidator(EndpointAddress endPoint, bool enabledCustomCheck, bool forcedUrl)
        {
            if (!(endPoint != null) || !(endPoint.Uri != null))
            {
                return;
            }
            string[] array = endPoint.Uri.AbsoluteUri.Split('?');
            if (array.Length != 0)
            {
                EndpointAddressBuilder endpointAddressBuilder = new EndpointAddressBuilder
                {
                    Uri = new Uri(array[0])
                };
                if (enabledCustomCheck)
                {
                    NocheckUrls.Add(endpointAddressBuilder.ToEndpointAddress());
                }
                if (forcedUrl)
                {
                    ForcedUrls.Add(endpointAddressBuilder.ToEndpointAddress());
                }
            }
            else
            {
                if (enabledCustomCheck)
                {
                    NocheckUrls.Add(endPoint);
                }
                if (forcedUrl)
                {
                    ForcedUrls.Add(endPoint);
                }
            }
        }

        public ClientBaseCertificateValidator(string url, bool enabledCustomCheck)
            : this(url, enabledCustomCheck, forcedUrl: false)
        {
        }

        public ClientBaseCertificateValidator(string url, bool enabledCustomCheck, bool forcedUrl)
        {
            if (url == null || string.IsNullOrEmpty(url))
            {
                return;
            }
            EndpointAddressBuilder endpointAddressBuilder = new EndpointAddressBuilder();
            string[] array = url.Split('?');
            if (array.Length != 0)
            {
                endpointAddressBuilder.Uri = new Uri(array[0]);
                if (enabledCustomCheck)
                {
                    NocheckUrls.Add(endpointAddressBuilder.ToEndpointAddress());
                }
                if (forcedUrl)
                {
                    ForcedUrls.Add(endpointAddressBuilder.ToEndpointAddress());
                }
            }
        }

        private static bool CustomCertificateCheck(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            Log.Info("ClientBaseCertificateValidator.CustomCertificateCheck()", "called with sslPolicyErrors: {0}", sslPolicyErrors);
            Uri uri = null;
            if (sender is WebRequest webRequest)
            {
                uri = webRequest.RequestUri;
            }
            try
            {
                string text = ((uri != null) ? uri.ToString() : null);
                Log.Info("ClientBaseCertificateValidator.CustomCertificateCheck()", "checking url: {0}", text);
                foreach (string forcedPublicUrl in ForcedPublicUrls)
                {
                    if (uri != null && !string.IsNullOrEmpty(uri.ToString()) && (text.Equals(forcedPublicUrl) || text.StartsWith(forcedPublicUrl, StringComparison.Ordinal)))
                    {
                        CheckCertificate(certificate, sslPolicyErrors);
                        return true;
                    }
                }
                foreach (EndpointAddress forcedUrl in ForcedUrls)
                {
                    if (uri != null && !string.IsNullOrEmpty(uri.ToString()) && (text.Equals(forcedUrl.Uri.AbsoluteUri) || text.StartsWith(forcedUrl.Uri.AbsoluteUri, StringComparison.Ordinal)))
                    {
                        Log.Error("ClientBaseCertificateValidator.CustomCertificateCheck()", "found forced url; no further progress here without verified SSL endpoint");
                        throw new AppException(new FormatedData("#047"));
                    }
                }
                foreach (EndpointAddress nocheckUrl in NocheckUrls)
                {
                    if (nocheckUrl != null && nocheckUrl.Uri != null && !string.IsNullOrEmpty(nocheckUrl.Uri.AbsoluteUri) && (text.Equals(nocheckUrl.Uri.AbsoluteUri) || text.StartsWith(nocheckUrl.Uri.AbsoluteUri, StringComparison.Ordinal)))
                    {
                        return true;
                    }
                }
                if (sslPolicyErrors != SslPolicyErrors.None)
                {
                    Log.Error("ClientBaseCertificateValidator.CustomCertificateCheck()", "SSL certificate which will be validated without check: {0} / {1} error was: {2}", (certificate != null && !string.IsNullOrEmpty(certificate.Subject)) ? certificate.Subject : "'empty or null'", (certificate != null && !string.IsNullOrEmpty(certificate.Issuer)) ? certificate.Issuer : "'empty or null'", sslPolicyErrors);
                    return false;
                }
                Log.Info("ClientBaseCertificateValidator.CustomCertificateCheck()", "SSL certificate validated successfully: {0} / {1}", (certificate != null && !string.IsNullOrEmpty(certificate.Subject)) ? certificate.Subject : "'empty or null'", (certificate != null && !string.IsNullOrEmpty(certificate.Issuer)) ? certificate.Issuer : "'empty or null'");
                return true;
            }
            catch (AppException)
            {
                throw;
            }
            catch (Exception exception)
            {
                Log.ErrorException("ClientBaseCertificateValidator.CustomCertificateCheck()", exception);
            }
            throw new AppException(new FormatedData("#047"));
        }

        private static void CheckCertificate(X509Certificate certificate, SslPolicyErrors sslPolicyErrors)
        {
            if (certificate == null)
            {
                Log.Error("ClientBaseCertificateValidator.CheckCertificate()", "SSL certificate was null; error was: {0}", sslPolicyErrors);
                throw new AppException(new FormatedData("#047"));
            }
            X509Chain x509Chain = new X509Chain();
            X509ChainPolicy chainPolicy = new X509ChainPolicy
            {
                RevocationMode = X509RevocationMode.Online,
                RevocationFlag = X509RevocationFlag.EntireChain
            };
            x509Chain.ChainPolicy = chainPolicy;
            X509Certificate2 certificate2 = new X509Certificate2(certificate.GetRawCertData());
            if (x509Chain.Build(certificate2))
            {
                Log.Info("ClientBaseCertificateValidator.CheckCertificate()", "SSL certificate successfully validated: {0} / {1}", certificate.Subject, certificate.Issuer);
                return;
            }
            string statusMessage = "";
            x509Chain.ChainStatus?.ForEach(delegate (X509ChainStatus chainStatus)
            {
                statusMessage += $"Status: {chainStatus.Status}, Info: {chainStatus.StatusInformation}";
            });
            Log.Warning("ClientBaseCertificateValidator.CheckCertificate()", "SSL certificate failed to be validated: " + statusMessage);
            throw new AppException(new FormatedData("#047"));
        }

        public void Dispose()
        {
        }
    }
}
