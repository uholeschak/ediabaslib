using System;
using System.Globalization;
using System.Xml;
using System.Xml.Serialization;
using BMW.ISPI.IstaServices.Client;

namespace BMW.Rheingold.CoreFramework.OSS
{
    public class OSSPortal
    {
        private static readonly object _syncObj = new object();

        private static IMutableIstaPortalParameters portalParameters;

        public static IIstaPortalParameters PortalParameters
        {
            get
            {
                EnsureInitialized();
                return portalParameters;
            }
        }

        public static void OverwritePortalParametersConfigWithIcs4BDR()
        {
            try
            {
                EnsureInitialized();
                if (portalParameters == null)
                {
                    return;
                }
                IstaIcsServiceClient istaIcsServiceClient = new IstaIcsServiceClient();
                if (istaIcsServiceClient.IsAvailable())
                {
                    string tricCloudUrlForAOS = istaIcsServiceClient.GetTricCloudUrlForAOS();
                    if (!string.IsNullOrEmpty(tricCloudUrlForAOS))
                    {
                        portalParameters.TricCentralServer = tricCloudUrlForAOS;
                    }
                    string tricCentralUrlForAOS = istaIcsServiceClient.GetTricCentralUrlForAOS();
                    if (!string.IsNullOrEmpty(tricCentralUrlForAOS))
                    {
                        portalParameters.TricCentralServerCloud = tricCentralUrlForAOS;
                    }
                }
            }
            catch (Exception exception)
            {
                Log.ErrorException("OSSPortal.OverwriteConfigWithIcs4BDR()", exception);
            }
        }

        internal static BMW.Rheingold.CoreFramework.DatabaseProvider.Brand ConvertOSSBrand(BMW.Rheingold.CoreFramework.OSS.Brand brand)
        {
            switch (brand)
            {
                case BMW.Rheingold.CoreFramework.OSS.Brand.BMW:
                case BMW.Rheingold.CoreFramework.OSS.Brand.BMWMotorcycle:
                case BMW.Rheingold.CoreFramework.OSS.Brand.C1:
                    return BMW.Rheingold.CoreFramework.DatabaseProvider.Brand.BMW;
                case BMW.Rheingold.CoreFramework.OSS.Brand.BMWi:
                    return BMW.Rheingold.CoreFramework.DatabaseProvider.Brand.BMWi;
                case BMW.Rheingold.CoreFramework.OSS.Brand.Mini:
                    return BMW.Rheingold.CoreFramework.DatabaseProvider.Brand.Mini;
                case BMW.Rheingold.CoreFramework.OSS.Brand.RollsRoyce:
                    return BMW.Rheingold.CoreFramework.DatabaseProvider.Brand.RollsRoyce;
                default:
                    throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "not supported OSS brand type found: {0}", brand));
            }
        }

        internal static BMW.Rheingold.CoreFramework.DatabaseProvider.Brand ConvertOSSBrand(string brand)
        {
            if (brand.Contains("BMW_I"))
            {
                brand = brand.Replace("BMW_I", "BMWi");
            }
            if (brand.Contains("ROLLS_ROYCE"))
            {
                brand = brand.Replace("ROLLS_ROYCE", "RollsRoyce");
            }
            BMW.Rheingold.CoreFramework.OSS.Brand result;
            return ConvertOSSBrand(Enum.TryParse<BMW.Rheingold.CoreFramework.OSS.Brand>(brand, ignoreCase: true, out result) ? result : BMW.Rheingold.CoreFramework.OSS.Brand.BMW);
        }

        internal static BMW.Rheingold.CoreFramework.DatabaseProvider.BusinessLine ConvertOSSBusinessLine(BMW.Rheingold.CoreFramework.OSS.BusinessLine businessLine)
        {
            if (businessLine == BMW.Rheingold.CoreFramework.OSS.BusinessLine.Service)
            {
                return BMW.Rheingold.CoreFramework.DatabaseProvider.BusinessLine.Service;
            }
            return BMW.Rheingold.CoreFramework.DatabaseProvider.BusinessLine.VehicleSales;
        }

        internal static BMW.Rheingold.CoreFramework.DatabaseProvider.Product ConvertOSSProduct(string product)
        {
            BMW.Rheingold.CoreFramework.OSS.Product result;
            return ConvertOSSProduct((!Enum.TryParse<BMW.Rheingold.CoreFramework.OSS.Product>(product, ignoreCase: true, out result)) ? BMW.Rheingold.CoreFramework.OSS.Product.Vehicle : result);
        }

        internal static BMW.Rheingold.CoreFramework.DatabaseProvider.Product ConvertOSSProduct(BMW.Rheingold.CoreFramework.OSS.Product product)
        {
            if (product == BMW.Rheingold.CoreFramework.OSS.Product.Vehicle)
            {
                return BMW.Rheingold.CoreFramework.DatabaseProvider.Product.Vehicle;
            }
            return BMW.Rheingold.CoreFramework.DatabaseProvider.Product.Motorcycle;
        }

        private static void EnsureInitialized()
        {
            if (portalParameters != null)
            {
                return;
            }
            lock (_syncObj)
            {
                if (portalParameters != null)
                {
                    return;
                }
                try
                {
                    string ossParamFile = ConfigSettings.OssParamFile;
                    try
                    {
                        using (XmlTextReader xmlReader = new XmlTextReader(ossParamFile))
                        {
                            portalParameters = (IstaIcsParameters)new XmlSerializer(typeof(IstaIcsParameters)).Deserialize(xmlReader);
                            Log.Info(Log.CurrentMethod(), "Loaded IstaIcsParameters");
                            return;
                        }
                    }
                    catch (Exception)
                    {
                        Log.Info(Log.CurrentMethod(), "Config is not IstaIcsParameters, fallback to old version");
                    }
                    using (XmlTextReader xmlReader2 = new XmlTextReader(ossParamFile))
                    {
                        portalParameters = (Ista3Parameters)new XmlSerializer(typeof(Ista3Parameters)).Deserialize(xmlReader2);
                        Log.Info(Log.CurrentMethod(), "Loaded Ista3Parameters");
                    }
                }
                catch (Exception exception)
                {
                    Log.ErrorException("OSSPortal.EnsureInitialized()", exception);
                }
            }
        }
    }
}
