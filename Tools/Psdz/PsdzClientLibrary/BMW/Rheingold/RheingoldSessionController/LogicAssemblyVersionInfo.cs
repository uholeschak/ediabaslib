using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace BMW.Rheingold.RheingoldSessionController
{
    public class LogicAssemblyVersionInfo
    {
        private const string SysVersionScheme = "{0}.{1:00}.{2:00}.{3}";

        private string MajorVersion => GetFileVersionOfAssemlby.ProductMajorPart + string.Empty;

        private string MinorVersion => GetFileVersionOfAssemlby.ProductMinorPart + string.Empty;

        private string PatchLevel => GetFileVersionOfAssemlby.ProductBuildPart + string.Empty;

        private string SvnRevision => GetFileVersionOfAssemlby.ProductPrivatePart + string.Empty;

        private FileVersionInfo GetFileVersionOfAssemlby
        {
            get
            {
                Assembly assembly = Assembly.GetEntryAssembly();
                if (assembly == null)
                {
                    assembly = Assembly.GetExecutingAssembly();
                }
                return FileVersionInfo.GetVersionInfo(assembly.Location);
            }
        }

        public string GetInfo()
        {
            int.TryParse(MajorVersion, out var result);
            int.TryParse(MinorVersion, out var result2);
            int.TryParse(PatchLevel, out var result3);
            int.TryParse(SvnRevision, out var result4);
            return string.Format(CultureInfo.InvariantCulture, "{0}.{1:00}.{2:00}.{3}", result, result2, result3, result4);
        }
    }
}
