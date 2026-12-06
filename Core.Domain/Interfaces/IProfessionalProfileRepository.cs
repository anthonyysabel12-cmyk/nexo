using Core.Domain.Entities;

namespace Core.Domain.Interfaces;

public interface IProfessionalProfileRepository : IGenericRepository<ProfessionalProfile>
{
    Task<ProfessionalProfile?> GetByUserIdAsync(string userId);
    Task<List<ProfessionalProfile>> GetAllActiveAsync();
}