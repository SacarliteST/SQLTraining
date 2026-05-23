namespace SqlTraining.Contracts.Attempt;

/// <summary>
/// Модель ответа с информацией о попытке выполнения задания.
/// </summary>
public class AttemptResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор попытки.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор пользователя, совершившего попытку.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Флаг успешности выполнения задания.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Время начала попытки.
    /// </summary>
    public DateTimeOffset StartAttempt { get; set; }

    /// <summary>
    /// Время завершения попытки.
    /// </summary>
    public DateTimeOffset EndAttempt { get; set; }

    /// <summary>
    /// Идентификатор выполняемого задания.
    /// </summary>
    public string TaskId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор отправленного запроса.
    /// </summary>
    public string QueryId { get; set; } = string.Empty;
}
