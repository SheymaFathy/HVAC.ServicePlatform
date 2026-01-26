namespace HVAC.ServicePlatform.DTOs
{
    public class CreateNotificationDto
    {
        public int UserId { get; set; }
        public int? ServiceRequestId { get; set; }
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
