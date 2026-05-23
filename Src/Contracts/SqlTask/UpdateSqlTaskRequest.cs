namespace SqlTraining.Contracts.SqlTask;

/// <summary>
/// Модель запроса на обновление существующих данных задания.
/// </summary>
public sealed class UpdateSqlTaskRequest
{
    /// <summary>
    /// Новое название задания.
    /// </summary>
    public string TaskName { get; set; } = string.Empty;

    /// <summary>
    /// Новый текст (условие) задания.
    /// </summary>
    public string TaskText { get; set; } = string.Empty;

    /// <summary>
    /// Новый уровень сложности.
    /// </summary>
    public short DifficultyLevel { get; set; }
}
