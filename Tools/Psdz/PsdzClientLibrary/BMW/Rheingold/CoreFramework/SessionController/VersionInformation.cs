using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using PsdzClient;

namespace BMW.Rheingold.CoreFramework.SessionController
{
    public class VersionInformation
    {
        public const string NoVersion = "--";

        public string AssemblyVersion { get; private set; }

        public string AssemblyVersionWithoutRevision { get; private set; }

        public string DataBaseDiagDocVersion { get; private set; }

        public string DataBaseDiagDocUpdateVersion { get; private set; }

        public string DataBaseStreamDataVersion { get; private set; }

        public string DataBaseXmlValueVersion { get; private set; }

        public IDictionary<string, DataBaseLanguageVersion> DataBaseLangVersion { get; private set; }

        public string LauncherProductVersion { get; private set; }

        public string LauncherMainProductVersion { get; private set; }

        public string LauncherDataVersion { get; private set; }

        public string LauncherSwiDataVersion { get; private set; }

        public string LauncherSwiInstallationQueue { get; private set; }

        public string LauncherLangVersion { get; private set; }

        public string FastaVersionLanguage { get; private set; }

        public string FastaSystemVersion { get; private set; }

        public string FastaGlobalDataVersion { get; private set; }

        public string FastaProcessDataVersion { get; private set; }

        public string FastaFlashDataVersion { get; private set; }

        public string FastaLanguageDataVersion { get; private set; }

