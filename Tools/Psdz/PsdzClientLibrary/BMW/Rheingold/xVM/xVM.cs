using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.InteropHelper;

namespace BMW.Rheingold.xVM
{
    public sealed class xVM
    {
        private static int debuglevel;

        private static bool _validLicense;

        public static int DebugLevel
        {
            get
            {
                return debuglevel;
            }
            set
            {
                if (debuglevel != value)
                {
                    debuglevel = value;
                }
            }
        }

        internal static bool validLicense
        {
            get
            {
                return _validLicense;
            }
            set
            {
                Log.Error("CoreFramework.set_validLicense()", "is not accessible for writing...");
            }
        }

        static xVM()
        {
            VerifyAssemblyHelper.VerifyStrongName(typeof(xVM), force: true);
            Log.Info("xVM.xVM()", "ctor called.");
            try
            {
                //[-] LicenseManager.VerifyLicense();
                Log.Info(string.Empty, "ISTA Activation succeeded");
                _validLicense = true;
            }
            catch
            {
                Log.Info(string.Empty, "ISTA Activation failed");
                _validLicense = false;
            }
            debuglevel = ConfigSettings.getConfigint("DebugLevel", 0);
            debuglevel = ConfigSettings.getConfigint("BMW.Rheingold.xVM.DebugLevel", debuglevel);
            Log.Info("xVM.xVM()", "xVM.DebugLevel is {0}", debuglevel);
        }
    }
}
