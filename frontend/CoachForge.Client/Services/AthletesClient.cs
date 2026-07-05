using System.Net.Http.Json;

namespace CoachForge.Client.Services;

/// <summary>
/// Typed client for the athletes API (T040). Uses the base HTTP
/// client registered in <c>Program.cs</c> and reads the bearer token
/// from the OIDC handler.
/// </summary>
public sealed class AthletesClient
{
    private readonly HttpClient _http;

    public AthletesClient(HttpClient http) => _http = http;

    public async Task<AthletePage> ListAsync(string? search = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var url = $"/api/v1/athletes?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"&search={Uri.EscapeDataString(search)}";
        }

        var pageResult = await _http.GetFromJsonAsync<AthletePage>(url, cancellationToken).ConfigureAwait(false)
            ?? new AthletePage(Array.Empty<AthleteSummaryDto>(), 0, 1, pageSize);
        return pageResult;
    }

    public async Task<AthleteSummaryDto> CreateAsync(NewAthleteRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("/api/v1/athletes", request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AthleteSummaryDto>(cancellationToken).ConfigureAwait(false))!;
    }
}

public sealed record AthletePage(IReadOnlyList<AthleteSummaryDto> Items, int TotalCount, int Page, int PageSize);

public sealed record AthleteSummaryDto(Guid Id, string DisplayName, string Email, DateTimeOffset CreatedAt);

public sealed record NewAthleteRequest(
    string Email,
    string DisplayName,
    string TrainingExperience,
    IReadOnlyList<NewAthleteGoalDto> Goals,
    IReadOnlyList<string> AvailableEquipment,
    NewAthleteHealthContextDto? HealthContext,
    string Timezone);

public sealed record NewAthleteGoalDto(string Type, string Target, string Priority);

public sealed record NewAthleteHealthContextDto(
    IReadOnlyList<string>? Injuries,
    IReadOnlyList<string>? Conditions,
    string? Notes);
