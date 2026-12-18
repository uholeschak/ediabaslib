using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface ISWTProcessorInternal : ISWTProcessor
    {
        IList<IFSCProvided> DeserializeSWTCodesFromFiles(IList<string> filenames);

        IFSCProvided DeserializeSWTCodeFromFile(string file);

        void SerializeSWTCodeToFile(string file, IFSCProvided fsc);

        string GetRefurbishFscCode(string appId, string upgradeIdx, string type, out IList<IFSCProvided> listFsc);

        IList<IFSCProvided> GetOfflineSWTCodes();
    }
}
