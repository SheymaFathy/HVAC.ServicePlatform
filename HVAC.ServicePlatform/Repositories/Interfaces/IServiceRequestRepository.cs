using HVAC.ServicePlatform.Entities;
using System.Linq.Expressions;

namespace HVAC.ServicePlatform.Repositories.Interfaces
{
    public interface IServiceRequestRepository
    {
        Task<ServiceRequest?> GetByIdAsync(int id);
        Task<IEnumerable<ServiceRequest>> GetAllWithDetailsAsync();

        Task<IEnumerable<ServiceRequest>> FindAsync(
            Expression<Func<ServiceRequest, bool>> predicate);

        // ⭐️ جديد – طلبات مهندس معيّن
        Task<IEnumerable<ServiceRequest>> GetByEngineerIdAsync(int engineerId);

        Task AddAsync(ServiceRequest request);
        Task SaveChangesAsync();
    }
}
