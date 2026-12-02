using AnnouncementBot.Application.Commands.Templates;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Текст шаблона ограничен лимитом Telegram: проверяем на входе, а не при отправке
public class AddTemplateCommandValidator : AbstractValidator<AddTemplateCommand>
{
    public AddTemplateCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotBlank().WithMessage("Название шаблона не может быть пустым.")
            .MaximumLength(FieldLimits.TemplateNameMaxLength)
            .WithMessage($"Название шаблона слишком длинное (макс. {FieldLimits.TemplateNameMaxLength} символов).");

        RuleFor(x => x.Text)
            .NotBlank().WithMessage("Текст шаблона не может быть пустым.")
            .MaximumLength(FieldLimits.TemplateTextMaxLength)
            .WithMessage($"Текст шаблона превышает лимит Telegram (макс. {FieldLimits.TemplateTextMaxLength} символов).");

        RuleFor(x => x.CreatedById)
            .GreaterThan(0).WithMessage("Некорректный Telegram ID создателя.");
    }
}
