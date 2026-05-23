using FluentValidation;
using SqlTraining.Contracts.Attempt;

namespace SqlTraining.Web.Attempt;

/// <summary>
/// Валидатор для запроса на обновление существующей попытки.
/// </summary>
public sealed class UpdateAttemptRequestValidator : AbstractValidator<UpdateAttemptRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateAttemptRequestValidator()
    {
        RuleFor(x => x.EndAttempt)
            .NotEmpty().WithMessage("Время завершения попытки обязательно к заполнению.");
    }
}
