using CoachForge.Domain.Programs;

namespace CoachForge.Application.Programs;

/// <summary>Persistence port for <see cref="Program"/>.</summary>
public interface IProgramRepository
{
    Task<Program?> FindByIdAsync(Guid programId, CancellationToken cancellationToken = default);
    Task<Program?> FindActiveByAthleteIdAsync(Guid athleteId, CancellationToken cancellationToken = default);
    Task AddAsync(Program program, CancellationToken cancellationToken = default);
    Task<Program?> FindInReviewByAthleteIdAsync(Guid athleteId, CancellationToken cancellationToken = default);
}
