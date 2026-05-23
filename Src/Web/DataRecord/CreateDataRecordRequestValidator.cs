using FluentValidation;
using SqlTraining.Contracts.DataRecord;

namespace SqlTraining.Web.DataRecord;

/// <summary>
/// Валидатор для запроса на создание новой строки данных.
/// </summary>
public sealed class CreateDataRecordRequestValidator : AbstractValidator<CreateDataRecordRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public CreateDataRecordRequestValidator()
    {
        RuleFor(x => x.MetaTableId)
            .NotEmpty().WithMessage("Идентификатор мета-таблицы обязателен к заполнению.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).When(x => x.SortOrder.HasValue)
            .WithMessage("Порядок сортировки не может быть отрицательным.");
    }
}
