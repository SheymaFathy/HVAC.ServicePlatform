using HVAC.ServicePlatform.Data;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace HVAC.ServicePlatform.Repositories.Implementations
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // ================= Utilities =================

        public async Task<bool> AnyAsync(Expression<Func<Review, bool>> predicate)
        {
            return await _context.Reviews.AnyAsync(predicate);
        }

        // ================= Queries with Includes =================

        public async Task<IEnumerable<Review>> GetAllWithDetailsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Engineer)
                    .ThenInclude(e => e.User)
                .Include(r => r.ServiceRequest)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Engineer)
                    .ThenInclude(e => e.User)
                .Include(r => r.ServiceRequest)
                .Where(r => r.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByEngineerIdAsync(int engineerId)
        {
            return await _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Engineer)
                    .ThenInclude(e => e.User)
                .Include(r => r.ServiceRequest)
                .Where(r => r.EngineerId == engineerId)
                .ToListAsync();
        }
    }
}
