using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class ServiceRequestProfile : Profile
    {
        public ServiceRequestProfile()
        {
            // ================= Customer =================
            CreateMap<ServiceRequest, ServiceRequestResponseDto>();

            // ================= Admin =================
            CreateMap<ServiceRequest, AdminRequestResponseDto>()
                .ForMember(d => d.CustomerName,
                    o => o.MapFrom(s => s.Customer.Name))
                .ForMember(d => d.CustomerEmail,
                    o => o.MapFrom(s => s.Customer.Email))
                .ForMember(d => d.ServiceName,
                    o => o.MapFrom(s => s.Service.NameEn))
                .ForMember(d => d.EngineerName,
                    o => o.MapFrom(s =>
                        s.Engineer != null
                            ? s.Engineer.User.Name
                            : null));

            // ================= Engineer =================
            CreateMap<ServiceRequest, EngineerRequestResponseDto>()
                .ForMember(d => d.ServiceName,
                    o => o.MapFrom(s => s.Service.NameEn))
                .ForMember(d => d.Status,
                    o => o.MapFrom(s => s.Status.ToString()));
        }
    }
}
