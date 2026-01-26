using AutoMapper;
using HVAC.ServicePlatform.DTOs.Reviews;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Mapping
{
    public class ReviewProfile : Profile
    {
        public ReviewProfile()
        {
            CreateMap<Review, ReviewResponseDto>()
                .ForMember(d => d.CustomerName,
                    o => o.MapFrom(s => s.Customer.Name))
                .ForMember(d => d.ServiceRequestId,
                    o => o.MapFrom(s => s.ServiceRequestId))
                .ForMember(d => d.EngineerName,
                    o => o.MapFrom(s => s.Engineer.User.Name));
        }
    }
}
