using System;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    public class LibraryCatalogItem
    {
        public string Brand { get; private set; }

        public string LibType { get; private set; }

        public string AssemblyName { get; private set; }

        public string Version { get; private set; }

        public string PublicKeyToken { get; private set; }

        public string Method { get; private set; }

        public LibraryCatalogItem(string brand, XElement xElement, string method = null)
        {
            Brand = brand;
            LibType = xElement.Attribute("LibType")?.Value;
            AssemblyName = xElement.Attribute("AssemblyName")?.Value;
            Version = xElement.Attribute("Version")?.Value;
            _ = Version;
            PublicKeyToken = xElement.Attribute("PublicKeyToken")?.Value;
            Method = method;
        }

        private void SetAssemblyVersion()
        {
            try
            {
                Match match = Regex.Match(Assembly.GetCallingAssembly().FullName, "(Version=)([0-9.]+)(,)");
                Version = match.Result("$2");
            }
            catch (Exception)
            {
            }
        }
    }
}
