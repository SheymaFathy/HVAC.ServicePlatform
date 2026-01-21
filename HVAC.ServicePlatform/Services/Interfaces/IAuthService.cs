using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterCustomerAsync(
            string name,
            string email,
            string phone,
            string password
        );

        Task<string> LoginAsync(string email, string password);

    }
}
