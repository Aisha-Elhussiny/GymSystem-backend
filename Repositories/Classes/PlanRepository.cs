using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Classes
{
    public class PlanRepository : IPlanRepositories
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync( Expression<Func<Plan, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? 
                await dbContext.Plans.AsNoTracking().ToListAsync(ct) 
                : await dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }

        public async Task<int> UpdataAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return 0;
            }
        }
    }
}
