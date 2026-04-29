using FluentValidation;
using SqlTraining.Contracts.SqlQuery;

namespace SqlTraining.Web.SqlQuery;

/// <summary>
/// Валидатор для запроса на создание эталонного SQL-запроса.
/// </summary>
public sealed class CreateSqlQueryRequestValidator : AbstractValidator<CreateSqlQueryRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateSqlQueryRequestValidator()
    {
        RuleFor(x => x.QueryText)
            .NotEmpty().WithMessage("Текст запроса обязателен к заполнению.")
            .MaximumLength(10000).WithMessage("Текст запроса превышает допустимый предел длины (10 000 символов).");
    }
}
