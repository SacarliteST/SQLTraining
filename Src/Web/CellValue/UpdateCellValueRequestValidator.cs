using FluentValidation;
using SqlTraining.Contracts.CellValue;

namespace SqlTraining.Web.CellValue;

/// <summary>
/// Валидатор для запроса на обновление значения ячейки.
/// </summary>
public sealed class UpdateCellValueRequestValidator : AbstractValidator<UpdateCellValueRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateCellValueRequestValidator()
    {
        RuleFor(x => x.TextValue)
            .MaximumLength(10000).WithMessage("Длина текстового значения превышает допустимый предел.");
    }
}
