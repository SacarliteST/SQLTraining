namespace SqlTraining.Domain.Common;

/// <summary>
/// Базовый контракт сущности.
/// </summary>
public interface IEntity<out TEntityId> where TEntityId : IIdentifier
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    TEntityId Id { get; }
}
