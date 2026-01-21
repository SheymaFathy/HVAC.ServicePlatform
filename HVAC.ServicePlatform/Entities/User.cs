using HVAC.ServicePlatform.Enums;
using System.Collections.Generic;

namespace HVAC.ServicePlatform.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public UserRole Role { get; set; }

        // Navigation
        // User → Engineer (1 : 1)
        public Engineer? Engineer { get; set; }

        // User → ServiceRequests (as Customer)
        public ICollection<ServiceRequest> CustomerServiceRequests { get; set; }
            = new List<ServiceRequest>();
    }
}
