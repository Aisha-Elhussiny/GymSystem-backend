using GymSystem_backend.Entities;

namespace GymSystem_backend.Repositories.Interfaces;

public interface ITrainerRepository : IGenericRepository<Trainer>
{

    Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
    Task<bool> ContactExistsAsync(string email, string phone, int exceptId, CancellationToken ct);
    Task<bool> HasSessionsAsync(int id, CancellationToken ct);
  
}
