namespace HVAC.ServicePlatform.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int? ServiceRequestId { get; set; }
        public ServiceRequest? ServiceRequest { get; set; }

        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
    }
}