        public string PsdzVersion { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        [PreserveSource(Hint = "IDatabaseProvider replaced", SignatureModified = true)]
        public VersionInformation(string assembly, string productLauncher, string dataLauncher, string mainProductLauncher, string swiLauncher, PsdzDatabase database, string swiInstallationQueueLauncher)
        {
            SetupDatabaseVersions(database);
            AssemblyVersion = assembly;
            LauncherSwiDataVersion = swiLauncher;
            if (string.IsNullOrEmpty(LauncherSwiDataVersion))
            {
                LauncherSwiDataVersion = ConfigSettings.GetSwiDataUX();
            }
            if (ConfigSettings.IsLightModeActive && string.IsNullOrEmpty(LauncherSwiDataVersion))
            {
                LauncherSwiDataVersion = ConfigSettings.GetSwiDataRSU();
            }
            LauncherSwiInstallationQueue = swiInstallationQueueLauncher;
            LauncherDataVersion = dataLauncher;
            LauncherProductVersion = productLauncher;
            LauncherMainProductVersion = mainProductLauncher;
            string[] array = (FastaSystemVersion = LauncherProductVersion ?? AssemblyVersion).Split('.');
            string text2 = string.Empty;
            if (array.Length >= 3)
            {
                text2 = $"{array[0]}.{array[1]}.{array[2]}";
            }
            if (DataBaseDiagDocVersion == null)
            {
                FastaGlobalDataVersion = "--";
                FastaProcessDataVersion = ProcessDataVersionPrefix() + "--";
                FastaLanguageDataVersion = "--";
            }
            else
            {
                FastaGlobalDataVersion = LauncherDataVersion ?? DataBaseDiagDocUpdateVersion ?? DataBaseDiagDocVersion;
                FastaProcessDataVersion = ProcessDataVersionPrefix() + text2;
            }
            FastaFlashDataVersion = LauncherSwiDataVersion;
            AssemblyVersionWithoutRevision = GetAssemblyVersionWithoutRevisionId(assembly);
            PsdzVersion = GetPsdzVersion() ?? "--";
        }

        private string ProcessDataVersionPrefix()
        {
            return "R";
        }

        public string SystemVersionSuffix()
        {
            return "Z";
        }

        private string ExtractMajorMinor(string version)
        {
            string[] array = version.Split('.');
            if (array.Length >= 2)
            {
                return array[0] + "." + array[1];
            }
            string text = ((array.Length != 1) ? string.Empty : array[0]);
            Log.Error("ExtractMajorMinor()", "Failed to extract major and minor version from \"{0}\", returning \"{1}\".", version, text);
            return text;
        }

        [PreserveSource(Hint = "IDatabaseProvider replaced", SignatureModified = true)]
        private void SetupDatabaseVersions(PsdzDatabase database)
        {
            DataBaseLangVersion = new Dictionary<string, DataBaseLanguageVersion>();
            IEnumerable<IDatabaseInformationObject> databaseMetaData = database.DatabaseMetaData;
            if (!databaseMetaData.Any())
            {
                return;
            }
            switch (database.DatabaseAccessType)
            {
                case DatabaseType.SQLite:
                    SQLiteVersionHandling(databaseMetaData);
                    break;
                case DatabaseType.PostGre:
                    {
                        string text = (DataBaseStreamDataVersion = databaseMetaData.First().VersionString);
                        string dataBaseDiagDocVersion = (DataBaseXmlValueVersion = text);
                        DataBaseDiagDocVersion = dataBaseDiagDocVersion;
                        {
                            foreach (object value in Enum.GetValues(typeof(EnumConfigTypes)))
                            {
                                string text3 = value.ToString().Replace('_', '-');
                                LanguageEnumConverter.ConvertFromCultureLanguageCodeToDBLanguageExtension(text3);
                                AddDataBaseVersion(text3, DataBaseDiagDocVersion, DataBaseDiagDocVersion);
                            }
                            break;
                        }
                    }
            }
        }

        private void SQLiteVersionHandling(IEnumerable<IDatabaseInformationObject> dbInformation)
        {
            IDatabaseInformationObject databaseInformationObject = dbInformation.FirstOrDefault((IDatabaseInformationObject item) => item.DatabaseType == DatabaseTypes.DiagDocDb);
            if (databaseInformationObject != null)
            {
                DataBaseDiagDocVersion = databaseInformationObject.VersionString;
            }
            IDatabaseInformationObject databaseInformationObject2 = dbInformation.FirstOrDefault((IDatabaseInformationObject item) => item.DatabaseType == DatabaseTypes.XmlValuePrimitive && "OTHER".Equals(item.Language));
            if (databaseInformationObject2 != null)
            {
                DataBaseXmlValueVersion = databaseInformationObject2.VersionString;
            }
            IDatabaseInformationObject databaseInformationObject3 = dbInformation.FirstOrDefault((IDatabaseInformationObject item) => item.DatabaseType == DatabaseTypes.StreamDataPrimitive && "OTHER".Equals(item.Language));
            if (databaseInformationObject3 != null)
            {
                DataBaseStreamDataVersion = databaseInformationObject3.VersionString;
            }
            foreach (object value in Enum.GetValues(typeof(EnumConfigTypes)))
            {
                string text = value.ToString().Replace('_', '-');
                string langDB = LanguageEnumConverter.ConvertFromCultureLanguageCodeToDBLanguageExtension(text);
                databaseInformationObject2 = dbInformation.FirstOrDefault((IDatabaseInformationObject item) => item.DatabaseType == DatabaseTypes.XmlValuePrimitive && langDB.Equals(item.Language));
                databaseInformationObject3 = dbInformation.FirstOrDefault((IDatabaseInformationObject item) => item.DatabaseType == DatabaseTypes.StreamDataPrimitive && langDB.Equals(item.Language));
                if (databaseInformationObject3 != null && databaseInformationObject2 != null)
                {
                    AddDataBaseVersion(text, databaseInformationObject3.VersionString, databaseInformationObject2.VersionString);
                }
            }
        }

        public void SetLauncherLangVersion(string lang, string version)
        {
            FastaVersionLanguage = lang;
            LauncherLangVersion = version;
            if (DataBaseDiagDocVersion != null)
            {
                if (LauncherLangVersion != null)
                {
                    FastaLanguageDataVersion = LauncherLangVersion;
                }
                else if (DataBaseLangVersion.ContainsKey(lang))
                {
                    FastaLanguageDataVersion = DataBaseLangVersion[lang].XmlValue;
                }
                else
                {
                    FastaLanguageDataVersion = "--";
                }
            }
        }

        private void AddDataBaseVersion(string lang, string streamdata, string xmlvalue)
        {
            if (!DataBaseLangVersion.ContainsKey(lang))
            {
                DataBaseLangVersion.Add(lang, new DataBaseLanguageVersion(streamdata, xmlvalue));
                if (lang.Equals(FastaVersionLanguage) && (FastaLanguageDataVersion == null || FastaLanguageDataVersion.Equals("--")))
                {
                    FastaLanguageDataVersion = xmlvalue;
                }
            }
        }

        public virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string GetAssemblyVersionWithoutRevisionId(string assemblyVersion)
        {
            if (string.IsNullOrEmpty(assemblyVersion))
            {
                return "--";
            }
            return string.Join(".", assemblyVersion.Split('.').Take(3));
        }

        private static string GetWebServiceJar()
        {
            string fullPath = Path.GetFullPath(ConfigSettings.getPathString("BMW.Rheingold.Programming.PsdzWebservice.Directory", "..\\..\\..\\PSdZ\\WebService"));
            if (!Directory.Exists(fullPath))
            {
                Log.Error(Log.CurrentMethod(), "Directory " + fullPath + " does not exists. You can check your BMW_RHEINGOLD_PROGRAMMING_PSDZWEBSERVICE_DIRECTORY registry key.");
                return null;
            }
            string text = Directory.GetFiles(fullPath, "Psdz-Webservice-*.jar").FirstOrDefault();
            if (text == null)
            {
                Log.Error(Log.CurrentMethod(), "Psdz-Webservice JAR not found.");
                return null;
            }
            return text;
        }

        public static string GetPsdzVersion()
        {
            //IL_005e: Unknown result type (might be due to invalid IL or missing references)
            //IL_0065: Expected O, but got Unknown
            try
            {
                ZipArchive val = ZipFile.OpenRead(GetWebServiceJar());
                try
                {
                    ZipArchiveEntry val2 = val.Entries.FirstOrDefault((ZipArchiveEntry e) => e.FullName.StartsWith("BOOT-INF/lib/psdz-api-") && e.FullName.EndsWith(".jar"));
                    if (val2 == null)
                    {
                        Log.Error(Log.CurrentMethod(), "psdz-api JAR not found inside Webservice.");
                        return null;
                    }
                    using (Stream stream = val2.Open())
                    {
                        ZipArchive val3 = new ZipArchive(stream, (ZipArchiveMode)0);
                        try
                        {
                            ZipArchiveEntry entry = val3.GetEntry("META-INF/MANIFEST.MF");
                            if (entry == null)
                            {
                                Log.Error(Log.CurrentMethod(), "MANIFEST.MF not found inside psdz-api JAR.");
                                return null;
                            }
                            using (StreamReader streamReader = new StreamReader(entry.Open()))
                            {
                                while (!streamReader.EndOfStream)
                                {
                                    string text = streamReader.ReadLine();
                                    if (text != null && text.StartsWith("Implementation-Version:"))
                                    {
                                        return text.Replace("Implementation-Version:", "").Trim();
                                    }
                                }
                            }
                        }
                        finally
                        {
                            ((IDisposable)val3)?.Dispose();
                        }
                    }
                }
                finally
                {
                    ((IDisposable)val)?.Dispose();
                }
                Log.Error(Log.CurrentMethod(), "Implementation-Version not found.");
                return null;
            }
            catch (Exception ex)
            {
                Log.Error(Log.CurrentMethod(), "Failed to read PSDZ version.", ex);
                return null;
            }
        }
    }
}
