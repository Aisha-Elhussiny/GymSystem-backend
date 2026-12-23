using GymSystem_backend.Entities;
using GymSystem_backend.ViewModels.Member;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);


    
    }
}
