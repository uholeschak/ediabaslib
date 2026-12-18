using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.Net;
using BMW.Rheingold.InfoProvider.SWT;
using BMW.Rheingold.InfoProvider.SWTOnline;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using BMW.Rheingold.CoreFramework.DatabaseProvider.SWT;
using BMW.Rheingold.InfoProvider.SWT.Services;

#pragma warning disable CS0219
namespace BMW.Rheingold.InfoProvider
{
    public class SWTProcessorImpl : WebcallProcessor<SWTProcessorImpl>, ISwtProcessorImpl, ISWTProcessor, ISWTProcessorInternal
    {
        private static List<typeFSCProvided[]> listFSCProvided;
        private ILogic logic;
        public SWTProcessorImpl(ILogic logic) : base(logic?.BackendCallWatchDog, 2)
        {
            Log.Info("SWTProcessor.SWTProcessor()", "called");
            this.logic = logic;
            RefVersion = "02.00.00";
        }

        public IList<IFSCProvided> GetSWTCodes(string type)
        {
            IList<IFSCProvided> result = new List<IFSCProvided>();
            switch (type)
            {
                case "ALL":
                    result = GetSWTCodes(typeResourceIndicator.ALL);
                    break;
                case "NEW":
                    result = GetSWTCodes(typeResourceIndicator.NEW);
                    break;
                case "REP":
                    result = GetSWTCodes(typeResourceIndicator.REP);
                    break;
            }

            return result;
        }

        public string GetRefurbishFscCode(string appId, string upgradeIdx, string type, out IList<IFSCProvided> listFsc)
        {
            listFsc = new List<IFSCProvided>();
            return string.Empty;
        }

        public IList<IFSCProvided> GetOfflineSWTCodes()
        {
            return new List<IFSCProvided>();
        }

        public IList<IFSCProvided> DeserializeSWTCodesFromFiles(IList<string> filenames)
        {
            IList<IFSCProvided> list = new List<IFSCProvided>();
            IList<typeFSCProvided> list2 = new List<typeFSCProvided>();
            foreach (string filename in filenames)
            {
                using (StreamReader streamReader = new StreamReader(filename))
                {
                    typeFSCProvided item = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                    list2.Add(item);
                }
            }

            foreach (typeFSCProvided item3 in list2)
            {
                IFSCProvided item2 = ConvertFromtypeFSCProvidedToIFSCProvided(item3);
                list.Add(item2);
            }

            return list;
        }

        public IFSCProvided DeserializeSWTCodeFromFile(string file)
        {
            IFSCProvided iFSCProvided = null;
            using (StreamReader streamReader = new StreamReader(file))
            {
                typeFSCProvided provided = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                return ConvertFromtypeFSCProvidedToIFSCProvided(provided);
            }
        }

