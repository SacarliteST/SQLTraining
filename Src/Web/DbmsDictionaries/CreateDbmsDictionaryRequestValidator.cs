using FluentValidation;
using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Web.DbmsDictionaries;

/// <summary>
/// Валидатор для запроса на создание новой записи СУБД.
/// </summary>
public sealed class CreateDbmsDictionaryRequestValidator : AbstractValidator<CreateDbmsDictionaryRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateDbmsDictionaryRequestValidator()
    {
        RuleFor(x => x.DbmsName)
            .NotEmpty().WithMessage("Человекочитаемое наименование СУБД обязательно к заполнению.")
            .MaximumLength(100).WithMessage("Наименование СУБД не должно превышать 100 символов.");

        RuleFor(x => x.DbmsSystemName)
            .NotEmpty().WithMessage("Системное наименование СУБД обязательно к заполнению.")
            .MaximumLength(50).WithMessage("Системное наименование не должно превышать 50 символов.")
            .Matches("^[a-z0-9_-]+$").WithMessage("Системное наименование может содержать только строчные латинские буквы, цифры, дефис и подчеркивание.");
    }
}
