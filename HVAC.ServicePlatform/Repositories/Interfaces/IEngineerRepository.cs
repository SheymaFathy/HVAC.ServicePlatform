using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Repositories.Interfaces
{
    public interface IEngineerRepository
    {
        Task<Engineer?> GetByIdAsync(int engineerId);
        Task<Engineer?> GetByUserIdAsync(int userId);
        Task<IEnumerable<Engineer>> GetAllAsync();

        // New methods to add an engineer and save changes
        Task AddAsync(Engineer engineer);
        Task SaveChangesAsync();
    }
}
