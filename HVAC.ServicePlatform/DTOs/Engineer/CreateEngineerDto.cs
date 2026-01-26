using System.ComponentModel.DataAnnotations;

namespace HVAC.ServicePlatform.DTOs.Engineers
{
    public class CreateEngineerDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Phone { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string City { get; set; } = null!;

        [Required]
        public string Specialization { get; set; } = null!;
    }
}
