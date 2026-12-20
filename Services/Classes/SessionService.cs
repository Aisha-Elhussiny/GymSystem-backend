using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.SessionViewModels;

namespace GymSystem_backend.Services.Classes;

public class SessionService : ISessionService
{
    private readonly ISessionRepository repo;
    private readonly ITrainerRepository trainerRepo;
    private readonly IMapper mapper;

    public SessionService(ISessionRepository repo, ITrainerRepository trainerRepo, IMapper mapper)
    {
        this.repo = repo;
        this.trainerRepo = trainerRepo;
        this.mapper = mapper;
    }

    public async Task<List<TrainerSelectViewModel>> GetTrainersAsync(CancellationToken ct)
    {
        var trainers = await trainerRepo.GetAllTrainersAsync(ct);
        return mapper.Map<List<TrainerSelectViewModel>>(trainers);
    }

    public async Task<List<SessionViewModel>> GetAllAsync(CancellationToken ct)
    {
        var sessions = await repo.GetAllSessionsAsync(ct);
        return mapper.Map<List<SessionViewModel>>(sessions);
    }

    public async Task<SessionViewModel?> GetDetailsAsync(
      int id, CancellationToken ct)
    {
        var session = await repo.GetSessionWithTrainerAsync(id, ct);

        if (session == null)
            return null;

        return mapper.Map<SessionViewModel>(session);
    }

    public async Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct)
    {
        var session = await repo.GetByIdAsync(id, ct);
        return session == null ? null : mapper.Map<UpdateSessionViewModel>(session);
    }

    private async Task<string?> ValidateAsync(DateTime start, DateTime end, int trainerId, CancellationToken ct)
    {
        if (start <= DateTime.Now) return "Choose a future start date and time.";
        if (end <= start) return "End date must be after start date.";
        if (await trainerRepo.GetByIdAsync(trainerId, ct) == null) return "Please choose an existing trainer.";
        return null;
    }

    public async Task<string?> AddAsync(
        CreateSessionViewModel model, CancellationToken ct)
    {
        var error = await ValidateAsync(
            model.StartDate, model.EndDate, model.TrainerId, ct);

        if (error != null)
            return error;

        var session = mapper.Map<Session>(model);

        var result = await repo.AddAsync(session, ct) > 0;

        if (!result)
            return "Failed to add session.";

        return null;
    }

    public async Task<string?> UpdateAsync(
        int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        var session = await repo.GetByIdAsync(id, ct);

        if (session == null)
            return "Session not found.";

        if (session.StartDate <= DateTime.Now)
            return "Only upcoming sessions can be edited.";

        var error = await ValidateAsync(
            model.StartDate, model.EndDate, model.TrainerId, ct);

        if (error != null)
            return error;

        mapper.Map(model, session);


        var result = await repo.UpdateAsync(session, ct) > 0;

        if (!result)
            return "Failed to update session.";

        return null;
    }

    public async Task<string?> DeleteAsync(
      int id, CancellationToken ct)
    {
        var session = await repo.GetByIdAsync(id, ct);

        if (session == null)
            return "Session not found.";

        if (session.StartDate <= DateTime.Now)
            return "Only upcoming sessions can be deleted.";

        var result = await repo.DeleteAsync(session, ct) > 0;

        if (!result)
            return "Failed to delete session.";

        return null;
    }
}
