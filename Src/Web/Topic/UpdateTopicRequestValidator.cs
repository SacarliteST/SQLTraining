using FluentValidation;
using SqlTraining.Contracts.Topic;

namespace SqlTraining.Web.Topic;

/// <summary>
/// Валидатор для запроса на изменение названия существующей темы.
/// </summary>
public sealed class UpdateTopicRequestValidator : AbstractValidator<UpdateTopicRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateTopicRequestValidator()
    {
        RuleFor(x => x.TopicName)
            .NotEmpty().WithMessage("Название темы обязательно к заполнению.")
            .MaximumLength(150).WithMessage("Название темы не должно превышать 150 символов.");
    }
}
