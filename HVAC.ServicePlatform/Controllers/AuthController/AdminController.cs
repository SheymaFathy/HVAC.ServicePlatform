using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Authorize]
    [Route("api/admin")]
    public class AdminController : BaseController
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly IMapper _mapper;

        public AdminController(
            IServiceRequestService serviceRequestService,
            IMapper mapper)
        {
            _serviceRequestService = serviceRequestService;
            _mapper = mapper;
        }

        [HttpGet("requests")]
        public async Task<IActionResult> GetAllRequests()
        {
            if (!IsAdmin)
                return Forbid();

            var requests = await _serviceRequestService.GetAllRequestsAsync();
            var result = _mapper.Map<IEnumerable<AdminRequestResponseDto>>(requests);

            return Ok(result);
        }

        [HttpPost("requests/{requestId:int}/assign")]
        public async Task<IActionResult> AssignEngineer(
            int requestId,
            [FromQuery] int engineerId)
        {
            if (!IsAdmin)
                return Forbid();

            await _serviceRequestService.AssignEngineerAsync(requestId, engineerId);

            return Ok(new { message = "Engineer assigned successfully" });
        }
    }
}
