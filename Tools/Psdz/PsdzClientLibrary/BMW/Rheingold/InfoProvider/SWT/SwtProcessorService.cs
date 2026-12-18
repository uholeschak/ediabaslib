using BMW.Rheingold.CoreFramework.Contracts;
using System.Collections.Generic;

namespace BMW.Rheingold.InfoProvider.SWT
{
    public class SwtProcessorService : ISwtProcessorService, ISWTProcessor, ISWTProcessorInternal
    {
        private readonly ISwtProcessorImpl swtProcessorImpl;

        public SwtProcessorService(ISwtProcessorImpl swtProcessorImpl)
        {
            this.swtProcessorImpl = swtProcessorImpl;
        }

        public bool CheckSWTCode(string applicationNo, string upgradeIndex)
        {
            return swtProcessorImpl.CheckSWTCode(applicationNo, upgradeIndex);
        }

        public IFSCProvided DeserializeSWTCodeFromFile(string file)
        {
            return swtProcessorImpl.DeserializeSWTCodeFromFile(file);
        }

        public IList<IFSCProvided> DeserializeSWTCodesFromFiles(IList<string> filenames)
        {
            return swtProcessorImpl.DeserializeSWTCodesFromFiles(filenames);
        }

        public IList<IFSCProvided> GetOfflineSWTCodes()
        {
            return swtProcessorImpl.GetOfflineSWTCodes();
        }

        public string GetRefurbishFscCode(string appId, string upgradeIdx, string type, out IList<IFSCProvided> listFsc)
        {
            return swtProcessorImpl.GetRefurbishFscCode(appId, upgradeIdx, type, out listFsc);
        }

        public void GetSWTCodes(out IList<IFSCProvided> swtCodes)
        {
            swtProcessorImpl.GetSWTCodes(out swtCodes);
        }

        public IList<IFSCProvided> GetSWTCodes(string type)
        {
            return swtProcessorImpl.GetSWTCodes(type);
        }

        public void SerializeSWTCodeToFile(string file, IFSCProvided fsc)
        {
            swtProcessorImpl.SerializeSWTCodeToFile(file, fsc);
        }
    }
}
