using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Описание связи (Foreign Key) между двумя атрибутами мета-таблиц.
/// </summary>
public sealed class MetaRelationship : AuditableEntity<MetaRelationshipId, IdentityUserId>
{
    /// <summary>
    /// Системное имя связи (имя внешнего ключа).
    /// </summary>
    public string RelationshipName { get; private set; }

    /// <summary>
    /// Идентификатор исходного атрибута (где будет храниться внешний ключ).
    /// </summary>
    public MetaAttributeId SourceAttributeId { get; private set; }

    /// <summary>
    /// Идентификатор целевого атрибута (на который ссылается ключ).
    /// </summary>
    public MetaAttributeId TargetAttributeId { get; private set; }

    /// <summary>
    /// Правило поведения при удалении целевой записи (например, CASCADE, SET NULL).
    /// </summary>
    public string? DeleteRule { get; private set; }

    /// <summary>
    /// Правило поведения при обновлении целевой записи (например, CASCADE, RESTRICT).
    /// </summary>
    public string? UpdateRule { get; private set; }

    /// <summary>
    /// Навигационное свойство исходного атрибута.
    /// </summary>
    public MetaAttribute SourceAttribute { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство целевого атрибута.
    /// </summary>
    public MetaAttribute TargetAttribute { get; private set; } = default!;

    private MetaRelationship(
        MetaRelationshipId id,
        string relationshipName,
        MetaAttributeId sourceAttributeId,
        MetaAttributeId targetAttributeId,
        string? deleteRule,
        string? updateRule) : base(id)
    {
        RelationshipName = relationshipName;
        SourceAttributeId = sourceAttributeId;
        TargetAttributeId = targetAttributeId;
        DeleteRule = deleteRule;
        UpdateRule = updateRule;
    }

    /// <summary>
    /// Создает описание новой связи.
    /// </summary>
    public static MetaRelationship Create(
        MetaRelationshipId? id,
        string relationshipName,
        MetaAttributeId sourceAttributeId,
        MetaAttributeId targetAttributeId,
        string? deleteRule,
        string? updateRule,
        IdentityUserId creatorId)
    {
        var relationship = new MetaRelationship(
            id ?? MetaRelationshipId.New(),
            relationshipName,
            sourceAttributeId,
            targetAttributeId,
            deleteRule,
            updateRule);

        relationship.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return relationship;
    }

    /// <summary>
    /// Обновляет параметры связи.
    /// </summary>
    public void Update(
        string relationshipName,
        string? deleteRule,
        string? updateRule,
        IdentityUserId updaterId)
    {
        RelationshipName = relationshipName;
        DeleteRule = deleteRule;
        UpdateRule = updateRule;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
