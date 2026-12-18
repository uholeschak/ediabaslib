using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.DatabaseProvider.SWT;
using BMW.Rheingold.CoreFramework.Net;
using BMW.Rheingold.InfoProvider.SWT;
using BMW.Rheingold.InfoProvider.SWT.Services;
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

namespace BMW.Rheingold.InfoProvider;
public class SWTProcessorV3Impl : WebcallProcessor<SWTProcessorV3Impl>, ISwtProcessorV3Impl, ISWTProcessor, ISWTProcessorInternal
{
    private static List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]> listFSCProvided;
    private ILogic logic;
    public SWTProcessorV3Impl(ILogic logic) : base(logic?.BackendCallWatchDog, 2)
    {
        Log.Info("SWTProcessorV3Impl.SWTProcessorV3()", "called");
        this.logic = logic;
        RefVersion = "03.02.00";
    }

    public IList<IFSCProvided> GetSWTCodes(string type)
    {
        IList<IFSCProvided> result = new List<IFSCProvided>();
        switch (type)
        {
            case "ALL":
                result = GetSWTCodes(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator.ALL);
                break;
            case "NEW":
                result = GetSWTCodes(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator.NEW);
                break;
            case "REP":
                result = GetSWTCodes(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator.REP);
                break;
            default:
                Log.Error("SWTProcessorV3Impl.GetSWTCodes()", "The given type of SWT codes is not supported.");
                break;
        }

        return result;
    }

    public string GetRefurbishFscCode(string appId, string upgradeIdx, string type, out IList<IFSCProvided> listFsc)
    {
        string text = null;
        listFsc = new List<IFSCProvided>();
        string text2 = null;
        string text3 = null;
        if (logic == null || logic.VecInfo == null || logic.VecInfo.VIN17 == null || logic.VecInfo.VIN7 == null)
        {
            Log.Warning("SWTProcessorV3Impl.GetRefurbishFscCode()", "Error in the ISTA VecInfo context, missing VIN7 or VIN17");
            return "IST-0001";
        }

        text2 = logic.VecInfo.VIN7;
        text3 = logic.VecInfo.VIN17;
        string[] internationalDealerNumber = Dealer.DealerInstance.RetrieveInternationalDealerNumbers().ToArray();
        text = getFSCList(text2, text3, internationalDealerNumber, appId, upgradeIdx, type, 3, out var fscPL);
        if (fscPL != null)
        {
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item2 in fscPL)
            {
                IFSCProvided item = ConvertToIFSCProvided(item2);
                listFsc.Add(item);
            }
        }

        return text;
    }

    public IList<IFSCProvided> GetOfflineSWTCodes()
    {
        IList<IFSCProvided> list = new List<IFSCProvided>();
        List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> list2 = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        if (logic == null || logic.VecInfo == null)
        {
            throw new ArgumentNullException("Either logic or vecinfo context was null");
        }

        try
        {
            string[] files = Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheDirectory", "..\\..\\..\\KMMdaten\\SWT")), string.Format(CultureInfo.InvariantCulture, "{0}_*.xml", logic.VecInfo.VIN7));
            for (int i = 0; i < files.Length; i++)
            {
                using (StreamReader streamReader = new StreamReader(files[i]))
                {
                    BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                    if (typeFSCProvided2 != null)
                    {
                        list2.Add(typeFSCProvided2);
                    }
                }
            }
        }
        catch (Exception exception)
        {
            Log.WarningException("SWTProcessorV3Impl.SWTProcessor()", exception);
        }

        try
        {
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array = null;
            string configString = ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheFilename", "..\\..\\..\\KMMdaten\\SWTCache.xml");
            if (File.Exists(configString))
            {
                listFSCProvided = DeSerialize(configString);
            }
            else
            {
                Log.Info("SWTProcessorV3Impl.SWTProcessor()", "no cache file found");
            }

            if (listFSCProvided != null)
            {
                foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] item2 in listFSCProvided)
                {
                    if (item2 != null && item2.Length != 0 && string.Compare(item2[0].vinShort, logic.VecInfo.VIN7, StringComparison.OrdinalIgnoreCase) == 0 && array == null)
                    {
                        array = item2;
                        break;
                    }
                }

                if (array != null && array.Length != 0)
                {
                    list2.AddRange(array);
                }
            }
        }
        catch (Exception exception2)
        {
            Log.WarningException("SWTProcessorV3Impl.SWTProcessor()", exception2);
        }

        try
        {
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item3 in list2)
            {
                if (item3.fscItem == null)
                {
                    item3.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
                }

                if (item3.fscItem.swID == null)
                {
                    item3.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
                }

                if (item3.fscItem.fsc == null)
                {
                    item3.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                }
            }

            list2.OrderBy((BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided c) => c.fscItem.fsc.id).ToArray();
        }
        catch (Exception exception3)
        {
            Log.WarningException("SWTProcessorV3Impl.SWTProcessor()", exception3);
        }

        if (list2 != null)
        {
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item4 in list2)
            {
                IFSCProvided item = ConvertToIFSCProvided(item4);
                list.Add(item);
            }
        }

        return list;
    }

    public IList<IFSCProvided> DeserializeSWTCodesFromFiles(IList<string> filenames)
    {
        IList<IFSCProvided> list = new List<IFSCProvided>();
        IList<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> list2 = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        foreach (string filename in filenames)
        {
            using (StreamReader streamReader = new StreamReader(filename))
            {
                BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                list2.Add(item);
            }
        }

        foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item3 in list2)
        {
            IFSCProvided item2 = ConvertToIFSCProvided(item3);
            list.Add(item2);
        }

        return list;
    }

    public IFSCProvided DeserializeSWTCodeFromFile(string file)
    {
        IFSCProvided result = null;
        using (StreamReader streamReader = new StreamReader(file))
        {
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
            if (typeFSCProvided2 != null)
            {
                result = ConvertToIFSCProvided(typeFSCProvided2);
            }
        }

        return result;
    }

    public void GetSWTCodes(out IList<IFSCProvided> swtCodes)
    {
        swtCodes = GetSWTCodes(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator.ALL);
    }

    public bool CheckSWTCode(string applicationNo, string upgradeIndex)
    {
        IList<IFSCProvided> swtCodes = null;
        Log.Info("SWTProcessorV3Impl.CheckSWTCode()", "called for {0}:{1}", applicationNo, upgradeIndex);
        if (string.IsNullOrEmpty(applicationNo) || string.IsNullOrEmpty(upgradeIndex))
        {
            Log.Warning("SWTProcessorV3Impl.CheckSWTCode()", "either applicationNo or upgradeindex was incorrect");
            return false;
        }

        if (logic == null || logic.VecInfo == null)
        {
            Log.Warning("SWTProcessorV3Impl.CheckSWTCode()", "logic or vehicle was null");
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
                Log.Info("SWTProcessorV3Impl.CheckSWTCode()", "no fitting SWT code found for give application/upgradeindex");
            }
        }
        else
        {
            Log.Warning("SWTProcessorV3Impl.CheckSWTCode()", "no SWT codes available; check your connection");
        }

        return false;
    }

    public List<IFSCProvided> GetIFscProvidedList(string svin, string[] sHaendlernummer)
    {
        string method = Log.CurrentMethod();
        Log.Debug(method, string.Format("Start: {0}:{1}, {2}:{3}", "svin", svin, "sHaendlernummer", sHaendlernummer));
        string text = string.Empty;
        string vin = string.Empty;
        List<IFSCProvided> result = null;
        if (string.IsNullOrEmpty(svin) || (svin.Length != 7 && svin.Length != 17))
        {
            Log.Info(method, "vin was null or empty or was in incorrect length");
            return result;
        }

        if (svin.Length == 7)
        {
            text = svin;
            Log.Info(method, "Vin17 was empty, Vin7={0}", text);
        }
        else if (svin.Length == 17)
        {
            vin = svin;
            text = svin.Substring(10, 7);
        }

        List<IFSCProvided> result2 = null;
        try
        {
            SWTProcessorV3Impl swtProcessorV3 = new SWTProcessorV3Impl(null);
            SWTProcessorImpl swtProcessor = new SWTProcessorImpl(null);
            result2 = (ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.RheingoldSessionController.Logic.SetupSWTProcessorV1", defaultValue: false) ? swtProcessor.getFSCList(text)?.Select((BMW.Rheingold.InfoProvider.SWTOnline.typeFSCProvided c) => swtProcessor.ConvertFromtypeFSCProvidedToIFSCProvided(c)).ToList() : swtProcessorV3.getFSCList(text, vin, sHaendlernummer, BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator.ALL, null, null, 2)?.Select((BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided c) => swtProcessorV3.ConvertToIFSCProvided(c)).ToList());
        }
        catch (Exception exception)
        {
            Log.WarningException(method, exception);
        }

        Log.Debug(method, "End");
        return result2;
    }

    public BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] getFSCList(string vin7, string vin17, string[] internationalDealerNumber, BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator indicator, string applicationNo, string upgradeIndex, int retry)
    {
        List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> fscsFromWebService = GetFscsFromWebService(vin7, vin17, internationalDealerNumber, indicator, applicationNo, upgradeIndex, retry);
        Dictionary<(string, string), BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> prioritiser = new Dictionary<(string, string), BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        AddFscsToPrioritiser(fscsFromWebService);
        AddFscsToPrioritiser(GetFscsFromSWTCacheDirectory(vin7));
        AddFscsToPrioritiser(GetFscsFromCacheFile(vin7));
        fscsFromWebService = prioritiser.Values.ToList();
        try
        {
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item in fscsFromWebService)
            {
                if (item.fscItem == null)
                {
                    item.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
                }

                if (item.fscItem.swID == null)
                {
                    item.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
                }

                if (item.fscItem.fsc == null)
                {
                    item.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                }
            }

            return fscsFromWebService.OrderBy((BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided c) => c.fscItem.fsc.id).ToArray();
        }
        catch (Exception exception)
        {
            Log.WarningException("SWTProcessorV3Impl.getFSCList()", exception);
        }

        Log.Info("SWTProcessorV3Impl.getFSCList()", "Return unsorted fsc-list");
        return fscsFromWebService.ToArray();
        void AddFscsToPrioritiser(IEnumerable<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> fscs)
        {
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided fsc in fscs)
            {
                (string, string) key = (fsc.vinShort, fsc.fscItem.swID.applicationNo + fsc.fscItem.swID.upgradeIndex);
                if (!prioritiser.ContainsKey(key))
                {
                    prioritiser.Add(key, fsc);
                }
            }
        }
    }

    private List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> GetFscsFromCacheFile(string vin7)
    {
        string text = "SWTProcessorV3Impl.GetFscsFromCacheFile()";
        List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> list = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        try
        {
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array = null;
            string configString = ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheFilename", "..\\..\\..\\KMMdaten\\SWTCache.xml");
            if (File.Exists(configString))
            {
                listFSCProvided = DeSerialize(configString);
            }
            else
            {
                Log.Info(text, "no cache file found");
            }

            if (listFSCProvided != null)
            {
                foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] item in listFSCProvided)
                {
                    if (item != null && item.Length != 0 && string.Compare(item[0].vinShort, vin7, StringComparison.OrdinalIgnoreCase) == 0 && array == null)
                    {
                        array = item;
                        break;
                    }
                }

                if (array != null && array.Length != 0)
                {
                    list.AddRange(array);
                }
            }

            Log.Info(text, $"Retreived fscs from SWTCacheFile: ({list.Count})");
            LogFscs(text, list);
        }
        catch (Exception exception)
        {
            Log.WarningException(text, exception);
        }

        return list;
    }

    private List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> GetFscsFromSWTCacheDirectory(string vin7)
    {
        string text = "SWTProcessorV3Impl.GetFscsFromSWTCacheDirectory()";
        Log.Info(text, "Try to get the Fsc from SWTCatchDirectory");
        List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> list = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        try
        {
            string[] files = Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigSettings.getConfigString("BMW.Rheingold.InfoProvider.SWTProcessor.SWTCacheDirectory", "..\\..\\..\\KMMdaten\\SWT")), string.Format(CultureInfo.InvariantCulture, "{0}_*.xml", vin7));
            for (int i = 0; i < files.Length; i++)
            {
                using (StreamReader streamReader = new StreamReader(files[i]))
                {
                    BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = DeSerializeFSCProvidedParsed(streamReader.ReadToEnd().Replace("fscProvided", "typeFSCProvided"));
                    if (typeFSCProvided2 != null)
                    {
                        list.Add(typeFSCProvided2);
                    }
                }
            }

            Log.Info(text, $"Retreived fscs from SWTCacheDirecory: ({list.Count})");
            LogFscs(text, list);
        }
        catch (Exception exception)
        {
            Log.WarningException("SWTProcessorV3Impl.getFSCList()", exception);
        }

        return list;
    }

    private List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> GetFscsFromWebService(string vin7, string vin17, string[] internationalDealerNumber, BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator indicator, string applicationNo, string upgradeIndex, int retry)
    {
        List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> list = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        string method = "SWTProcessorV3Impl.GetFscsFromWebService()";
        try
        {
            Log.Info(method, string.Format("Input svin: {0}. vin17: {1}. International Dealer Numbers: {2}. Indicator: {3}. ApplicationNo: {4}. UpgradeIndex: {5}. retry: {6}.", vin7, vin17, string.Join(", ", internationalDealerNumber), indicator, applicationNo, upgradeIndex, retry));
            if (ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.OnlineMode", defaultValue: true))
            {
                BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array = null;
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.SWTV3, out var networkCredentials, out var urls);
                if (urls != null)
                {
                    string[] array2 = urls;
                    foreach (string text in array2)
                    {
                        if (array == null)
                        {
                            Log.Info(method, "Request FSCList from url:{0}", text);
                            array = RequestFSCList(vin7, vin17, text, internationalDealerNumber, indicator, applicationNo, upgradeIndex, networkCredentials, retry);
                        }
                    }
                }
                else
                {
                    Log.Warning(method, "Request FSCList from url:", "No TricZentral url found to get FSCList");
                }

                if (array != null && array.Length != 0)
                {
                    list.AddRange(array);
                }
            }
            else
            {
                Log.Info(method, "Offline mode.");
            }
        }
        catch (Exception exception)
        {
            Log.WarningException(method, exception);
        }

        return list;
    }

    public BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] RequestFSCList(string vin7, string vin17, string url, string[] internationalDealerNumber, BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator indicator, string applicationNo, string upgradeIndex, NetworkCredential networkCredentials, int maxRetry)
    {
        string text = "SWTProcessorV3Impl.RequestFSCList()";
        if (string.IsNullOrEmpty(vin7))
        {
            Log.Info(text, "vin7 is null");
            return null;
        }

        if (string.IsNullOrEmpty(vin17))
        {
            Log.Info(text, "vin17 is null");
            return null;
        }

        try
        {
            string countryCode = Dealer.DealerInstance?.DealerData?.OutletCountry ?? "";
            Log.Info(text, "url " + url + ", countryCode " + countryCode + ".");
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] fscArray = null;
            BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType swId = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
            swId.applicationNo = applicationNo;
            swId.upgradeIndex = upgradeIndex;
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeSchemaVersionReference typeRef = new BMW.Rheingold.InfoProvider.SWTOnlineV301.typeSchemaVersionReference();
            typeRef.refSchema = "fsc";
            typeRef.version = "03.02.00";
            if (internationalDealerNumber == null || internationalDealerNumber.Length == 0)
            {
                internationalDealerNumber = Dealer.DealerInstance.RetrieveInternationalDealerNumbers().ToArray();
            }

            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeError typeError2 = null;
            using (new ClientBaseCertificateValidator(url, enabledCustomCheck: false))
            {
                Log.Info(text, "Download Fsc for VIN7:" + vin7 + ", VIN17:" + vin17 + ",url:" + url + ", dealerNr:" + internationalDealerNumber.ToStringItems() + ", indicator:" + indicator.ToString() + ", AppNr:" + applicationNo + ", Ui:" + upgradeIndex);
                bool preAuthenticate = networkCredentials != null;
                typeError2 = ExecuteWebCall((SWTV3Service serviceClient) => serviceClient.getFSCList(vin7, vin17, ref typeRef, internationalDealerNumber.ToArray(), indicator, "C:\\Temp", swId, countryCode, out fscArray), url, networkCredentials, BackendServiceType.SWTV3, preAuthenticate, doLogging: false, -1, maxRetry, "RequestFSCList").Response;
            }

            if (typeError2 != null)
            {
                Log.Warning(text, "webservice exception error was: {0} {1} {2}", typeError2.errorCode, typeError2.errorDescription, typeError2.errorCategory.ToString());
            }

            Log.Info(text, $"Retreived fscs from Webservice: ({fscArray?.Count()})");
            LogFscs(text, fscArray?.ToList());
            return fscArray;
        }
        catch (Exception exception)
        {
            Log.WarningException(text, exception);
        }

        return null;
    }

    private static void LogFscs(string methodname, List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> fscArray)
    {
        if (fscArray == null)
        {
            return;
        }

        foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided item in fscArray)
        {
            Log.Info(methodname, "fsc.partNo {0}", item.partNo);
            if (item.fscItem != null)
            {
                Log.Info(methodname, "fsc is {0}{1}:{2}:{3}:{4}", item.fscItem.swID.applicationNo, item.fscItem.swID.upgradeIndex, item.fscItem.fsc.id, item.fscItem.fsc.code, item.fscItem.fsc.Value);
            }
        }
    }

    public void SerializeSWTCodeToFile(string file, IFSCProvided fsc)
    {
        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = null;
        using (StreamWriter streamWriter = new StreamWriter(file))
        {
            XmlAttributes xmlAttributes = new XmlAttributes();
            XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
            xmlAttributes.Xmlns = false;
            xmlAttributes.XmlType = new XmlTypeAttribute
            {
                Namespace = ""
            };
            xmlAttributeOverrides.Add(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided), xmlAttributes);
            xmlAttributeOverrides.Add(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType), xmlAttributes);
            xmlAttributeOverrides.Add(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType), xmlAttributes);
            xmlAttributeOverrides.Add(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType), xmlAttributes);
            xmlAttributeOverrides.Add(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.certType), xmlAttributes);
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided), xmlAttributeOverrides);
            XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[1] { XmlQualifiedName.Empty });
            typeFSCProvided2 = ConvertFromIFSCProvidedTotypeFSCProvided(fsc);
            xmlSerializer.Serialize(streamWriter, typeFSCProvided2, namespaces);
            streamWriter.Close();
            streamWriter?.Dispose();
        }
    }

    private BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided ConvertFromIFSCProvidedTotypeFSCProvided(IFSCProvided providedFSC)
    {
        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = new BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided();
        if (providedFSC.Certificate != null)
        {
            typeFSCProvided2.certificate = new BMW.Rheingold.InfoProvider.SWTOnlineV301.certType();
            typeFSCProvided2.certificate.code = providedFSC.Certificate.Code;
            typeFSCProvided2.certificate.serial = providedFSC.Certificate.Serial;
            typeFSCProvided2.certificate.Value = providedFSC.Certificate.Value;
        }

        if (providedFSC.RootCertificate != null)
        {
            typeFSCProvided2.rootCertificate = new BMW.Rheingold.InfoProvider.SWTOnlineV301.certType();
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
            typeFSCProvided2.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
            typeFSCProvided2.fscItem.buildPurpose = providedFSC.FscItem.BuildPurpose;
            typeFSCProvided2.fscItem.diagnoseAddr = providedFSC.FscItem.DiagnoseAddr;
            typeFSCProvided2.fscItem.ecuData = providedFSC.FscItem.EcuData;
            typeFSCProvided2.fscItem.genTime = providedFSC.FscItem.GenTime;
            typeFSCProvided2.fscItem.Individualization = providedFSC.FscItem.Individualization;
            typeFSCProvided2.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
            if (providedFSC.FscItem.SwID != null)
            {
                typeFSCProvided2.fscItem.swID.applicationNo = providedFSC.FscItem.SwID.ApplicationNo;
                typeFSCProvided2.fscItem.swID.upgradeIndex = providedFSC.FscItem.SwID.UpgradeIndex;
            }

            if (providedFSC.FscItem.Fsc != null)
            {
                typeFSCProvided2.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                typeFSCProvided2.fscItem.fsc.code = providedFSC.FscItem.Fsc.Code;
                typeFSCProvided2.fscItem.fsc.id = providedFSC.FscItem.Fsc.Id;
                typeFSCProvided2.fscItem.fsc.Value = providedFSC.FscItem.Fsc.Value;
            }
        }

        return typeFSCProvided2;
    }

    private static List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]> DeSerialize(string filename)
    {
        try
        {
            new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]>();
            XmlTextReader xmlTextReader = new XmlTextReader(filename);
            List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]> result = (List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]>)new XmlSerializer(typeof(List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[]>)).Deserialize(xmlTextReader);
            xmlTextReader.Close();
            return result;
        }
        catch (Exception exception)
        {
            Log.WarningException("SWTProcessorV3Impl.DeSerialize()", exception);
        }

        return null;
    }

    private static BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided DeSerializeFSCProvided(string filename)
    {
        try
        {
            XDocument xDocument = XDocument.Load(filename);
            foreach (XElement item in xDocument.Descendants("fscItem"))
            {
                BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = new BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided();
                typeFSCProvided2.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
                typeFSCProvided2.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                typeFSCProvided2.certificate = new BMW.Rheingold.InfoProvider.SWTOnlineV301.certType();
                typeFSCProvided2.vinShort = xDocument.Root.Element("vinShort").Value;
                typeFSCProvided2.dealerNo = xDocument.Root.Attribute("dealerNo").Value;
                typeFSCProvided2.partNo = xDocument.Root.Attribute("partNo").Value;
                typeFSCProvided2.custOrderID = xDocument.Root.Attribute("custOrderID").Value;
                typeFSCProvided2.requestID = xDocument.Root.Attribute("requestID")?.Value;
                typeFSCProvided2.orderID = xDocument.Root.Attribute("orderID").Value;
                typeFSCProvided2.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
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
            Log.WarningException("SWTProcessorV3Impl.DeSerializeFSC()", exception);
        }

        return null;
    }

    private static BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided DeSerializeFSCProvidedParsed(string content)
    {
        try
        {
            XDocument xDocument = XDocument.Parse(content);
            foreach (XElement item in xDocument.Descendants("fscItem"))
            {
                BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 = new BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided();
                typeFSCProvided2.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
                typeFSCProvided2.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                typeFSCProvided2.certificate = new BMW.Rheingold.InfoProvider.SWTOnlineV301.certType();
                typeFSCProvided2.vinShort = xDocument.Root.Element("vinShort").Value;
                typeFSCProvided2.dealerNo = xDocument.Root.Attribute("dealerNo").Value;
                typeFSCProvided2.partNo = xDocument.Root.Attribute("partNo").Value;
                typeFSCProvided2.custOrderID = xDocument.Root.Attribute("custOrderID").Value;
                typeFSCProvided2.requestID = xDocument.Root.Attribute("requestID")?.Value;
                typeFSCProvided2.orderID = xDocument.Root.Attribute("orderID").Value;
                typeFSCProvided2.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
                foreach (XElement item2 in item.Descendants("diagnoseAddr"))
                {
                    typeFSCProvided2.fscItem.diagnoseAddr = item2.Value;
                }

                foreach (XElement item3 in item.Descendants("fsc"))
                {
                    typeFSCProvided2.fscItem.fsc.id = item3.Attribute("id").Value;
                    typeFSCProvided2.fscItem.fsc.code = item3.Attribute("code").Value;
                    typeFSCProvided2.fscItem.fsc.Value = item3.Value;
                }

                foreach (XElement item4 in item.Descendants("swID"))
                {
                    typeFSCProvided2.fscItem.swID.applicationNo = item4.Element("applicationNo").Value;
                    typeFSCProvided2.fscItem.swID.upgradeIndex = item4.Element("upgradeIndex").Value;
                }

                foreach (XElement item5 in xDocument.Root.Descendants("certificate"))
                {
                    typeFSCProvided2.certificate.serial = item5.Attribute("serial").Value;
                    typeFSCProvided2.certificate.code = item5.Attribute("code").Value;
                    typeFSCProvided2.certificate.Value = item5.Value;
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
            Log.WarningException("SWTProcessorV3Impl.DeSerializeFSC()", exception);
        }

        return null;
    }

    private IList<IFSCProvided> GetSWTCodes(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator type)
    {
        IList<IFSCProvided> list = new List<IFSCProvided>();
        if (logic == null || logic.VecInfo == null)
        {
            throw new ArgumentNullException("Either logic or vecinfo context was null");
        }

        string[] internationalDealerNumber = Dealer.DealerInstance.RetrieveInternationalDealerNumbers().ToArray();
        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] fSCList = getFSCList(logic.VecInfo.VIN7, logic.VecInfo.VIN17, internationalDealerNumber, type, null, null, 3);
        if (fSCList != null)
        {
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array = fSCList;
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided provided in array)
            {
                IFSCProvided item = ConvertToIFSCProvided(provided);
                list.Add(item);
            }
        }

        return list;
    }

    public IFSCProvided ConvertToIFSCProvided(BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided provided)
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

    private string getFSCList(string vin7, string vin17, string[] internationalDealerNumber, string applicationNo, string upgradeIndex, string type, int maxRetry, out List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided> fscPL)
    {
        string method = "SWTProcessorV3Impl.getFSCList()";
        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeError typeError2 = null;
        string text = null;
        fscPL = new List<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided>();
        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] fscArray = null;
        try
        {
            if (!ConfigSettings.getConfigStringAsBoolean("BMW.Rheingold.OnlineMode", defaultValue: true))
            {
                text = "IST-0002";
                Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Error '{0}': offline mode, function exit without executing", text);
                return text;
            }

            InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.SWTV3, out var networkCredentials, out var urls);
            if (urls == null || urls.Count() <= 0)
            {
                text = "IST-0001";
                Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Error '{0}': list of url is empty", text);
                return text;
            }

            string[] array = urls;
            foreach (string text2 in array)
            {
                if (fscArray != null)
                {
                    continue;
                }

                Log.Info("SWTProcessorV3Impl.getFSCListRef()", "Download REF Fsc for VIN7:\"{0}\", VIN17:\"{1}\",url:\"{2}\", dealerNr:\"{3}\", AppNr:\"{4}\", Ui:\"{5}\", typeResourceIndicator:\"{6}\"", vin7, vin17, text2, internationalDealerNumber.ToStringItems(), applicationNo, upgradeIndex, type);
                int num = 0;
                do
                {
                    try
                    {
                        string countryCode = Dealer.DealerInstance?.DealerData?.OutletCountry ?? "";
                        Log.Info(method, $"Retry {num},  url {text2}, countryCode {countryCode}.");
                        BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType swId = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
                        swId.applicationNo = applicationNo;
                        swId.upgradeIndex = upgradeIndex;
                        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeSchemaVersionReference typeRef = new BMW.Rheingold.InfoProvider.SWTOnlineV301.typeSchemaVersionReference();
                        typeRef.refSchema = "fsc";
                        typeRef.version = "03.02.00";
                        Enum.TryParse<BMW.Rheingold.InfoProvider.SWTOnlineV301.typeResourceIndicator>(type, out var fscType2);
                        using (new ClientBaseCertificateValidator(text2, enabledCustomCheck: false))
                        {
                            typeError2 = ExecuteWebCall((SWTV3Service serviceClient) => serviceClient.getFSCList(vin7, vin17, ref typeRef, internationalDealerNumber, fscType2, "C:\\Temp", swId, countryCode, out fscArray), text2, networkCredentials, BackendServiceType.SWTV3, preAuthenticate: true, doLogging: false, -1, -1, "getFSCList").Response;
                        }

                        if (typeError2 != null)
                        {
                            Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Webservice exception error was: {0} {1} {2}", typeError2.errorCode, typeError2.errorDescription, typeError2.errorCategory.ToString());
                        }

                        BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array2 = fscArray;
                        foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided2 in array2)
                        {
                            Log.Info("SWTProcessorV3Impl.getFSCListRef()", "retrieved fsc via TRIC fsc.partNo {0}", typeFSCProvided2.partNo);
                            if (typeFSCProvided2.fscItem != null)
                            {
                                Log.Info("SWTProcessorV3Impl.getFSCListRef()", "fsc is {0}{1}:{2}:{3}:{4}", typeFSCProvided2.fscItem.swID.applicationNo, typeFSCProvided2.fscItem.swID.upgradeIndex, typeFSCProvided2.fscItem.fsc.id, typeFSCProvided2.fscItem.fsc.code, typeFSCProvided2.fscItem.fsc.Value);
                            }
                        }

                        if (fscArray != null && fscArray.Length != 0)
                        {
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("SWTProcessorV3Impl.getFSCListRef()", "Retry {0}, exception: {1}", num, ex.Message);
                        text = "IST-0005";
                    }

                    num++;
                }
                while (num < maxRetry);
            }
        }
        catch (Exception exception)
        {
            text = "IST-0003";
            Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Error '{0}': exception occurred during the execution", text);
            Log.WarningException("SWTProcessorV3Impl.getFSCListRef()", exception);
            return text;
        }

        if (fscArray != null && fscArray.Any())
        {
            BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided[] array2 = fscArray;
            foreach (BMW.Rheingold.InfoProvider.SWTOnlineV301.typeFSCProvided typeFSCProvided3 in array2)
            {
                if (typeFSCProvided3.fscItem == null)
                {
                    typeFSCProvided3.fscItem = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscItemType();
                }

                if (typeFSCProvided3.fscItem.swID == null)
                {
                    typeFSCProvided3.fscItem.swID = new BMW.Rheingold.InfoProvider.SWTOnlineV301.swIdType();
                }

                if (typeFSCProvided3.fscItem.fsc == null)
                {
                    typeFSCProvided3.fscItem.fsc = new BMW.Rheingold.InfoProvider.SWTOnlineV301.fscType();
                }
            }

            fscPL = fscArray.ToList();
            return null;
        }

        if (typeError2 != null)
        {
            text = typeError2.errorCode;
        }
        else if (text == "IST-0005")
        {
            Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Error '{0}': impossible to connect to the WebService", text);
        }
        else
        {
            text = "IST-0004";
            Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "Error '{0}': no FSC received from the WebService", text);
        }

        Log.Warning("SWTProcessorV3Impl.getFSCListRef()", "REF FSC not received. Error code " + text);
        return text;
    }
}