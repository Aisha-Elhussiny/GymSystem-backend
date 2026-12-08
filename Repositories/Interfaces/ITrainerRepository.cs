using GymSystem_backend.Entities;

namespace GymSystem_backend.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
