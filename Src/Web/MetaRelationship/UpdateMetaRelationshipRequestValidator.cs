using FluentValidation;
using SqlTraining.Contracts.MetaRelationship;

namespace SqlTraining.Web.MetaRelationship;

/// <summary>
/// Валидатор для запроса на обновление существующей связи.
/// </summary>
public sealed class UpdateMetaRelationshipRequestValidator : AbstractValidator<UpdateMetaRelationshipRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateMetaRelationshipRequestValidator()
    {
        RuleFor(x => x.RelationshipName)
            .NotEmpty().WithMessage("Системное имя связи обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Имя связи не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Имя связи может содержать только латинские буквы, цифры и символ подчеркивания.");

        RuleFor(x => x.DeleteRule)
            .MaximumLength(50).WithMessage("Правило удаления не должно превышать 50 символов.");

        RuleFor(x => x.UpdateRule)
            .MaximumLength(50).WithMessage("Правило обновления не должно превышать 50 символов.");
    }
}
