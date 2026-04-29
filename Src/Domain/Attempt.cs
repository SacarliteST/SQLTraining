using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Сущность попытки выполнения SQL-задания пользователем.
/// </summary>
public sealed class Attempt : AuditableEntity<AttemptId, IdentityUserId>
{
    /// <summary> Идентификатор пользователя, совершившего попытку. </summary>
    public IdentityUserId UserId { get; private set; }

    /// <summary> Флаг успешности выполнения задания. </summary>
    public bool IsSuccess { get; private set; }

    /// <summary> Время начала попытки. </summary>
    public DateTimeOffset StartAttempt { get; private set; }

    /// <summary> Время завершения попытки. </summary>
    public DateTimeOffset EndAttempt { get; private set; }

    /// <summary> Идентификатор выполняемого задания. </summary>
    public SqlTaskId TaskId { get; private set; }

    /// <summary> Идентификатор отправленного запроса. </summary>
    public SqlQueryId QueryId { get; private set; }

    private Attempt(
        AttemptId id,
        IdentityUserId userId,
        bool isSuccess,
        DateTimeOffset startAttempt,
        DateTimeOffset endAttempt,
        SqlTaskId taskId,
        SqlQueryId queryId) : base(id)
    {
        UserId = userId;
        IsSuccess = isSuccess;
        StartAttempt = startAttempt;
        EndAttempt = endAttempt;
        TaskId = taskId;
        QueryId = queryId;
    }

    /// <summary> Создает новую запись о попытке выполнения. </summary>
    public static Attempt Create(
        AttemptId? id,
        IdentityUserId userId,
        bool isSuccess,
        DateTimeOffset startAttempt,
        DateTimeOffset endAttempt,
        SqlTaskId taskId,
        SqlQueryId queryId)
    {
        var attempt = new Attempt(
            id ?? AttemptId.New(),
            userId,
            isSuccess,
            startAttempt,
            endAttempt,
            taskId,
            queryId);

        attempt.SetCreated(userId, DateTimeOffset.UtcNow);
        return attempt;
    }

    /// <summary> Обновляет статус и время завершения попытки. </summary>
    public void Update(bool isSuccess, DateTimeOffset endAttempt, IdentityUserId updaterId)
    {
        IsSuccess = isSuccess;
        EndAttempt = endAttempt;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
