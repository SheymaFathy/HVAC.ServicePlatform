using HVAC.ServicePlatform.Entities;

namespace HVAC.ServicePlatform.Repositories.Interfaces
{
    public interface IEngineerRepository
    {
        Task<Engineer?> GetByIdAsync(int engineerId);
        Task<Engineer?> GetByUserIdAsync(int userId);
    }

}
