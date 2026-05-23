using FluentValidation;
using SqlTraining.Contracts.SqlTask;

namespace SqlTraining.Web.SqlTask;

/// <summary>
/// Валидатор для запроса на обновление существующего задания.
/// </summary>
public sealed class UpdateSqlTaskRequestValidator : AbstractValidator<UpdateSqlTaskRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateSqlTaskRequestValidator()
    {
        RuleFor(x => x.TaskName)
            .NotEmpty().WithMessage("Название задания обязательно к заполнению.")
            .MaximumLength(200).WithMessage("Название задания не должно превышать 200 символов.");

        RuleFor(x => x.TaskText)
            .NotEmpty().WithMessage("Текст (условие) задания обязателен к заполнению.")
            .MaximumLength(5000).WithMessage("Текст задания превышает допустимый предел длины (5000 символов).");

        RuleFor(x => x.DifficultyLevel)
            .GreaterThan((short)0).WithMessage("Уровень сложности должен быть больше 0.");
    }
}
