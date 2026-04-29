namespace SqlTraining.Contracts.SqlQuery;

/// <summary>
/// Модель запроса на обновление существующего эталонного SQL-запроса.
/// </summary>
public sealed class UpdateSqlQueryRequest
{
    /// <summary>
    /// Новый или исправленный текст SQL-запроса.
    /// </summary>
    public string QueryText { get; set; } = string.Empty;

    /// <summary>
    /// Обновленное требование к строгости порядка столбцов.
    /// </summary>
    public bool StrictColumnOrder { get; set; }

    /// <summary>
    /// Обновленное требование к строгости порядка строк.
    /// </summary>
    public bool StrictRowOrder { get; set; }
}
