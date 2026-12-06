using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class ProfessionalProfileRepository : GenericRepository<ProfessionalProfile>, IProfessionalProfileRepository
    {
        public ProfessionalProfileRepository(NexoContext dbContext) : base(dbContext) { }

        public async Task<ProfessionalProfile?> GetByUserIdAsync(string userId)
        {
            return await _dbContext.ProfessionalProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<List<ProfessionalProfile>> GetAllActiveAsync()
        {
            return await _dbContext.ProfessionalProfiles
                .Where(p => p.IsActive)
                .ToListAsync();
        }
    }
}