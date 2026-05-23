namespace SqlTraining.Domain.Common;

/// <summary>
/// Базовая реализация сущности.
/// </summary>
public abstract class Entity<TId>(TId id) : IEntity<TId>
    where TId : IIdentifier
{
    /// <summary>
    /// Идентификатор сущности
    /// </summary>
    public TId Id { get; private set; } = id;
}
