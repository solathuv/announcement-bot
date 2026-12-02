using AnnouncementBot.Application.Commands.Users;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Имя необязательно, поэтому проверяем его только когда оно передано
public class EnsureExistUserCommandValidator : AbstractValidator<EnsureUserExistsCommand>
{
    public EnsureExistUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("ID пользователя должен быть больше нуля.");

        When(x => x.UserName != null, () =>
        {
            RuleFor(x => x.UserName)
                .NotBlank().WithMessage("Имя пользователя не может быть пустым.")
                .MaximumLength(FieldLimits.UserNameMaxLength)
                .WithMessage($"Имя пользователя слишком длинное (макс. {FieldLimits.UserNameMaxLength} символов).");
        });
    }
}
