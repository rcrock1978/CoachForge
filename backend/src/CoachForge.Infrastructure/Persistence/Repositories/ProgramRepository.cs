using CoachForge.Application.Athletes;
using CoachForge.Application.Programs;
using CoachForge.Domain.Programs;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

public sealed class ProgramRepository : IProgramRepository
{
    private readonly CoachForgeDbContext _db;

    public ProgramRepository(CoachForgeDbContext db) => _db = db;

    public Task<Program?> FindByIdAsync(Guid programId, CancellationToken cancellationToken = default)
        => _db.Set<Program>().FirstOrDefaultAsync(p => p.Id.Value == programId, cancellationToken);

    public Task<Program?> FindActiveByAthleteIdAsync(Guid athleteId, CancellationToken cancellationToken = default)
        => _db.Set<Program>().FirstOrDefaultAsync(p => p.AthleteId == athleteId && p.State == ProgramState.Active, cancellationToken);

    public Task<Program?> FindInReviewByAthleteIdAsync(Guid athleteId, CancellationToken cancellationToken = default)
        => _db.Set<Program>().FirstOrDefaultAsync(p => p.AthleteId == athleteId && p.State == ProgramState.InReview, cancellationToken);

    public async Task AddAsync(Program program, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Set<Program>().FirstOrDefaultAsync(p => p.Id.Value == program.Id.Value, cancellationToken).ConfigureAwait(false);
        if (existing is null)
        {
            await _db.Set<Program>().AddAsync(program, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _db.Set<Program>().Entry(existing).CurrentValues.SetValues(program);
        }
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
