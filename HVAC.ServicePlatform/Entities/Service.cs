namespace HVAC.ServicePlatform.Entities
{
    public class Service : BaseEntity
    {
        public string Code { get; set; } = null!;

        public string NameAr { get; set; } = null!;

        public string NameEn { get; set; } = null!;

        public string DescriptionAr { get; set; } = null!;

        public string DescriptionEn { get; set; } = null!;

        public decimal BasePrice { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}
