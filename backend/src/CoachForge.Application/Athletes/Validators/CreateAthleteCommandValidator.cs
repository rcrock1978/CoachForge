using FluentValidation;

namespace CoachForge.Application.Athletes.Commands;

public sealed class CreateAthleteCommandValidator : AbstractValidator<CreateAthleteCommand>
{
    public CreateAthleteCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not a valid address.")
            .MaximumLength(254);

        RuleFor(x => x.DisplayName)
            .NotEmpty().MaximumLength(200);

        RuleFor(x => x.TrainingExperience)
            .NotEmpty()
            .Must(v => v?.ToLowerInvariant() is "beginner" or "intermediate" or "advanced")
            .WithMessage("Training experience must be beginner, intermediate, or advanced.");

        RuleFor(x => x.Timezone)
            .NotEmpty();

        RuleFor(x => x.Goals)
            .NotNull();

        RuleForEach(x => x.Goals).ChildRules(goal =>
        {
            goal.RuleFor(x => x.Type).NotEmpty();
            goal.RuleFor(x => x.Target).NotEmpty();
            goal.RuleFor(x => x.Priority).Must(p => p?.ToLowerInvariant() is "low" or "medium" or "high");
        });
    }
}