        public void SerializeSWTCodeToFile(string file, IFSCProvided fsc)
        {
            typeFSCProvided typeFSCProvided2 = null;
            using (StreamWriter streamWriter = new StreamWriter(file))
            {
                XmlAttributes xmlAttributes = new XmlAttributes();
                XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
                xmlAttributes.Xmlns = false;
                xmlAttributes.XmlType = new XmlTypeAttribute
                {
                    Namespace = ""
                };
                xmlAttributeOverrides.Add(typeof(typeFSCProvided), xmlAttributes);
                xmlAttributeOverrides.Add(typeof(fscItemType), xmlAttributes);
                xmlAttributeOverrides.Add(typeof(fscType), xmlAttributes);
                xmlAttributeOverrides.Add(typeof(swIdType), xmlAttributes);
                xmlAttributeOverrides.Add(typeof(certType), xmlAttributes);
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(typeFSCProvided), xmlAttributeOverrides);
                XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[1] { XmlQualifiedName.Empty });
                typeFSCProvided2 = ConvertFromIFSCProvidedTotypeFSCProvided(fsc);
                xmlSerializer.Serialize(streamWriter, typeFSCProvided2, namespaces);
                streamWriter.Close();
                streamWriter?.Dispose();
            }
        }

        public IFSCProvided ConvertFromtypeFSCProvidedToIFSCProvided(typeFSCProvided provided)
        {
            IFSCProvided iFSCProvided = new FSCProvided();
            if (provided.certificate != null)
            {
                iFSCProvided.Certificate = new CertType();
                iFSCProvided.Certificate.Code = provided.certificate.code;
                iFSCProvided.Certificate.Serial = provided.certificate.serial;
                iFSCProvided.Certificate.Value = provided.certificate.Value;
            }

            if (provided.rootCertificate != null)
            {
                iFSCProvided.RootCertificate = new CertType();
                iFSCProvided.RootCertificate.Code = provided.rootCertificate.code;
                iFSCProvided.RootCertificate.Serial = provided.rootCertificate.serial;
                iFSCProvided.RootCertificate.Value = provided.rootCertificate.Value;
            }

            iFSCProvided.CustOrderID = provided.custOrderID;
            iFSCProvided.DealerNo = provided.dealerNo;
            iFSCProvided.OrderID = provided.orderID;
            iFSCProvided.PartNo = provided.partNo;
            iFSCProvided.RequestID = provided.requestID;
            iFSCProvided.VinShort = provided.vinShort;
            if (provided.fscItem != null)
            {
                iFSCProvided.FscItem = new FscItemType();
                iFSCProvided.FscItem.BuildPurpose = provided.fscItem.buildPurpose;
                iFSCProvided.FscItem.DiagnoseAddr = provided.fscItem.diagnoseAddr;
                iFSCProvided.FscItem.EcuData = provided.fscItem.ecuData;
                iFSCProvided.FscItem.GenTime = provided.fscItem.genTime;
                iFSCProvided.FscItem.Individualization = provided.fscItem.Individualization;
                iFSCProvided.FscItem.SwID = new SwIdType();
                if (provided.fscItem.swID != null)
                {
                    iFSCProvided.FscItem.SwID.ApplicationNo = provided.fscItem.swID.applicationNo;
                    iFSCProvided.FscItem.SwID.UpgradeIndex = provided.fscItem.swID.upgradeIndex;
                }

                if (provided.fscItem.fsc != null)
                {
                    iFSCProvided.FscItem.Fsc = new FscType();
                    iFSCProvided.FscItem.Fsc.Code = provided.fscItem.fsc.code;
                    iFSCProvided.FscItem.Fsc.Id = provided.fscItem.fsc.id;
                    iFSCProvided.FscItem.Fsc.Value = provided.fscItem.fsc.Value;
                }
            }

            return iFSCProvided;
        }

        private typeFSCProvided ConvertFromIFSCProvidedTotypeFSCProvided(IFSCProvided providedFSC)
        {
            typeFSCProvided typeFSCProvided2 = new typeFSCProvided();
            if (providedFSC.Certificate != null)
            {
                typeFSCProvided2.certificate = new certType();
                typeFSCProvided2.certificate.code = providedFSC.Certificate.Code;
                typeFSCProvided2.certificate.serial = providedFSC.Certificate.Serial;
                typeFSCProvided2.certificate.Value = providedFSC.Certificate.Value;
            }

            if (providedFSC.RootCertificate != null)
            {
                typeFSCProvided2.rootCertificate = new certType();
                typeFSCProvided2.rootCertificate.code = providedFSC.RootCertificate.Code;
                typeFSCProvided2.rootCertificate.serial = providedFSC.RootCertificate.Serial;
                typeFSCProvided2.rootCertificate.Value = providedFSC.RootCertificate.Value;
            }

            typeFSCProvided2.custOrderID = providedFSC.CustOrderID;
            typeFSCProvided2.dealerNo = providedFSC.DealerNo;
            typeFSCProvided2.orderID = providedFSC.OrderID;
            typeFSCProvided2.partNo = providedFSC.PartNo;
            typeFSCProvided2.requestID = providedFSC.RequestID;
            typeFSCProvided2.vinShort = providedFSC.VinShort;
            if (providedFSC.FscItem != null)
            {
                typeFSCProvided2.fscItem = new fscItemType();
                typeFSCProvided2.fscItem.buildPurpose = providedFSC.FscItem.BuildPurpose;
                typeFSCProvided2.fscItem.diagnoseAddr = providedFSC.FscItem.DiagnoseAddr;
                typeFSCProvided2.fscItem.ecuData = providedFSC.FscItem.EcuData;
                typeFSCProvided2.fscItem.genTime = providedFSC.FscItem.GenTime;
                typeFSCProvided2.fscItem.Individualization = providedFSC.FscItem.Individualization;
                typeFSCProvided2.fscItem.swID = new swIdType();
                if (providedFSC.FscItem.SwID != null)
                {
                    typeFSCProvided2.fscItem.swID.applicationNo = providedFSC.FscItem.SwID.ApplicationNo;
                    typeFSCProvided2.fscItem.swID.upgradeIndex = providedFSC.FscItem.SwID.UpgradeIndex;
                }

                if (providedFSC.FscItem.Fsc != null)
                {
                    typeFSCProvided2.fscItem.fsc = new fscType();
                    typeFSCProvided2.fscItem.fsc.code = providedFSC.FscItem.Fsc.Code;
                    typeFSCProvided2.fscItem.fsc.id = providedFSC.FscItem.Fsc.Id;
                    typeFSCProvided2.fscItem.fsc.Value = providedFSC.FscItem.Fsc.Value;
                }
            }

            return typeFSCProvided2;
        }

        public void GetSWTCodes(out IList<IFSCProvided> swtCodes)
        {
            swtCodes = GetSWTCodes(typeResourceIndicator.ALL);
        }

        public bool CheckSWTCode(string applicationNo, string upgradeIndex)
        {
            IList<IFSCProvided> swtCodes = null;
            Log.Info("SWTProcessor.CheckSWTCode()", "called for {0}:{1}", applicationNo, upgradeIndex);
            if (string.IsNullOrEmpty(applicationNo) || string.IsNullOrEmpty(upgradeIndex))
            {
                Log.Warning("SWTProcessor.CheckSWTCode()", "either applicationNo or upgradeindex was incorrect");
                return false;
            }

            if (logic == null || logic.VecInfo == null)
            {
                Log.Warning("SWTProcessor.CheckSWTCode()", "logic or vehicle was null");
                return false;
            }

            GetSWTCodes(out swtCodes);
            if (swtCodes != null)
            {
                IFSCProvided iFSCProvided = swtCodes.FirstOrDefault((IFSCProvided item) => item.FscItem != null && item.FscItem.SwID != null && string.Equals(applicationNo, item.FscItem.SwID.ApplicationNo, StringComparison.OrdinalIgnoreCase) && string.Equals(upgradeIndex, item.FscItem.SwID.UpgradeIndex, StringComparison.OrdinalIgnoreCase));
                if (iFSCProvided != null)
                {
                    if (string.Equals(iFSCProvided.VinShort, logic.VecInfo.VIN7, StringComparison.OrdinalIgnoreCase) && iFSCProvided.FscItem.Fsc != null)
                    {
                        byte[] binaryValue = iFSCProvided.FscItem.Fsc.GetBinaryValue();
                        if (binaryValue != null && binaryValue.Length != 0)
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    Log.Info("SWTProcessor.CheckSWTCode()", "no fitting SWT code found for give application/upgradeindex");
                }
            }
            else
            {
                Log.Warning("SWTProcessor.CheckSWTCode()", "no SWT codes available; check your connection");
            }

            return false;
        }

        public void doFSCPrefetch(object vin7obj)
        {
            Log.Info("SWTProcessor.doFSCPrefetch()", "called");
            if (vin7obj is string)
            {
                getFSCList(vin7obj as string);
            }
        }

        public typeFSCProvided[] getFSCList(string vin7)
        {
            return getFSCList(vin7, typeResourceIndicator.ALL);
        }

        private typeFSCProvided[] getFSCList(string vin7, typeResourceIndicator type)
        {
            List<typeFSCProvided> list = new List<typeFSCProvided>();
            try
            {
                if (ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.OnlineMode", defaultValue: true))
                {
                    typeFSCProvided[] array = null;
                    InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.SWT, out var networkCredentials, out var urls);
                    if (urls != null)
                    {
                        string[] array2 = urls;
                        foreach (string url in array2)
                        {
                            if (array == null)
                            {
                                array = getFSCList(vin7, url, networkCredentials, type);
                            }
                        }
                    }

                    if (array != null && array.Length != 0)
                    {
                        list.AddRange(array);
                    }
                }
            }
            catch (Exception exception)
            {
                Log.WarningException("SWTProcessor.SWTProcessor()", exception);
            }

            try
            {
                string[] array2 = Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheDirectory", "..\\..\\..\\KMMdaten\\SWT")), string.Format(CultureInfo.InvariantCulture, "{0}_*.xml", vin7));
                for (int i = 0; i < array2.Length; i++)
                {
                    using (StreamReader streamReader = new StreamReader(array2[i]))
                    {
                        typeFSCProvided typeFSCProvided2 = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                        if (typeFSCProvided2 != null)
                        {
                            list.Add(typeFSCProvided2);
                        }
                    }
                }
            }
            catch (Exception exception2)
            {
                Log.WarningException("SWTProcessor.SWTProcessor()", exception2);
            }

            try
            {
                typeFSCProvided[] array3 = null;
                string configString = ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheFilename", "..\\..\\..\\KMMdaten\\SWTCache.xml");
                if (File.Exists(configString))
                {
                    listFSCProvided = DeSerialize(configString);
                }
                else
                {
                    Log.Info("SWTProcessor.SWTProcessor()", "no cache file found");
                }

                if (listFSCProvided != null)
                {
                    foreach (typeFSCProvided[] item in listFSCProvided)
                    {
                        if (item != null && item.Length != 0 && string.Compare(item[0].vinShort, vin7, StringComparison.OrdinalIgnoreCase) == 0 && array3 == null)
                        {
                            array3 = item;
                            break;
                        }
                    }

                    if (array3 != null && array3.Length != 0)
                    {
                        list.AddRange(array3);
                    }
                }
            }
            catch (Exception exception3)
            {
                Log.WarningException("SWTProcessor.SWTProcessor()", exception3);
            }

            try
            {
                foreach (typeFSCProvided item2 in list)
                {
                    if (item2.fscItem == null)
                    {
                        item2.fscItem = new fscItemType();
                    }

                    if (item2.fscItem.swID == null)
                    {
                        item2.fscItem.swID = new swIdType();
                    }

                    if (item2.fscItem.fsc == null)
                    {
                        item2.fscItem.fsc = new fscType();
                    }
                }

                return list.OrderBy((typeFSCProvided c) => c.fscItem.fsc.id).ToArray();
            }
            catch (Exception exception4)
            {
                Log.WarningException("SWTProcessor.SWTProcessor()", exception4);
            }

            return list.ToArray();
        }

        public typeFSCProvided[] getFSCList(string vin7, string url, NetworkCredential networkCredentials, typeResourceIndicator type)
        {
            if (string.IsNullOrEmpty(vin7))
            {
                return null;
            }

            try
            {
                Log.Info("SWTProcessor.getFSCList()", "vin7:\"{1}\", url \"{2}\".", vin7, url);
                typeFSCProvided[] fscArray = null;
                typeSchemaVersionReference typeRef = new typeSchemaVersionReference();
                typeRef.refSchema = "fsc";
                typeRef.version = "02.00.00";
                IEnumerable<string> internationalDealerNumbers = Dealer.DealerInstance.RetrieveInternationalDealerNumbers().ToArray();
                typeError typeError2 = null;
                using (new ClientBaseCertificateValidator(url, enabledCustomCheck: false))
                {
                    typeError2 = ExecuteWebCall((SWTService serviceClient) => serviceClient.getFSCList(vin7, ref typeRef, internationalDealerNumbers.ToArray(), type, "C:\\Temp", out fscArray), url, networkCredentials, BackendServiceType.SWT, preAuthenticate: true, doLogging: false, -1, -1, "getFSCList").Response;
                }

                if (typeError2 != null)
                {
                    Log.Warning("SWTProcessor.getFSCList()", "Dealernumbers:{0} webservice exception error was: {1} {2} {3}", internationalDealerNumbers?.ToArray().ToStringItems(), typeError2.errorCode, typeError2.errorDescription, typeError2.errorCategory.ToString());
                }

                typeFSCProvided[] array = fscArray;
                foreach (typeFSCProvided typeFSCProvided2 in array)
                {
                    Log.Info("SWTProcessor.getFSCList()", "retreived fsc via TRIC fsc.partNo {0}", typeFSCProvided2.partNo);
                    if (typeFSCProvided2.fscItem != null)
                    {
                        Log.Info("SWTProcessor.getFSCList()", "fsc is {0}{1}:{2}:{3}:{4}", typeFSCProvided2.fscItem.swID.applicationNo, typeFSCProvided2.fscItem.swID.upgradeIndex, typeFSCProvided2.fscItem.fsc.id, typeFSCProvided2.fscItem.fsc.code, typeFSCProvided2.fscItem.fsc.Value);
                    }
                }

                return fscArray;
            }
            catch (Exception ex)
            {
                Log.Warning("SWTProcessor.getFSCList()", "Failed to get FSCs: {0}", ex);
            }

            return null;
        }

        private static List<typeFSCProvided[]> DeSerialize(string filename)
        {
            try
            {
                new List<typeFSCProvided[]>();
                XmlTextReader xmlTextReader = new XmlTextReader(filename);
                List<typeFSCProvided[]> result = (List<typeFSCProvided[]>)new XmlSerializer(typeof(List<typeFSCProvided[]>)).Deserialize(xmlTextReader);
                xmlTextReader.Close();
                return result;
            }
            catch (Exception exception)
            {
                Log.WarningException("SWTProcessor.DeSerialize()", exception);
            }

            return null;
        }

        private static typeFSCProvided DeSerializeFSCProvided(string filename)
        {
            try
            {
                XDocument xDocument = XDocument.Load(filename);
                foreach (XElement item in xDocument.Descendants("fscItem"))
                {
                    typeFSCProvided typeFSCProvided2 = new typeFSCProvided();
                    typeFSCProvided2.fscItem = new fscItemType();
                    typeFSCProvided2.fscItem.fsc = new fscType();
                    typeFSCProvided2.certificate = new certType();
                    typeFSCProvided2.vinShort = xDocument.Root.Element("vinShort").Value;
                    typeFSCProvided2.dealerNo = xDocument.Root.Attribute("dealerNo").Value;
                    typeFSCProvided2.partNo = xDocument.Root.Attribute("partNo").Value;
                    typeFSCProvided2.custOrderID = xDocument.Root.Attribute("custOrderID").Value;
                    typeFSCProvided2.requestID = xDocument.Root.Attribute("requestID").Value;
                    typeFSCProvided2.orderID = xDocument.Root.Attribute("orderID").Value;
                    typeFSCProvided2.fscItem.swID = new swIdType();
                    foreach (XElement item2 in item.Descendants("fsc"))
                    {
                        typeFSCProvided2.fscItem.fsc.id = item2.Attribute("id").Value;
                        typeFSCProvided2.fscItem.fsc.code = item2.Attribute("code").Value;
                        typeFSCProvided2.fscItem.fsc.Value = item2.Value;
                    }

                    foreach (XElement item3 in item.Descendants("swID"))
                    {
                        typeFSCProvided2.fscItem.swID.applicationNo = item3.Element("applicationNo").Value;
                        typeFSCProvided2.fscItem.swID.upgradeIndex = item3.Element("upgradeIndex").Value;
                    }

                    foreach (XElement item4 in xDocument.Root.Descendants("certificate"))
                    {
                        typeFSCProvided2.certificate.serial = item4.Attribute("serial").Value;
                        typeFSCProvided2.certificate.code = item4.Attribute("code").Value;
                        typeFSCProvided2.certificate.Value = item4.Value;
                    }

                    if (!string.IsNullOrEmpty(typeFSCProvided2.fscItem.fsc.Value))
                    {
                        return typeFSCProvided2;
                    }
                }

                return null;
            }
            catch (Exception exception)
            {
                Log.WarningException("SWTProcessor.DeSerializeFSC()", exception);
            }

            return null;
        }

        private static typeFSCProvided DeSerializeFSCProvidedParsed(string content)
        {
            try
            {
                XDocument xDocument = XDocument.Parse(content);
                foreach (XElement item in xDocument.Descendants("fscItem"))
                {
                    typeFSCProvided typeFSCProvided2 = new typeFSCProvided();
                    typeFSCProvided2.fscItem = new fscItemType();
                    typeFSCProvided2.fscItem.fsc = new fscType();
                    typeFSCProvided2.certificate = new certType();
                    typeFSCProvided2.vinShort = xDocument.Root.Element("vinShort").Value;
                    typeFSCProvided2.dealerNo = xDocument.Root.Attribute("dealerNo").Value;
                    typeFSCProvided2.partNo = xDocument.Root.Attribute("partNo").Value;
                    typeFSCProvided2.custOrderID = xDocument.Root.Attribute("custOrderID").Value;
                    typeFSCProvided2.requestID = xDocument.Root.Attribute("requestID").Value;
                    typeFSCProvided2.orderID = xDocument.Root.Attribute("orderID").Value;
                    typeFSCProvided2.fscItem.swID = new swIdType();
                    XElement xElement = item.Element("diagnoseAddr");
                    if (xElement != null)
                    {
                        typeFSCProvided2.fscItem.diagnoseAddr = xElement.Value;
                    }

                    foreach (XElement item2 in item.Descendants("fsc"))
                    {
                        typeFSCProvided2.fscItem.fsc.id = item2.Attribute("id").Value;
                        typeFSCProvided2.fscItem.fsc.code = item2.Attribute("code").Value;
                        typeFSCProvided2.fscItem.fsc.Value = item2.Value;
                    }

                    foreach (XElement item3 in item.Descendants("swID"))
                    {
                        typeFSCProvided2.fscItem.swID.applicationNo = item3.Element("applicationNo").Value;
                        typeFSCProvided2.fscItem.swID.upgradeIndex = item3.Element("upgradeIndex").Value;
                    }

                    foreach (XElement item4 in xDocument.Root.Descendants("certificate"))
                    {
                        typeFSCProvided2.certificate.serial = item4.Attribute("serial").Value;
                        typeFSCProvided2.certificate.code = item4.Attribute("code").Value;
                        typeFSCProvided2.certificate.Value = item4.Value;
                    }

                    if (!string.IsNullOrEmpty(typeFSCProvided2.fscItem.fsc.Value))
                    {
                        return typeFSCProvided2;
                    }
                }

                return null;
            }
            catch (Exception exception)
            {
                Log.WarningException("SWTProcessor.DeSerializeFSC()", exception);
            }

            return null;
        }

        private IList<IFSCProvided> GetSWTCodes(typeResourceIndicator type)
        {
            IList<IFSCProvided> list = new List<IFSCProvided>();
            if (logic == null || logic.VecInfo == null)
            {
                throw new ArgumentNullException("Either logic or vecinfo context was null");
            }

            typeFSCProvided[] fSCList = getFSCList(logic.VecInfo.VIN7, type);
            if (fSCList != null)
            {
                typeFSCProvided[] array = fSCList;
                foreach (typeFSCProvided provided in array)
                {
                    IFSCProvided item = ConvertFromtypeFSCProvidedToIFSCProvided(provided);
                    list.Add(item);
                }
            }

            return list;
        }
    }
}