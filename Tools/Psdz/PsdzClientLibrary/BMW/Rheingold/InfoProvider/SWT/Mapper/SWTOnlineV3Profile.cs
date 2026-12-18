using AutoMapper;
using BMW.Rheingold.InfoProvider.SWT.DTOs;
using BMW.Rheingold.InfoProvider.SWTOnline;

namespace BMW.Rheingold.InfoProvider.SWT.Mapper
{
    public class SWTOnlineV3Profile : Profile
    {
        public SWTOnlineV3Profile()
        {
            CreateMap<typeFSCProvided, TypeFSCProvidedDto>().ReverseMap();
            CreateMap<fscItemType, FscItemTypeDto>().ReverseMap();
            CreateMap<swIdType, SwIdTypeDto>().ReverseMap();
            CreateMap<fscType, FscTypeDto>().ReverseMap();
            CreateMap<certType, CertTypeDto>().ReverseMap();
        }
    }
}
