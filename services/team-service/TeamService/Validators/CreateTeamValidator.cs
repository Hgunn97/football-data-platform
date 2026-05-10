using FluentValidation;
using TeamService.DTOs;
using TeamService.Models;

namespace TeamService.Validators;

/// <summary>
/// Validator for CreateTeamDto.
/// </summary>
public class CreateTeamValidator : AbstractValidator<CreateTeamDto>
{
    /// <summary>
    /// Initializes validation rules for CreateTeamDto.
    /// </summary>
    public CreateTeamValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Team name is required")
            .MaximumLength(100).WithMessage("Team name must not exceed 100 characters");

        RuleFor(x => x.ShortName)
            .NotEmpty().WithMessage("Short name is required")
            .MaximumLength(5).WithMessage("Short name must not exceed 5 characters");

        RuleFor(x => x.Stadium)
            .NotEmpty().WithMessage("Stadium is required")
            .MaximumLength(100).WithMessage("Stadium name must not exceed 100 characters");

        RuleFor(x => x.FoundedYear)
            .InclusiveBetween(1800, DateTime.UtcNow.Year)
            .WithMessage("Founded year must be between 1800 and the current year");

        RuleFor(x => x.League)
            .IsInEnum().WithMessage("League must be a valid league")
            .NotEqual(League.Unknown).WithMessage("League is required");
    }
}