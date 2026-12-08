using GymSystem_backend.Entities;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface IPlanRepositories
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdataAsync(CancellationToken ct =default);

    }
}
