namespace SqlTraining.Application.Features.Schema.Commands;

public record CreateSchemaCommand(
    string SchemaName,
    Guid DbmsId,
    List<TableDefinition> Tables,
    List<RelationshipDefinition> Relationships
);

public record TableDefinition(
    string TableName,
    string? Description,
    List<AttributeDefinition> Attributes
);

public record AttributeDefinition(
    string TempId,
    Guid AbstractTypeId,
    string AttributeName,
    bool IsPrimaryKey,
    bool IsRequired,
    short SortOrder,
    Dictionary<string, string> Parameters
);

public record RelationshipDefinition(
    string RelationshipName,
    Guid SourceAttributeId,
    Guid TargetAttributeId
);
