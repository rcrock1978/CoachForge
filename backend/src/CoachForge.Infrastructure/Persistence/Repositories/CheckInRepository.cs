using CoachForge.Application.CheckIns;
using CoachForge.Domain.CheckIns;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

public sealed class CheckInRepository : ICheckInRepository
{
    private readonly CoachForgeDbContext _db;
    public CheckInRepository(CoachForgeDbContext db) => _db = db;

    public async Task AddAsync(CheckIn checkIn, CancellationToken cancellationToken = default)
    {
        await _db.Set<CheckIn>().AddAsync(checkIn, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task ReplaceForPeriodAsync(CheckIn replacement, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Set<CheckIn>()
            .FirstOrDefaultAsync(c => c.AthleteId == replacement.AthleteId && c.PeriodStart == replacement.PeriodStart, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
        {
            _db.Set<CheckIn>().Remove(existing);
        }
        await _db.Set<CheckIn>().AddAsync(replacement, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<CheckIn?> FindByPeriodAsync(Guid athleteId, DateOnly periodStart, CancellationToken cancellationToken = default)
        => _db.Set<CheckIn>().FirstOrDefaultAsync(c => c.AthleteId == athleteId && c.PeriodStart == periodStart, cancellationToken);

    public Task<CheckIn?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Set<CheckIn>().FirstOrDefaultAsync(c => c.Id.Value == id, cancellationToken);

    public async Task<IReadOnlyList<CheckIn>> ListAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default)
        => await _db.Set<CheckIn>()
            .Where(c => c.AthleteId == athleteId && c.CreatedAt >= DateTimeOffset.UtcNow.AddDays(-periodDays))
            .OrderByDescending(c => c.PeriodStart)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
}
