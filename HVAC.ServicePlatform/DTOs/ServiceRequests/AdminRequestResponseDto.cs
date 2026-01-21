using HVAC.ServicePlatform.Enums;

namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{
    public class AdminRequestResponseDto
    {  public int Id { get; set; }

        public string CustomerName { get; set; } = null!;
        public string CustomerEmail { get; set; } = null!;

        public string ServiceName { get; set; } = null!;

        public int AcCount { get; set; }
        public decimal EstimatedPrice { get; set; }

        public RequestStatus Status { get; set; }

        public int? EngineerId { get; set; }
        public string? EngineerName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
