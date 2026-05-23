namespace SqlTraining.Contracts.MetaTable;

/// <summary>
/// Модель запроса на создание описания новой мета-таблицы.
/// </summary>
public sealed class CreateMetaTableRequest
{
    /// <summary>
    /// Строковый идентификатор целевой базы данных (песочницы).
    /// </summary>
    public string TargetDbId { get; set; } = string.Empty;

    /// <summary>
    /// Системное имя таблицы в базе данных.
    /// </summary>
    public string TableName { get; set; } = string.Empty;

    /// <summary>
    /// Пользовательское описание таблицы.
    /// </summary>
    public string? Description { get; set; }
}
