namespace SqlTraining.Contracts.Attempt;

/// <summary>
/// Модель запроса на создание записи о попытке выполнения задания.
/// </summary>
public sealed class CreateAttemptRequest
{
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
    /// Строковый идентификатор выполняемого задания.
    /// </summary>
    public string TaskId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор отправленного запроса.
    /// </summary>
    public string QueryId { get; set; } = string.Empty;
}
