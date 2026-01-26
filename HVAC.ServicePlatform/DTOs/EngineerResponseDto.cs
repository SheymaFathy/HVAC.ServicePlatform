namespace HVAC.ServicePlatform.DTOs
{
    public class EngineerResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string UserPhone { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
