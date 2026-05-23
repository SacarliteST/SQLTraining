using FluentValidation;
using SqlTraining.Contracts.MetaAttribute;

namespace SqlTraining.Web.MetaAttribute;

/// <summary>
/// Валидатор для запроса на обновление существующего мета-атрибута.
/// </summary>
public sealed class UpdateMetaAttributeRequestValidator : AbstractValidator<UpdateMetaAttributeRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateMetaAttributeRequestValidator()
    {
        RuleFor(x => x.AttributeName)
            .NotEmpty().WithMessage("Наименование колонки обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Наименование колонки не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Наименование колонки может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo((short)0).WithMessage("Порядок сортировки не может быть отрицательным.");
    }
}
