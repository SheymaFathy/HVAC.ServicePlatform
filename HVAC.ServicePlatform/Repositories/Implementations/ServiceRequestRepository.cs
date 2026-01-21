using HVAC.ServicePlatform.Data;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HVAC.ServicePlatform.Repositories.Implementations
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly AppDbContext _context;

        public ServiceRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Engineer).ThenInclude(e => e.User)
                .Include(r => r.Service)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllWithDetailsAsync()
        {
            return await _context.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Engineer).ThenInclude(e => e.User)
                .Include(r => r.Service)
                .ToListAsync();
        }

        public async Task<IEnumerable<ServiceRequest>> FindAsync(
            Expression<Func<ServiceRequest, bool>> predicate)
        {
            return await _context.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Engineer).ThenInclude(e => e.User)
                .Include(r => r.Service)
                .Where(predicate)
                .ToListAsync();
        }

        // ⭐️ هذا هو المفتاح
        public async Task<IEnumerable<ServiceRequest>> GetByEngineerIdAsync(int engineerId)
        {
            return await _context.ServiceRequests
                .Include(r => r.Customer)
                .Include(r => r.Engineer).ThenInclude(e => e.User)
                .Include(r => r.Service)
                .Where(r => r.EngineerId == engineerId)
                .ToListAsync();
        }

        public async Task AddAsync(ServiceRequest request)
        {
            await _context.ServiceRequests.AddAsync(request);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
