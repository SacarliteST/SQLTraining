namespace SqlTraining.Contracts.SqlTask;

/// <summary>
/// Модель запроса на создание нового задания SQL-тренажера.
/// </summary>
public sealed class CreateSqlTaskRequest
{
    /// <summary>
    /// Строковый идентификатор целевой базы данных (песочницы).
    /// </summary>
    public string TargetDbId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор темы (раздела).
    /// </summary>
    public string TopicId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор эталонного запроса.
    /// </summary>
    public string SqlQueryId { get; set; } = string.Empty;

    /// <summary>
    /// Название создаваемого задания.
    /// </summary>
    public string TaskName { get; set; } = string.Empty;

    /// <summary>
    /// Текст (условие) создаваемого задания.
    /// </summary>
    public string TaskText { get; set; } = string.Empty;

    /// <summary>
    /// Уровень сложности (например, от 1 до 10).
    /// </summary>
    public short DifficultyLevel { get; set; }
}
