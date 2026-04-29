using FluentValidation;
using SqlTraining.Contracts.AbstractType;

namespace SqlTraining.Web.AbstractType;

/// <summary>
/// Валидатор для запроса на создание или обновление абстрактного типа данных.
/// </summary>
public sealed class CreateOrUpdateAbstractTypeRequestValidator : AbstractValidator<CreateOrUpdateAbstractTypeRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateOrUpdateAbstractTypeRequestValidator()
    {
        RuleFor(x => x.TypeName)
            .NotEmpty().WithMessage("Наименование абстрактного типа не может быть пустым.")
            .MaximumLength(100).WithMessage("Наименование не должно превышать 100 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
    }
}
