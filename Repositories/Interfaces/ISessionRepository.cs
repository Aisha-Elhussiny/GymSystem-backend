using GymSystem_backend.Entities;

namespace GymSystem_backend.Repositories.Interfaces;

public interface ISessionRepository : IGenericRepository<Session>
{
    Task<List<Session>> GetAllSessionsAsync(
        CancellationToken ct = default);

    Task<Session?> GetSessionWithTrainerAsync(
        int id, CancellationToken ct = default);
}
