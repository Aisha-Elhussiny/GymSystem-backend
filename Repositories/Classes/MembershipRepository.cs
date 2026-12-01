using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
           return await dbContext.MemberShips.AnyAsync(expression, ct);
        }
    }
}
