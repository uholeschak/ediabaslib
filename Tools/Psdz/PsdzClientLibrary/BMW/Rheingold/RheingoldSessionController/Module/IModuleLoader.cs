using BMW.Rheingold.CoreFramework.Module;

namespace BMW.Rheingold.RheingoldSessionController.Module
{
    public interface IModuleLoader
    {
        IModuleImpl FindModule(string moduleName);

        IModuleImpl FindModuleFfm(string moduleName);

        void Clear();
    }
}
