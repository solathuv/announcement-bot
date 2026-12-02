using AnnouncementBot.Application.Commands.Categories;
using AnnouncementBot.Application.Common.Validation;
using AnnouncementBot.Domain.Constraints;
using FluentValidation;

namespace AnnouncementBot.Application.Validators;

// Уникальность имени не проверяется здесь: для этого нужен запрос в БД, он остаётся в handler
public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Не указан ID категории для обновления.");

        RuleFor(x => x.NewName)
            .NotBlank().WithMessage("Новое название категории не может быть пустым.")
            .MaximumLength(FieldLimits.CategoryNameMaxLength)
            .WithMessage($"Название категории слишком длинное (макс. {FieldLimits.CategoryNameMaxLength} символов).");
    }
}
