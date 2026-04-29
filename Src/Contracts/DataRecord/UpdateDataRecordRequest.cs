namespace SqlTraining.Contracts.DataRecord;

/// <summary>
/// Модель запроса на обновление существующей строки данных.
/// </summary>
public sealed class UpdateDataRecordRequest
{
    /// <summary>
    /// Новый порядок сортировки строки.
    /// </summary>
    public int? SortOrder { get; set; }
}
