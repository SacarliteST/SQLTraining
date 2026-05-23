using FluentValidation;
using SqlTraining.Contracts.CellValue;

namespace SqlTraining.Web.CellValue;

/// <summary>
/// Валидатор для запроса на создание нового значения ячейки.
/// </summary>
public sealed class CreateCellValueRequestValidator : AbstractValidator<CreateCellValueRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateCellValueRequestValidator()
    {
        RuleFor(x => x.DataRecordId)
            .NotEmpty().WithMessage("Идентификатор строки данных (якоря) обязателен к заполнению.");

        RuleFor(x => x.MetaAttributeId)
            .NotEmpty().WithMessage("Идентификатор мета-атрибута обязателен к заполнению.");

        RuleFor(x => x.TextValue)
            .MaximumLength(10000).WithMessage("Длина текстового значения превышает допустимый предел.");
    }
}
