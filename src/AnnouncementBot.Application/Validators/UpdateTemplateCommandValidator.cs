using AnnouncementBot.Application.Commands.Templates;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Пустые поля означают «не обновлять», поэтому правила применяются только к переданным значениям
public class UpdateTemplateCommandValidator : AbstractValidator<UpdateTemplateCommand>
{
    public UpdateTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty().WithMessage("Не указан ID шаблона для обновления.");

        When(x => x.NewName != null, () =>
        {
            RuleFor(x => x.NewName)
                .NotBlank().WithMessage("Новое имя шаблона не может быть пустым.")
                .MaximumLength(FieldLimits.TemplateNameMaxLength)
                .WithMessage($"Новое имя шаблона слишком длинное (макс. {FieldLimits.TemplateNameMaxLength} символов).");
        });

        When(x => x.NewText != null, () =>
        {
            RuleFor(x => x.NewText)
                .NotBlank().WithMessage("Новый текст шаблона не может быть пустым.")
                .MaximumLength(FieldLimits.TemplateTextMaxLength)
                .WithMessage($"Новый текст шаблона слишком длинный (макс. {FieldLimits.TemplateTextMaxLength} символов).");
        });
    }
}
