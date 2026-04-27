namespace SqlPenitrator.Domain;

/// <summary>
/// Мета-таблица
/// </summary>
public sealed class MetaTable
{
    public Guid Id { get; private set; }
    public Guid TargetDbId { get; private set; }
    public string TableName { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    // Navigation properties
    public TargetDb TargetDb { get; private set; } = null!;

    private readonly List<MetaAttribute> attributes = [];
    public IReadOnlyCollection<MetaAttribute> Attributes => attributes.AsReadOnly();

    private readonly List<DataRecord> dataRecords = [];
    public IReadOnlyCollection<DataRecord> DataRecords => dataRecords.AsReadOnly();

    private MetaTable(Guid? id, Guid targetDbId, string tableName, string? description)
    {
        Id = id ?? Guid.NewGuid();
        TargetDbId = targetDbId;
        TableName = tableName;
        Description = description;
    }

    public static MetaTable Create(Guid? id, Guid targetDbId, string tableName, string? description)
    {
        return new(id, targetDbId, tableName, description);
    }

    public void Update(string tableName, string? description)
    {
        TableName = tableName;
        Description = description;
    }
}
