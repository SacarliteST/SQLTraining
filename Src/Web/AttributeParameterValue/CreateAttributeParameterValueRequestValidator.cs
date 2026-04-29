using FluentValidation;
using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Web.AttributeParameterValue;

/// <summary>
/// Валидатор для запроса на создание нового значения параметра атрибута.
/// </summary>
public sealed class CreateAttributeParameterValueRequestValidator : AbstractValidator<CreateAttributeParameterValueRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateAttributeParameterValueRequestValidator()
    {
        RuleFor(x => x.MetaAttributeId)
            .NotEmpty().WithMessage("Идентификатор мета-атрибута не может быть пустым.");

        RuleFor(x => x.ParameterDefinitionId)
            .NotEmpty().WithMessage("Идентификатор определения параметра не может быть пустым.");

        RuleFor(x => x.ParameterValue)
            .NotNull().WithMessage("Значение параметра должно быть передано (может быть пустой строкой, но не null).")
            .MaximumLength(4000).WithMessage("Длина значения параметра превышает допустимый предел.");
    }
}
