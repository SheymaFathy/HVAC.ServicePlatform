using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HVAC.ServicePlatform.Controllers
{
    [Authorize]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
      /// Logged-in User Id (from JWT)
  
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

   
        /// Role checks (JWT-based)
      
        protected bool IsAdmin => User.IsInRole("Admin");
        protected bool IsEngineer => User.IsInRole("Engineer");
        protected bool IsCustomer => User.IsInRole("Customer");
    }
}
