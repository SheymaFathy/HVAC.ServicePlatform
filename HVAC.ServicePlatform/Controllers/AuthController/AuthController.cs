using HVAC.ServicePlatform.DTOs.Auth;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers.AuthController
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var user = await _authService.RegisterCustomerAsync(
                dto.Name,
                dto.Email,
                dto.Phone,
                dto.Password
            );

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var token = await _authService.LoginAsync(dto.Email, dto.Password);

            return Ok(new { token });
        }

    }

}
