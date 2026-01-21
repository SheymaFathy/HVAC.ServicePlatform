using AutoMapper;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Authorize]
    [Route("api/engineer")]
    public class EngineerController : BaseController
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly IMapper _mapper;

        public EngineerController(
            IServiceRequestService serviceRequestService,
            IMapper mapper)
        {
            _serviceRequestService = serviceRequestService;
            _mapper = mapper;
        }

        // GET: api/engineer/requests
        [HttpGet("requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            if (!IsEngineer)
                return Forbid();

            var requests = await _serviceRequestService
                .GetEngineerRequestsByUserAsync(UserId);

            var result = _mapper.Map<IEnumerable<EngineerRequestResponseDto>>(requests);

            return Ok(result);
        }

        // PUT: api/engineer/requests/{id}/start
        [HttpPut("requests/{id:int}/start")]
        public async Task<IActionResult> Start(int id)
        {
            if (!IsEngineer)
                return Forbid();

            await _serviceRequestService.StartRequestAsync(id, UserId);

            return Ok(new { message = "Work started successfully" });
        }

        // PUT: api/engineer/requests/{id}/complete
        [HttpPut("requests/{id:int}/complete")]
        public async Task<IActionResult> Complete(
            int id,
            [FromBody] CompleteRequestDto dto)
        {
            if (!IsEngineer)
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _serviceRequestService
                .CompleteRequestAsync(id, UserId, dto.FinalPrice);

            return Ok(new { message = "Request completed successfully" });
        }
    }
}
