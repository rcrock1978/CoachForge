using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace CoachForge.Infrastructure.Resilience;

/// <summary>
/// Polly v8 resilience pipelines (T020; research R-5). Composed at
/// three levels: (1) per-provider circuit breaker, (2) global
/// timeout enforcing the SC-002/SC-003/SC-004 performance budgets,
/// (3) retry with exponential backoff for transient errors.
/// </summary>
public static class PollyPipelines
{
    public const string WearableProvider = "wearable-provider";
    public const string AiInference = "ai-inference";

    public static ResiliencePipeline<T> ForProvider<T>(
        string providerName,
        ILogger logger,
        int retryCount = 3,
        TimeSpan? timeout = null) =>
        new ResiliencePipelineBuilder<T>()
            .AddTimeout(new TimeoutStrategyOptions
            {
                Timeout = timeout ?? TimeSpan.FromSeconds(30),
            })
            .AddRetry(new RetryStrategyOptions<T>
            {
                MaxRetryAttempts = retryCount,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                Delay = TimeSpan.FromMilliseconds(200),
            })
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions<T>
            {
                FailureRatio = 0.5,
                MinimumThroughput = 5,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(15),
                OnOpened = args =>
                {
                    logger.LogWarning("Circuit OPEN for {Provider}", providerName);
                    return ValueTask.CompletedTask;
                },
                OnClosed = args =>
                {
                    logger.LogInformation("Circuit CLOSED for {Provider}", providerName);
                    return ValueTask.CompletedTask;
                },
                OnHalfOpened = args =>
                {
                    logger.LogInformation("Circuit HALF-OPEN for {Provider}", providerName);
                    return ValueTask.CompletedTask;
                },
            })
            .Build();
}
