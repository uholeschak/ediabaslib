using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.RheingoldSessionController.Utilities
{
    public static class FastaTransferHelper
    {
        public static EnumFASTATransferMode ResolveMode(bool isSimulation = false)
        {
            EnumFASTATransferMode result = ConfigSettings.getConfigString("BMW.Rheingold.RheingoldSessionController.FASTATransferMode", EnumFASTATransferMode.BITSUpload.ToString()).ParseEnum<EnumFASTATransferMode>();
            if (isSimulation && ConfigSettings.IsProdEnvironment())
            {
                return EnumFASTATransferMode.None;
            }
            if (ConfigSettings.IsSendFastaProtToAsstActive)
            {
                result = EnumFASTATransferMode.ISTAAssistantUpload;
            }
            return result;
        }
    }
}
