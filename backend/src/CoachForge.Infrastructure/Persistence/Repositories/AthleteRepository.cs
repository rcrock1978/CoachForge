using CoachForge.Application.Abstractions;
using CoachForge.Domain.Athletes;
using CoachForge.Domain.Common;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IAthleteRepository"/>.</summary>
public sealed class AthleteRepository : IAthleteRepository
{
    private readonly CoachForgeDbContext _db;

    public AthleteRepository(CoachForgeDbContext db) => _db = db;

    public Task<Athlete?> FindByIdAsync(Guid athleteId, CancellationToken cancellationToken = default)
        => _db.Set<Athlete>().FirstOrDefaultAsync(a => a.Id.Value == athleteId, cancellationToken);

    public Task<Athlete?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Set<Athlete>().FirstOrDefaultAsync(a => a.Email == normalized, cancellationToken);
    }

    public async Task AddAsync(Athlete athlete, CancellationToken cancellationToken = default)
    {
        await _db.Set<Athlete>().AddAsync(athlete, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<(IReadOnlyList<Athlete> Items, int TotalCount)> ListAsync(
        int page, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _db.Set<Athlete>().AsNoTracking().Where(a => a.DeletedAt == null);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a => a.DisplayName.ToLower().Contains(term) || a.Email.ToLower().Contains(term));
        }
        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var items = await query
            .OrderBy(a => a.DisplayName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return (items, total);
    }
}
