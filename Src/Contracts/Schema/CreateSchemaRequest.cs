using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Contracts.Schema;

public sealed class CreateSchemaRequest
{
    public string? SchemaName { get; set; }
    public string? DbmsId { get; set; }

    public List<CreateTableRequest> Tables { get; set; } = new();
    public List<CreateRelationshipRequest> Relationships { get; set; } = new();
}

public class CreateTableRequest
{
    public string? TableName { get; set; }
    public string? Description { get; set; }


    public List<CreateAttributeRequest> Attributes { get; set; } = new();
}

public class CreateAttributeRequest
{
    public string? TempId { get; set; }
    public string? AbstractTypeId { get; set; }
    public string? AttributeName { get; set; }
    public string? IsPrimaryKey { get; set; }
    public string? IsRequired { get; set; }
    public string? SortOrder { get; set; }

    public List<CreateAttributeParameterValueRequest> AttributeParameterValueRequests { get; set; } = new();
}

public record CreateRelationshipRequest(
    string? RelationshipName,
    string? SourceAttributeId,
    string? TargetAttributeId
);
