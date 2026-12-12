using GymSystem_backend.Entities;

namespace GymSystem_backend.Repositories.Interfaces;

public interface ITrainerRepository
{
    Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
    Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ContactExistsAsync(string email, string phone, int exceptId, CancellationToken ct);
    Task<bool> HasSessionsAsync(int id, CancellationToken ct);
    Task AddAsync(Trainer trainer, CancellationToken ct);
    Task UpdateAsync(Trainer trainer, CancellationToken ct);
    Task DeleteAsync(Trainer trainer, CancellationToken ct);
}
