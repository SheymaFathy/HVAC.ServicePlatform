namespace HVAC.ServicePlatform.DTOs.Reviews
{
    public class ReviewResponseDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public string CustomerName { get; set; } = null!;
        public int ServiceRequestId { get; set; }
        public string? EngineerName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
