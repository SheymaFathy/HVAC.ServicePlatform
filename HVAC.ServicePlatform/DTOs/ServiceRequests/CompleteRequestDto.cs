using System.ComponentModel.DataAnnotations;

namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{
    public class CompleteRequestDto
    {
        [Required(ErrorMessage = "Final Price is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Final Price must be between 0.01 and 999999.99")]
        public decimal FinalPrice { get; set; }
    }
}
