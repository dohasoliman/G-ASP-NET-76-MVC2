using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;

namespace MVC2.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.ToListAsync(ct);
        }
        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default) {
            return await _dbContext.Plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
