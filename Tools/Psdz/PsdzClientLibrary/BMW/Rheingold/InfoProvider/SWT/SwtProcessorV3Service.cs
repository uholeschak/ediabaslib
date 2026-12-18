using AutoMapper;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SWT.DTOs;
using BMW.Rheingold.InfoProvider.SWTOnlineV301;
using System.Collections.Generic;
using BMW.Rheingold.InfoProvider.SWT.Mapper;
using Microsoft.Extensions.Logging;

namespace BMW.Rheingold.InfoProvider.SWT
{
    public class SwtProcessorV3Service : ISwtProcessorV3Service, ISWTProcessor, ISWTProcessorInternal
    {
        private readonly ISwtProcessorV3Impl swtProcessorImpl;
        private readonly ILoggerFactory loggerFactory;
        private readonly IMapper mapper;
        public SwtProcessorV3Service(ISwtProcessorV3Impl swtProcessorImpl, ILoggerFactory loggerFactory)
        {
            this.loggerFactory = loggerFactory;
            this.swtProcessorImpl = swtProcessorImpl;
            mapper = CreateMapper();
        }

        public TypeFSCProvidedDto[] GetFSCList(string vin7, string vin17, string[] internationalDealerNumber, TypeResourceIndicatorDto indicator, string applicationNo, string upgradeIndex, int retry)
        {
            typeFSCProvided[] fSCList = swtProcessorImpl.getFSCList(vin7, vin17, internationalDealerNumber, (typeResourceIndicator)indicator, applicationNo, upgradeIndex, retry);
            return mapper.Map<TypeFSCProvidedDto[]>(fSCList);
        }

        public IFSCProvided ConvertToIFSCProvided(TypeFSCProvidedDto provided)
        {
            typeFSCProvided provided2 = mapper.Map<typeFSCProvided>(provided);
            return swtProcessorImpl.ConvertToIFSCProvided(provided2);
        }

        public List<IFSCProvided> GetIFscProvidedList(string svin, string[] sHaendlernummer)
        {
            return swtProcessorImpl.GetIFscProvidedList(svin, sHaendlernummer);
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

        private IMapper CreateMapper()
        {
            return new MapperConfiguration((IMapperConfigurationExpression cfg) =>
            {
                cfg.AddProfile(new SWTOnlineV3Profile());
            }, loggerFactory).CreateMapper();
        }
    }
}