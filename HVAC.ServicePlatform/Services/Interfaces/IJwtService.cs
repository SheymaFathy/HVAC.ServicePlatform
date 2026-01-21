using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
