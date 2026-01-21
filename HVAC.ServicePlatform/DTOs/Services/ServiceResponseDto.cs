namespace HVAC.ServicePlatform.DTOs.Services
{
    public class ServiceResponseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public decimal BasePrice { get; set; }
        public bool IsActive { get; set; }
    }
}
