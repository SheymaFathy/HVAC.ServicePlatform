using HVAC.ServicePlatform.Entities;

public class Review : BaseEntity
{
    public int ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;

    public int EngineerId { get; set; }
    public Engineer Engineer { get; set; } = null!;

    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public int Rating { get; set; } // 1 → 5
    public string? Comment { get; set; }
}
