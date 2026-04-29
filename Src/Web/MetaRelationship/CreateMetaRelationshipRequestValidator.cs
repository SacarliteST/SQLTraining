using FluentValidation;
using SqlTraining.Contracts.MetaRelationship;

namespace SqlTraining.Web.MetaRelationship;

/// <summary>
/// Валидатор для запроса на создание новой связи (внешнего ключа).
/// </summary>
public sealed class CreateMetaRelationshipRequestValidator : AbstractValidator<CreateMetaRelationshipRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateMetaRelationshipRequestValidator()
    {
        RuleFor(x => x.RelationshipName)
            .NotEmpty().WithMessage("Системное имя связи обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Имя связи не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Имя связи может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.SourceAttributeId)
            .NotEmpty().WithMessage("Идентификатор исходного атрибута обязателен к заполнению.");

        RuleFor(x => x.TargetAttributeId)
            .NotEmpty().WithMessage("Идентификатор целевого атрибута обязателен к заполнению.");

        RuleFor(x => x.DeleteRule)
            .MaximumLength(50).WithMessage("Правило удаления не должно превышать 50 символов.");

        RuleFor(x => x.UpdateRule)
            .MaximumLength(50).WithMessage("Правило обновления не должно превышать 50 символов.");
    }
}
