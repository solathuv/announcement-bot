using AnnouncementBot.Application.Commands.Announcements;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Длина проверяется здесь, чтобы не отправлять в Telegram заведомо отклоняемый текст
public class CreateAnnouncementCommandValidator : AbstractValidator<CreateAnnouncementCommand>
{
    public CreateAnnouncementCommandValidator()
    {
        RuleFor(x => x.Text)
            .NotBlank().WithMessage("Текст объявления не может быть пустым.")
            .MaximumLength(FieldLimits.AnnouncementTextMaxLength)
            .WithMessage($"Текст объявления слишком длинный для Telegram (макс. {FieldLimits.AnnouncementTextMaxLength} символов).");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Необходимо указать ID категории.");

        RuleFor(x => x.CreatedById)
            .GreaterThan(0).WithMessage("Некорректный Telegram ID создателя.");
    }
}
