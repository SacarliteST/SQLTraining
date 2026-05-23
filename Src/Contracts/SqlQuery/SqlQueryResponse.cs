namespace SqlTraining.Contracts.SqlQuery;

/// <summary>
/// Модель ответа с информацией об эталонном SQL-запросе.
/// </summary>
public class SqlQueryResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор запроса.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Текст эталонного запроса.
    /// </summary>
    public string QueryText { get; set; } = string.Empty;

    /// <summary>
    /// Требуется ли строгое совпадение колонок.
    /// </summary>
    public bool StrictColumnOrder { get; set; }

    /// <summary>
    /// Требуется ли строгое совпадение строк.
    /// </summary>
    public bool StrictRowOrder { get; set; }
}
