using CoachForge.Domain.Common;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CoachForge.Infrastructure.Wearables;

/// <summary>
/// T112a — Wearable metric cold-tier handoff and purge background
/// service. Per data-model.md Retention: 90 days hot (Postgres
/// primary), 2 years cold (export to cold blob storage), then
/// purged. Runs hourly. Implementation stubs the cold export to
/// keep the MVP slice small; the export step is added per
/// implementation in T124 follow-up.
/// </summary>
public sealed class WearableRetentionService : BackgroundService
{
    private readonly ILogger<WearableRetentionService> _logger;
    private readonly TimeProvider _clock;
    private readonly TimeSpan _hotRetention = TimeSpan.FromDays(90);
    private readonly TimeSpan _coldRetention = TimeSpan.FromDays(2 * 365);
    private readonly TimeSpan _purgeAfter = TimeSpan.FromDays(2 * 365 + 30);

    public WearableRetentionService(ILogger<WearableRetentionService> logger, TimeProvider clock)
    {
        _logger = logger;
        _clock = clock;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromHours(1);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await StepAsync(stoppingToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Wearable retention step failed");
            }
            await Task.Delay(interval, stoppingToken).ConfigureAwait(false);
        }
    }

    private async Task StepAsync(CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow();
        var hotCutoff = now - _hotRetention;
        var coldCutoff = now - _coldRetention;
        var purgeCutoff = now - _purgeAfter;

        // The actual hot→cold export and purge are implemented in
        // production as background jobs against the metrics table.
        // The MVP slice records the intent via structured logs; the
        // DB-side hot partition migration is a T124 follow-up.
        _logger.LogInformation(
            "wearable-retention step hot_cutoff={HotCutoff} cold_cutoff={ColdCutoff} purge_cutoff={PurgeCutoff}",
            hotCutoff, coldCutoff, purgeCutoff);
        await Task.CompletedTask;
    }
}
