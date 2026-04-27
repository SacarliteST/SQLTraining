namespace SqlPenitrator.Domain;

public sealed class DbmsDictionary
{
    public Guid Id { get; private set; }
    public string DbmsName { get; private set; } = string.Empty;
    public string DbmsSystemName { get; private set; } = string.Empty;

    private readonly List<PhysicalType> physicalTypes = [];
    public IReadOnlyCollection<PhysicalType> PhysicalTypes => physicalTypes.AsReadOnly();

    private readonly List<TypeMapping> typeMappings = [];
    public IReadOnlyCollection<TypeMapping> TypeMappings => typeMappings.AsReadOnly();

    private DbmsDictionary(Guid? id, string dbmsName, string dbmsSystemName)
    {
        Id = id ?? Guid.NewGuid();
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
    }

    public static DbmsDictionary Create(Guid? id, string dbmsName, string dbmsSystemName)
        => new(id, dbmsName, dbmsSystemName);

    /// <summary>
    /// Обновить данные СУБД
    /// </summary>
    public void Update(string dbmsName, string dbmsSystemName)
    {
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
    }
}
