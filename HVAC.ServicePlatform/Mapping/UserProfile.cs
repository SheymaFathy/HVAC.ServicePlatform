using AutoMapper;
using HVAC.ServicePlatform.DTOs;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResponseDto>();
        }
    }
}
