using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Repositories.Classes;

public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    private readonly GymDbContext dbContext;

    public TrainerRepository(GymDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(
        CancellationToken ct = default)
    {
        return await dbContext.Trainers
            .AsNoTracking()
            .OrderBy(T => T.Name)
            .ToListAsync(ct);
    }

    public Task<bool> ContactExistsAsync(
        string email, string phone, int exceptId, CancellationToken ct)
    {
        return AnyAsync(T => T.Id != exceptId &&
            (T.Email == email || T.Phone == phone), ct);
    }

    public Task<bool> HasSessionsAsync(int id, CancellationToken ct)
    {
        return dbContext.Sessions
            .AnyAsync(S => S.TrainerId == id, ct);
    }

}
