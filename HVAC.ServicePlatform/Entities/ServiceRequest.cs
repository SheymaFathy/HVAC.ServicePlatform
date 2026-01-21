using HVAC.ServicePlatform.Enums;

namespace HVAC.ServicePlatform.Entities
{
    public class ServiceRequest : BaseEntity
    {
        // Customer
        public int CustomerId { get; set; }
        public User Customer { get; set; } = null!;

        // Assigned Engineer
        public int? EngineerId { get; set; }
        public Engineer? Engineer { get; set; }

        // Service
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public int AcCount { get; set; }
        public DateTime PreferredDateTime { get; set; }
        public string? Notes { get; set; }
        public RequestStatus Status { get; set; }
        public decimal EstimatedPrice { get; set; }
        public decimal? FinalPrice { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Navigation
        public Review? Review { get; set; }
    }
}
