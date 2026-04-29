namespace SqlTraining.Contracts.MetaRelationship;

/// <summary>
/// Модель запроса на обновление существующей связи.
/// </summary>
public sealed class UpdateMetaRelationshipRequest
{
    /// <summary>
    /// Системное имя связи (имя внешнего ключа).
    /// </summary>
    public string RelationshipName { get; set; } = string.Empty;

    /// <summary>
    /// Правило поведения при удалении целевой записи.
    /// </summary>
    public string? DeleteRule { get; set; }

    /// <summary>
    /// Правило поведения при обновлении целевой записи.
    /// </summary>
    public string? UpdateRule { get; set; }
}
