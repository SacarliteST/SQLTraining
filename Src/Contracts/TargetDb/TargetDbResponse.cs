namespace SqlTraining.Contracts.TargetDb;

/// <summary>
/// Модель ответа с информацией о целевой базе данных (песочнице).
/// </summary>
public class TargetDbResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор песочницы.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор типа СУБД.
    /// </summary>
    public string DbmsId { get; set; } = string.Empty;

    /// <summary>
    /// Техническое имя базы данных в кластере.
    /// </summary>
    public string DbName { get; set; } = string.Empty;

    /// <summary>
    /// Краткое описание структуры или предназначения БД.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Флаг режима "только чтение".
    /// </summary>
    public bool IsReadOnly { get; set; }
}
