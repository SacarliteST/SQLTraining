using FluentValidation;
using SqlTraining.Contracts.ParameterDefinition;

namespace SqlTraining.Web.ParameterDefinition;

/// <summary>
/// Валидатор для запроса на создание нового определения параметра.
/// </summary>
public sealed class CreateParameterDefinitionRequestValidator : AbstractValidator<CreateParameterDefinitionRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateParameterDefinitionRequestValidator()
    {
        RuleFor(x => x.PhysicalTypeId)
            .NotEmpty().WithMessage("Идентификатор физического типа данных обязателен к заполнению.");

        RuleFor(x => x.ParameterKey)
            .NotEmpty().WithMessage("Уникальный системный ключ параметра обязателен к заполнению.")
            .MaximumLength(100).WithMessage("Ключ параметра не должен превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Ключ может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Отображаемое имя обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Отображаемое имя не должно превышать 100 символов.");

        RuleFor(x => x.InputType)
            .NotEmpty().WithMessage("Тип ввода обязателен к заполнению.")
            .MaximumLength(50).WithMessage("Тип ввода не должен превышать 50 символов.");

        RuleFor(x => x.DefaultValue)
            .MaximumLength(2000).WithMessage("Длина значения по умолчанию превышает допустимый предел.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo((short)0).WithMessage("Порядок сортировки не может быть отрицательным.");

        RuleFor(x => x.SqlFragment)
            .NotEmpty().WithMessage("SQL-фрагмент обязателен к заполнению.")
            .MaximumLength(1000).WithMessage("Длина SQL-фрагмента не должна превышать 1000 символов.");

        RuleFor(x => x.ValuePrefix)
            .MaximumLength(50).WithMessage("Префикс не должен превышать 50 символов.");

        RuleFor(x => x.ValueSuffix)
            .MaximumLength(50).WithMessage("Суффикс не должен превышать 50 символов.");

        RuleFor(x => x.Separator)
            .MaximumLength(10).WithMessage("Разделитель не должен превышать 10 символов.");
    }
}
