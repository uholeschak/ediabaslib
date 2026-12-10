using System;
using System.Reflection;
using BMW.Rheingold.CoreFramework.Contracts.Diagnostics;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.IndustrialCustomer.Common;

#pragma warning disable CS0618
namespace BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager
{
    public class IndustrialCustomerManager : IIndustrialCustomerManager
    {
        private static IndustrialCustomerManager instance;

        private static readonly object theLock = new object();

        private bool isIndustrialCustomer;

        public static IndustrialCustomerManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new IndustrialCustomerManager();
                    instance.Initialize();
                }
                return instance;
            }
        }

        private Assembly WorkerLibrary { get; set; }

        public bool IsIndustrialCustomer => isIndustrialCustomer;

        public bool Initialized { get; private set; }

        public IIndustrialCustomerWorker Worker { get; private set; }

        public IIndustrialCustomerWorker BaseWorker => Worker;

        public string Brand { get; private set; }

        public bool IsProgrammingWithOldGui
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("IsProgrammingWithOldGUI", defaultValue: false);
                }
                return false;
            }
        }

        public bool WithoutVehicle
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("WithoutVehicle", defaultValue: false);
                }
                return false;
            }
        }

        public bool OneSG
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("AddressUniqueSG", 0u) != 0;
                }
                return false;
            }
        }

        public bool UsesFaultMemory
        {
            get
            {
                if (IsIndustrialCustomer)
                {
                    if (Worker != null)
                    {
                        return Worker.GetParameter("UsesFaultMemory", defaultValue: true);
                    }
                    return false;
                }
                return true;
            }
        }

        public uint AddressUniqueSG
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("AddressUniqueSG", 0u);
                }
                return 0u;
            }
        }

        public bool HasIndustrialCustomerSkin
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("HasOwnSkin", defaultValue: false);
                }
                return false;
            }
        }

        public bool IsActualIndustrialCustomer
        {
            get
            {
                if (IsIndustrialCustomer && Worker != null)
                {
                    return Worker.GetParameter("IsActualIndustrialCustomer", defaultValue: false);
                }
                return false;
            }
        }

        public bool IsMotorsport
        {
            get
            {
                if (Worker != null)
                {
                    return Worker.IsMotorsport();
                }
                return false;
            }
        }

        public string Name
        {
            get
            {
                if (IsIndustrialCustomer)
                {
                    if (IsMotorsport)
                    {
                        return "Motorsport";
                    }
                    return Brand;
                }
                return string.Empty;
            }
        }

        public string NavigationTreeViewModelName
        {
            get
            {
                if (Worker != null)
                {
                    return Worker.GetParameter("NavigationTreeViewModelName", string.Empty);
                }
                return null;
            }
        }

        public IVehicleDataLogic VehicleDataLogic
        {
            get
            {
                if (Worker != null && Worker.ParameterContainer != null)
                {
                    return Worker.ParameterContainer.GetObjectValue<IVehicleDataLogic>("VehicleDataLogic", null);
                }
                return null;
            }
        }

        public IndustrialCustomerManager()
        {
            isIndustrialCustomer = false;
            //[+] Brand = string.Empty;
            Brand = string.Empty;
            //[+] Initialized = true;
            Initialized = true;
        }

        public bool IsIndustrialCustomerBrand(string brandName)
        {
            if (!IsIndustrialCustomer)
            {
                return false;
            }
            return brandName.Trim().ToUpper().Equals(Brand.Trim().ToUpper());
        }

        public bool IsIndustrialCustomerBrand(Enum brand)
        {
            return IsIndustrialCustomerBrand(brand.ToString());
        }

        public void Initialize()
        {
            if (!Initialized)
            {
                Initialize(ConfigSettings.getConfigString("TesterGUI.SelectedBrand", string.Empty));
            }
        }

        public void Initialize(string brand)
        {
            lock (theLock)
            {
                if (Initialized)
                {
                    return;
                }
                string step = "IndustrialCustomer Loading LibrariesCatalog";
                try
                {
                    LibrariesCatalog.Instance.Initialize(Assembly.GetExecutingAssembly(), "BMW.Rheingold.CoreFramework.IndustrialCustomer.Manager.LibrariesCatalog.xml");
                }
                catch (Exception exception)
                {
                    throw new IndustrialCustomerLoadingException(brand, step, exception);
                }
                Brand = brand;
                isIndustrialCustomer = CheckIndustrialCustomer(Brand);
                if (!IsIndustrialCustomer)
                {
                    Initialized = true;
                    return;
                }
                Log.Info("IndustrialCustomerManager.Initialize()", "Initializing Industrial Customer " + Brand, EventKind.F);
                try
                {
                    step = "Loading Worker";
                    WorkerLibrary = LibrariesCatalog.Instance.LoadLibrary(Brand, "Worker");
                    Worker = ReflectionHelper.Resolve<IIndustrialCustomerWorker>(WorkerLibrary);
                    step = "Initializing Worker";
                    Worker.Initialize();
                    if (IsActualIndustrialCustomer && ConfigSettings.OperationalMode != OperationalMode.ISTA_POWERTRAIN)
                    {
                        step = "Check Operational Mode";
                        throw new IndustrialCustomerLoadingException(Brand, step);
                    }
                    Initialized = true;
                }
                catch (IndustrialCustomerLoadingException)
                {
                    throw;
                }
                catch (IndustrialCustomerLicenseException)
                {
                    throw;
                }
                catch (Exception exception2)
                {
                    throw new IndustrialCustomerLoadingException(brand, step, exception2);
                }
            }
        }

        public T GetParameter<T>(string parameterName, T defaultValue)
        {
            return Worker.ParameterContainer.GetValue(parameterName, defaultValue);
        }

        public T GetParameter<T>(Enum parameterName, T defaultValue)
        {
            return Worker.ParameterContainer.GetValue(parameterName.ToString(), defaultValue);
        }

        public bool VehicleIsValid(IVehicle vehicle)
        {
            if (IsIndustrialCustomer)
            {
                return Worker.VehicleIsValid(vehicle);
            }
            return true;
        }

        internal bool CheckIndustrialCustomer(string brand)
        {
            return LibrariesCatalog.Instance.GetLibraryCatalogItemWorker(brand) != null;
        }
    }
}
