using FluentValidation;
using SqlTraining.Contracts.Attempt;

namespace SqlTraining.Web.Attempt;

/// <summary>
/// Валидатор для запроса на создание новой попытки.
/// </summary>
public sealed class CreateAttemptRequestValidator : AbstractValidator<CreateAttemptRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateAttemptRequestValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty().WithMessage("Идентификатор задания (TaskId) является обязательным.")
            .MaximumLength(100).WithMessage("Превышена максимальная длина идентификатора.");

        RuleFor(x => x.QueryId)
            .NotEmpty().WithMessage("Идентификатор запроса (QueryId) является обязательным.")
            .MaximumLength(100).WithMessage("Превышена максимальная длина идентификатора.");

        RuleFor(x => x.StartAttempt)
            .NotEmpty().WithMessage("Время начала попытки обязательно к заполнению.");

        RuleFor(x => x.EndAttempt)
            .NotEmpty().WithMessage("Время завершения попытки обязательно к заполнению.")
            .GreaterThanOrEqualTo(x => x.StartAttempt)
            .WithMessage("Время завершения не может быть раньше времени начала попытки.");
    }
}
