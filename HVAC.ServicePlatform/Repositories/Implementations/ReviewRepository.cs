//using HVAC.ServicePlatform.Data;
//using HVAC.ServicePlatform.Repositories.Interfaces;
//using HVAC.ServicePlatform.Entities;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Expressions;
//using System.Threading.Tasks;

//namespace HVAC.ServicePlatform.Repositories.Implementations
//{
//    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
//    {
//        private readonly AppDbContext _context;

//        public ReviewRepository(AppDbContext context) : base(context)
//        {
//            _context = context;
//        }

//        public async Task<bool> AnyAsync(Expression<Func<Review, bool>> predicate)
//        {
//            return await _context.Reviews.AnyAsync(predicate);
//        }
//    }
//}
