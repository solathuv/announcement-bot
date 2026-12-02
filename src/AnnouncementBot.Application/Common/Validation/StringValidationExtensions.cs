using FluentValidation;

namespace AnnouncementBot.Application.Common.Validation;

// Аналог NotBlankAttribute из Todo-Api, но встроенный в существующую систему FluentValidation.
// NotEmpty в FluentValidation уже отсекает строки из пробелов, однако явное правило
// фиксирует это требование в одном месте и даёт единое сообщение об ошибке.
public static class StringValidationExtensions
{
    public static IRuleBuilderOptions<T, string?> NotBlank<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("{PropertyName} не может быть пустым или состоять только из пробелов.");
    }
}
