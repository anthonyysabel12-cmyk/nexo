using Core.Application.DTOs.Professional;

namespace Core.Application.Interfaces
{
    public interface IProfessionalProfileService
    {
        Task<ProfessionalProfileResponseDto> GetProfileByUserIdAsync(string userId);
        Task<ProfessionalProfileResponseDto> UpdateProfileAsync(UpdateProfessionalProfileDto dto);
        Task<List<ProfessionalProfileDto>> GetAllActiveProfilesAsync();
        Task<List<ProfessionalSummaryDto>> GetAllSummariesAsync();
    }
}