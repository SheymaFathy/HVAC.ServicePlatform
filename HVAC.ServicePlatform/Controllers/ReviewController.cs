using AutoMapper;
using HVAC.ServicePlatform.DTOs.Reviews;
using HVAC.ServicePlatform.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HVAC.ServicePlatform.Controllers
{
    [Route("api/[controller]")]
    public class ReviewController : BaseController
    {
        private readonly IReviewService _reviewService;
        private readonly IMapper _mapper;

        public ReviewController(
            IReviewService reviewService,
            IMapper mapper)
        {
            _reviewService = reviewService;
            _mapper = mapper;
        }

        // ================= Customer =================

        /// <summary>
        /// Customer adds review for a completed request
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
        {
            if (!IsCustomer)
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _reviewService.AddReviewAsync(UserId, dto);

            return Ok(new { message = "Review added successfully" });
        }

        /// <summary>
        /// Customer gets his own reviews
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyReviews()
        {
            if (!IsCustomer)
                return Forbid();

            var reviews = await _reviewService.GetCustomerReviewsAsync(UserId);

            return Ok(reviews);
        }

        // ================= Engineer =================

        /// <summary>
        /// Engineer gets reviews written about him
        /// </summary>
        [HttpGet("engineer")]
        public async Task<IActionResult> GetEngineerReviews()
        {
            if (!IsEngineer)
                return Forbid();

            var reviews = await _reviewService.GetEngineerReviewsByUserAsync(UserId);

            return Ok(reviews);
        }

        // ================= Admin =================

        /// <summary>
        /// Admin gets all reviews
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllReviews()
        {
            if (!IsAdmin)
                return Forbid();

            var reviews = await _reviewService.GetAllReviewsAsync();

            return Ok(reviews);
        }
    }
}
