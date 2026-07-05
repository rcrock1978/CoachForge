using CoachForge.Domain.Exercises;

namespace CoachForge.Application.Exercises;

/// <summary>Persistence port for <see cref="Exercise"/>.</summary>
public interface IExerciseRepository
{
    Task AddAsync(Exercise exercise, CancellationToken cancellationToken = default);
    Task<Exercise?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Exercise?> FindByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Exercise>> ListAsync(string? category, string? equipment, int? difficulty, CancellationToken cancellationToken = default);
}
