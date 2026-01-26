using System.ComponentModel.DataAnnotations;

namespace HVAC.ServicePlatform.DTOs.Reviews
{
    public class CreateReviewDto
    {
        [Required]
        public int ServiceRequestId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }
    }
}
