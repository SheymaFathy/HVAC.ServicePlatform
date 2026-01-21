using System.ComponentModel.DataAnnotations;

namespace HVAC.ServicePlatform.DTOs.Services
{
    public class CreateServiceDto
    {
        [Required(ErrorMessage = "Code is required")]
        [StringLength(50, ErrorMessage = "Code cannot exceed 50 characters")]
        public string Code { get; set; } = null!;

        [Required(ErrorMessage = "Arabic Name is required")]
        [StringLength(150, ErrorMessage = "Arabic Name cannot exceed 150 characters")]
        public string NameAr { get; set; } = null!;

        [Required(ErrorMessage = "English Name is required")]
        [StringLength(150, ErrorMessage = "English Name cannot exceed 150 characters")]
        public string NameEn { get; set; } = null!;

        [Required(ErrorMessage = "Arabic Description is required")]
        public string DescriptionAr { get; set; } = null!;

        [Required(ErrorMessage = "English Description is required")]
        public string DescriptionEn { get; set; } = null!;

        [Required(ErrorMessage = "Base Price is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Base Price must be between 0.01 and 999999.99")]
        public decimal BasePrice { get; set; }
    }
}
