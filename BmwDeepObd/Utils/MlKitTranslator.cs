using System;
using System.Collections.Generic;
using Android.Content;
using Android.Gms.Tasks;
using Xamarin.Google.MLKit.Common.Model;
using Xamarin.Google.MLKit.Common.SDKInternal;
using Xamarin.Google.MLKit.NL.Translate;

namespace BmwDeepObd
{
    /// <summary>
    /// On-device German translation with Google ML Kit.
    /// The language model is downloaded once (about 30 MB per language), after that no network access is required.
    /// All methods are blocking and must not be called from the UI thread.
    /// ML Kit sends diagnostic and usage data to Google. Its automatic start (MlKitInitProvider) is removed in the manifest,
    /// ML Kit is only initialized and used after the user agreed to this data collection (opt-in).
    /// </summary>
    public static class MlKitTranslator
    {
        public const int MaxStringsPerRequest = 50;
        private const string PrefsName = "mlkit_translator";
        private const string PrefsConsent = "data_consent";
        private static readonly object TranslatorLock = new object();
        private static bool _initialized;
        private static ITranslator _translator;
        private static string _translatorTargetLang;

        public static List<string> GetLanguages()
        {
            List<string> langList = new List<string>();
            try
            {
                IList<string> allLanguages = TranslateLanguage.AllLanguages;
                if (allLanguages != null)
                {
                    langList.AddRange(allLanguages);
                }
            }
            catch (Exception)
            {
                // ignored
            }

            if (langList.Count == 0)
            {
                langList.Add(TranslateLanguage.English);
            }

            return langList;
        }

        /// <summary>
        /// True if the user agreed that ML Kit sends diagnostic and usage data to Google.
        /// </summary>
        public static bool HasConsent(Context context = null)
        {
            try
            {
                ISharedPreferences prefs = (context ?? Android.App.Application.Context).GetSharedPreferences(PrefsName, FileCreationMode.Private);
                return prefs?.GetBoolean(PrefsConsent, false) ?? false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void SetConsent(Context context, bool consent)
        {
            try
            {
                ISharedPreferences prefs = (context ?? Android.App.Application.Context).GetSharedPreferences(PrefsName, FileCreationMode.Private);
                ISharedPreferencesEditor editor = prefs?.Edit();
                editor?.PutBoolean(PrefsConsent, consent);
                editor?.Apply();
            }
            catch (Exception)
            {
                // ignored
            }

            if (!consent)
            {
                CloseTranslator();
            }
        }

        public static List<string> Translate(List<string> textList, string targetLang, out string errorMessage)
        {
            errorMessage = null;
            if (!HasConsent())
            {
                errorMessage = "No consent for the ML Kit data collection";
                return null;
            }

            try
            {
                lock (TranslatorLock)
                {
                    if (!_initialized)
                    {
                        MlKitContext.InitializeIfNeeded(Android.App.Application.Context);
                        _initialized = true;
                    }

                    ITranslator translator = GetTranslator(targetLang);
                    if (translator == null)
                    {
                        errorMessage = "No translator";
                        return null;
                    }

                    DownloadConditions conditions = new DownloadConditions.Builder().Build();
                    TasksClass.Await(translator.DownloadModelIfNeeded(conditions));

                    // Start all translations first and wait for the results afterwards,
                    // waiting for each text before starting the next one is much slower.
                    // Identical texts are translated only once.
                    Dictionary<string, Android.Gms.Tasks.Task> taskDict = new Dictionary<string, Android.Gms.Tasks.Task>();
                    foreach (string text in textList)
                    {
                        if (string.IsNullOrWhiteSpace(text))
                        {
                            continue;
                        }

                        string request = text.TrimEnd();
                        if (!taskDict.ContainsKey(request))
                        {
                            taskDict.Add(request, translator.Translate(request));
                        }
                    }

                    Dictionary<string, string> translationDict = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, Android.Gms.Tasks.Task> entry in taskDict)
                    {
                        Java.Lang.Object result = TasksClass.Await(entry.Value);
                        translationDict[entry.Key] = result?.ToString();
                    }

                    List<string> resultList = new List<string>();
                    foreach (string text in textList)
                    {
                        if (string.IsNullOrWhiteSpace(text))
                        {
                            resultList.Add(text ?? string.Empty);
                            continue;
                        }

                        translationDict.TryGetValue(text.TrimEnd(), out string translation);
                        resultList.Add(string.IsNullOrEmpty(translation) ? text : translation);
                    }

                    return resultList;
                }
            }
            catch (Exception ex)
            {
                errorMessage = EdiabasLib.EdiabasNet.GetExceptionText(ex);
                CloseTranslator();
                return null;
            }
        }

        public static void CloseTranslator()
        {
            lock (TranslatorLock)
            {
                CloseTranslatorInternal();
            }
        }

        private static ITranslator GetTranslator(string targetLang)
        {
            string mlKitTarget = null;
            if (!string.IsNullOrEmpty(targetLang))
            {
                mlKitTarget = TranslateLanguage.FromLanguageTag(targetLang.ToLowerInvariant());
            }

            if (string.IsNullOrEmpty(mlKitTarget) || string.Compare(mlKitTarget, TranslateLanguage.German, StringComparison.OrdinalIgnoreCase) == 0)
            {
                mlKitTarget = TranslateLanguage.English;
            }

            if (_translator != null && string.Compare(_translatorTargetLang, mlKitTarget, StringComparison.OrdinalIgnoreCase) == 0)
            {
                return _translator;
            }

            CloseTranslatorInternal();

            TranslatorOptions options = new TranslatorOptions.Builder()
                .SetSourceLanguage(TranslateLanguage.German)
                .SetTargetLanguage(mlKitTarget)
                .Build();
            _translator = Translation.GetClient(options);
            _translatorTargetLang = mlKitTarget;
            return _translator;
        }

        private static void CloseTranslatorInternal()
        {
            try
            {
                _translator?.Close();
            }
            catch (Exception)
            {
                // ignored
            }

            _translator = null;
            _translatorTargetLang = null;
        }
    }
}
