namespace SqlTraining.Contracts.SqlQuery;

/// <summary>
/// Модель запроса на создание эталонного SQL-запроса.
/// </summary>
public sealed class CreateSqlQueryRequest
{
    /// <summary>
    /// Полный текст SQL-запроса (эталонное решение).
    /// </summary>
    public string QueryText { get; set; } = string.Empty;

    /// <summary>
    /// Флаг, определяющий, критичен ли порядок столбцов в результате запроса для успешной проверки.
    /// </summary>
    public bool StrictColumnOrder { get; set; }

    /// <summary>
    /// Флаг, определяющий, должен ли порядок строк строго совпадать (важно для задач на ORDER BY).
    /// </summary>
    public bool StrictRowOrder { get; set; }
}
