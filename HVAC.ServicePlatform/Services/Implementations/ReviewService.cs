//using HVAC.ServicePlatform.DTOs.Reviews;
//using HVAC.ServicePlatform.Entities;
//using HVAC.ServicePlatform.Enums;
//using HVAC.ServicePlatform.Repositories.Interfaces;
//using HVAC.ServicePlatform.Services.Interfaces;

//namespace HVAC.ServicePlatform.Services.Implementations
//{
//    public class ReviewService : IReviewService
//    {
//        private readonly IServiceRequestRepository _requestRepo;
//        private readonly IReviewRepository _reviewRepo;

//        public ReviewService(
//            IServiceRequestRepository requestRepo,
//            IReviewRepository reviewRepo)
//        {
//            _requestRepo = requestRepo;
//            _reviewRepo = reviewRepo;
//        }

//        public async Task AddReviewAsync(int customerId, CreateReviewDto dto)
//        {
//            var request = await _requestRepo.GetByIdAsync(dto.ServiceRequestId)
//                ?? throw new Exception("Request not found");

//            if (request.CustomerId != customerId)
//                throw new Exception("Not your request");

//            if (request.Status != RequestStatus.Completed)
//                throw new Exception("Cannot review before completion");

//            var exists = await _reviewRepo
//                .AnyAsync(r => r.ServiceRequestId == dto.ServiceRequestId);

//            if (exists)
//                throw new Exception("Review already exists");

//            var review = new Review
//            {
//                ServiceRequestId = dto.ServiceRequestId,
//                EngineerId = request.EngineerId!.Value,
//                CustomerId = customerId,
//                Rating = dto.Rating,
//                Comment = dto.Comment
//            };

//            await _reviewRepo.AddAsync(review);
//            await _reviewRepo.SaveChangesAsync();
//        }

//        public async Task<IEnumerable<ReviewResponseDto>> GetEngineerReviewsAsync(int engineerId)
//        {
//            var reviews = await _reviewRepo.FindAsync(r => r.EngineerId == engineerId);

//            return reviews.Select(r => new ReviewResponseDto
//            {
//                Id = r.Id,
//                Rating = r.Rating,
//                Comment = r.Comment,
//                CustomerName = r.Customer.Name,
//                CreatedAt = r.CreatedAt
//            });
//        }

//        public async Task<IEnumerable<ReviewResponseDto>> GetCustomerReviewsAsync(int customerId)
//        {
//            var reviews = await _reviewRepo.FindAsync(r => r.CustomerId == customerId);

//            return reviews.Select(r => new ReviewResponseDto
//            {
//                Id = r.Id,
//                Rating = r.Rating,
//                Comment = r.Comment,
//                CustomerName = r.Customer.Name,
//                CreatedAt = r.CreatedAt
//            });
//        }
//    }
//}
