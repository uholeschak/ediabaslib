using System;
using System.Collections.Generic;
using Android.Content;
using Android.Content.Res;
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
    /// The translator (about 40 MB of native memory for the model) stays open while texts are translated,
    /// it is closed after <see cref="IdleCloseTime"/> without translation and when the app goes to the background.
    /// </summary>
    public static class MlKitTranslator
    {
        public const int MaxStringsPerRequest = 50;
        public static readonly TimeSpan IdleCloseTime = TimeSpan.FromMinutes(2);
        private const string PrefsName = "mlkit_translator";
        private const string PrefsConsent = "data_consent";
        private static readonly object TranslatorLock = new object();
        private static bool _initialized;
        private static ITranslator _translator;
        private static string _translatorTargetLang;
        private static System.Threading.Timer _idleTimer;
        private static MemoryCallbacks _memoryCallbacks;
        private static ActivityCallbacks _activityCallbacks;

        /// <summary>
        /// Called at app start: watches the visible activities and the memory state to release the model.
        /// This does not start ML Kit.
        /// </summary>
        public static void RegisterAppCallbacks(Android.App.Application application)
        {
            if (application == null || _activityCallbacks != null)
            {
                return;
            }

            _activityCallbacks = new ActivityCallbacks();
            application.RegisterActivityLifecycleCallbacks(_activityCallbacks);
            _memoryCallbacks = new MemoryCallbacks();
            application.RegisterComponentCallbacks(_memoryCallbacks);
        }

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
                    EnsureInitialized();

                    // closed again after the idle time, a following batch restarts the timer
                    _idleTimer ??= new System.Threading.Timer(state => CloseTranslator(), null, System.Threading.Timeout.InfiniteTimeSpan, System.Threading.Timeout.InfiniteTimeSpan);
                    _idleTimer.Change(IdleCloseTime, System.Threading.Timeout.InfiniteTimeSpan);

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

                    _idleTimer.Change(IdleCloseTime, System.Threading.Timeout.InfiniteTimeSpan);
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

        /// <summary>
        /// A downloaded language model. ML Kit offers no model version (RemoteModel.getModelHash is not available at runtime).
        /// </summary>
        public class ModelInfo
        {
            public ModelInfo(string language)
            {
                Language = language;
            }

            public string Language { get; }
        }

        /// <summary>
        /// Returns the downloaded language models, null on error.
        /// </summary>
        public static List<ModelInfo> GetDownloadedModels(out string errorMessage)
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
                    EnsureInitialized();
                    Java.Lang.Object result = TasksClass.Await(RemoteModelManager.Instance.GetDownloadedModels(Java.Lang.Class.FromType(typeof(TranslateRemoteModel))));
                    List<ModelInfo> modelList = new List<ModelInfo>();
                    Java.Util.ICollection modelSet = result != null ? Android.Runtime.Extensions.JavaCast<Java.Util.ICollection>(result) : null;
                    Java.Lang.Object[] models = modelSet?.ToArray();
                    if (models != null)
                    {
                        foreach (Java.Lang.Object item in models)
                        {
                            TranslateRemoteModel model = Android.Runtime.Extensions.JavaCast<TranslateRemoteModel>(item);
                            if (!string.IsNullOrEmpty(model?.Language))
                            {
                                modelList.Add(new ModelInfo(model.Language));
                            }
                        }
                    }

                    modelList.Sort((a, b) => string.Compare(a.Language, b.Language, StringComparison.OrdinalIgnoreCase));
                    return modelList;
                }
            }
            catch (Exception ex)
            {
                errorMessage = EdiabasLib.EdiabasNet.GetExceptionText(ex);
                return null;
            }
        }

        /// <summary>
        /// Downloads the models for German and the target language. A model that is already on the device
        /// is replaced by a newer version if Google offers one (RemoteModelManager.download).
        /// </summary>
        public static bool UpdateModels(string targetLang, out string errorMessage)
        {
            errorMessage = null;
            if (!HasConsent())
            {
                errorMessage = "No consent for the ML Kit data collection";
                return false;
            }

            try
            {
                lock (TranslatorLock)
                {
                    EnsureInitialized();
                    CloseTranslatorInternal();
                    DownloadConditions conditions = new DownloadConditions.Builder().Build();
                    foreach (string lang in new[] { TranslateLanguage.German, GetTargetLanguage(targetLang) })
                    {
                        TranslateRemoteModel model = new TranslateRemoteModel.Builder(lang).Build();
                        TasksClass.Await(RemoteModelManager.Instance.Download(model, conditions));
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = EdiabasLib.EdiabasNet.GetExceptionText(ex);
                return false;
            }
        }

        /// <summary>
        /// Deletes all downloaded translation models, they are downloaded again with the next translation.
        /// </summary>
        public static bool DeleteModels(out string errorMessage)
        {
            errorMessage = null;
            List<ModelInfo> modelList = GetDownloadedModels(out errorMessage);
            if (modelList == null)
            {
                return false;
            }

            try
            {
                lock (TranslatorLock)
                {
                    CloseTranslatorInternal();
                    foreach (ModelInfo modelInfo in modelList)
                    {
                        string lang = modelInfo.Language;
                        if (string.Compare(lang, TranslateLanguage.English, StringComparison.OrdinalIgnoreCase) == 0)
                        {   // the English model is part of ML Kit and can't be deleted
                            continue;
                        }

                        TranslateRemoteModel model = new TranslateRemoteModel.Builder(lang).Build();
                        TasksClass.Await(RemoteModelManager.Instance.DeleteDownloadedModel(model));
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = EdiabasLib.EdiabasNet.GetExceptionText(ex);
                return false;
            }
        }

        public static void CloseTranslator()
        {
            lock (TranslatorLock)
            {
                CloseTranslatorInternal();
            }
        }

        private static void EnsureInitialized()
        {
            if (!_initialized)
            {
                MlKitContext.InitializeIfNeeded(Android.App.Application.Context);
                _initialized = true;
            }
        }

        private static string GetTargetLanguage(string targetLang)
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

            return mlKitTarget;
        }

        private static ITranslator GetTranslator(string targetLang)
        {
            string mlKitTarget = GetTargetLanguage(targetLang);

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

        /// <summary>
        /// Releases the model when the app is no longer visible or the system is low on memory.
        /// </summary>
        private class MemoryCallbacks : Java.Lang.Object, IComponentCallbacks2
        {
            public void OnTrimMemory(TrimMemory level)
            {
                if (level >= TrimMemory.UiHidden)
                {
                    CloseTranslator();
                }
            }

            public void OnLowMemory()
            {
                CloseTranslator();
            }

            public void OnConfigurationChanged(Configuration newConfig)
            {
            }
        }

        /// <summary>
        /// Releases the model when no activity of the app is visible any more.
        /// UI_HIDDEN is not sent while a foreground service (MCP server) keeps the process in the foreground.
        /// </summary>
        private class ActivityCallbacks : Java.Lang.Object, Android.App.Application.IActivityLifecycleCallbacks
        {
            private int _startedCount;

            public void OnActivityStarted(Android.App.Activity activity)
            {
                _startedCount++;
            }

            public void OnActivityStopped(Android.App.Activity activity)
            {
                if (_startedCount > 0)
                {
                    _startedCount--;
                }

                if (_startedCount == 0 && !activity.IsChangingConfigurations)
                {
                    System.Threading.Tasks.Task.Run(CloseTranslator);
                }
            }

            public void OnActivityCreated(Android.App.Activity activity, Android.OS.Bundle savedInstanceState)
            {
            }

            public void OnActivityResumed(Android.App.Activity activity)
            {
            }

            public void OnActivityPaused(Android.App.Activity activity)
            {
            }

            public void OnActivitySaveInstanceState(Android.App.Activity activity, Android.OS.Bundle outState)
            {
            }

            public void OnActivityDestroyed(Android.App.Activity activity)
            {
            }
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
