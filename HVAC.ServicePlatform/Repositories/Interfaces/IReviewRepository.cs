using HVAC.ServicePlatform.Entities;
using System.Linq.Expressions;

namespace HVAC.ServicePlatform.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<bool> AnyAsync(Expression<Func<Review, bool>> predicate);

        Task<IEnumerable<Review>> GetAllWithDetailsAsync();
        Task<IEnumerable<Review>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Review>> GetByEngineerIdAsync(int engineerId);

        Task AddAsync(Review review);
        Task SaveChangesAsync();
    }
}
