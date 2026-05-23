namespace SqlTraining.Contracts.Attempt;

/// <summary>
/// Модель запроса на обновление данных существующей попытки.
/// </summary>
public sealed class UpdateAttemptRequest
{
    /// <summary>
    /// Обновленный флаг успешности выполнения задания.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Обновленное время завершения попытки.
    /// </summary>
    public DateTimeOffset EndAttempt { get; set; }
}
