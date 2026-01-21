using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Repositories.Interfaces
{
    public interface IServiceRepository : IGenericRepository<Service>
    {
        Task<IEnumerable<Service>> GetActiveServicesAsync();
        Task<Service?> GetByCodeAsync(string code);
    }
}
