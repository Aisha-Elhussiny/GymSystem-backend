using GymSystem_backend.ViewModels.SessionViewModels;

namespace GymSystem_backend.Services.Interfaces;

public interface ISessionService
{
    Task<List<TrainerSelectViewModel>> GetTrainersAsync(CancellationToken ct);
    Task<List<SessionViewModel>> GetAllAsync(CancellationToken ct);
    Task<SessionViewModel?> GetDetailsAsync(int id, CancellationToken ct);
    Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct);
    Task<string?> AddAsync(CreateSessionViewModel model, CancellationToken ct);
    Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct);
    Task<string?> DeleteAsync(int id, CancellationToken ct);
}
