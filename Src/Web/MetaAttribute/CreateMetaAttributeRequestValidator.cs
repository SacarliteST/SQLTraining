using FluentValidation;
using SqlTraining.Contracts.MetaAttribute;

namespace SqlTraining.Web.MetaAttribute;

/// <summary>
/// Валидатор для запроса на создание нового мета-атрибута.
/// </summary>
public sealed class CreateMetaAttributeRequestValidator : AbstractValidator<CreateMetaAttributeRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateMetaAttributeRequestValidator()
    {
        RuleFor(x => x.MetaTableId)
            .NotEmpty().WithMessage("Идентификатор мета-таблицы обязателен к заполнению.");

        RuleFor(x => x.AbstractTypeId)
            .NotEmpty().WithMessage("Идентификатор абстрактного типа данных обязателен к заполнению.");

        RuleFor(x => x.AttributeName)
            .NotEmpty().WithMessage("Наименование колонки обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Наименование колонки не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Наименование колонки может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo((short)0).WithMessage("Порядок сортировки не может быть отрицательным.");
    }
}
