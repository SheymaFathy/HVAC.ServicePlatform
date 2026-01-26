using HVAC.ServicePlatform.DTOs.Reviews;

namespace HVAC.ServicePlatform.Services.Interfaces
{
    public interface IReviewService
    {
        /// <summary>
        /// Customer adds review after request completion
        /// </summary>
        Task AddReviewAsync(int customerId, CreateReviewDto dto);

        /// <summary>
        /// Get all reviews for a specific engineer (by engineer ID)
        /// </summary>
        Task<IEnumerable<ReviewResponseDto>> GetEngineerReviewsAsync(int engineerId);

        /// <summary>
        /// Get reviews for engineer by user ID
        /// </summary>
        Task<IEnumerable<ReviewResponseDto>> GetEngineerReviewsByUserAsync(int userId);

        /// <summary>
        /// Get reviews created by a customer
        /// </summary>
        Task<IEnumerable<ReviewResponseDto>> GetCustomerReviewsAsync(int customerId);

        /// <summary>
        /// Get all reviews (Admin only)
        /// </summary>
        Task<IEnumerable<ReviewResponseDto>> GetAllReviewsAsync();
    }
}
