using FluentValidation;
using SqlTraining.Contracts.Topic;

namespace SqlTraining.Web.Topic;

/// <summary>
/// Валидатор для запроса на создание новой темы.
/// </summary>
public sealed class CreateTopicRequestValidator : AbstractValidator<CreateTopicRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateTopicRequestValidator()
    {
        RuleFor(x => x.TopicName)
            .NotEmpty().WithMessage("Название темы обязательно к заполнению.")
            .MaximumLength(150).WithMessage("Название темы не должно превышать 150 символов.");

        RuleFor(x => x.ParentTopicId)
            .MaximumLength(100).WithMessage("Идентификатор родительской темы превышает допустимую длину.")
            .When(x => !string.IsNullOrEmpty(x.ParentTopicId));
    }
}
