using GymSystem_backend.Entities;
using GymSystem_backend.ViewModels.Member;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<int> UpdateAsync(Member entity, CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
    
        Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
    }
}
