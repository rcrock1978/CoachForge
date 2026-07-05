using System.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace CoachForge.Api.Telemetry;

/// <summary>
/// OpenTelemetry tracing, metrics, and OTLP export (T016). The
/// <c>ai.call</c> custom activity source emits token count, cost,
/// latency, and outcome for the AI evaluation harness (Constitution
/// Principle V; research R-9).
/// </summary>
public static class OpenTelemetryRegistration
{
    public const string AiCallActivitySource = "CoachForge.AiCall";

    public static IServiceCollection AddCoachForgeTelemetry(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var serviceName = configuration["OpenTelemetry:ServiceName"] ?? "CoachForge.Api";
        var appInsightsConnectionString = configuration["ApplicationInsights:ConnectionString"];

        services.AddOpenTelemetry()
            .ConfigureResource(rb => rb.AddService(serviceName))
            .WithTracing(tb =>
            {
                tb.AddAspNetCoreInstrumentation();
                tb.AddHttpClientInstrumentation();
                tb.AddSource(AiCallActivitySource);
                tb.AddSource("MassTransit");

                if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
                {
                    tb.AddAzureMonitorTraceExporter(opt => opt.ConnectionString = appInsightsConnectionString);
                }
                else
                {
                    tb.AddOtlpExporter();
                }
            })
            .WithMetrics(mb =>
            {
                mb.AddAspNetCoreInstrumentation();
                mb.AddHttpClientInstrumentation();
                mb.AddRuntimeInstrumentation();
                if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
                {
                    mb.AddAzureMonitorMetricExporter(opt => opt.ConnectionString = appInsightsConnectionString);
                }
                else
                {
                    mb.AddOtlpExporter();
                }
            });

        return services;
    }

    /// <summary>
    /// Emit a single <c>ai.call</c> activity with token count, cost,
    /// latency, and outcome tags. Used by the API-side evaluation
    /// harness. The Infrastructure-side equivalent is
    /// <c>CoachForge.Infrastructure.Ai.AiCallTracing</c>.
    /// </summary>
    public static Activity? StartAiCall(string provider, string operation) =>
        new ActivitySource(AiCallActivitySource).StartActivity(
            $"{provider}.{operation}",
            ActivityKind.Client);

    public static void RecordAiCallOutcome(Activity? activity, string outcome, int? tokens = null, decimal? costUsd = null)
    {
        if (activity is null) return;
        activity.SetTag("ai.outcome", outcome);
        if (tokens is int t) activity.SetTag("ai.tokens", t);
        if (costUsd is decimal c) activity.SetTag("ai.cost_usd", c);
        activity.SetStatus(outcome == "success" ? ActivityStatusCode.Ok : ActivityStatusCode.Error, outcome);
    }
}
