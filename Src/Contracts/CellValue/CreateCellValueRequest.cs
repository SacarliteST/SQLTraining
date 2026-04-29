namespace SqlTraining.Contracts.CellValue;

/// <summary>
/// Модель запроса на создание нового значения ячейки данных (EAV).
/// </summary>
public sealed class CreateCellValueRequest
{
    /// <summary>
    /// Строковый идентификатор строки данных (якоря).
    /// </summary>
    public string DataRecordId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор мета-атрибута (колонки).
    /// </summary>
    public string MetaAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Строковое представление значения в ячейке.
    /// </summary>
    public string? TextValue { get; set; }
}
