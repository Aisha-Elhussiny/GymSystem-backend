using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace GymSystem_backend.Repositories.Classes
{
    public class MemberRepositry : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepositry(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

     

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(exp, ct);
        }

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
           dbContext.Members.Remove(member);
            return SaveAsync(ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id, ct);
        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(Member entity, CancellationToken ct = default)
        {
           return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
    