using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace GymSystem_backend.Repositories.Classes
{
    public class MemberRepositry : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepositry(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return dbContext.Members.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
    