namespace SqlPenitrator.Domain;

public sealed class MetaRelationship
{
    public Guid Id { get; private set; }
    public string RelationshipName { get; private set; } = string.Empty;
    public Guid SourceAttributeId { get; private set; }
    public Guid TargetAttributeId { get; private set; }
    public string? DeleteRule { get; private set; }
    public string? UpdateRule { get; private set; }

    public MetaAttribute SourceAttribute { get; private set; } = null!;
    public MetaAttribute TargetAttribute { get; private set; } = null!;

    private MetaRelationship(Guid? id, string relationshipName, Guid sourceAttributeId, Guid targetAttributeId, string? deleteRule, string? updateRule)
    {
        Id = id ?? Guid.NewGuid();
        RelationshipName = relationshipName;
        SourceAttributeId = sourceAttributeId;
        TargetAttributeId = targetAttributeId;
        DeleteRule = deleteRule;
        UpdateRule = updateRule;
    }

    public static MetaRelationship Create(Guid? id, string relationshipName, Guid sourceAttributeId, Guid targetAttributeId, string? deleteRule, string? updateRule)
        => new(id, relationshipName, sourceAttributeId, targetAttributeId, deleteRule, updateRule);

    public void Update(string relationshipName, string? deleteRule, string? updateRule)
    {
        RelationshipName = relationshipName;
        DeleteRule = deleteRule;
        UpdateRule = updateRule;
    }
}
