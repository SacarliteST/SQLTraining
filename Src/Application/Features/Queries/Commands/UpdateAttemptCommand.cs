namespace SqlTraining.Application.Features.Queries.Commands;

/// <summary> Команда на обновление статуса попытки. </summary>
/// <param name="Id">Идентификатор попытки.</param>
/// <param name="IsSuccess">Новый статус успешности.</param>
/// <param name="EndAttempt">Точное время завершения.</param>
public sealed record UpdateAttemptCommand(
    string Id,
    bool IsSuccess,
    DateTimeOffset EndAttempt);
