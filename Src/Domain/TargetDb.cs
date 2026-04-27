namespace SqlPenitrator.Domain;

/// <summary>
/// Целевая песочница (БД)
/// </summary>
public sealed class TargetDb
{
    public Guid Id { get; private set; }
    public Guid DbmsId { get; private set; }
    public string DbName { get; private set; } = String.Empty;
    public string? Description { get; private set; }
    public bool IsReadOnly { get; private set; }

    // Navigation properties
    public DbmsDictionary Dbms { get; private set; } = null!;

    private readonly List<MetaTable> metaTables = [];
    public IReadOnlyCollection<MetaTable> MetaTables => metaTables.AsReadOnly();

    private TargetDb(Guid? id, Guid dbmsId, string dbName, string? description, bool isReadOnly)
    {
        Id = id ?? Guid.NewGuid();
        DbmsId = dbmsId;
        DbName = dbName;
        Description = description;
        IsReadOnly = isReadOnly;
    }

    public static TargetDb Create(Guid? id, Guid dbmsId, string dbName, string? description, bool isReadOnly)
    {
        return new(id, dbmsId, dbName, description, isReadOnly);
    }

    public void Update(string dbName, string? description, bool isReadOnly)
    {
        DbName = dbName;
        Description = description;
        IsReadOnly = isReadOnly;
    }
}
