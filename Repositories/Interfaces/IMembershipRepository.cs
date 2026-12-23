using GymSystem_backend.Entities;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync( Expression<Func<MemberShip, bool>>? exp=null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now , CancellationToken ct = default);
    }
}
