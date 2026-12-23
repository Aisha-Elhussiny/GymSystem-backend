using GymSystem_backend.Entities;
using System.Linq.Expressions;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface IPlanRepositories
    {
        Task<IEnumerable<Plan>> GetPlansAsync( Expression<Func<Plan, bool>>? exp, CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdataAsync(CancellationToken ct =default);

    }
}
