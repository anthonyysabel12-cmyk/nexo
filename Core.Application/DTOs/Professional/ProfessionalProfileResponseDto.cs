namespace Core.Application.DTOs.Professional
{
    public class ProfessionalProfileResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public ProfessionalProfileDto? Profile { get; set; }
    }
}