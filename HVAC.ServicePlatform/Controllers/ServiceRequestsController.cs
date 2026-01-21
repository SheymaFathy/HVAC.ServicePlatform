using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Route("api/[controller]")]
    public class ServiceRequestsController : BaseController
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly IMapper _mapper;

        public ServiceRequestsController(
            IServiceRequestService serviceRequestService,
            IMapper mapper)
        {
            _serviceRequestService = serviceRequestService;
            _mapper = mapper;
        }

        // POST: api/servicerequests (Customer only)
        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!IsCustomer)
                return Forbid();

            var request = await _serviceRequestService.CreateRequestAsync(
                UserId,
                dto.ServiceId,
                dto.AcCount,
                dto.PreferredDateTime,
                dto.Notes
            );

            return Ok(_mapper.Map<ServiceRequestResponseDto>(request));
        }

        // GET: api/servicerequests/my request(Customer only)
        [HttpGet("MyRequests")]
        public async Task<IActionResult> MyRequests()
        {
            if (!IsCustomer)
                return Forbid();

            var requests = await _serviceRequestService.GetCustomerRequestsAsync(UserId);
            return Ok(_mapper.Map<IEnumerable<ServiceRequestResponseDto>>(requests));
        }
    }
}
