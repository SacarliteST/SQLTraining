namespace SqlTraining.Contracts.MetaTable;

/// <summary>
/// Модель ответа с информацией о мета-таблице.
/// </summary>
public class MetaTableResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор мета-таблицы.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор целевой базы данных (песочницы).
    /// </summary>
    public string TargetDbId { get; set; } = string.Empty;

    /// <summary>
    /// Системное имя таблицы.
    /// </summary>
    public string TableName { get; set; } = string.Empty;

    /// <summary>
    /// Описание таблицы.
    /// </summary>
    public string? Description { get; set; }
}
