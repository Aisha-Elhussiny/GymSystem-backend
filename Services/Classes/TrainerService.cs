using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Trainer;

namespace GymSystem_backend.Services.Classes;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository repo;
    private readonly IMapper mapper;

    private const string Duplicate =
        "Another trainer already uses this email or phone number.";

    public TrainerService(ITrainerRepository repo, IMapper mapper)
    {
        this.repo = repo;
        this.mapper = mapper;
    }

    public async Task<List<TrainerViewModel>> GetAllAsync(
        CancellationToken ct)
    {
        var trainers = await repo.GetAllTrainersAsync(ct);

        return mapper.Map<List<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerViewModel?> GetDetailsAsync(
        int id, CancellationToken ct)
    {
        var trainer = await repo.GetByIdAsync(id, ct);

        if (trainer == null)
            return null;

        return mapper.Map<TrainerViewModel>(trainer);
    }

    public async Task<TrainerToUpdateViewModel?> GetToUpdateAsync(
        int id, CancellationToken ct)
    {
        var trainer = await repo.GetByIdAsync(id, ct);

        if (trainer == null)
            return null;

        return mapper.Map<TrainerToUpdateViewModel>(trainer);
    }

    public async Task<string?> AddAsync(
        CreateTrainerViewModel model, CancellationToken ct)
    {
        if (await repo.ContactExistsAsync(
            model.Email, model.Phone, 0, ct))
            return Duplicate;

        var trainer = mapper.Map<Trainer>(model);

        trainer.CreatedAt = DateTime.UtcNow;
        trainer.UpdatedAt = DateTime.UtcNow;

        var result = await repo.AddAsync(trainer, ct) > 0;

        if (!result)
            return "Failed to add trainer.";

        return null;
    }

    public async Task<string?> UpdateAsync(
        int id, TrainerToUpdateViewModel model, CancellationToken ct)
    {
        var trainer = await repo.GetByIdAsync(id, ct);

        if (trainer == null)
            return "Trainer not found.";

        if (await repo.ContactExistsAsync(
            model.Email, model.Phone, id, ct))
            return Duplicate;

        mapper.Map(model, trainer);

        trainer.UpdatedAt = DateTime.UtcNow;

        var result = await repo.UpdateAsync(trainer, ct) > 0;

        if (!result)
            return "Failed to update trainer.";

        return null;
    }

    public async Task<string?> DeleteAsync(
        int id, CancellationToken ct)
    {
        var trainer = await repo.GetByIdAsync(id, ct);

        if (trainer == null)
            return "Trainer not found.";

        if (await repo.HasSessionsAsync(id, ct))
            return "This trainer has sessions on record and cannot be deleted.";

        var result = await repo.DeleteAsync(trainer, ct) > 0;

        if (!result)
            return "Failed to delete trainer.";

        return null;
    }
}