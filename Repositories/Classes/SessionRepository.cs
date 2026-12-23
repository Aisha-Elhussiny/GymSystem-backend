using GymSystem_backend.Contexts;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_backend.Repositories.Classes;

public class SessionRepository : GenericRepository<Session>, ISessionRepository
{
    private readonly GymDbContext dbContext;

    public SessionRepository(GymDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<List<Session>> GetAllSessionsAsync(
        CancellationToken ct = default)
    {
        return await dbContext.Sessions
            .AsNoTracking()
            .Include(S => S.Trainer)
            .OrderBy(S => S.StartDate)
            .ToListAsync(ct);
    }

    public async Task<Session?> GetSessionWithTrainerAsync(
        int id, CancellationToken ct = default)
    {
        return await dbContext.Sessions
            .AsNoTracking()
            .Include(S => S.Trainer)
            .FirstOrDefaultAsync(S => S.Id == id, ct);
    }
}