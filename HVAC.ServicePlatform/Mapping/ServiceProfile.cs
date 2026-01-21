using AutoMapper;
using HVAC.ServicePlatform.DTOs.Services;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<CreateServiceDto, Service>();
            CreateMap<Service, ServiceResponseDto>();
        }
    }
}
