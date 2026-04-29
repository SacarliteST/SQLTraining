namespace SqlTraining.Domain.Common;

/// <summary>
/// Доменный объект с аудит-полями
/// </summary>
public interface IAuditable<TId>
    where TId : IIdentifier
{
    /// <summary>
    /// Идентификатор пользователя, создавшего сущность
    /// </summary>
    TId CreatedById { get; }

    /// <summary>
    /// Дата-время создания
    /// </summary>
    DateTimeOffset CreatedAt { get; }

    /// <summary>
    /// Идентификатор пользователя, обновившего сущность
    /// </summary>
    TId UpdatedById { get; }

    /// <summary>
    /// Дата-время обновления
    /// </summary>
    DateTimeOffset UpdatedAt { get; }
}
