namespace BMW.Rheingold.CoreFramework.Module
{
    public interface IModuleLoader
    {
        IModuleImpl FindModule(string moduleName);

        IModuleImpl FindModuleFfm(string moduleName);

        void Clear();
    }
}
