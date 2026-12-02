using AnnouncementBot.Application.Commands.AdminRequests;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Enums;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Валидатор проверяет только форму запроса, существование пользователей остаётся на handler
public class CreateAdminRequestCommandValidator : AbstractValidator<CreateAdminRequestCommand>
{
    public CreateAdminRequestCommandValidator()
    {
        RuleFor(x => x.RequesterId)
            .GreaterThan(0).WithMessage("Некорректный Telegram ID заявителя.");

        RuleFor(x => x.RequestType)
            .IsInEnum().WithMessage("Указан несуществующий тип заявки.");

        RuleFor(x => x.Reason)
            .NotBlank().WithMessage("Необходимо указать причину подачи заявки.")
            .MaximumLength(FieldLimits.AdminRequestDetailsMaxLength)
            .WithMessage($"Описание причины слишком длинное (макс. {FieldLimits.AdminRequestDetailsMaxLength} символов).");

        // Если это переназначение, то TargetId (кому отдаем права) обязателен
        When(x => x.RequestType == AdminRequestType.Reassignment, () =>
        {
            RuleFor(x => x.TargetId)
                .NotNull().WithMessage("Для переназначения прав необходимо указать целевого пользователя.")
                .GreaterThan(0).WithMessage("Некорректный Telegram ID целевого пользователя.");
        });
    }
}
