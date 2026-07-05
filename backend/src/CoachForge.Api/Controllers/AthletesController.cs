using CoachForge.Application.Athletes.Commands;
using CoachForge.Application.Athletes.Queries;
using CoachForge.Application.Common;
using CoachForge.Domain.Athletes;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1/athletes")]
public sealed class AthletesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CreateAthleteCommand> _validator;

    public AthletesController(IMediator mediator, IValidator<CreateAthleteCommand> validator)
    {
        _mediator = mediator;
        _validator = validator;
    }

    /// <summary>Create a new athlete profile (FR-001; US1).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAthleteRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateAthleteCommand(
            request.Email,
            request.DisplayName,
            request.TrainingExperience,
            request.Goals.Select(g => new CreateAthleteGoal(g.Type, g.Target, g.Priority)).ToList(),
            request.AvailableEquipment,
            new CreateAthleteHealthContext(
                request.HealthContext?.Injuries,
                request.HealthContext?.Conditions,
                request.HealthContext?.Notes),
            request.DateOfBirth,
            request.HeightCm,
            request.WeightKg,
            request.Sex,
            request.Timezone);

        try
        {
            var athlete = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);
            return Created($"/api/v1/athletes/{athlete.Id.Value}", AthleteResponse.From(athlete));
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Duplicate email",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict,
            });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new ValidationProblemDetails(
                ex.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())));
        }
    }

    /// <summary>Get an athlete by id.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var athlete = await _mediator.Send(new GetAthleteQuery(id), cancellationToken).ConfigureAwait(false);
        return athlete is null ? NotFound() : Ok(AthleteResponse.From(athlete));
    }

    /// <summary>List athletes for the calling coach (FR-012; CQRS read model).</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetCoachRosterQuery(page, pageSize, search), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            items = result.Items.Select(i => new { id = i.AthleteId, displayName = i.DisplayName, email = i.Email, createdAt = i.CreatedAt }),
            totalCount = result.TotalCount,
            page = result.Page,
            pageSize = result.PageSize,
        });
    }
}

public sealed record CreateAthleteRequest(
    string Email,
    string DisplayName,
    string TrainingExperience,
    IReadOnlyList<CreateAthleteGoalDto> Goals,
    IReadOnlyList<string> AvailableEquipment,
    CreateAthleteHealthContextDto? HealthContext,
    DateOnly? DateOfBirth,
    decimal? HeightCm,
    decimal? WeightKg,
    string? Sex,
    string Timezone);

public sealed record CreateAthleteGoalDto(string Type, string Target, string Priority);

public sealed record CreateAthleteHealthContextDto(
    IReadOnlyList<string>? Injuries,
    IReadOnlyList<string>? Conditions,
    string? Notes);

public sealed record AthleteResponse(
    Guid Id,
    string Email,
    string DisplayName,
    string TrainingExperience,
    IReadOnlyList<GoalResponse> Goals,
    IReadOnlyList<string> AvailableEquipment,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static AthleteResponse From(Athlete a) => new(
        a.Id.Value,
        a.Email,
        a.DisplayName,
        a.TrainingExperience.ToString(),
        a.Goals.Select(g => new GoalResponse(g.Type, g.Target, g.Priority.ToString())).ToList(),
        a.AvailableEquipment.ToList(),
        a.CreatedAt,
        a.UpdatedAt);
}

public sealed record GoalResponse(string Type, string Target, string Priority);
