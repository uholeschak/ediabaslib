using BMW.Rheingold.CoreFramework.OSS;
using System;
using System.Security.Cryptography.X509Certificates;

#pragma warning disable SYSLIB0057
namespace BMW.Rheingold.CoreFramework.Utility
{
    public static class CertificateInstaller
    {
        private const string PRIVATEKEY = "PRIVATE KEY";

        private const string CERTIFICATE = "CERTIFICATE";

        public static void InstallOssCertificate()
        {
            try
            {
                DeleteCertificateBySubjectName("AOS-Clientcertificate");
                X509Certificate2Enumerator enumerator = CreateCertificates(OSSPortal.PortalParameters).GetEnumerator();
                while (enumerator.MoveNext())
                {
                    InstallCertificate(enumerator.Current);
                }
            }
            catch (Exception exception)
            {
                Log.Error(Log.CurrentMethod(), "Installing OSS certificate failed.");
                Log.ErrorException(Log.CurrentMethod(), exception);
                throw new LicenseVerificationException(LicenseStatus.INVALID);
            }
        }

        public static void InstallCertificate(X509Certificate2 certificate)
        {
            X509Store x509Store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            x509Store.Open(OpenFlags.ReadWrite);
            x509Store.Add(certificate);
            x509Store.Close();
        }

        public static void DeleteCertificateBySubjectName(string subjectName)
        {
            X509Store x509Store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            x509Store.Open(OpenFlags.ReadWrite);
            X509Certificate2Enumerator enumerator = x509Store.Certificates.Find(X509FindType.FindBySubjectName, subjectName, validOnly: false).GetEnumerator();
            while (enumerator.MoveNext())
            {
                X509Certificate2 current = enumerator.Current;
                x509Store.Remove(current);
            }
            x509Store.Close();
        }

        public static X509Certificate2 GetOssCertificateFromStore()
        {
            return GetCertificateFromStoreBySubjectName("AOS-Clientcertificate");
        }

        public static X509Certificate2 GetCertificateFromStoreBySubjectName(string subjectName)
        {
            X509Store x509Store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            try
            {
                x509Store.Open(OpenFlags.ReadOnly);
                X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySubjectName, subjectName, validOnly: false);
                if (x509Certificate2Collection.Count > 0)
                {
                    return x509Certificate2Collection[0];
                }
                Log.Error(Log.CurrentMethod(), "No signing cert found for issuerName: {0}", subjectName);
                return null;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                return null;
            }
            finally
            {
                x509Store.Close();
            }
        }

        private static X509Certificate2Collection CreateCertificates(IIstaPortalParameters icsParameters)
        {
            X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
            x509Certificate2Collection.Import(Convert.FromBase64String(icsParameters.Certificate), icsParameters.SessionId, X509KeyStorageFlags.UserKeySet | X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet);
            return x509Certificate2Collection;
        }
    }
}
