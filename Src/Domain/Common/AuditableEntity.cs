namespace SqlTraining.Domain.Common;

/// <summary>
/// Базовая реализация сущности с поддержкой аудита (отслеживания авторов и времени создания/изменения).
/// </summary>
/// <typeparam name="TEntityId">Тип строго типизированного идентификатора сущности.</typeparam>
/// <typeparam name="TUser">Тип сущности пользователя, осуществляющего действия.</typeparam>
/// <typeparam name="TUserId">Тип идентификатора пользователя.</typeparam>
public abstract class AuditableEntity<TEntityId, TUserId>(TEntityId id) : Entity<TEntityId>(id), IAuditable<TUserId>
    where TUserId : IIdentifier
    where TEntityId : IIdentifier
{
    /// <summary>
    /// Идентификатор пользователя, создавшего запись.
    /// </summary>
    public TUserId CreatedById { get; protected set; } = default!;

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTimeOffset CreatedAt { get; protected set; }

    /// <summary>
    /// Идентификатор пользователя, последним обновившего запись.
    /// </summary>
    public TUserId UpdatedById { get; protected set; } = default!;

    /// <summary>
    /// Дата и время последнего обновления записи.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; protected set; }

    /// <summary>
    /// Устанавливает первичные данные аудита при создании сущности.
    /// Автоматически дублирует данные для обновления.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя-создателя.</param>
    /// <param name="timestamp">Время создания.</param>
    public void SetCreated(TUserId userId, DateTimeOffset timestamp)
    {
        CreatedById = userId;
        CreatedAt = timestamp;
        SetUpdated(userId, timestamp);
    }

    /// <summary>
    /// Устанавливает данные аудита при обновлении сущности.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя, вносящего изменения.</param>
    /// <param name="timestamp">Время обновления.</param>
    public void SetUpdated(TUserId userId, DateTimeOffset timestamp)
    {
        UpdatedById = userId;
        UpdatedAt = timestamp;
    }
}
