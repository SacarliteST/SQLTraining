using FluentValidation;
using SqlTraining.Contracts.PhysicalType;

namespace SqlTraining.Web.PhysicalType;

/// <summary>
/// Валидатор для запроса на регистрацию нового физического типа данных.
/// </summary>
public sealed class CreatePhysicalTypeRequestValidator : AbstractValidator<CreatePhysicalTypeRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreatePhysicalTypeRequestValidator()
    {
        RuleFor(x => x.DbmsId)
            .NotEmpty().WithMessage("Идентификатор СУБД обязателен к заполнению.");

        RuleFor(x => x.TypeName)
            .NotEmpty().WithMessage("Наименование типа обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Наименование типа не должно превышать 100 символов.")
            .Matches("^[a-zA-Z0-9_ \\(\\)]+$").WithMessage("Наименование типа содержит недопустимые символы.");
    }
}
