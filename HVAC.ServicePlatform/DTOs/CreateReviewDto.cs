namespace HVAC.ServicePlatform.DTOs.Reviews
{
    public class CreateReviewDto
    {
        public int ServiceRequestId { get; set; }
        public int Rating { get; set; } // 1 - 5
        public string? Comment { get; set; }
    }
}
