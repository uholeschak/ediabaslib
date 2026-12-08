using System.Collections.Generic;
using BMW.Rheingold.CoreFramework.OnlinePatch;

namespace BMW.Rheingold.CoreFramework.ExecutionBreak
{
    public class FastaExecutionBreak
    {
        public List<OnlinePatchDownloadStatus> ExecutionBreakRuleList { get; }

        public string ServiceDataPackageVersion { get; }

        public int countServiceType { get; }

        public List<string> nameFiles { get; }

        public FastaExecutionBreak(string serviceDataPackageVersion, List<OnlinePatchDownloadStatus> executionBreakFiles, int countServiceType, List<string> nameFiles)
        {
            ServiceDataPackageVersion = serviceDataPackageVersion;
            ExecutionBreakRuleList = executionBreakFiles;
            this.countServiceType = countServiceType;
            this.nameFiles = nameFiles;
        }
    }
}
