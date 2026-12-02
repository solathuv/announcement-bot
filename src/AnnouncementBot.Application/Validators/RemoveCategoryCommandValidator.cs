using AnnouncementBot.Application.Commands.Categories;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Проверяем идентификатор до обращения к БД: пустой Guid гарантированно не найдётся
public class RemoveCategoryCommandValidator : AbstractValidator<RemoveCategoryCommand>
{
    public RemoveCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Не указан ID категории для удаления.");
    }
}
