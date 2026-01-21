using System.Collections.Generic;

namespace HVAC.ServicePlatform.Entities
{
    public class Engineer : BaseEntity
    {
        public int UserId { get; set; }

        public string City { get; set; } = null!;
        public string Specialization { get; set; } = null!;

        // Navigation
        public User User { get; set; } = null!;

        // Engineer → ServiceRequests
        public ICollection<ServiceRequest> ServiceRequests { get; set; }
            = new List<ServiceRequest>();
    }
}
