using AutoMapper;
using HVAC.ServicePlatform.DTOs;
using HVAC.ServicePlatform.DTOs.Engineers;
using HVAC.ServicePlatform.DTOs.ServiceRequests;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Enums;
using HVAC.ServicePlatform.Repositories.Interfaces;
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
        private readonly IGenericRepository<User> _userRepository;
        private readonly IEngineerRepository _engineerRepository;
        private readonly IMapper _mapper;

        public AdminController(
            IServiceRequestService serviceRequestService,
            IGenericRepository<User> userRepository,
            IEngineerRepository engineerRepository,
            IMapper mapper)
        {
            _serviceRequestService = serviceRequestService;
            _userRepository = userRepository;
            _engineerRepository = engineerRepository;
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

        [HttpPost("engineers")]
        public async Task<IActionResult> CreateEngineer(
    [FromBody] CreateEngineerDto dto)
        {
            if (!IsAdmin)
                return Forbid();

            // ???? ??????? ??? ??????
            var exists = await _userRepository
                .FindAsync(u => u.Email == dto.Email);

            if (exists.Any())
                return BadRequest("Email already exists");

            // ????? User
            var passwordService = HttpContext
                .RequestServices
                .GetRequiredService<IPasswordService>();

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Role = UserRole.Engineer,
                PasswordHash = passwordService.HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            // ????? Engineer
            var engineer = new Engineer
            {
                UserId = user.Id,
                City = dto.City,
                Specialization = dto.Specialization
            };

            await _engineerRepository.AddAsync(engineer);
            await _engineerRepository.SaveChangesAsync();

            return Ok(new
            {
                engineer.Id,
                user.Name,
                user.Email,
                engineer.City,
                engineer.Specialization
            });
        }

        // GET: api/admin/users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            if (!IsAdmin)
                return Forbid();

            var users = await _userRepository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<UserResponseDto>>(users);

            return Ok(result);
        }

        // GET: api/admin/engineers
        [HttpGet("engineers")]
        public async Task<IActionResult> GetAllEngineers()
        {
            if (!IsAdmin)
                return Forbid();

            var engineers = await _engineerRepository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<EngineerResponseDto>>(engineers);

            return Ok(result);
        }
    }
}
