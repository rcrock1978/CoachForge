using CoachForge.Application.Exercises;
using CoachForge.Domain.Exercises;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

public sealed class ExerciseRepository : IExerciseRepository
{
    private readonly CoachForgeDbContext _db;
    public ExerciseRepository(CoachForgeDbContext db) => _db = db;

    public async Task AddAsync(Exercise exercise, CancellationToken cancellationToken = default)
    {
        await _db.Set<Exercise>().AddAsync(exercise, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<Exercise?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Set<Exercise>().FirstOrDefaultAsync(e => e.Id.Value == id, cancellationToken);

    public Task<Exercise?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var n = name.Trim().ToLower();
        return _db.Set<Exercise>().FirstOrDefaultAsync(e => e.Name.ToLower() == n, cancellationToken);
    }

    public async Task<IReadOnlyList<Exercise>> ListAsync(string? category, string? equipment, int? difficulty, CancellationToken cancellationToken = default)
    {
        var query = _db.Set<Exercise>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(e => e.Category == category.Trim().ToLower());
        if (difficulty is int d) query = query.Where(e => e.Difficulty == d);
        return await query.OrderBy(e => e.Name).ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}
