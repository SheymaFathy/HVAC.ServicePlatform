using AutoMapper;
using HVAC.ServicePlatform.DTOs;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class EngineerProfile : Profile
    {
        public EngineerProfile()
        {
            CreateMap<Engineer, EngineerResponseDto>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.Name))
                .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User.Email))
                .ForMember(d => d.UserPhone, o => o.MapFrom(s => s.User.Phone));
        }
    }
}
