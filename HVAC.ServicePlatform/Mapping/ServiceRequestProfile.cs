using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Entities;

public class ServiceRequestProfile : Profile
{
    public ServiceRequestProfile()
    {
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
            .ForMember(d => d.AcCount,
                o => o.MapFrom(s => s.AcCount))
            .ForMember(d => d.EstimatedPrice,
                o => o.MapFrom(s => s.EstimatedPrice))
            .ForMember(d => d.FinalPrice,
                o => o.MapFrom(s => s.FinalPrice))
            .ForMember(d => d.Status,
                o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PreferredDateTime,
                o => o.MapFrom(s => s.PreferredDateTime));
    }
}
