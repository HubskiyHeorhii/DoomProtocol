using DoomProtocol.Application.Challenges.Commands.CreateChallenge;
using FluentValidation;

namespace DoomProtocol.Application.Challenges.Validation;

public class CreateChallengeCommandValidator
    : AbstractValidator<CreateChallengeCommand>
{
    public CreateChallengeCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Назва змагання обов'язкова.")
            .MaximumLength(100)
            .WithMessage("Назва змагання не може перевищувати 100 символів.");

        RuleFor(x => x.RegistrationOpensAt)
            .LessThan(x => x.StartsAt)
            .WithMessage("Реєстрація повинна відкриватися раніше початку змагання.");

        RuleFor(x => x.StartsAt)
            .LessThan(x => x.EndsAt)
            .WithMessage("Дата початку повинна бути раніше дати завершення.");
    }
}