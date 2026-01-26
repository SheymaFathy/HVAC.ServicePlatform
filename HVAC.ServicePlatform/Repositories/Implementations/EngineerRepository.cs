using HVAC.ServicePlatform.Data;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HVAC.ServicePlatform.Repositories.Implementations
{
    public class EngineerRepository : IEngineerRepository
    {
        private readonly AppDbContext _context;

        public EngineerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Engineer?> GetByIdAsync(int engineerId)
        {
            return await _context.Engineers
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == engineerId);
        }

        public async Task<Engineer?> GetByUserIdAsync(int userId)
        {
            return await _context.Engineers
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId);
        }

        public async Task<IEnumerable<Engineer>> GetAllAsync()
        {
            return await _context.Engineers
                .Include(e => e.User)
                .ToListAsync();
        }

        public async Task AddAsync(Engineer engineer)
        {
            await _context.Engineers.AddAsync(engineer);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

}
