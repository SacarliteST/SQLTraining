namespace SqlTraining.Application.Features.Queries.DTOs;

/// <summary>
/// Объект передачи данных для попытки выполнения задания.
/// </summary>
/// <param name="Id">Идентификатор попытки.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="IsSuccess">Статус успешности.</param>
/// <param name="StartAttempt">Время начала.</param>
/// <param name="EndAttempt">Время завершения.</param>
/// <param name="TaskId">Идентификатор задания.</param>
/// <param name="QueryId">Идентификатор запроса.</param>
public sealed record AttemptDto(
    string Id,
    string UserId,
    bool IsSuccess,
    DateTimeOffset StartAttempt,
    DateTimeOffset EndAttempt,
    string TaskId,
    string QueryId);
