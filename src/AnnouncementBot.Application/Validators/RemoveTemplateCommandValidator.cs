using AnnouncementBot.Application.Commands.Templates;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Проверяем идентификатор до обращения к БД: пустой Guid гарантированно не найдётся
public class RemoveTemplateCommandValidator : AbstractValidator<RemoveTemplateCommand>
{
    public RemoveTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId)
            .NotEmpty().WithMessage("Не указан ID шаблона для удаления.");
    }
}
