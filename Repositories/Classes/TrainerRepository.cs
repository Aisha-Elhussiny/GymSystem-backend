using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Repositories.Classes;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext dbContext;

    public TrainerRepository(GymDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
    {
        return await dbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToListAsync(ct);
    }

    public Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return dbContext.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public Task<bool> ContactExistsAsync(string email, string phone, int exceptId, CancellationToken ct)
    {
        return dbContext.Trainers.AnyAsync(t => t.Id != exceptId &&
            (t.Email == email || t.Phone == phone), ct);
    }

    public Task<bool> HasSessionsAsync(int id, CancellationToken ct)
    {
        return dbContext.Sessions.AnyAsync(s => s.TrainerId == id, ct);
    }

    public async Task AddAsync(Trainer trainer, CancellationToken ct)
    {
        dbContext.Trainers.Add(trainer);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Trainer trainer, CancellationToken ct)
    {
        trainer.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Trainer trainer, CancellationToken ct)
    {
        dbContext.Trainers.Remove(trainer);
        await dbContext.SaveChangesAsync(ct);
    }
}
