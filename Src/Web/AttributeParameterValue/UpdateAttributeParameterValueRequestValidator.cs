using FluentValidation;
using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Web.AttributeParameterValue;

/// <summary>
/// Валидатор для запроса на обновление существующего значения параметра атрибута.
/// </summary>
public sealed class UpdateAttributeParameterValueRequestValidator : AbstractValidator<UpdateAttributeParameterValueRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateAttributeParameterValueRequestValidator()
    {
        RuleFor(x => x.ParameterValue)
            .NotNull().WithMessage("Значение параметра должно быть передано (может быть пустой строкой, но не null).")
            .MaximumLength(4000).WithMessage("Длина значения параметра превышает допустимый предел.");
    }
}
