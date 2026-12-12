using GymSystem_backend.ViewModels.Trainer;

namespace GymSystem_backend.Services.Interfaces;

public interface ITrainerService
{
    Task<List<TrainerViewModel>> GetAllAsync(CancellationToken ct);
    Task<TrainerViewModel?> GetDetailsAsync(int id, CancellationToken ct);
    Task<TrainerToUpdateViewModel?> GetToUpdateAsync(int id, CancellationToken ct);
    Task<string?> AddAsync(CreateTrainerViewModel model, CancellationToken ct);
    Task<string?> UpdateAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct);
    Task<string?> DeleteAsync(int id, CancellationToken ct);
}
