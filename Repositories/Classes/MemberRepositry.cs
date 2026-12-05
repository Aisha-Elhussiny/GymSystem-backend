using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace GymSystem_backend.Repositories.Classes
{
    public class MemberRepositry : IMemberReposiyiry
    {
       

        public Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await dbcontext.Members,asnotracking().ToListAsync(ct);
        }
    }
}
    