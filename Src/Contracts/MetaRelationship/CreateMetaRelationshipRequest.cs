namespace SqlTraining.Contracts.MetaRelationship;

/// <summary>
/// Модель запроса на создание новой связи (внешнего ключа).
/// </summary>
public sealed class CreateMetaRelationshipRequest
{
    /// <summary>
    /// Системное имя связи (имя внешнего ключа).
    /// </summary>
    public string RelationshipName { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор исходного атрибута.
    /// </summary>
    public string SourceAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор целевого атрибута.
    /// </summary>
    public string TargetAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Правило поведения при удалении целевой записи (CASCADE, SET NULL и т.д.).
    /// </summary>
    public string? DeleteRule { get; set; }

    /// <summary>
    /// Правило поведения при обновлении целевой записи (CASCADE, RESTRICT и т.д.).
    /// </summary>
    public string? UpdateRule { get; set; }
}
