using System.ComponentModel.DataAnnotations;

namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{
    public class CreateServiceRequestDto
    {
        [Required(ErrorMessage = "Service ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Service ID must be greater than 0")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "AC Count is required")]
        [Range(1, 100, ErrorMessage = "AC Count must be between 1 and 100")]
        public int AcCount { get; set; }

        [Required(ErrorMessage = "Preferred Date/Time is required")]
        public DateTime PreferredDateTime { get; set; }

        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
        public string? Notes { get; set; }
    }
}
