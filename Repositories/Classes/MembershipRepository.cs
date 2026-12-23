using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp is null ? await dbContext.MemberShips.Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct)
                : await dbContext.MemberShips.Include(m => m.Member).Include(m => m.Plan).Where(exp).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MemberShips
                .Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);

        }
    }
}
