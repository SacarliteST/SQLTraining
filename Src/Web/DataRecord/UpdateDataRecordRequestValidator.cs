using FluentValidation;
using SqlTraining.Contracts.DataRecord;

namespace SqlTraining.Web.DataRecord;

/// <summary>
/// Валидатор для запроса на обновление строки данных.
/// </summary>
public sealed class UpdateDataRecordRequestValidator : AbstractValidator<UpdateDataRecordRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateDataRecordRequestValidator()
    {
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).When(x => x.SortOrder.HasValue)
            .WithMessage("Порядок сортировки не может быть отрицательным.");
    }
}
