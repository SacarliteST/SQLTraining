namespace SqlTraining.Application.Features.Schema.Commands;
using System.Collections.Generic;

public record CreateSchemaCommand(
    string SchemaName,
    string DbmsId,
    IReadOnlyList<CreateTableCommand> Tables,
    IReadOnlyList<CreateRelationshipCommand> Relationships,
    bool IsValidationOnly
);

public record CreateTableCommand(
    string TableName,
    string? Description,
    IReadOnlyList<CreateAttributeCommand> Attributes
);

public record CreateAttributeCommand(
    string TempId,
    string PhysicalTypeId,
    string AttributeName,
    bool IsPrimaryKey,
    bool IsRequired,
    int SortOrder,
    IReadOnlyList<CreateAttributeParameterValueCommand> AttributeParameterValues
);

public record CreateAttributeParameterValueCommand(
    string ParameterDefinitionId,
    string ParameterValue
);

public record CreateRelationshipCommand(
    string RelationshipName,
    string SourceAttributeTempId,
    string TargetAttributeTempId
);
