using AutoMapper;
using HVAC.ServicePlatform.DTOs.Services;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Route("api/[controller]")]
    public class ServicesController : BaseController
    {
        private readonly IServiceService _serviceService;
        private readonly IMapper _mapper;

        public ServicesController(
            IServiceService serviceService,
            IMapper mapper)
        {
            _serviceService = serviceService;
            _mapper = mapper;
        }

        // GET: api/services (any user)
        [HttpGet]
        public async Task<IActionResult> GetActive()
        {
            var services = await _serviceService.GetActiveServicesAsync();
            return Ok(_mapper.Map<IEnumerable<ServiceResponseDto>>(services));
        }

        // GET: api/services/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _serviceService.GetByIdAsync(id);
            if (service == null) return NotFound();

            return Ok(_mapper.Map<ServiceResponseDto>(service));
        }

        // POST: api/services (Admin)
        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!IsAdmin) return Forbid();

            var service = _mapper.Map<Service>(dto);
            await _serviceService.CreateAsync(service);

            return CreatedAtAction(
                nameof(GetById),
                new { id = service.Id },
                _mapper.Map<ServiceResponseDto>(service)
            );
        }

        // PUT: api/services/{id} (Admin)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateServiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!IsAdmin) return Forbid();

            await _serviceService.UpdateAsync(id, dto);
            return NoContent();
        }

        // DELETE: api/services/{id} (Admin – Soft Delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin) return Forbid();

            await _serviceService.DeactivateAsync(id);
            return NoContent();
        }
    }
}
