namespace SqlPenitrator.Domain;

public sealed class PhysicalType
{
    public Guid Id { get; private set; }
    public Guid DbmsId { get; private set; }
    public string TypeName { get; private set; } = string.Empty;

    public DbmsDictionary Dbms { get; private set; } = null!;

    private readonly List<ParameterDefinition> parameterDefinitions = [];
    public IReadOnlyCollection<ParameterDefinition> ParameterDefinitions => parameterDefinitions.AsReadOnly();

    private PhysicalType(Guid? id, Guid dbmsId, string typeName)
    {
        Id = id ?? Guid.NewGuid();
        DbmsId = dbmsId;
        TypeName = typeName;
    }

    public static PhysicalType Create(Guid? id, Guid dbmsId, string typeName) => new(id, dbmsId, typeName);

    public void Update(string typeName)
    {
        TypeName = typeName;
    }
}
