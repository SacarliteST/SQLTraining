namespace SqlTraining.Contracts.CellValue;

/// <summary>
/// Модель запроса на обновление существующего значения ячейки данных.
/// </summary>
public sealed class UpdateCellValueRequest
{
    /// <summary>
    /// Новое строковое представление значения в ячейке.
    /// </summary>
    public string? TextValue { get; set; }
}
