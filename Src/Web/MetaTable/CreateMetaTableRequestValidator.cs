using FluentValidation;
using SqlTraining.Contracts.MetaTable;

namespace SqlTraining.Web.MetaTable;

/// <summary>
/// Валидатор для запроса на создание новой мета-таблицы.
/// </summary>
public sealed class CreateMetaTableRequestValidator : AbstractValidator<CreateMetaTableRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateMetaTableRequestValidator()
    {
        RuleFor(x => x.TargetDbId)
            .NotEmpty().WithMessage("Идентификатор целевой базы данных обязателен к заполнению.");

        RuleFor(x => x.TableName)
            .NotEmpty().WithMessage("Имя таблицы обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Имя таблицы не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Имя таблицы может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
    }
}
