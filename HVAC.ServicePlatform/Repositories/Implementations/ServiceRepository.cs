using HVAC.ServicePlatform.Data;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HVAC.ServicePlatform.Repositories.Implementations
{
    public class ServiceRepository
        : GenericRepository<Service>, IServiceRepository
    {
        public ServiceRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Service>> GetActiveServicesAsync()
        {
            return await _dbSet
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task<Service?> GetByCodeAsync(string code)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.Code == code);
        }
    }
}
