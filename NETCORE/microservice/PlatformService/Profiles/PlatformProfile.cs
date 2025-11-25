using AutoMapper;
using PlatformService.Dto;
using PlatformService.Model;

namespace PlatformService.Profiles
{
    public class PlatformProfile : Profile
    {
        public PlatformProfile()
        {
            CreateMap<CreatePlatformDto, Platform>();
        }
    }
}
