using FluentValidation;
using SqlTraining.Contracts.TargetDb;

namespace SqlTraining.Web.TargetDb;

/// <summary>
/// Валидатор для запроса на регистрацию новой целевой БД.
/// </summary>
public sealed class CreateTargetDbRequestValidator : AbstractValidator<CreateTargetDbRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateTargetDbRequestValidator()
    {
        RuleFor(x => x.DbmsId)
            .NotEmpty().WithMessage("Идентификатор СУБД обязателен к заполнению.");

        RuleFor(x => x.DbName)
            .NotEmpty().WithMessage("Имя базы данных обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Имя базы данных не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_\\-]+$").WithMessage("Имя базы данных может содержать только латинские буквы, цифры, дефис и подчеркивание.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
    }
}
