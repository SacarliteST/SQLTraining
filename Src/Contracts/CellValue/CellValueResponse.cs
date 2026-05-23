namespace SqlTraining.Contracts.CellValue;

/// <summary>
/// Модель ответа с информацией о значении ячейки (EAV).
/// </summary>
public class CellValueResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор значения ячейки.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор строки данных (якоря).
    /// </summary>
    public string DataRecordId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор мета-атрибута (колонки).
    /// </summary>
    public string MetaAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Строковое представление значения в ячейке.
    /// </summary>
    public string? TextValue { get; set; }
}
