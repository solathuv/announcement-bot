using AnnouncementBot.Application.Commands.AdminRequests;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// CategoryName проверяется только при одобрении: при отклонении он не используется
public class HandleAdminRequestCommandValidator : AbstractValidator<HandleAdminRequestCommand>
{
    public HandleAdminRequestCommandValidator()
    {
        RuleFor(x => x.RequestId)
            .NotEmpty().WithMessage("Не указан ID обрабатываемой заявки.");

        RuleFor(x => x.SuperAdminId)
            .GreaterThan(0).WithMessage("Некорректный Telegram ID Супер-Админа.");

        When(x => x.IsApproved && x.CategoryName != null, () =>
        {
            RuleFor(x => x.CategoryName)
                .NotBlank().WithMessage("Название категории не может быть пустым.")
                .MaximumLength(FieldLimits.CategoryNameMaxLength)
                .WithMessage($"Название категории слишком длинное (макс. {FieldLimits.CategoryNameMaxLength} символов).");
        });
    }
}
