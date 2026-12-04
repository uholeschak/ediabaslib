using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.DatabaseProvider.Dealer;
using BMW.Rheingold.CoreFramework.Interaction.Models;
using BMW.Rheingold.CoreFramework.Localization;
using BMW.Rheingold.Programming.ProgrammingEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;

namespace BMW.Rheingold.Programming.Helpers
{
    public static class CommonServiceHelper
    {
        public static string GetIdentificationStringOfClient()
        {
            BMW.Rheingold.CoreFramework.LicenseManagement.CharacteristicsGenerator characteristicsGenerator = new BMW.Rheingold.CoreFramework.LicenseManagement.CharacteristicsGenerator();
            //[-] Dealer dealerInstance = Dealer.DealerInstance;
            string text = Convert.ToBase64String(characteristicsGenerator.GetComputerCharacteristics());
            string text2 = ((Environment.MachineName.Count() > 15) ? Environment.MachineName.Substring(0, 15) : Environment.MachineName);
            //[-] string text3 = (string.IsNullOrEmpty(dealerInstance?.DealerData?.OutletNumber) ? "outlet" : dealerInstance?.DealerData?.OutletNumber);
            //[+] string text3 = "outlet";
            string text3 = "outlet";
            return text3 + ";#" + text + ";#" + text2;
        }

        public static string GetIdentificationStringOfSystem()
        {
            return ConfigSettings.OperationalMode.ToString() + "-OSS;#" + TryGetVersionInformation();
        }

        internal static string TryGetVersionInformation()
        {
            try
            {
                FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo((Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).Location);
                int fileMajorPart = versionInfo.FileMajorPart;
                int fileMinorPart = versionInfo.FileMinorPart;
                int productBuildPart = versionInfo.ProductBuildPart;
                int productPrivatePart = versionInfo.ProductPrivatePart;
                //[-] string format = "{0}.{1:00}.{2:00}.{3}";
                //[-] return new VersionInformation(string.Format(CultureInfo.InvariantCulture, format, fileMajorPart, fileMinorPart, productBuildPart, productPrivatePart), ConfigSettings.GetIstaConfigString("ProductVersion", null), ConfigSettings.GetIstaConfigString("DataVersion", null), ConfigSettings.GetIstaConfigString("MainProductVersion", null), ConfigSettings.GetIstaConfigString("SWIData", null), DatabaseProviderFactory.Instance, ConfigSettings.GetIstaConfigString("SWIVersionQueue", null)).FastaSystemVersion;
                //[+] return "versionInformation";
                return "versionInformation";
            }
            catch (Exception exception)
            {
                Log.ErrorException(string.Format("{0}.{1}()", "CommonServiceHelper", "TryGetVersionInformation"), exception);
                return "versionInformation";
            }
        }

        internal static void ShowBackgroundProcessOngoing(ProgrammingSession session, string descriptionId, IList<string> languages, Action executingAction)
        {
            InteractionProgressModel interactionProgressModel = new InteractionProgressModel();
            interactionProgressModel.Title = new FormatedData("#BackgroundProcessOngoing").Localize(languages)[0].TextItem;
            interactionProgressModel.Description = new FormatedData(descriptionId).Localize(languages)[0].TextItem;
            interactionProgressModel.IsIndeterminate = true;
            //[-] session.Services.InteractionService.Register(interactionProgressModel);
            try
            {
                executingAction?.Invoke();
            }
            finally
            {
                //[-] session.Services.InteractionService.Deregister(interactionProgressModel);
            }
        }

        public static List<string> ExtractJsonZipFile(string filePath, string targetDirectoryPath)
        {
            string empty = string.Empty;
            List<string> list = new List<string>();
            list.Add(filePath);
            if (!Path.GetExtension(filePath).ToLower().Equals(".zip"))
            {
                return list;
            }
            list.Clear();
            ZipArchive val = ZipFile.OpenRead(filePath);
            try
            {
                foreach (ZipArchiveEntry entry in val.Entries)
                {
                    empty = entry.Name;
                    if (!empty.EndsWith(".json"))
                    {
                        File.Delete(Path.Combine(targetDirectoryPath, empty));
                        empty += ".json";
                    }
                    string text = Path.Combine(targetDirectoryPath, empty);
                    File.Delete(text);
                    list.Add(text);
                }
                ZipFile.ExtractToDirectory(filePath, targetDirectoryPath);
                return list;
            }
            finally
            {
                ((IDisposable)val)?.Dispose();
            }
        }

        public static string GetDomainUrl(string url)
        {
            if (!string.IsNullOrEmpty(url) && url.Length > 18)
            {
                return url.Substring(0, url.Length - 18);
            }
            return url;
        }
    }
}
