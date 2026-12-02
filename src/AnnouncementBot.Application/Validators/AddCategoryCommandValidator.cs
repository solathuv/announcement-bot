using AnnouncementBot.Application.Commands.Categories;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Проверки формата вынесены из handler: ValidationBehavior выполнит их до обращения к БД
public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand>
{
    public AddCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotBlank().WithMessage("Название категории не может быть пустым.")
            .MaximumLength(FieldLimits.CategoryNameMaxLength)
            .WithMessage($"Название категории слишком длинное (макс. {FieldLimits.CategoryNameMaxLength} символов).");

        RuleFor(x => x.CreatedById)
            .GreaterThan(0).WithMessage("Некорректный Telegram ID создателя.");
    }
}
