using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CoachForge.Infrastructure.Ai;

/// <summary>
/// AI call tracing helper (T016; Constitution Principle V). The
/// <c>ai.call</c> activity source emits token count, cost, latency,
/// and outcome. Mirrors the helper in
/// <c>CoachForge.Api.Telemetry.OpenTelemetryRegistration</c> so
/// that Infrastructure code (which cannot reference Api per
/// Constitution Principle II) can still emit the same shape.
/// </summary>
public static class AiCallTracing
{
    public const string ActivitySourceName = "CoachForge.AiCall";

    public static Activity? Start(string provider, string operation) =>
        new ActivitySource(ActivitySourceName).StartActivity($"{provider}.{operation}", ActivityKind.Client);

    public static void RecordOutcome(Activity? activity, string outcome, int? tokens = null, decimal? costUsd = null)
    {
        if (activity is null) return;
        activity.SetTag("ai.outcome", outcome);
        if (tokens is int t) activity.SetTag("ai.tokens", t);
        if (costUsd is decimal c) activity.SetTag("ai.cost_usd", c);
        activity.SetStatus(outcome == "success" ? ActivityStatusCode.Ok : ActivityStatusCode.Error, outcome);
    }
}
