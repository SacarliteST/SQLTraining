namespace SqlTraining.Application.Features.Queries.Commands;

/// <summary> Команда на создание новой записи о попытке. </summary>
/// <param name="IsSuccess">Успешна ли попытка.</param>
/// <param name="StartAttempt">Время старта.</param>
/// <param name="EndAttempt">Время окончания.</param>
/// <param name="TaskId">Связанное задание.</param>
/// <param name="QueryId">Связанный запрос.</param>
public sealed record CreateAttemptCommand(
    bool IsSuccess,
    DateTimeOffset StartAttempt,
    DateTimeOffset EndAttempt,
    string TaskId,
    string QueryId);
