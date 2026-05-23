namespace SqlTraining.Contracts.SqlTask;

/// <summary>
/// Модель ответа с информацией о задании SQL-тренажера.
/// </summary>
public class SqlTaskResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор задания.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор целевой базы данных.
    /// </summary>
    public string TargetDbId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор темы.
    /// </summary>
    public string TopicId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор эталонного запроса.
    /// </summary>
    public string SqlQueryId { get; set; } = string.Empty;

    /// <summary>
    /// Название задания.
    /// </summary>
    public string TaskName { get; set; } = string.Empty;

    /// <summary>
    /// Текст (условие) задания.
    /// </summary>
    public string TaskText { get; set; } = string.Empty;

    /// <summary>
    /// Уровень сложности.
    /// </summary>
    public short DifficultyLevel { get; set; }
}
