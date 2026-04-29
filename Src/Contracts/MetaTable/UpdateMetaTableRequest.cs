namespace SqlTraining.Contracts.MetaTable;

/// <summary>
/// Модель запроса на обновление параметров существующей мета-таблицы.
/// </summary>
public sealed class UpdateMetaTableRequest
{
    /// <summary>
    /// Системное имя таблицы в базе данных.
    /// </summary>
    public string TableName { get; set; } = string.Empty;

    /// <summary>
    /// Пользовательское описание таблицы.
    /// </summary>
    public string? Description { get; set; }
}
