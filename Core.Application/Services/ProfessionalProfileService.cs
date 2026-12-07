using Core.Application.DTOs.Professional;
using Core.Application.Interfaces;
using Core.Domain.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;

namespace Core.Application.Services
{
    public class ProfessionalProfileService : IProfessionalProfileService
    {
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IAccountService _accountService;

        public ProfessionalProfileService(
            IProfessionalProfileRepository profileRepository,
            IAccountService accountService)
        {
            _profileRepository = profileRepository;
            _accountService = accountService;
        }

        public async Task<ProfessionalProfileResponseDto> GetProfileByUserIdAsync(string userId)
        {
            var response = new ProfessionalProfileResponseDto();

            var user = await _accountService.GetUserById(userId);
            if (user == null)
            {
                response.HasError = true;
                response.Error = "User account not found.";
                return response;
            }

            var profile = await _profileRepository.GetByUserIdAsync(userId);

            // Auto-create an empty profile record on first visit so it is always ready to edit
            if (profile == null)
            {
                profile = new ProfessionalProfile
                {
                    UserId = userId,
                    Specialty = Specialty.None,
                    IsActive = true
                };

                profile = await _profileRepository.AddAsync(profile);
            }

            response.Profile = new ProfessionalProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FullName = $"{user.Name} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.Phone ?? "Not provided",
                Description = profile.Description,
                Specialty = profile.Specialty,
                Location = profile.Location,
            };

            return response;
        }

        public async Task<ProfessionalProfileResponseDto> UpdateProfileAsync(UpdateProfessionalProfileDto dto)
        {
            var response = new ProfessionalProfileResponseDto();

            if (dto.Description != null && dto.Description.Length > 1024)
            {
                response.HasError = true;
                response.Error = "Description cannot exceed 1024 characters.";
                return response;
            }

            var profile = await _profileRepository.GetByUserIdAsync(dto.UserId);

            if (profile == null)
            {
                profile = new ProfessionalProfile
                {
                    UserId = dto.UserId,
                    Description = dto.Description?.Trim(),
                    Specialty = dto.Specialty,
                    Location = dto.Location?.Trim(),
                    IsActive = true
                };

                await _profileRepository.AddAsync(profile);
            }
            else
            {
                profile.Description = dto.Description?.Trim();
                profile.Specialty = dto.Specialty;
                profile.Location = dto.Location?.Trim();
                profile.UpdatedAt = DateTime.UtcNow;

                await _profileRepository.UpdateAsync(profile);
            }

            return await GetProfileByUserIdAsync(dto.UserId);
        }

        public async Task<List<ProfessionalProfileDto>> GetAllActiveProfilesAsync()
        {
            var profiles = await _profileRepository.GetAllActiveAsync();
            var result = new List<ProfessionalProfileDto>();

            foreach (var profile in profiles)
            {
                var user = await _accountService.GetUserById(profile.UserId);
                if (user == null) continue;

                result.Add(new ProfessionalProfileDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    FullName = $"{user.Name} {user.LastName}".Trim(),
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.Phone ?? string.Empty,
                    Description = profile.Description,
                    Specialty = profile.Specialty,
                    Location = profile.Location,
                });
            }

            return result;
        }

        public async Task<List<ProfessionalSummaryDto>> GetAllSummariesAsync()
        {
            var profiles = await _profileRepository.GetAllAsync();
            var summaries = new List<ProfessionalSummaryDto>();

            foreach (var profile in profiles)
            {
                var user = await _accountService.GetUserById(profile.UserId);
                if (user == null) continue;

                var description = profile.Description ?? string.Empty;
                var shortDescription = description.Length > 140
                    ? description[..140].TrimEnd() + "..."
                    : description;

                summaries.Add(new ProfessionalSummaryDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    FullName = $"{user.Name} {user.LastName}".Trim(),
                    Specialty = profile.Specialty,
                    Location = string.IsNullOrWhiteSpace(profile.Location) ? "Ubicación no especificada" : profile.Location,
                    ShortDescription = string.IsNullOrWhiteSpace(shortDescription) ? "Sin descripción disponible." : shortDescription
                });
            }

            return summaries;
        }
    }
}