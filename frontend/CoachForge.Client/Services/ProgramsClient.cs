using System.Net.Http.Json;

namespace CoachForge.Client.Services;

public sealed class ProgramsClient
{
    private readonly HttpClient _http;

    public ProgramsClient(HttpClient http) => _http = http;

    public async Task<ProgramDto?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _http.GetFromJsonAsync<ProgramDto>($"/api/v1/programs/{id}", cancellationToken).ConfigureAwait(false);

    public async Task<ProgramDto> TransitionAsync(Guid id, string targetState, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync($"/api/v1/programs/{id}/transitions", new { targetState }, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProgramDto>(cancellationToken).ConfigureAwait(false))!;
    }
}

public sealed record ProgramDto(
    Guid Id,
    Guid AthleteId,
    string Title,
    string GoalType,
    int DurationWeeks,
    string State,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? ArchivedAt,
    DateTimeOffset CreatedAt);
