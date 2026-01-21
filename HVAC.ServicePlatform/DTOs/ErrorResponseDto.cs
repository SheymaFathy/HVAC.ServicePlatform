namespace HVAC.ServicePlatform.DTOs
{
    public class ErrorResponseDto
    {
        public string Error { get; set; } = null!;
        public int StatusCode { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
