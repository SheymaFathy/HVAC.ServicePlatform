using HVAC.ServicePlatform.DTOs.Reviews;
using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Enums;
using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

namespace HVAC.ServicePlatform.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IServiceRequestRepository _requestRepo;
        private readonly IReviewRepository _reviewRepo;
        private readonly IEngineerRepository _engineerRepo;

        public ReviewService(
            IServiceRequestRepository requestRepo,
            IReviewRepository reviewRepo,
            IEngineerRepository engineerRepo)
        {
            _requestRepo = requestRepo;
            _reviewRepo = reviewRepo;
            _engineerRepo = engineerRepo;
        }

        public async Task AddReviewAsync(int customerId, CreateReviewDto dto)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                throw new Exception("Rating must be between 1 and 5");

            var request = await _requestRepo.GetByIdAsync(dto.ServiceRequestId)
                ?? throw new Exception("Request not found");

            if (request.CustomerId != customerId)
                throw new Exception("Not your request");

            if (request.Status != RequestStatus.Completed)
                throw new Exception("Cannot review before completion");

            if (request.EngineerId == null)
                throw new Exception("Request has no assigned engineer");

            var exists = await _reviewRepo
                .AnyAsync(r => r.ServiceRequestId == dto.ServiceRequestId);

            if (exists)
                throw new Exception("Review already exists");

            var review = new Review
            {
                ServiceRequestId = dto.ServiceRequestId,
                EngineerId = request.EngineerId.Value,
                CustomerId = customerId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetEngineerReviewsByUserAsync(int userId)
        {
            var engineer = await _engineerRepo.GetByUserIdAsync(userId)
                ?? throw new Exception("Engineer not found");

            var reviews = await _reviewRepo.GetByEngineerIdAsync(engineer.Id);

            return reviews.Select(MapToDto);
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetCustomerReviewsAsync(int customerId)
        {
            var reviews = await _reviewRepo.GetByCustomerIdAsync(customerId);
            return reviews.Select(MapToDto);
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepo.GetAllWithDetailsAsync();
            return reviews.Select(MapToDto);
        }

        private static ReviewResponseDto MapToDto(Review r)
        {
            return new ReviewResponseDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerName = r.Customer.Name,
                EngineerName = r.Engineer.User.Name,
                ServiceRequestId = r.ServiceRequestId,
                CreatedAt = r.CreatedAt
            };
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetEngineerReviewsAsync(int engineerId)
        {
            var reviews = await _reviewRepo.GetByEngineerIdAsync(engineerId);

            return reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerName = r.Customer.Name,
                EngineerName = r.Engineer.User.Name,
                ServiceRequestId = r.ServiceRequestId,
                CreatedAt = r.CreatedAt
            });
        }

    }
}
