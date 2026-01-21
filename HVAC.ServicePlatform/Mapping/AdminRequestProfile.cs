using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class AdminRequestProfile : Profile
    {
        public AdminRequestProfile()
        {
            CreateMap<ServiceRequest, AdminRequestResponseDto>()
                .ForMember(
                    dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.Customer.Name)
                )
                .ForMember(
                    dest => dest.CustomerEmail,
                    opt => opt.MapFrom(src => src.Customer.Phone)
                )
                .ForMember(
                    dest => dest.ServiceName,
                    opt => opt.MapFrom(src => src.Service.NameEn)
                )
                .ForMember(
                    dest => dest.EngineerName,
                    opt => opt.MapFrom(src =>
                        src.Engineer != null ? src.Engineer.User.Name : null
                    )
                )
                .ForMember(
                    dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString())
                );
        }
    }
}
