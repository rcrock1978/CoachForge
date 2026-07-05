using CoachForge.Domain.CheckIns;

namespace CoachForge.Application.CheckIns;

/// <summary>Persistence port for <see cref="CheckIn"/>.</summary>
public interface ICheckInRepository
{
    Task AddAsync(CheckIn checkIn, CancellationToken cancellationToken = default);
    Task<CheckIn?> FindByPeriodAsync(Guid athleteId, DateOnly periodStart, CancellationToken cancellationToken = default);
    Task<CheckIn?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CheckIn>> ListAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default);
    Task ReplaceForPeriodAsync(CheckIn checkIn, CancellationToken cancellationToken = default);
}
