using System;
using System.Collections.Generic;
using Android.Gms.Tasks;
using Xamarin.Google.MLKit.Common.Model;
using Xamarin.Google.MLKit.NL.Translate;

namespace BmwDeepObd
{
    /// <summary>
    /// On-device German translation with Google ML Kit.
    /// The language model is downloaded once (about 30 MB per language), after that no network access is required.
    /// All methods are blocking and must not be called from the UI thread.
    /// </summary>
    public static class MlKitTranslator
    {
        public const int MaxStringsPerRequest = 50;
        private static readonly object TranslatorLock = new object();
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

        public static List<string> Translate(List<string> textList, string targetLang, out string errorMessage)
        {
            errorMessage = null;
            try
            {
                lock (TranslatorLock)
                {
                    ITranslator translator = GetTranslator(targetLang);
                    if (translator == null)
                    {
                        errorMessage = "No translator";
                        return null;
                    }

                    DownloadConditions conditions = new DownloadConditions.Builder().Build();
                    TasksClass.Await(translator.DownloadModelIfNeeded(conditions));

                    List<string> resultList = new List<string>();
                    foreach (string text in textList)
                    {
                        if (string.IsNullOrWhiteSpace(text))
                        {
                            resultList.Add(text ?? string.Empty);
                            continue;
                        }

                        Java.Lang.Object result = TasksClass.Await(translator.Translate(text.TrimEnd()));
                        string translation = result?.ToString();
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
