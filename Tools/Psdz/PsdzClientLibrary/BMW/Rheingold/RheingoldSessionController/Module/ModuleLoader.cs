using BMW.ISPI.IstaOperation.Contract.ServiceProgram;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using BMW.Rheingold.CoreFramework.Module;
using BMW.Rheingold.Measurement.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Rheingold.RheingoldSessionController.Module
{
    public class ModuleLoader : IModuleLoader
    {
        private readonly string[] defaultModules = new string[2] { "ISTA", "IDES" };

        private readonly Dictionary<string, ModuleImpl> modules;

        private readonly List<IModule> activeModules;

        private readonly IList<string> lang;

        public IServiceProgramController ServiceProgramController { get; set; }

        public IEnumerable<IModule> ActiveModules => activeModules;

        public static bool IsModuleLoaderInitialized { get; private set; }

        public ModuleLoader(IList<string> lang)
        {
            this.lang = lang;
            modules = new Dictionary<string, ModuleImpl>();
            activeModules = new List<IModule>();
            InitializeDefaultModules();
        }

        private void InitializeDefaultModules()
        {
            string[] array = defaultModules;
            foreach (string text in array)
            {
                ModuleImpl moduleImpl = new ModuleImpl(lang, text);
                moduleImpl.Data.VisibleName = text;
                modules.Add(moduleImpl.Data.Name, moduleImpl);
            }
        }

        public static ModuleLoader InitModuleLoaderFromConfig(IList<string> lang, string modulePath = null)
        {
            Log.Info("Logic.SetupModuleLoader()", "Starting ModuleLoader ...");
            ModuleLoader result = new ModuleLoader(lang);
            Log.Info("Logic.SetupModuleLoader()", "Starting ModuleLoader done.");
            return result;
        }

        public void Init(object[] data, Vehicle vehicle, IEcuKom ecuKom, Logic logic, IStartMeasurementService measurmentLauncher)
        {
            object parameter = null;
            Window parameter2 = null;
            try
            {
                activeModules.Clear();
                foreach (KeyValuePair<string, ModuleImpl> module in modules)
                {
                    ModuleImpl value = module.Value;
                    ModuleParameter moduleParameter = new ModuleParameter();
                    moduleParameter.setParameter(ModuleParameter.ParameterName.data, data);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.tabControl, parameter);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.ECUKom, ecuKom);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.Vehicle, vehicle);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.Fasta, null);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.Owner, parameter2);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.Logic, logic);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.FastaService2, logic?.Fasta2Service);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.MeasurementLauncher, measurmentLauncher);
                    moduleParameter.setParameter(ModuleParameter.ParameterName.ServiceProgramController, ServiceProgramController);
                    value.init(moduleParameter);
                    if (value.Data.IsActive)
                    {
                        activeModules.Add(value.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warning("ModuleLoader.init()", "failed with exception: {0}", ex.ToString());
            }
            IsModuleLoaderInitialized = true;
        }

        public void Clear()
        {
            foreach (ModuleImpl value in modules.Values)
            {
                value.Clear();
            }
        }

        public IModuleImpl FindModuleFfm(string moduleName)
        {
            return FindModule(moduleName, clone: true);
        }

        public IModuleImpl FindModule(string moduleName)
        {
            return FindModule(moduleName, clone: false);
        }

        private ModuleImpl FindModule(string moduleName, bool clone)
        {
            if (!modules.ContainsKey(moduleName))
            {
                throw new ArgumentException("Could not find module \"" + moduleName + "\". Modules: " + ToStringModules());
            }
            ModuleImpl moduleImpl = modules[moduleName];
            if (clone)
            {
                moduleImpl = moduleImpl.Clone(moduleName);
            }
            else
            {
                moduleImpl.Clear();
            }
            if (moduleImpl == null)
            {
                throw new ArgumentException($"Module \"{moduleName}\" not found.");
            }
            if (!moduleImpl.Data.IsActive)
            {
                throw new ArgumentException("Module \"" + moduleName + "\" is not active. Active modules: " + ToStringActiveModules());
            }
            return moduleImpl;
        }

        private string ToStringModules()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("[");
            foreach (string key in modules.Keys)
            {
                stringBuilder.Append(key).Append(",");
            }
            if (stringBuilder.Length > 0)
            {
                stringBuilder.Length--;
            }
            stringBuilder.Append("]");
            return stringBuilder.ToString();
        }

        private string ToStringActiveModules()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("[");
            foreach (IModule activeModule in activeModules)
            {
                stringBuilder.Append(activeModule.Name).Append(",");
            }
            if (stringBuilder.Length > 0)
            {
                stringBuilder.Length--;
            }
            stringBuilder.Append("]");
            return stringBuilder.ToString();
        }
    }
}

