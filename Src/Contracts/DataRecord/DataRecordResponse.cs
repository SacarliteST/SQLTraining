namespace SqlTraining.Contracts.DataRecord;

/// <summary>
/// Модель ответа с информацией о строке данных (якоре EAV).
/// </summary>
public class DataRecordResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор строки.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор мета-таблицы, к которой привязана строка.
    /// </summary>
    public string MetaTableId { get; set; } = string.Empty;

    /// <summary>
    /// Порядок сортировки строки.
    /// </summary>
    public int? SortOrder { get; set; }
}
