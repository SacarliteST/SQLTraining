namespace SqlTraining.Contracts.MetaRelationship;

/// <summary>
/// Модель ответа с информацией о связи между мета-атрибутами.
/// </summary>
public class MetaRelationshipResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор связи.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Системное имя связи.
    /// </summary>
    public string RelationshipName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор исходного атрибута.
    /// </summary>
    public string SourceAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор целевого атрибута.
    /// </summary>
    public string TargetAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Правило при удалении.
    /// </summary>
    public string? DeleteRule { get; set; }

    /// <summary>
    /// Правило при обновлении.
    /// </summary>
    public string? UpdateRule { get; set; }
}
