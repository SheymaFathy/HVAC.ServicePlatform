using HVAC.ServicePlatform.Enums;

namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{
    public class ServiceRequestResponseDto
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int AcCount { get; set; }
        public decimal EstimatedPrice { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
