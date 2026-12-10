using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.Linq;

namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Common
{
    public class LibrariesCatalog
    {
        private static LibrariesCatalog instance;

        public object theLock = new object();

        private bool initialized;

        public static LibrariesCatalog Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LibrariesCatalog();
                }
                return instance;
            }
        }

        private List<LibraryCatalogItem> Catalog { get; set; }

        public List<string> Brands { get; private set; }

        public void Initialize(Assembly assembly, string resourceName)
        {
            if (initialized)
            {
                return;
            }
            lock (theLock)
            {
                try
                {
                    Catalog = new List<LibraryCatalogItem>();
                    Brands = new List<string>();
                    foreach (XElement item in XElement.Parse(GetXmlDefinitionFromResource(assembly, resourceName)).Elements())
                    {
                        string text = item.Attribute("Name")?.Value;
                        Brands.Add(text);
                        string method = item.Attribute("Method")?.Value;
                        foreach (XElement item2 in item.Elements())
                        {
                            Catalog.Add(new LibraryCatalogItem(text, item2, method));
                        }
                    }
                    initialized = true;
                }
                catch (Exception)
                {
                    Log.Error("LibrariesCatalog.Initialize", "Error loading LibrariesCatalog xml of IndustrialCustomerManager", EventKind.F);
                    throw;
                }
            }
        }

        public Assembly LoadLibrary(string brand, string libType)
        {
            LibraryCatalogItem libraryCatalogItemWorker = GetLibraryCatalogItemWorker(brand);
            if (libraryCatalogItemWorker == null)
            {
                throw new Exception("library for brand " + brand + " of type " + libType + " not found");
            }
            return ReflectionHelper.LoadAssembly(libraryCatalogItemWorker.AssemblyName, libraryCatalogItemWorker.Version, libraryCatalogItemWorker.PublicKeyToken);
        }

        public IEnumerable<LibraryCatalogItem> GetCatalogItems(string brand, string libtype = "")
        {
            return Catalog.FindAll((LibraryCatalogItem a) => a.Brand.ToLower() == brand.ToLower() && a.LibType.ToLower() == libtype.ToLower());
        }

        private string GetXmlDefinitionFromResource(Assembly assembly, string resourceName)
        {
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                using (StreamReader streamReader = new StreamReader(stream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        public LibraryCatalogItem GetLibraryCatalogItemWorker(string brand)
        {
            foreach (LibraryCatalogItem catalogItem in Instance.GetCatalogItems(brand, "Worker"))
            {
                if (catalogItem == null)
                {
                    continue;
                }
                if (catalogItem.Method != null)
                {
                    MethodInfo methodInfo = Type.GetType("BMW.Rheingold.CoreFramework.IndustrialCustomer.Common.IndustrialCustomerChecks")?.GetMethod(catalogItem.Method);
                    if (methodInfo != null)
                    {
                        object obj = methodInfo.Invoke(new IndustrialCustomerChecks(), null);
                        if (obj is bool && (bool)obj)
                        {
                            return catalogItem;
                        }
                    }
                    continue;
                }
                return catalogItem;
            }
            return null;
        }
    }
}
