using HVAC.ServicePlatform.DTOs.Services;
using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IServiceService
    {
        Task<IEnumerable<Service>> GetActiveServicesAsync();
        Task<Service?> GetByIdAsync(int id);
        Task<Service> CreateAsync(Service service);
        Task UpdateAsync(int id, UpdateServiceDto dto);
        Task DeactivateAsync(int id);

    }
}
