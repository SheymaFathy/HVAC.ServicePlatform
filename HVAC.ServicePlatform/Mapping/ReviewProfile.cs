using AutoMapper;
using HVAC.ServicePlatform.DTOs.Reviews;
using HVAC.ServicePlatform.Entities;

public class ReviewProfile : Profile
{
    public ReviewProfile()
    {
        CreateMap<Review, ReviewResponseDto>()
            .ForMember(d => d.CustomerName,
                o => o.MapFrom(s => s.Customer.Name));
    }
}
