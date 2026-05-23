namespace SqlTraining.Contracts.DataRecord;

/// <summary>
/// Модель запроса на создание новой строки данных (якоря EAV).
/// </summary>
public sealed class CreateDataRecordRequest
{
    /// <summary>
    /// Строковый идентификатор мета-таблицы.
    /// </summary>
    public string MetaTableId { get; set; } = string.Empty;

    /// <summary>
    /// Начальный порядок сортировки строки (опционально).
    /// </summary>
    public int? SortOrder { get; set; }
}
