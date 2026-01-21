namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{
    public class EngineerRequestResponseDto
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = null!;
        public int AcCount { get; set; }
        public decimal EstimatedPrice { get; set; }
        public decimal? FinalPrice { get; set; }
        public string Status { get; set; } = null!;
        public DateTime PreferredDateTime { get; set; }
    }
}
