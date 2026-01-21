using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HVAC.ServicePlatform.Controllers
{
    [Authorize]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        /// <summary>
        /// Logged-in User Id (from JWT)
        /// </summary>
        protected int UserId
        {
            get
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(userIdClaim))
                    throw new UnauthorizedAccessException("User ID claim is missing");

                if (!int.TryParse(userIdClaim, out var userId))
                    throw new UnauthorizedAccessException("Invalid User ID claim");

                return userId;
            }
        }

        /// <summary>
        /// Role checks (JWT-based)
        /// </summary>
        protected bool IsAdmin => User.IsInRole("Admin");
        protected bool IsEngineer => User.IsInRole("Engineer");
        protected bool IsCustomer => User.IsInRole("Customer");
    }
}
