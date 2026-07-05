using CoachForge.Domain.Athletes;

namespace CoachForge.Application.Abstractions;

/// <summary>
/// Persistence port for <see cref="Athlete"/>. Implemented in
/// Infrastructure (EF Core). Application depends only on this
/// abstraction; Clean Architecture (Constitution Principle II)
/// keeps the dependency direction inward.
/// </summary>
public interface IAthleteRepository
{
    Task<Athlete?> FindByIdAsync(Guid athleteId, CancellationToken cancellationToken = default);
    Task<Athlete?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(Athlete athlete, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Athlete> Items, int TotalCount)> ListAsync(
        int page, int pageSize, string? search, CancellationToken cancellationToken = default);
}
